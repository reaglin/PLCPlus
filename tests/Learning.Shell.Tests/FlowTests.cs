using System.IO;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Shell.ViewModels;
using Learning.Wpf.Shell;
using ScreenFit = Learning.Wpf.ScreenFit;

namespace Learning.Shell.Tests;

/// <summary>
/// 3.5.0 on Learning Core 3.6.1 (Ron 2026-12-16, LearningCore docs/OWN-WINDOW-3.5.md): PLC+'s own window with the 3.5 parts — the
/// tabs in flow order and in three groups (W.21), Next and Previous through an item into the next, instructors' contributions on
/// their tabs and in the strips under the Example and the Exercise, and Contribute… (W.22). Every window opens off-screen; with
/// PLCPLUS_FLOW_SHOTS=folder the screens are saved as pictures (rendered off-screen, never a screen grab).
/// </summary>
public sealed class FlowTests
{
    private static readonly string Data = Path.Combine(Path.GetTempPath(), "PLCPlus-window-tests", Guid.NewGuid().ToString("N")[..8]);

    static FlowTests()
    {
        Environment.SetEnvironmentVariable("PLCPLUS_DATA", Data);
        Environment.SetEnvironmentVariable("PLUSBOOK_OFFLINE", "1");   // no live read of contributions.json in the tests
    }

    private static (MainWindow Window, ShellViewModel Vm) OpenSignedIn(bool fitToScreen = false)
    {
        var store = new LearnerStore(LearnerPlaces.DefaultLearnersFolder, LearnerPlaces.Options);
        Directory.CreateDirectory(store.Folder);
        var (file, _) = store.Create("Flow Learner " + Guid.NewGuid().ToString("N")[..6], null, "8642", DateTimeOffset.Now);
        var window = new MainWindow
        {
            WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000,
            ShowInTaskbar = false, ShowActivated = false, OfferBackupOnClose = false,
        };
        if (!fitToScreen) { window.Width = 1400; window.Height = 1000; }
        window.Show();
        WpfHost.Pump();
        window.SignIn(file);
        WpfHost.Pump();
        return (window, (ShellViewModel)window.DataContext);
    }

    private static LearningItem Item(ShellViewModel vm, string number) => vm.Package.AllItems.First(i => i.Number == number);

    private static void Open(MainWindow w, ShellViewModel vm, LearningItem item)
    {
        vm.Select(item);
        WpfHost.Pump();
        Assert.Equal(item.Id, vm.CurrentItem?.Id);
    }

    private static void Press(Button b)
    {
        Assert.True(b.IsEnabled, $"{b.Content} is off");
        ((IInvokeProvider)new ButtonAutomationPeer(b).GetPattern(PatternInterface.Invoke)!).Invoke();
        WpfHost.Pump();
    }

    private static string Words(TabItem t) => ((string)t.Header).Replace("_", "", StringComparison.Ordinal);

