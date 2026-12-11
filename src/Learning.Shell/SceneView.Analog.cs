using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Plc.Scenes;

namespace Learning.Shell;

// Modules 9 and 12's machine parts: transmitters, control valves, the heated process, trends, drives, HMI messages. As everywhere
// in the scene, each also says what it is doing in words (its StateText), never colour alone.
internal sealed partial class SceneView
{
    private static readonly Brush Panel = new SolidColorBrush(Color.FromRgb(0xE4, 0xE8, 0xEC));
    private static readonly Brush Hot = new SolidColorBrush(Color.FromRgb(0xC2, 0x41, 0x0C));
    private static readonly Brush Alarm = new SolidColorBrush(Color.FromRgb(0xB3, 0x26, 0x1E));

    /// <summary>A transmitter: by hand, a slider over its range; linked to the machine, a small instrument box. Both can have their wire broken.</summary>
    private void DrawTransmitter(Transmitter tx)
    {
        var panelWidth = AvailableWidth(tx, minWidth: 200, desiredWidth: Math.Max(240, MeasureSingleLine(tx.Label, 12.5, FontWeights.SemiBold) + 4), height: tx.Source is null ? 105 : 80);
        var panel = new StackPanel { Width = panelWidth };
        panel.Children.Add(new TextBlock
        {
            Text = tx.Label, Foreground = Ink, FontSize = 12.5, FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 3),
        });
        if (tx.Source is null)
        {
            var slider = new Slider
            {
                Minimum = Math.Min(tx.RangeLow, tx.RangeHigh), Maximum = Math.Max(tx.RangeLow, tx.RangeHigh), Value = tx.Value, Width = Math.Min(200, panelWidth),
                HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 4),
                SmallChange = 1, LargeChange = Math.Max(1, Math.Round((tx.RangeHigh - tx.RangeLow) / 10)), IsSnapToTickEnabled = true, TickFrequency = 1,
                ToolTip = $"What the {tx.Label.ToLowerInvariant()} measures, {Transmitter.Fmt(tx.RangeLow)} to {Transmitter.Fmt(tx.RangeHigh)} {tx.Units}. Drag it, or Tab to it and use the arrow keys (Page Up and Page Down for bigger steps).",
            };
            AutomationProperties.SetName(slider, $"{tx.Label}, in {tx.Units}");
            slider.ValueChanged += (_, e) => tx.Set((int)Math.Round(e.NewValue));
            panel.Children.Add(slider);
            _updates.Add(() => { if (Math.Abs(slider.Value - tx.Value) > 0.5) slider.Value = tx.Value; });
        }
        var wire = new ToggleButton
        {
            Content = "Break the wire", FontSize = 12, Padding = new Thickness(6, 2, 6, 2), IsChecked = tx.WireBroken,
            HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 4),
            ToolTip = "Breaks the transmitter's wire: the loop current falls to 0 mA, as a cut cable or a failed transmitter does. Press again to mend it.",
        };
        AutomationProperties.SetName(wire, $"{tx.Label} wire broken");
        wire.Checked += (_, _) => tx.Operate(true);
        wire.Unchecked += (_, _) => tx.Operate(false);
        panel.Children.Add(wire);
        var text = new TextBlock { Foreground = Ink, FontSize = 12.5, TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(text);
        Place(panel, tx.X, tx.Y);
        _updates.Add(() =>
        {
            if (wire.IsChecked != tx.WireBroken) wire.IsChecked = tx.WireBroken;
            wire.Content = tx.WireBroken ? "Mend the wire" : "Break the wire";
            text.Text = tx.StateText.Replace($"{tx.Label}: ", "", StringComparison.Ordinal);
            text.Foreground = tx.WireBroken ? Alarm : Ink;
        });
    }

    private void DrawControlValve(ControlValve cv)
    {
        var left = new Polygon { Points = [new(0, 0), new(16, 10), new(0, 20)], Stroke = Ink, StrokeThickness = 1.5 };
        var right = new Polygon { Points = [new(32, 0), new(16, 10), new(32, 20)], Stroke = Ink, StrokeThickness = 1.5 };
        var stem = new Line { X1 = 16, Y1 = 10, X2 = 16, Y2 = -12, Stroke = Ink, StrokeThickness = 1.5 };
        var actuator = new Path { Data = Geometry.Parse("M 4,-12 A 12,8 0 0 1 28,-12 Z"), Stroke = Ink, StrokeThickness = 1.5, Fill = Panel };
        foreach (UIElement e in new UIElement[] { stem, actuator, left, right }) Place(e, cv.X, cv.Y);
        var bar = new Rectangle { Height = 6, Fill = Water };
        Place(new Rectangle { Width = 60, Height = 6, Stroke = Ink, StrokeThickness = 0.8 }, cv.X + 40, cv.Y + 16);
        Place(bar, cv.X + 40, cv.Y + 16);
        var text = Label("", cv.X + 40, cv.Y - 2, 200);
        _updates.Add(() =>
        {
            left.Fill = right.Fill = cv.Opening > 0 ? Water : Brushes.White;
            bar.Width = 60 * cv.Opening / 100;
            text.Text = $"{cv.Label}: {cv.Opening.ToString("0.0", CultureInfo.InvariantCulture)} % open";
        });
    }

    /// <summary>The heated process: a box whose inside warms with the temperature, the heater's bar, and the door to open.</summary>
    private void DrawProcess(Plc.Scenes.Process pr)
    {
        const double w = 150, h = 110;
        var body = new Rectangle { Width = w, Height = h, Stroke = Ink, StrokeThickness = 3, RadiusX = 6, RadiusY = 6 };
        Place(body, pr.X, pr.Y);
        Label(pr.Label, pr.X, pr.Y - 20, w + 40, bold: true);
        var temp = Label("", pr.X, pr.Y + 30, w, center: true, bold: true);
        temp.FontSize = 20;
        var coil = new Polyline { Stroke = Ink, StrokeThickness = 3, Points = [new(10, 0), new(25, -8), new(40, 0), new(55, -8), new(70, 0), new(85, -8), new(100, 0), new(115, -8), new(130, 0)] };
        Place(coil, pr.X + 5, pr.Y + h - 14);
        var heater = Label("", pr.X, pr.Y + h + 6, w + 60);
        var loadWord = pr.LoadLabel.ToLowerInvariant();
        string[] doorTexts = [$"Open the {loadWord}", $"Shut the {loadWord}"];
        var doorNeeded = doorTexts.Max(t => MeasureSingleLine(t, 12.5, FontWeights.Normal)) + 20;
        var doorWidth = AvailableWidthAt(pr, pr.X + w + 10, pr.Y + 10, minWidth: 86, desiredWidth: doorNeeded, height: 42);
        var doorCaption = new TextBlock { Text = doorTexts[0], TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center };
        var door = new ToggleButton { Content = doorCaption, Width = doorWidth, MinHeight = 30, FontSize = 12.5, Padding = new Thickness(6, 3, 6, 3), IsChecked = pr.LoadOn };
        AutomationProperties.SetName(door, $"{pr.Label} {pr.LoadLabel.ToLowerInvariant()} open");
        door.ToolTip = $"Opens the {pr.LoadLabel.ToLowerInvariant()}: heat escapes, pulling the temperature down by up to {Transmitter.Fmt(pr.LoadDrop)} {pr.Units}. A good control loop brings it back. Press again to shut it.";
        door.Checked += (_, _) => pr.Operate(true);
        door.Unchecked += (_, _) => pr.Operate(false);
        Place(door, pr.X + w + 10, pr.Y + 10);
        _updates.Add(() =>
        {
            // Warmer, more orange; the number says the temperature exactly.
            var f = Math.Clamp((pr.Pv - pr.Ambient) / 150, 0, 1);
            body.Fill = new SolidColorBrush(Color.FromRgb((byte)(0xF4 - 0x10 * f), (byte)(0xF4 - 0x90 * f), (byte)(0xF4 - 0xC0 * f)));
            temp.Text = $"{pr.Pv.ToString("0.0", CultureInfo.InvariantCulture)} {pr.Units}";
            temp.Foreground = f > 0.55 ? Brushes.White : Ink;
            coil.Stroke = pr.Input > 0 ? Hot : Ink;
            coil.StrokeThickness = pr.Input > 0 ? 4 : 2;
            heater.Text = $"Heater: {pr.Input.ToString("0.0", CultureInfo.InvariantCulture)} %" + (pr.LoadOn ? $"; {pr.LoadLabel.ToLowerInvariant()} OPEN" : "");
            if (door.IsChecked != pr.LoadOn) door.IsChecked = pr.LoadOn;
            doorCaption.Text = pr.LoadOn ? $"Shut the {pr.LoadLabel.ToLowerInvariant()}" : $"Open the {pr.LoadLabel.ToLowerInvariant()}";
        });
    }

    private static Brush PenBrush(string color) => color switch
    {
        "red" => new SolidColorBrush(Color.FromRgb(0xC0, 0x1E, 0x1E)),
        "green" => new SolidColorBrush(Color.FromRgb(0x1E, 0x7B, 0x34)),
        "orange" => new SolidColorBrush(Color.FromRgb(0xC2, 0x41, 0x0C)),
        "black" => Ink,
        _ => new SolidColorBrush(Color.FromRgb(0x1F, 0x5F, 0xA8)),
    };

    /// <summary>A trend: each pen a line over the last span; the legend gives each pen's value now (and a dash pattern, so not colour alone).</summary>
    private void DrawTrend(Trend tr)
    {
        Label(tr.Label + (tr.Units.Length > 0 ? $" ({tr.Units})" : ""), tr.X, tr.Y, tr.Width, bold: true);
        var top = tr.Y + 20;
        var frame = new Rectangle { Width = tr.Width, Height = tr.Height, Stroke = Ink, StrokeThickness = 1, Fill = Brushes.White };
        Place(frame, tr.X, top);
        for (var g = 1; g < 4; g++)
            Place(new Line { X1 = 0, X2 = tr.Width, Y1 = tr.Height * g / 4, Y2 = tr.Height * g / 4, Stroke = NotMade, StrokeThickness = 1 }, tr.X, top);
        Label(Transmitter.Fmt(tr.Max), tr.X - 34, top - 6, 30).TextAlignment = TextAlignment.Right;
        Label(Transmitter.Fmt(tr.Min), tr.X - 34, top + tr.Height - 10, 30).TextAlignment = TextAlignment.Right;
        Label($"the last {Transmitter.Fmt(tr.SpanSeconds)} s → now", tr.X, top + tr.Height + 2, tr.Width).TextAlignment = TextAlignment.Right;
        var dashes = new DoubleCollection?[] { null, [5, 3], [2, 2], [8, 3, 2, 3] };
        var lines = tr.Pens.Select((p, i) =>
        {
            var line = new Polyline { Stroke = PenBrush(p.Color), StrokeThickness = 2, StrokeDashArray = dashes[i % dashes.Length] };
            Place(line, tr.X, top);
            return line;
        }).ToList();
        var legend = new TextBlock[tr.Pens.Count];
        var step = Math.Max(110, tr.Width / Math.Max(1, tr.Pens.Count));
        for (var i = 0; i < tr.Pens.Count; i++)
        {
            Place(new Line { X1 = 0, X2 = 22, Y1 = 8, Y2 = 8, Stroke = PenBrush(tr.Pens[i].Color), StrokeThickness = 2, StrokeDashArray = dashes[i % dashes.Length] }, tr.X + i * step, top + tr.Height + 18);
            legend[i] = Label("", tr.X + 26 + i * step, top + tr.Height + 16, step - 30);
        }
        AutomationProperties.SetName(frame, $"{tr.Label}, a trend chart");
        _updates.Add(() =>
        {
            var span = tr.SpanSeconds * 1000;
            var now = tr.Samples.Count > 0 ? tr.Samples[^1].At : 0;
            for (var i = 0; i < lines.Count; i++)
            {
                var points = new PointCollection();
                foreach (var (at, values) in tr.Samples)
                {
                    var v = values[i];
                    if (double.IsNaN(v)) continue;
                    var x = tr.Width * (1 - (now - at) / span);
                    var y = tr.Height * (1 - Math.Clamp((v - tr.Min) / (tr.Max - tr.Min), 0, 1));
                    points.Add(new Point(x, y));
                }
                lines[i].Points = points;
                var current = tr.Current(tr.Pens[i]);
                legend[i].Text = $"{tr.Pens[i].Label} {(double.IsNaN(current) ? "—" : current.ToString("0.0", CultureInfo.InvariantCulture))}";
            }
        });
    }

    /// <summary>A drive: its box with the frequency, the motor turning in step, and the overload to trip it.</summary>
    private void DrawVfd(Vfd d)
    {
        var box = new Border
        {
            Width = 120, Height = 76, Background = Panel, BorderBrush = Ink, BorderThickness = new Thickness(2), CornerRadius = new CornerRadius(4),
        };
        var face = new TextBlock { FontFamily = new FontFamily("Consolas"), FontSize = 15, FontWeight = FontWeights.Bold, Foreground = Ink, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center };
        box.Child = face;
        Label(d.Label, d.X, d.Y - 20, 260, bold: true);
        Place(box, d.X, d.Y);
        var motor = new Ellipse { Width = 56, Height = 56, Fill = new SolidColorBrush(Color.FromRgb(0xDD, 0xE3, 0xEA)), Stroke = Ink, StrokeThickness = 1.5 };
        Place(motor, d.X + 140, d.Y + 10);
        var rotate = new RotateTransform();
        Place(new Rectangle { Width = 6, Height = 44, Fill = Ink, RenderTransformOrigin = new Point(0.5, 0.5), RenderTransform = rotate }, d.X + 165, d.Y + 16);
        var trip = new ToggleButton { Content = "Trip on overload", FontSize = 12, Padding = new Thickness(6, 2, 6, 2), IsChecked = d.Overload };
        AutomationProperties.SetName(trip, $"{d.Label} overload");
        trip.ToolTip = "Puts an overload on the motor: the drive trips, its output stops at once, and it reports a fault. Press again to clear the overload; the drive still needs a fault reset from the PLC.";
        trip.Checked += (_, _) => d.Operate(true);
        trip.Unchecked += (_, _) => d.Operate(false);
        Place(trip, d.X, d.Y + 84);
        var text = Label("", d.X, d.Y + 112, 280);
        var angle = 0.0;
        _updates.Add(() =>
        {
            face.Text = d.Faulted ? "FAULT" : $"{d.Frequency.ToString("0.0", CultureInfo.InvariantCulture)} Hz";
            face.Foreground = d.Faulted ? Brushes.White : Ink;
            box.Background = d.Faulted ? Alarm : Panel;
            angle = (angle + d.Rpm * 0.06) % 360; // a visible turn, slower than the real one
            rotate.Angle = angle;
            if (trip.IsChecked != d.Overload) trip.IsChecked = d.Overload;
            trip.Content = d.Overload ? "Clear the overload" : "Trip on overload";
            text.Text = d.StateText.Replace($"{d.Label}: ", "", StringComparison.Ordinal);
        });
    }

    /// <summary>Under a guard: a fault to try (channel B shorted), and the channels in words.</summary>
    private void DrawGuardShort(GuardDoor gd)
    {
        var width = AvailableWidthAt(gd, gd.X, gd.Y + 50, minWidth: 150, desiredWidth: 210, height: 55);
        var panel = new StackPanel { Width = width };
        var shorted = new CheckBox
        {
            Content = new TextBlock { Text = "Short channel B (a wiring fault)", TextWrapping = TextWrapping.Wrap },
            FontSize = 12, IsChecked = gd.ChannelBShorted,
            ToolTip = "Puts a wiring fault on channel B: it reads TRUE (closed) whatever the guard does, as a short in the cable would. Open the guard to see the two channels disagree. Untick it to mend the wire.",
        };
        AutomationProperties.SetName(shorted, $"{gd.Label} channel B shorted");
        shorted.Checked += (_, _) => gd.ChannelBShorted = true;
        shorted.Unchecked += (_, _) => gd.ChannelBShorted = false;
        panel.Children.Add(shorted);
        var text = new TextBlock { Foreground = Ink, FontSize = 11.5, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) };
        panel.Children.Add(text);
        Place(panel, gd.X, gd.Y + 50);
        _updates.Add(() => text.Text = gd.StateText.Replace($"{gd.Label}: ", "", StringComparison.Ordinal));
    }

    /// <summary>An HMI message panel: grey as usual; lit text when running; red with a mark when it needs the operator.</summary>
    private void DrawHmi(HmiIndicator hmi)
    {
        var face = new Border
        {
            Width = hmi.Width, MinHeight = 50, Background = Panel, BorderBrush = Ink, BorderThickness = new Thickness(2), CornerRadius = new CornerRadius(3),
            Padding = new Thickness(8, 5, 8, 5), Margin = new Thickness(0, 3, 0, 3),
        };
        var words = new TextBlock { FontSize = 15, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap };
        face.Child = words;
        AutomationProperties.SetName(face, $"{hmi.Label}, an HMI message");
        var code = new TextBlock { Foreground = Ink, FontSize = 11.5, TextWrapping = TextWrapping.Wrap };
        var panel = new StackPanel { Width = hmi.Width };
        panel.Children.Add(new TextBlock { Text = $"HMI: {hmi.Label}", Foreground = Ink, FontSize = 12.5, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(face);
        panel.Children.Add(code);
        Place(panel, hmi.X, hmi.Y);
        _updates.Add(() =>
        {
            var style = hmi.Current?.Style ?? "alarm";
            words.Text = (style == "alarm" ? "⚠ " : style == "running" ? "▶ " : "") + hmi.Shown;
            face.Background = style == "alarm" ? Alarm : Panel;
            words.Foreground = style == "alarm" ? Brushes.White : style == "running" ? Made : Ink;
            code.Text = $"the PLC sends {hmi.Code.ToString(CultureInfo.InvariantCulture)}";
        });
    }
}
