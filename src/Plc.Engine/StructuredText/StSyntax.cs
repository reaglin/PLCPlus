using System.Globalization;
using System.Text;

namespace Plc.Engine.StructuredText;

// Structured Text (IEC 61131-3 ST), the part PLC+ runs (module 10): assignments, IF / ELSIF / ELSE, CASE, FOR, WHILE,
// REPEAT, EXIT and RETURN; expressions with the standard operators and a few standard functions; calls of timers,
// counters and the other function blocks; and function blocks of the learner's own (FUNCTION_BLOCK … END_FUNCTION_BLOCK).
// Comments are (* … *) and // to the end of the line. Keywords are not case-sensitive.

/// <summary>A mistake in Structured Text, with the line it is on (counted from 1).</summary>
public sealed class StSyntaxException(string message, int line) : Exception(message)
{
    public int Line { get; } = line;
}

internal enum Tk { Ident, Number, Time, Symbol, End }

internal sealed record Token(Tk Kind, string Text, int Line, PlcValue Value = default)
{
    public bool Is(string text) => (Kind is Tk.Symbol or Tk.Ident) && Text.Equals(text, StringComparison.OrdinalIgnoreCase);
}

internal static class StLexer
{
    private static readonly string[] Symbols = [":=", "=>", "<=", ">=", "<>", "**", "..", "+", "-", "*", "/", "(", ")", "[", "]", ",", ";", ":", ".", "<", ">", "=", "&"];