    /// <summary>The window drawn off-screen into a PNG (PLCPLUS_FLOW_SHOTS=folder); nothing otherwise.</summary>
    private static void Shot(Window w, string name)
    {
        var folder = Environment.GetEnvironmentVariable("PLCPLUS_FLOW_SHOTS");
        if (string.IsNullOrEmpty(folder)) return;
        Directory.CreateDirectory(folder);
        WpfHost.Pump();
        w.UpdateLayout();
        var root = (FrameworkElement)w.Content;
        var bmp = new RenderTargetBitmap(Math.Max(1, (int)root.ActualWidth), Math.Max(1, (int)root.ActualHeight), 96, 96, PixelFormats.Pbgra32);
        var back = new DrawingVisual();
        using (var dc = back.RenderOpen()) dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, root.ActualWidth, root.ActualHeight));
        bmp.Render(back);
        bmp.Render(root);
        var png = new PngBitmapEncoder();
        png.Frames.Add(BitmapFrame.Create(bmp));
        using var f = File.Create(Path.Combine(folder, name + ".png"));
        png.Save(f);
    }

    [Fact]
    public void The_tabs_are_in_flow_order_in_three_groups_and_Ctrl_3_is_Laboratory()
    {
        WpfHost.Run(() =>
        {
            var (w, vm) = OpenSignedIn();
            try
            {
                var names = w.ItemTabs.Items.OfType<TabItem>().Select(t => t.Name).ToList();
                Assert.Equal(["LearnTab", "ExampleTab", "LabTab", "ExerciseTab", "ReviewTab", "ReferenceTab", "ResourcesTab", "ClassTab",
                              "NotesTab", "FeedbackTab", "AiTab", "PrintTab"], names);
                foreach (var t in new[] { w.LearnTab, w.ExampleTab, w.LabTab, w.ExerciseTab, w.ReviewTab })
                    Assert.Equal(TabGroup.Learning, w.Flow.GroupOf(t));
                foreach (var t in new[] { w.ReferenceTab, w.ResourcesTab, w.ClassTab })
                    Assert.Equal(TabGroup.Instructor, w.Flow.GroupOf(t));
                foreach (var t in new[] { w.NotesTab, w.FeedbackTab, w.AiTab, w.PrintTab })
                    Assert.Equal(TabGroup.Utility, w.Flow.GroupOf(t));
                // color is never the only sign: each tooltip starts with its group's name
                Assert.StartsWith("For learning: ", (string)w.ExerciseTab.ToolTip);
                Assert.StartsWith("Course and references: ", (string)w.ReferenceTab.ToolTip);
                Assert.StartsWith("Your notes and tools: ", (string)w.FeedbackTab.ToolTip);

                Open(w, vm, Item(vm, "5.2"));
                MainWindow.ShowTab.Execute("LabTab", w);
                WpfHost.Pump();
                Assert.Same(w.LabTab, w.ItemTabs.SelectedItem);
                MainWindow.ShowTab.Execute("ExerciseTab", w);
                WpfHost.Pump();
                Assert.Same(w.ExerciseTab, w.ItemTabs.SelectedItem);
                // the item's own tooltips keep their group's name and say the new shortcut
                Assert.StartsWith("For learning: ", (string)w.ExerciseTab.ToolTip);
                Assert.Contains("(Ctrl+4)", (string)w.ExerciseTab.ToolTip);
                Assert.Contains("(Ctrl+3)", (string)w.LabTab.ToolTip);
                // the machine on the Exercise tab is still there, as before
                Assert.Equal(Visibility.Visible, w.ExerciseWorkspace.Visibility);
                // W.19: the Resources tab lists Astra's resources (content/plcplus-foundations/resources.json)
                w.ItemTabs.SelectedItem = w.ResourcesTab;
                WpfHost.Pump();
                w.ResourcesView.SelectedScopeIndex = 2;   // the whole book
                w.ResourcesView.RefreshList();
                Assert.True(w.ResourcesView.DisplayedCount >= 20, $"{w.ResourcesView.DisplayedCount} resources for the whole book");
                Shot(w, "flow-resources");
            }
            finally { w.Close(); }
        });
    }

    [Fact]
    public void Next_goes_through_an_items_learning_tabs_into_the_next_and_Previous_comes_back()
    {
        WpfHost.Run(() =>
        {
            var (w, vm) = OpenSignedIn();
            try
            {
                var item = Item(vm, "5.2");   // an example machine, a lab sheet, an exercise and a review
                Open(w, vm, item);
                Assert.Same(w.LearnTab, w.ItemTabs.SelectedItem);
                Assert.Equal("Next: Example ▸", (string)w.NextButton.Content);
                var steps = new List<TabItem> { (TabItem)w.ItemTabs.SelectedItem };
                for (var guard = 0; guard < 6 && w.Flow.StepOf((TabItem)w.ItemTabs.SelectedItem) != LearningStep.Review; guard++)
                {
                    var words = (string)w.NextButton.Content;
                    Press(w.NextButton);
                    var shown = (TabItem)w.ItemTabs.SelectedItem;
                    Assert.Equal($"Next: {TabFlow.Name(w.Flow.StepOf(shown)!.Value)} ▸", words);
                    steps.Add(shown);
                }
                Assert.Equal([w.LearnTab, w.ExampleTab, w.LabTab, w.ExerciseTab, w.ReviewTab], steps);

                // after Review: the next item, on its Learn tab
                var next = vm.NextInOrder(item)!;
                Assert.Equal($"Next item: {next.Number} ▸", (string)w.NextButton.Content);
                Press(w.NextButton);
                Assert.Equal(next.Id, vm.CurrentItem?.Id);
                Assert.Same(w.LearnTab, w.ItemTabs.SelectedItem);

                // Previous from Learn: back to the item before, on its last step (Review)
                Assert.Equal($"◂ Previous item: {item.Number}", (string)w.PreviousButton.Content);
                Press(w.PreviousButton);
                Assert.Equal(item.Id, vm.CurrentItem?.Id);
                Assert.Same(w.ReviewTab, w.ItemTabs.SelectedItem);

                // from a tab outside the flow, Previous goes back to the learning tab shown last
                w.ItemTabs.SelectedItem = w.NotesTab;
                WpfHost.Pump();
                Assert.Equal("◂ Back to: Review", (string)w.PreviousButton.Content);
                Press(w.PreviousButton);
                Assert.Same(w.ReviewTab, w.ItemTabs.SelectedItem);

                // Go ▸ Next item (Ctrl+Shift+PgDn) goes a whole item from any tab; Alt+PgDn a step
                w.ItemTabs.SelectedItem = w.ExampleTab;
                WpfHost.Pump();
                MainWindow.NextStep.Execute(null, w);
                WpfHost.Pump();
                Assert.Same(w.LabTab, w.ItemTabs.SelectedItem);
                MainWindow.NextTopic.Execute(null, w);
                WpfHost.Pump();
                Assert.Equal(next.Id, vm.CurrentItem?.Id);
                Assert.Same(w.LearnTab, w.ItemTabs.SelectedItem);
            }
            finally { w.Close(); }
        });
    }

    [Fact]
    public void A_tab_with_nothing_on_it_is_skipped()
    {
        WpfHost.Run(() =>
        {
            var (w, vm) = OpenSignedIn();
            try
            {
                // an item with practice questions and no example or lab of its own
                var item = vm.Package.AllItems.First(i => i.Kind == ItemKind.Lesson && i.Exercise is null && i.Quiz is not null && i.Labs.Count == 0
                                                         && i.Example is null && ExamplePages.Split(i.Learn).Examples.Count == 0);
                Open(w, vm, item);
                Assert.Equal("Example –", Words(w.ExampleTab));
                Assert.Equal("Laboratory –", Words(w.LabTab));
                Assert.False(w.Flow.HasStep(LearningStep.Example));
                Assert.Equal("Next: Exercise ▸", (string)w.NextButton.Content);
                Press(w.NextButton);
                Assert.Same(w.ExerciseTab, w.ItemTabs.SelectedItem);
                Assert.StartsWith("# Laboratory\n\nNo laboratory exercise for this item.", w.LabView.Markdown);
                Assert.Contains("You can contribute laboratory or other exercises from the Feedback tab (Contribute…)", w.LabView.Markdown);
            }
            finally { w.Close(); }
        });
    }

    [Fact]
    public void A_contributed_example_is_in_the_strip_and_a_contributed_laboratory_makes_the_tab_a_step()
    {
        WpfHost.Run(() =>
        {
            var (w, vm) = OpenSignedIn();
            try
            {
                // an item with a machine example and an exercise, and no laboratory of its own
                var item = vm.Package.AllItems.First(i => i.Example is not null && i.Exercise is not null && i.Labs.Count == 0);
                Open(w, vm, item);
                Assert.Equal(0, w.ExampleStrip.Count);
                Assert.Contains("Add an example of your own", w.ExampleStrip.Invitation);
                Assert.Equal("Laboratory –", Words(w.LabTab));
                Assert.False(w.Flow.HasStep(LearningStep.Laboratory));

                var catalog = ContributionCatalog.Parse($$"""
                    { "program": "plcplus-foundations", "contributions": [
                      { "id": "c1", "kind": "example", "item": "{{item.Id}}", "title": "A conveyor on our trainer", "body": "Worked on our Allen-Bradley trainer.",
                        "contributor": { "name": "Ana Ruiz", "institution": "Valencia College" } },
                      { "id": "c2", "kind": "laboratory", "item": "{{item.Id}}", "title": "Our lab's version", "body": "Do it on the trainer." },
                      { "id": "c3", "kind": "explanation", "item": "{{item.Id}}", "title": "Another way to see it", "body": "Think of it so." }
                    ] }
                    """);
                w.UseContributions(catalog);
                WpfHost.Pump();
                Assert.Equal(1, w.ExampleStrip.Count);
                Assert.Equal(0, w.ExerciseStrip.Count);
                Assert.Contains("Another way to see it", w.LearnView.Markdown);
                Assert.Contains("Contributed by instructors", w.LabView.Markdown);
                Assert.Equal("Laboratory", Words(w.LabTab));
                Assert.True(w.Flow.HasStep(LearningStep.Laboratory));
                Assert.Same(w.ExampleStrip, w.ExampleStripHost.Child);
                Assert.Same(w.ExerciseStrip, w.ExerciseStripHost.Child);
                w.ItemTabs.SelectedItem = w.ExampleTab;
                WpfHost.Pump();
                Assert.Equal(Visibility.Visible, w.ExampleWorkspace.Visibility);   // the machine still runs above the strip
                Shot(w, "flow-contributed-example");
                w.ItemTabs.SelectedItem = w.ExerciseTab;
                Shot(w, "flow-exercise-invitation");

                // a live copy that could not be read keeps the bundled one (none in 3.5.0)
                w.UseContributions(null);
                Assert.Equal(0, w.ExampleStrip.Count);
                Assert.Equal("Laboratory –", Words(w.LabTab));
            }
            finally { w.Close(); }
        });
    }

    [Fact]
    public void Contribute_opens_the_contribution_form_about_the_page_and_tab()
    {
        WpfHost.Run(() =>
        {
            var (w, vm) = OpenSignedIn();
            try
            {
                var item = Item(vm, "5.2");
                Open(w, vm, item);
                w.ItemTabs.SelectedItem = w.ExampleTab;
                WpfHost.Pump();
                w.ItemTabs.SelectedItem = w.FeedbackTab;
                WpfHost.Pump();
                var url = w.FeedbackView.ContributeUrl();
                Assert.StartsWith("https://softwareplus.ai/contribute/?program=plcplus&version=", url);
                Assert.Contains("&item=" + Uri.EscapeDataString(item.Id), url);
                Assert.Contains("&tab=Example", url, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("&module=5.2", url);
                Shot(w, "flow-feedback-contribute");
            }
            finally { w.Close(); }
        });
    }

    [Fact]
    public void Every_tabs_words_fit_at_1280_by_720()
    {
        WpfHost.Run(() =>
        {
            ScreenFit.Register();
            ScreenFit.TestWorkArea = ScreenFit.TargetWorkArea;
            var (w, vm) = OpenSignedIn(fitToScreen: true);
            try
            {
                Assert.True(w.Width <= 1280 && w.Height <= 720, $"{w.Width} × {w.Height}");
                // the longest headers: an item of questions with no example or lab, and one with examples, a lab and a machine
                foreach (var item in new[]
                {
                    vm.Package.AllItems.First(i => i.Kind == ItemKind.Lesson && i.Exercise is null && i.Quiz is not null && i.Labs.Count == 0 && i.Example is null),
                    Item(vm, "5.2"),
                })
                {
                    Open(w, vm, item);
                    w.UpdateLayout();
                    Shot(w, $"flow-1280x720-{item.Number}");
                    var shown = w.ItemTabs.Items.OfType<TabItem>().Where(t => t.IsVisible).ToList();
                    foreach (var t in shown)
                    {
                        var box = t.TransformToAncestor(w.ItemTabs).TransformBounds(new Rect(0, 0, t.ActualWidth, t.ActualHeight));
                        Assert.True(box.Left >= -0.5 && box.Right <= w.ItemTabs.ActualWidth + 0.5, $"{Words(t)} at {box} in {w.ItemTabs.ActualWidth:0}");
                        if (t.Template.FindName("ContentSite", t) is FrameworkElement presenter)
                            Assert.True(presenter.ActualWidth + 0.5 >= presenter.DesiredSize.Width - presenter.Margin.Left - presenter.Margin.Right,
                                $"{Words(t)}: {presenter.ActualWidth:0} of {presenter.DesiredSize.Width:0}");
                    }
                    // the five learning tabs stay together on one row, in flow order (a short "–" marks an empty one, so they fit)
                    var learning = new[] { w.LearnTab, w.ExampleTab, w.LabTab, w.ExerciseTab, w.ReviewTab }
                        .Select(t => t.TransformToAncestor(w.ItemTabs).Transform(new Point(0, 0))).ToList();
                    Assert.True(learning.All(p => Math.Abs(p.Y - learning[0].Y) < 1), $"{item.Number}: the learning tabs are on more than one row");
                    Assert.Equal(learning.OrderBy(p => p.X).ToList(), learning);
                    // ◂ Previous and Next ▸ side by side, Next at the right
                    var prev = w.PreviousButton.TransformToAncestor(w).Transform(new Point(0, 0));
                    var nextAt = w.NextButton.TransformToAncestor(w).Transform(new Point(0, 0));
                    Assert.True(Math.Abs(prev.Y - nextAt.Y) < 1 && nextAt.X > prev.X, $"Previous at {prev}, Next at {nextAt}");
                    // the item's title keeps its room beside the buttons
                    Assert.True(w.ItemTitle.ActualWidth >= 200, $"the title is {w.ItemTitle.ActualWidth:0} wide");
                    w.ItemTabs.SelectedItem = w.FeedbackTab;
                    Shot(w, $"flow-1280x720-{item.Number}-feedback");
                }
            }
            finally { w.Close(); ScreenFit.TestWorkArea = null; }
        });
    }
}
