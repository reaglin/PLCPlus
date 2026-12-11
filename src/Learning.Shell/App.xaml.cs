using System.IO;
using System.Windows;
using Learning.Core;
using Plc.Engine;

namespace Learning.Shell;

public partial class App : Application
{
    /// <summary>Single source of truth for PLC+'s identity (LearningCore 1.42.0, plan B.2).</summary>
    internal static readonly PlusBookIdentity Identity = new()
    {
        BookCode = "plc",
        Name = "PLC+",
        SiteFolder = "plcplus",
        StoreId = StoreUpdates.StoreId,
        ReportPrefix = "PLC1",
        ProgressExtension = ".plcprogress",
        KeptOnUpdate = "your progress and your programs",
        AccentColor = "#14324A",
        SplashResource = "Images/splash.png",
        VoiceSample = "A seal-in keeps the motor running after the Start button is released.",
        AuthorName = "Dr. Ron Eaglin",
    };

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure single-source identity and Tools for the shared LearningCore / Learning.Wpf packages.
        Configure();

        // PLCPlus.exe --export-ladders <folder>: every program in the content package drawn as a PNG, with the same
        // drawing as the window. The instructors' review pages on softwareplus.ai show them (tools/make-review-site.py).
        if (e.Args.Length == 2 && e.Args[0] == "--export-ladders")
        {
            var code = 0;
            try
            {
                Directory.CreateDirectory(e.Args[1]);
                foreach (var file in Directory.GetFiles(Path.Combine(PlcContent.DefaultFolder, "programs"), "*.json"))
                {
                    var project = ProjectJson.Deserialize(File.ReadAllText(file));
                    LadderPrinter.SavePng(project, project.Name, Path.Combine(e.Args[1], Path.GetFileNameWithoutExtension(file) + ".png"));
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                Console.Error.WriteLine(ex.Message);
                code = 1;
            }
            Shutdown(code);
            return;
        }

        // Phase G.1: handle plusbook-plc:// deep links and forward to an already running instance.
        var pendingLink = global::Learning.Wpf.Startup.ProtocolActivation.FromCommandLineArgs(e.Args, Identity.BookCode);
        if (pendingLink is not null)
        {
            var rawUri = global::Learning.Wpf.Startup.ProtocolActivation.Format(pendingLink.BookCode, pendingLink.TargetKind, pendingLink.TargetId, pendingLink.Tab);
            if (global::Learning.Wpf.StartupGuard.TryForwardActivation(Identity, rawUri))
            {
                Shutdown(0);
                return;
            }
        }

        // W.15 / W.17: prevent double-click second instances during startup and show the native splash immediately.
        global::Learning.Wpf.Splash.Log("App.OnStartup");
        if (global::Learning.Wpf.StartupGuard.AnotherCopyIsLoading(Identity))
        {
            Shutdown(0);
            return;
        }
        global::Learning.Wpf.Splash.Show(Identity, typeof(App).Assembly);

        // W.14: every window fits the screen it is on, PLC+'s own and the Learning Core's dialogs alike.
        global::Learning.Wpf.ScreenFit.Register();
        var window = new MainWindow();
        if (pendingLink is not null) window.NavigateToProtocolLink(pendingLink);
        global::Learning.Wpf.StartupGuard.StartActivationListener(Identity, uri =>
        {
            if (global::Learning.Wpf.Startup.ProtocolActivation.Parse(uri, Identity.BookCode) is { } link)
                window.Dispatcher.BeginInvoke(() =>
                {
                    if (window.WindowState == WindowState.Minimized) window.WindowState = WindowState.Normal;
                    window.Activate();
                    window.NavigateToProtocolLink(link);
                });
        });
        window.Closed += (_, _) => global::Learning.Wpf.StartupGuard.StopActivationListener();
        window.Show();
    }

    /// <summary>The program's identity and Tools for the shared packages; once, and safe to call again (the tests).</summary>
    internal static void Configure()
    {
        global::Learning.Wpf.LearningProgram.Configure(Identity);
        // The free Tools (D8): all in ONE Register call, since Register clears the shelf each time.
        if (global::Learning.Wpf.ToolShelf.Tools.Count == 0) global::Learning.Wpf.ToolShelf.Register(Tools.PlcTools.All());
    }
}
