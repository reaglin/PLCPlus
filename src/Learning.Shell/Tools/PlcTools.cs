using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Learning.Core.Content;
using Plc.Scenes;

namespace Learning.Shell.Tools;

/// <summary>
/// PLC+'s free Tools (the readiness round, D8, Ron 2026-12-01: "all of them — ladder editor, number converter, truth table / logic
/// rung, Ohm's law circuit, Check a report"; plan 13.17, question 16). Each is built from what the lessons already have — the
/// ladder editor and its machines, and the Learn pages' try-number, try-logic and try-circuit — on its own, with no task: nothing
/// done in a tool counts toward progress, and a tool writes only files the person chooses. They open from the Tools row in
/// PlusBook Tools, Go ▸ Tools, and the start screen's Course Tools, with no learner signed in.
/// </summary>
internal static class PlcTools
{
    /// <summary>The tools' ids, in the order they are shown.</summary>
    public static readonly IReadOnlyList<string> Ids = ["ladder", "numbers", "logic", "ohm", "report"];

    public static global::Learning.Wpf.LearningTool[] All() =>
    [
        new("ladder", "The free ladder editor",
            "Write any ladder program on one of the book's machines (the motor, the traffic light, the garage door, the tank, the sorter …) " +
            "and run it: the machine works as on the Exercise tab, but there is no task and no test. Save the program or a picture of it.",
            "Open the _ladder editor", "Ladder _editor", () => new FreeLadderWindow()),
        new("numbers", "The number converter",
            "Switch bits on and off and see the number in decimal, binary and hexadecimal: 8 bits, a 16-bit word, or BCD as thumbwheels " +
            "and displays use it.",
            "Open the _number converter", "Number conve_rter", () => new NumberToolWindow()),
        new("logic", "The truth table and rung",
            "Type a logic expression with AND, OR, NOT and XOR (up to four inputs): see its truth table, and the same logic as a ladder " +
            "rung that you can switch input by input.",
            "Open the _truth table and rung", "Truth table and r_ung", () => new LogicToolWindow()),
        new("ohm", "Ohm's law and circuits",
            "A battery and resistors drawn as a circuit: change the voltage or a resistance and see the current and the power, in a " +
            "single resistor, in series or in parallel; and where AC and DC are used in a control panel.",
            "Open _Ohm's law and circuits", "O_hm's law and circuits", () => new OhmToolWindow()),
        new("report", "Check a report (for instructors)",
            "For instructors: checks that a learner's PLC+ progress report (the PDF) or result line is genuine and was not changed after " +
            "it was saved, and makes a class code. Nothing is sent anywhere.",
            "Open _Check a report", "Chec_k a report (for instructors)", () => new VerifyWindow(null)),
    ];
}

/// <summary>A tool's window: its heading and what it is for, a row of choices, the tool, and a line saying what just happened.</summary>
internal class ToolWindow : Window
{
    protected readonly StackPanel Choices = new() { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
    protected readonly ContentControl Host = new() { Focusable = false };
    protected readonly TextBlock Said = new() { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(16, 6, 16, 6) };

    protected ToolWindow(string title, string heading, string lead, double width, double height)
    {
        Title = "PLC+ — " + title;
        Width = width;
        Height = height;
        MinWidth = 520;
        MinHeight = 400;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        FontFamily = new FontFamily("Segoe UI");
        FontSize = 14;
        SetResourceReference(BackgroundProperty, "PageBrush");
        SetResourceReference(ForegroundProperty, "InkBrush");
        if (Application.Current?.MainWindow is { } main && main.Icon is not null) Icon = main.Icon;

        var head = new TextBlock { Text = heading, TextWrapping = TextWrapping.Wrap };
        head.SetResourceReference(StyleProperty, "SectionTitle");
        AutomationProperties.SetHeadingLevel(head, AutomationHeadingLevel.Level1);
        var about = new TextBlock { Text = lead, TextWrapping = TextWrapping.Wrap };
        about.SetResourceReference(StyleProperty, "Lead");
        var top = new StackPanel { Margin = new Thickness(18, 12, 18, 0) };
        top.Children.Add(head);
        top.Children.Add(about);
        top.Children.Add(new ScrollViewer { Content = Choices, HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false });
        DockPanel.SetDock(top, Dock.Top);

        AutomationProperties.SetLiveSetting(Said, AutomationLiveSetting.Polite);
        var bar = new Border { Child = Said, BorderThickness = new Thickness(0, 1, 0, 0) };
        bar.SetResourceReference(Border.BackgroundProperty, "PanelBrush");
        bar.SetResourceReference(Border.BorderBrushProperty, "LineBrush");
        DockPanel.SetDock(bar, Dock.Bottom);

        var dock = new DockPanel();
        dock.Children.Add(top);
        dock.Children.Add(bar);
        dock.Children.Add(Body());
        Content = dock;
        // Local help (checklist 1.2): F1, or the link under the lead, opens the Tools' help on softwareplus.ai.
        var help = new TextBlock { Margin = new Thickness(0, 0, 0, 8) };
        var link = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run("Help on the web (F1)")) { ToolTip = "Opens the help for PLC+'s Tools on softwareplus.ai in your web browser" };
        link.Click += (_, _) => WebLinks.Open(this, WebLinks.Help + "#tools", "Help for the Tools");
        help.Inlines.Add(link);
        top.Children.Insert(2, help);
        KeyDown += (_, e) =>
        {
            if (e.Key == System.Windows.Input.Key.F1) { e.Handled = true; WebLinks.Open(this, WebLinks.Help + "#tools", "Help for the Tools"); return; }
            if (e.Key == System.Windows.Input.Key.Escape && !e.Handled && System.Windows.Input.Keyboard.FocusedElement is not TextBox) { e.Handled = true; Close(); }
        };
    }