    public static List<Token> Read(string text)
    {
        var tokens = new List<Token>();
        var i = 0;
        var line = 1;
        while (true)
        {
            // Spaces and comments.
            while (i < text.Length)
            {
                var c = text[i];
                if (c == '\n') { line++; i++; }
                else if (char.IsWhiteSpace(c)) i++;
                else if (c == '(' && i + 1 < text.Length && text[i + 1] == '*')
                {
                    var start = line;
                    i += 2;
                    while (i < text.Length && !(text[i] == '*' && i + 1 < text.Length && text[i + 1] == ')'))
                    {
                        if (text[i] == '\n') line++;
                        i++;
                    }
                    if (i >= text.Length) throw new StSyntaxException("A comment that starts with (* has no *) to end it.", start);
                    i += 2;
                }
                else if (c == '/' && i + 1 < text.Length && text[i + 1] == '/')
                {
                    while (i < text.Length && text[i] != '\n') i++;
                }
                else break;
            }
            if (i >= text.Length)
            {
                tokens.Add(new Token(Tk.End, "", line));
                return tokens;
            }

            var ch = text[i];
            if (char.IsLetter(ch) || ch == '_')
            {
                var start = i;
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_')) i++;
                var word = text[start..i];
                // A time: T#2s, TIME#1m30s, t#500ms.
                if (i < text.Length && text[i] == '#' && (word.Equals("T", StringComparison.OrdinalIgnoreCase) || word.Equals("TIME", StringComparison.OrdinalIgnoreCase)))
                {
                    i++;
                    var bodyStart = i;
                    while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] is '_' or '.' or '-')) i++;
                    var literal = "T#" + text[bodyStart..i];
                    if (!PlcValue.TryParseLiteral(literal, out var time))
                        throw new StSyntaxException($"'{word}#{text[bodyStart..i]}' is not a time PLC+ can read. Write it like T#2s, T#500ms or T#1m30s.", line);
                    tokens.Add(new Token(Tk.Time, literal, line, time));
                    continue;
                }
                tokens.Add(new Token(Tk.Ident, word, line));
                continue;
            }
            if (char.IsDigit(ch))
            {
                tokens.Add(Number(text, ref i, line));
                continue;
            }
            if (string.CompareOrdinal(text, i, "==", 0, 2) == 0)
                throw new StSyntaxException("In Structured Text 'equal' is a single = (and := gives a value). Write A = B, not A == B.", line);
            if (string.CompareOrdinal(text, i, "!=", 0, 2) == 0)
                throw new StSyntaxException("In Structured Text 'not equal' is <>. Write A <> B, not A != B.", line);
            if (string.CompareOrdinal(text, i, "&&", 0, 2) == 0 || string.CompareOrdinal(text, i, "||", 0, 2) == 0)
                throw new StSyntaxException("In Structured Text conditions are joined with the words AND and OR, not && or ||.", line);
            if (ch == '!')
                throw new StSyntaxException("In Structured Text 'not' is the word NOT: write NOT Stop, not !Stop.", line);
            var symbol = Symbols.FirstOrDefault(s => string.CompareOrdinal(text, i, s, 0, s.Length) == 0);
            if (symbol is null)
                throw new StSyntaxException($"'{ch}' is not part of Structured Text. Check for a typing slip.", line);
            // "1..5" is a range, not the number 1.
            tokens.Add(new Token(Tk.Symbol, symbol, line));
            i += symbol.Length;
        }
    }

    private static Token Number(string text, ref int i, int line)
    {
        var start = i;
        while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '_')) i++;
        // Based numbers: 16#FF, 2#1010_0001, 8#17.
        if (i < text.Length && text[i] == '#')
        {
            var radix = int.Parse(text[start..i].Replace("_", "", StringComparison.Ordinal), CultureInfo.InvariantCulture);
            i++;
            var digitsStart = i;
            while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_')) i++;
            var digits = text[digitsStart..i].Replace("_", "", StringComparison.Ordinal);
            if (radix is not (2 or 8 or 16) || digits.Length == 0)
                throw new StSyntaxException($"'{text[start..i]}' is not a number: write a base-2, 8 or 16 number like 2#1010 or 16#FF.", line);
            try
            {
                var v = Convert.ToInt64(digits, radix);
                return new Token(Tk.Number, text[start..i], line, PlcValue.FromDInt(v));
            }
            catch (FormatException)
            {
                throw new StSyntaxException($"'{text[start..i]}' has a digit that base {radix} does not have.", line);
            }
        }
        var real = false;
        if (i + 1 < text.Length && text[i] == '.' && char.IsDigit(text[i + 1]))
        {
            real = true;
            i++;
            while (i < text.Length && (char.IsDigit(text[i]) || text[i] == '_')) i++;
        }
        if (i < text.Length && text[i] is 'e' or 'E' && i + 1 < text.Length && (char.IsDigit(text[i + 1]) || (text[i + 1] is '+' or '-' && i + 2 < text.Length && char.IsDigit(text[i + 2]))))
        {
            real = true;
            i += 2;
            while (i < text.Length && char.IsDigit(text[i])) i++;
        }
        var raw = text[start..i];
        var clean = raw.Replace("_", "", StringComparison.Ordinal);
        if (real)
            return new Token(Tk.Number, raw, line, PlcValue.FromReal(double.Parse(clean, NumberStyles.Float, CultureInfo.InvariantCulture)));
        if (!long.TryParse(clean, NumberStyles.None, CultureInfo.InvariantCulture, out var whole) || whole > int.MaxValue)
            throw new StSyntaxException($"{raw} is too big for a whole number in this PLC (the largest DINT is 2,147,483,647).", line);
        return new Token(Tk.Number, raw, line, PlcValue.FromDInt(whole));
    }
}

// ---- The syntax tree ----------------------------------------------------------------------------------------

internal abstract record StExpr(int Line);
internal sealed record StLiteral(PlcValue Value, int Line) : StExpr(Line);
/// <summary>One step of a variable: a name, with an optional [index].</summary>
internal sealed record StSegment(string Name, StExpr? Index);
internal sealed record StVar(List<StSegment> Segments, int Line) : StExpr(Line)
{
    public string Root => Segments[0].Name;
    public override string ToString() => string.Join(".", Segments.Select(s => s.Index is null ? s.Name : s.Name + "[…]"));
}
internal sealed record StUnary(string Op, StExpr Operand, int Line) : StExpr(Line);
internal sealed record StBinary(string Op, StExpr Left, StExpr Right, int Line) : StExpr(Line);
internal sealed record StCallExpr(string Function, List<StExpr> Args, int Line) : StExpr(Line);

