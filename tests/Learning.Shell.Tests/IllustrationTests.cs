using System.IO;
using System.Windows;
using System.Windows.Controls;
using Learning.Core.Content;
using Learning.Wpf.Controls;
using Plc.Grading;

namespace Learning.Shell.Tests;

/// <summary>
/// <c>[[illustration: name; says words]]</c> (Astra's review, PLCPlus-VIS-001, 2026-12-19). Since Learning Core 3.6.4 the core draws,
/// speaks, prints and checks the tag (its own tests cover that); PLC+ keeps the picture in <c>images/</c>, no longer draws or checks
/// the tag itself, and lets the core's note say "AI-generated illustration".
/// </summary>
public class IllustrationTests
{
    private static string SensorsPage =>
        File.ReadAllText(Path.Combine(PlcContent.DefaultFolder, "modules", "04-plc-fundamentals", "03-sensors.md"));

    [Fact]
    public void Sensors_names_the_contact_gap_picture_the_package_has_and_no_longer_writes_the_ai_note_itself()
    {
        var tag = Widgets.In(SensorsPage).Single(w => w.Name == "illustration");
        Assert.StartsWith("contact-gap;", tag.Argument);
        Assert.Contains("says ", tag.Argument);
        Assert.True(File.Exists(Path.Combine(PlcContent.DefaultFolder, "images", "contact-gap.png")));
        Assert.DoesNotContain("*AI-generated illustration.", SensorsPage);
    }

    [Fact]
    public void The_book_no_longer_draws_or_checks_the_tag_itself()
    {
        var tag = new WidgetTag("illustration", "contact-gap; says A block.", 1);
        WpfHost.Run(() => Assert.Null(LessonWidgets.Create(new PlcContent(PlcContent.DefaultFolder), tag)));
        Assert.DoesNotContain("illustration", PackageChecks.WidgetNames);
    }

    [Fact]
    public void The_core_draws_the_picture_with_its_ai_note()
    {
        var tag = Widgets.In(SensorsPage).Single(w => w.Name == "illustration");
        WpfHost.Run(() =>
        {
            var part = IllustrationView.Build(Illustration.Parse(tag.Argument), PlcContent.DefaultFolder);
            var panel = Assert.IsType<StackPanel>(part);
            Assert.IsType<Image>(panel.Children[0]);
            var spoken = Assert.IsType<ReaderTitle>(part.Tag).Text;
            Assert.Contains("limit switch", spoken);
            Assert.Contains("AI-generated illustration", spoken);
        });
    }
}
