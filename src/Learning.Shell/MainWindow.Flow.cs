using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Learning.Core.Content;
using Learning.Wpf;
using Learning.Wpf.Shell;

namespace Learning.Shell;

/// <summary>
/// Learning Core 3.5's parts in PLC+'s own window (3.5.0 on Learning Core 3.6.1, Ron 2026-12-16; LearningCore docs/OWN-WINDOW-3.5.md):
/// the item's tabs in three groups, each its own color (W.21), Next and Previous through the learning tabs to the next item
/// (Learn → Example → Laboratory → Exercise → Review → the next item's Learn, a tab with nothing on it skipped), and instructors'
/// contributions, bundled and read live from softwareplus.ai, on the tabs they were written for (W.22). The machines, the ladder
/// editor and the Tools are untouched: this file only orders and joins the tabs around them.
/// </summary>
public partial class MainWindow
{
    public static readonly RoutedUICommand NextStep = new("Next step", nameof(NextStep), typeof(MainWindow));
    public static readonly RoutedUICommand PreviousStep = new("Previous step", nameof(PreviousStep), typeof(MainWindow));
    public static readonly RoutedUICommand NextTopic = new("Next item", nameof(NextTopic), typeof(MainWindow));
    public static readonly RoutedUICommand PreviousTopic = new("Previous item", nameof(PreviousTopic), typeof(MainWindow));

    private LearningTabs _flow = null!;
    private TopicFlow _topics = null!;
    private readonly ContributedStrip _exampleStrip = new(LearningStep.Example), _exerciseStrip = new(LearningStep.Exercise);
    private ContributionCatalog _contributions = ContributionCatalog.Empty, _bundledContributions = ContributionCatalog.Empty;
    private string _learnBase = "", _labBase = "", _reviewBase = "";
    private bool _hasExample, _hasOwnLab, _hasExercise, _hasReview;

    /// <summary>The tab groups and the flow (W.21); for the tests.</summary>
    internal LearningTabs Flow => _flow;

    /// <summary>The contributions the window shows now (the live copy when it was read, otherwise the bundled one).</summary>
    internal ContributionCatalog Contributions => _contributions;

    /// <summary>The strips under the Example and the Exercise (W.22); for the tests.</summary>
    internal ContributedStrip ExampleStrip => _exampleStrip;
    internal ContributedStrip ExerciseStrip => _exerciseStrip;

    /// <summary>Called once from the constructor, after the tabs exist.</summary>
    private void InitializeFlow()
    {
        _topics = new TopicFlow(this);
        _flow = new LearningTabs(ItemTabs,
            new Dictionary<LearningStep, TabItem>
            {
                [LearningStep.Learn] = LearnTab, [LearningStep.Example] = ExampleTab, [LearningStep.Laboratory] = LabTab,
                [LearningStep.Exercise] = ExerciseTab, [LearningStep.Review] = ReviewTab,
            },
            [ReferenceTab, ResourcesTab, ClassTab], NextButton, PreviousButton, _topics)
        {
            TopicWord = "item",
        };
        _flow.ApplyGroups(Resources);
        // the book knows what each item has, whatever its tab's words say; an instructor's contribution makes a tab a step too
        _flow.HasStep = step => step switch
        {
            LearningStep.Example => _hasExample || Contributed("example"),
            LearningStep.Laboratory => _hasOwnLab || Contributed("laboratory"),
            LearningStep.Exercise => _hasExercise || Contributed("exercise"),
            LearningStep.Review => _hasReview || Contributed("review"),
            _ => true,
        };
        // The window's own key bindings (MainWindow.xaml) take Alt+PgDn/PgUp and Ctrl+Shift+PgDn/PgUp, so the Go menu can show and
        // use them, and Ctrl+Shift+PgDn still opens a module's first item from the module's page; LearningTabs.AddKeys is not used.
        // The buttons beside the item's title wrap at about half the page, so the title and the tabs keep their room at 1280 × 720.
        ItemPage.SizeChanged += (_, _) => ItemActions.MaxWidth = Math.Max(340, ItemPage.ActualWidth * 0.5);
        ExampleStripHost.Child = _exampleStrip;
        ExerciseStripHost.Child = _exerciseStrip;
        _bundledContributions = _contributions = _package.Contributions;
        Loaded += async (_, _) => await ReadLiveContributionsAsync();
    }

    private bool Contributed(string tab) => _item is { } i && _contributions.For(i.Id, tab).Count > 0;

    /// <summary>A tab's tooltip, its group's name first (colour is never the only sign, WCAG 1.4.1).</summary>
    private void SetTabTip(TabItem tab, string tip) => _flow.SetTip(tab, tip);

    // ---- Next and Previous ------------------------------------------------------------------------------

    private void NextStep_Executed(object sender, ExecutedRoutedEventArgs e) => _flow.StepNext();
    private void NextStep_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = _flow is not null && _flow.CanStep(next: true);
    private void PreviousStep_Executed(object sender, ExecutedRoutedEventArgs e) => _flow.StepPrevious();
    private void PreviousStep_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = _flow is not null && _flow.CanStep(next: false);

