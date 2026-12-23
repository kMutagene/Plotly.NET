using CSharp.Tests;
using Plotly.NET;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharpTests;

public class SubtitleTests
{
    [Fact]
    public void SubtitlesComposeWithExistingPlotTitle()
    {
        var font = Font.init(null, 19.0, null).WithNumericWeight(637);
        var subtitle = Subtitle.init().WithText("subtitle<br>line two").WithFont(font);
        Assert.Same(subtitle, Subtitle.style(Text: "subtitle<br>second line").Invoke(subtitle));
        var title = Title.init("Main title", null, null, null, null, null, null, null, null, null, null, null);
        Assert.Same(title, title.WithSubtitle(subtitle));
        var points = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 3, 4 }, UseDefaults: false);
        var chart = Plotly.NET.Chart.withTitle(title).Invoke(points);

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"title":{"text":"Main title","subtitle":{"text":"subtitle<br>second line","font":{"size":19.0,"weight":637}}}};""");
    }
}
