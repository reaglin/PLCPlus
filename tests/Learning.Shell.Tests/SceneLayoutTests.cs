using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Plc.Scenes;

namespace Learning.Shell.Tests;

/// <summary>
/// Verifies every scene in the PLC+ course package renders all buttons, switches, and HMI indicators
/// without clipping text horizontally or vertically, and without overlapping neighboring buttons.
/// </summary>
public sealed class SceneLayoutTests
{
    private static string ScenesFolder =>
        Path.Combine(AppContext.BaseDirectory, "content", "plcplus-foundations", "scenes");

    [Fact]
    public void Every_scene_button_and_toggle_fits_its_text_without_clipping_or_overlap()
    {
        WpfHost.Run(() =>
        {
            var files = Directory.GetFiles(ScenesFolder, "*.json").OrderBy(f => f, StringComparer.Ordinal).ToList();
            Assert.NotEmpty(files);

            var canvas = new Canvas();
            var states = new ItemsControl();
            var host = new Window
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = -32000,
                Top = -32000,
                Width = 900,
                Height = 600,
                ShowInTaskbar = false,
                ShowActivated = false,
                Content = new StackPanel { Children = { canvas, states } },
            };
            host.Show();
            try
            {
                var view = new SceneView(canvas, states);
                var failures = new List<string>();
                var dpi = VisualTreeHelper.GetDpi(canvas).PixelsPerDip;

                foreach (var file in files)
                {
                    var name = Path.GetFileName(file);
                    var scene = Scene.Load(File.ReadAllText(file));
                    view.Show(scene);
                    host.UpdateLayout();

                    // Verify both OFF and ON states for every operator input, and every HMI state.
                    var operators = scene.Components.OfType<IOperatorInput>().ToList();
                    foreach (var active in new[] { false, true })
                    {
                        foreach (var op in operators) op.Operate(active);
                        view.Update();
                        host.UpdateLayout();
                        CheckCanvasButtons(name, scene, canvas, dpi, active ? "ON" : "OFF", failures);
                    }

                    foreach (var hmi in scene.Components.OfType<HmiIndicator>())
                    {
                        foreach (var st in hmi.States)
                        {
                            hmi.WriteOutput(hmi.Tag, Plc.Engine.PlcValue.FromInt(st.Value));
                            view.Update();
                            host.UpdateLayout();
                            CheckHmi(name, hmi, st.Text, canvas, failures);
                        }
                    }
                }

                Assert.True(failures.Count == 0, "Scene text clipping / overlap issues:\n" + string.Join("\n", failures));
            }
            finally
            {
                host.Close();
            }
        });
    }

    [Fact]
    public void Press_guard_hand_buttons_fit_on_a_single_unclipped_line()
    {
        WpfHost.Run(() =>
        {
            var scene = Scene.Load(File.ReadAllText(Path.Combine(ScenesFolder, "press-guard.json")));
            var canvas = new Canvas();
            var host = new Window
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = -32000,
                Top = -32000,
                Width = 700,
                Height = 500,
                ShowInTaskbar = false,
                ShowActivated = false,
                Content = canvas,
            };
            host.Show();
            try
            {
                var view = new SceneView(canvas, new ItemsControl());
                view.Show(scene);
                host.UpdateLayout();

                var rightBtn = canvas.Children.OfType<Button>()
                    .Single(b => b.Content is TextBlock tb && tb.Text == "Right hand");
                var tb = Assert.IsType<TextBlock>(rightBtn.Content);
                var innerW = rightBtn.ActualWidth - rightBtn.Padding.Left - rightBtn.Padding.Right - rightBtn.BorderThickness.Left - rightBtn.BorderThickness.Right;
                var ft = new FormattedText(
                    tb.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    new Typeface(rightBtn.FontFamily, rightBtn.FontStyle, rightBtn.FontWeight, rightBtn.FontStretch),
                    rightBtn.FontSize, Brushes.Black, VisualTreeHelper.GetDpi(canvas).PixelsPerDip);

                Assert.True(ft.WidthIncludingTrailingWhitespace <= innerW,
                    $"Expected 'Right hand' ({ft.WidthIncludingTrailingWhitespace:0.0}px) to fit in single line within inner width {innerW:0.0}px (button width {rightBtn.ActualWidth:0.0}px).");
                Assert.True(tb.ActualHeight <= 24, $"Expected single line, got ActualHeight={tb.ActualHeight:0.0}px.");
            }
            finally
            {
                host.Close();
            }
        });
    }

    private static void CheckCanvasButtons(string sceneFile, Scene scene, Canvas canvas, double dpi, string stateTag, List<string> failures)
    {
        var rects = new List<(string Label, Rect Bounds)>();
        foreach (var btn in canvas.Children.OfType<ButtonBase>())
        {
            if (btn is CheckBox) continue;
            var left = Canvas.GetLeft(btn);
            var top = Canvas.GetTop(btn);
            var rect = new Rect(left, top, btn.ActualWidth, btn.ActualHeight);
            var label = btn.Content is TextBlock tb ? tb.Text : btn.Content?.ToString() ?? "";

            if (rect.Right > scene.Width + 1)
                failures.Add($"{sceneFile} [{stateTag}] '{label}': right edge {rect.Right:0.0} exceeds scene width {scene.Width:0.0}");

            var innerW = btn.ActualWidth - btn.Padding.Left - btn.Padding.Right - btn.BorderThickness.Left - btn.BorderThickness.Right;
            var innerH = btn.ActualHeight - btn.Padding.Top - btn.Padding.Bottom - btn.BorderThickness.Top - btn.BorderThickness.Bottom;

            if (btn.Content is TextBlock caption && !string.IsNullOrEmpty(caption.Text))
            {
                var ft = new FormattedText(
                    caption.Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    new Typeface(btn.FontFamily, btn.FontStyle, btn.FontWeight, btn.FontStretch),
                    btn.FontSize, Brushes.Black, dpi)
                {
                    MaxTextWidth = Math.Max(1, innerW),
                };
                if (ft.WidthIncludingTrailingWhitespace > innerW + 1.5)
                    failures.Add($"{sceneFile} [{stateTag}] '{caption.Text}': text width {ft.WidthIncludingTrailingWhitespace:0.0} > inner width {innerW:0.0} (button {btn.ActualWidth:0.0}px)");
                if (ft.Height > innerH + 1.5)
                    failures.Add($"{sceneFile} [{stateTag}] '{caption.Text}': wrapped height {ft.Height:0.0} > inner height {innerH:0.0} (button {btn.ActualHeight:0.0}px)");
            }

            foreach (var (otherLabel, otherRect) in rects)
            {
                if (rect.IntersectsWith(otherRect))
                    failures.Add($"{sceneFile} [{stateTag}] '{label}' ({rect}) overlaps '{otherLabel}' ({otherRect})");
            }
            rects.Add((label, rect));
        }
    }

    private static void CheckHmi(string sceneFile, HmiIndicator hmi, string stateText, Canvas canvas, List<string> failures)
    {
        foreach (var sp in canvas.Children.OfType<StackPanel>())
        {
            foreach (var border in sp.Children.OfType<Border>())
            {
                if (border.Child is TextBlock tb && tb.Text.Contains(stateText, StringComparison.Ordinal))
                {
                    var innerH = border.ActualHeight - border.Padding.Top - border.Padding.Bottom - border.BorderThickness.Top - border.BorderThickness.Bottom;
                    if (tb.ActualHeight > innerH + 1.5)
                        failures.Add($"{sceneFile} HMI '{hmi.Label}' state '{stateText}': text height {tb.ActualHeight:0.0} > inner height {innerH:0.0}");
                }
            }
        }
    }
}
