using CSharp.Tests;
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

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"xaxis":{"ticklabelindex":[-1,0,6],"ticklabelindexsrc":"grid:offsets"}};""");
    }
}
