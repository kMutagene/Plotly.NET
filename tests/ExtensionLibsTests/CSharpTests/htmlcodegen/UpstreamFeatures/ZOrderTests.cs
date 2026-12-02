using System.Text.Json;
using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class ZOrderTests
{
    [Fact]
    public void OnlySvgTraceReceivesZOrderInAMixedChart()
    {
        var svg = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 2, 3 }, UseDefaults: false);
        var webGl = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 2, 3 }, UseWebGL: true, UseDefaults: false);
        var mixed = Chart.Combine(new[] { svg, webGl });
        using var original = JsonDocument.Parse(GenericChart.toFigureJson(mixed));
        using var styled = JsonDocument.Parse(GenericChart.toFigureJson(mixed.WithZOrder(-2)));
        var before = original.RootElement.GetProperty("data");
        var after = styled.RootElement.GetProperty("data");
        Assert.False(before[0].TryGetProperty("zorder", out _));
        Assert.Equal("scatter", after[0].GetProperty("type").GetString());
        Assert.Equal(-2, after[0].GetProperty("zorder").GetInt32());
        Assert.Equal(before[1].GetRawText(), after[1].GetRawText());
    }
}
