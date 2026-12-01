namespace Plc.Engine.Tests;

/// <summary>Module 9's instructions, each against an answer worked out by hand: SCP's straight line, LIM, and the PID's terms.</summary>
public class AnalogTests
{
    [Theory]
    [InlineData(4000, 0.0)]
    [InlineData(12000, 50.0)]
    [InlineData(20000, 100.0)]
    [InlineData(8000, 25.0)]
    [InlineData(3200, -5.0)]      // below 4 mA: SCP does not stop at the end of the range
    public void ScpScalesAlongAStraightLine(int raw, double percent)
    {
        var rt = K.Run(K.Project([K.Tag("Raw", "INT", initial: raw.ToString(System.Globalization.CultureInfo.InvariantCulture)), K.Tag("Level", "REAL")],
            K.S(K.Box("SCP", null, ("IN", "Raw"), ("INMIN", "4000"), ("INMAX", "20000"), ("SCMIN", "0.0"), ("SCMAX", "100.0"), ("OUT", "Level")))));
        rt.Scan();
        Assert.Equal(percent, rt.Read("Level").AsReal, 9);
    }

    [Fact]
    public void ScpWithNoInputRangeFaults()
    {
        var rt = K.Run(K.Project([K.Tag("Out", "REAL")],
            K.S(K.Box("SCP", null, ("IN", "5"), ("INMIN", "10"), ("INMAX", "10"), ("SCMIN", "0.0"), ("SCMAX", "1.0"), ("OUT", "Out")))));
        rt.Scan();
        Assert.Equal(FaultKind.Math, rt.Fault!.Kind);
    }

    [Theory]
    [InlineData(10, 50, 30, true)]
    [InlineData(10, 50, 50, true)]
    [InlineData(10, 50, 51, false)]
    [InlineData(50, 10, 60, true)]     // LOW above HIGH: outside the gap 10..50
    [InlineData(50, 10, 5, true)]
    [InlineData(50, 10, 30, false)]
    public void LimPassesPowerInsideTheLimits(int low, int high, int test, bool passes)
    {
        var rt = K.Run(K.Project([K.Tag("Lamp")],
            K.S(K.Box("LIM", null, ("LOW", low.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("TEST", test.ToString(System.Globalization.CultureInfo.InvariantCulture)), ("HIGH", high.ToString(System.Globalization.CultureInfo.InvariantCulture))), K.Coil("Lamp"))));
        rt.Scan();
        Assert.Equal(passes, rt.B("Lamp"));
    }

    private static PlcRuntime Pid(string extra = "", double pv = 40, double sp = 50) => K.Run(new PlcProject
    {
        Name = "PID",
        Tags = [K.Tag("PV", "REAL", initial: pv.ToString("0.0###", System.Globalization.CultureInfo.InvariantCulture)),
                K.Tag("SP", "REAL", initial: sp.ToString("0.0###", System.Globalization.CultureInfo.InvariantCulture)),
                K.Tag("CV", "REAL"), K.Tag("Man"), K.Tag("ManCv", "REAL", initial: "30.0"), K.Tag("Loop", "PID")],
        Programs = [new ProgramUnit { Name = "Main", Language = "st", Text = $"Loop(PV := PV, SP := SP, {extra} CV => CV);" }],
    });

    [Fact]
    public void ProportionalOnlyIsTheGainTimesTheError()
    {
        // E = SP − PV = 10; KP 2 → CV = 20, every scan, with no integral.
        var rt = Pid("KP := 2.0,");
        rt.RunFor(1000);
        Assert.Equal(20.0, rt.Read("CV").AsReal, 9);
        Assert.Equal(0.0, rt.Read("Loop.I").AsReal, 9);
    }

    [Fact]
    public void TheIntegralRampsAtKpTimesEOverTi()
    {
        // Constant E = 10, KP = 2, TI = 10 s: the integral grows KP·E/TI = 2 %/s. The first run has no time behind it, so after
        // n further scans of 10 ms, I = 2 × 0.010 × n. After 1 s (101 runs, 100 intervals): I = 2.0, CV = 20 + 2 = 22.
        var rt = Pid("KP := 2.0, TI := T#10s,");
        for (var i = 0; i <= 100; i++) rt.Scan();
        Assert.Equal(2.0, rt.Read("Loop.I").AsReal, 9);
        Assert.Equal(22.0, rt.Read("CV").AsReal, 9);
    }

    [Fact]
    public void ReverseAndDirectActionSwapTheErrorsSign()
    {
        var reverse = Pid("KP := 1.0,", pv: 40, sp: 50);
        var direct = Pid("KP := 1.0, CVMIN := -100.0, DIRECT := TRUE,", pv: 60, sp: 50);
        reverse.Scan();
        direct.Scan();
        Assert.Equal(10.0, reverse.Read("CV").AsReal, 9);   // SP − PV
        Assert.Equal(10.0, direct.Read("CV").AsReal, 9);    // PV − SP
    }

    [Fact]
    public void TheOutputStaysInsideItsLimitsAndTheIntegralDoesNotWindUp()
    {
        // A big error for 60 s: CV sits at 100, and the integral stops growing once CV is at the limit.
        var rt = Pid("KP := 2.0, TI := T#5s,", pv: 0, sp: 80);
        rt.RunFor(60_000);
        Assert.Equal(100.0, rt.Read("CV").AsReal, 9);
        Assert.True(rt.Read("Loop.I").AsReal <= 100.0 - 160.0 + 1e-6 + 100.0, "the integral wound up");
        // As soon as the PV passes the set point, CV comes off the limit at once: P is negative and I is small.
        rt.Write("PV", PlcValue.FromReal(81));
        rt.Scan();
        Assert.True(rt.Read("CV").AsReal < 100.0, $"CV {rt.Read("CV")} stayed at the limit: the integral wound up");
    }

    [Fact]
    public void ManualHoldsTheOutputAndGoingBackToAutomaticDoesNotBumpIt()
    {
        var rt = Pid("KP := 2.0, TI := T#10s, MAN := Man, MANCV := ManCv,");
        rt.Set("Man", true);
        rt.RunFor(500);
        Assert.Equal(30.0, rt.Read("CV").AsReal, 9);
        rt.Set("Man", false);
        rt.Scan();
        // P (20) + I (followed manual: 30 − 20 = 10) + one 10 ms step of integral (2 × 10 × 0.01 / 10 = 0.02).
        Assert.Equal(30.02, rt.Read("CV").AsReal, 9);
    }

    [Fact]
    public void TheDerivativeActsOnThePvSoASetPointStepDoesNotKick()
    {
        var rt = Pid("KP := 1.0, TD := T#1s,", pv: 50, sp: 50);
        rt.RunFor(100);
        rt.Write("SP", PlcValue.FromReal(60));
        rt.Scan();
        Assert.Equal(0.0, rt.Read("Loop.D").AsReal, 9);     // no kick from the set point
        Assert.Equal(10.0, rt.Read("CV").AsReal, 9);
        // The PV rising 0.1 in one 10 ms scan (10 units/s) gives D = −KP·TD·dPV/dt = −10.
        rt.Write("PV", PlcValue.FromReal(50.1));
        rt.Scan();
        Assert.Equal(-10.0, rt.Read("Loop.D").AsReal, 6);
    }
}
