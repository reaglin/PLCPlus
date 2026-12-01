using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Learning.Core.Learners;
using Learning.Shell.ViewModels;

namespace Learning.Shell.Tests;

/// <summary>
/// The Store's screenshots for 2.0.0 (docs/release/STORE-SUBMISSION.md §8), drawn from the real window by its own rendering
/// (Partner Center wants at least 1366 × 768). With PLCPLUS_SHOTS=folder they are saved as store-NN-name.png; without it the steps
/// still run, so they stay working, and nothing is saved.
/// </summary>
public sealed class StoreShotsTests
{
    private static readonly string Data = Path.Combine(Path.GetTempPath(), "PLCPlus-window-tests", Guid.NewGuid().ToString("N")[..8]);

    static StoreShotsTests() => Environment.SetEnvironmentVariable("PLCPLUS_DATA", Data);

    [Fact]
    public void The_store_screenshots()
    {
        var folder = Environment.GetEnvironmentVariable("PLCPLUS_SHOTS");
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
        WpfHost.Run(() =>
        {
            // A plain learner name in the pictures: a folder of its own, so the name is free each run.
            var store = new LearnerStore(Path.Combine(Data, "store-shots-" + Guid.NewGuid().ToString("N")[..6]), LearnerPlaces.Options);
            Directory.CreateDirectory(store.Folder);
            var (file, _) = store.Create("Maria Gomez", null, "8642", DateTimeOffset.Now);
            var window = new MainWindow
            {
                WindowStartupLocation = WindowStartupLocation.Manual, Left = -32000, Top = -32000, Width = 1440, Height = 900,
                ShowInTaskbar = false, ShowActivated = false, OfferBackupOnClose = false,
            };
            window.Show();
            try
            {
                window.SignIn(file);
                WpfHost.Pump();
                var vm = (ShellViewModel)window.DataContext;

                void Shot(string name, int runMs = 0)
                {
                    var until = DateTime.Now.AddMilliseconds(runMs);
                    do WpfHost.Pump(); while (DateTime.Now < until);
                    var root = (FrameworkElement)window.Content;
                    root.UpdateLayout();
                    int w = (int)root.ActualWidth, h = (int)root.ActualHeight;
                    Assert.True(w >= 1366 && h >= 768, $"{name}: {w} × {h}");
                    if (string.IsNullOrEmpty(folder)) return;
                    var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
                    var bg = new DrawingVisual();
                    using (var dc = bg.RenderOpen()) dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, w, h));
                    bmp.Render(bg);
                    bmp.Render(root);
                    var enc = new PngBitmapEncoder();
                    enc.Frames.Add(BitmapFrame.Create(bmp));
                    using var f = File.Create(Path.Combine(folder, name + ".png"));
                    enc.Save(f);
                }

                void Item(string number, TabItem tab)
                {
                    vm.Select(vm.Package.AllItems.First(i => i.Number == number));
                    WpfHost.Pump();
                    window.ItemTabs.SelectedItem = tab;
                    WpfHost.Pump();
                }

                // 1. an Example running: a transfer arm's step logic, the ladder live beside the machine
                Item("8.1", window.ExampleTab);
                Shot("store-01-example-8-1", 1500);
                // 2. new in 2.0: PID on a water bath, with its trend
                Item("9.5", window.ExampleTab);
                Shot("store-02-pid-9-5", 6000);
                // 3. new in 2.0: Structured Text, with each line's values
                Item("10.1", window.ExampleTab);
                Shot("store-03-structured-text-10-1", 800);
                // 4. an Exercise: the ladder editor and the garage door it controls
                Item("5.3", window.ExerciseTab);
                Shot("store-04-exercise-5-3");
                // 5. new in 2.0: the drive (VFD) exercise
                Item("12.4", window.ExerciseTab);
                Shot("store-05-drive-12-4", 2000);
                // 6. a Learn page
                Item("5.2", window.LearnTab);
                Shot("store-06-learn-5-2");
                // 7. a module's page: what you will be able to do, and the courses these outcomes meet
                vm.SelectModule(vm.Package.Modules.Single(m => m.Number == 6));
                Shot("store-07-module-6-courses");
                // 8. the Print tab: the whole module as text
                Item("6.1", window.PrintTab);
                Shot("store-08-print-6");
                // 9. the free Tools
                vm.Choose(vm.Tools);
                WpfHost.Pump();
                Assert.True(window.ToolsPage.IsVisible);
                Shot("store-09-tools");
                // 10. My progress
                vm.Choose(vm.Dashboard);
                Shot("store-10-my-progress");
            }
            finally { window.Close(); }
        });
    }
}
