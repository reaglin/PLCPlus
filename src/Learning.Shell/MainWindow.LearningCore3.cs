using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Learning.Core;
using Learning.Core.Ai;
using Learning.Core.Content;
using Learning.Core.CoursePacks;
using Learning.Core.Integrations;
using Learning.Core.Learners;
using Learning.Core.Notes;
using Learning.Core.Progress;
using Learning.Wpf;
using Learning.Wpf.Controls;
using Learning.Wpf.Instructor;
using Learning.Wpf.Screens;
using Learning.Wpf.Shell;
using Learning.Wpf.Startup;
using Learning.Wpf.Themes;
using Microsoft.Win32;

namespace Learning.Shell;

public partial class MainWindow
{
    public static readonly RoutedUICommand QuickSearch = new("Quick search", nameof(QuickSearch), typeof(MainWindow));
    public static readonly RoutedUICommand ToggleBookmark = new("Bookmark this page", nameof(ToggleBookmark), typeof(MainWindow));
    public static readonly RoutedUICommand ShowShortcuts = new("Keyboard shortcuts", nameof(ShowShortcuts), typeof(MainWindow));

    private PlusBookPlaces _places = null!;
    private PlusBookSettings _coreSettings = null!;
    private PlusBookBranding? _branding;
    private ContentSearchIndex? _searchIndex;
    private ReadingThemeKind _readingTheme = ReadingThemeKind.Light;
    private ReadingComfort _readingComfort = new();
    private AppliedCoursePack? _activeCoursePack;
    private ProtocolLink? _pendingProtocolLink;

    /// <summary>Wires all LearningCore 3.0.0 (Phases E–H) controls, themes, branding, study marks, search, instructor tools, and integrations.</summary>
    private void InitializeLearningCore3()
    {
        _places = new PlusBookPlaces(App.Identity, "PLCPlus", "PLCPLUS_DATA");
        _coreSettings = PlusBookSettings.Load(_places);
        _branding = TryLoadBranding();

        // Phase E.6 + H.1: WCAG AA ReadingThemes + optional white-label branding.json
        SetReadingTheme(ReadingThemes.LoadTheme(null), save: false);
        if (PlusBookBrandingApplier.CreateDisclaimerBanner(_branding) is { } banner)
        {
            BrandingBannerHost.Content = banner;
            BrandingBannerHost.Visibility = Visibility.Visible;
        }

        // Phase E.1 & G.3: enable Study Marks (Confused / Highlight / Bookmark) + embedded Gamify+ widgets on Markdown views
        foreach (var (view, tab) in NotedPages)
        {
            view.EnableNotes(includeStudyMarks: true);
            view.ContentFolder = _package.Folder;
            view.GameSession = () => _session;
            view.GameSave = SaveProgress;
            view.ConfusedRequested += block => MarkStudyAnnotation(view, tab, block, NoteKind.Confused);
            view.HighlightRequested += block => MarkStudyAnnotation(view, tab, block, NoteKind.Highlight);
            view.BookmarkRequested += block => ToggleBookmarkAt(view, tab, block);
        }
        ModuleView.ContentFolder = _package.Folder;
        DashboardView.ContentFolder = _package.Folder;
        // Learning Core 3.6.4+ draws [[illustration: …]] itself: every page view (the Example pages made later, the quizzes) finds
        // the pictures in this package's images folder.
        MarkdownView.DefaultContentFolder = _package.Folder;
        QuizPanel.ContentFolder = _package.Folder;

        // Phase E.3: Structured zero-PII AI Tutor panel + Quiz "Explain this error" jump-in
        ItemAi.Session = () => _session;
        ItemAi.Changed = NotesChanged;
        ItemAi.Status = SetStatus;
        ItemAi.GoTo = GoToNote;
        ItemAi.AiReady = () => PlcAi.Shared.IsReady;
        ItemAi.AiStatus = () => PlcAi.Shared.Status;
        ItemAi.AiSettings = AiSettingsDone;
        ItemAi.AskAi = async (item, question, ct) =>
        {
            var r = await PlcAi.Shared.AskAsync(PlcAi.TutorInstructions("PLC+"), PlcAi.Prompt(item, item.Learn, question), ct);
            return r.Ok ? new TutorReply(r.Text, r.Source, null) : new TutorReply("", "", null, r.Problem);
        };
        ItemAi.AskAiStructured = async (_, req, ct) =>
        {
            var r = await PlcAi.Shared.AskAsync(req.SystemPrompt, req.UserPrompt, ct);
            return r.Ok ? new TutorReply(r.Text, r.Source, req.EstimatedCostUsd) : new TutorReply("", "", null, r.Problem);
        };
        QuizPanel.ExplainErrorRequested += (q, fb) =>
        {
            var ctx = new TutorExerciseContext(
                QuestionId: q.Id,
                PromptSummary: q.Prompt.Replace("**", "", StringComparison.Ordinal),
                LastError: fb);
            ItemAi.PrepareAction(TutorActionKind.ExplainThisError, ctx, expandPreview: true);
            ItemTabs.SelectedItem = AiTab;
            SetStatus("Opened Ask the AI (optional) with a Socratic explanation prompt for this question. Preview the exact non-PII text before sending.");
        };

        // Phase F2.2: Layer 2 CoursePack Class tab links and removal (3.1.2)
        ClassView.OpenUrl = (url, title) => WebPages.Open(url, DialogOwner, title);
        ClassView.NavigateToTarget = targetId =>
        {
            if (_package.FindItem(targetId) is { } it) _vm.Select(it);
            else if (_package.FindModule(targetId) is { } mod) _vm.SelectModule(mod);
        };
        ClassView.RemoveCoursePack = RemoveActiveCoursePack;

        // Phase E.6: '?' opens Keyboard Shortcuts cheat sheet when not typing in a text input
        PreviewKeyDown += (_, e) =>
        {
            _lastInput = DateTime.Now;
            if (e.Key == Key.OemQuestion && Keyboard.Modifiers == ModifierKeys.Shift
                && Keyboard.FocusedElement is not TextBox and not PasswordBox)
            {
                e.Handled = true;
                new ShortcutsDialog(DialogOwner).ShowDialog();
            }
        };
    }

