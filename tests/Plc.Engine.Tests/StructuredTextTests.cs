using Plc.Dialects.Iec;
using Plc.Engine.StructuredText;

namespace Plc.Engine.Tests;

/// <summary>Structured Text (module 10): reading, checking and running it, pinned against worked-out answers and the ladder.</summary>
public class StructuredTextTests
{
    private static PlcProject St(string text, params TagDeclaration[] tags) => new()
    {
        Name = "ST test",
        Tags = [.. tags],
        Programs = [new ProgramUnit { Name = "Main", Language = "st", Text = text }],
    };

    private static IReadOnlyList<Diagnostic> Errors(PlcProject p) =>
        ProjectValidator.Validate(p, IecDialect.Instance).Where(d => d.Severity == Severity.Error).ToList();

    [Fact]
    public void AssignmentsAndOperatorsFollowThePrecedenceRules()
    {
        var rt = K.Run(St("""
            a := 2 + 3 * 4;          (* 14 *)
            b := (2 + 3) * 4;        // 20
            c := 7 / 2;              // whole numbers drop the remainder: 3
            d := 7.0 / 2;            // 3.5
            e := 17 MOD 5;           // 2
            f := 2 ** 3;             // 8.0
            p := -2 ** 2;            // ** before the minus sign (IEC 61131-3): -4.0
            g := a > 10 AND NOT (b < 5) OR FALSE;
            h := -a + 16#10;         // -14 + 16 = 2
            """,
            K.Tag("a", "INT"), K.Tag("b", "INT"), K.Tag("c", "INT"), K.Tag("d", "REAL"), K.Tag("e", "INT"),
            K.Tag("f", "REAL"), K.Tag("g"), K.Tag("h", "DINT"), K.Tag("p", "REAL")));
        rt.Scan();
        Assert.Equal(14, rt.L("a"));
        Assert.Equal(20, rt.L("b"));
        Assert.Equal(3, rt.L("c"));
        Assert.Equal(3.5, rt.Read("d").AsReal);
        Assert.Equal(2, rt.L("e"));
        Assert.Equal(8.0, rt.Read("f").AsReal);
        Assert.True(rt.B("g"));
        Assert.Equal(2, rt.L("h"));
        Assert.Equal(-4.0, rt.Read("p").AsReal);
    }

    [Fact]
    public void TheSealInInStructuredTextMatchesTheLadderRung()
    {
        // Motor := (Start OR Motor) AND Stop; is rung 1 of the motor station, written as one line.
        var tags = new[] { K.Tag("Start", io: IoDirection.Input), K.Tag("Stop", io: IoDirection.Input), K.Tag("Motor", io: IoDirection.Output) };
        var st = K.Run(St("Motor := (Start OR Motor) AND Stop;", tags));
        var ladder = K.Run(K.Project(tags, K.S(K.Par(K.No("Start"), K.No("Motor")), K.No("Stop"), K.Coil("Motor"))));
        foreach (var (start, stop) in new[] { (false, true), (true, true), (false, true), (false, true), (false, false), (false, true), (true, false) })
        {
            foreach (var rt in new[] { st, ladder })
            {
                rt.Force("Start", PlcValue.FromBool(start));
                rt.Force("Stop", PlcValue.FromBool(stop));
                rt.Scan();
            }
            Assert.Equal(ladder.B("Motor"), st.B("Motor"));
        }
    }

    [Fact]
    public void IfElsifElseAndCaseChooseOneBranch()
    {
        var rt = K.Run(St("""
            IF Level > 90.0 THEN
                Msg := 3;
            ELSIF Level > 70.0 THEN
                Msg := 2;
            ELSE
                Msg := 1;
            END_IF;
            CASE Recipe OF
                1: Target := 5;
                2, 3: Target := 8;
                4..6: Target := 12;
            ELSE
                Target := 0;
            END_CASE;
            """, K.Tag("Level", "REAL"), K.Tag("Msg", "INT"), K.Tag("Recipe", "INT"), K.Tag("Target", "INT")));
        (double level, int recipe, int msg, int target)[] cases = [(95, 1, 3, 5), (75, 3, 2, 8), (10, 5, 1, 12), (80, 9, 2, 0)];
        foreach (var (level, recipe, msg, target) in cases)
        {
            rt.Write("Level", PlcValue.FromReal(level));
            rt.Write("Recipe", PlcValue.FromInt(recipe));
            rt.Scan();
            Assert.Equal(msg, rt.L("Msg"));
            Assert.Equal(target, rt.L("Target"));
        }
    }

