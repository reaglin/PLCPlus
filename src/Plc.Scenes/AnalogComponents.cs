using System.Globalization;
using System.Text.Json.Serialization;
using Plc.Engine;

namespace Plc.Scenes;

// Modules 9 and 12: analog signals and process control, and industrial systems. Every part runs on the simulated clock and
// each process is tested against its worked-out answer (Plc.Engine.Tests, AnalogSceneTests):
// - a tank fed by a control valve rises in a straight line, level(t) = L0 + rate × opening × t;
// - the heated process is first order with dead time: after the input steps to u at time 0 it follows
//   PV(t) = Ambient + Gain × u × (1 − e^(−(t − θ)/τ)) for t > θ, stepped exactly (each scan multiplies by e^(−Δt/τ)).
//
// The signal ranges: a 4–20 mA transmitter (the "live zero": 0 % is 4 mA, so 0 mA means a broken wire). Its analog input card
// here gives the current in thousandths of a milliamp, 4000 to 20000: the "Engineering Units" format of Allen-Bradley's
// Compact I/O 1769-IF4 analog input module (Rockwell publication 1769-UM002). A transmitter that is working but out of range
// saturates at 3.8 and 20.5 mA, and a failure is signalled at or below 3.6 mA (NAMUR recommendation NE 43).

/// <summary>
/// A 4–20 mA transmitter and the analog input it is wired to. It measures something in the machine (<see cref="Source"/>, a probe
/// such as <c>@tank.level</c>) or a value set by hand (no source: a slider, as with a calibrator on the bench), and gives the PLC
/// a raw count: <see cref="RawLow"/> at <see cref="RangeLow"/>, <see cref="RawHigh"/> at <see cref="RangeHigh"/>, in a straight
/// line. Breaking its wire (operate it) sends 0 mA, a raw 0.
/// </summary>
public sealed class Transmitter : SceneComponent, INumberInput, IOperatorInput
{
    public string Tag { get; set; } = "";
    /// <summary>What it measures, as a probe (<c>@tank.level</c>); null for a value set by hand.</summary>
    public string? Source { get; set; }
    public string Units { get; set; } = "%";
    public double RangeLow { get; set; }
    public double RangeHigh { get; set; } = 100;
    public int RawLow { get; set; } = 4000;
    public int RawHigh { get; set; } = 20000;
    /// <summary>The value set by hand, in engineering units (when there is no <see cref="Source"/>).</summary>
    public int Value { get; set; }
    public bool WireBroken { get; set; }

    [JsonIgnore] public int Max => (int)Math.Round(RangeHigh);
    public void Set(int value) => Value = (int)Math.Clamp(value, Math.Min(RangeLow, RangeHigh), Math.Max(RangeLow, RangeHigh));
    [JsonIgnore] public bool Active => WireBroken;
    [JsonIgnore] public bool Momentary => false;
    public void Operate(bool active) => WireBroken = active;

    /// <summary>What it measures now, in engineering units.</summary>
    [JsonIgnore] public double Measured => Source is not null && Owner?.Probe(Source) is { } v ? v.AsReal : Value;

    /// <summary>The loop current in mA: 4 to 20 over the range, held between 3.8 and 20.5 (NE 43), 0 with the wire broken.</summary>
    [JsonIgnore]
    public double Milliamps
    {
        get
        {
            if (WireBroken) return 0;
            var span = RangeHigh - RangeLow;
            var fraction = span == 0 ? 0 : (Measured - RangeLow) / span;
            return Math.Clamp(4 + 16 * fraction, 3.8, 20.5);
        }
    }

    /// <summary>The count the analog input gives the PLC.</summary>
    [JsonIgnore] public int Raw => (int)Math.Round(RawLow + (RawHigh - RawLow) * (Milliamps - 4) / 16);

    public override IEnumerable<IoPoint> Points =>
        [new(Tag, IoKind.Input, $"{Label}, an analog input: {RawLow} at 4 mA ({Fmt(RangeLow)} {Units}) to {RawHigh} at 20 mA ({Fmt(RangeHigh)} {Units}); 0 if the wire breaks", "INT")];

