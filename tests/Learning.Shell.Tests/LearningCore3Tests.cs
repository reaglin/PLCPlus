using System.IO;
using System.Windows;
using System.Windows.Controls;
using Learning.Core.Content;
using Learning.Core.Learners;
using Learning.Shell.Tools;
using Learning.Shell.ViewModels;
using Learning.Testing;
using Learning.Wpf;
using Learning.Wpf.Startup;

namespace Learning.Shell.Tests;

/// <summary>
/// PLC+ 3.0.0 release-readiness checks on Learning Core 3.1.2: strict content gate, deep-link protocol,
/// Feedback tab URL, zero foreign-book strings, and unique access keys on every screen and tool.
/// </summary>
public sealed class LearningCore3Tests
{
    private static readonly string Data = Path.Combine(Path.GetTempPath(), "PLCPlus-lc3-tests", Guid.NewGuid().ToString("N")[..8]);

    static LearningCore3Tests() => Environment.SetEnvironmentVariable("PLCPLUS_DATA", Data);

    private static string Repo([System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "..", ".."));

    [Fact]
    public void The_content_package_passes_the_strict_release_gate_with_zero_problems()
    {
        var package = ContentPackage.Load(PlcContent.DefaultFolder);
        var findings = new ContentValidator().Validate(package, ContentValidationOptions.Strict);
        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void The_package_declares_the_books_deep_link_protocol()
    {
        var manifest = File.ReadAllText(Path.Combine(Repo(), "packaging", "AppxManifest.xml"));
        Assert.Equal("plusbook-plc", ProtocolActivation.SchemeFor(App.Identity.BookCode));
        Assert.Contains("<uap:Protocol Name=\"plusbook-plc\">", manifest, StringComparison.Ordinal);
        var link = ProtocolActivation.Parse("plusbook-plc://item/plc.m5.seal-in?tab=exercise", App.Identity.BookCode);
        Assert.NotNull(link);
        Assert.Equal("plc.m5.seal-in", link!.TargetId);
        Assert.Equal("exercise", link.Tab);
    }

    [Fact]
    public void No_other_books_words_are_left_in_the_source()
    {
        var findings = PlusBookUiAudit.AuditSourceDirectory(Path.Combine(Repo(), "src", "Learning.Shell"), App.Identity);
        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
    }

    [Fact]
    public void The_Feedback_tab_names_the_page_and_the_book()
    {
        WpfHost.Run(() =>
        {
            App.Configure();
            var url = FeedbackPanel.PageUrl("5.2");
            Assert.StartsWith("https://softwareplus.ai/feedback/?", url, StringComparison.Ordinal);
            Assert.Contains("program=plcplus", url, StringComparison.Ordinal);
            Assert.Contains("module=5.2", url, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Every_access_key_is_unique_on_each_screen()
    {
        WpfHost.Run(() =>
        {
            App.Configure();
            var findings = new List<string>();
            var store = new LearnerStore(LearnerPlaces.DefaultLearnersFolder, LearnerPlaces.Options);
            Directory.CreateDirectory(store.Folder);
            var (file, _) = store.Create("Keys " + Guid.NewGuid().ToString("N")[..6], null, "8642", DateTimeOffset.Now);
            var window = new MainWindow
            {
                Width = 1450,
                Height = 1000,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = -32000,
                Top = -32000,
                ShowInTaskbar = false,
                ShowActivated = false,
                OfferBackupOnClose = false,
            };
            window.Show();
            try
            {
                WpfHost.Pump();
                Note("start screen", PlusBookUiAudit.AuditAccessKeys(window));
                window.SignIn(file);
                var vm = (ShellViewModel)window.DataContext;
                var item = vm.Package.AllItems.First(i => i.Number == "5.2");
                vm.Select(item);
                WpfHost.Pump();
                foreach (var tab in window.ItemTabs.Items.OfType<TabItem>().Where(t => t.Visibility == Visibility.Visible && t.IsEnabled))
                {
                    window.ItemTabs.SelectedItem = tab;
                    WpfHost.Pump();
                    Note($"{item.Id}, {tab.Header}", PlusBookUiAudit.AuditAccessKeys(window));
                }
            }
            finally { window.Close(); }

            Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));

            void Note(string where, IReadOnlyList<UiAuditFinding> found) =>
                findings.AddRange(found.Select(f => $"{where}: {f}"));
        });
    }
}