    [Fact]
    public void LoopsSumAnArrayAndExitStopsEarly()
    {
        var rt = K.Run(St("""
            VAR
                i : INT;
                Data : ARRAY[0..4] OF INT;
                Seed : INT := 3;
            END_VAR
            FOR i := 0 TO 4 DO
                Data[i] := (i + 1) * Seed;     // 3, 6, 9, 12, 15
            END_FOR;
            Sum := 0;
            FOR i := 0 TO 4 DO
                Sum := Sum + Data[i];
            END_FOR;
            n := 0;
            WHILE n < 100 DO
                n := n + 7;
                IF n > 30 THEN EXIT; END_IF;
            END_WHILE;
            k := 0;
            REPEAT k := k + 2; UNTIL k >= 9 END_REPEAT;
            down := 0;
            FOR i := 10 TO 1 BY -3 DO down := down + 1; END_FOR;   // 10, 7, 4, 1
            """, K.Tag("Sum", "INT"), K.Tag("n", "INT"), K.Tag("k", "INT"), K.Tag("down", "INT")));
        rt.Scan();
        Assert.Equal(45, rt.L("Sum"));
        Assert.Equal(35, rt.L("n"));
        Assert.Equal(10, rt.L("k"));
        Assert.Equal(4, rt.L("down"));
        Assert.Equal(15, rt.L("Data[4]"));
    }

    [Fact]
    public void ATimerCalledInStructuredTextTimesLikeTheLadderBox()
    {
        // IN on from the first scan; with a 10 ms scan a T#100ms TON turns Q on in the 11th scan, as the ladder box does (EngineTests).
        var st = K.Run(St("T1(IN := Go, PT := T#100ms); Lamp := T1.Q; Elapsed := T1.ET;",
            K.Tag("Go", initial: "TRUE"), K.Tag("Lamp"), K.Tag("T1", "TON"), K.Tag("Elapsed", "TIME")));
        var ladder = K.Run(K.Project([K.Tag("Go", initial: "TRUE"), K.Tag("Lamp"), K.Tag("T1", "TON")],
            K.S(K.No("Go"), K.Box("TON", "T1", ("PT", "T#100ms")), K.Coil("Lamp"))));
        for (var scan = 1; scan <= 12; scan++)
        {
            st.Scan();
            ladder.Scan();
            Assert.Equal(ladder.B("Lamp"), st.B("Lamp"));
            Assert.Equal(scan >= 11, st.B("Lamp"));
        }
        Assert.Equal(100, st.Read("Elapsed").I);
    }

    [Fact]
    public void ACounterAndAnOutputArgumentWork()
    {
        var rt = K.Run(St("C1(CU := Pulse, R := Clear, PV := 3, Q => Full); Count := C1.CV;",
            K.Tag("Pulse"), K.Tag("Clear"), K.Tag("Full"), K.Tag("Count", "INT"), K.Tag("C1", "CTU")));
        for (var i = 0; i < 3; i++)
        {
            rt.Set("Pulse", true); rt.Scan();
            rt.Set("Pulse", false); rt.Scan();
        }
        Assert.Equal(3, rt.L("Count"));
        Assert.True(rt.B("Full"));
        rt.Set("Clear", true); rt.Scan();
        Assert.Equal(0, rt.L("Count"));
    }