    /// <summary>The tool's own part, under the choices: a scrolling page by default.</summary>
    protected virtual UIElement Body() => new ScrollViewer
    {
        Content = Host, Padding = new Thickness(18, 4, 18, 12), VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false,
    };

    /// <summary>A choice button in the row; the chosen one is bold and says so to a screen reader.</summary>
    protected Button Choice(string label, string tip, Action chosen)
    {
        var b = new Button { Content = label, Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(12, 4, 12, 4), ToolTip = tip };
        b.Click += (_, _) => { Mark(b); chosen(); };
        Choices.Children.Add(b);
        return b;
    }

    protected void Mark(Button chosen)
    {
        foreach (var b in Choices.Children.OfType<Button>())
        {
            var on = b == chosen;
            b.FontWeight = on ? FontWeights.Bold : FontWeights.Normal;
            AutomationProperties.SetItemStatus(b, on ? "chosen" : "");
        }
    }

    protected static string Plain(string label) => label.Replace("_", "", StringComparison.Ordinal);
}

/// <summary>The number converter: the Learn pages' try-number, in 8 bits, 16 bits or BCD.</summary>
internal sealed class NumberToolWindow : ToolWindow
{
    public NumberToolWindow()
        : base("The number converter", "The number converter",
            "Click a bit to switch it on or off, or type a number: the same value is shown in decimal, binary and hexadecimal. A PLC " +
            "keeps numbers as bits like these (an INT tag is a 16-bit word); BCD is how thumbwheel switches and numeric displays send " +
            "a decimal digit as four bits. Nothing here counts toward your progress.", 940, 640)
    {
        var first = Choice("_8 bits", "A byte: 0 to 255", () => Show("8 bits"));
        Choice("_16 bits", "A 16-bit word, as an INT tag or an input module holds it", () => Show("16 bits"));
        Choice("_BCD", "Binary-coded decimal: four bits for each decimal digit", () => Show("bcd"));
        Mark(first);
        Show("8 bits");
    }

    private void Show(string mode)
    {
        Host.Content = TryWidgets.Number(mode);
        Said.Text = mode == "bcd" ? "BCD: each decimal digit is its own group of four bits." : $"{mode}: each bit is worth twice the one to its right.";
    }
}

/// <summary>The truth table and logic rung: type an expression, then switch its inputs (the Learn pages' try-logic).</summary>
internal sealed class LogicToolWindow : ToolWindow
{
    private readonly TextBox _expression = new() { Width = 360, Padding = new Thickness(4, 3, 4, 3), Margin = new Thickness(0, 0, 8, 0) };

    public LogicToolWindow()
        : base("The truth table and rung", "The truth table and rung",
            "Type a logic expression with names for the inputs and AND, OR, NOT and XOR (brackets too; up to four inputs), then press " +
            "Show. You get its truth table and the same logic as a ladder rung: AND is contacts in series, OR is paths side by side, " +
            "NOT is a normally closed contact. Switch the inputs to see where power passes. Nothing here counts toward your progress.", 1000, 760)
    {
        var label = new Label { Content = "_Expression:", Target = _expression, VerticalAlignment = VerticalAlignment.Center, Padding = new Thickness(0, 0, 6, 0) };
        _expression.Text = "(Start OR Motor) AND NOT Stop";
        _expression.ToolTip = "For example: (Start OR Motor) AND NOT Stop, or Level1 XOR Level2. Names are letters and digits; up to four of them";
        AutomationProperties.SetName(_expression, "The logic expression");
        _expression.KeyDown += (_, e) => { if (e.Key == System.Windows.Input.Key.Enter) { e.Handled = true; ShowExpression(); } };
        var show = new Button { Content = "_Show", Padding = new Thickness(14, 4, 14, 4), Margin = new Thickness(0, 0, 8, 0), ToolTip = "Draws the truth table and the rung for the expression (Enter)" };
        show.Click += (_, _) => ShowExpression();
        Choices.Children.Add(label);
        Choices.Children.Add(_expression);
        Choices.Children.Add(show);
        foreach (var example in new[] { "A AND B", "A OR B", "(A OR B) AND NOT C", "Level1 XOR Level2" })
        {
            var b = new Button { Content = example, Margin = new Thickness(0, 0, 6, 0), Padding = new Thickness(8, 3, 8, 3), ToolTip = $"Puts {example} in the box and shows it" };
            b.Click += (_, _) => { _expression.Text = example; ShowExpression(); };
            Choices.Children.Add(b);
        }
        ShowExpression();
    }

