using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Plc.Dialects.Iec;
using Plc.Engine;

namespace Learning.Shell;

// The Structured Text editor (module 10): when an exercise's program is in Structured Text, My program is a text box instead of
// the ladder editor. About a second after the learner stops typing, the text is checked, kept, and the PLC restarts with it;
// the problems are listed with their lines, and the program panel shows the values now.
public partial class MachineWorkspace
{
    private bool _stEditing;
    private PlcProject? _stProject;
    private IReadOnlyList<Diagnostic> _stDiagnostics = [];
    private DispatcherTimer? _stTimer;
    private bool _stLoading;

    private void StartTextEditing(PlcProject project)
    {
        _stEditing = true;
        _stProject = project;
        _stTimer ??= new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(900) };
        _stTimer.Tick -= StTimer_Tick;
        _stTimer.Tick += StTimer_Tick;
        _stLoading = true;
        StEditor.Text = project.Programs.First(p => p.IsStructuredText).Text ?? "";
        _stLoading = false;
        _editedJson = ProjectJson.Serialize(project);
        _programJson = _editedJson;
        _stDiagnostics = ProjectValidator.Validate(project, IecDialect.Instance);
        EditorTools.Visibility = Visibility.Collapsed;
        StEditorPanel.Visibility = Visibility.Visible;
        ProblemsExpander.Visibility = Visibility.Visible;
        ProgramNote.Text = "My program, in Structured Text. About a second after you stop typing, the PLC restarts with it; problems are listed with their line under Problems. Under the box: the values as it runs.";
        LadderScroller.ToolTip = "The values of the program's tags now, as the PLC runs My program.";
        ProblemsExpander.ToolTip = "What is wrong with the program, line by line. Choose one to put the cursor on its line.";
        System.Windows.Automation.AutomationProperties.SetName(ProblemsList, "Problems in the program; choose one to put the cursor on its line");
        PowerUp();
        UpdateTextProblems();
        StEditor_SelectionChanged(this, new RoutedEventArgs());
    }

    private void LeaveTextEditor()
    {
        if (!_stEditing) return;
        _stTimer?.Stop();
        _stEditing = false;
        _stProject = null;
        _stDiagnostics = [];
        StEditorPanel.Visibility = Visibility.Collapsed;
        ProblemsExpander.ToolTip = "What is wrong with the program, rung by rung. Choose one to go to it.";
        System.Windows.Automation.AutomationProperties.SetName(ProblemsList, "Problems in the program; choose one to select the element it is about");
    }

    /// <summary>True while My program is Structured Text (the screen's help and messages say so).</summary>
    public bool IsStructuredText => _stEditing || (_programJson.Contains("\"language\": \"st\"", StringComparison.Ordinal));

    private void StEditor_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_stLoading || !_stEditing) return;
        _stTimer!.Stop();
        _stTimer.Start();
    }

    private void StTimer_Tick(object? sender, EventArgs e)
    {
        _stTimer!.Stop();
        FlushText();
    }

    /// <summary>Applies what is typed: keeps it, checks it, and restarts the PLC with it. Nothing happens if the text is unchanged.</summary>
    private void FlushText()
    {
        if (!_stEditing || _stProject is null) return;
        _stTimer?.Stop();
        var unit = _stProject.Programs.First(p => p.IsStructuredText);
        if (unit.Text == StEditor.Text) return;
        unit.Text = StEditor.Text;
        var json = ProjectJson.Serialize(_stProject);
        _editedJson = json;
        _programJson = json;
        _replay = null;
        ResumeAfterReplay();
        _failedIndex = -1;
        ReplayButton.Visibility = Visibility.Collapsed;
        Save();
        _stDiagnostics = ProjectValidator.Validate(_stProject, IecDialect.Instance);
        PowerUp();
        UpdateTextProblems();
        if (ResultsList.ItemsSource is not null)
        {
            ResultsList.ItemsSource = new[] { "The program has changed since this check. Press Check my program again to test the new one." };
            ScoreText.Text = "";
            ScoreText.ToolTip = null;
        }
        var errors = _stDiagnostics.Count(d => d.Severity == Severity.Error);
        SetStatus(errors == 0 ? "My program is running with your change." : $"My program has {errors} problem{(errors == 1 ? "" : "s")} to fix (listed under Problems); the PLC waits until they are fixed.");
    }

    private void UpdateTextProblems()
    {
        var errors = _stDiagnostics.Count(d => d.Severity == Severity.Error);
        ProblemsExpander.Header = _stDiagnostics.Count == 0 ? "Problems: none" : $"Problems: {errors} to fix, {_stDiagnostics.Count - errors} to look at";
        ProblemsList.ItemsSource = _stDiagnostics.Select(d => new ProblemItem(
            $"{(d.Severity == Severity.Error ? "✗" : "⚠")} {(d.ElementPath == "st" ? $"Line {d.Rung}" : d.Program)}: {d.Message}", d)).ToList();
    }

    /// <summary>A problem chosen in the list: the cursor goes to its line.</summary>
    private void GoToTextLine(Diagnostic d)
    {
        if (d.ElementPath != "st" || d.Rung <= 0) return;
        var line = Math.Min(d.Rung, StEditor.LineCount) - 1;
        if (line < 0) return;
        StEditor.Focus();
        StEditor.CaretIndex = StEditor.GetCharacterIndexFromLineIndex(line);
        StEditor.ScrollToLine(line);
    }

    private void StEditor_SelectionChanged(object sender, RoutedEventArgs e)
    {
        var line = StEditor.GetLineIndexFromCharacterIndex(StEditor.CaretIndex);
        var col = StEditor.CaretIndex - (line >= 0 ? StEditor.GetCharacterIndexFromLineIndex(line) : 0);
        StCaretText.Text = line < 0 ? "" : $"Line {(line + 1).ToString(CultureInfo.InvariantCulture)}, column {(col + 1).ToString(CultureInfo.InvariantCulture)}";
    }

    private void StartAgainText()
    {
        if (_current is null) return;
        var menu = new ContextMenu { PlacementTarget = StStartAgainButton };
        void Add(string header, string tip, Func<PlcProject> make)
        {
            var item = new MenuItem { Header = header, ToolTip = tip };
            item.Click += (_, _) =>
            {
                var project = make();
                var unit = project.Programs.FirstOrDefault(p => p.IsStructuredText);
                if (unit is null)
                {
                    SetStatus("That program is ladder, not Structured Text, so it cannot go in the text box.");
                    return;
                }
                // Replaced as typing would be, so Ctrl+Z in the box brings the learner's text back.
                StEditor.Focus();
                StEditor.SelectAll();
                StEditor.SelectedText = unit.Text ?? "";
                FlushText();
                StEditor.Focus();
                SetStatus("Started again. Ctrl+Z in the text box brings back what was there.");
            };
            menu.Items.Add(item);
        }
        if (_current.Challenge.StartProgram is not null)
            Add("_The program this exercise starts with", "The program as the exercise gave it to you", StartForExercise);
        foreach (var p in _current.Programs.Skip(Free ? 0 : 1))
        {
            var file = p.File;
            var path = Path.Combine(ContentDir, file);
            if (!File.ReadAllText(path).Contains("\"language\": \"st\"", StringComparison.Ordinal)) continue; // ladder cannot go in the box
            Add($"A copy of \"{p.Title}\"", p.Note, () => ProjectJson.Deserialize(File.ReadAllText(path)));
        }
        menu.IsOpen = true;
    }
}
