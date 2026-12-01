using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Shell.ViewModels;

namespace Learning.Shell.Tests;

/// <summary>
/// Modules 9, 10 and 12 in the window (plan RR.9, 2026-12-01): every new item opens on every tab; the Structured Text editor takes
/// a program, runs it and checks it; the new machine parts are drawn and say what they are doing; code blocks keep their lines.
/// </summary>
public sealed class AdvancedModulesTests
{
    private static readonly string Data = Path.Combine(Path.GetTempPath(), "PLCPlus-window-tests", Guid.NewGuid().ToString("N")[..8]);

    static AdvancedModulesTests() => Environment.SetEnvironmentVariable("PLCPLUS_DATA", Data);

    private static (MainWindow Window, ShellViewModel Vm) Open()
    {
        var store = new LearnerStore(LearnerPlaces.DefaultLearnersFolder, LearnerPlaces.Options);
        Directory.CreateDirectory(store.Folder);
        var (file, _) = store.Create("Advanced " + Guid.NewGuid().ToString("N")[..6], null, "8642", DateTimeOffset.Now);
        var window = new MainWindow
        {
            WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, Width = 1400, Height = 1000,
            ShowInTaskbar = false, ShowActivated = false, OfferBackupOnClose = false,
        };
        window.Show();
        window.SignIn(file);
        WpfHost.Pump();
        return (window, (ShellViewModel)window.DataContext);
    }

    private static void Click(ButtonBase b) => b.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

