using System.Text.Json;
using Plotly.NET;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class MixedHoverTests
{
    [Fact]
    public void MixedChartKeepsBarAndScatterIdentitiesOnCommonCategories()
    {
        var categories = new[] { "CAT 1", "CAT 2", "CAT 3" };
        var bars = Chart.Column<double, string, string>(new[] { 0.0, 1.0, 2.0 }, Keys: categories, Name: "bar_0", UseDefaults: false);
        var points = Chart.Point<string, double, string>(categories, new[] { 0.1, 1.1, 2.1 }, Name: "scatter_0", UseDefaults: false);
        using var figure = JsonDocument.Parse(GenericChart.toFigureJson(Chart.Combine(new[] { bars, points })));
        var data = figure.RootElement.GetProperty("data");
        Assert.Equal("bar", data[0].GetProperty("type").GetString());
        Assert.Equal("scatter", data[1].GetProperty("type").GetString());
        Assert.Equal("bar_0", data[0].GetProperty("name").GetString());
        Assert.Equal("scatter_0", data[1].GetProperty("name").GetString());
        Assert.Equal(data[0].GetProperty("x").GetRawText(), data[1].GetProperty("x").GetRawText());
    }
}