    private static PlusBookBranding? TryLoadBranding()
    {
        foreach (var path in new[]
        {
            Path.Combine(AppContext.BaseDirectory, "branding.json"),
            Path.Combine(LearnerPlaces.DataFolder, "branding.json"),
        })
        {
            if (!File.Exists(path)) continue;
            try
            {
                var branding = JsonSerializer.Deserialize<PlusBookBranding>(File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (branding is not null && branding.Validate().Count == 0) return branding;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                // Ignore invalid or unreadable optional branding.json
            }
        }
        return null;
    }

    /// <summary>Called on SignIn to restore learner theme/comfort, course pack, newer backup check, and pending protocol deep link.</summary>
    private void OnSignInLearningCore3(LearnerFile file)
    {
        _searchIndex = null;
        SetReadingTheme(ReadingThemes.LoadTheme(file.Data), save: false);
        SetReadingComfort(ReadingThemes.LoadComfort(file.Data), save: false);
        RestoreSavedCoursePack(file.Data);
        CheckForNewerBackupCopy(file);
        if (_pendingProtocolLink is { } pending)
        {
            _pendingProtocolLink = null;
            NavigateToProtocolLink(pending);
        }
    }

    /// <summary>Mirrors the learner's encrypted progress file to the optional OneDrive/USB backup folder (rotating .bak1–.bak3).</summary>
    private void MirrorBackupOnSave()
    {
        if (_session is not { } s) return;
        if (s.Data.Preferences.TryGetValue(BackupSync.FolderPreferenceKey, out var folder) && !string.IsNullOrWhiteSpace(folder))
            BackupSync.Mirror(s.Path, folder);
    }

    // ---- Phase E.1: Study Marks (Confused / Highlight / Bookmark) --------------------------------------

    private void MarkStudyAnnotation(MarkdownView view, string tab, int block, NoteKind kind)
    {
        if (_item is not { } item || _session is null) return;
        var sources = view.BlockSources;
        if (block < 0 || block >= sources.Count) return;
        var anchor = NoteAnchor.OnBlock(item.Id, tab, sources[block]);
        var now = DateTimeOffset.Now;
        if (kind == NoteKind.Confused)
        {
            _session.Data.Notes.AddConfused(anchor, null, now);
            SetStatus("Marked paragraph as “I'm confused here”. Find it anytime in My notes or 5-Minute Daily Review.");
        }
        else
        {
            _session.Data.Notes.AddHighlight(anchor, null, now);
            SetStatus("Highlighted paragraph and saved it to My notes.");
        }
        NotesChanged();
    }

    private void ToggleBookmark_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        if (_item is not { } item || _session is null) return;
        var tab = ItemTabs.SelectedItem switch
        {
            var t when t == ExampleTab => NoteTabs.Example,
            var t when t == ExerciseTab => NoteTabs.Exercise,
            var t when t == LabTab => NoteTabs.Laboratory,
            var t when t == ReferenceTab => NoteTabs.Reference,
            var t when t == ReviewTab => ReviewTabName,
            _ => NoteTabs.Learn,
        };
        var (_, added) = _session.Data.Notes.ToggleBookmark(NoteAnchor.OnItem(item.Id, tab), DateTimeOffset.Now, $"{item.Number} {item.Title}");
        NotesChanged();
        SetStatus(added ? $"Bookmarked {item.Number} {item.Title} (Ctrl+D to remove)." : $"Removed bookmark from {item.Number} {item.Title}.");
    }

