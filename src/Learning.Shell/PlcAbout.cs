using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Learning.Wpf.Screens;

namespace Learning.Shell;

/// <summary>Creates PLC+'s Help ▸ About dialog via the shared <see cref="PlusBookAboutWindow"/> (LearningCore 2.0.0).</summary>
internal static class PlcAbout
{
    private const string Description =
        "Learn PLC programming at home, from electrical basics to advanced ladder logic, with simulated machines in place of real hardware. " +
        "Everything works offline, and your progress stays on this computer until you choose to hand in a report.";

    private const string Tagline = "Simulations that prepare students for the PLC lab.";

    public static PlusBookAboutWindow Create(Window? owner = null)
    {
        ImageSource? photo = null;
        try
        {
            photo = new BitmapImage(new Uri("pack://application:,,,/Images/dr-ron-eaglin.jpg", UriKind.Absolute));
        }
        catch (Exception ex) when (ex is System.IO.IOException or UriFormatException or NotSupportedException)
        {
            // Headless unit test without pack URI registration falls back cleanly to text-only About.
        }
        return new PlusBookAboutWindow(owner, App.Identity, Description, Tagline, photo);
    }
}
