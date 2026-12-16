using System.Windows;
using System.Windows.Media.Imaging;

namespace Learning.Shell.Tests;

/// <summary>W.15: the splash screen shown while the book loads; from 3.5.0 Neon's painting (Ron, 2026-12-16).</summary>
public class SplashTests
{
    [Fact]
    public void The_splash_picture_is_built_into_the_program_and_loads_as_an_image()
    {
        WpfHost.Run(() =>
        {
            // the same resource WPF's SplashScreen reads (the assembly's .g.resources); the test never shows it
            var info = Application.GetResourceStream(new Uri($"pack://application:,,,/PLCPlus;component/{App.Identity.SplashResource}"));
            Assert.NotNull(info);
            using var stream = info.Stream;
            var frame = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            Assert.Equal(960, frame.PixelWidth);
            Assert.Equal(540, frame.PixelHeight);
            Assert.True(stream.Length < 1_000_000, $"the splash is {stream.Length} bytes; it should stay under about 1 MB (it shows within 3 s)");
        });
    }

    [Fact]
    public void Closing_the_splash_when_none_is_shown_does_nothing()
    {
        // the test host never shows one; every close path (the window drawn, an error) may run
        global::Learning.Wpf.Splash.Close();
        global::Learning.Wpf.Splash.Close();
    }
}
