using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Plc.Engine;
using Plc.Engine.StructuredText;

namespace Learning.Shell;

// Structured Text on the program panel (module 10): the text with line numbers, and beside each line the values it set, live,
// as Studio 5000 shows an ST routine online. While the learner edits the text in a box above (ValuesOnly), the panel shows only
// the values now, so the text is not on screen twice.
internal sealed partial class LadderView
{
    private static readonly Regex Assignment = new(@"([A-Za-z_][A-Za-z0-9_]*(?:\[[^\]]*\])?(?:\.[A-Za-z_][A-Za-z0-9_]*(?:\[[^\]]*\])?)*)\s*:=", RegexOptions.CultureInvariant);
    private static readonly Regex CallStart = new(@"^\s*([A-Za-z_][A-Za-z0-9_]*(?:\.[A-Za-z_][A-Za-z0-9_]*)*)\s*\(", RegexOptions.CultureInvariant);

    private void ShowStructuredText(PlcProject project)
    {
        double y = 8;
        double width = 360;
        var mono = new FontFamily("Consolas");
        if (_options.ValuesOnly)
        {
            ShowValues(project, ref y, ref width);
            _canvas.Width = width;
            _canvas.Height = y + 8;
            return;
        }
        foreach (var unit in project.Programs.Where(p => p.IsStructuredText))
        {
            if (project.Programs.Count > 1)
            {
                Text($"{unit.Name} (Structured Text)", 8, y, _muted, 12.5, 400, bold: true);
                y += 22;
            }
            var lines = (unit.Text ?? "").Replace("\r", "", StringComparison.Ordinal).Split('\n');
            var codeWidth = Math.Max(260, lines.Max(l => l.Length) * 7.4 + 20);
            var inBlock = false;
            var inVar = false;
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var number = Text((i + 1).ToString(CultureInfo.InvariantCulture), 4, y, _muted, 12, 28);
                number.TextAlignment = TextAlignment.Right;
                number.FontFamily = mono;
                var code = Text(line.Length == 0 ? " " : line, 40, y, _ink, 13, codeWidth);
                code.FontFamily = mono;
                code.TextWrapping = TextWrapping.NoWrap;

                var upper = line.Trim().ToUpperInvariant();
                if (upper.StartsWith("FUNCTION_BLOCK", StringComparison.Ordinal)) inBlock = true;
                if (upper.StartsWith("VAR", StringComparison.Ordinal)) inVar = true;
                var annotate = !inBlock && !inVar && !upper.StartsWith("//", StringComparison.Ordinal) && !upper.StartsWith("(*", StringComparison.Ordinal);
                if (upper.StartsWith("END_FUNCTION_BLOCK", StringComparison.Ordinal)) inBlock = false;
                if (upper.StartsWith("END_VAR", StringComparison.Ordinal)) inVar = false;

                if (annotate)
                {
                    var names = Targets(line);
                    var call = CallStart.Match(line);
                    if (names.Count > 0 || call.Success)
                    {
                        var live = Text("", 48 + codeWidth, y, _muted, 12.5, 320);
                        live.FontFamily = mono;
                        var callName = call.Success ? call.Groups[1].Value : null;
                        _updates.Add(rt =>
                        {
                            var parts = new List<string>();
                            var anyOn = false;
                            foreach (var n in names)
                            {
                                var v = SafeRead(rt, n);
                                if (v == "TRUE") anyOn = true;
                                parts.Add($"{n} = {v}");
                            }
                            if (callName is not null && rt.InstanceOf(callName) is { } fb)
                            {
                                foreach (var m in fb.Members.Where(m => m.Key is "Q" or "ET" or "CV" or "E"))
                                {
                                    if (m.Key == "Q" && m.Value.AsBool) anyOn = true;
                                    parts.Add($"{callName}.{m.Key} = {m.Value}");
                                }
                            }
                            live.Text = parts.Count == 0 ? "" : "→ " + string.Join("   ", parts);
                            live.Foreground = anyOn ? _on : _muted;
                            live.FontWeight = anyOn ? FontWeights.SemiBold : FontWeights.Normal;
                        });
                    }
                }
                y += 19;
                foreach (var d in _options.Diagnostics.Where(d => d.ElementPath == "st" && d.Rung == i + 1))
                {
                    var note = Text($"{(d.Severity == Severity.Error ? "✗" : "⚠")} line {i + 1}: {d.Message}", 40, y, Problem, 12, Math.Max(codeWidth, 520));
                    note.Measure(new Size(note.Width, double.PositiveInfinity));
                    y += note.DesiredSize.Height + 2;
                }
            }
            width = Math.Max(width, 48 + codeWidth + 330);
            y += 12;
        }
        AutomationProperties.SetName(_canvas, "The program, in Structured Text, with the values each line set");
        ShowValues(project, ref y, ref width);
        _canvas.Width = width;
        _canvas.Height = y + 8;
    }

    /// <summary>The names a line gives a value to (Motor := …), not the inputs of a block call (IN := … inside brackets).</summary>
    private static List<string> Targets(string line)
    {
        var names = new List<string>();
        var depth = 0;
        var lastEnd = 0;
        foreach (Match m in Assignment.Matches(line))
        {
            for (var k = lastEnd; k < m.Index; k++)
            {
                if (line[k] == '(') depth++;
                else if (line[k] == ')') depth--;
            }
            lastEnd = m.Index;
            if (depth > 0) continue;
            var name = m.Groups[1].Value;
            if (!names.Contains(name, StringComparer.OrdinalIgnoreCase)) names.Add(name);
        }
        return names;
    }

    /// <summary>"Values now": every tag of the program that is one value (inputs, outputs, memory), and each block's main members.</summary>
    private void ShowValues(PlcProject project, ref double y, ref double width)
    {
        Text("Values now (they change as the program runs)", 8, y, _muted, 12.5, 420, bold: true);
        y += 22;
        var tags = StProgram.AllTags(project);
        var rows = new List<(string Name, string Kind)>();
        foreach (var t in tags)
        {
            var upper = t.Type.Trim().ToUpperInvariant();
            if (PlcValue.TryParseType(upper, out _)) rows.Add((t.Name, t.Io switch { IoDirection.Input => "input", IoDirection.Output => "output", _ => upper }));
            else if (upper.StartsWith("ARRAY", StringComparison.Ordinal)) rows.Add((t.Name, "array"));
            else rows.Add((t.Name, upper));
        }
        var mono = new FontFamily("Consolas");
        double x = 8;
        var columnTop = y;
        var rowsPerColumn = Math.Max(6, (int)Math.Ceiling(rows.Count / 2.0));
        for (var i = 0; i < rows.Count; i++)
        {
            if (i > 0 && i % rowsPerColumn == 0) { x += 330; y = columnTop; }
            var (name, kind) = rows[i];
            var label = Text($"{name} ({kind})", x, y, _muted, 12, 150);
            label.TextWrapping = TextWrapping.NoWrap;
            var value = Text("", x + 155, y, _ink, 12.5, 170);
            value.FontFamily = mono;
            var n = name;
            var k = kind;
            _updates.Add(rt =>
            {
                string text;
                var on = false;
                if (rt.InstanceOf(n) is { } fb)
                    text = string.Join(" ", fb.Members.Where(m => m.Key is "Q" or "ET" or "CV" or "E").Select(m => $"{m.Key}={m.Value}"));
                else if (k == "array")
                    text = string.Join(" ", rt.Tags.Where(t => t.Key.StartsWith(n + "[", StringComparison.OrdinalIgnoreCase)).Take(8).Select(t => t.Value.ToString()));
                else
                {
                    text = SafeRead(rt, n);
                    if (text == "?") text = "(a block of yours)";
                    on = text == "TRUE";
                }
                value.Text = text;
                value.Foreground = on ? _on : _ink;
                value.FontWeight = on ? FontWeights.SemiBold : FontWeights.Normal;
            });
            y += 19;
        }
        y = Math.Max(y, columnTop + Math.Min(rows.Count, rowsPerColumn) * 19);
        width = Math.Max(width, x + 340);
    }
}
