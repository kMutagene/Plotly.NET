using System.Text.Json;
using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class ShapeLayerTests
{
    [Fact]
    public void ShapeAndDrawingDefaultsHaveFluentShapeSpecificLayers()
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
        using var doc = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        var layout = doc.RootElement.GetProperty("layout");
        var rectangle = layout.GetProperty("shapes")[0];
        var defaults = layout.GetProperty("newshape");
        Assert.Equal("between", rectangle.GetProperty("layer").GetString());
        Assert.Equal(0.5, rectangle.GetProperty("x0").GetDouble());
        Assert.Equal("between", defaults.GetProperty("layer").GetString());
        Assert.Equal(0.35, defaults.GetProperty("opacity").GetDouble());
    }
}