    public override PlcValue? ReadInput(string tag) => Is(tag, Tag) ? PlcValue.FromInt(WireBroken ? 0 : Raw) : null;

    public override PlcValue? Probe(string property) => property switch
    {
        "raw" => PlcValue.FromDInt(WireBroken ? 0 : Raw),
        "value" => PlcValue.FromReal(Measured),
        "ma" => PlcValue.FromReal(Milliamps),
        "broken" => PlcValue.FromBool(WireBroken),
        _ => null,
    };

    public override string StateText => WireBroken
        ? $"{Label}: WIRE BROKEN, 0 mA, raw 0"
        : $"{Label}: {Fmt(Measured)} {Units}, {Milliamps.ToString("0.00", CultureInfo.InvariantCulture)} mA, raw {Raw}";

    public static string Fmt(double v) => v.ToString(Math.Abs(v - Math.Round(v)) < 1e-9 ? "0" : "0.0", CultureInfo.InvariantCulture);
}

/// <summary>
/// A control valve on a tank: its opening follows an analog output, 0 to 100 % (a REAL in percent; the output card is set up to
/// take percent). Fully open it fills (or drains) the tank at <see cref="MaxRatePercentPerSecond"/>, in proportion below that.
/// </summary>
public sealed class ControlValve : SceneComponent
{
    public string Tag { get; set; } = "";
    public string Tank { get; set; } = "";
    public bool Inlet { get; set; } = true;
    public double MaxRatePercentPerSecond { get; set; } = 5;
    /// <summary>Fault injection: the valve is stuck where it is.</summary>
    public bool Stuck { get; set; }

    [JsonIgnore] public double Opening { get; private set; }

    public override IEnumerable<IoPoint> Points =>
        [new(Tag, IoKind.Output, $"{Label} ({(Inlet ? "fills" : "drains")} the tank): an analog output, 0.0 (shut) to 100.0 (fully open) %", "REAL")];

    public override void WriteOutput(string tag, PlcValue value)
    {
        if (Is(tag, Tag) && !Stuck) Opening = Math.Clamp(value.AsReal, 0, 100);
    }

    public override PlcValue? Probe(string property) => property == "opening" ? PlcValue.FromReal(Opening) : null;
    public override string StateText => $"{Label}: {Opening.ToString("0.0", CultureInfo.InvariantCulture)} % open";
}

/// <summary>A hand valve on a tank, opened and shut by the operator (not wired to the PLC): a demand that changes the process.</summary>
public sealed class HandValve : SceneComponent, IOperatorInput
{
    public string Tank { get; set; } = "";
    public bool Inlet { get; set; }
    public double RatePercentPerSecond { get; set; } = 2;
    public bool Open { get; set; }

    [JsonIgnore] public bool Active => Open;
    [JsonIgnore] public bool Momentary => false;
    public void Operate(bool active) => Open = active;

    public override IEnumerable<IoPoint> Points => [];
    public override PlcValue? Probe(string property) => property == "open" ? PlcValue.FromBool(Open) : null;
    public override string StateText => $"{Label} (opened by hand): {(Open ? "open" : "shut")}";
}

/// <summary>
/// A heated process, first order with dead time (a small oven, a heated tank): its temperature moves toward
/// Ambient + Gain × u − load, where u is the heater's output in % (an analog output), with time constant τ, starting θ after
/// the input changes. Operating it (opening the door) puts on a load that pulls the temperature down by <see cref="LoadDrop"/>.
/// </summary>
public sealed class Process : SceneComponent, IOperatorInput
{
    public string InputTag { get; set; } = "";
    public string Units { get; set; } = "°C";
    public double Ambient { get; set; } = 20;
    /// <summary>Degrees (or units) per % of input, at steady state.</summary>
    public double Gain { get; set; } = 1.5;
    public int TimeConstantMs { get; set; } = 8000;
    public int DeadTimeMs { get; set; } = 1000;
    /// <summary>How far the steady state falls while the load (the door open) is on.</summary>
    public double LoadDrop { get; set; } = 30;
    public string LoadLabel { get; set; } = "Door";
    public bool LoadOn { get; set; }
    /// <summary>Fault injection: the heater does nothing.</summary>
    public bool Failed { get; set; }

