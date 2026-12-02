using System.Text.Json;
using Plotly.NET;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class ScatterGlPanTests
{
    [Fact]
    public void WebGlPointChartPreservesIsoDateValues()
    {
        var timestamps = new[] { "2024-02-12T01:00:00Z", "2024-02-12T01:01:00Z" };
        var chart = Chart.Point<string, int, string>(timestamps, new[] { 2, 3 }, UseWebGL: true, UseDefaults: false);
        using var figure = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        var data = figure.RootElement.GetProperty("data")[0];
        Assert.Equal("scattergl", data.GetProperty("type").GetString());
        Assert.Equal(timestamps[1], data.GetProperty("x")[1].GetString());
    }
}