    [Fact]
    public void AFunctionBlockOfTheLearnersOwnKeepsEachInstanceApart()
    {
        // One block, two pumps: each instance has its own seal-in and its own run-on timer.
        var rt = K.Run(St("""
            FUNCTION_BLOCK PumpControl
            VAR_INPUT Start : BOOL; Stop : BOOL; END_VAR
            VAR_OUTPUT Run : BOOL; Ready : BOOL; END_VAR
            VAR Delay : TON; END_VAR
                Run := (Start OR Run) AND Stop;
                Delay(IN := Run, PT := T#50ms);
                Ready := Delay.Q;
            END_FUNCTION_BLOCK

            VAR
                Pump1, Pump2 : PumpControl;
            END_VAR
            Pump1(Start := S1, Stop := TRUE, Run => M1);
            Pump2(Start := S2, Stop := TRUE, Run => M2, Ready => R2);
            """, K.Tag("S1"), K.Tag("S2"), K.Tag("M1"), K.Tag("M2"), K.Tag("R2")));
        rt.Set("S1", true); rt.Scan();
        rt.Set("S1", false); rt.Scan();
        Assert.True(rt.B("M1"));
        Assert.False(rt.B("M2"));
        rt.Set("S2", true); rt.Scan();
        rt.Set("S2", false);
        rt.RunFor(40);
        Assert.False(rt.B("R2"));
        rt.RunFor(30);
        Assert.True(rt.B("R2"));
        Assert.True(rt.Read("Pump1.Delay.Q").AsBool);
        Assert.True(rt.B("Pump1.Run"));
    }

