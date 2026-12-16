using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Shell.Tools;
using Learning.Shell.ViewModels;
using ScreenFit = Learning.Wpf.ScreenFit;

namespace Learning.Shell.Tests;

/// <summary>
/// The PlusBook readiness round (2026-12-01; PLUSBOOK-READINESS-ROUND.md): the window rules W.8–W.14 checked in the code — the path
/// hides to the left (W.8), Ask the AI on its own tab (W.9), feedback about a page (W.10), Fold the modules (W.11), the Print tab
/// (W.12), the outcomes and the courses they meet on each module's page (W.13), every screen fitting 1280 × 720 (W.14) — and the
/// free Tools (D8): the ladder editor, the number converter, the truth table and logic rung, Ohm's law, and Check a report.
/// </summary>
public sealed class ReadinessTests
{
    private static readonly string Data = Path.Combine(Path.GetTempPath(), "PLCPlus-window-tests", Guid.NewGuid().ToString("N")[..8]);

    static ReadinessTests() => Environment.SetEnvironmentVariable("PLCPLUS_DATA", Data);

    private static (MainWindow Window, LearnerFile File) NewWindow(string learner, bool fitToScreen = false)
    {
        var store = new LearnerStore(LearnerPlaces.DefaultLearnersFolder, LearnerPlaces.Options);
        Directory.CreateDirectory(store.Folder);
        var (file, _) = store.Create(learner + " " + Guid.NewGuid().ToString("N")[..6], null, "8642", DateTimeOffset.Now);
        var window = new MainWindow
        {
            WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000,
            ShowInTaskbar = false, ShowActivated = false, OfferBackupOnClose = false,
        };
        if (!fitToScreen) { window.Width = 1400; window.Height = 1000; }
        window.Show();
        return (window, file);
    }

