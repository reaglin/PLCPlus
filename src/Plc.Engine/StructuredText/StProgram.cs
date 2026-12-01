using System.Globalization;
using System.Runtime.CompilerServices;

namespace Plc.Engine.StructuredText;

/// <summary>
/// The Structured Text units of a project: reading them (cached by their text), the function blocks and variables they
/// declare, and the check that runs before they may run (every name known, every value of the right kind).
/// </summary>
public static class StProgram
{
    private sealed record Parsed(string Text, StUnit? Unit, StSyntaxException? Error);
    private static readonly ConditionalWeakTable<ProgramUnit, Parsed> Cache = new();

    /// <summary>The unit read, or null with the first mistake in its text.</summary>
    public static StUnit? Parse(ProgramUnit unit, out StSyntaxException? error)
    {
        var text = unit.Text ?? "";
        if (Cache.TryGetValue(unit, out var p) && p.Text == text)
        {
            error = p.Error;
            return p.Unit;
        }
        StUnit? parsed = null;
        error = null;
        try
        {
            parsed = StParser.Parse(text);
        }
        catch (StSyntaxException ex)
        {
            error = ex;
        }
        Cache.AddOrUpdate(unit, new Parsed(text, parsed, error));
        return parsed;
    }

    private static IEnumerable<StUnit> Units(PlcProject project)
    {
        foreach (var u in project.Programs.Where(u => u.IsStructuredText))
            if (Parse(u, out _) is { } st) yield return st;
    }

    /// <summary>Every FUNCTION_BLOCK the project's Structured Text declares.</summary>
    public static IEnumerable<StFunctionBlock> FunctionBlocks(PlcProject project) => Units(project).SelectMany(u => u.FunctionBlocks);

    /// <summary>The tags the project's Structured Text declares in its VAR blocks (memory, not wired to the machine).</summary>
    public static IEnumerable<TagDeclaration> Declarations(PlcProject project) =>
        Units(project).SelectMany(u => u.Variables).Select(v => new TagDeclaration { Name = v.Name, Type = v.Type, Initial = v.Initial, Comment = $"declared in VAR, line {v.Line}" });

    /// <summary>The project's tags and the tags its Structured Text declares.</summary>
    public static IReadOnlyList<TagDeclaration> AllTags(PlcProject project) => [.. project.Tags, .. Declarations(project)];

    /// <summary>The built-in blocks (TON, CTU, PID, …) the project's Structured Text calls, by type, for a challenge's required instructions.</summary>
    public static IReadOnlySet<string> BlocksCalled(PlcProject project, IDialect dialect)
    {
        var types = new TypeSystem(project, dialect);
        var roots = new Dictionary<string, TypeRef>(StringComparer.OrdinalIgnoreCase);
        foreach (var t in AllTags(project))
            if (types.Parse(t.Type, out _) is { } tr) roots[t.Name] = tr;
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var unit in Units(project))
        {
            void Walk(IEnumerable<StStmt> body, Func<string, TypeRef?> lookup)
            {
                foreach (var s in body)
                {
                    switch (s)
                    {
                        case StBlockCall c:
                            if (lookup(c.Instance.Root) is { } t)
                            {
                                foreach (var seg in c.Instance.Segments.Skip(1))
                                    t = t is TypeRef.UserBlock ub && ub.Definition.Find(seg.Name) is { } v ? types.Parse(v.Type, out _) : null;
                                if (t is TypeRef.FunctionBlock f) used.Add(f.Name);
                                else if (t is TypeRef.UserBlock u) used.Add(u.Definition.Name);
                            }
                            break;
                        case StIf i: foreach (var (_, b) in i.Branches) Walk(b, lookup); if (i.Else is not null) Walk(i.Else, lookup); break;
                        case StCase cs: foreach (var a in cs.Arms) Walk(a.Body, lookup); if (cs.Else is not null) Walk(cs.Else, lookup); break;
                        case StFor f: Walk(f.Body, lookup); break;
                        case StWhile w: Walk(w.Body, lookup); break;
                        case StRepeat r: Walk(r.Body, lookup); break;
                    }
                }
            }
            Walk(unit.Body, n => roots.GetValueOrDefault(n));
            foreach (var fb in unit.FunctionBlocks)
                Walk(fb.Body, n => fb.Find(n) is { } v ? types.Parse(v.Type, out _) : null);
        }
        return used;
    }

    /// <summary>Checks one Structured Text unit, adding what is wrong to <paramref name="list"/>.</summary>
    internal static void Check(ProgramUnit unit, TypeSystem types, IDialect dialect, IReadOnlyDictionary<string, TypeRef> roots,
        IReadOnlyDictionary<string, TagDeclaration> tags, List<Diagnostic> list)
    {
        var st = Parse(unit, out var error);
        if (st is null)
        {
            list.Add(new Diagnostic(Severity.Error, unit.Name, error!.Line, "st", error.Message + " (Fix this one first: there may be more after it.)"));
            return;
        }
        foreach (var fb in st.FunctionBlocks)
        {
            if (PlcValue.TryParseType(fb.Name, out _) || dialect.Find(fb.Name) is not null)
                list.Add(new(Severity.Error, unit.Name, fb.Line, "st", $"'{fb.Name}' is already the name of a type or instruction: give your function block another name."));
            if (st.FunctionBlocks.Count(f => f.Name.Equals(fb.Name, StringComparison.OrdinalIgnoreCase)) > 1)
                list.Add(new(Severity.Error, unit.Name, fb.Line, "st", $"There are two function blocks called {fb.Name}."));
            foreach (var group in fb.Variables.GroupBy(v => v.Name, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1))
                list.Add(new(Severity.Error, unit.Name, group.Last().Line, "st", $"{fb.Name} declares {group.Key} twice."));
            foreach (var v in fb.Variables)
                if (types.Parse(v.Type, out var typeError) is null)
                    list.Add(new(Severity.Error, unit.Name, v.Line, "st", $"{fb.Name}, {v.Name}: {typeError}"));
            var scope = fb.Variables.Where(v => types.Parse(v.Type, out _) is not null)
                .ToDictionary(v => v.Name, v => types.Parse(v.Type, out _)!, StringComparer.OrdinalIgnoreCase);
            new StChecker(unit.Name, types, dialect, list, n => scope.GetValueOrDefault(n), _ => null, fb.Name).Block(fb.Body);
        }
        new StChecker(unit.Name, types, dialect, list, n => roots.GetValueOrDefault(n), n => tags.GetValueOrDefault(n), null).Block(st.Body);
    }
}