internal abstract record StStmt(int Line);
internal sealed record StAssign(StVar Target, StExpr Value, int Line) : StStmt(Line);
/// <summary>One argument of a block call: <c>IN := x</c> (an input) or <c>Q =&gt; y</c> (an output written to y).</summary>
internal sealed record StArg(string Name, StExpr? Value, StVar? Output);
internal sealed record StBlockCall(StVar Instance, List<StArg> Args, int Line) : StStmt(Line);
internal sealed record StIf(List<(StExpr Condition, List<StStmt> Body)> Branches, List<StStmt>? Else, int Line) : StStmt(Line);
internal sealed record StCaseArm(List<(long Low, long High)> Labels, List<StStmt> Body);
internal sealed record StCase(StExpr Selector, List<StCaseArm> Arms, List<StStmt>? Else, int Line) : StStmt(Line);
internal sealed record StFor(StVar Counter, StExpr From, StExpr To, StExpr? By, List<StStmt> Body, int Line) : StStmt(Line);
internal sealed record StWhile(StExpr Condition, List<StStmt> Body, int Line) : StStmt(Line);
internal sealed record StRepeat(List<StStmt> Body, StExpr Until, int Line) : StStmt(Line);
internal sealed record StExit(int Line) : StStmt(Line);
internal sealed record StReturn(int Line) : StStmt(Line);

/// <summary>A variable declared in a VAR block, with the kind of block it is in.</summary>
public sealed record StDeclaration(string Name, string Type, string? Initial, string Kind, int Line);

/// <summary>A function block the learner wrote: its inputs, outputs and own variables, and its statements.</summary>
public sealed class StFunctionBlock
{
    public string Name { get; init; } = "";
    public int Line { get; init; }
    public List<StDeclaration> Variables { get; } = [];
    internal List<StStmt> Body { get; init; } = [];

    public IEnumerable<StDeclaration> Inputs => Variables.Where(v => v.Kind == "VAR_INPUT");
    public IEnumerable<StDeclaration> Outputs => Variables.Where(v => v.Kind == "VAR_OUTPUT");
    public StDeclaration? Find(string name) => Variables.FirstOrDefault(v => v.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}

/// <summary>A Structured Text unit, read: its function blocks, its own variables, its statements.</summary>
public sealed class StUnit
{
    public List<StFunctionBlock> FunctionBlocks { get; } = [];
    public List<StDeclaration> Variables { get; } = [];
    internal List<StStmt> Body { get; init; } = [];
}

/// <summary>The standard functions an expression can call.</summary>
internal static class StFunctions
{
    public static readonly HashSet<string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        "ABS", "SQRT", "EXPT", "MIN", "MAX", "LIMIT", "SEL", "TRUNC",
        "INT_TO_REAL", "DINT_TO_REAL", "REAL_TO_INT", "REAL_TO_DINT", "INT_TO_DINT", "DINT_TO_INT",
        "BOOL_TO_INT", "INT_TO_BOOL", "TIME_TO_DINT", "DINT_TO_TIME", "TIME_TO_REAL", "REAL_TO_TIME",
    };
}

internal sealed class StParser
{
    private static readonly HashSet<string> Reserved = new(StringComparer.OrdinalIgnoreCase)
    {
        "IF", "THEN", "ELSIF", "ELSE", "END_IF", "CASE", "OF", "END_CASE", "FOR", "TO", "BY", "DO", "END_FOR", "WHILE", "END_WHILE",
        "REPEAT", "UNTIL", "END_REPEAT", "EXIT", "RETURN", "AND", "OR", "XOR", "NOT", "MOD", "TRUE", "FALSE", "VAR", "VAR_INPUT",
        "VAR_OUTPUT", "END_VAR", "FUNCTION_BLOCK", "END_FUNCTION_BLOCK", "PROGRAM", "END_PROGRAM",
    };

    private readonly List<Token> _t;
    private int _p;

    private StParser(List<Token> tokens) => _t = tokens;

