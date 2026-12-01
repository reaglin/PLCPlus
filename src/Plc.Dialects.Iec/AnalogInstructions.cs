using Plc.Engine;

namespace Plc.Dialects.Iec;

// Module 9's instructions: scaling, a limit test and a PID loop. IEC 61131-3 does not standardise these, so PLC+ uses the
// Allen-Bradley ones, as on the lab's PLC (Ron, D10): SCP (Scale with Parameters), LIM (Limit Test) and PID. Their
// behaviour is pinned by tests against worked-out answers (Plc.Engine.Tests, AnalogTests).

/// <summary>
/// SCP, Scale with Parameters (Allen-Bradley): turns a value from one range into another along a straight line, such as raw
/// counts 4000–20000 into 0–100 %. It does not stop at the ends: a value outside the input range gives one outside the scaled range.
/// </summary>
internal sealed class Scp : InstructionBase
{
    public override string Name => "SCP";
    public override IReadOnlyList<OperandSpec> Operands { get; } =
    [
        In("IN", OperandKind.Number, "the value to scale: a tag, such as the raw count from an analog input."),
        In("INMIN", OperandKind.Number, "the input value at the bottom of the range, such as 4000 (4 mA)."),
        In("INMAX", OperandKind.Number, "the input value at the top of the range, such as 20000 (20 mA)."),
        In("SCMIN", OperandKind.Number, "what the bottom of the range means, such as 0.0 (an empty tank)."),
        In("SCMAX", OperandKind.Number, "what the top of the range means, such as 100.0 (a full tank)."),
        Out("OUT", OperandKind.Number, "the tag that receives the scaled value (a REAL keeps the decimals)."),
    ];
    public override string Summary => "While power flows in, scales IN from the range INMIN–INMAX to SCMIN–SCMAX along a straight line and puts the result in OUT.";

    public override bool Execute(InstructionContext c, bool powerIn)
    {
        if (!powerIn) return false;
        var x = c.Read("IN").AsReal;
        var x1 = c.Read("INMIN").AsReal;
        var x2 = c.Read("INMAX").AsReal;
        var y1 = c.Read("SCMIN").AsReal;
        var y2 = c.Read("SCMAX").AsReal;
        if (x2 == x1) c.Fault(FaultKind.Math, "SCP's INMIN and INMAX are the same, so there is no range to scale from (it would divide by zero).");
        c.Write("OUT", PlcValue.FromReal((x - x1) * (y2 - y1) / (x2 - x1) + y1));
        return true;
    }
}

/// <summary>
/// LIM, Limit Test (Allen-Bradley): passes power while TEST is between LOW and HIGH, the ends included. With LOW above HIGH it
/// passes power while TEST is outside the gap between them (at or above LOW, or at or below HIGH).
/// </summary>
internal sealed class Lim : InstructionBase
{
    public override string Name => "LIM";
    public override IReadOnlyList<OperandSpec> Operands { get; } =
    [
        In("LOW", OperandKind.Number, "the low limit."),
        In("TEST", OperandKind.Number, "the value to test: a tag or a number."),
        In("HIGH", OperandKind.Number, "the high limit."),
    ];
    public override string Summary => "Passes power while TEST is from LOW to HIGH, the ends included (with LOW above HIGH: while TEST is outside the gap between them).";

    public override bool Execute(InstructionContext c, bool powerIn)
    {
        if (!powerIn) return false;
        var low = c.Read("LOW").AsReal;
        var test = c.Read("TEST").AsReal;
        var high = c.Read("HIGH").AsReal;
        return low <= high ? test >= low && test <= high : test >= low || test <= high;
    }
}