internal enum StKind { Bool, Whole, Real, Time, Unknown }

/// <summary>The check before a Structured Text unit runs: names, kinds of value, block calls, loops. One sentence per problem.</summary>
internal sealed class StChecker(string program, TypeSystem types, IDialect dialect, List<Diagnostic> list,
    Func<string, TypeRef?> lookup, Func<string, TagDeclaration?> tag, string? block)
{
    private int _loops;

    private void Error(int line, string message) => list.Add(new Diagnostic(Severity.Error, program, line, "st", message));
    private void Warn(int line, string message) => list.Add(new Diagnostic(Severity.Warning, program, line, "st", message));

    public void Block(IEnumerable<StStmt> body)
    {
        foreach (var s in body) Statement(s);
    }

    private void Statement(StStmt s)
    {
        switch (s)
        {
            case StAssign a:
            {
                var target = TypeOf(a.Target, write: true);
                var value = Kind(a.Value);
                if (target is TypeRef.Elementary e && value != StKind.Unknown)
                {
                    var want = KindOf(e.Type);
                    if (want == StKind.Bool && value != StKind.Bool)
                        Error(a.Line, $"{a.Target} is BOOL, so it takes TRUE, FALSE or a condition (such as Level > 80.0), not a number.");
                    else if (want != StKind.Bool && value == StKind.Bool)
                        Error(a.Line, $"{a.Target} is {e.Type.ToString().ToUpperInvariant()}, a number, so it cannot take TRUE or FALSE. To set a number from a condition, use IF … THEN.");
                    else if (want == StKind.Time && value != StKind.Time)
                        Error(a.Line, $"{a.Target} is a TIME: give it a time such as T#5s.");
                    else if (want is StKind.Whole or StKind.Real && value == StKind.Time)
                        Error(a.Line, $"{a.Target} is a number and the value is a TIME: use TIME_TO_DINT(…) to get its milliseconds.");
                }
                break;
            }
            case StBlockCall c:
                Call(c);
                break;
            case StIf i:
                foreach (var (cond, body) in i.Branches)
                {
                    Condition(cond, "IF");
                    Block(body);
                }
                if (i.Else is not null) Block(i.Else);
                break;
            case StCase c:
            {
                var k = Kind(c.Selector);
                if (k is not (StKind.Whole or StKind.Unknown))
                    Error(c.Line, "CASE chooses by a whole number (INT or DINT), such as a step number or a recipe number.");
                var seen = new List<(long, long)>();
                foreach (var arm in c.Arms)
                {
                    foreach (var (lo, hi) in arm.Labels)
                    {
                        if (seen.Any(r => lo <= r.Item2 && hi >= r.Item1))
                            Warn(c.Line, $"The CASE value {(lo == hi ? lo.ToString(CultureInfo.InvariantCulture) : $"{lo}..{hi}")} is listed twice: only the first one is ever used.");
                        seen.Add((lo, hi));
                    }
                    Block(arm.Body);
                }
                if (c.Else is not null) Block(c.Else);
                break;
            }
            case StFor f:
            {
                var t = TypeOf(f.Counter, write: true);
                if (t is TypeRef.Elementary e && KindOf(e.Type) != StKind.Whole)
                    Error(f.Line, $"A FOR loop counts with a whole number: {f.Counter} must be INT or DINT.");
                foreach (var (x, what) in new[] { (f.From, "first value"), (f.To, "last value"), (f.By, "step (BY)") })
                    if (x is not null && Kind(x) is not (StKind.Whole or StKind.Unknown))
                        Error(f.Line, $"The FOR loop's {what} must be a whole number.");
                _loops++;
                Block(f.Body);
                _loops--;
                break;
            }
            case StWhile w:
                Condition(w.Condition, "WHILE");
                _loops++;
                Block(w.Body);
                _loops--;
                break;
            case StRepeat r:
                _loops++;
                Block(r.Body);
                _loops--;
                Condition(r.Until, "UNTIL");
                break;
            case StExit e:
                if (_loops == 0) Error(e.Line, "EXIT leaves a loop, but it is not inside FOR, WHILE or REPEAT.");
                break;
        }
    }

    private void Condition(StExpr e, string what)
    {
        var k = Kind(e);
        if (k is not (StKind.Bool or StKind.Unknown))
            Error(e.Line, $"The {what} condition must be TRUE or FALSE: compare the number, such as Level > 80.0, instead of using it alone.");
    }

    private void Call(StBlockCall c)
    {
        var t = TypeOf(c.Instance, write: false, call: true);
        switch (t)
        {
            case null:
                return;
            case TypeRef.FunctionBlock f:
            {
                var instruction = dialect.Find(f.Name)!;
                var power = instruction.PowerInput;
                foreach (var arg in c.Args)
                {
                    if (arg.Value is not null)
                    {
                        var isPower = power is not null && arg.Name.Equals(power, StringComparison.OrdinalIgnoreCase);
                        var spec = instruction.Operands.FirstOrDefault(o => o.Direction == OperandDirection.In && o.Name.Equals(arg.Name, StringComparison.OrdinalIgnoreCase));
                        if (!isPower && spec is null)
                        {
                            Error(c.Line, $"A {f.Name} has no input called {arg.Name}. Its inputs are {string.Join(", ", Inputs(instruction))}.");
                            continue;
                        }
                        var k = Kind(arg.Value);
                        var need = isPower ? OperandKind.Bool : spec!.Kind;
                        if (k != StKind.Unknown && !Fits(need, k))
                            Error(c.Line, $"{c.Instance}'s {arg.Name} needs {Describe(need)}.");
                    }
                    else
                    {
                        var isMember = instruction.Members.Any(m => m.Name.Equals(arg.Name, StringComparison.OrdinalIgnoreCase));
                        var isOut = instruction.Operands.Any(o => o.Direction == OperandDirection.Out && o.Name.Equals(arg.Name, StringComparison.OrdinalIgnoreCase));
                        if (!isMember && !isOut)
                            Error(c.Line, $"A {f.Name} has no output called {arg.Name}.");
                        TypeOf(arg.Output!, write: true);
                    }
                }
                if (power is not null && !c.Args.Any(a => a.Value is not null && a.Name.Equals(power, StringComparison.OrdinalIgnoreCase)))
                    Error(c.Line, $"{c.Instance} needs {power} := … : the condition that drives it (on a rung, the power flowing into the box). For example {c.Instance}({power} := Start, …);");
                foreach (var spec in instruction.Operands.Where(o => o.Direction == OperandDirection.In && o.Required))
                    if (!c.Args.Any(a => a.Value is not null && a.Name.Equals(spec.Name, StringComparison.OrdinalIgnoreCase)))
                        Error(c.Line, $"{c.Instance} needs {spec.Name} := … : {spec.Help}");
                break;
            }
            case TypeRef.UserBlock u:
                foreach (var arg in c.Args)
                {
                    var v = u.Definition.Find(arg.Name);
                    if (arg.Value is not null)
                    {
                        if (v is null || v.Kind != "VAR_INPUT")
                        {
                            Error(c.Line, $"{u.Definition.Name} has no input called {arg.Name}. Its inputs are {string.Join(", ", u.Definition.Inputs.Select(i => i.Name).DefaultIfEmpty("(none)"))}.");
                            continue;
                        }
                        var k = Kind(arg.Value);
                        if (types.Parse(v.Type, out _) is TypeRef.Elementary e && k != StKind.Unknown && (KindOf(e.Type) == StKind.Bool) != (k == StKind.Bool))
                            Error(c.Line, $"{u.Definition.Name}'s {arg.Name} is {v.Type.ToUpperInvariant()}: give it {(KindOf(e.Type) == StKind.Bool ? "TRUE, FALSE or a condition" : "a number")}.");
                    }
                    else
                    {
                        if (v is null || v.Kind != "VAR_OUTPUT")
                            Error(c.Line, $"{u.Definition.Name} has no output called {arg.Name}. Its outputs are {string.Join(", ", u.Definition.Outputs.Select(i => i.Name).DefaultIfEmpty("(none)"))}.");
                        TypeOf(arg.Output!, write: true);
                    }
                }
                break;
            default:
                Error(c.Line, $"{c.Instance} is not a timer, counter or function block, so it cannot be called with (…). To give it a value write {c.Instance} := …;");
                break;
        }
    }

    private static IEnumerable<string> Inputs(IInstruction i) =>
        (i.PowerInput is { } p ? [p] : Array.Empty<string>()).Concat(i.Operands.Where(o => o.Direction == OperandDirection.In).Select(o => o.Name));

    /// <summary>The type a variable refers to, reporting what is wrong with it; null if it cannot be worked out.</summary>
    private TypeRef? TypeOf(StVar v, bool write, bool call = false)
    {
        var root = lookup(v.Root);
        if (root is null)
        {
            Error(v.Line, block is not null
                ? $"'{v.Root}' is not one of {block}'s variables. Inside a function block use only its own inputs, outputs and VAR variables: pass anything else in as an input."
                : $"There is no tag called '{v.Root}'. Check the spelling against the machine's wiring (under the machine), or declare it in VAR … END_VAR at the top.");
            return null;
        }
        var type = root;
        var path = v.Root;
        var member = false;
        for (var i = 0; i < v.Segments.Count; i++)
        {
            var seg = v.Segments[i];
            if (i > 0)
            {
                switch (type)
                {
                    case TypeRef.Struct s:
                        var m = s.Definition.Members.FirstOrDefault(x => x.Name.Equals(seg.Name, StringComparison.OrdinalIgnoreCase));
                        if (m is null) { Error(v.Line, $"{path} ({s.Definition.Name}) has no member called {seg.Name}."); return null; }
                        type = types.Parse(m.Type, out _);
                        break;
                    case TypeRef.UserBlock u:
                        var uv = u.Definition.Find(seg.Name);
                        if (uv is null) { Error(v.Line, $"{path} ({u.Definition.Name}) has no variable called {seg.Name}."); return null; }
                        if (write && !call && uv.Kind == "VAR_OUTPUT")
                            Error(v.Line, $"{path}.{seg.Name} is an output of {u.Definition.Name}: only the block itself sets it.");
                        if (!call && uv.Kind == "VAR" && block is null)
                            Warn(v.Line, $"{path}.{seg.Name} is one of {u.Definition.Name}'s own variables; a program normally uses only a block's inputs and outputs.");
                        type = types.Parse(uv.Type, out _);
                        break;
                    case TypeRef.FunctionBlock f:
                        var spec = dialect.Find(f.Name)?.Members.FirstOrDefault(x => x.Name.Equals(seg.Name, StringComparison.OrdinalIgnoreCase));
                        if (spec is null)
                        {
                            Error(v.Line, $"A {f.Name} has no member called {seg.Name}. Its members are {string.Join(", ", dialect.Find(f.Name)?.Members.Select(x => x.Name) ?? [])}.");
                            return null;
                        }
                        member = true;
                        type = new TypeRef.Elementary(spec.Type);
                        break;
                    default:
                        Error(v.Line, $"{path} has no members, so {path}.{seg.Name} does not exist.");
                        return null;
                }
                if (type is null) return null;
                path += "." + seg.Name;
            }
            if (seg.Index is not null)
            {
                if (type is not TypeRef.Array a) { Error(v.Line, $"{path} is not an array, so it has no [index]."); return null; }
                var k = Kind(seg.Index);
                if (k is not (StKind.Whole or StKind.Unknown)) Error(v.Line, $"The index of {path}[…] must be a whole number.");
                if (seg.Index is StLiteral { Value: var lit } && lit.IsInteger && (lit.I < a.Low || lit.I > a.High))
                    Error(v.Line, $"{path}[{lit.I}] is outside the array: {path} has elements {a.Low} to {a.High}.");
                type = a.Element;
                path += "[…]";
            }
        }
        if (write && !call)
        {
            if (member) Error(v.Line, $"{v} belongs to a timer, counter or other block, which sets it itself: a program cannot write to it.");
            else if (type is not TypeRef.Elementary)
                Error(v.Line, $"{v} is a whole {Describe(type)}: give a value to one element or member of it.");
            if (v.Segments.Count == 1 && v.Segments[0].Index is null && tag(v.Root) is { Io: IoDirection.Input })
                Warn(v.Line, $"{v.Root} is an input: the next scan copies the machine's value over it, so writing it here has no lasting effect.");
        }
        return type;
    }

    private static string Describe(TypeRef? t) => t switch
    {
        TypeRef.Array => "array",
        TypeRef.Struct s => $"structure ({s.Definition.Name})",
        TypeRef.FunctionBlock f => f.Name,
        TypeRef.UserBlock u => $"function block ({u.Definition.Name})",
        _ => "value",
    };

    private static StKind KindOf(DataType t) => t switch
    {
        DataType.Bool => StKind.Bool,
        DataType.Int or DataType.DInt => StKind.Whole,
        DataType.Real => StKind.Real,
        _ => StKind.Time,
    };

    private static bool Fits(OperandKind need, StKind k) => need switch
    {
        OperandKind.Bool => k == StKind.Bool,
        OperandKind.Number => k is StKind.Whole or StKind.Real,
        OperandKind.Integer => k == StKind.Whole,
        OperandKind.Time => k == StKind.Time,
        _ => true,
    };

    private static string Describe(OperandKind kind) => kind switch
    {
        OperandKind.Bool => "TRUE, FALSE or a condition",
        OperandKind.Number => "a number",
        OperandKind.Integer => "a whole number",
        OperandKind.Time => "a time, such as T#2s",
        _ => "a value",
    };

    private static bool Numeric(StKind k) => k is StKind.Whole or StKind.Real;

    private static string KindWords(StKind k) => k switch
    {
        StKind.Bool => "TRUE/FALSE",
        StKind.Time => "a time",
        _ => "a number",
    };

    public StKind Kind(StExpr e)
    {
        switch (e)
        {
            case StLiteral l:
                return l.Value.Type switch { DataType.Bool => StKind.Bool, DataType.Real => StKind.Real, DataType.Time => StKind.Time, _ => StKind.Whole };
            case StVar v:
            {
                var t = TypeOf(v, write: false);
                if (t is TypeRef.Elementary el) return KindOf(el.Type);
                if (t is not null)
                    Error(v.Line, $"{v} is a whole {Describe(t)}, not one value. Use one of its {(t is TypeRef.Array ? "elements, such as " + v + "[0]" : "members, such as " + v + (t is TypeRef.FunctionBlock { Name: var n } && n.StartsWith('C') ? ".CV" : ".Q"))}.");
                return StKind.Unknown;
            }
            case StUnary u:
            {
                var k = Kind(u.Operand);
                if (k == StKind.Unknown) return k;
                if (u.Op == "NOT")
                {
                    if (k is StKind.Bool or StKind.Whole) return k;
                    Error(u.Line, "NOT turns TRUE into FALSE (or flips the bits of a whole number); it cannot be used on a REAL or a TIME.");
                    return StKind.Unknown;
                }
                if (k == StKind.Bool) { Error(u.Line, "A minus sign goes in front of a number, not TRUE or FALSE."); return StKind.Unknown; }
                return k;
            }
            case StBinary b:
            {
                var l = Kind(b.Left);
                var r = Kind(b.Right);
                if (l == StKind.Unknown || r == StKind.Unknown) return b.Op is "AND" or "OR" or "XOR" ? (l == StKind.Bool || r == StKind.Bool ? StKind.Bool : StKind.Unknown) : b.Op is "=" or "<>" or "<" or ">" or "<=" or ">=" ? StKind.Bool : StKind.Unknown;
                switch (b.Op)
                {
                    case "AND" or "OR" or "XOR":
                        if (l == StKind.Bool && r == StKind.Bool) return StKind.Bool;
                        if (l == StKind.Whole && r == StKind.Whole) return StKind.Whole;
                        Error(b.Line, $"{b.Op} joins two conditions (TRUE or FALSE). To test a number, compare it first, such as (Level > 80.0) {b.Op} Pump.");
                        return StKind.Unknown;
                    case "=" or "<>":
                        if (l == r || Numeric(l) && Numeric(r)) return StKind.Bool;
                        Error(b.Line, $"{b.Op} here compares {KindWords(l)} with {KindWords(r)}: they are different kinds of value, so they cannot be compared. Compare a number with a number, a time with a time, TRUE/FALSE with TRUE/FALSE.");
                        return StKind.Unknown;
                    case "<" or ">" or "<=" or ">=":
                        if (Numeric(l) && Numeric(r) || l == StKind.Time && r == StKind.Time) return StKind.Bool;
                        Error(b.Line, l == StKind.Bool || r == StKind.Bool
                            ? $"{b.Op} compares numbers or times, not TRUE or FALSE."
                            : "A number cannot be compared with a time. Compare a time with a time, such as T1.ET >= T#2s.");
                        return StKind.Unknown;
                    case "+" or "-":
                        if (Numeric(l) && Numeric(r)) return l == StKind.Real || r == StKind.Real ? StKind.Real : StKind.Whole;
                        if (l == StKind.Time && r == StKind.Time) return StKind.Time;
                        Error(b.Line, l == StKind.Bool || r == StKind.Bool ? $"{b.Op} works on numbers, not TRUE or FALSE: to combine conditions use AND or OR." : "A time and a number cannot be added: add a time to a time (T#2s + T#500ms).");
                        return StKind.Unknown;
                    case "*" or "/":
                        if (Numeric(l) && Numeric(r)) return l == StKind.Real || r == StKind.Real ? StKind.Real : StKind.Whole;
                        if (l == StKind.Time && r == StKind.Whole) return StKind.Time;
                        Error(b.Line, $"{(b.Op == "*" ? "*" : "/")} works on numbers.");
                        return StKind.Unknown;
                    case "MOD":
                        if (l == StKind.Whole && r == StKind.Whole) return StKind.Whole;
                        Error(b.Line, "MOD works on whole numbers (INT or DINT).");
                        return StKind.Unknown;
                    default: // **
                        if (Numeric(l) && Numeric(r)) return StKind.Real;
                        Error(b.Line, "** (a power) works on numbers.");
                        return StKind.Unknown;
                }
            }
            case StCallExpr c:
                return Function(c);
            default:
                return StKind.Unknown;
        }
    }

    private StKind Function(StCallExpr c)
    {
        var kinds = c.Args.Select(Kind).ToList();
        bool Count(int n)
        {
            if (c.Args.Count == n) return true;
            Error(c.Line, $"{c.Function} takes {n} value{(n == 1 ? "" : "s")}, not {c.Args.Count}.");
            return false;
        }
        bool AllNumeric()
        {
            if (kinds.All(k => Numeric(k) || k == StKind.Unknown)) return true;
            Error(c.Line, $"{c.Function} works on numbers.");
            return false;
        }
        StKind Widest() => kinds.Contains(StKind.Real) ? StKind.Real : StKind.Whole;
        switch (c.Function)
        {
            case "ABS": return Count(1) && AllNumeric() ? Widest() : StKind.Unknown;
            case "SQRT": return Count(1) && AllNumeric() ? StKind.Real : StKind.Unknown;
            case "EXPT": return Count(2) && AllNumeric() ? StKind.Real : StKind.Unknown;
            case "TRUNC": return Count(1) && AllNumeric() ? StKind.Whole : StKind.Unknown;
            case "MIN" or "MAX":
                if (c.Args.Count < 2) { Error(c.Line, $"{c.Function} takes two or more values."); return StKind.Unknown; }
                return kinds.All(k => k is StKind.Time or StKind.Unknown) ? StKind.Time : AllNumeric() ? Widest() : StKind.Unknown;
            case "LIMIT": return Count(3) && AllNumeric() ? Widest() : StKind.Unknown;
            case "SEL":
                if (!Count(3)) return StKind.Unknown;
                if (kinds[0] is not (StKind.Bool or StKind.Unknown)) Error(c.Line, "SEL's first value chooses: it must be TRUE or FALSE (SEL(G, IN0, IN1) gives IN1 when G is TRUE).");
                return kinds[1] == StKind.Unknown ? kinds[2] : kinds[1];
            default:
            {
                // Conversions: X_TO_Y.
                if (!Count(1)) return StKind.Unknown;
                var parts = c.Function.Split("_TO_");
                var from = parts[0] switch { "BOOL" => StKind.Bool, "REAL" => StKind.Real, "TIME" => StKind.Time, _ => StKind.Whole };
                if (kinds[0] != StKind.Unknown && kinds[0] != from && !(Numeric(kinds[0]) && Numeric(from)))
                    Error(c.Line, $"{c.Function} converts a {parts[0]}; this value is not one.");
                return parts[1] switch { "BOOL" => StKind.Bool, "REAL" => StKind.Real, "TIME" => StKind.Time, _ => StKind.Whole };
            }
        }
    }
}