    /// <summary>Reads a whole unit. Throws <see cref="StSyntaxException"/> on the first mistake.</summary>
    public static StUnit Parse(string text)
    {
        var parser = new StParser(StLexer.Read(text));
        return parser.Unit();
    }

    private Token Peek => _t[_p];
    private Token Next() => _t[_p++];
    private bool At(string s) => Peek.Is(s);

    private bool Accept(string s)
    {
        if (!At(s)) return false;
        _p++;
        return true;
    }

    private Token Expect(string s, string what)
    {
        if (At(s)) return Next();
        throw new StSyntaxException($"Expected {what} here, but found {Describe(Peek)}.", Peek.Line);
    }

    private static string Describe(Token t) => t.Kind == Tk.End ? "the end of the program" : $"'{t.Text}'";

    private string Name(string what)
    {
        var t = Peek;
        if (t.Kind != Tk.Ident) throw new StSyntaxException($"Expected {what} here, but found {Describe(t)}.", t.Line);
        if (Reserved.Contains(t.Text)) throw new StSyntaxException($"'{t.Text}' is a word of the language, so it cannot be {what}. Choose another name.", t.Line);
        _p++;
        return t.Text;
    }

    private StUnit Unit()
    {
        var unit = new StUnit();
        while (At("FUNCTION_BLOCK")) unit.FunctionBlocks.Add(FunctionBlock());
        var program = Accept("PROGRAM");
        if (program) Name("the program's name");
        while (At("VAR") || At("VAR_INPUT") || At("VAR_OUTPUT"))
        {
            if (!At("VAR")) throw new StSyntaxException("A program's own variables go in VAR … END_VAR. VAR_INPUT and VAR_OUTPUT belong in a FUNCTION_BLOCK.", Peek.Line);
            VarBlock(unit.Variables);
        }
        var body = Statements(program ? ["END_PROGRAM"] : []);
        if (program) { Expect("END_PROGRAM", "END_PROGRAM"); Accept(";"); }
        if (Peek.Kind != Tk.End)
        {
            if (At("FUNCTION_BLOCK")) throw new StSyntaxException("A FUNCTION_BLOCK goes at the top, before the program's statements.", Peek.Line);
            throw new StSyntaxException($"{Describe(Peek)} does not start a statement. Each statement ends with a semicolon (;); IF ends with END_IF;, FOR with END_FOR; and so on.", Peek.Line);
        }
        return new StUnit { Body = body }.With(unit);
    }

    private StFunctionBlock FunctionBlock()
    {
        var line = Next().Line;
        var name = Name("the function block's name");
        var fb = new StFunctionBlock { Name = name, Line = line };
        while (At("VAR") || At("VAR_INPUT") || At("VAR_OUTPUT")) VarBlock(fb.Variables);
        var body = Statements(["END_FUNCTION_BLOCK"]);
        Expect("END_FUNCTION_BLOCK", $"END_FUNCTION_BLOCK to end {name}");
        Accept(";");
        return new StFunctionBlock { Name = name, Line = line, Body = body }.With(fb);
    }

    private void VarBlock(List<StDeclaration> into)
    {
        var kind = Next().Text.ToUpperInvariant();
        while (!At("END_VAR"))
        {
            if (Peek.Kind == Tk.End || At("VAR") || At("VAR_INPUT") || At("VAR_OUTPUT"))
                throw new StSyntaxException($"The {kind} block has no END_VAR to end it.", Peek.Line);
            var line = Peek.Line;
            var names = new List<string> { Name("a variable's name") };
            while (Accept(",")) names.Add(Name("a variable's name"));
            Expect(":", $"a colon and the type of {names[0]} (such as {names[0]} : INT;)");
            var type = new StringBuilder();
            while (!At(":=") && !At(";") && Peek.Kind != Tk.End && !At("END_VAR"))
            {
                if (type.Length > 0) type.Append(' ');
                type.Append(Next().Text);
            }
            if (type.Length == 0) throw new StSyntaxException($"{names[0]} has no type. Write it like {names[0]} : INT;", line);
            string? initial = null;
            if (Accept(":="))
            {
                var neg = Accept("-");
                var v = Next();
                if (v.Kind is not (Tk.Number or Tk.Time or Tk.Ident))
                    throw new StSyntaxException($"The starting value of {names[0]} must be a value, such as 0, 2.5, TRUE or T#2s.", line);
                initial = (neg ? "-" : "") + v.Text;
            }
            Expect(";", $"a semicolon (;) after the declaration of {names[0]}");
            foreach (var n in names) into.Add(new StDeclaration(n, type.ToString().Replace(" [ ", "[", StringComparison.Ordinal).Replace(" ]", "]", StringComparison.Ordinal).Replace(" .. ", "..", StringComparison.Ordinal), initial, kind, line));
        }
        Next();
        Accept(";");
    }

