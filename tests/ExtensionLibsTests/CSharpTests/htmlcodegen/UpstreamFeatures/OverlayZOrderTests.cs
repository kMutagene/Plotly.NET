using Plotly.NET.CSharp;
using System.Text.Json;
using Plotly.NET;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class OverlayZOrderTests
{
    [Fact]
    public void SvgZOrderDoesNotReorderTheChartData()
    {
        var first = Chart.Point<int, int, string>(new[] { 0, 1 }, new[] { 2, 3 }, Name: "first", UseDefaults: false).WithZOrder(4);
        var second = Chart.Point<int, int, string>(new[] { 0, 1 }, new[] { 3, 2 }, Name: "second", UseDefaults: false).WithZOrder(1);
        using var figure = JsonDocument.Parse(GenericChart.toFigureJson(Chart.Combine(new[] { first, second })));
        var data = figure.RootElement.GetProperty("data");
        Assert.Equal("first", data[0].GetProperty("name").GetString());
        Assert.Equal(4, data[0].GetProperty("zorder").GetInt32());
        Assert.Equal("second", data[1].GetProperty("name").GetString());
        Assert.Equal(1, data[1].GetProperty("zorder").GetInt32());
    }
}