    private double? _pv;
    private double _input;
    private long _now;
    private readonly List<(long At, double U)> _history = [];

    [JsonIgnore] public double Pv => _pv ??= Ambient;
    [JsonIgnore] public double Input => _input;
    [JsonIgnore] public bool Active => LoadOn;
    [JsonIgnore] public bool Momentary => false;
    public void Operate(bool active) => LoadOn = active;

    public override IEnumerable<IoPoint> Points =>
        [new(InputTag, IoKind.Output, $"{Label} heater: an analog output, 0.0 (off) to 100.0 (full power) %", "REAL")];

    public override void WriteOutput(string tag, PlcValue value)
    {
        if (!Is(tag, InputTag)) return;
        var u = Failed ? 0 : Math.Clamp(value.AsReal, 0, 100);
        if (_history.Count == 0 || _history[^1].U != u) _history.Add((_now, u));
        _input = u;
    }

    /// <summary>The heater power that reaches the process now: what was asked for θ ago.</summary>
    private double Effective(long at)
    {
        double u = 0;
        foreach (var (t, v) in _history)
        {
            if (t > at - DeadTimeMs) break;
            u = v;
        }
        return u;
    }

    public override void Advance(long ms)
    {
        var pv = Pv;
        var target = Ambient + Gain * Effective(_now) - (LoadOn ? LoadDrop : 0);
        var tau = Math.Max(1, TimeConstantMs);
        _pv = target + (pv - target) * Math.Exp(-(double)ms / tau);
        _now += ms;
        // Keep only what can still reach the process.
        while (_history.Count > 1 && _history[1].At <= _now - DeadTimeMs) _history.RemoveAt(0);
    }

    public override PlcValue? Probe(string property) => property switch
    {
        "pv" => PlcValue.FromReal(Pv),
        "input" => PlcValue.FromReal(_input),
        "load" => PlcValue.FromBool(LoadOn),
        _ => null,
    };

    public override string StateText =>
        $"{Label}: {Pv.ToString("0.0", CultureInfo.InvariantCulture)} {Units}, heater {_input.ToString("0.0", CultureInfo.InvariantCulture)} %" +
        (LoadOn ? $", {LoadLabel.ToLowerInvariant()} open" : "") + (Failed && _input > 0 ? " (heater not heating)" : "");
}

/// <summary>One line on a trend: a probe of the machine (<c>@oven.pv</c>) or an output tag the PLC drives.</summary>
public sealed class TrendPen
{
    public string Source { get; set; } = "";
    public string Label { get; set; } = "";
    public string Color { get; set; } = "blue";
}

/// <summary>
/// A trend chart, as an HMI shows one: the last <see cref="SpanSeconds"/> of each pen, sampled every <see cref="SampleMs"/>.
/// Not wired: it only watches. Each pen is a probe or an output tag.
/// </summary>
public sealed class Trend : SceneComponent
{
    public List<TrendPen> Pens { get; set; } = [];
    public double SpanSeconds { get; set; } = 60;
    public int SampleMs { get; set; } = 200;
    public double Min { get; set; }
    public double Max { get; set; } = 100;
    public string Units { get; set; } = "";
    public double Width { get; set; } = 300;
    public double Height { get; set; } = 130;

    private readonly Dictionary<string, double> _outputs = new(StringComparer.OrdinalIgnoreCase);
    private long _now, _next;

    /// <summary>The samples: time (ms) and one value per pen (NaN when it has none).</summary>
    [JsonIgnore] public List<(long At, double[] Values)> Samples { get; } = [];

    public override IEnumerable<IoPoint> Points => [];

    public override void WriteOutput(string tag, PlcValue value)
    {
        if (Pens.Any(p => Is(p.Source, tag))) _outputs[tag] = value.AsReal;
    }