    private List<StStmt> Statements(string[] enders)
    {
        var list = new List<StStmt>();
        while (Peek.Kind != Tk.End && !enders.Any(At))
        {
            if (Accept(";")) continue;
            list.Add(Statement());
        }
        return list;
    }

    private StStmt Statement()
    {
        var t = Peek;
        var line = t.Line;
        if (Accept("IF"))
        {
            var branches = new List<(StExpr, List<StStmt>)>();
            var cond = Expression();
            Expect("THEN", "THEN after the IF condition");
            branches.Add((cond, Statements(["ELSIF", "ELSE", "END_IF"])));
            List<StStmt>? otherwise = null;
            while (true)
            {
                if (Accept("ELSIF"))
                {
                    var c = Expression();
                    Expect("THEN", "THEN after the ELSIF condition");
                    branches.Add((c, Statements(["ELSIF", "ELSE", "END_IF"])));
                }
                else if (At("ELSE") && _t[_p + 1].Is("IF"))
                    throw new StSyntaxException("ELSIF is one word in Structured Text. ELSE IF would start a new IF inside the ELSE, which needs its own END_IF.", Peek.Line);
                else if (Accept("ELSE")) otherwise = Statements(["END_IF"]);
                else break;
            }
            Expect("END_IF", $"END_IF to end the IF on line {line}");
            End(line, "END_IF");
            return new StIf(branches, otherwise, line);
        }
        if (Accept("CASE"))
        {
            var selector = Expression();
            Expect("OF", "OF after the CASE value");
            var arms = new List<StCaseArm>();
            List<StStmt>? otherwise = null;
            while (!At("END_CASE"))
            {
                if (Accept("ELSE")) { otherwise = Statements(["END_CASE"]); break; }
                if (Peek.Kind == Tk.End) throw new StSyntaxException($"The CASE on line {line} has no END_CASE.", line);
                var labels = new List<(long, long)>();
                do
                {
                    var lo = CaseNumber();
                    var hi = Accept("..") ? CaseNumber() : lo;
                    if (hi < lo) throw new StSyntaxException($"The range {lo}..{hi} goes backwards: write the smaller number first.", Peek.Line);
                    labels.Add((lo, hi));
                } while (Accept(","));
                Expect(":", "a colon (:) after the CASE value");
                arms.Add(new StCaseArm(labels, CaseBody()));
            }
            Expect("END_CASE", "END_CASE");
            End(line, "END_CASE");
            return new StCase(selector, arms, otherwise, line);
        }
        if (Accept("FOR"))
        {
            var counter = Variable(Name("the FOR loop's counter"), line);
            Expect(":=", "':=' and the first value (FOR i := 0 TO 9 DO)");
            var from = Expression();
            Expect("TO", "TO and the last value");
            var to = Expression();
            StExpr? by = Accept("BY") ? Expression() : null;
            Expect("DO", "DO");
            var body = Statements(["END_FOR"]);
            Expect("END_FOR", $"END_FOR to end the FOR on line {line}");
            End(line, "END_FOR");
            return new StFor(counter, from, to, by, body, line);
        }
        if (Accept("WHILE"))
        {
            var cond = Expression();
            Expect("DO", "DO after the WHILE condition");
            var body = Statements(["END_WHILE"]);
            Expect("END_WHILE", $"END_WHILE to end the WHILE on line {line}");
            End(line, "END_WHILE");
            return new StWhile(cond, body, line);
        }
        if (Accept("REPEAT"))
        {
            var body = Statements(["UNTIL"]);
            Expect("UNTIL", "UNTIL and its condition");
            var cond = Expression();
            Expect("END_REPEAT", "END_REPEAT");
            End(line, "END_REPEAT");
            return new StRepeat(body, cond, line);
        }
        if (Accept("EXIT")) { End(line, "EXIT"); return new StExit(line); }
        if (Accept("RETURN")) { End(line, "RETURN"); return new StReturn(line); }

        if (t.Kind != Tk.Ident || Reserved.Contains(t.Text))
            throw new StSyntaxException(t.Is("ELSE") || t.Is("ELSIF") || t.Is("END_IF")
                ? $"{t.Text} has no IF before it (or the statement before it is missing its semicolon)."
                : $"{Describe(t)} cannot start a statement. A statement is an assignment (Motor := Start;), a block call (T1(IN := Start, PT := T#2s);), or IF, CASE, FOR, WHILE or REPEAT.", line);
        var target = Variable(Name("a variable"), line);
        if (Accept(":="))
        {
            var value = Expression();
            End(line, "the assignment");
            return new StAssign(target, value, line);
        }
        if (Accept("("))
        {
            var args = new List<StArg>();
            if (!At(")"))
            {
                do
                {
                    var argName = Name("an input or output name (such as IN or PT)");
                    if (Accept(":=")) args.Add(new StArg(argName, Expression(), null));
                    else if (Accept("=>")) args.Add(new StArg(argName, null, Variable(Name("the variable the output goes to"), Peek.Line)));
                    else throw new StSyntaxException($"After {argName} write := and a value (an input), or => and a variable (an output).", Peek.Line);
                } while (Accept(","));
            }
            Expect(")", "a closing bracket ')'");
            End(line, "the call");
            return new StBlockCall(target, args, line);
        }
        if (At("="))
            throw new StSyntaxException($"To give {target} a value write ':=' (colon equals). A single '=' compares two values.", line);
        throw new StSyntaxException($"After {target} write ':=' and a value, or (…) to call it.", line);
    }