/// <summary>
/// PID: a feedback controller, in the dependent (ISA) form of the Allen-Bradley PID instruction:
/// CV = KP × (E + (1/TI)∫E dt − TD × dPV/dt) (the derivative on the PV; + TD × dPV/dt when DIRECT), with E = SP − PV (reverse acting, the default: more output raises the PV, as a
/// heater or a fill valve does) or E = PV − SP with DIRECT (more output lowers the PV, as a cooler or a drain does).
/// The derivative acts on the PV, not the error, so a change of SP does not kick the output. CV stays between CVMIN and
/// CVMAX (0 and 100 % unless set), and the integral stops growing while CV is held at a limit (anti-windup). With MAN the
/// output is MANCV and the integral follows it, so going back to automatic does not bump the output. TI of T#0s turns the
/// integral off (P only, or PD). It works on the simulated clock: the time between two runs is the scan time.
/// </summary>
internal sealed class Pid : InstructionBase
{
    public override string Name => "PID";
    public override string? FunctionBlockType => "PID";
    public override IReadOnlyList<OperandSpec> Operands { get; } =
    [
        In("PV", OperandKind.Number, "the process variable: what is measured, in engineering units (such as the level in %)."),
        In("SP", OperandKind.Number, "the set point: where the PV should be, in the same units."),
        In("KP", OperandKind.Number, "the controller gain: how much CV changes for each unit of error. Start small, such as 1.0."),
        In("TI", OperandKind.Time, "the integral (reset) time, such as T#10s: the shorter, the faster the integral removes the error. T#0s turns it off.", required: false),
        In("TD", OperandKind.Time, "the derivative time, such as T#1s. Leave it out (or T#0s) for no derivative, which most loops use.", required: false),
        In("CVMIN", OperandKind.Number, "the lowest output (0.0 if left out).", required: false),
        In("CVMAX", OperandKind.Number, "the highest output (100.0 if left out).", required: false),
        In("MAN", OperandKind.Bool, "TRUE for manual: CV is MANCV, and the loop does not control.", required: false),
        In("MANCV", OperandKind.Number, "the output in manual, such as 30.0.", required: false),
        In("DIRECT", OperandKind.Bool, "TRUE when more output lowers the PV (a cooler, a drain); leave it out when more output raises the PV (a heater, a fill valve).", required: false),
        Out("CV", OperandKind.Number, "the tag that receives the control variable, the output to the valve or heater (a REAL)."),
    ];
    public override IReadOnlyList<MemberSpec> Members { get; } =
    [
        new("PV", DataType.Real, "The process variable it last read."),
        new("SP", DataType.Real, "The set point it last read."),
        new("E", DataType.Real, "The error: SP − PV (or PV − SP when DIRECT)."),
        new("P", DataType.Real, "The proportional part of CV: KP × E."),
        new("I", DataType.Real, "The integral part of CV, built up over time while there is an error."),
        new("D", DataType.Real, "The derivative part of CV, from how fast the PV is changing."),
        new("CV", DataType.Real, "The output: P + I + D, kept between CVMIN and CVMAX."),
    ];
    public override string Summary => "PID loop: works out the output CV from the error between the set point SP and the measured PV, with gain KP, integral time TI and derivative time TD.";

    public override bool Execute(InstructionContext c, bool powerIn)
    {
        var fb = Fb(c);
        if (!powerIn)
        {
            fb.Set("_off", PlcValue.True); // on again, it starts afresh: the time it was off is not integrated
            return false;
        }
        var pv = c.Read("PV").AsReal;
        var sp = c.Read("SP").AsReal;
        var kp = c.Read("KP").AsReal;
        var ti = c.ReadOr("TI", PlcValue.FromTime(0)).AsLong / 1000.0;
        var td = c.ReadOr("TD", PlcValue.FromTime(0)).AsLong / 1000.0;
        var min = c.ReadOr("CVMIN", PlcValue.FromReal(0)).AsReal;
        var max = c.ReadOr("CVMAX", PlcValue.FromReal(100)).AsReal;
        var manual = c.ReadOr("MAN", PlcValue.False).AsBool;
        var direct = c.ReadOr("DIRECT", PlcValue.False).AsBool;
        if (max < min) c.Fault(FaultKind.Configuration, "The PID's CVMAX is below its CVMIN: set the lowest output first, then the highest.");

        var first = !fb.Members.ContainsKey("_last") || fb.Get("_off", PlcValue.False).AsBool;
        var dt = first ? 0 : (c.NowMs - fb.Get("_last", PlcValue.FromTime(0)).I) / 1000.0;
        var e = direct ? pv - sp : sp - pv;
        var p = kp * e;
        var i = fb.Get("I", PlcValue.FromReal(0)).R;
        double d = 0;
        if (!first && dt > 0 && td > 0)
        {
            var change = pv - fb.Get("_prevPv", PlcValue.FromReal(pv)).R;
            d = kp * td * (direct ? change : -change) / dt;
        }

        double cv;
        if (manual)
        {
            cv = Math.Clamp(c.ReadOr("MANCV", PlcValue.FromReal(fb.Get("CV", PlcValue.FromReal(min)).R)).AsReal, min, max);
            i = cv - p - d; // bumpless: back in automatic, P + I + D starts where manual left CV
        }
        else
        {
            if (ti > 0 && dt > 0)
            {
                var step = kp * e * dt / ti;
                var trial = p + i + step + d;
                // Anti-windup: while CV is held at a limit, the integral does not grow further past it.
                if (!(trial > max && step > 0) && !(trial < min && step < 0)) i += step;
            }
            cv = Math.Clamp(p + i + d, min, max);
        }

        fb.Set("PV", PlcValue.FromReal(pv));
        fb.Set("SP", PlcValue.FromReal(sp));
        fb.Set("E", PlcValue.FromReal(e));
        fb.Set("P", PlcValue.FromReal(p));
        fb.Set("I", PlcValue.FromReal(i));
        fb.Set("D", PlcValue.FromReal(d));
        fb.Set("CV", PlcValue.FromReal(cv));
        fb.Set("_last", PlcValue.FromTime(c.NowMs));
        fb.Set("_prevPv", PlcValue.FromReal(pv));
        fb.Set("_off", PlcValue.False);
        c.Write("CV", PlcValue.FromReal(cv));
        return true;
    }
}