    /// <summary>Go ▸ Next item (Ctrl+Shift+PgDn): the next item on its Learn tab from any tab; from a module's page, its first item.</summary>
    private void NextTopic_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_topics.ShowingTopic) _flow.GoToTopic(next: true, atEnd: false);
        else _vm.NextCommand.Execute(null);
    }

    private void NextTopic_CanExecute(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = _topics is not null && (_topics.ShowingTopic ? _topics.NextTopic is not null : _vm.NextCommand.CanExecute(null));

    private void PreviousTopic_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_topics.ShowingTopic) _flow.GoToTopic(next: false, atEnd: false);
    }

    private void PreviousTopic_CanExecute(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = _topics is not null && _topics.ShowingTopic && _topics.PreviousTopic is not null;

    /// <summary>The window's path as LearningTabs sees it: the items in the path's order.</summary>
    private sealed class TopicFlow(MainWindow w) : ITopicFlow
    {
        public bool ShowingTopic => w._item is not null && w.ItemPage.Visibility == Visibility.Visible;

        public (string Number, string Title)? NextTopic => w._item is { } i && w._vm.NextInOrder(i) is { } n ? (n.Number, n.Title) : null;

        public (string Number, string Title)? PreviousTopic => w._item is { } i && w._vm.PreviousInOrder(i) is { } p ? (p.Number, p.Title) : null;

        public bool OpenTopic(bool next)
        {
            if (w._item is not { } i || (next ? w._vm.NextInOrder(i) : w._vm.PreviousInOrder(i)) is not { } target) return false;
            // as choosing it in the path does (the path and the page agree), as the old Next item did
            w._vm.Select(target);
            if (w._item?.Id != target.Id || w.ItemPage.Visibility != Visibility.Visible) w.ShowItem(target);
            return w._item?.Id == target.Id && w.ItemPage.Visibility == Visibility.Visible;
        }
    }

    // ---- Instructors' contributions (W.22) ---------------------------------------------------------------
    // Accepted contributions are read from the book's contributions.json on softwareplus.ai when the computer is online, else the copy
    // bundled in the book; each is shown on its tab under "Contributed by instructors", credited and licensed: Learn, Laboratory and
    // Review at the end of the page, Example and Exercise in a folding strip under the example or the exercise. Nothing about the
    // learner is sent: the read is a plain download of a public file.

    /// <summary>Puts a catalog in place, as the live read does (null keeps the bundled one), and shows it on the item open now.</summary>
    internal void UseContributions(ContributionCatalog? live)
    {
        _contributions = ContributionCatalog.Prefer(live, _bundledContributions);
        if (_item is { } item && ItemPage.Visibility == Visibility.Visible) ApplyContributions(item);
    }

    private async Task ReadLiveContributionsAsync()
    {
        try
        {
            var live = await ContributionsFeed.LoadAsync(LearningProgram.SiteFolder);
            if (live is null || !IsLoaded) return;
            UseContributions(live);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { /* the bundled copy stays */ }
    }

    /// <summary>The item's pages with its contributions added; a tab says "(none)" only when neither the book nor an instructor has
    /// put anything on it.</summary>
    private void ApplyContributions(LearningItem item)
    {
        LearnView.Markdown = _learnBase + ContributionCatalog.Markdown(_contributions.For(item.Id, "learn"));
        var labs = _contributions.For(item.Id, "laboratory");
        LabView.Markdown = (!_hasOwnLab && labs.Count > 0 ? "# Laboratory\n" : _labBase) + ContributionCatalog.Markdown(labs);
        if (!_hasOwnLab) LabTab.Header = labs.Count > 0 ? "Lab_oratory" : "Lab_oratory –";
        var reviews = _contributions.For(item.Id, "review");
        ReviewView.Markdown = _reviewBase + ContributionCatalog.Markdown(reviews);
        if (!_hasReview) ReviewTab.Header = reviews.Count > 0 ? "Revie_w" : "Revie_w –";
        var examples = _contributions.For(item.Id, "example");
        var exercises = _contributions.For(item.Id, "exercise");
        _exampleStrip.Show(examples);
        _exerciseStrip.Show(exercises);
        // a page with nothing of the book's own but an instructor's example or exercise is a step of the flow
        if (!_hasExample)
        {
            ExampleTab.Header = examples.Count > 0 ? "Exa_mple" : "Exa_mple –";
            if (examples.Count > 0) ExampleNone.Text = "This item has no example of its own: an instructor's example is below, under Contributed by instructors.";
        }
        if (!_hasExercise) ExerciseTab.Header = exercises.Count > 0 ? "Exerc_ise" : "Exerc_ise –";
        // "–" is short (the tabs keep their rows at 1280 × 720, as ManufacturingFundamentals+'s); a screen reader hears it in words
        foreach (var tab in new[] { ExampleTab, LabTab, ExerciseTab, ReviewTab })
            System.Windows.Automation.AutomationProperties.SetName(tab,
                (tab.Header as string ?? "").EndsWith(" –", StringComparison.Ordinal) ? TabName(tab) + ": nothing on this tab for this item" : "");
        _flow.Update();
    }
}