/// <summary>
/// Runs Structured Text, one statement after another, on the PLC's tags. Loops are counted: more than 100,000 times
/// round in one scan stops the PLC with a watchdog fault, as a real PLC's watchdog stops a scan that never ends.
/// </summary>
internal sealed class StExecutor(PlcRuntime runtime, IDialect dialect, TypeSystem types)
{
    public const long MaxLoops = 100_000;

    private enum Flow { Next, Exit, Return }

    private long _loops;

    /// <summary>The line of the statement running (or last run), for a fault's place.</summary>
    public int Line { get; private set; }

    /// <summary>The learner's function block instances: path → definition.</summary>
    public Dictionary<string, StFunctionBlock> Blocks { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void Run(StUnit unit)
    {
        _loops = 0;
        Exec(unit.Body, null);
    }

    private Flow Exec(List<StStmt> body, string? scope)
    {
        foreach (var s in body)
        {
            Line = s.Line;
            var flow = Statement(s, scope);
            if (flow != Flow.Next) return flow;
        }
        return Flow.Next;
    }

    private Flow Statement(StStmt s, string? scope)
    {
        switch (s)
        {
            case StAssign a:
                runtime.Write(Path(a.Target, scope), Eval(a.Value, scope));
                return Flow.Next;
            case StBlockCall c:
                Call(c, scope);
                return Flow.Next;
            case StIf i:
                foreach (var (cond, branch) in i.Branches)
                    if (Eval(cond, scope).AsBool) return Exec(branch, scope);
                return i.Else is null ? Flow.Next : Exec(i.Else, scope);
            case StCase c:
            {
                var v = Eval(c.Selector, scope).AsLong;
                foreach (var arm in c.Arms)
                    if (arm.Labels.Any(r => v >= r.Low && v <= r.High)) return Exec(arm.Body, scope);
                return c.Else is null ? Flow.Next : Exec(c.Else, scope);
            }
            case StFor f:
            {
                var counter = Path(f.Counter, scope);
                var from = Eval(f.From, scope).AsLong;
                var to = Eval(f.To, scope).AsLong;
                var by = f.By is null ? 1 : Eval(f.By, scope).AsLong;
                if (by == 0) throw new PlcFaultException(FaultKind.Watchdog, $"The FOR loop on line {f.Line} counts BY 0, so it would never end. The PLC stopped.");
                runtime.Write(counter, PlcValue.FromDInt(from));
                while (true)
                {
                    var i = runtime.Read(counter).AsLong;
                    if (by > 0 ? i > to : i < to) break;
                    Count(f.Line);
                    var flow = Exec(f.Body, scope);
                    if (flow == Flow.Exit) break;
                    if (flow == Flow.Return) return flow;
                    runtime.Write(counter, PlcValue.FromDInt(runtime.Read(counter).AsLong + by));
                    Line = f.Line;
                }
                return Flow.Next;
            }
            case StWhile w:
                while (Eval(w.Condition, scope).AsBool)
                {
                    Count(w.Line);
                    var flow = Exec(w.Body, scope);
                    if (flow == Flow.Exit) break;
                    if (flow == Flow.Return) return flow;
                    Line = w.Line;
                }
                return Flow.Next;
            case StRepeat r:
                while (true)
                {
                    Count(r.Line);
                    var flow = Exec(r.Body, scope);
                    if (flow == Flow.Exit) break;
                    if (flow == Flow.Return) return flow;
                    Line = r.Line;
                    if (Eval(r.Until, scope).AsBool) break;
                }
                return Flow.Next;
            case StExit:
                return Flow.Exit;
            case StReturn:
                return Flow.Return;
            default:
                return Flow.Next;
        }
    }

    private void Count(int line)
    {
        if (++_loops > MaxLoops)
            throw new PlcFaultException(FaultKind.Watchdog,
                $"The loop on line {line} went round more than {MaxLoops:N0} times in one scan, so the scan took too long and the PLC stopped, as a real PLC's watchdog stops it. Make sure the loop's condition becomes FALSE.");
    }

    private void Call(StBlockCall c, string? scope)
    {
        var path = Path(c.Instance, scope);
        if (runtime.InstanceOf(path) is { } instance)
        {
            var instruction = dialect.Find(instance.Type)!;
            var values = new Dictionary<string, PlcValue>(StringComparer.OrdinalIgnoreCase);
            var targets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var arg in c.Args)
                if (arg.Value is not null) values[arg.Name] = Eval(arg.Value, scope);
            foreach (var arg in c.Args.Where(a => a.Output is not null && instruction.Operands.Any(o => o.Name.Equals(a.Name, StringComparison.OrdinalIgnoreCase))))
                targets[arg.Name] = Path(arg.Output!, scope);
            var power = instruction.PowerInput is { } p ? values.GetValueOrDefault(p, PlcValue.False).AsBool : true;
            var context = new InstructionContext(runtime, instruction.Name, instance,
                op => values.TryGetValue(op, out var v) ? v : null,
                op => targets.TryGetValue(op, out var t) ? t : null);
            instruction.Execute(context, power);
            foreach (var arg in c.Args.Where(a => a.Output is not null && !targets.ContainsKey(a.Name)))
                runtime.Write(Path(arg.Output!, scope), runtime.Read($"{path}.{arg.Name}"));
            return;
        }
        if (Blocks.TryGetValue(path, out var def))
        {
            foreach (var arg in c.Args.Where(a => a.Value is not null))
                runtime.Write($"{path}.{arg.Name}", Eval(arg.Value!, scope));
            var line = Line;
            Exec(def.Body, path);
            Line = line;
            foreach (var arg in c.Args.Where(a => a.Output is not null))
                runtime.Write(Path(arg.Output!, scope), runtime.Read($"{path}.{arg.Name}"));
            return;
        }
        throw new PlcFaultException(FaultKind.Configuration, $"{c.Instance} cannot be called: it is not a timer, counter or function block.");
    }

