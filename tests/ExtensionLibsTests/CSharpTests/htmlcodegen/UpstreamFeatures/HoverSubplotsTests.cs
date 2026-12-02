using System.Text.Json;
using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class HoverSubplotsTests
{
    [Fact]
    public void HoverSubplotsDoesNotReplaceHoverModeOrLayout()
    {
        var chart = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 3, 4 }, UseDefaults: false).WithSize(520, 400);
        var layout = chart.GetLayout();
        layout.SetProperty("hovermode", "x unified");
        using var before = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        using var after = JsonDocument.Parse(GenericChart.toFigureJson(chart.WithHoverSubplots(StyleParam.HoverSubplots.Axis)));
        var actual = after.RootElement.GetProperty("layout");
        Assert.False(before.RootElement.GetProperty("layout").TryGetProperty("hoversubplots", out _));
        Assert.Equal("axis", actual.GetProperty("hoversubplots").GetString());
        Assert.Equal("x unified", actual.GetProperty("hovermode").GetString());
        Assert.Equal(520, actual.GetProperty("width").GetDouble());
    }
}
