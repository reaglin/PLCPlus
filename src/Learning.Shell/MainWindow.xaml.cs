using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Learning.Core;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Core.Notes;
using Learning.Core.Progress;
using System.Windows.Threading;
using Learning.Shell.ViewModels;
using Learning.Wpf.Controls;
using Learning.Wpf.Screens;
using Plc.Grading;

namespace Learning.Shell;

/// <summary>
/// The program's window in the family layout (Statistle, BMPFast): the learning path as a tree on the
/// left (modules, then their items), and on the right a module's first page or an item with its four
/// tabs: Learn, Example, Exercise and Reference (Ron, 2026-11-04). Its state is in <see cref="ShellViewModel"/> (plan 7.1, MVVM
/// step by step): the learner, the path, the totals, the status line and the Go commands. What is still here draws the pages
/// and the item's tabs, and opens the dialogs; those move in later steps.
/// </summary>
public partial class MainWindow : Window
{
    public static readonly RoutedUICommand ShowTab = new("Show tab", nameof(ShowTab), typeof(MainWindow));
    public static readonly RoutedUICommand SwitchLearner = new("Switch learner", nameof(SwitchLearner), typeof(MainWindow));
    public static readonly RoutedUICommand TextLarger = new("Larger text", nameof(TextLarger), typeof(MainWindow));
    public static readonly RoutedUICommand TextSmaller = new("Smaller text", nameof(TextSmaller), typeof(MainWindow));
    public static readonly RoutedUICommand TextNormal = new("Normal size", nameof(TextNormal), typeof(MainWindow));
    /// <summary>F2, Hide menu and the Menu strip (W.8): PlusBook Learning hides to the left and comes back.</summary>
    public static readonly RoutedUICommand ToggleMenu = new("Show or hide the menu", nameof(ToggleMenu), typeof(MainWindow));

    private const double TickSeconds = 20;

    private readonly ContentPackage _package = null!;
    private readonly PlcContent _plc = null!;
    private readonly ShellViewModel _vm = null!;

    private DateTime _lastInput = DateTime.Now;
    private readonly HashSet<string> _openedThisSession = new(StringComparer.OrdinalIgnoreCase);
    private readonly DispatcherTimer _idleTimer = new() { Interval = TimeSpan.FromSeconds(TickSeconds) };

    /// <summary>The learner signed in (plan 6.1): their unlocked progress file. Null while the start screen shows.</summary>
    private LearnerFile? _session => _vm?.Session;
    /// <summary>The signed-in learner's progress (nobody's while the start screen shows).</summary>
    private LearningProgress _progress => _vm.Progress;
    private LearningItem? _item;
    private LearningModule? _module;
    private string _lastNonFeedbackTab = "Learn";
    private string? _reportedQuestionId;
    private bool _helpHiddenForMachine;

    /// <summary>Ladder logic symbols as Read Aloud speaks them (subject-specific transform for Learning.Wpf.Controls.MarkdownView).</summary>
    private static string SpeakPlcSymbols(string text)
    {
        foreach (var (symbol, words) in PlcSymbolWords)
            text = text.Replace(symbol, words, StringComparison.Ordinal);
        return text;
    }

    private static readonly (string, string)[] PlcSymbolWords =
    [
        ("-|/|-", " normally closed contact symbol "), ("-| |-", " normally open contact symbol "),
        ("-|P|-", " rising edge contact symbol "), ("-|N|-", " falling edge contact symbol "),
        ("-(/)-", " negated coil symbol "), ("-(S)-", " set coil symbol "), ("-(R)-", " reset coil symbol "), ("-( )-", " coil symbol "),
    ];