    public double Current(TrendPen pen) => pen.Source.StartsWith('@')
        ? Owner?.Probe(pen.Source)?.AsReal ?? double.NaN
        : _outputs.TryGetValue(pen.Source, out var v) ? v : double.NaN;

    public override void Advance(long ms)
    {
        _now += ms;
        if (_now < _next) return;
        _next = _now + Math.Max(10, SampleMs);
        Samples.Add((_now, [.. Pens.Select(Current)]));
        var keep = (long)(SpanSeconds * 1000);
        while (Samples.Count > 0 && Samples[0].At < _now - keep) Samples.RemoveAt(0);
    }

    public override string StateText => $"{Label}: " + string.Join(", ", Pens.Select(p =>
        $"{p.Label} {(double.IsNaN(Current(p)) ? "—" : Current(p).ToString("0.0", CultureInfo.InvariantCulture))}"));
}

/// <summary>
/// A variable-frequency drive (VFD) and its motor, wired for 2-wire control: <see cref="RunTag"/> on runs it, off stops it, and
/// the speed reference is an analog output in hertz. The frequency ramps at <see cref="MaxHz"/> per <see cref="AccelSeconds"/>
/// (and back down per <see cref="DecelSeconds"/>). Operating it trips it on overload: it stops at once (the motor coasts) and
/// signals a fault, which stays until the PLC pulses <see cref="ResetTag"/> with the overload cleared. After a fault it waits for
/// Run to go off and on again before it starts.
/// </summary>
public sealed class Vfd : SceneComponent, IOperatorInput
{
    public string RunTag { get; set; } = "";
    public string? SpeedRefTag { get; set; }
    public string? ResetTag { get; set; }
    public string? RunningTag { get; set; }
    public string? AtSpeedTag { get; set; }
    public string? FaultTag { get; set; }
    public string? FrequencyTag { get; set; }
    public double MaxHz { get; set; } = 60;
    public double AccelSeconds { get; set; } = 3;
    public double DecelSeconds { get; set; } = 3;
    /// <summary>The motor's poles, for its synchronous speed: 120 × f / poles rpm (4 poles: 1800 rpm at 60 Hz).</summary>
    public int Poles { get; set; } = 4;
    /// <summary>A fixed speed when there is no speed reference (a drive set to one preset speed).</summary>
    public double PresetHz { get; set; } = 60;

    private bool _run, _reset, _wasReset, _waitForRunOff;
    private double _ref;

    [JsonIgnore] public double Frequency { get; private set; }
    [JsonIgnore] public bool Faulted { get; private set; }
    [JsonIgnore] public bool Overload { get; private set; }
    [JsonIgnore] public bool Active => Overload;
    [JsonIgnore] public bool Momentary => false;
    /// <summary>Trips the drive (an overload), or clears the overload so it can be reset.</summary>
    public void Operate(bool active)
    {
        Overload = active;
        if (active) Faulted = true;
    }

    [JsonIgnore] public double Reference => Math.Clamp(SpeedRefTag is null ? PresetHz : _ref, 0, MaxHz);
    [JsonIgnore] public bool Running => Frequency > 0;
    [JsonIgnore] public bool AtSpeed => _run && !Faulted && !_waitForRunOff && Reference > 0 && Math.Abs(Frequency - Reference) < 0.05;
    [JsonIgnore] public double Rpm => 120 * Frequency / Math.Max(2, Poles);

    public override IEnumerable<IoPoint> Points
    {
        get
        {
            yield return new(RunTag, IoKind.Output, $"{Label}: runs while TRUE (2-wire control)");
            if (SpeedRefTag is not null) yield return new(SpeedRefTag, IoKind.Output, $"{Label} speed reference: an analog output in Hz, 0.0 to {Transmitter.Fmt(MaxHz)}", "REAL");
            if (ResetTag is not null) yield return new(ResetTag, IoKind.Output, $"{Label} fault reset: turning it on clears a fault once its cause is gone");
            if (RunningTag is not null) yield return new(RunningTag, IoKind.Input, $"{Label} running: TRUE while its output frequency is above 0");
            if (AtSpeedTag is not null) yield return new(AtSpeedTag, IoKind.Input, $"{Label} at speed: TRUE once the frequency has reached the speed reference");
            if (FaultTag is not null) yield return new(FaultTag, IoKind.Input, $"{Label} faulted: TRUE while the drive has a fault");
            if (FrequencyTag is not null) yield return new(FrequencyTag, IoKind.Input, $"{Label} output frequency in Hz (an analog input)", "REAL");
        }
    }