    /// <summary>The stored name of a variable, its indexes worked out: Levels[i] becomes Levels[3].</summary>
    private string Path(StVar v, string? scope)
    {
        var parts = new System.Text.StringBuilder();
        if (scope is not null) parts.Append(scope).Append('.');
        for (var i = 0; i < v.Segments.Count; i++)
        {
            if (i > 0) parts.Append('.');
            parts.Append(v.Segments[i].Name);
            if (v.Segments[i].Index is { } index)
                parts.Append('[').Append(Eval(index, scope).AsLong.ToString(CultureInfo.InvariantCulture)).Append(']');
        }
        return parts.ToString();
    }

    public PlcValue Eval(StExpr e, string? scope)
    {
        switch (e)
        {
            case StLiteral l:
                return l.Value;
            case StVar v:
                return runtime.Read(Path(v, scope));
            case StUnary u:
            {
                var x = Eval(u.Operand, scope);
                if (u.Op == "NOT") return x.Type == DataType.Bool ? PlcValue.FromBool(!x.AsBool) : PlcValue.FromDInt(~x.AsLong);
                return x.Type switch
                {
                    DataType.Real => PlcValue.FromReal(-x.R),
                    DataType.Time => PlcValue.FromTime(-x.I),
                    _ => PlcValue.FromDInt(-x.I),
                };
            }
            case StBinary b:
                return Binary(b, scope);
            case StCallExpr c:
                return Function(c, scope);
            default:
                throw new PlcFaultException(FaultKind.Configuration, "An expression PLC+ cannot work out.");
        }
    }