    public MainWindow()
    {
        // The shared packages' settings and the free Tools first: the Tools page and the start screen's buttons are drawn from them.
        App.Configure();
        InitializeComponent();
        // Whenever help folds (by the learner, for a machine or for large text), the strip at the right edge opens it again (plan W.4).
        // (the panel's own IsVisibleChanged, not a DependencyPropertyDescriptor, whose handler sits in a static table and kept every
        // window ever opened in memory: Circuits+'s window tests ran out of memory, 2026-11-30)
        void SyncHelpStrip() => HelpStrip.Visibility = HelpPanel.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        HelpPanel.IsVisibleChanged += (_, _) => SyncHelpStrip();
        Loaded += (_, _) => SyncHelpStrip();
        // As much of the screen as is useful: the Exercise tab needs height for the rungs. W.14 (Ron, 2026-11-30: "All the screens
        // should fit the 1280x720"): never more than the screen; the Learning Core's ScreenFit keeps the window inside its monitor.
        global::Learning.Wpf.ScreenFit.FitFirstSize(this, 1560, 1040);
        SizeChanged += (_, _) => FitToWidth();
        try
        {
            _package = ContentPackage.Load(PlcContent.DefaultFolder);
            ResourcesView.LoadPackage(_package);
            _plc = new PlcContent(PlcContent.DefaultFolder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or KeyNotFoundException or ContentException)
        {
            global::Learning.Wpf.Splash.Close();
            global::Learning.Wpf.StartupGuard.Loaded();
            MessageBox.Show(
                "PLC+ could not open its lesson files (the content folder beside PLCPlus.exe). " +
                "Reinstall PLC+, or if you copied the program, copy the content folder with it.\n\nDetails for support: " + ex.Message,
                "PLC+ — cannot start", MessageBoxButton.OK, MessageBoxImage.Error);
            Loaded += (_, _) => Close();
            return;
        }
        global::Learning.Wpf.Splash.Log("MainWindow.ContentLoaded");

        _vm = new ShellViewModel(_package);
        DataContext = _vm;
        // The status line is a live region: a screen reader hears each new message (WPF announces it only when told to).
        _vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ShellViewModel.Status))
                System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(StatusText)
                    ?.RaiseAutomationEvent(System.Windows.Automation.Peers.AutomationEvents.LiveRegionChanged);
            else if (e.PropertyName == nameof(ShellViewModel.TextScale)) FitToTextSize();
        };
        _vm.PageFocusRequested += () => Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
        {
            if (ReportsPage.IsVisible) ReportsPanel.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
            else if (NotesPage.IsVisible) AllNotesPanel.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
            else if (GlossaryPage.IsVisible) GlossaryView.FocusSearch();
            else DashboardView.Focus();
        });

        // Hand in a report (phase 8): the page draws PLC+ programs as ladder pictures for the report's program evidence.
        ReportsPanel.Package = _package;
        ReportsPanel.Session = () => _session;
        ReportsPanel.Save = () => { SaveProgress(); _vm.Refresh(); };
        ReportsPanel.Status = SetStatus;
        PrintView.Status += (_, text) => SetStatus(text);
        FeedbackView.Status = SetStatus;
        FeedbackView.Open = (url, title) => global::Learning.Wpf.WebPages.Open(url, DialogOwner, title);
        ReportsPanel.Picture = evidence =>
        {
            try { return LadderPrinter.Png(Plc.Engine.ProjectJson.Deserialize(evidence.Program)); }
            catch (Exception ex) when (ex is JsonException or InvalidOperationException or ArgumentException) { return null; }
        };

        // My program on the Exercise tab is kept in the learner's own file, not in a folder classmates share.
        foreach (var ws in new[] { ExampleWorkspace, ExerciseWorkspace })
        {
            ws.LoadWork = key => _session?.Data.Work.TryGetValue(key, out var w) == true ? w.Content : null;
            ws.SaveWork = (key, json) =>
            {
                if (_session is null) return;
                _session.Data.Work[key] = new SavedWork { Content = json, Saved = DateTimeOffset.Now };
                SaveProgress();
            };
        }
        SignInScreen.SignedIn += SignIn;
        SignInScreen.Done += text => Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () => SetStatus(text));
        // Auto-lock (plan 6.4): any key or mouse use counts as activity (unsubscribed on Closed to avoid leaking MainWindow).
        PreProcessInputEventHandler trackInput = (_, e) => { if (e.StagingItem.Input is KeyboardEventArgs or MouseButtonEventArgs or MouseWheelEventArgs) _lastInput = DateTime.Now; };
        InputManager.Current.PreProcessInput += trackInput;
        Closed += (_, _) => InputManager.Current.PreProcessInput -= trackInput;
        PreviewMouseMove += (_, _) => _lastInput = DateTime.Now;
        _idleTimer.Tick += (_, _) =>
        {
            // Not while a dialog is open (a save window, a question): it may be using the learner's file.
            if (System.Windows.Interop.ComponentDispatcher.IsThreadModal) return;
            // Time on task (plan 7.5): counted while a key or the mouse was used in the last two minutes.
            _vm.Tick(TickSeconds, DateTime.Now - _lastInput < TimeSpan.FromMinutes(2), DateTimeOffset.Now);
            if (_session is not null && DateTime.Now - _lastInput > TimeSpan.FromMinutes(Math.Max(1, SignInScreen.Settings.LockMinutes)))
                Lock($"PLC+ locked itself after {SignInScreen.Settings.LockMinutes} minutes without use, and saved your work. " +
                     $"{_session.Data.Profile.DisplayName}: type your PIN to carry on where you were. Someone else? Choose your own name.");
        };
        _idleTimer.Start();

        foreach (var view in new[] { ReferenceView, ModuleView, ExerciseNone, DashboardView })
            view.WidgetFactory = w => LessonWidgets.Create(_plc, w);
        // The Learn page's [[see-example: N]] is a button to Example N (Ron, 2026-11-17: the Try it goes on the Example tab).
        LearnView.WidgetFactory = w => w.Name == "see-example" ? SeeExampleButton(w.Argument) : LessonWidgets.Create(_plc, w);
        // A workspace speaks only while its tab is showing: a hidden one is loading, not answering the learner.
        foreach (var ws in new[] { ExampleWorkspace, ExerciseWorkspace })
        {
            ws.StatusChanged += text => { if (ws.IsVisible) SetStatus(text); };
            ws.PopOutRequested = PopOut;
        }
        ExerciseWorkspace.Checked += Exercise_Checked;
        QuizPanel.Graded += Quiz_Graded;
        QuizPanel.FaultMachine = FaultMachine;
        QuizPanel.ReportQuestionIssue += q =>
        {
            _reportedQuestionId = q.Id;
            ItemTabs.SelectedItem = FeedbackTab;
            RefreshFeedback();
            SetStatus($"Feedback opened for question {q.Id}. Tick 'Include technical details' to include the question ID.");
        };
        // A wrong answer to a check names the item to read again: the first lesson that teaches the question's outcome.
        QuizPanel.WhereToLook = q => _package.AllItems.FirstOrDefault(i => i.Kind == ItemKind.Lesson && q.Objective is not null
            && i.Objectives.Contains(q.Objective, StringComparer.OrdinalIgnoreCase))?.ToString();

        // My notes (Learning Core plan 3.2): beside an item, and as a page in the path.
        foreach (var panel in new[] { ItemNotes, AllNotesPanel })
        {
            panel.Session = () => _session;
            panel.FindItem = _package.FindItem;
            panel.Changed = NotesChanged;
            panel.Status = SetStatus;
            panel.GoTo = GoToNote;
            panel.Confirm = (owner, title, heading, detail, yes, no) => ChoiceWindow.Ask(owner, title, heading, detail, yes, yes, no, no);
            panel.PageText = (item, tab) => tab switch
            {
                NoteTabs.Reference => ReferenceMarkdown(item),
                NoteTabs.Laboratory => LabMarkdown(item),
                ReviewTabName => ReviewMarkdown(item),
                _ => ExamplePages.Split(item.Learn).Learn,
            };
        }
        // Ask the AI (Phase E.3 AiTutorPanel) and all LearningCore 3.0.0 features are wired in InitializeLearningCore3().
        foreach (var (view, tab) in NotedPages)
        {
            view.EnableNotes();
            view.SpeechTransform = SpeakPlcSymbols;
            view.NoteRequested += i => RequestNote(view, tab, i);
            view.NoteMarkClicked += i => ShowNotesOn(view, tab, i);
            view.ReadAloudRequested += i => _ = ReadPage(i);
        }
        LabView.WidgetFactory = w => LessonWidgets.Create(_plc, w);
        // The 🔊 Read link beside the Learn page's title (Ron, 2026-11-17).
        LearnView.ShowReadLink = true;
        LearnView.ReadLinkClicked += () => { if (_item is not null) ReadAloud_Executed(this, null!); };
        ReviewView.WidgetFactory = ReviewWidget;

        // Key terms (Learning Core plan 3.13): marked in every page of the book; a click opens the Glossary.
        foreach (var view in new[] { LearnView, LabView, ReferenceView, ModuleView })
        {
            view.Glossary = _package.Glossary;
            view.TermClicked += ShowGlossaryPage;
        }
        GlossaryView.Load(_package);
        GlossaryView.Back = BackFromGlossary;
        GlossaryView.Open = (item, entry) =>
        {
            _vm.Select(item);
            SetStatus($"{item}: the key term “{entry.Term}” is marked with a dotted underline where it is first used.");
        };

        // The Reader (Learning Core plan 3.15).
        _reader.Reading += i =>
        {
            _readView?.ShowReading(i);
            ShowReaderButtons();
        };
        Closed += (_, _) => _reader.Dispose();

        // Phase E-H (LearningCore 3.0.0): Quick Search, Study Marks, Daily Review, Reading Themes, Study Guide,
        // Structured Zero-PII AI Tutor, Instructor Dashboard, Course Packs, Gamify+ Export, Portfolio & Certificate, Branding.
        InitializeLearningCore3();
        // Learning Core 3.5's tab groups, Next and Previous through the learning tabs, and instructors' contributions (W.21, W.22)
        InitializeFlow();

        Loaded += (_, _) => SignInScreen.Show();
        ContentRendered += (_, _) =>
        {
            global::Learning.Wpf.Splash.Log("MainWindow.ContentRendered");
            global::Learning.Wpf.Splash.Close();
            global::Learning.Wpf.StartupGuard.Loaded();
        };
    }

    // ---- My notes (Learning Core plan 3.2) --------------------------------------------------------------

    /// <summary>A note was added, changed or deleted: saved in the learner's file, and the path, marks and lists drawn again.</summary>
    private void NotesChanged()
    {
        if (_session is null) return;
        _searchIndex = null;
        _session.Data.NotesChanged(DateTimeOffset.Now);
        SaveProgress();
        _vm.Refresh();
        RefreshNotes();
        if (NotesPage.Visibility == Visibility.Visible) AllNotesPanel.ShowAll();
        if (DashboardPage.Visibility == Visibility.Visible) UpdateDailyReviewBanner();
    }

    /// <summary>The pages a learner can note, with the tab each is on.</summary>
    private IEnumerable<(MarkdownView View, string Tab)> NotedPages =>
        [(LearnView, NoteTabs.Learn), (LabView, NoteTabs.Laboratory), (ReviewView, ReviewTabName), (ReferenceView, NoteTabs.Reference)];

    /// <summary>The Review tab, as a note's anchor names it (Learning Core has no constant for it yet).</summary>
    private const string ReviewTabName = "review";

    /// <summary>The item's notes: a ✎ after each paragraph that has one, the list on the My notes tab, and the count on the tab.</summary>
    private void RefreshNotes()
    {
        if (_item is not { } item || _session is null) return;
        var book = _session.Data.Notes;
        var placed = new List<NoteLocation>();
        foreach (var (view, tab) in NotedPages)
        {
            var here = book.Place(item.Id, tab, view.BlockSources).Where(p => p.Note.Anchor.Block is not null).ToList();
            view.MarkAnnotations(here.Where(p => p.BlockIndex is not null).Select(p => (p.BlockIndex!.Value, p.Note.Kind, NotesPanel.Short(p.Note.Text, 200))));
            placed.AddRange(here);
        }
        ItemNotes.ShowItem(item, placed.GroupBy(p => p.Note.Id).ToDictionary(g => g.Key, g => g.First()));
        ItemAi.ShowItem(item);
        var count = book.For(item.Id).Count;
        var bookmarked = book.IsBookmarked(item.Id);
        NotesTab.Header = count == 0 ? "My no_tes" : bookmarked ? $"My no_tes ({count} 🔖)" : $"My no_tes ({count})";
        System.Windows.Automation.AutomationProperties.SetName(NotesTab, count == 0 ? "My notes" : $"My notes, {count} on this item");
    }

    /// <summary>Add a note to this paragraph (or page), from the lesson's right-click menu: a small window over the lesson.</summary>
    private void RequestNote(MarkdownView view, string tab, int? block)
    {
        if (_item is not { } item || _session is null) return;
        var sources = view.BlockSources;
        var anchor = block is int i && i < sources.Count ? NoteAnchor.OnBlock(item.Id, tab, sources[i]) : NoteAnchor.OnItem(item.Id, tab);
        var page = $"{item.Number}'s {TabWord(tab)} page";
        if (NoteDialog.Ask(DialogOwner, anchor, page) is not { } text) { SetStatus("No note was added."); return; }
        if (_session.Data.Notes.Add(anchor, text, DateTimeOffset.Now) is null) return;
        NotesChanged();
        SetStatus(anchor.Block is null
            ? $"Note added to {page}. It is on the My notes tab with your other notes on {item.Number}."
            : $"Note added: a ✎ after the paragraph shows it (point at it to read it, click it to open My notes).");
    }

    private static string TabWord(string tab) => tab switch
    {
        NoteTabs.Laboratory => "Laboratory",
        ReviewTabName => "Review",
        NoteTabs.Reference => "Reference",
        NoteTabs.Example => "Example",
        NoteTabs.Exercise => "Exercise",
        _ => "Learn",
    };

    /// <summary>The ✎ after a paragraph was clicked: the My notes tab, with that paragraph's newest note marked.</summary>
    private void ShowNotesOn(MarkdownView view, string tab, int block)
    {
        if (_item is not { } item || _session is null) return;
        _popOut?.Close();   // the My notes tab is in the main window: a popped-out tab goes back first
        var note = _session.Data.Notes.Place(item.Id, tab, view.BlockSources).Where(p => p.BlockIndex == block).Select(p => p.Note)
            .OrderByDescending(n => n.Created).FirstOrDefault();
        ItemTabs.SelectedItem = NotesTab;
        if (note is not null) Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () => ItemNotes.Highlight(note.Id));
        SetStatus($"Your notes on {item.Number}: the one on that paragraph is marked ▶. Its Show button takes you back to the paragraph.");
    }

    /// <summary>Open a note where it is: its item, its tab, and the paragraph it is on.</summary>
    private void GoToNote(LearnerNote note)
    {
        if (_package.FindItem(note.Anchor.ItemId) is not { } item) return;
        _popOut?.Close();
        if (_item != item) _vm.Select(item);
        if (_item != item) return;
        var (tab, view) = note.Anchor.Tab switch
        {
            NoteTabs.Learn => (LearnTab, LearnView),
            NoteTabs.Laboratory => (LabTab, LabView),
            ReviewTabName => (ReviewTab, ReviewView),
            NoteTabs.Reference => (ReferenceTab, ReferenceView),
            NoteTabs.Example => (ExampleTab, (MarkdownView?)null),
            NoteTabs.Exercise => (ExerciseTab, null),
            _ => ((TabItem?)null, null),
        };
        // A note on a paragraph goes to the paragraph; any other goes to the My notes tab, marked.
        var at = view is null || _session is null || note.Anchor.Block is null ? null
            : _session.Data.Notes.Place(item.Id, note.Anchor.Tab!, view.BlockSources).FirstOrDefault(p => p.Note.Id == note.Id);
        ItemTabs.SelectedItem = at?.BlockIndex is not null ? tab : note.Anchor.Block is null && tab is not null ? tab : NotesTab;
        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, () =>
        {
            ItemNotes.Highlight(note.Id);
            if (view is not null && at?.BlockIndex is int i && ItemTabs.SelectedItem == tab) view.ShowBlock(i);
            SetStatus(at?.Place switch
            {
                NotePlace.Found => $"The paragraph your note is on is selected, with a ✎ after it. The note is on the My notes tab.",
                NotePlace.Changed => $"The lesson has been updated since you wrote this note: the selected paragraph is the one most like the one it was on.",
                NotePlace.Gone => $"The paragraph this note was on is no longer in the lesson; the note stays on {item.Number}'s My notes tab, with the words it was on.",
                _ => ItemTabs.SelectedItem == NotesTab ? $"Your note is marked ▶ on {item.Number}'s My notes tab." : $"Your note is on {item.Number}'s {TabWord(note.Anchor.Tab ?? "")} tab; the My notes tab lists it.",
            });
        });
    }

    /// <summary>Leaving an item (or locking): a note half written, or an edit not saved, is kept rather than lost.</summary>
    private string? KeepNoteDraft()
    {
        if (_session is null) return null;
        var item = ItemNotes.KeepDraft();
        var page = AllNotesPanel.KeepDraft();
        return item is null ? page : page is null ? item : item + " " + page;
    }

    private void ShowNotesPage()
    {
        StopReading();
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        var kept = KeepNoteDraft();
        _item = null;
        _module = null;
        _vm.CurrentItem = null;
        _vm.CurrentModule = null;
        ItemPage.Visibility = ModulePage.Visibility = DashboardPage.Visibility = ReportsPage.Visibility = GlossaryPage.Visibility = ToolsPage.Visibility = Visibility.Collapsed;
        NotesPage.Visibility = Visibility.Visible;
        _vm.Refresh();
        AllNotesPanel.ShowAll();
        ShowScreenHelp();
        SetStatus((kept is null ? "" : kept + " ") + "My notes: every note you have written, newest first. Type in Find in my notes to search; Open goes to a note in its lesson.");
    }

    // ---- PlusBook Learning's block under the tree (plan W.3) -------------------------------------------

    private const string PathInfoPreference = "pathInfo";
    private bool _showingPathInfo;

    /// <summary>Opens or folds the block under the tree as this learner left it (open the first time).</summary>
    private void ShowPathInfo()
    {
        _showingPathInfo = true;
        PathInfo.IsExpanded = _session?.Data.Preferences.GetValueOrDefault(PathInfoPreference) != "folded";
        _showingPathInfo = false;
    }

    /// <summary>The learner folded or opened the block: keep it that way for them (saved with their progress).</summary>
    private void PathInfo_Toggled(object sender, RoutedEventArgs e)
    {
        if (_showingPathInfo || !IsLoaded || _session is null) return; // not while the window is being built
        _session.Data.Preferences[PathInfoPreference] = PathInfo.IsExpanded ? "open" : "folded";
        SaveProgress();
        SetStatus(PathInfo.IsExpanded
            ? "PlusBook Learning's totals, time, key and buttons are open under the path."
            : "PlusBook Learning's block is folded to its title, so the path has more room. Choose PlusBook Learning to open it again.");
    }

    // ---- Learners (plan 6.1–6.10) ---------------------------------------------------------------------

    /// <summary>A learner's file is open: show their progress, where they left off.</summary>
    internal void SignIn(LearnerFile file)
    {
        _lastInput = DateTime.Now;
        var same = _vm.SignIn(file, DateTimeOffset.Now);
        // The tools hidden by the idle lock come back for the same learner; for anyone else they are closed (Learning Core 3.23).
        if (same) global::Learning.Wpf.ToolShelf.ShowAfterLock();
        else global::Learning.Wpf.ToolShelf.DiscardHidden();
        ShowCourseLinks();
        ShowVoice();
        ShowPathInfo();
        if (!same) { ShowHelpAsLeft(); ShowPathAsLeft(); }
        SignInScreen.Visibility = Visibility.Collapsed;
        AppContent.Visibility = Visibility.Visible;
        if (same && (_item is not null || _module is not null || DashboardPage.Visibility == Visibility.Visible))
        {
            // Back after a lock: everything is as it was.
            _vm.CurrentItem = _item;
            // The notes were cleared from the screen when it locked: the same learner gets them back (UX review 2026-11-15).
            if (_item is not null) RefreshNotes();
            if (NotesPage.Visibility == Visibility.Visible) AllNotesPanel.ShowAll();
            OnSignInLearningCore3(file);
            SetStatus($"Welcome back, {file.Data.Profile.DisplayName}. Everything is as you left it.");
            return;
        }
        // Someone new: nothing of the last learner's work may show.
        _helpHiddenForMachine = false; // help steps aside for the next learner's first machine too (UX review 2026-11-23)
        QuizView.ForgetAll();
        _openedThisSession.Clear();
        _item = null;
        _module = null;
        foreach (var r in _vm.AllNodes) { r.IsSelected = false; r.IsExpanded = false; }
        Welcome();
        OnSignInLearningCore3(file);
    }

    /// <summary>
    /// Saves, forgets the key, and shows the start screen: Switch learner, the idle lock, and closing. False when the free ladder
    /// editor's "Close it?" was answered No, so the learner stays signed in.
    /// </summary>
    private bool Lock(string banner, bool switching = false)
    {
        if (_session is null) return true;
        // Switch learner: the tools close for the next person; the idle lock only hides them (nobody is there to answer).
        if (switching) { if (!global::Learning.Wpf.ToolShelf.CloseForNextLearner()) return false; }
        else global::Learning.Wpf.ToolShelf.HideForLock();
        StopReading();
        _popOut?.Close();   // nothing of the learner's stays on screen
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        KeepNoteDraft();
        ItemNotes.Forget();
        ItemAi.Forget();         // before the lock: it keeps an unasked question for this learner
        AllNotesPanel.Forget();
        var id = _vm.Lock(switching, DateTimeOffset.Now);
        AppContent.Visibility = Visibility.Hidden;
        SignInScreen.Show(banner, id);
        return true;
    }

    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        ExerciseWorkspace.CommitPendingEdit();
        SaveProgress();
        var where = Backups.Run(DialogOwner, _session, out var combined);
        _backupMade = where is not null;
        if (_backupMade) SetStatus($"Backed up: a copy of your progress is now at {where}. {combined}{(combined is null ? "" : " ")}On another computer, Add learner from file brings it in.");
        else if (_session is not null) SetStatus("No backup was made.");
        if (combined is not null) { _vm.Refresh(); RefreshNotes(); ShowCourseLinks(); }
        _vm.Save();
    }

    /// <summary>
    /// Asks for a backup when there is work since the last one (plan 6.10, Ron: backups are required): when the learner
    /// leaves, and at a submission point (a module check complete). True to carry on; false if they cancelled leaving.
    /// </summary>
    private bool OfferBackup(string when, bool leaving)
    {
        if (_session is not { Data.NeedsBackup: true } s) return true;
        var last = s.Data.LastBackup is { } b ? $"Your last backup was {Words.When(b)}, and you have done more since." : "You have not backed up your progress yet.";
        var text = $"{last} A backup is a copy of your progress file on a USB drive or in a cloud folder (OneDrive, Google Drive …). " +
                   "If this computer's copy is lost, Add learner from file brings you back to where you were.";
        if (!leaving)
        {
            if (ChoiceWindow.Ask(DialogOwner, "PLC+ — Back up your progress", $"{when}: back up your progress?", text,
                    "Back up now…", "Choose where to save a copy of your progress file.", "Not now", "Carries on; the backup button (top right) is there when you want it."))
                Backup_Click(this, new RoutedEventArgs());
            return true;
        }
        var choice = ChoiceWindow.Choose(DialogOwner, "PLC+ — Back up your progress", $"{when}: back up your progress first?", text,
            "Back up now…", "Choose where to save a copy, then carry on leaving.", "Not now", "Leaves without a backup; your work is saved on this computer.");
        if (choice is null) return false;
        if (choice == true)
        {
            Backup_Click(this, new RoutedEventArgs());
            if (!_backupMade)
            {
                SetStatus("No backup was made, so PLC+ is still open. Back up (top right), or leave again and choose Not now.");
                return false;
            }
        }
        return true;
    }

    private bool _backupMade;

    private void SwitchLearner_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null || !OfferBackup("Before you go", leaving: true)) return;
        if (!Lock($"{_session.Data.Profile.DisplayName}'s progress is saved and locked. Next learner: choose your name in the list (not in the list? press New learner).", switching: true))
            SetStatus("You are still signed in: the free ladder editor is open with a program not saved. Save it (Save the program as…) or close it, then Switch learner again.");
    }

    private void SignedIn_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = _session is not null;

    private void ChangePin_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not { } s) return;
        var w = new NewPinWindow(this, recovering: false, s.Data.Profile.DisplayName, (now, pin) =>
        {
            if (!s.IsOpen) return "PLC+ locked your progress while this was open. Close this, sign in again, and change the PIN then.";
            if (!s.IsPin(now)) return "That is not the PIN you use now. Type the PIN you opened PLC+ with today.";
            try
            {
                s.ChangePin(pin, DateTimeOffset.Now);
                return null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return "PLC+ could not save the new PIN: " + ex.Message;
            }
        });
        if (w.ShowDialog() == true)
            SetStatus("Your PIN is changed: use the new one from now on. Backups made before now still open with the old PIN.");
    }

    /// <summary>Where a learner starts after signing in: where they left off, or the first module.</summary>
    private void Welcome()
    {
        var name = _session?.Data.Profile.DisplayName ?? "";
        var next = _progress.Continue(_package);
        if (next is not null && _progress.Items.Count > 0)
        {
            _vm.Select(next); // a returning learner goes straight back to work
            // After the item has opened (it sets its own status line first).
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,
                () => SetStatus($"Welcome back, {name}. Here is where you left off: {next}. {LearnFooterText.Text}" +
                    (_vm.ReadyToHandIn > 0 ? $" {_vm.ReadyToHandIn} module check{(_vm.ReadyToHandIn == 1 ? " is" : "s are")} ready to hand in: PlusBook Tools ▸ Hand in a report." : "")));
            return;
        }
        if (next is not null) _vm.SelectModule(next.Module);
        else _vm.Choose(_vm.Dashboard);
        SetStatus(next is null
            ? "Every item in the path is complete."
            : $"Welcome to PLC+, {name}. {WrittenSoFar()} Start here with module {next.Module.Number}: press the button under its title, or choose any module on the left (the arrow beside a module opens or folds its items).");
    }

    /// <summary>Which modules can be worked through now, and which come later, in words ("Modules 1 to 8 and 11 are written; 9, 10 and 12 come later.").</summary>
    private string WrittenSoFar()
    {
        var written = _package.Modules.Where(LearningProgress.Learnable).Select(m => m.Number).ToList();
        var later = _package.Modules.Where(m => !LearningProgress.Learnable(m)).Select(m => m.Number).ToList();
        string Words(List<int> n)
        {
            // Runs of three or more become "1 to 8": 1, 2, 3, …, 8, 11 → "1 to 8 and 11".
            var parts = new List<string>();
            for (var i = 0; i < n.Count;)
            {
                var j = i;
                while (j + 1 < n.Count && n[j + 1] == n[j] + 1) j++;
                if (j - i >= 2) parts.Add($"{n[i]} to {n[j]}");
                else for (var k = i; k <= j; k++) parts.Add($"{n[k]}");
                i = j + 1;
            }
            return parts.Count == 1 ? parts[0] : $"{string.Join(", ", parts.Take(parts.Count - 1))} and {parts[^1]}";
        }
        return later.Count == 0 ? "Every module is written." : $"Modules {Words(written)} are written; {Words(later)} are in development.";
    }

    private void PathTree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is not PathNode node) return;
        // A fold, not a choice (WebDevelopment+'s UX review 2026-11-23): folding a module (or PlusBook Tools) that holds the chosen
        // row makes the tree choose the folded row. The page on screen stays, and the row stays folded. So is ← or ↑ from one of
        // PlusBook Tools' rows onto PlusBook Tools: it stays there (a second ← folds it), and the page stays.
        if ((!node.IsExpanded || node.IsCommon) && e.OldValue is PathNode old && IsInside(old, node)) return;
        // Chosen from a button or Next inside a module that was just opened: its row scrolls into sight once it is laid out.
        Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, () => RowOf(node)?.BringIntoView());
        if (node.IsCommon)
        {
            // PlusBook Tools has no page of its own: it opens, and My progress (its first row) shows. After the click (selecting
            // from inside this handler made two rows select each other in WebDevelopment+'s round 7).
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, () =>
            {
                node.IsSelected = false;
                if (_session is null) return;
                _vm.Choose(_vm.Dashboard);
                RowOf(_vm.Dashboard)?.Focus();
            });
        }
        else if (node.IsDashboard) ShowDashboard();
        else if (node.IsReports) ShowReports();
        else if (node.IsNotes) ShowNotesPage();
        else if (node.IsGlossary) ShowGlossaryPage(null);
        else if (node.IsTools) ShowToolsPage();
        else if (node.IsPart)
        {
            // A part (none in PLC+ today; plan W.1) opens its first module, after the click, as PlusBook Tools does.
            var first = node.PartFirst!;
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background, () =>
            {
                node.IsSelected = false;
                _vm.SelectModule(first);
                if (RowOf(_vm.ModuleNodes.FirstOrDefault(r => r.Module == first)) is { } row) row.Focus();
            });
        }
        else if (node.Item is { } item) ShowItem(item);
        else ShowModule(node.Module!);
    }

    private static bool IsInside(PathNode row, PathNode under)
    {
        for (var p = row.Parent; p is not null; p = p.Parent) if (p == under) return true;
        return false;
    }

    /// <summary>The tree's row for a node at any depth (null while the row holding it is folded and the row not made yet).</summary>
    internal TreeViewItem? RowOf(PathNode? node)
    {
        if (node is null) return null;
        if (node.Parent is null) return PathTree.ItemContainerGenerator.ContainerFromItem(node) as TreeViewItem;
        return RowOf(node.Parent)?.ItemContainerGenerator.ContainerFromItem(node) as TreeViewItem;
    }

    /// <summary>Fold the modules (W.11; was Collapse Menu, plan W.1): PlusBook Tools and every module fold to one row each; the page on screen stays.</summary>
    private void FoldParts_Click(object sender, RoutedEventArgs e)
    {
        if (PathPanel.Visibility != Visibility.Visible) Menu_Executed(this, e);   // the menu must show to be folded
        _vm.FoldToParts();
        SetStatus("The path shows PlusBook Tools and the modules, one row each. Open one with the arrow beside it (or the → key), or choose a module to read its first page; each opens and folds on its own.");
    }

    // ---- My progress (plan 7.2–7.5) ---------------------------------------------------------------------

    private void ShowDashboard()
    {
        StopReading();
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        KeepNoteDraft();
        _item = null;
        _module = null;
        _vm.CurrentItem = null;
        _vm.CurrentModule = null;
        ItemPage.Visibility = ModulePage.Visibility = ReportsPage.Visibility = NotesPage.Visibility = GlossaryPage.Visibility = ToolsPage.Visibility = Visibility.Collapsed;
        DashboardPage.Visibility = Visibility.Visible;
        _vm.Refresh();
        DashboardTitle.Text = $"My progress · {_session?.Data.Profile.DisplayName}";
        var next = _progress.Continue(_package);
        DashboardContinueButton.Content = next is null ? "Every item is complete" : $"_Continue with {next}";
        DashboardContinueButton.IsEnabled = next is not null;
        UpdateDailyReviewBanner();
        DashboardView.Markdown = _vm.DashboardMarkdown();
        ShowScreenHelp();
        SetStatus("My progress: each module, the module checks, outcomes to review, and your time. Choose a module or an item on the left to work on it.");
    }

    // ---- Hand in a report (plan 8.2–8.7) ------------------------------------------------------------------

    /// <summary>The submission point to choose when the page opens from a module check's button.</summary>
    private string? _reportPoint;

    private void ShowReports()
    {
        StopReading();
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        KeepNoteDraft();
        _item = null;
        _module = null;
        _vm.CurrentItem = null;
        _vm.CurrentModule = null;
        ItemPage.Visibility = ModulePage.Visibility = DashboardPage.Visibility = NotesPage.Visibility = GlossaryPage.Visibility = ToolsPage.Visibility = Visibility.Collapsed;
        ReportsPage.Visibility = Visibility.Visible;
        _vm.Refresh();
        ReportsPanel.Show(_reportPoint);
        _reportPoint = null;
        ShowScreenHelp();
        SetStatus("Hand in a report: choose a module check (or everything so far), check what the report will say, then press Save the PDF report. Hand the PDF in the way your instructor asks.");
    }

    private void HandIn_Click(object sender, RoutedEventArgs e)
    {
        if (_item is not { Kind: ItemKind.Assess } check) return;
        _reportPoint = check.Id;
        _vm.ShowReportsCommand.Execute(null);
    }

    private void CheckReport_Click(object sender, RoutedEventArgs e) => new VerifyWindow(this).ShowDialog();

    // ---- A module's first page -------------------------------------------------------------------------

    private void ShowModule(LearningModule m)
    {
        StopReading();
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        KeepNoteDraft();
        _module = m;
        _item = null;
        _vm.CurrentItem = null;
        _vm.CurrentModule = m;
        ShowScreenHelp();
        ItemPage.Visibility = DashboardPage.Visibility = ReportsPage.Visibility = NotesPage.Visibility = GlossaryPage.Visibility = ToolsPage.Visibility = Visibility.Collapsed;
        ModulePage.Visibility = Visibility.Visible;

        var p = _progress.Of(m);
        ModuleTitle.Text = $"Module {m.Number} · {m.Title}";
        ModuleStatusText.Text = m.Status == ModuleStatus.ComingLater
            ? "In development: it comes in a later version of PLC+, and is in the path so you can see where it fits."
            : $"{p.Complete} of {p.Total} items complete" + (m.Minutes > 0 ? $" · about {Hours(m.Minutes)}" : "") + m.Status switch
            {
                ModuleStatus.Draft => " · a first draft for the instructors' review",
                ModuleStatus.Outline => " · an outline: the outcomes and items are set, most pages are still to be written",
                _ => "",
            };

        var missing = _progress.MissingPrerequisites(_package, m);
        ModuleEarlyText.Visibility = missing.Count > 0 && m.Status != ModuleStatus.ComingLater ? Visibility.Visible : Visibility.Collapsed;
        ModuleEarlyText.Text = $"PLC+ recommends finishing {string.Join(" and ", missing.Select(x => $"module {x.Number} ({x.Title})"))} first. You can still start this module now; PLC+ notes that you started it early.";

        var first = m.Items.FirstOrDefault(i => _progress.StateOf(i) != ItemState.Complete) ?? m.Items.FirstOrDefault();
        ModuleStartButton.Visibility = first is null ? Visibility.Collapsed : Visibility.Visible;
        ModuleStartButton.Tag = first;
        ModuleStartButton.Content = first is null ? "" : p.State == ModuleState.NotStarted ? $"_Start with {first}" : p.State == ModuleState.Complete ? $"_Open {first}" : $"_Continue with {first}";
        ModuleStartButton.ToolTip = "Opens the item, on its Learn tab";

        ModuleView.Markdown = ModuleMarkdown(m);
        if (m.Status == ModuleStatus.ComingLater)
        {
            var carryOn = _progress.Continue(_package);
            SetStatus($"Module {m.Number} is in development: it has no items yet. " + (carryOn is null
                ? "Every item written so far is complete."
                : $"Carry on with {carryOn} (Go ▸ Continue where I left off), or choose another module on the left."));
        }
    }

    private string ModuleMarkdown(LearningModule m)
    {
        var md = new StringBuilder();
        md.AppendLine("## Recommended first").AppendLine();
        if (m.Prerequisites.Count == 0) md.AppendLine("Nothing: this module can be the first you take.").AppendLine();
        foreach (var id in m.Prerequisites)
            if (_package.FindModule(id) is { } pre)
            {
                var pp = _progress.Of(pre);
                md.AppendLine($"- **Module {pre.Number}, {pre.Title}**: {(pp.State == ModuleState.Complete ? "complete ✓" : $"{pp.Complete} of {pp.Total} items complete")}");
            }
        md.AppendLine().AppendLine("## What you will be able to do").AppendLine();
        if (m.Status == ModuleStatus.ComingLater)
            foreach (var o in m.Outcomes) md.AppendLine("- " + o.Text);
        else
        {
            // Mastery per outcome (plan 5.6): a mark and words, never colour alone.
            foreach (var op in Mastery.Of(_package, _progress, m))
                md.AppendLine(op.State switch
                {
                    MasteryState.Mastered => $"- ★ {op.Outcome.Text} **(mastered)**",
                    MasteryState.NeedsReview => $"- ↺ {op.Outcome.Text} **(review suggested)**: " + string.Join("; ", op.Evidence.Where(e => e.Contains("wrong", StringComparison.Ordinal) || e.Contains("did not pass", StringComparison.Ordinal))) + ".",
                    MasteryState.InProgress => $"- ◐ {op.Outcome.Text} (in progress: " + string.Join("; ", op.Evidence.Where(e => !e.EndsWith(": complete", StringComparison.Ordinal) && !e.EndsWith(" answered", StringComparison.Ordinal))) + ")",
                    _ => $"- ○ {op.Outcome.Text}",
                });
            md.AppendLine().AppendLine("*★ mastered: its items are complete and its questions were right. ↺ review suggested: the work is done, but an answer in the module check was wrong, or a passed exercise later failed; it says what to do. ◐ in progress. ○ not started.*");
        }
        // W.13 (Ron, 2026-11-30; Learning Core 1.40.0): what these outcomes meet in Florida's PLC course guides (docs/OUTCOMES.md).
        if (_package.OutcomeMarkdown(m) is { Length: > 0 } courses)
        {
            if (m.Status == ModuleStatus.ComingLater)
                md.AppendLine().AppendLine($"*Module {m.Number} is in development: these are the course outcomes it will meet when it is written.*");
            md.AppendLine().AppendLine(courses);
        }
        md.AppendLine().AppendLine("## Topics").AppendLine();
        md.AppendLine(string.Join(" · ", m.Topics)).AppendLine();
        if (m.Items.Count > 0)
        {
            md.AppendLine("## The items in this module").AppendLine();
            md.AppendLine("Each item builds on the one before it. Choose one on the left to open it.").AppendLine();
            md.AppendLine("| Item | What it is | Where you are |").AppendLine("|---|---|---|");
            foreach (var i in m.Items)
            {
                var kind = i.Kind == ItemKind.Assess ? (i.Quiz is null ? "Module check" : $"Module check, with {i.Quiz.Questions.Count} questions")
                    : i.Exercise is not null ? "Lesson, example and exercise"
                    : i.Quiz is not null ? (!HasExamples(i) ? "Lesson and questions" : "Lesson, examples and questions")
                    : !HasExamples(i) ? "Reading" : "Reading, with examples to try";
                md.AppendLine($"| {i.Number} {i.Title} | {kind} | {_vm.WhereYouAre(i)} |");
            }
            md.AppendLine();
        }
        if (m.Introduction.Trim().Length > 0) md.AppendLine("## About this module").AppendLine().AppendLine(m.Introduction);
        return md.ToString();
    }

    private static string Hours(int minutes) => minutes < 90 ? $"{minutes} minutes" : $"{minutes / 60.0:0.#} hours";

    private void ModuleStart_Click(object sender, RoutedEventArgs e)
    {
        if (ModuleStartButton.Tag is LearningItem item) _vm.Select(item);
    }

    // ---- An item -------------------------------------------------------------------------------------

    private void ShowItem(LearningItem item)
    {
        StopReading();
        // The item's own key terms are marked on its pages; an item that lists none marks every term in the glossary.
        var ownTerms = item.Terms.Select(_package.Glossary.Find).OfType<GlossaryEntry>().ToHashSet();
        foreach (var view in new[] { LearnView, LabView, ReferenceView }) view.MarkOnly = ownTerms.Count == 0 ? null : ownTerms.Contains;
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        var keptNote = _item != item ? KeepNoteDraft() : null;
        var tabBefore = _item is not null && _item != item ? ItemTabs.SelectedItem : null;
        if (_item?.Module != item.Module) PrintView.Invalidate();   // W.12: the Print tab is built once per module
        _item = item;
        ResourcesView.ShowItem(item);
        _module = item.Module;
        _vm.CurrentItem = item;
        _vm.CurrentModule = item.Module;
        ModulePage.Visibility = DashboardPage.Visibility = ReportsPage.Visibility = NotesPage.Visibility = GlossaryPage.Visibility = ToolsPage.Visibility = Visibility.Collapsed;
        ItemPage.Visibility = Visibility.Visible;
        HandInButton.Visibility = item.Kind == ItemKind.Assess ? Visibility.Visible : Visibility.Collapsed;

        _progress.Opened(_package, item, DateTimeOffset.Now);
        if (_session is not null && _openedThisSession.Add(item.Id)) _progress.Log(EventKinds.Opened, item.Id, $"Opened {item}.", DateTimeOffset.Now);
        SaveProgress();

        ItemModuleText.Text = $"Module {item.Module.Number} · {item.Module.Title}";
        ItemTitle.Text = $"{item.Number} {item.Title}";
        var missing = _progress.MissingPrerequisites(_package, item.Module);

        // The examples first: the Learn page's see-example buttons name them.
        var (learn, written) = ExamplePages.Split(item.Learn);
        var example = _plc.Find(item.Example);
        _exampleTitles = [.. written.Select(p => p.Title), .. example is null ? Array.Empty<string>() : [example.Challenge.Title]];

        // Learn
        _learnBase = learn.Trim().Length > 0
            ? learn
            : $"# {item.Title}\n\n*This page is still to be written. Module {item.Module.Number}'s learning outcomes are on the module's first page.*";
        ReadButton.Visibility = item.CompletesByReading ? Visibility.Visible : Visibility.Collapsed;
        ExerciseWorkspace.SaveName = $"{item.Number} {item.Title} — My program";

        // Example: the written examples (each a page with a figure to try), then the machine.
        ExamplePagesPanel.Children.Clear();
        _examplePages.Clear();
        foreach (var page in written)
        {
            var view = new MarkdownView { Visibility = Visibility.Collapsed, Glossary = _package.Glossary, MarkOnly = LearnView.MarkOnly };
            view.WidgetFactory = w => LessonWidgets.Create(_plc, w);
            view.TermClicked += ShowGlossaryPage;
            AutomationProperties.SetName(view, "Example: " + page.Title);
            view.Markdown = $"# {page.Title}\n\n{page.Markdown}";
            ExamplePagesPanel.Children.Add(view);
            _examplePages.Add(view);
        }
        _exampleHasMachine = example is not null;
        _showingExamples = true;
        ExampleParts.Items.Clear();
        for (var k = 0; k < _exampleTitles.Count; k++)
            ExampleParts.Items.Add(new TabItem
            {
                Header = new TextBlock { Text = $"Example {k + 1}: " + (k < written.Count ? _exampleTitles[k] : "the machine"), MaxWidth = 280, TextTrimming = TextTrimming.CharacterEllipsis },
                ToolTip = k < written.Count ? $"Example {k + 1}: {_exampleTitles[k]}, to try here" : $"Example {k + 1}: the machine, {_exampleTitles[k]}, running its working program",
            });
        ExampleParts.Visibility = _exampleTitles.Count > 1 ? Visibility.Visible : Visibility.Collapsed;
        _showingExamples = false;
        ExampleNone.Visibility = _exampleTitles.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ExampleNone.Text = item.Kind == ItemKind.Assess
            ? "A module check has no example of its own: each item it covers has its own."
            : "This item has no example to try. Its Learn tab has the pictures and tables that go with it.";
        // The machine first when there is one: the Learn pages' "How to do it" and the footer send the learner to it (UX review 2026-11-17).
        ShowExamplePart(_exampleHasMachine ? written.Count : 0);
        if (example is not null)
        {
            ExampleWorkspace.Load(_plc, example, exercise: false, item.ExampleProgram);
            // D21: the example is a machine like the exercise's, not the same one. Say so where the learner looks.
            if (_plc.Find(item.Exercise) is { } own && own.Challenge.Id != example.Challenge.Id)
            {
                ExampleWorkspace.TitleText.Text = "An example: " + example.Challenge.Title;
                ExampleWorkspace.BriefText.Text = example.Challenge.Brief + Environment.NewLine + Environment.NewLine
                    + $"This is an example machine, like your exercise's but not the same one. Watch how it works here, then write your own program for “{own.Challenge.Title}” on the Exercise tab.";
            }
        }
        _hasExample = _exampleTitles.Count > 0;
        ExampleTab.Header = _exampleTitles.Count switch { 0 => "Exa_mple –", 1 => "Exa_mple", var n => $"Exa_mples ({n})" };
        SetTabTip(ExampleTab, _exampleTitles.Count switch
        {
            0 => "This item has no example of its own to try (Ctrl+2)",
            1 => example is null ? $"An example to try: {_exampleTitles[0]} (Ctrl+2)" : "Run the working program on its machine (Ctrl+2)",
            var n => $"{n} examples to try: {string.Join("; ", _exampleTitles)} (Ctrl+2)",
        });

        // Exercise
        var exercise = _plc.Find(item.Exercise);
        ExerciseScroll.Visibility = exercise is null ? Visibility.Collapsed : Visibility.Visible;
        ExerciseWorkspace.Visibility = ExerciseScroll.Visibility;
        QuizScroll.Visibility = exercise is null && item.Quiz is not null ? Visibility.Visible : Visibility.Collapsed;
        ExerciseNone.Visibility = exercise is null && item.Quiz is null ? Visibility.Visible : Visibility.Collapsed;
        if (exercise is not null) ExerciseWorkspace.Load(_plc, exercise, exercise: true);
        else if (item.Quiz is { } quiz) LoadQuiz(item, quiz);
        else ExerciseNone.Markdown = NoExerciseMarkdown(item);
        ExerciseTab.Header = exercise is null && item.Quiz is not null ? "Exerc_ise (questions)"
            : exercise is not null || item.Kind == ItemKind.Assess ? "Exerc_ise" : "Exerc_ise –";
        _hasExercise = exercise is not null || item.Quiz is not null || item.Kind == ItemKind.Assess;
        SetTabTip(ExerciseTab, exercise is not null ? "Write your own program and check it (Ctrl+4)"
            : item.Quiz is not null ? $"{item.Quiz.Questions.Count} questions to answer (Ctrl+4)"
            : item.Kind == ItemKind.Assess ? "What this module check covers, and where you are (Ctrl+4)"
            : "This item has no exercise: it is complete when you have read it (Ctrl+4)");

        // Reference
        ReferenceView.Markdown = ReferenceMarkdown(item);

        // Laboratory
        _labBase = LabMarkdown(item);
        _hasOwnLab = item.Labs.Count > 0;
        LabTab.Header = item.Labs.Count == 0 ? "Lab_oratory –" : "Lab_oratory";
        SetTabTip(LabTab, item.Labs.Count == 0 ? "No lab exercise for this item yet; an instructor may contribute one from the Feedback tab (Ctrl+3)" : "The lab exercise you do live, on the real equipment in the lab (Ctrl+3)");

        // Review, and In this item at the top of Learn (Learning Core plan 3.11–3.12)
        _reviewBase = ReviewMarkdown(item);
        _hasReview = !(item.Takeaways.Count == 0 && item.Terms.Count == 0 && item.SelfTest is null);
        ReviewTab.Header = _hasReview ? "Revie_w" : "Revie_w –";
        ApplyContributions(item);   // W.22: Learn, Laboratory and Review with their contributions; the strips under Example and Exercise
        ShowInThisItem(item);

        // My notes: the ✎ after noted paragraphs, the My notes tab.
        _reportedQuestionId = null;
        RefreshNotes();
        RefreshFeedback();
        if (_activeCoursePack is not null) ClassView.Show(_activeCoursePack, item);

        ShowItemStatus();
        // Moving on from the My notes, Ask the AI, Print or Feedback tab stays on it; from anywhere else, the lesson first.
        ItemTabs.SelectedItem = tabBefore == ResourcesTab ? ResourcesTab : tabBefore == NotesTab ? NotesTab : tabBefore == AiTab ? AiTab : tabBefore == PrintTab ? PrintTab : tabBefore == FeedbackTab ? FeedbackTab : LearnTab;
        if (ItemTabs.SelectedItem == PrintTab) ShowPrint();
        else if (ItemTabs.SelectedItem == FeedbackTab) RefreshFeedback();
        // a new item starts its flow at Learn unless a learning tab is shown; Next and Previous say where they go (W.21)
        _flow.TopicOpened();
        ShowScreenHelp();
        SetStatus((keptNote is null ? "" : keptNote + " ") + $"{item}: {LearnFooterText.Text}" + (missing.Count > 0
            ? $" (Recommended first: {string.Join(" and ", missing.Select(m => $"module {m.Number}"))}. You can work on this now; PLC+ notes that you started early.)"
            : ""));
    }

    /// <summary>Whether an item's Example tab has anything: a written example or a machine.</summary>
    private static bool HasExamples(LearningItem item) => item.Example is not null || ExamplePages.Split(item.Learn).Examples.Count > 0;

    private List<string> _exampleTitles = [];
    private readonly List<MarkdownView> _examplePages = [];
    private bool _exampleHasMachine, _showingExamples;

    /// <summary>Shows Example k (from 0) of the item: one of its written pages, or the machine after them.</summary>
    private void ShowExamplePart(int k)
    {
        for (var i = 0; i < _examplePages.Count; i++) _examplePages[i].Visibility = i == k ? Visibility.Visible : Visibility.Collapsed;
        var machine = _exampleHasMachine && k == _examplePages.Count;
        ExampleScroll.Visibility = machine ? Visibility.Visible : Visibility.Collapsed;
        ExampleWorkspace.Visibility = ExampleScroll.Visibility;
        if (ExampleParts.SelectedIndex != k && k < ExampleParts.Items.Count)
        {
            _showingExamples = true;
            ExampleParts.SelectedIndex = k;
            _showingExamples = false;
        }
    }

    /// <summary>The written example showing on the Example tab, if one is.</summary>
    private MarkdownView? ExamplePageShowing => _examplePages.FirstOrDefault(v => v.Visibility == Visibility.Visible);

    private void ExampleParts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, ExampleParts)) return;
        e.Handled = true; // not the item's own tabs
        if (_showingExamples || ExampleParts.SelectedIndex < 0) return;
        StopReading("Reading stopped because you chose another example.");
        ShowExamplePart(ExampleParts.SelectedIndex);
        ShowScreenHelp();
        if (ExampleWorkspace.Visibility == Visibility.Visible)
            SetStatus("The working program, running: work the machine and watch the rungs. Examples do not count toward your progress.");
        else if (ExampleParts.SelectedIndex < _exampleTitles.Count)
            SetStatus($"Example {ExampleParts.SelectedIndex + 1}: {_exampleTitles[ExampleParts.SelectedIndex]}. Try it: nothing here counts toward your progress.");
    }

    /// <summary>The Learn page's <c>[[see-example: N]]</c>: a button that opens Example N on the Example tab.</summary>
    private UIElement? SeeExampleButton(string argument)
    {
        if (!int.TryParse(argument.Trim(), out var n) || n < 1 || n > _exampleTitles.Count) return null;
        var title = _exampleTitles[n - 1];
        var words = _exampleTitles.Count > 1 ? $"Example {n}: {title}" : title;
        var text = new TextBlock { TextWrapping = TextWrapping.Wrap };
        text.Inlines.Add(new System.Windows.Documents.Run("▶ Try it on the Example tab: ") { Foreground = (Brush)FindResource("PowerOnBrush"), FontWeight = FontWeights.SemiBold });
        text.Inlines.Add(new System.Windows.Documents.Run(words) { FontWeight = FontWeights.SemiBold });
        var button = new Button
        {
            Content = text, HorizontalAlignment = HorizontalAlignment.Left, Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(0, 2, 0, 2),
            ToolTip = $"Opens {words} on the Example tab (Ctrl+2), with a picture to try. Come back with the Learn tab (Ctrl+1).",
            Tag = new ReaderTitle($"There is an example to try on the Example tab: {words}."),
        };
        AutomationProperties.SetName(button, $"Try it on the Example tab: {words}");
        button.Click += (_, _) =>
        {
            ItemTabs.SelectedItem = ExampleTab;
            ShowExamplePart(n - 1);
            ShowScreenHelp();
            SetStatus($"{words}. Come back to the lesson with the Learn tab (Ctrl+1).");
        };
        return button;
    }

    private void ShowItemStatus()
    {
        if (_item is not { } item) return;
        var state = _progress.StateOf(item);
        var parts = new List<string>();
        if (item.Minutes > 0) parts.Add($"About {item.Minutes} minutes");
        if (item.BuildsOn is { } b && _package.FindItem(b) is { } before) parts.Add($"Builds on {before}");
        parts.Add(item.Kind == ItemKind.Assess
            ? state == ItemState.Complete ? (item.Quiz is null ? "Complete ✓: every item it covers is complete" : "Complete ✓: every item it covers is complete, and you passed the questions") : _vm.ItemDetail(item, state)
            : state == ItemState.Complete ? "Complete ✓"
            : item.Exercise is not null ? (_progress.Best(item) is { } best ? $"Not complete yet: best so far {best.Score:0} of {best.MaxScore:0}" : "Not complete yet: complete when your program passes on the Exercise tab")
            : item.Quiz is not null ? (_progress.Best(item) is { } qbest ? $"Not complete yet: best so far {qbest.Score:0} of {qbest.MaxScore:0}" : "Not complete yet: complete when you pass the questions on the Exercise tab")
            : "Not complete yet: complete when you have read it");
        ItemStatusText.Text = string.Join(" · ", parts);

        LearnFooterText.Text = item.Kind == ItemKind.Assess
            ? item.Quiz is null ? "The Exercise tab lists what this check covers and where you are." : "The questions are on the Exercise tab (Ctrl+4), under what this check covers."
            : item.Quiz is not null && item.Exercise is null
                ? state == ItemState.Complete ? "Complete. Next ▸ (top right) goes on through this item's tabs to the next item." : "When you have read the page, answer the questions on the Exercise tab (Ctrl+4)."
            : item.Exercise is not null
                ? item.Labs.Count > 0
                    ? "Next ▸ (top right) takes you through the Example (Ctrl+2), the Laboratory (Ctrl+3) and then the Exercise (Ctrl+4), where you write your own program."
                    : "Next ▸ (top right) takes you to the Example (Ctrl+2), where the working program runs, then the Exercise (Ctrl+4), where you write your own."
                : state == ItemState.Complete
                    ? "Complete. Next ▸ (top right) goes on through this item's tabs to the next item."
                    : HasExamples(item) ? "Try the Example tab (Ctrl+2) too. When you have read the page, press I have read this before Next ▸: it completes this item." : "When you have read the page, press I have read this before Next ▸: it completes this item.";
        var unwritten = item.Learn.Trim().Length == 0;
        ReadButton.IsEnabled = state != ItemState.Complete && !unwritten;
        ReadButton.ToolTip = state == ItemState.Complete ? "This item is already complete"
            : unwritten ? "This page is still to be written, so it cannot be marked as read yet"
            : "Marks this item complete. Items without an exercise are complete when you have read them.";
        if (unwritten && item.Kind == ItemKind.Lesson) LearnFooterText.Text = $"This page is still to be written. {WrittenSoFar()}";
    }

    private string NoExerciseMarkdown(LearningItem item)
    {
        if (item.Kind != ItemKind.Assess)
            return item.Module.Status is ModuleStatus.Outline or ModuleStatus.ComingLater
                ? "## No exercise yet\n\nThis item is still to be written: its pages and any exercise come in a later version of PLC+."
                : "## No exercise for this item\n\nThis item is complete when you have read it: press **I have read this** on the Learn tab." +
                  (HasExamples(item) ? " Its Example tab has examples to try." : "");

        var md = new StringBuilder("## What this module check covers\n\n");
        md.AppendLine("| Item | Where you are |").AppendLine("|---|---|");
        foreach (var c in item.Covers)
            if (_package.FindItem(c) is { } covered)
                md.AppendLine($"| {covered} | {_vm.WhereYouAre(covered)} |");
        md.AppendLine().AppendLine(_progress.StateOf(item) == ItemState.Complete
            ? "Every item is complete: so is this module check. ✓"
            : "When every item above is complete, so is this module check.");
        md.AppendLine().AppendLine("**To hand in your work:** press **Hand in a report…** (top right) to make this check's progress report: your name, your scores, the tests and your programs, as a PDF to hand in to your instructor.");
        return md.ToString();
    }

    /// <summary>The Laboratory tab (Learning Core plan 3.9): the item's lab exercises, or what the tab is for.</summary>
    private string LabMarkdown(LearningItem item)
    {
        var labs = item.Labs.Select(l => _package.Labs.TryGetValue(l, out var lab) ? lab : null).OfType<LabPage>().ToList();
        if (labs.Count == 0)
            return "# Laboratory\n\nNo laboratory exercise for this item. A lab exercise is one you do live, on the real PLC and equipment in " +
                   "the lab: what to bring, what to do and what to show your lab instructor (items 5.2 and 6.1 have one to look at). Your " +
                   "instructor may add one for your class, in the course materials they send (a course pack, made in PLC+ or in CourseBuilder+).\n\n" +
                   "*Instructors who teach with the book:* You can contribute laboratory or other exercises from the Feedback tab (Contribute…).";
        var md = new StringBuilder();
        foreach (var lab in labs)
        {
            if (md.Length > 0) md.Append("\n\n---\n\n");
            md.Append("# Lab: ").Append(lab.Title).Append("\n\n");
            var facts = new List<string>();
            if (lab.Minutes > 0) facts.Add($"**Time in the lab:** about {lab.Minutes} minutes");
            if (lab.Equipment is { Count: > 0 } kit) facts.Add("**Equipment:** " + string.Join(", ", kit));
            if (facts.Count > 0) md.Append(string.Join(" · ", facts)).Append("\n\n");
            md.Append(lab.Body.Trim());
        }
        return md.ToString();
    }

    private string ReferenceMarkdown(LearningItem item)
    {
        if (item.Kind == ItemKind.Assess)
        {
            var md = new StringBuilder($"# Module {item.Module.Number}: what you should be able to do\n\n");
            foreach (var o in item.Module.Outcomes) md.AppendLine("- " + o.Text);
            return md.ToString();
        }
        var pages = item.References.Select(r => _package.References.TryGetValue(r, out var p) ? p : null).OfType<ReferencePage>().ToList();
        if (pages.Count == 0) return "# Reference\n\n*This item has no reference pages yet.*";
        return string.Join("\n\n", pages.Select(p => p.Body));
    }

    private void Read_Click(object sender, RoutedEventArgs e)
    {
        if (_item is null || !_progress.MarkRead(_item, DateTimeOffset.Now)) return;
        Completed($"{_item.Number} is complete.");
    }

    // ---- Questions (plan 5.5) ------------------------------------------------------------------------

    private void LoadQuiz(LearningItem item, Quiz quiz)
    {
        var intro = new List<string>();
        if (item.Kind == ItemKind.Assess)
        {
            intro.Add("This check covers: " + string.Join("; ", item.Covers.Select(_package.FindItem).OfType<LearningItem>()
                .Select(c => $"{c} ({_vm.WhereYouAre(c).ToLowerInvariant()})")) + ".");
            intro.Add("The module is complete when those items are complete and you have passed these questions.");
        }
        QuizPanel.ShuffleSeed = _session?.Data.Profile.ProfileId ?? "";
        QuizPanel.Load(quiz, item.Kind == ItemKind.Assess ? $"Module {item.Module.Number} check: the questions" : "Questions", intro);
    }

    /// <summary>A "find the fault" question's machine: the working program, with the question's wiring fault.</summary>
    private UIElement? FaultMachine(Question q)
    {
        if (_plc.Find(q.Machine) is not { } challenge || Plc.Scenes.WiringFault.Parse(q.Fault) is not { } fault) return null;
        var ws = new MachineWorkspace { Height = 640 };
        ws.StatusChanged += text => { if (ws.IsVisible) SetStatus(text); };
        ws.PopOutRequested = PopOut;
        ws.Load(_plc, challenge, exercise: false, q.Program, fault);
        return ws;
    }

    private void Quiz_Graded(QuizResult result)
    {
        if (_item is null) return;
        var wasComplete = _progress.StateOf(_item) == ItemState.Complete;
        _progress.Record(_item, result.ToOutcome(), DateTimeOffset.Now, machine: Environment.MachineName);
        var right = result.Questions.Count(q => q.Correct);
        if (_progress.StateOf(_item) == ItemState.Complete && !wasComplete)
            Completed($"Passed: {right} of {result.Questions.Count} right. {_item.Number} is complete.");
        else
        {
            SaveProgress();
            _vm.Refresh();
            ShowItemStatus();
            SetStatus(result.Passed
                ? _item.Kind == ItemKind.Assess && _progress.StateOf(_item) != ItemState.Complete
                    ? $"Passed: {right} of {result.Questions.Count} right. The check is complete when the items it covers are complete too (listed at the top)."
                    : $"Passed: {right} of {result.Questions.Count} right."
                : $"Not passed yet: {right} of {result.Questions.Count} right. Each ✗ says where to look again; change those answers and press Check my answers again. Your answers stay while PLC+ is open.");
        }
    }

    private void Exercise_Checked(ChallengeOutcome outcome, int hintsShown)
    {
        if (_item is null || !string.Equals(_item.Exercise, outcome.ChallengeId, StringComparison.OrdinalIgnoreCase)) return;
        var wasComplete = _progress.StateOf(_item) == ItemState.Complete;
        _progress.Record(_item, outcome, DateTimeOffset.Now, hintsShown, Environment.MachineName);
        // The program that passed is kept, so a report can show it even after My program changes (plan 8.3, program evidence).
        if (outcome.Passed && _session is not null && WorkHash.Of(ExerciseWorkspace.ProgramJson) == outcome.WorkHash)
            _session.Data.Work[Learning.Core.Reports.ReportBuilder.PassedWorkKey(outcome.ChallengeId)] = new SavedWork { Content = ExerciseWorkspace.ProgramJson, Saved = DateTimeOffset.Now };
        if (outcome.Passed && !wasComplete) Completed($"Every test passed: {_item.Number} is complete.");
        else
        {
            SaveProgress();
            _vm.Refresh();
            ShowItemStatus();
        }
    }

    private void Completed(string what)
    {
        SaveProgress();
        _vm.Refresh();
        ShowItemStatus();
        var module = _item!.Module;
        var p = _progress.Of(module);
        var next = _progress.NextAfter(_package, _item);
        SetStatus(what +
            (p.State == ModuleState.Complete ? $" That completes module {module.Number}." : $" Module {module.Number}: {p.Complete} of {p.Total} complete.") +
            (next is null ? " Every item in the path is complete." : $" Next: {next}{(next == _vm.NextInOrder(_item) ? " (Ctrl+Shift+Page Down, or Next ▸ through this item's tabs)" : " (Go ▸ Continue where I left off)")}.") +
            (_item.Exercise is not null ? " To keep your program or hand it in: File ▸ Save My program as…" : ""));
        // A module check complete is a submission point: the time to make sure there is a backup (plan 6.10).
        var check = module.Items.FirstOrDefault(i => i.Kind == ItemKind.Assess);
        if (check is not null && _progress.StateOf(check) == ItemState.Complete && (_item == check || check.Covers.Contains(_item.Id, StringComparer.OrdinalIgnoreCase)))
        {
            SetStatus(_vm.Status + $" The module {module.Number} check is complete: your report is ready to hand in (Go ▸ Hand in a report, Ctrl+Shift+R).");
            Dispatcher.BeginInvoke(DispatcherPriority.Background, () => OfferBackup($"Module {module.Number} is complete", leaving: false));
        }
    }

    private void SaveProgress()
    {
        _vm.Save();
        MirrorBackupOnSave();
    }

    private void ItemTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, ItemTabs)) return; // a ComboBox inside a tab
        ExerciseWorkspace.CommitPendingEdit();
        StopReading("Reading stopped because you changed tabs. Press 🔊 Read aloud to read this page.");
        var machine = (ItemTabs.SelectedItem == ExampleTab && ExampleWorkspace.Visibility == Visibility.Visible)
                      || (ItemTabs.SelectedItem == ExerciseTab && ExerciseWorkspace.Visibility == Visibility.Visible)
                      || (ItemTabs.SelectedItem == ExerciseTab && QuizScroll.Visibility == Visibility.Visible
                          && _item?.Quiz?.Questions.Any(q => q.Kind == QuestionKind.Fault) == true);
        ShowScreenHelp();
        var hid = "";
        if (machine && HelpPanel.Visibility == Visibility.Visible && !_helpHiddenForMachine)
        {
            _helpHiddenForMachine = true;
            HelpPanel.Visibility = Visibility.Collapsed;
            hid = " (Help is hidden to the right to make room for the machine; the light blue Help strip at the right edge, or F1, opens it.)";
        }
        if (ItemTabs.SelectedItem is TabItem selectedTab && selectedTab != FeedbackTab)
            _lastNonFeedbackTab = TabName(selectedTab);
        if (ItemTabs.SelectedItem == PrintTab && _item is not null)
        {
            ShowPrint();
            SetStatus(PrintView.Printable
                ? $"Module {_item.Module.Number} as it prints. To keep it, use Print this module… or Save as text…"
                : $"There is nothing of module {_item.Module.Number} to print yet; the page says why.");
        }
        else if (ItemTabs.SelectedItem == FeedbackTab && _item is not null)
        {
            RefreshFeedback();
            SetStatus($"Feedback about {_item.Number} {_item.Title}: send a note to Dr. Ron Eaglin or view what reader feedback has changed.");
        }
        else if (ItemTabs.SelectedItem == LabTab && _item is not null)
            SetStatus(_item.Labs.Count > 0 ? $"Laboratory for {_item.Number}: what you do live on the real PLC in the lab. Read it before your lab session."
                : $"{_item.Number} has no lab exercise; the page says how one can be added. Next ▸ goes on to the Exercise.");
        else if (ItemTabs.SelectedItem == ReviewTab && _item is not null)
            SetStatus($"Review of {_item.Number}: the key takeaways, key terms, flashcards and a self-test that counts for nothing.");
        else if (ItemTabs.SelectedItem == ReferenceTab && _item is not null)
            SetStatus($"Reference for {_item.Number}: the symbols and rules it uses, to look up while you work.");
        else if (ItemTabs.SelectedItem == ResourcesTab && _item is not null)
            SetStatus($"Resources outside the book for {_item.Number}: a link opens in your web browser. Nothing here counts toward your progress.");
        else if (ItemTabs.SelectedItem == LearnTab && _item is not null)
            SetStatus($"{_item.Number} {_item.Title}: {LearnFooterText.Text}");
        else if (ItemTabs.SelectedItem == AiTab && _item is not null)
            SetStatus(PlcAi.Shared.IsReady ? $"Ask the AI about {_item.Number}: type your question and press Enter. You choose whether to keep the answer."
                : "Ask the AI is optional and not set up: AI settings… on this tab adds a key. Everything else in PLC+ works without it.");
        else if (ItemTabs.SelectedItem == ExerciseTab && ExerciseWorkspace.Visibility == Visibility.Visible)
            SetStatus((ExerciseWorkspace.OpeningMessage ?? "My program: click an element and type its tag in the Tag box, then use the tools above the rungs. Check my program tests it.") + hid);
        else if (ItemTabs.SelectedItem == ExerciseTab && QuizScroll.Visibility == Visibility.Visible)
            SetStatus("Answer the questions, then press Check my answers at the bottom." + hid);
        else if (ItemTabs.SelectedItem == ExampleTab && ExampleWorkspace.Visibility == Visibility.Visible)
            SetStatus("The working program, running: work the machine and watch the rungs. Choose A common mistake in the Program list to see it go wrong. Examples do not count toward your progress." + hid);
    }

    /// <summary>The machine screen needs about this much height to show the rungs; a shorter window scrolls the tab.</summary>
    private const double MachineMinHeight = 760;

    private void MachineScroll_SizeChanged(object sender, SizeChangedEventArgs? e)
    {
        if (sender is ScrollViewer { Content: MachineWorkspace ws } scroll)
            ws.Height = Math.Max(MachineMinHeight, scroll.ActualHeight - ws.Margin.Top - ws.Margin.Bottom);
    }

    private Window? _popOut;

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool EnableWindow(IntPtr hWnd, bool enable);

    /// <summary>
    /// Pop out (Ron, plan 10.7): the same workspace (its program, its machine, its tests) moves into a window of its own, which
    /// the learner can make as big as they like. It is modal: the main window is disabled, as ShowDialog would do, so it cannot
    /// be used or focused until the pop-out closes. It is not ShowDialog itself, because a dialog stops the auto-lock and the
    /// time on task (the idle timer waits while a dialog is open); the pop-out is the learner working, so both carry on.
    /// Closing it (Close, or Esc) puts the workspace back as it is.
    /// </summary>
    private void PopOut(MachineWorkspace ws)
    {
        if (_popOut is not null) return;
        var home = ws.Parent;
        double height = ws.Height;
        switch (home)
        {
            case ScrollViewer s: s.Content = null; break;
            case Border b: b.Child = null; break;
            default: return;
        }

        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(16, 6, 16, 6) };
        System.Windows.Automation.AutomationProperties.SetLiveSetting(status, System.Windows.Automation.AutomationLiveSetting.Polite);
        void Show(string text) => status.Text = text;
        ws.StatusChanged += Show;
        void MainStatus(object? o, System.ComponentModel.PropertyChangedEventArgs e) { if (e.PropertyName == nameof(ShellViewModel.Status)) Show(_vm.Status); }
        _vm.PropertyChanged += MainStatus;   // what the main window says (passed, complete) shows here too
        status.Text = "The program and the machine, in a window of their own. Make it as big as you like. The main window waits until you come back: " +
                      "press Close (or Esc) to return to the lesson, the menus and Next.";

        ws.Margin = new Thickness(16, 4, 16, 8);
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false, Content = ws };
        // The learner sizes this window, so the workspace fills it down to a smaller floor than in the main window.
        void Fit(object? s, SizeChangedEventArgs? e) => ws.Height = Math.Max(520, scroll.ActualHeight - ws.Margin.Top - ws.Margin.Bottom);
        scroll.SizeChanged += Fit;
        var bar = new Border { Child = status, BorderBrush = (Brush)FindResource("LineBrush"), BorderThickness = new Thickness(0, 1, 0, 0), Background = (Brush)FindResource("PanelBrush") };
        DockPanel.SetDock(bar, Dock.Bottom);
        var dock = new DockPanel { LastChildFill = true, Background = (Brush)FindResource("PageBrush") };
        dock.Children.Add(bar);
        dock.Children.Add(scroll);
        dock.LayoutTransform = new ScaleTransform(_vm.TextScale, _vm.TextScale);

        var item = _item;
        var win = new Window
        {
            Title = $"{(item is null ? "" : $"{item.Number} {item.Title} — ")}{ws.TitleText.Text} — PLC+",
            Owner = this, Content = dock, ShowInTaskbar = false, ResizeMode = ResizeMode.CanResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = Math.Max(900, ActualWidth * 0.96), Height = Math.Max(640, ActualHeight * 0.96),
            MinWidth = 640, MinHeight = 480, Icon = Icon, FontFamily = FontFamily, FontSize = FontSize, Foreground = Foreground, Background = Background,
        };
        SizePopOut(win);   // the size of the last pop-out, or full screen the first time (Ron, 2026-11-15)
        win.PreviewMouseMove += (_, _) => _lastInput = DateTime.Now;   // moving the mouse here is using PLC+ too (auto-lock)
        // Esc closes it, unless a box or a menu used the key first.
        win.KeyDown += (_, e) => ClosePopOutKey(win, e);
        win.Loaded += (_, _) => ws.PopOutButton.Focus();

        var me = new System.Windows.Interop.WindowInteropHelper(this).Handle;
        win.Closing += (_, _) =>
        {
            ws.CommitPendingEdit();      // a half-typed tag or PT is kept, as leaving the box would keep it
            RememberPopOut(win);
            EnableWindow(me, true);      // before the pop-out goes, so Windows hands the focus back to the main window
        };
        win.Closed += (_, _) =>
        {
            _popOut = null;
            ws.StatusChanged -= Show;
            _vm.PropertyChanged -= MainStatus;
            ws.PoppedOut = false;
            scroll.SizeChanged -= Fit;
            scroll.Content = null;
            ws.Margin = new Thickness(0);
            ws.Height = height;
            switch (home)
            {
                case ScrollViewer s: s.Content = ws; MachineScroll_SizeChanged(s, null); break;
                case Border b: b.Child = ws; break;
            }
            Activate();
            ws.PopOutButton.Focus();
        };

        ws.PoppedOut = true;
        _popOut = win;
        EnableWindow(me, false);         // modal: the main window cannot be used or focused while the pop-out is open
        win.Show();
    }

    // ---- Pop out any tab (Ron, 2026-11-15) ---------------------------------------------------------------

    /// <summary>The last pop-out's size and place, kept for the learner: "max" or "normal", then left, top, width, height.</summary>
    private const string PopOutPreference = "popOutWindow";

    /// <summary>
    /// A pop-out opens the size the last one was left at (Ron, 2026-11-15: "If it could remember the windows size of the last pop
    /// out, it should open to that size for all the following pop out windows"), for every tab and the machines alike; full screen
    /// the first time. A place no longer on any screen (a monitor unplugged) is not used: the window is centred on PLC+ instead.
    /// </summary>
    private void SizePopOut(Window win)
    {
        // W.14 (Learning Core 1.36): a size kept from a big screen comes back cut to the screen this window is on, and on it.
        if (global::Learning.Wpf.SavedBounds.Parse(_session?.Data.Preferences.GetValueOrDefault(PopOutPreference)) is not { } saved)
        {
            win.WindowState = WindowState.Maximized;
            return;
        }
        global::Learning.Wpf.ScreenFit.Restore(win, saved, global::Learning.Wpf.ScreenFit.WorkAreaOf(this));
    }

    /// <summary>Keeps the pop-out's size and place for the next one, in the learner's preferences (saved with their progress).</summary>
    private void RememberPopOut(Window win)
    {
        if (_session is null || global::Learning.Wpf.ScreenFit.Keep(win) is not { } kept) return;
        _session.Data.Preferences[PopOutPreference] = kept.ToString();
        SaveProgress();
    }

    public static readonly RoutedUICommand PopOutTab = new("Pop out this tab", nameof(PopOutTab), typeof(MainWindow));

    /// <summary>Dialogs go over the popped-out tab while it is open (the main window waits behind it), or over the main window.</summary>
    private Window DialogOwner => _popOut ?? this;

    private Button? _popRead, _popStop;

    private void PopOutTab_CanExecute(object sender, CanExecuteRoutedEventArgs e) =>
        e.CanExecute = _item is not null && _popOut is null && ItemPage.Visibility == Visibility.Visible;

    private void PopOutTab_Executed(object sender, ExecutedRoutedEventArgs e) => PopOutCurrentTab();

    /// <summary>The tab's name as a person reads it: "My notes", not "My no_tes (3)".</summary>
    private static string TabName(TabItem tab)
    {
        var text = (tab.Header as string ?? "").Replace("_", "");
        if (text.EndsWith(" –", StringComparison.Ordinal)) text = text[..^2];   // 3.5.0: "Example –" has nothing on it
        var paren = text.IndexOf(" (", StringComparison.Ordinal);
        return paren > 0 ? text[..paren] : text;
    }

    /// <summary>
    /// Pop out (Ron, 2026-11-15: "a Pop Out that can be used for all the tabs, that pops out the screen in the tab to a full size
    /// modal window"): the tab showing moves, as it is, into a window that fills the screen; Close or Esc returns
    /// it. The Example and Exercise machines use their own pop-out (<see cref="PopOut"/>); every other tab, and an Exercise tab of
    /// questions, moves whole. Modal the same way: the main window waits, and the auto-lock and time on task carry on. The Reader
    /// works in it (its buttons are in the window's bar); a key term, a ✎ or Show it in the lesson puts the tab back first, since
    /// they open another page of the main window.
    /// </summary>
    private void PopOutCurrentTab()
    {
        if (_popOut is not null || _item is not { } item || ItemTabs.SelectedItem is not TabItem tab) return;
        if (tab == ExampleTab && ExampleScroll.Visibility == Visibility.Visible && ExampleWorkspace.PopOutRequested is not null) { PopOut(ExampleWorkspace); return; }
        if (tab == ExerciseTab && ExerciseScroll.Visibility == Visibility.Visible && ExerciseWorkspace.PopOutRequested is not null) { PopOut(ExerciseWorkspace); return; }
        if (tab.Content is not FrameworkElement content) return;

        var name = TabName(tab);
        tab.Content = new TextBlock
        {
            Style = (Style)FindResource("Lead"), Margin = new Thickness(12),
            Text = $"The {name} tab is in its own window. Press Close there (or Esc) to bring it back here.",
        };

        var win = new Window
        {
            Title = $"{item.Number} {item.Title} — {name} — PLC+",
            Owner = this, ShowInTaskbar = false, ResizeMode = ResizeMode.CanResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = Math.Max(900, ActualWidth * 0.96), Height = Math.Max(640, ActualHeight * 0.96),
            MinWidth = 640, MinHeight = 480, Icon = Icon, FontFamily = FontFamily, FontSize = FontSize, Foreground = Foreground, Background = Background,
        };
        SizePopOut(win);

        // The bar at the top: what this is, the Reader on a page it reads, and the way back.
        var heading = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        heading.Children.Add(new TextBlock { Text = $"{item.Number} {item.Title}", Foreground = (Brush)FindResource("MutedTextBrush"), TextWrapping = TextWrapping.Wrap });
        var title = new TextBlock { Text = name, Style = (Style)FindResource("SectionTitle"), TextWrapping = TextWrapping.Wrap };
        System.Windows.Automation.AutomationProperties.SetHeadingLevel(title, System.Windows.Automation.AutomationHeadingLevel.Level1);
        heading.Children.Add(title);
        var buttons = new WrapPanel { VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(buttons, Dock.Right);
        if (ReadablePage is not null)
        {
            _popRead = new Button { Command = ReadAloud, Margin = new Thickness(0, 0, 8, 0), Content = ReadAloudButton.Content, ToolTip = ReadAloudButton.ToolTip };
            ToolTipService.SetShowOnDisabled(_popRead, true);
            _popStop = new Button { Content = "■ Stop", Margin = new Thickness(0, 0, 8, 0), ToolTip = "Stops reading aloud (Esc)", Visibility = StopReadingButton.Visibility };
            _popStop.Click += (_, _) => StopReading("Stopped reading.");
            buttons.Children.Add(_popRead);
            buttons.Children.Add(_popStop);
        }
        var back = new Button
        {
            Content = "C_lose", Margin = new Thickness(0),
            ToolTip = $"Closes this window and puts the {name} tab back in the main window, as it is now (or press Esc)",
        };
        back.Click += (_, _) => win.Close();
        buttons.Children.Add(back);
        var top = new DockPanel { Margin = new Thickness(18, 10, 16, 6) };
        top.Children.Add(buttons);
        top.Children.Add(heading);
        DockPanel.SetDock(top, Dock.Top);

        // The status line at the bottom: the same words as the main window's.
        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(16, 6, 16, 6) };
        status.SetBinding(TextBlock.TextProperty, new System.Windows.Data.Binding(nameof(ShellViewModel.Status)) { Source = _vm });
        System.Windows.Automation.AutomationProperties.SetLiveSetting(status, System.Windows.Automation.AutomationLiveSetting.Polite);
        var bar = new Border { Child = status, BorderBrush = (Brush)FindResource("LineBrush"), BorderThickness = new Thickness(0, 1, 0, 0), Background = (Brush)FindResource("PanelBrush") };
        DockPanel.SetDock(bar, Dock.Bottom);

        var holder = new Border { Margin = new Thickness(18, 0, 16, 10), Child = content };
        var dock = new DockPanel { LastChildFill = true, Background = (Brush)FindResource("PageBrush") };
        dock.Children.Add(top);
        dock.Children.Add(bar);
        dock.Children.Add(holder);
        dock.LayoutTransform = new ScaleTransform(_vm.TextScale, _vm.TextScale);
        win.Content = dock;

        // The Reader's keys work here as in the main window: Ctrl+Shift+A reads or pauses; Esc stops reading, or puts the tab back.
        win.CommandBindings.Add(new CommandBinding(ReadAloud, ReadAloud_Executed, ItemShown_CanExecute));
        win.InputBindings.Add(new KeyBinding(ReadAloud, Key.A, ModifierKeys.Control | ModifierKeys.Shift));
        win.PreviewKeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && _reader.IsReading && Keyboard.FocusedElement is not TextBox) { StopReading("Stopped reading."); e.Handled = true; }
        };
        win.KeyDown += (_, e) => ClosePopOutKey(win, e);
        win.PreviewMouseMove += (_, _) => _lastInput = DateTime.Now;   // using the pop-out is using PLC+ (auto-lock)
        win.Loaded += (_, _) => back.Focus();

        var me = new System.Windows.Interop.WindowInteropHelper(this).Handle;
        win.Closing += (_, _) =>
        {
            RememberPopOut(win);
            EnableWindow(me, true);   // before it goes, so Windows hands the focus back to the main window
        };
        win.Closed += (_, _) =>
        {
            _popOut = null;
            _popRead = _popStop = null;
            System.Windows.Data.BindingOperations.ClearBinding(status, TextBlock.TextProperty);
            holder.Child = null;
            tab.Content = content;
            Activate();
            PopOutTabButton.Focus();
            CommandManager.InvalidateRequerySuggested();
        };

        _popOut = win;
        EnableWindow(me, false);         // modal: the main window cannot be used or focused while the pop-out is open
        win.Show();
        SetStatus($"The {name} tab fills the screen. Close (or Esc) returns it to the main window, with the path, the menus and Next.");
    }

    // ---- Moving around ---------------------------------------------------------------------------------

    private void ShowTab_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        // the tab by its name (3.5.0: the tabs are in flow order, so Ctrl+3 is Laboratory and Ctrl+4 Exercise)
        if (e.Parameter is string s && FindName(s) is TabItem tab && ItemTabs.Items.Contains(tab) && tab.Visibility == Visibility.Visible)
            ItemTabs.SelectedItem = tab;
    }

    private void ItemShown_CanExecute(object sender, CanExecuteRoutedEventArgs e) => e.CanExecute = _item is not null;

    // ---- File menu: the program on the Example or Exercise tab ----------------------------------------

    private MachineWorkspace? ShownWorkspace =>
        _item is null ? null
        : ItemTabs.SelectedItem == ExerciseTab && ExerciseWorkspace.Visibility == Visibility.Visible ? ExerciseWorkspace
        : ItemTabs.SelectedItem == ExampleTab && ExampleWorkspace.Visibility == Visibility.Visible ? ExampleWorkspace
        : null;

    /// <summary>My program, whichever tab is showing, when the item has an exercise.</summary>
    private MachineWorkspace? MyProgram => _item?.Exercise is not null && ExerciseWorkspace.Visibility == Visibility.Visible ? ExerciseWorkspace : null;

    private void FileMenu_Opened(object sender, RoutedEventArgs e)
    {
        var ws = ShownWorkspace ?? MyProgram;
        var exercise = MyProgram is not null;
        OpenProgramItem.IsEnabled = SaveProgramItem.IsEnabled = exercise;
        SavePictureItem.IsEnabled = ws is not null;
        const string why = " Available on an item that has an exercise.";
        OpenProgramItem.ToolTip = "Opens a program saved from PLC+ (.plcprogram) as My program on the Exercise tab." + (exercise ? "" : why);
        SaveProgramItem.ToolTip = "Saves My program to a file you choose (.plcprogram), to keep, hand in or open on another computer." + (exercise ? "" : why);
        SavePictureItem.ToolTip = "Saves the rungs as a picture (PNG), for a report or a handout: the Example's program on the Example tab, My program otherwise." + (ws is null ? " Available on an item with a machine." : "");
        foreach (var item in new[] { OpenProgramItem, SaveProgramItem, SavePictureItem }) ToolTipService.SetShowOnDisabled(item, true);
    }

    private void OpenProgram_Click(object sender, RoutedEventArgs e)
    {
        if (MyProgram is not { } ws) return;
        ItemTabs.SelectedItem = ExerciseTab; // so the learner sees what was opened
        ws.OpenProgram();
    }

    private void SaveProgram_Click(object sender, RoutedEventArgs e) => MyProgram?.SaveProgram();

    private void SavePicture_Click(object sender, RoutedEventArgs e) => (ShownWorkspace ?? MyProgram)?.SavePicture();

    /// <summary>The help panel's first part says what the screen showing now is for (checklist: local help).</summary>
    private void ShowScreenHelp()
    {
        (HelpScreenTitle.Text, HelpScreenText.Text) = ToolsPage.Visibility == Visibility.Visible
            ? ("This screen: Tools", "PLC+'s free Tools, each in a window of its own: the free ladder editor (any program on one of the book's machines, with no task and no tests), the number converter (decimal, binary, hexadecimal, BCD), the truth table and logic rung, Ohm's law and circuits, and Check a report (for instructors). Press a tool's button to open it; keep it beside a lesson if you like. Nothing you do in a tool counts toward your progress, and a tool saves only files you choose. The start screen's Course Tools open them without signing in.")
            : GlossaryPage.Visibility == Visibility.Visible
            ? ("This screen: Glossary", "The book's key terms, A to Z: what each means, its other names, and the items that use it. Type in Find a term to look one up; press an item number under Used in to open that item. In a lesson, the item's key terms have a dotted underline the first time they are used on a page: point at it to read its meaning, click it to come here.")
            : NotesPage.Visibility == Visibility.Visible
            ? ("This screen: My notes", "Every note you have written on the lessons, newest first. Type words in Find in my notes to search your notes and the paragraphs they are on. Open goes to the note in its lesson; Edit changes it; Delete asks first. Only you see your notes: they are kept in your progress file, locked with your PIN and backed up with it, and never go in a report.")
            : ReportsPage.Visibility == Visibility.Visible
            ? ("This screen: Hand in a report", "1. Choose a module check, or everything so far. 2. Check what the report will say; My details for reports adds your student ID, course and class code to the cover. 3. Save the PDF report, and hand in that file as it is, the way your instructor asks; do not save it again in another program. The result line is a one-line summary of the report your instructor can check: copy it if they ask for it. A report made before the check is complete is marked Incomplete. Every report you make is listed at the bottom.")
            : DashboardPage.Visibility == Visibility.Visible
            ? ("This screen: My progress", "Your progress through the whole path. ★ mastered, ✓ complete, ↺ review suggested, ◐ in progress, ○ not started. Review suggested lists what to read again. At a module check, make a report to hand in: Hand in a report, the next row in PlusBook Tools. Time counts while you use PLC+.")
            : _item is null && _module?.Status == ModuleStatus.ComingLater
            ? ("This screen: a module in development", "A module still being written: what it will teach. It is in the path so you can see where it fits; its items come in a later version of PLC+. Go ▸ Continue where I left off takes you to your next item.")
            : _item is null
            ? ("This screen: a module", "A module's first page: what to finish first, what you will be able to do and the courses those outcomes meet (Florida's PLC course guides, a column for each course; ETS1542 is the lecture, ETS1542C the same course with its lab), its topics and its items. Press the button under the title to start, or choose an item on the left. To print the whole module, open any of its items and choose the Print tab (Ctrl+9).")
            : ItemTabs.SelectedItem == ExampleTab && ExamplePageShowing is not null
                ? ("This screen: Example", "An example to try, with a picture of it: move the sliders, click the switches, or hold the buttons, and watch what changes. The words above it say what to try and what to watch for. " +
                   (_exampleTitles.Count > 1 ? "This item has more than one: choose Example 1, Example 2 … at the top. " : "") + "Nothing here counts toward your progress. Pop out gives it a window of its own; 🔊 Read aloud reads it.")
            : ItemTabs.SelectedItem == ExampleTab && ExampleWorkspace.Visibility == Visibility.Visible && ExampleWorkspace.IsStructuredText
                ? ("This screen: Example", "A working program in Structured Text, on a machine like the exercise's (not the same one). Work the machine: each line shows at its right the values it set, and under the text every tag's value now. Choose another program in the Program list (A common mistake, or The same in ladder to compare); Check this program runs the task's tests. Nothing here counts toward your progress.")
            : ItemTabs.SelectedItem == ExerciseTab && ExerciseWorkspace.Visibility == Visibility.Visible && ExerciseWorkspace.IsStructuredText
                ? ("This screen: Exercise", "Write your own program in Structured Text: type it in the box (each statement ends with a semicolon; := gives a value). About a second after you stop typing it runs. Problems lists what is wrong with its line: choose one to put the cursor there. Start again ▾ gives the starting program back (Ctrl+Z in the box undoes it). Check my program runs the tests; when they all pass, the item is complete.")
            : ItemTabs.SelectedItem == ExampleTab && ExampleWorkspace.Visibility == Visibility.Visible
                ? ("This screen: Example", "A working program, on a machine like the exercise's (not the same one). Work the machine and watch power flow along the rungs. Choose A common mistake in the Program list to see it go wrong; Check this program runs the task's tests on it. Pop out gives it a window of its own. Examples do not count toward your progress.")
            : ItemTabs.SelectedItem == ExerciseTab && ExerciseWorkspace.Visibility == Visibility.Visible
                ? ("This screen: Exercise", "Write your own program. Click a part and type its tag in the Tag box, then press Enter. The tools above the rungs add contacts (key O), coils (Q), branches (B) and boxes (I). Check my program runs the tests: when they all pass, the item is complete. In a find-and-fix exercise My program starts with a fault: work the machine, find it, fix it; Start again ▾ gives the program back. Pop out gives it a window of its own.")
            : ItemTabs.SelectedItem == ResourcesTab
                ? ("This screen: Resources", "Websites, videos, books and equipment outside the book on this item's topics. Show chooses this item, its module or the whole book; Kind and Free only narrow the list; Filter finds a word. A link opens in your web browser; a book is listed by title, author, publisher and ISBN to find in a library or shop. Nothing here counts toward your progress. ◂ Back to returns to the learning tab you were on.")
            : ItemTabs.SelectedItem == ClassTab
                ? ("This screen: Class", "Your instructor's course pack for this item: the schedule, due dates, announcements and notes they added. It shows only after you load a course pack (Learner ▸ Load a course pack…). ◂ Back to returns to the learning tab you were on.")
            : ItemTabs.SelectedItem == ReferenceTab
                ? ("This screen: Reference", "The symbols and rules this item uses, with the Allen-Bradley names, to look up while you work. Right-click a paragraph to keep a note on it.")
            : ItemTabs.SelectedItem == ReviewTab
                ? ("This screen: Review", "What to remember from this item, like the end of a textbook chapter: the key takeaways, the key terms and what they mean, flashcards to practise the terms (click a card to turn it over), and a self-test. The self-test counts for nothing: each answer shows whether it is right and why. Read it before a module check. 🔊 Read aloud reads it to you.")
            : ItemTabs.SelectedItem == LabTab
                ? ("This screen: Laboratory", "The lab exercise for this item: what you do live, on the real PLC and equipment in the lab, what to bring and what to show your lab instructor. Read it before the lab session. Not every item has one; your instructor may add more for your class, and instructors who teach with the book can contribute one from the Feedback tab (Contribute…). Right-click a paragraph to keep a note on it.")
            : ItemTabs.SelectedItem == NotesTab
                ? ("This screen: My notes", "Your own notes on this item. Write a note on the item as a whole in Write a note. To note one paragraph, right-click it in the lesson: a ✎ after the paragraph shows it, and clicking the ✎ brings you here. Answers you kept from the Ask the AI tab are listed here too, marked as the AI's. Only you see your notes; they never go in a report. Go ▸ My notes lists every note, with a search. To send feedback about this page, use the Feedback tab.")
            : ItemTabs.SelectedItem == AiTab
                ? ("This screen: Ask the AI (optional)", "Optional: PLC+ works fully without it. Type a question about this item and press Enter (Shift+Enter starts a new line): the AI answers from the item's lesson. Save to my notes keeps the question and the answer on the My notes tab, marked as the AI's; Discard throws it away. The AI's words are not the book's: check them against the lesson. AI settings… chooses the AI company and its key, kept on this computer only; only the question and the lesson are sent, never your name or progress.")
            : ItemTabs.SelectedItem == PrintTab
                ? ("This screen: Print", "The whole module as text, for paper: its outcomes and the courses they meet, every lesson, its written examples, each exercise as it is set (never its answer), its lab pages and the Reference pages it uses. The module check and its answers are left out. Print this module… opens Windows' print dialog (Microsoft Print to PDF makes a PDF); Save as text… keeps it as a file. A module still in development has nothing to print yet.")
            : ItemTabs.SelectedItem == FeedbackTab
                ? ("This screen: Feedback", "Send feedback about this page directly to Dr. Ron Eaglin on softwareplus.ai, or see the list of changes made in PLC+ from reader feedback. Instructors who teach with the book can Contribute… an example, an exercise or a laboratory for this page; accepted contributions appear on its tabs, credited. By default only the page number, item ID and tab are included when About this page is checked; technical details (version, exercise ID and screen size) are off by default and shown in full before opening your browser. Nothing personal or from your progress file is ever sent.")
            : ItemTabs.SelectedItem == ExerciseTab
                ? QuizScroll.Visibility == Visibility.Visible
                    ? ("This screen: Questions", "Answer every question, then press Check my answers at the bottom. Each answer is marked ✓ or ✗. In practice questions every answer says why, and a wrong one shows the right answer. In a module check, a wrong one says where to read again. Change the wrong ones and check again; your answers stay while PLC+ is open. For a machine with a fault, work its buttons and watch which contact or device never changes; right-click a contact or coil to force it.")
                    : ("This screen: Exercise", "What this item asks you to do. A reading has no exercise; a module check lists the items it covers.")
                : ("This screen: Learn", "The lesson. Read it, then Next ▸ (top right) takes you through the item's Example, Laboratory, Exercise and Review tabs, skipping one with nothing on it, and on to the next item. A reading is complete when you press I have read this. To keep a note on a paragraph, right-click it and choose Add a note to this paragraph: a ✎ after it shows the note. The My notes tab has your notes on this item; Ask the AI (optional) has its own tab; Print has the whole module as text. In this item, at the top, says what you will be able to do and lists the key terms; a key term in the lesson has a dotted underline (point at it for its meaning). 🔊 Read aloud reads the page to you, or right-click a paragraph ▸ Read aloud from here.");
    }

    // ---- The rest --------------------------------------------------------------------------------------

    /// <summary>
    /// The status line. While a tab is popped out, words that point at the main window (Next ▸, a menu) say to put the tab back
    /// first, since the main window waits behind it (UX review 2026-11-15).
    /// </summary>
    private void SetStatus(string text) =>
        _vm.Status = _popOut is not null && MainWindowWords.Any(w => text.Contains(w, StringComparison.Ordinal))
            ? text + " (Those are in the main window: press Close there first.)"
            : text;

    private static readonly string[] MainWindowWords = ["Next ▸", "Previous", "Go ▸", "File ▸", "View ▸", "Learner ▸", "Help ▸", "AI ▸", "Ctrl+Shift+R", "top right"];

    /// <summary>The keys that close a pop-out: Esc (not while typing in a box: Esc there is not "go back"), and Ctrl+Shift+O, which opened it.</summary>
    private static void ClosePopOutKey(Window win, KeyEventArgs e)
    {
        if (e.Handled) return;
        var esc = e.Key == Key.Escape && Keyboard.FocusedElement is not TextBox;
        var toggle = e.Key == Key.O && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift);
        if (!esc && !toggle) return;
        e.Handled = true;
        win.Close();
    }

    /// <summary>
    /// F1, the Hide help buttons and the strip at the right edge (plan W.4): help folds to the right and opens again; the learner's
    /// choice is kept for them. (Help stepping aside by itself, for a machine or large text, is not their choice and is not kept.)
    /// </summary>
    private void Help_Executed(object sender, RoutedEventArgs e)
    {
        var open = HelpPanel.Visibility != Visibility.Visible;
        HelpPanel.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        if (_session is not null)
        {
            _session.Data.Preferences[HelpPreference] = open ? "open" : "folded";
            SaveProgress();
        }
        // From a button, focus follows to the one that now shows; F1 leaves it where it was (on the rungs, say).
        if (sender is Button) { if (open) FoldHelpButton.Focus(); else HelpStripButton.Focus(); }
        else if (!open && HelpPanel.IsKeyboardFocusWithin) HelpStripButton.Focus();
        SetStatus(open ? "Help is open on the right. Hide help (the light blue bar at its top, or F1) hides it."
                       : "Help is hidden to the right, so the page has more room. The light blue Help strip at the right edge (or F1) opens it again.");
    }

    private const string HelpPreference = "helpPanel";

    // ---- W.8: PlusBook Learning hides to the left, as help hides to the right ---------------------------

    private const string PathPreference = "pathPanel";
    private GridLength _pathWidth = new(320);

    /// <summary>F2, Hide menu and the Menu strip: the path hides to the left and comes back; the learner's choice is kept for them.</summary>
    private void Menu_Executed(object sender, RoutedEventArgs e)
    {
        var open = PathPanel.Visibility != Visibility.Visible;
        SetPathOpen(open);
        if (_session is not null)
        {
            _session.Data.Preferences[PathPreference] = open ? "open" : "folded";
            SaveProgress();
        }
        // focus follows to whichever of the bar and the strip now shows, so the keyboard is never left on something hidden
        if (open)
        {
            PathPanel.UpdateLayout();
            if (PathTree.SelectedItem is PathNode selected && RowOf(selected) is { } row) row.Focus();
            else PathTree.Focus();
        }
        else if (e.OriginalSource is Button || PathPanel.IsKeyboardFocusWithin || Keyboard.FocusedElement is null) PathStripButton.Focus();
        SetStatus(open ? "PlusBook Learning is open on the left. Hide menu (the lavender bar at its top, or F2) hides it."
                       : "PlusBook Learning is hidden to the left, so the page has more room. The lavender Menu strip at the left edge (or F2) shows it again.");
    }

    private void SetPathOpen(bool open)
    {
        if (!open && PathPanel.Visibility == Visibility.Visible && PathColumn.Width.Value > 0) _pathWidth = PathColumn.Width;
        PathPanel.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        PathSplitter.Visibility = PathPanel.Visibility;
        PathColumn.MinWidth = open ? 220 / _vm.TextScale : 0;
        PathColumn.Width = open ? _pathWidth : new GridLength(0);
        SplitterColumn.Width = new GridLength(open ? 5 : 0);
        PathStrip.Visibility = open ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>The path as this learner left it: open the first time.</summary>
    private void ShowPathAsLeft() => SetPathOpen(_session?.Data.Preferences.GetValueOrDefault(PathPreference) != "folded");

    /// <summary>
    /// W.14: a narrow window (a big text scale, or a small screen) folds help, then the path, so the page keeps its room; each comes
    /// back with F1 or the Menu strip, and folds again only after the window has been wide in between.
    /// </summary>
    private void FitToWidth()
    {
        var w = ActualWidth;
        if (w <= 0 || _vm is null) return;
        var folded = "";
        if (w < 1000 && HelpPanel.Visibility == Visibility.Visible && !_narrowFolded.help)
        {
            HelpPanel.Visibility = Visibility.Collapsed;
            _narrowFolded.help = true;
            folded = "help is hidden to the right (the Help strip, or F1, brings it back)";
        }
        if (w < 760 && PathPanel.Visibility == Visibility.Visible && !_narrowFolded.path)
        {
            SetPathOpen(false);
            _narrowFolded.path = true;
            folded += (folded.Length > 0 ? ", and " : "") + "PlusBook Learning is hidden to the left (the Menu strip, or F2, brings it back)";
        }
        if (folded.Length > 0 && _session is not null) SetStatus($"The window is narrow, so {folded}, to give the page room.");
        if (w >= 1000) _narrowFolded.help = false;
        if (w >= 760) _narrowFolded.path = false;
        var room = Math.Max(200, w - (PathPanel.Visibility == Visibility.Visible ? PathColumn.ActualWidth + 5 : 0) - (HelpPanel.Visibility == Visibility.Visible ? HelpPanel.ActualWidth : 0) - 40);
        PageColumn.MinWidth = Math.Min(600 / _vm.TextScale, room);
    }

    private (bool help, bool path) _narrowFolded;

    // ---- W.12: the Print tab (Learning Core 1.39.1) ------------------------------------------------------

    /// <summary>
    /// The Print tab: the module as text, built once per module by the core. A live widget (a ladder to try, a circuit, a number)
    /// prints as its title, since the printout is text; the Example prints the machine's task and brief, the Exercise its task as
    /// set (never a program that solves it).
    /// </summary>
    internal void ShowPrint()
    {
        if (_item is null) return;
        PrintView.ShowModule(_package, _item.Module, new Learning.Core.Content.ModulePrintOptions
        {
            Figure = PrintedWidget,
            Example = item => _plc.Find(item.Example) is { } c ? new Learning.Core.Content.PrintedTask("The machine: " + c.Challenge.Title, c.Challenge.Brief) : null,
            Exercise = item => _plc.Find(item.Exercise) is { } c ? new Learning.Core.Content.PrintedTask(c.Challenge.Title, c.Challenge.Brief) : null,
            ExampleHeading = "Example to try",
            // A module still being written says so, not that it is locked.
            LockedNotice = m => m.Status == ModuleStatus.ComingLater
                ? $"*Module {m.Number} is in development: it is written after this version, so there is nothing of it to print yet. Its outcomes are on its first page.*"
                : Learning.Core.Content.ModulePrint.Notice(m),
        });
    }

    /// <summary>A lesson widget on the printed page: words in place of the live part.</summary>
    private static IEnumerable<string>? PrintedWidget(WidgetTag w) => w.Name switch
    {
        "truth-table" => null,   // the core prints its summary line
        "ladder" or "try-ladder" => ["*A ladder program, to run on the Learn tab in PLC+.*"],
        "try-logic" => [$"*Try it in PLC+: the logic {w.Argument.Trim()}, as switches, a truth table and a ladder rung.*"],
        "try-number" => [$"*Try it in PLC+: a number in {w.Argument.Trim()}, bit by bit.*"],
        "try-circuit" => [$"*Try it in PLC+: a circuit ({w.Argument.Trim()}), with sliders for the voltage and the resistances.*"],
        _ => null,
    };

    // ---- The Tools page (D8; Learning Core 3.23) ---------------------------------------------------------

    /// <summary>The Tools page: the free Tools, each opening in a window of its own.</summary>
    private void ShowToolsPage()
    {
        StopReading();
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        var kept = KeepNoteDraft();
        _item = null;
        _module = null;
        _vm.CurrentItem = null;
        _vm.CurrentModule = null;
        ItemPage.Visibility = ModulePage.Visibility = DashboardPage.Visibility = ReportsPage.Visibility = NotesPage.Visibility = GlossaryPage.Visibility = Visibility.Collapsed;
        ToolsPage.Visibility = Visibility.Visible;
        _vm.Refresh();
        ShowScreenHelp();
        SetStatus((kept is null ? "" : kept + " ") + "Tools: the free ladder editor, the number converter, the truth table and logic rung, Ohm's law, and Check a report, each in a window of its own. Nothing here counts toward your progress.");
    }

    internal void ShowTools_Click(object sender, RoutedEventArgs e) => _vm.Choose(_vm.Tools);

    /// <summary>Help as this learner left it: open the first time; folded above 120 % text, as <see cref="FitToTextSize"/> does.</summary>
    private void ShowHelpAsLeft() =>
        HelpPanel.Visibility = _session?.Data.Preferences.GetValueOrDefault(HelpPreference) == "folded" || _vm.TextScale > 1.2 ? Visibility.Collapsed : Visibility.Visible;

    /// <summary>Updates the W.16+ Feedback tab with current item, last-viewed tab, and optional exercise ID (zero PII).</summary>
    private void RefreshFeedback()
    {
        if (_item is not { } item) { FeedbackView.ShowItem(null, null); return; }
        FeedbackView.ShowContext(new global::Learning.Wpf.FeedbackContext(
            ModuleNumber: item.Number,
            ItemId: item.Id,
            ItemTitle: item.Title,
            ActiveTab: _lastNonFeedbackTab,
            TemplateId: _lastNonFeedbackTab == "Exercise" ? item.Exercise : null,
            QuestionId: _reportedQuestionId));
    }

    /// <summary>Help ▸ What's new… (LearningCore 1.42.0, B.6): shows release notes and feedback-driven changes.</summary>
    private void WhatsNew_Click(object sender, RoutedEventArgs e)
    {
        if (_package.WhatsNew.Count > 0)
        {
            global::Learning.Wpf.WhatsNewDialog.Show(this, _package.WhatsNew, onOpenItem: id =>
            {
                if (_package.FindItem(id) is { } target) _vm.Select(target);
            });
        }
        else
        {
            var dlg = new global::Learning.Wpf.WhatsNewDialog(_package.WhatsNew)
            {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
            };
            dlg.ShowDialog();
        }
    }

    /// <summary>Help ▸ Send feedback (plan F.1): the feedback form on softwareplus.ai, naming PLC+ and this version.</summary>
    private void SendFeedback_Click(object sender, RoutedEventArgs e) => WebLinks.Open(this, WebLinks.Feedback, "The feedback form");

    private void About_Click(object sender, RoutedEventArgs e) => PlcAbout.Create(this).ShowDialog();

    private void WebHelp_Click(object sender, RoutedEventArgs e) => WebLinks.Open(this, WebLinks.Help, "Help on the web");

    // ---- Review, In this item, Glossary (Learning Core plan 3.11–3.13) ------------------------------------

    /// <summary>The Review tab's page: takeaways, key terms, then the flashcards and the self-test as widgets.</summary>
    private string ReviewMarkdown(LearningItem item)
    {
        var md = new StringBuilder($"# Review: {item.Title}\n\n");
        md.Append("## Key takeaways\n\n");
        if (item.Takeaways.Count == 0) md.Append("*The key takeaways for this item are still to be written.*\n\n");
        foreach (var t in item.Takeaways) md.Append("- ").Append(t).Append('\n');
        var terms = item.Terms.Select(_package.Glossary.Find).OfType<GlossaryEntry>().ToList();
        md.Append("\n## Key terms\n\n");
        if (terms.Count == 0) md.Append("*No key terms are listed for this item yet. Go ▸ Glossary has every term in the book.*\n\n");
        foreach (var t in terms) md.Append("**").Append(t.Term).Append("**: ").Append(t.Definition).Append("\n\n");
        if (terms.Count > 0) md.Append("## Flashcards\n\nPractise the key terms: say what each means, then turn the card over to check.\n\n[[flashcards: ").Append(item.Id).Append("]]\n\n");
        md.Append("## Self-test\n\n");
        if (item.SelfTest is null) md.Append("*There is no self-test for this item yet.*");
        else md.Append("Questions to check yourself before you move on. They count for nothing: each answer shows whether it is right, and why.\n\n[[self-test: ").Append(item.Id).Append("]]");
        return md.ToString();
    }

    /// <summary>The self-test on the Review tab, so answers not yet checked are kept like the Exercise's.</summary>
    private QuizView? _selfTest;

    private UIElement? ReviewWidget(WidgetTag w)
    {
        if (_package.FindItem(w.Argument) is not { } item) return null;
        if (w.Name == "flashcards")
        {
            ReviewSchedule? schedule = null;
            if (_session is { } s)
            {
                s.Data.ReviewSchedule ??= new ReviewSchedule();
                schedule = s.Data.ReviewSchedule;
            }
            return new FlashcardsView(item.Terms.Select(_package.Glossary.Find).OfType<GlossaryEntry>(), schedule, (_, _, _) => SaveProgress());
        }
        if (w.Name == "self-test" && item.SelfTest is { } quiz)
        {
            _selfTest?.Remember();
            var view = new QuizView { ShuffleSeed = _session?.Data.Profile.ProfileId ?? "", SelfTest = true };
            _selfTest = view;
            view.Load(quiz, quiz.Title, []);
            view.Graded += r => SetStatus(r.Passed
                ? $"Self-test: {r.Score:0.#} of {r.MaxScore:0.#}. Well done; it counts for nothing, so move on when you are ready."
                : $"Self-test: {r.Score:0.#} of {r.MaxScore:0.#}. Each answer says why; read those parts of the lesson again, then try again.");
            return view;
        }
        return null;
    }

    /// <summary>In this item (Learning Core plan 3.12): the objectives, the key terms and the time, at the top of the lesson.</summary>
    private void ShowInThisItem(LearningItem item)
    {
        InThisItemPanel.Children.Clear();
        var objectives = item.Objectives.Select(o => item.Module.Outcomes.FirstOrDefault(x => x.Id.Equals(o, StringComparison.OrdinalIgnoreCase))?.Text).OfType<string>().ToList();
        var terms = item.Terms.Select(_package.Glossary.Find).OfType<GlossaryEntry>().ToList();
        if (objectives.Count == 0 && terms.Count == 0 && item.Minutes == 0) { InThisItemBand.Visibility = Visibility.Collapsed; return; }
        InThisItemBand.Visibility = Visibility.Visible;
        var head = new TextBlock { Text = item.Minutes > 0 ? $"In this item · about {item.Minutes} minutes" : "In this item", FontWeight = FontWeights.SemiBold };
        System.Windows.Automation.AutomationProperties.SetHeadingLevel(head, System.Windows.Automation.AutomationHeadingLevel.Level2);
        InThisItemPanel.Children.Add(head);
        foreach (var o in objectives)
            InThisItemPanel.Children.Add(new TextBlock { Text = "You will be able to: " + o, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
        if (terms.Count == 0) return;
        var row = new WrapPanel { Margin = new Thickness(0, 4, 0, 0) };
        row.Children.Add(new TextBlock { Text = "Key terms:", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) });
        foreach (var t in terms)
        {
            var b = new Button
            {
                Content = t.Term, Padding = new Thickness(8, 0, 8, 1), Margin = new Thickness(0, 0, 4, 2),
                ToolTip = $"{t.Term}: {t.Definition}{Environment.NewLine}Click to see it in the Glossary.",
            };
            System.Windows.Automation.AutomationProperties.SetName(b, $"Key term {t.Term}: {t.Definition}");
            var entry = t;
            b.Click += (_, _) => ShowGlossaryPage(entry);
            row.Children.Add(b);
        }
        InThisItemPanel.Children.Add(row);
    }

    /// <summary>The Glossary page, at one term (from a key term in a lesson) or at the top.</summary>
    private void ShowGlossaryPage(GlossaryEntry? entry)
    {
        _popOut?.Close();   // a key term clicked in a popped-out tab: the tab goes back, then the Glossary opens
        if (entry is not null && !_vm.Glossary.IsSelected)
        {
            _glossaryTerm = entry;
            _glossaryFrom = _item is { } from ? (from, ItemTabs.SelectedItem as TabItem) : null;
            _vm.Choose(_vm.Glossary);   // the path's selection opens the page (and remembers where the learner was)
            return;
        }
        StopReading();
        ExerciseWorkspace.CommitPendingEdit();
        QuizPanel.Remember();
        _selfTest?.Remember();
        var kept = KeepNoteDraft();
        _item = null;
        _module = null;
        _vm.CurrentItem = null;
        _vm.CurrentModule = null;
        ItemPage.Visibility = ModulePage.Visibility = DashboardPage.Visibility = ReportsPage.Visibility = NotesPage.Visibility = ToolsPage.Visibility = Visibility.Collapsed;
        GlossaryPage.Visibility = Visibility.Visible;
        _vm.Refresh();
        var term = entry ?? _glossaryTerm;
        _glossaryTerm = null;
        GlossaryView.SetBack(_glossaryFrom is var (fromItem, fromTab) ? $"◂ Back to {fromItem.Number} ({(fromTab?.Header as string ?? "Learn").Replace("_", "", StringComparison.Ordinal)})" : null);
        if (term is not null) GlossaryView.ShowTerm(term);
        ShowScreenHelp();
        SetStatus((kept is null ? "" : kept + " ") + (term is not null
            ? $"Glossary: “{term.Term}” is marked. Press an item number under Used in to open that item" + (_glossaryFrom is null ? "." : ", or ◂ Back to go back where you were.")
            : "Glossary: every key term, A to Z. Type in Find a term to look one up."));
    }

    private GlossaryEntry? _glossaryTerm;
    /// <summary>The item and tab the learner left for the Glossary, to go back to.</summary>
    private (LearningItem Item, TabItem? Tab)? _glossaryFrom;

    private void BackFromGlossary()
    {
        if (_glossaryFrom is not var (item, tab)) return;
        _glossaryFrom = null;
        _vm.Select(item);
        if (tab is not null && _item == item) ItemTabs.SelectedItem = tab;
        SetStatus($"Back on {item}.");
    }

    // ---- The Reader (Learning Core plan 3.15) -----------------------------------------------------------

    public static readonly RoutedUICommand ReadAloud = new("Read aloud", nameof(ReadAloud), typeof(MainWindow));

    private readonly Reader _reader = new(PlcAi.Shared);
    private int _readRun;
    /// <summary>Why reading stopped, for the status line (a tab change, another page).</summary>
    private string? _stopReason;
    private MarkdownView? _readView;

    /// <summary>The page on the tab showing, if it is one the Reader reads.</summary>
    private MarkdownView? ReadablePage =>
        ItemTabs.SelectedItem == LearnTab ? LearnView : ItemTabs.SelectedItem == ExampleTab ? ExamplePageShowing : ItemTabs.SelectedItem == LabTab ? LabView
        : ItemTabs.SelectedItem == ReviewTab ? ReviewView : ItemTabs.SelectedItem == ReferenceTab ? ReferenceView : null;

    private void ReadAloud_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_reader.IsReading && !_reader.IsPaused) { _reader.Pause(); ShowReaderButtons(); SetStatus("Paused. Press ▶ Go on to carry on, or ■ Stop."); }
        else if (_reader.IsReading) { _reader.Resume(); ShowReaderButtons(); SetStatus("Reading aloud."); }
        else _ = ReadPage(null);
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape && _reader.IsReading && Keyboard.FocusedElement is not TextBox)
        {
            StopReading("Stopped reading.");
            e.Handled = true;
        }
        base.OnPreviewKeyDown(e);
    }

    private void StopReading_Click(object sender, RoutedEventArgs e)
    {
        StopReading("Stopped reading.");
    }

    private void StopReading(string? why = null)
    {
        if (!_reader.IsReading) return;
        _stopReason = why ?? "Reading stopped because you left the page. Press 🔊 Read aloud to read again.";
        _reader.Stop();
        _readView?.ShowReading(null);
        _readView = null;
        ShowReaderButtons();
    }

    /// <summary>The voice line under the reading buttons: which voice reads, and a link to change it.</summary>
    private void ShowVoice()
    {
        var (voice, rate) = ReaderSettingsWindow.Chosen(_session?.Data);
        VoiceName.Text = voice.Name + (Math.Abs(rate - 1.0) > 0.01 ? $", {rate:0.##}× speed" : "");
    }

    private void ShowReaderButtons()
    {
        ReadAloudButton.Content = !_reader.IsReading ? "🔊 Read aloud" : _reader.IsPaused ? "▶ Go on" : "⏸ Pause";
        ReadAloudButton.ToolTip = !_reader.IsReading ? MarkdownView.ReadTip
            : _reader.IsPaused ? "Goes on reading from where it paused (Ctrl+Shift+A)" : "Pauses reading (Ctrl+Shift+A); ■ Stop or Esc stops";
        StopReadingButton.Visibility = _reader.IsReading ? Visibility.Visible : Visibility.Collapsed;
        LearnView.SetReadLink(!_reader.IsReading ? "🔊 Read" : _reader.IsPaused ? "▶ Go on" : "⏸ Pause", (string)ReadAloudButton.ToolTip);
        if (_popRead is not null) { _popRead.Content = ReadAloudButton.Content; _popRead.ToolTip = ReadAloudButton.ToolTip; }
        if (_popStop is not null) _popStop.Visibility = StopReadingButton.Visibility;
    }

    /// <summary>Reads the page showing aloud, from a block or the start.</summary>
    private async Task ReadPage(int? from)
    {
        if (_item is null || _session is null) return;
        if (ReadablePage is not { } view)
        {
            SetStatus("The Reader reads the Learn, Laboratory, Review and Reference tabs. Open one of them, then press 🔊 Read aloud.");
            return;
        }
        var blocks = view.ReadableBlocks;
        var (voice, rate) = ReaderSettingsWindow.Chosen(_session.Data);
        if (voice.IsCloud)
        {
            var characters = blocks.Skip(from ?? 0).Sum(b => b.Length);
            var cost = PlcAi.Shared.EstimateSpeech(voice.Id, characters);
            if (!ChoiceWindow.Ask(DialogOwner, "PLC+ — Read aloud", "Read this page with a Google voice?",
                    $"{characters:N0} characters with {voice.Name}" + (cost is { } c ? $": about ${c:0.000}, charged to the Google account in AI settings." : ".") +
                    " A part already heard in this session costs nothing again. A Windows voice is free: View ▸ Reader voice and speed….",
                    "Read it", "Reads the page aloud", "Not now", "Nothing is read or charged"))
            {
                SetStatus("Nothing was read or charged.");
                return;
            }
        }
        StopReading();
        _readView = view;
        ShowReaderButtons();
        SetStatus($"Reading aloud with {voice.Name}. The part being read (a paragraph, or a row of a table) has an amber background. ⏸ Pause or ■ Stop {(_popOut is null ? "above the tabs" : "at the top")} (Ctrl+Shift+A pauses).");
        var run = ++_readRun;
        string? problem;
        try
        {
            problem = await _reader.ReadAsync(blocks, from ?? 0, voice, rate);
        }
        catch (Exception ex)
        {
            problem = "The page could not be read aloud: " + ex.Message + " Choose another voice in View ▸ Reader voice and speed….";
        }
        if (run != _readRun) return; // a newer reading took over
        view.ShowReading(null);
        var stoppedByLearner = _readView is null;
        _readView = null;
        ShowReaderButtons();
        SetStatus(problem ?? (stoppedByLearner ? _stopReason ?? "Stopped reading." : "Finished reading the page."));
        _stopReason = null;
    }

    private async void ReaderSettings_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        SetStatus("Finding the voices…");
        bool saved;
        try
        {
            saved = await ReaderSettingsWindow.EditAsync(this, _session.Data, PlcAi.Shared);
        }
        catch (Exception ex)
        {
            SetStatus("The voices could not be listed: " + ex.Message + " The Windows voice keeps reading.");
            return;
        }
        if (saved)
        {
            SaveProgress();
            StopReading();
            var (voice, rate) = ReaderSettingsWindow.Chosen(_session.Data);
            ShowVoice();
            SetStatus($"The Reader will use {voice.Name} at {rate:0.##}× speed. Press 🔊 Read aloud on a page.");
        }
        else SetStatus("The Reader's voice and speed are as they were.");
    }

    // ---- My course's links (Learning Core plan 3.10) and the AI (plan 3.8) --------------------------------

    /// <summary>The buttons at the bottom of the path: the course's text and the LMS when set, and a way to set them.</summary>
    private void ShowCourseLinks()
    {
        var links = _session?.Data.Course;
        var named = string.IsNullOrWhiteSpace(links?.Name) ? "your course" : links!.Name!;
        CourseTextButton.Visibility = links?.TextUrl is null ? Visibility.Collapsed : Visibility.Visible;
        CourseLmsButton.Visibility = links?.LmsUrl is null ? Visibility.Collapsed : Visibility.Visible;
        CourseTextButton.ToolTip = $"Opens the website of {named} in your web browser: {links?.TextUrl}";
        CourseLmsButton.ToolTip = $"Opens {named} in the learning management system, in your web browser: {links?.LmsUrl}";
        var any = links is not null && (links.TextUrl is not null || links.LmsUrl is not null);
        CourseLinksButton.Content = "Course Links…";
        System.Windows.Automation.AutomationProperties.SetName(CourseLinksButton, any ? "Change the course links" : "Add the course links");
        CourseLinksButton.ToolTip = any
            ? "Change or clear the links to your course in the LMS and to the course website"
            : "Add links to your course in the LMS (Canvas, Brightspace …) and to the course website, from your instructor (optional)";
    }

    private void CourseLinks_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        if (CourseLinksDialog.Edit(this, _session.Data.Course) is not { } links) { SetStatus("Your course links are as they were."); return; }
        _session.Data.Course = links.IsEmpty ? null : links;
        _session.Data.NotesChanged(DateTimeOffset.Now);
        SaveProgress();
        ShowCourseLinks();
        SetStatus(links.IsEmpty ? "Your course links are cleared."
            : links.TextUrl is null && links.LmsUrl is null ? "Your course's name is kept. Add an address to get a button that opens it."
            : "Your course links are kept: the buttons at the bottom of PlusBook Learning open them.");
    }

    private void CourseText_Click(object sender, RoutedEventArgs e)
    {
        if (_session?.Data.Course?.TextUrl is { } url) WebLinks.Open(this, url, "Your course's website");
        else CourseLinks_Click(sender, e);
    }

    private void CourseLms_Click(object sender, RoutedEventArgs e)
    {
        if (_session?.Data.Course?.LmsUrl is { } url) WebLinks.Open(this, url, "Your course in the LMS");
        else CourseLinks_Click(sender, e);
    }

    private void AiMenu_Opened(object sender, RoutedEventArgs e)
    {
        AskAiItem.IsEnabled = _item is not null;
        AskAiItem.ToolTip = _item is null
            ? "Open an item in PlusBook Learning first: the AI answers questions about the item you are reading"
            : "Opens this item's Ask the AI tab with the cursor in the question box: ask a question about the topic, then keep the answer in My notes or discard it";
    }

    private void AskAi_Click(object sender, RoutedEventArgs e)
    {
        if (_item is null)
        {
            SetStatus("Choose an item in PlusBook Learning first: the AI answers questions about the item you are reading.");
            return;
        }
        ItemTabs.SelectedItem = AiTab;
        FocusAiQuestion();
        SetStatus(PlcAi.Shared.IsReady ? "Pick a study action or type your question on the Ask the AI tab." : "The AI is not set up yet: preview the exact non-PII prompt or press AI settings… on the Ask the AI tab.");
    }

    private void AiSettings_Click(object sender, RoutedEventArgs e) => AiSettingsDone();

    /// <summary>AI settings, then a word on what changed.</summary>
    private void AiSettingsDone()
    {
        var saved = PlcAi.Shared.ShowSettings(DialogOwner);
        ItemAi.Refresh();
        SetStatus(!saved ? "AI settings were not changed."
            : PlcAi.Shared.IsReady ? "The AI is set up. Ask it on any item's Ask the AI tab (AI ▸ Ask the AI about this item, Ctrl+8)."
            : "AI settings were saved, but the AI is not ready yet: it needs a key. AI ▸ AI settings… again to add one.");
    }

    private void AiUsage_Click(object sender, RoutedEventArgs e) => PlcAi.Shared.ShowUsage(this);

    private void TestingGuide_Click(object sender, RoutedEventArgs e) => WebLinks.Open(this, WebLinks.Testing, "The testing guide");

    private void Link_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
    {
        WebLinks.Open(this, e.Uri.AbsoluteUri, "The page");
        e.Handled = true;
    }

    private async void CheckForUpdate_Click(object sender, RoutedEventArgs e) =>
        await global::Learning.Wpf.StoreUpdates.CheckAsync(this, () => { ExerciseWorkspace.CommitPendingEdit(); KeepNoteDraft(); SaveProgress(); return Task.FromResult(true); });

    /// <summary>
    /// Larger text needs room (UX review 2026-11-05): the columns' smallest widths shrink with the scale, and above 120% the help
    /// panel steps aside (F1 brings it back), so Next ▸ and the right of each page stay on the screen.
    /// </summary>
    private void FitToTextSize()
    {
        var s = _vm.TextScale;
        PathColumn.MinWidth = PathPanel.Visibility == Visibility.Visible ? 220 / s : 0;
        PageColumn.MinWidth = Math.Min(600 / s, Math.Max(200, ActualWidth - 40));
        if (s > 1.2 && HelpPanel.Visibility == Visibility.Visible)
        {
            HelpPanel.Visibility = Visibility.Collapsed;
            SetStatus($"Text size {s:P0}. Help is hidden to the right to make room; the light blue Help strip at the right edge, or F1, opens it.");
        }
    }

    /// <summary>Text size (plan 7.7): Ctrl++ and Ctrl+−, 80% to 200%, kept in the learner's own file.</summary>
    private void TextSize_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        var scale = e.Command == TextLarger ? _vm.TextScale + 0.1 : e.Command == TextSmaller ? _vm.TextScale - 0.1 : 1.0;
        var helpWasOpen = HelpPanel.Visibility == Visibility.Visible;
        _vm.SetTextScale(scale);
        // When help has just stepped aside, FitToTextSize has said so; otherwise say the size (UX review 2026-11-23).
        if (!(helpWasOpen && HelpPanel.Visibility != Visibility.Visible))
            SetStatus($"Text size {_vm.TextScale:P0}. Ctrl++ larger, Ctrl+− smaller, Ctrl+0 normal; kept for you on any computer.");
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    /// <summary>False only in the window tests, so closing a test window never stops for the backup question.</summary>
    internal bool OfferBackupOnClose { get; set; } = true;

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_vm is null)
        {
            base.OnClosing(e);
            return;
        }
        ExerciseWorkspace.CommitPendingEdit();
        if (_session is not null)
        {
            if (OfferBackupOnClose && !OfferBackup("Before you close PLC+", leaving: true))
            {
                e.Cancel = true;
                return;
            }
            if (!Lock("", switching: true))
            {
                e.Cancel = true;
                return;
            }
        }
        // The tools close with the program.
        if (!global::Learning.Wpf.ToolShelf.CloseAll())
        {
            e.Cancel = true;
            return;
        }
        base.OnClosing(e);
    }
}