    public override PlcValue? ReadInput(string tag) =>
        Is(tag, RunningTag) ? PlcValue.FromBool(Running)
        : Is(tag, AtSpeedTag) ? PlcValue.FromBool(AtSpeed)
        : Is(tag, FaultTag) ? PlcValue.FromBool(Faulted)
        : Is(tag, FrequencyTag) ? PlcValue.FromReal(Math.Round(Frequency, 2))
        : null;

    public override void WriteOutput(string tag, PlcValue value)
    {
        if (Is(tag, RunTag)) _run = value.AsBool;
        else if (Is(tag, SpeedRefTag)) _ref = value.AsReal;
        else if (Is(tag, ResetTag)) _reset = value.AsBool;
    }

    public override void Advance(long ms)
    {
        if (_reset && !_wasReset && Faulted && !Overload)
        {
            Faulted = false;
            _waitForRunOff = _run;
        }
        _wasReset = _reset;
        if (!_run) _waitForRunOff = false;
        if (Faulted) { Frequency = 0; return; } // coasts: the drive's output is off at once
        var target = _run && !_waitForRunOff ? Reference : 0;
        var up = MaxHz / Math.Max(0.01, AccelSeconds) * ms / 1000;
        var down = MaxHz / Math.Max(0.01, DecelSeconds) * ms / 1000;
        Frequency = target > Frequency ? Math.Min(target, Frequency + up) : Math.Max(target, Frequency - down);
    }

    public override PlcValue? Probe(string property) => property switch
    {
        "frequency" => PlcValue.FromReal(Frequency),
        "running" => PlcValue.FromBool(Running),
        "atspeed" => PlcValue.FromBool(AtSpeed),
        "faulted" => PlcValue.FromBool(Faulted),
        "rpm" => PlcValue.FromReal(Rpm),
        _ => null,
    };

    public override string StateText =>
        Faulted ? (Overload ? $"{Label}: FAULTED (overload): clear the overload first, then send a fault reset" : $"{Label}: FAULTED (overload cleared): waiting for a fault reset")
        : _waitForRunOff ? $"{Label}: reset, waiting for Run to go off and on again"
        : $"{Label}: {Frequency.ToString("0.0", CultureInfo.InvariantCulture)} Hz, about {Rpm.ToString("0", CultureInfo.InvariantCulture)} rpm" +
          (AtSpeed ? " (at speed)" : Running ? (Frequency < Reference ? " (speeding up)" : " (slowing down)") : " (stopped)");
}

/// <summary>One message of an HMI's multistate indicator: the number the PLC sends, and the words the screen shows for it.</summary>
public sealed class HmiState
{
    public int Value { get; set; }
    public string Text { get; set; } = "";
    /// <summary>"normal" (grey, the usual state), "running" (lit), "alarm" (red: needs the operator).</summary>
    public string Style { get; set; } = "normal";
}

/// <summary>
/// An HMI's multistate indicator: the PLC sends a number (a status code, an INT output) and the screen shows the words for it.
/// The PLC never sends text: the HMI holds the messages, as FactoryTalk View's multistate indicators and PanelView messages do.
/// </summary>
public sealed class HmiIndicator : SceneComponent
{
    public string Tag { get; set; } = "";
    public List<HmiState> States { get; set; } = [];
    public double Width { get; set; } = 220;

    [JsonIgnore] public long Code { get; private set; }

    public override IEnumerable<IoPoint> Points =>
        [new(Tag, IoKind.Output, $"{Label} on the HMI: shows the message for the number sent: " + string.Join("; ", States.Select(s => $"{s.Value} = {s.Text}")), "INT")];

    public override void WriteOutput(string tag, PlcValue value)
    {
        if (Is(tag, Tag)) Code = value.AsLong;
    }