    private static T? Find<T>(DependencyObject root, Func<T, bool> match) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T t && match(t)) return t;
            if (Find(child, match) is { } found) return found;
        }
        return null;
    }

    private static LearningItem Item(ShellViewModel vm, string number) => vm.Package.AllItems.First(i => i.Number == number);

    [Fact]
    public void The_path_hides_to_the_left_and_comes_back_kept_for_the_learner()
    {
        WpfHost.Run(() =>
        {
            var (window, file) = NewWindow("Menu Learner");
            try
            {
                window.SignIn(file);
                WpfHost.Pump();
                Assert.True(window.PathPanel.IsVisible);
                Assert.False(window.PathStrip.IsVisible);
                Assert.Equal("◂ Hide menu", window.HideMenuButton.Content);

                MainWindow.ToggleMenu.Execute(null, window);
                WpfHost.Pump();
                Assert.False(window.PathPanel.IsVisible);
                Assert.True(window.PathStrip.IsVisible);
                Assert.Equal(0, window.PathColumn.ActualWidth, 1);
                Assert.Equal("folded", file.Data.Preferences["pathPanel"]);

                // F2 (the same command) from the strip brings it back, at the width it had
                MainWindow.ToggleMenu.Execute(null, window);
                WpfHost.Pump();
                Assert.True(window.PathPanel.IsVisible);
                Assert.False(window.PathStrip.IsVisible);
                Assert.Equal("open", file.Data.Preferences["pathPanel"]);

                // W.11: the button that folds the modules says so; it opens a hidden path first
                MainWindow.ToggleMenu.Execute(null, window);
                window.FoldPartsButton.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                WpfHost.Pump();
                Assert.True(window.PathPanel.IsVisible);
                Assert.Equal("Fold the modules", window.FoldPartsButton.Content);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void Ask_the_AI_has_its_own_tab_and_My_notes_sends_feedback_about_the_page()
    {
        WpfHost.Run(() =>
        {
            var (window, file) = NewWindow("Notes Learner");
            try
            {
                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                vm.Select(Item(vm, "5.2"));
                WpfHost.Pump();

                // W.9 in the 3.5 order (W.21): My notes, Feedback, Ask the AI (optional), Print
                var tabs = window.ItemTabs.Items.Cast<TabItem>().ToList();
                Assert.Equal(tabs.IndexOf(window.NotesTab) + 1, tabs.IndexOf(window.FeedbackTab));
                Assert.Equal(tabs.IndexOf(window.FeedbackTab) + 1, tabs.IndexOf(window.AiTab));
                Assert.Equal(tabs.IndexOf(window.AiTab) + 1, tabs.IndexOf(window.PrintTab));
                Assert.Contains("(optional)", (string)window.AiTab.Header);
                Assert.IsType<Learning.Wpf.Controls.AiTutorPanel>(window.ItemAi);
                Assert.False(window.ItemNotes.AiTab);
                window.AskAiItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                WpfHost.Pump();
                Assert.Same(window.AiTab, window.ItemTabs.SelectedItem);
                var question = Find<TextBox>(window.ItemAi, t => System.Windows.Automation.AutomationProperties.GetName(t) == "Your question for the AI");
                Assert.NotNull(question);
                Assert.True(question!.MinHeight >= 80, "the question box is a paragraph high (W.9)");

                // W.16: Feedback moved from My notes to its own Feedback tab
                window.ItemTabs.SelectedItem = window.NotesTab;
                WpfHost.Pump();
                Assert.Null(Find<Button>(window.ItemNotes, b => (b.Content as string) == "Send feedback…"));

                window.ItemTabs.SelectedItem = window.FeedbackTab;
                WpfHost.Pump();
                var about = Find<CheckBox>(window.FeedbackView, c => (c.Content as string)?.StartsWith("About this page", StringComparison.Ordinal) == true);
                Assert.NotNull(about);
                Assert.Equal("About this page (5.2)", about!.Content);
                Assert.True(about.IsChecked);
                Assert.NotNull(Find<Button>(window.FeedbackView, b => (b.Content as string) == "Send feedback…"));
                Assert.EndsWith("&module=5.2", WebLinks.FeedbackAbout("5.2"));
                Assert.Matches(@"^https://softwareplus\.ai/feedback/\?program=plcplus&version=\d+\.\d+\.\d+&module=5\.2$", WebLinks.FeedbackAbout("5.2"));
                Assert.Equal(WebLinks.Feedback, WebLinks.FeedbackAbout(null));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void The_Print_tab_prints_the_module_without_its_check_and_a_module_in_development_says_so()
    {
        WpfHost.Run(() =>
        {
            var (window, file) = NewWindow("Print Learner");
            try
            {
                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                var item = Item(vm, "5.2");
                vm.Select(item);
                WpfHost.Pump();
                window.ItemTabs.SelectedItem = window.PrintTab;
                WpfHost.Pump();
                Assert.True(window.PrintView.Printable);
                var md = window.PrintView.Markdown;
                foreach (var i in item.Module.Items.Where(i => i.Kind != ItemKind.Assess)) Assert.Contains(i.Title, md);
                Assert.Contains("ETS1542C", md);   // W.13's table prints too
                var check = item.Module.Items.Single(i => i.Kind == ItemKind.Assess);
                Assert.DoesNotContain(check.Title + "\n", md);
                Assert.All(check.Quiz!.Questions, q => Assert.DoesNotContain(q.Prompt, md));

                // Module 9: written since 2026-12-01 (RR.9)
                var m9 = vm.Package.Modules.Single(m => m.Number == 9);
                var notice = Learning.Core.Content.ModulePrint.Markdown(vm.Package, m9, new ModulePrintOptions
                {
                    LockedNotice = m => m.Status == ModuleStatus.ComingLater ? "*Module 9 is in development.*" : null,
                });
                // Module 9 is written (2026-12-01): it prints its lessons, with ETS1540 among the courses, and Structured Text in 10.
                Assert.DoesNotContain("in development", notice);
                Assert.Contains("Scaling to engineering units", notice);
                Assert.Contains("ETS1540", notice);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void A_module_page_shows_the_courses_its_outcomes_meet()
    {
        WpfHost.Run(() =>
        {
            var (window, file) = NewWindow("Outcome Learner");
            try
            {
                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                var m6 = vm.Package.Modules.Single(m => m.Number == 6);
                vm.SelectModule(m6);
                WpfHost.Pump();
                var md = window.ModuleView.Markdown;
                var outcomes = md.IndexOf("## What you will be able to do", StringComparison.Ordinal);
                var courses = md.IndexOf("The courses these outcomes meet", StringComparison.Ordinal);
                Assert.True(outcomes >= 0 && courses > outcomes, "the courses come under What you will be able to do");
                Assert.Contains("ETS1542C (with lab)", md);
                Assert.Contains("ETS1542 (lecture)", md);
                Assert.Contains("Timers and counters", md);
                // the map covers every module, the ones in development too, and the content check is clean
                Assert.NotNull(vm.Package.OutcomeMap);
                Assert.Equal(12, vm.Package.Modules.Count(m => vm.Package.OutcomeMarkdown(m) is not null));
                Assert.Empty(Plc.Grading.PackageChecks.Validate(PlcContent.DefaultFolder));
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void The_five_free_Tools_are_on_the_Tools_page_and_each_opens()
    {
        WpfHost.Run(() =>
        {
            var (window, file) = NewWindow("Tools Learner");
            try
            {
                Assert.Equal(PlcTools.Ids, global::Learning.Wpf.ToolShelf.Tools.Select(t => t.Id));
                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                vm.Choose(vm.Tools);
                WpfHost.Pump();
                Assert.True(window.ToolsPage.IsVisible);
                Assert.Equal("This screen: Tools", window.HelpScreenTitle.Text);

                // each tool's window as the shelf makes it, but opened off-screen (never on the desktop while tests run)
                foreach (var tool in global::Learning.Wpf.ToolShelf.Tools)
                {
                    var id = tool.Id;
                    var w = tool.Create();
                    w.WindowStartupLocation = WindowStartupLocation.Manual;
                    w.Left = -32000; w.Top = -32000;
                    w.ShowInTaskbar = false; w.ShowActivated = false;
                    w.Show();
                    WpfHost.Pump();
                    try
                    {
                        Assert.True(w.IsVisible, id);
                        switch (w)
                        {
                            case FreeLadderWindow ladder:
                                Assert.True(ladder.Machines.Count >= 6, string.Join(", ", ladder.Machines));
                                Assert.True(ladder.Workspace.Free && ladder.Workspace.IsExercise);
                                Assert.Equal(Visibility.Collapsed, ladder.Workspace.GraderPanel.Visibility);   // no task, no tests
                                Assert.StartsWith("Your own program on:", ladder.Workspace.TitleText.Text);
                                Assert.Empty(ladder.Unsaved);   // nothing changed, so closing asks nothing
                                break;
                            case LogicToolWindow logic:
                                logic.Expression = "(A OR B) AND NOT C";
                                logic.ShowExpression();
                                WpfHost.Pump();
                                logic.Expression = "A AND (B";
                                logic.ShowExpression();   // a mistake is said in words, never thrown
                                break;
                        }
                    }
                    finally { w.Close(); }
                }
                Assert.False(global::Learning.Wpf.ToolShelf.AnyOpen);
            }
            finally { window.Close(); }
        });
    }

    [Fact]
    public void The_window_the_tools_and_the_dialogs_fit_a_1280_by_720_screen()
    {
        WpfHost.Run(() =>
        {
            ScreenFit.Register();
            ScreenFit.TestWorkArea = ScreenFit.TargetWorkArea;
            var target = ScreenFit.TargetWorkArea;
            var (window, file) = NewWindow("Screen Learner", fitToScreen: true);
            try
            {
                Assert.True(window.Width <= target.Width && window.Height <= target.Height, $"{window.Width} × {window.Height}");
                Assert.True(window.MinWidth <= target.Width && window.MinHeight <= target.Height, $"min {window.MinWidth} × {window.MinHeight}");
                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                vm.Select(Item(vm, "5.2"));
                WpfHost.Pump();
                foreach (var tab in new[] { window.LearnTab, window.ExerciseTab, window.NotesTab, window.AiTab, window.PrintTab, window.FeedbackTab })
                {
                    window.ItemTabs.SelectedItem = tab;
                    WpfHost.Pump();
                    window.UpdateLayout();
                    var root = (FrameworkElement)window.Content;
                    var box = window.ItemTabs.TransformToAncestor(root).TransformBounds(new Rect(0, 0, window.ItemTabs.ActualWidth, window.ItemTabs.ActualHeight));
                    Assert.True(box.Right <= root.ActualWidth + 0.5 && box.Bottom <= root.ActualHeight + 0.5, $"{tab.Header}: the tabs end at {box} in {root.ActualWidth:0} × {root.ActualHeight:0}");
                    Assert.True(window.PageColumn.ActualWidth >= 500, $"{tab.Header}: the page is {window.PageColumn.ActualWidth:0} wide");
                }

                foreach (var w in new Window[] { PlcAbout.Create(), new VerifyWindow(null), new FreeLadderWindow(), new NumberToolWindow(), new LogicToolWindow(), new OhmToolWindow(), new Learning.Wpf.WhatsNewDialog([]) })
                {
                    w.WindowStartupLocation = WindowStartupLocation.Manual;
                    w.Left = -32000; w.Top = -32000;   // off-screen: ScreenFit leaves such a window where it is, and its size is still measured
                    w.ShowInTaskbar = false; w.ShowActivated = false;
                    w.Show();
                    WpfHost.Pump();
                    try
                    {
                        Assert.True(w.ActualWidth <= target.Width + 1 && w.ActualHeight <= target.Height + 1, $"{w.GetType().Name} is {w.ActualWidth:0} × {w.ActualHeight:0}");
                        Assert.True(w.MinWidth <= target.Width && w.MinHeight <= target.Height, w.GetType().Name);
                    }
                    finally { w.Close(); }
                }
            }
            finally { window.Close(); ScreenFit.TestWorkArea = null; }
        });
    }

    [Fact]
    public void Phase_B_identity_feedback_tab_and_lazy_glossary_work()
    {
        WpfHost.Run(() =>
        {
            var (window, file) = NewWindow("PhaseB Learner");
            try
            {
                Assert.Equal("PLC+", Learning.Core.LearningApp.Identity?.Name);
                Assert.Equal("plcplus", Learning.Wpf.LearningProgram.SiteFolder);
                Assert.Equal("PLC1", Learning.Core.LearningApp.Identity?.ReportPrefix);

                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                var item = Item(vm, "5.2");
                vm.Select(item);
                WpfHost.Pump();

                // Switch to Exercise first, then Feedback: Feedback captures Exercise tab and item ID, diagnostics default-off
                window.ItemTabs.SelectedItem = window.ExerciseTab;
                WpfHost.Pump();
                window.ItemTabs.SelectedItem = window.FeedbackTab;
                WpfHost.Pump();

                Assert.False(window.FeedbackView.IncludeDiagnostics);
                var url = window.FeedbackView.CurrentUrl();
                Assert.Contains("program=plcplus", url, StringComparison.Ordinal);
                Assert.Contains("&module=5.2", url, StringComparison.Ordinal);
                Assert.Contains("&item=" + Uri.EscapeDataString(item.Id), url, StringComparison.Ordinal);
                Assert.Contains("&tab=Exercise", url, StringComparison.Ordinal);
                Assert.DoesNotContain("&diag=", url, StringComparison.Ordinal);

                window.FeedbackView.IncludeDiagnostics = true;
                var diagUrl = window.FeedbackView.CurrentUrl();
                Assert.Contains("&diag=", diagUrl, StringComparison.Ordinal);
                Assert.Contains("PLC+", window.FeedbackView.DiagnosticsPreviewText, StringComparison.Ordinal);
                Assert.Contains(item.Id, window.FeedbackView.DiagnosticsPreviewText, StringComparison.Ordinal);

                // Glossary opens cleanly using lazy ContentPackage.GlossaryUsedIn
                vm.ShowGlossaryCommand.Execute(null);
                WpfHost.Pump();
                Assert.True(window.GlossaryPage.IsVisible);
                Assert.NotEmpty(vm.Package.GlossaryUsedIn);
            }
            finally { window.Close(); }
        });
    }
}
