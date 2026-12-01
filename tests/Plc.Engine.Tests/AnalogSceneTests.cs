using Plc.Dialects.Iec;
using Plc.Scenes;

namespace Plc.Engine.Tests;

/// <summary>The machine parts of modules 9 and 12, each against its worked-out answer.</summary>
public class AnalogSceneTests
{
    private static (PlcRuntime Rt, Scene Scene) Run(Scene scene, string st, params TagDeclaration[] tags)
    {
        var project = new PlcProject { Name = "T", Tags = [.. tags], Programs = [new ProgramUnit { Name = "Main", Language = "st", Text = st }] };
        return (new PlcRuntime(project, IecDialect.Instance, scene), scene);
    }

    [Theory]
    [InlineData(0, 4000)]
    [InlineData(25, 8000)]
    [InlineData(50, 12000)]
    [InlineData(100, 20000)]
    public void ATransmitterGivesFourToTwentyMilliampsInMicroamps(int level, int raw)
    {
        var scene = new Scene();
        scene.Add(new Transmitter { Id = "lt", Label = "Level", Tag = "LT", Value = level });
        Assert.Equal(raw, scene.ReadInput("LT")!.Value.I);
        Assert.Equal(4 + 16 * level / 100.0, scene.Probe("@lt.ma")!.Value.AsReal, 9);
    }

    [Fact]
    public void ATransmitterSaturatesAndABrokenWireReadsZero()
    {
        var scene = new Scene();
        var t = scene.Add(new Transmitter { Id = "pt", Label = "Pressure", Tag = "PT", RangeLow = 0, RangeHigh = 10, Value = 10 });
        Assert.Equal(20000, scene.ReadInput("PT")!.Value.I);
        t.RangeHigh = 8;  // the same 10 bar is now over the range: held at 20.5 mA (NE 43)
        Assert.Equal(20500, scene.ReadInput("PT")!.Value.I);
        scene.Operate("pt", true);
        Assert.Equal(0, scene.ReadInput("PT")!.Value.I);
    }

    [Fact]
    public void ATankFedByAControlValveRisesInAStraightLine()
    {
        // 40 % open on a valve of 5 %/s: 2 %/s. From 10 %, after 10 s: 30 %.
        var scene = new Scene();
        scene.Add(new Tank { Id = "tank", InitialLevelPercent = 10 });
        scene.Add(new ControlValve { Id = "fv", Tag = "Fill", Tank = "tank", MaxRatePercentPerSecond = 5 });
        var (rt, _) = Run(scene, "Fill := 40.0;", K.Tag("Fill", "REAL", IoDirection.Output));
        rt.RunFor(10_000);
        Assert.Equal(30.0, scene.Probe("@tank.level")!.Value.AsReal, 6);
    }

