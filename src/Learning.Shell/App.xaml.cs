using System.IO;
using System.Windows;
using Plc.Engine;

namespace Learning.Shell;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // The shared Learning Core names the program in what it says to a person (plan 13.1); its window parts (Learning.Wpf: Check
        // for a new version, Send feedback, the Tools, the Print tab, ScreenFit) need its page on softwareplus.ai and its Store ID.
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

        // W.14: every window fits the screen it is on, PLC+'s own and the Learning Core's dialogs alike.
        global::Learning.Wpf.ScreenFit.Register();
        new MainWindow().Show();
    }

    /// <summary>The program's name, site folder, Store ID and Tools for the shared packages; once, and safe to call again (the tests).</summary>
    internal static void Configure()
    {
        global::Learning.Core.LearningApp.Name = "PLC+";
        global::Learning.Wpf.LearningProgram.SiteFolder = "plcplus";
        global::Learning.Wpf.LearningProgram.StoreId = StoreUpdates.StoreId;
        global::Learning.Wpf.LearningProgram.KeptOnUpdate = "your progress and your programs";
        // The free Tools (D8): all in ONE Register call, since Register clears the shelf each time.
        if (global::Learning.Wpf.ToolShelf.Tools.Count == 0) global::Learning.Wpf.ToolShelf.Register(Tools.PlcTools.All());
    }
}