    private void ToggleBookmarkAt(MarkdownView view, string tab, int? block)
    {
        if (_item is not { } item || _session is null) return;
        var sources = view.BlockSources;
        var anchor = block is int i && i >= 0 && i < sources.Count ? NoteAnchor.OnBlock(item.Id, tab, sources[i]) : NoteAnchor.OnItem(item.Id, tab);
        var (_, added) = _session.Data.Notes.ToggleBookmark(anchor, DateTimeOffset.Now, $"{item.Number} {item.Title}");
        NotesChanged();
        SetStatus(added ? $"Bookmarked {item.Number} {item.Title}." : $"Removed bookmark from {item.Number} {item.Title}.");
    }

    // ---- Phase E.2: Quick Search (Ctrl+K) --------------------------------------------------------------

    private void QuickSearch_Executed(object sender, ExecutedRoutedEventArgs e) => OpenQuickSearch();

    public void OpenQuickSearch()
    {
        if (_session is null) return;
        var tools = ToolShelf.Tools.Select(t => new SearchToolEntry(t.Id, t.Title, t.About));
        _searchIndex ??= ContentSearchIndex.Build(_package, null, tools, _session.Data.Notes);
        var dlg = new SearchPaletteWindow(DialogOwner, _searchIndex);
        if (dlg.ShowDialog() == true && dlg.SelectedHit is { } hit)
            NavigateToSearchHit(hit);
    }

    private void NavigateToSearchHit(SearchHit hit)
    {
        switch (hit.Kind)
        {
            case SearchHitKind.Glossary when hit.Term is { } term && _package.Glossary.Find(term) is { } entry:
                ShowGlossaryPage(entry);
                return;
            case SearchHitKind.Tool:
                _vm.Choose(_vm.Tools);
                SetStatus($"Opened Course Tools ({hit.Title}).");
                return;
            case SearchHitKind.Note when hit.NoteId is { } noteId && _session?.Data.Notes.Find(noteId) is { } note:
                GoToNote(note);
                ItemTabs.SelectedItem = NotesTab;
                ItemNotes.Highlight(note.Id);
                return;
        }

        if (hit.ItemId is { } itemId && _package.FindItem(itemId) is { } item)
        {
            _vm.Select(item);
            ItemTabs.SelectedItem = hit.Tab switch
            {
                NoteTabs.Example => ExampleTab,
                NoteTabs.Exercise => ExerciseTab,
                NoteTabs.Laboratory => LabTab,
                NoteTabs.Reference => ReferenceTab,
                _ => LearnTab,
            };
            var view = hit.Tab switch
            {
                NoteTabs.Laboratory => LabView,
                NoteTabs.Reference => ReferenceView,
                _ => LearnView,
            };
            if (hit.BlockIndex is int idx && idx >= 0 && idx < view.BlockSources.Count)
                view.ShowBlock(idx);
            SetStatus($"Jumped to {hit.Title}.");
        }
        else if (hit.ModuleId is { } modId && _package.FindModule(modId) is { } mod)
        {
            _vm.SelectModule(mod);
        }
    }