    [Fact]
    public void AHandValveDrainsTheTankWhileItIsOpen()
    {
        var scene = new Scene();
        scene.Add(new Tank { Id = "tank", InitialLevelPercent = 50 });
        scene.Add(new HandValve { Id = "out", Tank = "tank", RatePercentPerSecond = 2 });
        var (rt, _) = Run(scene, "", []);
        scene.Operate("out", true);
        rt.RunFor(5000);
        Assert.Equal(40.0, scene.Probe("@tank.level")!.Value.AsReal, 6);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1000)]
    public void TheHeatedProcessFollowsItsFirstOrderStepResponse(int deadTimeMs)
    {
        // Heater at 50 % from the first scan; Gain 1.5 °C/%, τ = 8 s, ambient 20 °C. For t > θ:
        // PV = 20 + 75 (1 − e^(−(t − θ)/8 s)). Checked every second for 40 s.
        var scene = new Scene();
        var oven = scene.Add(new Process { Id = "oven", InputTag = "Heat", Gain = 1.5, TimeConstantMs = 8000, DeadTimeMs = deadTimeMs, Ambient = 20 });
        var (rt, _) = Run(scene, "Heat := 50.0;", K.Tag("Heat", "REAL", IoDirection.Output));
        for (var s = 1; s <= 40; s++)
        {
            rt.RunFor(1000);
            var t = rt.NowMs / 1000.0;
            var expected = t <= deadTimeMs / 1000.0 ? 20 : 20 + 75 * (1 - Math.Exp(-(t - deadTimeMs / 1000.0) / 8.0));
            Assert.Equal(expected, oven.Pv, 6);
        }
    }

    [Fact]
    public void APOnlyLoopSettlesWithTheOffsetTheFormulaGives()
    {
        // P only on the process (gain K = 1.5 °C/%): PV settles where PV = 20 + 1.5 × KP × (SP − PV), so
        // PV = (20 + 1.5 KP SP) / (1 + 1.5 KP). KP 2, SP 80: PV = (20 + 240) / 4 = 65 °C, 15 °C short of the set point.
        var scene = new Scene();
        var oven = scene.Add(new Process { Id = "oven", InputTag = "Heat", Gain = 1.5, TimeConstantMs = 8000, DeadTimeMs = 0, Ambient = 20 });
        var (rt, _) = Run(scene, "Loop(PV := Temp, SP := 80.0, KP := 2.0, CV => Heat); Temp := Temp;",
            K.Tag("Heat", "REAL", IoDirection.Output), K.Tag("Temp", "REAL"), K.Tag("Loop", "PID"));
        // Feed the PV straight from the process each scan (no transmitter in this test).
        rt.ScanCompleted += (_, _) => rt.Write("Temp", PlcValue.FromReal(oven.Pv));
        rt.RunFor(120_000);
        Assert.Equal(65.0, oven.Pv, 2);
    }

    [Fact]
    public void AddingTheIntegralRemovesTheOffset()
    {
        var scene = new Scene();
        var oven = scene.Add(new Process { Id = "oven", InputTag = "Heat", Gain = 1.5, TimeConstantMs = 8000, DeadTimeMs = 1000, Ambient = 20 });
        var (rt, _) = Run(scene, "Loop(PV := Temp, SP := 80.0, KP := 1.0, TI := T#8s, CV => Heat);",
            K.Tag("Heat", "REAL", IoDirection.Output), K.Tag("Temp", "REAL"), K.Tag("Loop", "PID"));
        rt.ScanCompleted += (_, _) => rt.Write("Temp", PlcValue.FromReal(oven.Pv));
        rt.RunFor(120_000);
        Assert.Equal(80.0, oven.Pv, 1);
    }

    [Fact]
    public void ADriveRampsToItsReferenceTripsAndWaitsForRunToCycle()
    {
        // 0 → 30 Hz at 60 Hz per 3 s = 20 Hz/s: 1.5 s.
        var scene = new Scene();
        var drive = scene.Add(new Vfd { Id = "vfd", RunTag = "Run", SpeedRefTag = "Ref", ResetTag = "Reset", AtSpeedTag = "AtSpeed", FaultTag = "Fault", AccelSeconds = 3, DecelSeconds = 3 });
        var (rt, _) = Run(scene, "Run := Go; Ref := 30.0; Reset := Clear;", K.Tag("Run", io: IoDirection.Output), K.Tag("Ref", "REAL", IoDirection.Output),
            K.Tag("Reset", io: IoDirection.Output), K.Tag("AtSpeed", io: IoDirection.Input), K.Tag("Fault", io: IoDirection.Input), K.Tag("Go"), K.Tag("Clear"));
        rt.Set("Go", true);
        rt.RunFor(1000);
        Assert.Equal(20.0, drive.Frequency, 6);
        Assert.False(rt.B("AtSpeed"));
        rt.RunFor(600);
        Assert.Equal(30.0, drive.Frequency, 6);
        Assert.True(rt.B("AtSpeed"));
        Assert.Equal(900.0, drive.Rpm, 6); // 120 × 30 / 4

        scene.Operate("vfd", true);    // overload trip
        rt.RunFor(50);
        Assert.Equal(0, drive.Frequency);
        Assert.True(rt.B("Fault"));
        rt.Set("Clear", true); rt.RunFor(50); rt.Set("Clear", false); rt.RunFor(50);
        Assert.True(rt.B("Fault"));    // the overload is still there: no reset
        scene.Operate("vfd", false);
        rt.Set("Clear", true); rt.RunFor(50); rt.Set("Clear", false); rt.RunFor(500);
        Assert.False(rt.B("Fault"));
        Assert.Equal(0, drive.Frequency); // Run is still on: it waits for Run to go off and on
        rt.Set("Go", false); rt.RunFor(50); rt.Set("Go", true); rt.RunFor(500);
        Assert.True(drive.Frequency > 0);
    }

    [Fact]
    public void AHeartbeatTogglesUntilTheCableIsUnplugged()
    {
        var scene = new Scene();
        scene.Add(new Heartbeat { Id = "rio", Tag = "HB", PeriodMs = 500 });
        var seen = new List<bool>();
        for (var i = 0; i < 10; i++) { seen.Add(scene.ReadInput("HB")!.Value.AsBool); scene.Advance(250); }
        Assert.Equal([false, false, true, true, false, false, true, true, false, false], seen);
        scene.Operate("rio", true);
        var held = scene.ReadInput("HB")!.Value.AsBool;
        scene.Advance(5000);
        Assert.Equal(held, scene.ReadInput("HB")!.Value.AsBool);
    }

    [Fact]
    public void AGuardsTwoChannelsAgreeUntilOneIsFaulted()
    {
        var scene = new Scene();
        scene.Add(new GuardDoor { Id = "guard", ChannelATag = "GuardA", ChannelBTag = "GuardB" });
        Assert.True(scene.ReadInput("GuardA")!.Value.AsBool && scene.ReadInput("GuardB")!.Value.AsBool);
        var guard = (GuardDoor)scene.Find("guard")!;
        guard.ChannelBShorted = true;           // the scene's own "Short channel B" tick
        scene.Operate("guard", true);
        Assert.False(scene.ReadInput("GuardA")!.Value.AsBool);
        Assert.True(scene.ReadInput("GuardB")!.Value.AsBool);
        Assert.Contains("channel B closed (TRUE)", guard.StateText, StringComparison.Ordinal);
        guard.ChannelBShorted = false;
        scene.Operate("guard", false);
        scene.WiringFaults.Add(WiringFault.Parse("GuardB:shorted")!);
        scene.Operate("guard", true);
        Assert.False(scene.ReadInput("GuardA")!.Value.AsBool);
        Assert.True(scene.ReadInput("GuardB")!.Value.AsBool);
    }

    [Fact]
    public void AnHmiIndicatorShowsTheWordsForTheNumberSent()
    {
        var scene = new Scene();
        var hmi = scene.Add(new HmiIndicator { Id = "msg", Label = "Pump status", Tag = "Status", States = [new() { Value = 0, Text = "Stopped" }, new() { Value = 2, Text = "Running" }] });
        scene.WriteOutput("Status", PlcValue.FromInt(2));
        Assert.Equal("Running", hmi.Shown);
        scene.WriteOutput("Status", PlcValue.FromInt(7));
        Assert.StartsWith("No message for 7", hmi.Shown);
    }
}