    internal string Expression { get => _expression.Text; set => _expression.Text = value; }

    internal void ShowExpression()
    {
        try
        {
            var e = BooleanExpression.Parse(_expression.Text);
            if (e.Variables.Count == 0) throw new ContentException("The expression has no inputs: name at least one, such as A AND B.");
            Host.Content = TryWidgets.Logic(e);
            Said.Text = $"{e.Text}: {e.Variables.Count} input{(e.Variables.Count == 1 ? "" : "s")}, {1 << e.Variables.Count} rows. Click an input to switch it.";
        }
        catch (ContentException ex)
        {
            Said.Text = "That expression could not be read: " + ex.Message.Replace("The truth table", "the expression", StringComparison.Ordinal) +
                        " Write names joined by AND, OR, XOR and NOT, with brackets where needed, such as (A OR B) AND NOT C.";
            // The old table must not stay on screen as if it were this expression's (UX review 2026-12-01).
            var problem = new TextBlock
            {
                Text = Said.Text + " The table and the rung come back when the expression can be read.",
                TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 4, 0, 0),
                Foreground = new SolidColorBrush(Color.FromRgb(0xA4, 0x1E, 0x1E)),
            };
            AutomationProperties.SetLiveSetting(problem, AutomationLiveSetting.Assertive);
            Host.Content = problem;
        }
    }
}

/// <summary>Ohm's law and circuits: the Learn pages' try-circuit, one kind at a time.</summary>
internal sealed class OhmToolWindow : ToolWindow
{
    public OhmToolWindow()
        : base("Ohm's law and circuits", "Ohm's law and circuits",
            "A battery and resistors, drawn as a circuit. Move the sliders to change the voltage or a resistance: the current, the " +
            "voltage on each part and the power follow (I = V ÷ R, P = V × I). Wires carrying current are green and thick; a resistor " +
            "warms with its power. Nothing here counts toward your progress.", 1000, 760)
    {
        var first = Choice("_Ohm's law", "One resistor (a 480 Ω coil) on a battery", () => Show("ohms-law 24V Coil=480", "One resistor: I = V ÷ R."));
        Choice("_Series", "Resistors one after another: the same current through each", () => Show("series 24V R1=200 R2=400", "Series: the resistances add, and the voltage divides."));
        Choice("_Parallel", "Resistors side by side: the same voltage across each", () => Show("parallel 24V Coil=480 Light1=960 Light2=960", "Parallel: each branch takes its own current, and they add."));
        Choice("_AC and DC", "Where AC and DC are used in a control panel", () => Show("ac-dc", "AC and DC in a control panel."));
        Mark(first);
        Show("ohms-law 24V Coil=480", "One resistor: I = V ÷ R.");
    }

    private void Show(string spec, string said)
    {
        Host.Content = TryWidgets.Circuit(spec);
        Said.Text = said;
    }
}