    private PlcValue Binary(StBinary b, string? scope)
    {
        // AND and OR on TRUE/FALSE stop early, as most PLCs do; the right side then is not worked out.
        var l = Eval(b.Left, scope);
        if (l.Type == DataType.Bool && b.Op == "AND" && !l.AsBool) return PlcValue.False;
        if (l.Type == DataType.Bool && b.Op == "OR" && l.AsBool) return PlcValue.True;
        var r = Eval(b.Right, scope);
        var real = l.Type == DataType.Real || r.Type == DataType.Real;
        var time = l.Type == DataType.Time || r.Type == DataType.Time;
        switch (b.Op)
        {
            case "AND": return l.Type == DataType.Bool ? PlcValue.FromBool(l.AsBool && r.AsBool) : PlcValue.FromDInt(l.AsLong & r.AsLong);
            case "OR": return l.Type == DataType.Bool ? PlcValue.FromBool(l.AsBool || r.AsBool) : PlcValue.FromDInt(l.AsLong | r.AsLong);
            case "XOR": return l.Type == DataType.Bool ? PlcValue.FromBool(l.AsBool ^ r.AsBool) : PlcValue.FromDInt(l.AsLong ^ r.AsLong);
            case "=": return PlcValue.FromBool(real ? l.AsReal == r.AsReal : l.I == r.I);
            case "<>": return PlcValue.FromBool(real ? l.AsReal != r.AsReal : l.I != r.I);
            case "<": return PlcValue.FromBool(l.AsReal < r.AsReal);
            case ">": return PlcValue.FromBool(l.AsReal > r.AsReal);
            case "<=": return PlcValue.FromBool(l.AsReal <= r.AsReal);
            case ">=": return PlcValue.FromBool(l.AsReal >= r.AsReal);
            case "+": return real ? PlcValue.FromReal(l.AsReal + r.AsReal) : time ? PlcValue.FromTime(l.I + r.I) : PlcValue.FromDInt(l.I + r.I);
            case "-": return real ? PlcValue.FromReal(l.AsReal - r.AsReal) : time ? PlcValue.FromTime(l.I - r.I) : PlcValue.FromDInt(l.I - r.I);
            case "*": return real ? PlcValue.FromReal(l.AsReal * r.AsReal) : time ? PlcValue.FromTime(l.I * r.I) : PlcValue.FromDInt(l.I * r.I);
            case "/":
                if (real ? r.AsReal == 0 : r.I == 0)
                    throw new PlcFaultException(FaultKind.Math, $"Line {b.Line} divides by zero. A real PLC stops here too: check the value before dividing (IF x <> 0 THEN …).");
                return real ? PlcValue.FromReal(l.AsReal / r.AsReal) : time ? PlcValue.FromTime(l.I / r.I) : PlcValue.FromDInt(l.I / r.I);
            case "MOD":
                if (r.I == 0) throw new PlcFaultException(FaultKind.Math, $"Line {b.Line}: MOD by zero. Check the value before dividing.");
                return PlcValue.FromDInt(l.I % r.I);
            default: // **
                return PlcValue.FromReal(Math.Pow(l.AsReal, r.AsReal));
        }
    }