    [JsonIgnore] public HmiState? Current => States.FirstOrDefault(s => s.Value == Code);
    [JsonIgnore] public string Shown => Current?.Text ?? $"No message for {Code} on this screen (the PLC sent a number the HMI does not know)";
    public override PlcValue? Probe(string property) => property == "value" ? PlcValue.FromDInt(Code) : null;
    public override string StateText => $"{Label} (HMI): {Shown}";
}

/// <summary>
/// A device on the network (a remote I/O rack, another PLC) that toggles a heartbeat bit every <see cref="PeriodMs"/> while the
/// link is up. Operating it unplugs the cable: the bit stops changing and holds its last value, as a lost connection's data does.
/// </summary>
public sealed class Heartbeat : SceneComponent, IOperatorInput
{
    public string Tag { get; set; } = "";
    public int PeriodMs { get; set; } = 500;
    public bool Unplugged { get; set; }

    private long _ms;
    [JsonIgnore] public bool Bit { get; private set; }
    [JsonIgnore] public bool Active => Unplugged;
    [JsonIgnore] public bool Momentary => false;
    public void Operate(bool active) => Unplugged = active;

    public override IEnumerable<IoPoint> Points =>
        [new(Tag, IoKind.Input, $"{Label} heartbeat: changes every {PeriodMs / 1000.0:0.0##} s while the network link is up; stops changing when it is lost")];

    public override PlcValue? ReadInput(string tag) => Is(tag, Tag) ? PlcValue.FromBool(Bit) : null;

    public override void Advance(long ms)
    {
        if (Unplugged) return;
        _ms += ms;
        while (_ms >= PeriodMs) { _ms -= PeriodMs; Bit = !Bit; }
    }

    public override PlcValue? Probe(string property) => property == "connected" ? PlcValue.FromBool(!Unplugged) : null;
    public override string StateText => $"{Label}: {(Unplugged ? "CABLE UNPLUGGED (heartbeat stopped)" : "connected")}, heartbeat {(Bit ? "1" : "0")}";
}

/// <summary>
/// A guard door with a two-channel interlock switch: both contacts are closed (TRUE) while the guard is shut and open when it is
/// opened, so the two channels should always agree. A fault on one channel (<c>GuardB:shorted</c>) makes them disagree, which a
/// safety relay (or the monitoring logic of the exercise) must catch. Operating it opens the guard.
/// </summary>
public sealed class GuardDoor : SceneComponent, IOperatorInput
{
    public string ChannelATag { get; set; } = "";
    public string ChannelBTag { get; set; } = "";
    public bool Open { get; set; }
    /// <summary>Channel B shorted by hand (a wiring fault to try): it reads TRUE whatever the guard does.</summary>
    public bool ChannelBShorted { get; set; }

    [JsonIgnore] public bool Active => Open;
    [JsonIgnore] public bool Momentary => false;
    public void Operate(bool active) => Open = active;

    public override IEnumerable<IoPoint> Points =>
    [
        new(ChannelATag, IoKind.Input, $"{Label} switch, channel A: TRUE while the guard is shut"),
        new(ChannelBTag, IoKind.Input, $"{Label} switch, channel B: TRUE while the guard is shut (should always agree with A)"),
    ];

    public override PlcValue? ReadInput(string tag) =>
        Is(tag, ChannelATag) ? PlcValue.FromBool(!Open) : Is(tag, ChannelBTag) ? PlcValue.FromBool(ChannelBShorted || !Open) : null;

    public override PlcValue? Probe(string property) => property == "open" ? PlcValue.FromBool(Open) : null;

    private string Channel(string tag) => (Owner?.ReadInput(tag) ?? ReadInput(tag))?.AsBool == true ? "closed (TRUE)" : "open (FALSE)";

    public override string StateText =>
        $"{Label}: {(Open ? "OPEN" : "shut")}; channel A {Channel(ChannelATag)}, channel B {Channel(ChannelBTag)}" +
        (ChannelBShorted ? " (channel B shorted by hand)" : "");
}