    [Fact]
    public void AnEndlessLoopStopsWithAWatchdogFaultOnItsLine()
    {
        var rt = K.Run(St("x := 0;\nWHILE TRUE DO\n  x := x + 1;\nEND_WHILE;", K.Tag("x", "DINT")));
        rt.Scan();
        Assert.Equal(RunState.Faulted, rt.State);
        Assert.Equal(FaultKind.Watchdog, rt.Fault!.Kind);
        Assert.Contains("line 2", rt.Fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void DividingByZeroAndAnIndexOutsideTheArrayFaultWithTheirLine()
    {
        var rt = K.Run(St("a := 1;\nb := a / zero;", K.Tag("a", "INT"), K.Tag("b", "INT"), K.Tag("zero", "INT")));
        rt.Scan();
        Assert.Equal(FaultKind.Math, rt.Fault!.Kind);
        Assert.Equal(2, rt.Fault.Rung);

        var rt2 = K.Run(St("VAR d : ARRAY[0..2] OF INT; END_VAR\ni := 3;\nd[i] := 1;", K.Tag("i", "INT")));
        rt2.Scan();
        Assert.Equal(FaultKind.IndexOutOfRange, rt2.Fault!.Kind);
        Assert.Equal(3, rt2.Fault.Rung);
    }

    [Fact]
    public void StandardFunctionsGiveTheirAnswers()
    {
        var rt = K.Run(St("""
            a := LIMIT(0.0, 120.5, 100.0);
            b := MIN(4, 9, 2);
            c := MAX(1.5, 0.5);
            d := ABS(-7);
            e := REAL_TO_INT(2.5);       // to the nearest, halves to even: 2
            f := REAL_TO_INT(3.5);       // 4
            g := TRUNC(-3.7);            // -3
            h := INT_TO_REAL(7) / 2;     // 3.5
            k := SEL(Flag, 10, 20);      // Flag TRUE: 20
            m := SQRT(16.0);
            n := TIME_TO_DINT(T#1m30s);  // 90000 ms
            """, K.Tag("a", "REAL"), K.Tag("b", "INT"), K.Tag("c", "REAL"), K.Tag("d", "INT"), K.Tag("e", "INT"), K.Tag("f", "INT"),
            K.Tag("g", "DINT"), K.Tag("h", "REAL"), K.Tag("Flag", initial: "TRUE"), K.Tag("k", "INT"), K.Tag("m", "REAL"), K.Tag("n", "DINT")));
        rt.Scan();
        Assert.Equal(100.0, rt.Read("a").AsReal);
        Assert.Equal(2, rt.L("b"));
        Assert.Equal(1.5, rt.Read("c").AsReal);
        Assert.Equal(7, rt.L("d"));
        Assert.Equal(2, rt.L("e"));
        Assert.Equal(4, rt.L("f"));
        Assert.Equal(-3, rt.L("g"));
        Assert.Equal(3.5, rt.Read("h").AsReal);
        Assert.Equal(20, rt.L("k"));
        Assert.Equal(4.0, rt.Read("m").AsReal);
        Assert.Equal(90000, rt.L("n"));
    }

    [Theory]
    [InlineData("Motor := Start", "line 1", "semicolon")]
    [InlineData("Motor = Start;", "line 1", "':='")]
    [InlineData("IF Start THEN\n Motor := TRUE;\n", "", "END_IF")]
    [InlineData("Motr := Start;", "line 1", "no tag called 'Motr'")]
    [InlineData("Motor := 5;", "line 1", "BOOL")]
    [InlineData("IF Count THEN Motor := TRUE; END_IF;", "line 1", "condition must be TRUE or FALSE")]
    [InlineData("T1(PT := T#2s);", "line 1", "needs IN")]
    [InlineData("T1(IN := Start);", "line 1", "needs PT")]
    [InlineData("EXIT;", "line 1", "not inside FOR")]
    [InlineData("T1.Q := TRUE;", "line 1", "sets it itself")]
    [InlineData("x := TON(IN := Start);", "line 1", "not a function")]
    [InlineData("(* never closed", "line 1", "no *)")]
    [InlineData("Motor := Start == Count;", "line 1", "single =")]
    [InlineData("Motor := Start && Count;", "line 1", "AND and OR")]
    [InlineData("IF Start THEN Motor := TRUE; ELSE IF Count > 1 THEN Motor := FALSE; END_IF;", "line 1", "ELSIF is one word")]
    public void MistakesAreReportedInWordsWithTheirLine(string text, string where, string says)
    {
        var errors = Errors(St(text, K.Tag("Start", io: IoDirection.Input), K.Tag("Motor", io: IoDirection.Output), K.Tag("Count", "INT"), K.Tag("T1", "TON")));
        Assert.NotEmpty(errors);
        var all = string.Join(" | ", errors.Select(e => e.ToString()));
        Assert.Contains(says, all, StringComparison.OrdinalIgnoreCase);
        if (where.Length > 0) Assert.Contains(where, all, StringComparison.Ordinal);
    }

    [Fact]
    public void InsideAFunctionBlockOnlyItsOwnVariablesAreKnown()
    {
        var errors = Errors(St("""
            FUNCTION_BLOCK Leaky
            VAR_INPUT A : BOOL; END_VAR
            VAR_OUTPUT B : BOOL; END_VAR
                B := A AND Start;
            END_FUNCTION_BLOCK
            """, K.Tag("Start")));
        Assert.Contains(errors, e => e.Message.Contains("not one of Leaky's variables", StringComparison.Ordinal));
    }

    [Fact]
    public void TheBlocksAProgramCallsAreFoundForARequiredInstruction()
    {
        var project = St("""
            FUNCTION_BLOCK Fan
            VAR_INPUT Go : BOOL; END_VAR
            VAR T : TOF; END_VAR
                T(IN := Go, PT := T#1s);
            END_FUNCTION_BLOCK
            VAR F1 : Fan; END_VAR
            F1(Go := TRUE);
            C1(CU := TRUE, PV := 3);
            """, K.Tag("C1", "CTU"));
        var used = StProgram.BlocksCalled(project, IecDialect.Instance);
        Assert.Contains("CTU", used);
        Assert.Contains("TOF", used);
        Assert.Contains("Fan", used);
    }

    [Fact]
    public void AStructuredTextProgramSurvivesSavingAndLadderProgramsAreUnchanged()
    {
        var project = St("Motor := Start;", K.Tag("Start"), K.Tag("Motor"));
        var json = ProjectJson.Serialize(project);
        Assert.Contains("\"language\": \"st\"", json, StringComparison.Ordinal);
        var back = ProjectJson.Deserialize(json);
        Assert.True(back.Programs[0].IsStructuredText);
        Assert.Equal("Motor := Start;", back.Programs[0].Text);

        var ladder = ProjectJson.Serialize(K.Project([K.Tag("A"), K.Tag("B")], K.S(K.No("A"), K.Coil("B"))));
        Assert.DoesNotContain("language", ladder, StringComparison.Ordinal);
    }
}