/// <summary>
/// The free ladder editor: the Exercise tab's editor and machine, on a machine of the learner's choice, with no task and no tests.
/// The program for each machine is kept while the window is open; closing asks first when a program was changed and not saved.
/// </summary>
internal sealed class FreeLadderWindow : ToolWindow, global::Learning.Wpf.ILearningToolWindow
{
    private readonly ComboBox _machines = new() { Width = 300, Margin = new Thickness(0, 0, 12, 0) };
    private readonly MachineWorkspace _workspace = new();
    private readonly ScrollViewer _scroll = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false };
    private readonly Dictionary<string, string> _kept = [];
    private PlcContent? _content;
    private List<(string Title, ChallengeEntry Machine)> _list = [];
    private readonly HashSet<string> _unsaved = [];
    private bool _closingAsked, _closed;

    public FreeLadderWindow()
        : base("The free ladder editor", "The free ladder editor",
            "Choose a machine, then write any program for it and watch it run: the editor and the machine are the Exercise tab's, with " +
            "no task and no tests. Hold a push button down to press it. Nothing here counts toward your progress; your program is kept " +
            "while this window is open, and Save the program as… keeps it in a file.", 1500, 1000)
    {
        global::Learning.Wpf.ScreenFit.FitFirstSize(this, 1500, 1000);
        var label = new Label { Content = "_Machine:", Target = _machines, VerticalAlignment = VerticalAlignment.Center, Padding = new Thickness(0, 0, 6, 0) };
        AutomationProperties.SetName(_machines, "The machine to program");
        _machines.ToolTip = "The machine your program runs on: its inputs and outputs are declared for you. Each machine keeps its own program while this window is open";
        Choices.Children.Add(label);
        Choices.Children.Add(_machines);
        void Add(string text, string tip, Action act)
        {
            var b = new Button { Content = text, Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(10, 3, 10, 3), ToolTip = tip };
            b.Click += (_, _) => act();
            Choices.Children.Add(b);
        }
        Add("Ope_n a program…", "Opens a program saved from PLC+ (.plcprogram) in place of the one on screen (Undo brings it back)", () => _workspace.OpenProgram());
        Add("Sa_ve the program as…", "Saves the program on screen to a file you choose (.plcprogram)", () =>
        {
            if (_workspace.SaveProgram() && _machines.SelectedIndex >= 0) _unsaved.Remove(_list[_machines.SelectedIndex].Title);
        });
        Add("Save as a _picture…", "Saves the rungs as a picture (PNG), for a report or a handout", () => _workspace.SavePicture());

        _workspace.LoadWork = key => _kept.GetValueOrDefault(key);
        _workspace.SaveWork = (key, json) =>
        {
            _kept[key] = json;
            if (_machines.SelectedIndex >= 0) _unsaved.Add(_list[_machines.SelectedIndex].Title);
        };
        _workspace.StatusChanged += text => Said.Text = text;
        _scroll.Content = _workspace;
        _scroll.SizeChanged += (_, _) => _workspace.Height = Math.Max(720, _scroll.ActualHeight - 8);

        try
        {
            _content = new PlcContent(PlcContent.DefaultFolder);
            _list = _content.Challenges
                .GroupBy(c => c.Challenge.Scene, StringComparer.OrdinalIgnoreCase)
                .Select(g => (Title: SceneTitle(g.First()), Machine: g.First()))
                .OrderBy(x => x.Title, StringComparer.CurrentCulture).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            Said.Text = "PLC+ could not open its machines (the content folder beside PLCPlus.exe). Reinstall PLC+. Details for support: " + ex.Message;
        }
        foreach (var (title, _) in _list) _machines.Items.Add(title);
        _machines.SelectionChanged += (_, _) => ShowMachine();
        var motor = _list.FindIndex(x => x.Machine.Challenge.Scene.Contains("motor", StringComparison.OrdinalIgnoreCase));
        if (_list.Count > 0) _machines.SelectedIndex = Math.Max(0, motor);
        Closed += (_, _) => _closed = true;
        Closing += (_, e) =>
        {
            _workspace.CommitPendingEdit();
            if (_closingAsked || _unsaved.Count == 0) return;
            var which = string.Join(", ", _unsaved);
            if (!ChoiceWindow.Ask(this, "PLC+ — The free ladder editor", "Close without saving your programs?",
                    $"Your program{(_unsaved.Count == 1 ? "" : "s")} on {which} {(_unsaved.Count == 1 ? "is" : "are")} not saved, and the free ladder editor keeps nothing after it closes.",
                    "Close without saving", "Closes the editor; the unsaved programs are lost",
                    "Go back and save", "Keeps the editor open: choose the machine, then Save the program as…")) e.Cancel = true;
        };
    }

    /// <summary>The machines whose program was changed and not saved to a file.</summary>
    internal IReadOnlyCollection<string> Unsaved => _unsaved;

    /// <summary>The machines a learner can choose, by name (one per machine of the book).</summary>
    internal IReadOnlyList<string> Machines => [.. _list.Select(x => x.Title)];
    internal MachineWorkspace Workspace => _workspace;

    protected override UIElement Body() => new Border { Child = _scroll, Padding = new Thickness(18, 0, 18, 8) };

    private string SceneTitle(ChallengeEntry c)
    {
        try { return Scene.Load(File.ReadAllText(_content!.ScenePath(c.Challenge.Scene))).Title; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) { return c.Challenge.Scene; }
    }

    private void ShowMachine()
    {
        if (_content is null || _machines.SelectedIndex < 0) return;
        _workspace.CommitPendingEdit();
        var (title, machine) = _list[_machines.SelectedIndex];
        _workspace.LoadFree(_content, machine, title);
        Said.Text = _workspace.OpeningMessage ?? "";
    }

    public bool CloseForNextLearner()
    {
        Close();
        return _closed;   // false when the person chose to stay and save their program first
    }

    public void Discard()
    {
        _closingAsked = true;
        Close();
    }
}
