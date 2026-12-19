using System.IO;
using System.Windows.Automation;
using System.Windows.Controls;
using Learning.Core.Content;
using Learning.Wpf.Controls;
using Plc.Grading;

namespace Learning.Shell.Tests;

/// <summary>
/// Astra's review (PLCPlus-VIS-001, 2026-12-19): <c>[[illustration: name; says words]]</c> draws images/name.png from the content package,
/// named for a screen reader by its words, and the validator knows the tag and reports a missing picture.
/// </summary>
public class IllustrationTests
{
    private const string Argument = "contact-gap; says A block touches a roller on the left, a gap of air on the right.";

    [Fact]
    public void An_illustration_draws_its_picture_named_by_its_words()
    {
        WpfHost.Run(() =>
        {
            var image = Assert.IsType<Image>(LessonWidgets.Illustration(PlcContent.DefaultFolder, Argument));
            Assert.Equal("A block touches a roller on the left, a gap of air on the right.", AutomationProperties.GetName(image));
            Assert.Equal(StretchDirection.DownOnly, image.StretchDirection);
            Assert.IsType<ReaderTitle>(image.Tag);
            Assert.NotNull(image.Source);
        });
    }

    [Fact]
    public void A_missing_picture_shows_its_words_and_a_path_is_never_a_name()
    {
        WpfHost.Run(() =>
        {
            var words = Assert.IsType<TextBlock>(LessonWidgets.Illustration(PlcContent.DefaultFolder, "no-such-picture; says Words in its place."));
            Assert.Equal("Words in its place.", words.Text);
            Assert.Null(LessonWidgets.Illustration(PlcContent.DefaultFolder, @"..\secret; says Words."));
            Assert.Null(LessonWidgets.IllustrationName("images/contact-gap"));
        });
    }

    [Fact]
    public void The_validator_knows_the_tag_and_reports_a_missing_picture_or_missing_words()
    {
        var folder = PlcContent.DefaultFolder;
        Assert.Null(PackageChecks.CheckWidget(folder, new WidgetTag("illustration", Argument, 1)));
        Assert.Contains("is not in the package", PackageChecks.CheckWidget(folder, new WidgetTag("illustration", "no-such-picture; says Words.", 1)));
        Assert.Contains("no words", PackageChecks.CheckWidget(folder, new WidgetTag("illustration", "contact-gap", 1)));
        Assert.Contains("not a plain picture name", PackageChecks.CheckWidget(folder, new WidgetTag("illustration", "../x; says Words.", 1)));
        Assert.True(File.Exists(Path.Combine(folder, "images", "contact-gap.png")));
    }
}
