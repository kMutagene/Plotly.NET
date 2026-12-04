using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class ShapeLayerTests
{
    private static GenericChart BetweenLayers()
    {
        var chart = Chart.Line<int, int, string>(new[] { 0, 3 }, new[] { 0, 3 }, UseDefaults: false);
        var shape = new Shape();
        shape.SetProperty("type", "rect");
        shape.SetProperty("x0", 0.5);
        shape.SetProperty("x1", 2.5);
        var drawing = new NewShape();
        drawing.SetProperty("opacity", 0.35);
        chart = Plotly.NET.Chart.withShapes(new[] { shape.WithLayer(StyleParam.ShapeLayer.Between) }, null).Invoke(chart);
        chart.GetLayout().SetProperty("newshape", drawing.WithLayer(StyleParam.ShapeLayer.Between));
        return chart;
    }

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void ShapeAndDrawingDefaultsHaveFluentShapeSpecificLayers()
    {
        TestUtils.ChartGeneratedSectionEquals(BetweenLayers(), ChartMarkupSection.Layout,
            """var layout = {"shapes":[{"type":"rect","x0":0.5,"x1":2.5,"layer":"between"}],"newshape":{"opacity":0.35,"layer":"between"}};""");
    }
}
