using System.Text.Json;
using Plotly.NET;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharpTests;

public class TickLabelIndexTests
{
    [Fact]
    public void ArrayOffsetsAndSourceComposeWithExistingAxisApi()
    {
        var axis = new LinearAxis();
        Assert.Same(axis, axis.WithTickLabelIndex(0).WithTickLabelIndices(new [] { -1, 0, 6 }).WithTickLabelIndexSource("grid:offsets"));
        var points = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 4, 5 }, UseDefaults: false);
        var chart = Plotly.NET.Chart.withXAxis(axis, null).Invoke(points);
        using var json = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        var x = json.RootElement.GetProperty("layout").GetProperty("xaxis");
        Assert.Equal("[-1,0,6]", x.GetProperty("ticklabelindex").GetRawText());
        Assert.Equal("grid:offsets", x.GetProperty("ticklabelindexsrc").GetString());
    }
}