    private static IEnumerable<T> All<T>(DependencyObject root) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T t) yield return t;
            foreach (var x in All<T>(child)) yield return x;
        }
    }

    [Fact]
    public void Every_item_of_modules_9_10_and_12_opens_on_every_tab()
    {
        WpfHost.Run(() =>
        {
            var (window, vm) = Open();
            try
            {
                var items = vm.Package.AllItems.Where(i => i.Module.Number is 9 or 10 or 12).ToList();
                Assert.Equal(19, items.Count);   // 6 + 5 + 5 items and three module checks
                foreach (var item in items)
                {
                    vm.Select(item);
                    WpfHost.Pump();
                    foreach (var tab in new[] { window.LearnTab, window.ExampleTab, window.ExerciseTab, window.ReferenceTab, window.PrintTab })
                    {
                        window.ItemTabs.SelectedItem = tab;
                        WpfHost.Pump();
                    }
                    Assert.DoesNotContain("went wrong", window.StatusText.Text, StringComparison.OrdinalIgnoreCase);
                }
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void The_Structured_Text_editor_runs_and_checks_My_program()
    {
        WpfHost.Run(() =>
        {
            var (window, vm) = Open();
            try
            {
                vm.Select(vm.Package.AllItems.First(i => i.Number == "10.1"));
                WpfHost.Pump();
                window.ItemTabs.SelectedItem = window.ExerciseTab;
                WpfHost.Pump();
                var ws = window.ExerciseWorkspace;
                Assert.Equal(Visibility.Visible, ws.StEditorPanel.Visibility);
                Assert.Equal(Visibility.Collapsed, ws.EditorTools.Visibility);   // no ladder tools for a text program
                Assert.Contains("My program, in Structured Text", ws.StEditor.Text);

                // A mistake: listed with its line, and the PLC waits.
                ws.StEditor.Text = "Mixer := StartPB AND Stopp;";
                ws.CommitPendingEdit();
                WpfHost.Pump();
                var problems = ws.ProblemsList.Items.Cast<object>().Select(o => o.ToString()!).ToList();
                Assert.Contains(problems, p => p.Contains("Line 1", StringComparison.Ordinal) && p.Contains("Stopp", StringComparison.Ordinal));

                // The working program: no problems, it runs, and Check my program passes.
                ws.StEditor.Text = "Mixer := (StartPB OR Mixer) AND StopPB AND NOT LidOpen;\nRunLight := Mixer;\nLidLight := LidOpen;\n";
                ws.CommitPendingEdit();
                WpfHost.Pump();
                Assert.Equal("Problems: none", ws.ProblemsExpander.Header);
                Assert.Contains("RunLight := Mixer;", ws.ProgramJson, StringComparison.Ordinal);
                Click(ws.CheckButton);
                WpfHost.Pump();
                Assert.StartsWith("Passed", ws.ScoreText.Text, StringComparison.Ordinal);
                // The values panel under the box lists the tags, not the text again.
                Assert.Contains(All<TextBlock>(ws.LadderCanvas), t => t.Text.StartsWith("Values now", StringComparison.Ordinal));
                Assert.DoesNotContain(All<TextBlock>(ws.LadderCanvas), t => t.Text.Contains("RunLight := Mixer", StringComparison.Ordinal));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void The_Example_shows_Structured_Text_with_its_values_and_the_new_machine_parts_say_what_they_do()
    {
        WpfHost.Run(() =>
        {
            var (window, vm) = Open();
            try
            {
                vm.Select(vm.Package.AllItems.First(i => i.Number == "10.1"));
                WpfHost.Pump();
                window.ItemTabs.SelectedItem = window.ExampleTab;
                WpfHost.Pump();
                Assert.Contains(All<TextBlock>(window.ExampleWorkspace.LadderCanvas), t => t.Text.StartsWith("Fan := (AutoMode", StringComparison.Ordinal));

                // 9.5's water bath: the process, the transmitter, the thumbwheel and the trend, each in words.
                vm.Select(vm.Package.AllItems.First(i => i.Number == "9.5"));
                WpfHost.Pump();
                window.ItemTabs.SelectedItem = window.ExampleTab;
                WpfHost.Pump();
                var states = window.ExampleWorkspace.StateList.Items.Cast<string>().ToList();
                Assert.Contains(states, s => s.StartsWith("Water bath: 20.0 °C", StringComparison.Ordinal));
                Assert.Contains(states, s => s.StartsWith("Bath temperature: 20 °C, 7.20 mA, raw 7200", StringComparison.Ordinal));
                Assert.Contains(states, s => s.StartsWith("Trend:", StringComparison.Ordinal));

                // 12.4's drive and 12.1's HMI message.
                vm.Select(vm.Package.AllItems.First(i => i.Number == "12.1"));
                WpfHost.Pump();
                window.ItemTabs.SelectedItem = window.ExampleTab;
                WpfHost.Pump();
                Assert.Contains(window.ExampleWorkspace.StateList.Items.Cast<string>(), s => s == "Compressor status (HMI): Off");
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void A_code_block_keeps_its_lines_in_a_fixed_width_font()
    {
        WpfHost.Run(() =>
        {
            var (window, vm) = Open();
            try
            {
                vm.Select(vm.Package.AllItems.First(i => i.Number == "10.2"));
                WpfHost.Pump();
                var code = window.LearnView.Document.Blocks.OfType<Paragraph>().First(p => p.FontFamily.Source == "Consolas");
                var text = new TextRange(code.ContentStart, code.ContentEnd).Text;
                Assert.Contains("IF Level > 90.0 THEN" + Environment.NewLine + "    Alarm := TRUE;", text, StringComparison.Ordinal);
            }
            finally { window.Close(); }
        });
    }

    /// <summary>Pictures of the new screens for a person to look at (PLCPLUS_SHOTS=folder); does nothing otherwise.</summary>
    [Fact]
    public void Pictures_of_the_new_screens()
    {
        var folder = Environment.GetEnvironmentVariable("PLCPLUS_SHOTS");
        if (string.IsNullOrEmpty(folder)) return;
        Directory.CreateDirectory(folder);
        WpfHost.Run(() =>
        {
            var (window, vm) = Open();
            try
            {
                void Shot(string number, TabItem tab, FrameworkElement what, string name, int runMs = 0)
                {
                    vm.Select(vm.Package.AllItems.First(i => i.Number == number));
                    WpfHost.Pump();
                    window.ItemTabs.SelectedItem = tab;
                    WpfHost.Pump();
                    var until = DateTime.Now.AddMilliseconds(runMs);
                    while (DateTime.Now < until) WpfHost.Pump();
                    what.UpdateLayout();
                    var bmp = new System.Windows.Media.Imaging.RenderTargetBitmap(Math.Max(1, (int)what.ActualWidth), Math.Max(1, (int)what.ActualHeight), 96, 96, PixelFormats.Pbgra32);
                    bmp.Render(what);
                    var enc = new System.Windows.Media.Imaging.PngBitmapEncoder();
                    enc.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bmp));
                    using var f = File.Create(Path.Combine(folder, name + ".png"));
                    enc.Save(f);
                }
                Shot("9.5", window.ExampleTab, window.ExampleWorkspace, "m9-5-example-bath", 6000);
                Shot("9.5", window.ExerciseTab, window.ExerciseWorkspace, "m9-5-exercise-level");
                Shot("9.1", window.ExerciseTab, window.ExerciseWorkspace, "m9-1-exercise-loop");
                Shot("10.1", window.ExampleTab, window.ExampleWorkspace, "m10-1-example-fan-st", 500);
                Shot("10.1", window.ExerciseTab, window.ExerciseWorkspace, "m10-1-exercise-st-editor");
                Shot("10.2", window.LearnTab, window.LearnView, "m10-2-learn-code");
                Shot("12.1", window.ExampleTab, window.ExampleWorkspace, "m12-1-example-hmi");
                Shot("12.3", window.ExerciseTab, window.ExerciseWorkspace, "m12-3-exercise-guard");
                Shot("12.4", window.ExerciseTab, window.ExerciseWorkspace, "m12-4-exercise-vfd", 2000);
            }
            finally { window.Close(); }
        });
    }
}
