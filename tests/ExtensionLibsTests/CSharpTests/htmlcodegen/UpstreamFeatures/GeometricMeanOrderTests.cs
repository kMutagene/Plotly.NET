using CSharp.Tests;
using Plotly.NET;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharpTests;

public class GeometricMeanOrderTests
{
    [Fact]
    public void GeometricOrderComposesWithExistingAxisApi()
    {
        var axis = new LinearAxis();
        Assert.Same(axis, axis.WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Descending));
        var points = Chart.Point<string, int, string>(new[] { "A", "B" }, new[] { 4, 5 }, UseDefaults: false);
        var chart = Plotly.NET.Chart.withXAxis(axis, null).Invoke(points);

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"xaxis":{"categoryorder":"geometric mean descending"}};""");
    }
}