    private List<StStmt> CaseBody()
    {
        var list = new List<StStmt>();
        while (Peek.Kind != Tk.End && !At("END_CASE") && !At("ELSE"))
        {
            // The next label: a number (or -number) followed by ':' or ',' or '..'.
            var k = _p;
            if (_t[k].Is("-")) k++;
            if (_t[k].Kind == Tk.Number && (_t[k + 1].Is(":") || _t[k + 1].Is(",") || _t[k + 1].Is(".."))) break;
            if (Accept(";")) continue;
            list.Add(Statement());
        }
        return list;
    }

    private long CaseNumber()
    {
        var neg = Accept("-");
        var t = Next();
        if (t.Kind != Tk.Number || t.Value.Type == DataType.Real)
            throw new StSyntaxException($"A CASE choice must be a whole number (such as 1, or 1..3), not {Describe(t)}.", t.Line);
        return neg ? -t.Value.I : t.Value.I;
    }

    private void End(int line, string what)
    {
        if (Accept(";")) return;
        throw new StSyntaxException($"{char.ToUpperInvariant(what[0])}{what[1..]} on line {line} needs a semicolon (;) at its end.", Peek.Kind == Tk.End ? line : _t[_p - 1].Line);
    }

    private StVar Variable(string first, int line)
    {
        var segs = new List<StSegment>();
        var name = first;
        while (true)
        {
            StExpr? index = null;
            if (Accept("["))
            {
                index = Expression();
                Expect("]", "a closing ']'");
            }
            segs.Add(new StSegment(name, index));
            if (At(".") && _t[_p + 1].Kind == Tk.Ident)
            {
                _p++;
                name = Next().Text;
                continue;
            }
            return new StVar(segs, line);
        }
    }

    // ---- Expressions, by precedence: OR, XOR, AND, = <>, < > <= >=, + -, * / MOD, **, unary ----------------------------