    // ---- Phase E.4: 5-Minute Daily Review --------------------------------------------------------------

    private void UpdateDailyReviewBanner()
    {
        if (_session is null) { DailyReviewBanner.Visibility = Visibility.Collapsed; return; }
        var daily = ReviewQueue.BuildDailyQueue(_package, _session.Data, DateTimeOffset.Now, maxCards: 10);
        if (daily.TotalCount > 0)
        {
            DailyReviewText.Text = $"5-Minute Daily Review: {daily.TotalCount} item{(daily.TotalCount == 1 ? "" : "s")} ready " +
                                   $"({daily.DueFlashcards} flashcards · {daily.ConfusedMarks} confused · {daily.NeedsReviewOutcomes} outcomes · {daily.MissedQuestions} missed questions).";
            DailyReviewBanner.Visibility = Visibility.Visible;
        }
        else
        {
            DailyReviewBanner.Visibility = Visibility.Collapsed;
        }
    }

    private void DailyReview_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        _session.Data.ReviewSchedule ??= new ReviewSchedule();
        var summary = ReviewQueue.BuildDailyQueue(_package, _session.Data, DateTimeOffset.Now, maxCards: 10);
        var dlg = new DailyReviewDialog(DialogOwner, summary, _session.Data.ReviewSchedule, SaveProgress,
            openItem: id => { if (_package.FindItem(id) is { } it) _vm.Select(it); });
        dlg.ShowDialog();
        if (DashboardPage.Visibility == Visibility.Visible) UpdateDailyReviewBanner();
    }

    // ---- Phase E.5 & H.3: Study Guide + Portfolio & Certificate Exports --------------------------------

    private void ExportStudyGuide_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        var dlg = new StudyGuideDialog(DialogOwner, _package, _session.Data);
        dlg.ShowDialog();
        if (!string.IsNullOrWhiteSpace(dlg.LastExportedPath))
            SetStatus($"Exported study guide to {Path.GetFileName(dlg.LastExportedPath)}.");
    }

    private void ExportPortfolio_Click(object sender, RoutedEventArgs e)
    {
        if (_session is null) return;
        var dlg = new PortfolioDialog(DialogOwner, _package, _session.Data, _places, branding: _branding);
        dlg.ShowDialog();
        if (!string.IsNullOrWhiteSpace(dlg.LastExportedPath))
            SetStatus($"Saved to {dlg.LastExportedPath}.");
    }

    // ---- Phase E.6: Reading Themes, Comfort, Shortcuts & Backup Sync -----------------------------------

    private void ThemeLight_Click(object sender, RoutedEventArgs e) => SetReadingTheme(ReadingThemeKind.Light);
    private void ThemeSepia_Click(object sender, RoutedEventArgs e) => SetReadingTheme(ReadingThemeKind.WarmSepia);
    private void ThemeDark_Click(object sender, RoutedEventArgs e) => SetReadingTheme(ReadingThemeKind.Dark);
    private void ThemeHighContrast_Click(object sender, RoutedEventArgs e) => SetReadingTheme(ReadingThemeKind.HighContrast);

    private static readonly string[] ThemeOverrideKeys =
    [
        "PageBrush", "PanelBrush", "InkBrush", "MutedTextBrush", "LineBrush",
        "AccentBrush", "PowerOnBrush", "HelpPanelBrush", "HelpBarBrush",
        "MenuBarBrush", "FilesBrush", "LearningBrush",
    ];

    private void SetReadingTheme(ReadingThemeKind theme, bool save = true)
    {
        _readingTheme = theme;
        if (theme == ReadingThemeKind.Light)
        {
            // Preserve App.xaml's signature PlusBook Light palette (lavender path, green learning, blue help, copper accent).
            foreach (var key in ThemeOverrideKeys) Resources.Remove(key);
            var wash = new SolidColorBrush(ReadingThemes.GetPalette(ReadingThemeKind.Light).HighlightWash);
            wash.Freeze();
            Resources["HighlightWashBrush"] = wash;
            SetResourceReference(BackgroundProperty, "PageBrush");
            SetResourceReference(ForegroundProperty, "InkBrush");
            PlusBookBrandingApplier.ApplyAccent(this, _branding);
        }
        else
        {
            ReadingThemes.Apply(this, theme);
        }
        ThemeLightItem.IsChecked = theme == ReadingThemeKind.Light;
        ThemeSepiaItem.IsChecked = theme == ReadingThemeKind.WarmSepia;
        ThemeDarkItem.IsChecked = theme == ReadingThemeKind.Dark;
        ThemeHighContrastItem.IsChecked = theme == ReadingThemeKind.HighContrast;
        if (save && _session is { } s)
        {
            ReadingThemes.SaveTheme(s.Data, theme);
            SaveProgress();
            SetStatus($"Reading theme set to {ReadingThemes.GetPalette(theme).DisplayName}.");
        }
    }

    private void MeasureComfort_Click(object sender, RoutedEventArgs e) =>
        SetReadingComfort(new ReadingComfort(MeasureMenuItem.IsChecked ? 70 : null, _readingComfort.DyslexiaFriendlySpacing));

    private void DyslexiaComfort_Click(object sender, RoutedEventArgs e) =>
        SetReadingComfort(new ReadingComfort(_readingComfort.MaxLineWidthCh, DyslexiaMenuItem.IsChecked));

    private void SetReadingComfort(ReadingComfort comfort, bool save = true)
    {
        _readingComfort = comfort;
        foreach (var v in new[] { LearnView, LabView, ReviewView, ReferenceView, ModuleView, DashboardView })
            v.ApplyReadingComfort(comfort.MaxLineWidthCh, comfort.DyslexiaFriendlySpacing);
        MeasureMenuItem.IsChecked = comfort.MaxLineWidthCh is not null;
        DyslexiaMenuItem.IsChecked = comfort.DyslexiaFriendlySpacing;
        if (save && _session is { } s)
        {
            ReadingThemes.SaveComfort(s.Data, comfort);
            SaveProgress();
        }
    }

    private void ShowShortcuts_Executed(object sender, ExecutedRoutedEventArgs e) => new ShortcutsDialog(DialogOwner).ShowDialog();

    private void ConfigureBackupSync_Click(object sender, RoutedEventArgs e)
    {
        if (_session is not { } s) return;
        var current = s.Data.Preferences.GetValueOrDefault(BackupSync.FolderPreferenceKey) ?? "";
        if (current.Length > 0 && !ChoiceWindow.Ask(DialogOwner, "PLC+ — Automatic backups",
                $"Automatic backups go to {current}.", "Choose another folder for them, or stop automatic backups. Stopping keeps the copies already in that folder.",
                "Choose another folder…", "Pick a different folder for the automatic copies",
                "Stop automatic backups", "No more automatic copies; your progress file and Learner ▸ Back up my progress… are unchanged"))
        {
            s.Data.Preferences.Remove(BackupSync.FolderPreferenceKey);
            SaveProgress();
            SetStatus($"Automatic backups are stopped. The copies already in {current} are still there.");
            return;
        }
        var dlg = new OpenFolderDialog
        {
            Title = "PLC+ — Choose optional auto-sync backup folder (e.g., OneDrive or USB)",
            InitialDirectory = Directory.Exists(current) ? current : "",
        };
        if (dlg.ShowDialog(DialogOwner) != true || string.IsNullOrWhiteSpace(dlg.FolderName)) return;
        s.Data.Preferences[BackupSync.FolderPreferenceKey] = dlg.FolderName;
        SaveProgress();
        var res = BackupSync.Mirror(s.Path, dlg.FolderName);
        SetStatus(res.Succeeded
            ? $"Auto-sync backup folder set to {dlg.FolderName} (keeps rotating .bak1–.bak3 snapshots)."
            : res.Message);
    }

    private void CheckForNewerBackupCopy(LearnerFile file)
    {
        if (!file.Data.Preferences.TryGetValue(BackupSync.FolderPreferenceKey, out var folder) || string.IsNullOrWhiteSpace(folder))
            return;
        if (BackupSync.FindNewerCopy(file.Path, folder) is not { } newer) return;
        var answer = MessageBox.Show(this,
            $"A newer copy of your progress file was found in your backup folder:\n\n" +
            $"Backup copy: saved on {newer.Header.SavedOn} at {newer.BackupSaved.LocalDateTime:g}\n" +
            $"This computer: saved at {newer.PrimarySaved.LocalDateTime:g}\n\n" +
            "Combine the newer copy into this computer now? Nothing is lost — progress and notes from both are merged.",
            "PLC+ — Newer backup copy found", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        if (file.MergeFrom(newer.Header, newer.Path, DateTimeOffset.Now))
        {
            _vm.Refresh();
            SetStatus($"Merged newer progress from {Path.GetFileName(newer.Path)}.");
        }
    }

    // ---- Phase F & G: Instructor Suite, Course Packs, Gamify+ Export & Protocol Activation --------------

    private void InstructorDashboard_Click(object sender, RoutedEventArgs e) =>
        new InstructorDashboardWindow(DialogOwner, App.Identity.ReportPrefix).ShowDialog();

    private void CoursePackBuilder_Click(object sender, RoutedEventArgs e) =>
        new CoursePackBuilderWindow(DialogOwner, _package).ShowDialog();

    private void SyllabusExport_Click(object sender, RoutedEventArgs e) =>
        new SyllabusExportDialog(DialogOwner, _package, App.Identity.BookCode).ShowDialog();

    private void ExportGamifyDeck_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Title = "PLC+ — Export review deck for Gamify+",
            Filter = "Gamify+ deck JSON (*.json)|*.json",
            FileName = "plc-gamify-deck.json",
        };
        if (dlg.ShowDialog(DialogOwner) != true) return;
        try
        {
            var deck = GamifyExporter.Export(_package, moduleId: _module?.Id);
            File.WriteAllText(dlg.FileName, deck.ToJson(), new UTF8Encoding(false));
            SetStatus($"Exported Gamify+ deck ({deck.Cards.Count} cards, {deck.Questions.Count} questions) to {Path.GetFileName(dlg.FileName)}.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetStatus("Could not export Gamify+ deck: " + ex.Message);
        }
    }

    private void LabAdmin_Click(object sender, RoutedEventArgs e) =>
        new LabAdminDialog(DialogOwner, _places, _coreSettings).ShowDialog();

    private void LoadCoursePack_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = "PLC+ — Load a course pack",
            Filter = "PlusBook Course Pack (*.coursepack)|*.coursepack|JSON (*.json)|*.json|All files (*.*)|*.*",
        };
        if (dlg.ShowDialog(DialogOwner) != true) return;
        var res = CoursePackFetcher.LoadFromFile(dlg.FileName);
        if (!res.Succeeded || res.Pack is null) { SetStatus(res.Message); return; }
        ApplyCoursePack(res.Pack, res.CachedPath);
    }

    private void RestoreSavedCoursePack(LearnerData data)
    {
        _activeCoursePack = null;
        ClassTab.Visibility = Visibility.Collapsed;
        if (!data.Preferences.TryGetValue(CoursePackOverlay.ActivePackPreferenceKey, out var path) || string.IsNullOrWhiteSpace(path))
            return;
        var res = CoursePackFetcher.LoadFromFile(path);
        if (res.Succeeded && res.Pack is not null)
            ApplyCoursePack(res.Pack, res.CachedPath);
    }

    public void ApplyCoursePack(CoursePack pack, string? sourcePath = null)
    {
        if (_activeCoursePack is not null)
            CoursePackOverlay.Remove(_package, _activeCoursePack);
        _activeCoursePack = CoursePackOverlay.Apply(_package, pack, DateTimeOffset.Now, _session?.Data);
        ClassTab.Visibility = Visibility.Visible;
        ClassView.Show(_activeCoursePack, _item);
        if (_session is { } s)
        {
            if (!string.IsNullOrWhiteSpace(sourcePath))
                s.Data.Preferences[CoursePackOverlay.ActivePackPreferenceKey] = sourcePath;
            SaveProgress();
            _vm.Refresh();
        }
        SetStatus($"Loaded course pack “{pack.Title}”. The Class tab is now available.");
    }

    /// <summary>Removes the active course pack after confirmation, restoring defaults and hiding the Class tab (3.1.2).</summary>
    public void RemoveActiveCoursePack()
    {
        if (_activeCoursePack is null) return;
        var title = string.IsNullOrWhiteSpace(_activeCoursePack.Pack.Title) ? _activeCoursePack.Pack.Course : _activeCoursePack.Pack.Title;
        var confirm = MessageBox.Show(DialogOwner,
            $"Remove the course pack “{title}” from your profile?\n\nThe Class tab will be hidden. Your progress and notes are kept, and you can load the pack again later.",
            "PLC+ — Remove course pack",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm != MessageBoxResult.Yes) return;
        CoursePackOverlay.Remove(_package, _activeCoursePack, _session?.Data);
        _activeCoursePack = null;
        ClassView.Show(null, _item);
        if (ItemTabs.SelectedItem == ClassTab) ItemTabs.SelectedItem = LearnTab;
        ClassTab.Visibility = Visibility.Collapsed;
        if (_session is not null)
        {
            SaveProgress();
            _vm.Refresh();
        }
        SetStatus($"Removed course pack “{title}”.");
    }

    /// <summary>Handles a plusbook-plc:// deep link from CourseBuilder+ or an LMS (Phase G.1).</summary>
    public void NavigateToProtocolLink(ProtocolLink link)
    {
        ArgumentNullException.ThrowIfNull(link);
        if (_session is null)
        {
            _pendingProtocolLink = link;
            return;
        }
        switch (link.TargetKind)
        {
            case ProtocolTargetKind.Dashboard:
                _vm.ShowDashboardCommand.Execute(null);
                break;
            case ProtocolTargetKind.Glossary:
                if (_package.Glossary.Find(link.TargetId) is { } entry) ShowGlossaryPage(entry);
                else _vm.ShowGlossaryCommand.Execute(null);
                break;
            case ProtocolTargetKind.Tool:
                _vm.Choose(_vm.Tools);
                break;
            case ProtocolTargetKind.Module:
                var mod = _package.FindModule(link.TargetId)
                          ?? (ProtocolActivation.TryParseModuleNumber(link.TargetId) is int n ? _package.Modules.FirstOrDefault(m => m.Number == n) : null);
                if (mod is not null) _vm.SelectModule(mod);
                break;
            case ProtocolTargetKind.Item:
                if (_package.FindItem(link.TargetId) is { } item)
                {
                    _vm.Select(item);
                    if (!string.IsNullOrWhiteSpace(link.Tab))
                    {
                        ItemTabs.SelectedItem = link.Tab.ToLowerInvariant() switch
                        {
                            "example" => ExampleTab,
                            "exercise" => ExerciseTab,
                            "laboratory" or "lab" => LabTab,
                            "review" => ReviewTab,
                            "reference" => ReferenceTab,
                            "notes" => NotesTab,
                            "ai" => AiTab,
                            "print" => PrintTab,
                            "feedback" => FeedbackTab,
                            "class" when ClassTab.Visibility == Visibility.Visible => ClassTab,
                            _ => LearnTab,
                        };
                    }
                }
                break;
        }
    }

    /// <summary>Focuses the question input box inside AiTutorPanel.</summary>
    private void FocusAiQuestion()
    {
        static TextBox? FindBox(DependencyObject root)
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is TextBox tb && !tb.IsReadOnly) return tb;
                if (FindBox(child) is { } hit) return hit;
            }
            return null;
        }
        FindBox(ItemAi)?.Focus();
    }
}