    private PlcValue Function(StCallExpr c, string? scope)
    {
        var a = c.Args.Select(x => Eval(x, scope)).ToList();
        switch (c.Function)
        {
            case "ABS": return a[0].Type == DataType.Real ? PlcValue.FromReal(Math.Abs(a[0].R)) : PlcValue.FromDInt(Math.Abs(a[0].I));
            case "SQRT":
                if (a[0].AsReal < 0) throw new PlcFaultException(FaultKind.Math, $"Line {c.Line}: SQRT of a negative number.");
                return PlcValue.FromReal(Math.Sqrt(a[0].AsReal));
            case "EXPT": return PlcValue.FromReal(Math.Pow(a[0].AsReal, a[1].AsReal));
            case "TRUNC": return PlcValue.FromDInt((long)Math.Truncate(a[0].AsReal));
            case "MIN": return a.Aggregate((x, y) => y.AsReal < x.AsReal ? y : x).ConvertTo(Widest(a));
            case "MAX": return a.Aggregate((x, y) => y.AsReal > x.AsReal ? y : x).ConvertTo(Widest(a));
            case "LIMIT":
            {
                var t = Widest(a);
                return PlcValue.FromReal(Math.Min(Math.Max(a[1].AsReal, a[0].AsReal), a[2].AsReal)).ConvertTo(t);
            }
            case "SEL": return a[0].AsBool ? a[2] : a[1];
            default:
            {
                var to = c.Function.Split("_TO_")[1];
                return to switch
                {
                    "REAL" => PlcValue.FromReal(a[0].AsReal),
                    "INT" => PlcValue.FromInt(a[0].AsLong),
                    "DINT" => PlcValue.FromDInt(a[0].AsLong),
                    "BOOL" => PlcValue.FromBool(a[0].AsBool),
                    _ => PlcValue.FromTime(a[0].AsLong),
                };
            }
        }
    }

    private static DataType Widest(List<PlcValue> a) =>
        a.Any(v => v.Type == DataType.Real) ? DataType.Real : a.All(v => v.Type == DataType.Time) ? DataType.Time : DataType.DInt;

    internal TypeSystem Types => types;
}