    private StExpr Expression() => Or();

    private StExpr Or()
    {
        var e = Xor();
        while (At("OR")) { var l = Next().Line; e = new StBinary("OR", e, Xor(), l); }
        return e;
    }

    private StExpr Xor()
    {
        var e = And();
        while (At("XOR")) { var l = Next().Line; e = new StBinary("XOR", e, And(), l); }
        return e;
    }

    private StExpr And()
    {
        var e = Equality();
        while (At("AND") || At("&")) { var l = Next().Line; e = new StBinary("AND", e, Equality(), l); }
        return e;
    }

    private StExpr Equality()
    {
        var e = Comparison();
        while (At("=") || At("<>")) { var op = Next(); e = new StBinary(op.Text, e, Comparison(), op.Line); }
        return e;
    }

    private StExpr Comparison()
    {
        var e = Sum();
        while (At("<") || At(">") || At("<=") || At(">=")) { var op = Next(); e = new StBinary(op.Text, e, Sum(), op.Line); }
        return e;
    }

    private StExpr Sum()
    {
        var e = Product();
        while (At("+") || At("-")) { var op = Next(); e = new StBinary(op.Text, e, Product(), op.Line); }
        return e;
    }

    private StExpr Product()
    {
        var e = Unary();
        while (At("*") || At("/") || At("MOD")) { var op = Next(); e = new StBinary(op.Text.ToUpperInvariant(), e, Unary(), op.Line); }
        return e;
    }

    // IEC 61131-3: ** binds tighter than a minus sign or NOT, so -2**2 is -(2**2).
    private StExpr Unary()
    {
        if (At("-")) { var l = Next().Line; return new StUnary("-", Unary(), l); }
        if (At("+")) { Next(); return Unary(); }
        if (At("NOT")) { var l = Next().Line; return new StUnary("NOT", Unary(), l); }
        return Power();
    }

    private StExpr Power()
    {
        var e = Primary();
        while (At("**")) { var l = Next().Line; e = new StBinary("**", e, Unary(), l); }
        return e;
    }

    private StExpr Primary()
    {
        var t = Peek;
        switch (t.Kind)
        {
            case Tk.Number:
            case Tk.Time:
                _p++;
                return new StLiteral(t.Value, t.Line);
            case Tk.Symbol when t.Text == "(":
                _p++;
                var inner = Expression();
                Expect(")", "a closing bracket ')'");
                return inner;
            case Tk.Ident when t.Is("TRUE") || t.Is("FALSE"):
                _p++;
                return new StLiteral(PlcValue.FromBool(t.Is("TRUE")), t.Line);
            case Tk.Ident when !Reserved.Contains(t.Text):
                _p++;
                if (At("("))
                {
                    if (!StFunctions.Names.Contains(t.Text))
                        throw new StSyntaxException($"{t.Text}(…) is not a function PLC+ knows. To run a timer, counter or function block, call it as a statement of its own: {t.Text}(IN := …);  then read its outputs, such as {t.Text}.Q.", t.Line);
                    _p++;
                    var args = new List<StExpr>();
                    if (!At(")"))
                        do args.Add(Expression()); while (Accept(","));
                    Expect(")", $"a closing bracket ')' after the values of {t.Text}");
                    return new StCallExpr(t.Text.ToUpperInvariant(), args, t.Line);
                }
                return Variable(t.Text, t.Line);
            default:
                throw new StSyntaxException(t.Kind == Tk.End
                    ? "The program ends in the middle of an expression: something is missing at the end."
                    : $"Expected a value, a variable or a bracket here, but found {Describe(t)}.", t.Line);
        }
    }
}

internal static class StExtensions
{
    public static StUnit With(this StUnit unit, StUnit declared)
    {
        unit.FunctionBlocks.AddRange(declared.FunctionBlocks);
        unit.Variables.AddRange(declared.Variables);
        return unit;
    }

    public static StFunctionBlock With(this StFunctionBlock fb, StFunctionBlock declared)
    {
        fb.Variables.AddRange(declared.Variables);
        return fb;
    }
}
