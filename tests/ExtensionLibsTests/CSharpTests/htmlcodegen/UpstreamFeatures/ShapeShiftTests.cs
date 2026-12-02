using System;
using System.Text.Json;
using Plotly.NET;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharpTests;

public class ShapeShiftTests
{
    [Fact]
    public void FluentShapeOptionsUseIndependentNamedPathsAndShiftValues()
    {
        var shape = new Shape();
        Assert.Same(shape, shape.WithXMultiCategoryBounds(new[] { "A", "D" }, new[] { "B", "C" })
            .WithYMultiCategoryBounds(new[] { "North", "one" }, new[] { "South", "two" })
            .WithX0Shift(-0.5).WithX1Shift(0.5).WithY0Shift(-1.0).WithY1Shift(1.0));
        Assert.Throws<ArgumentException>(() => shape.WithX1Shift(double.NaN));
        Assert.Throws<ArgumentException>(() => shape.WithXMultiCategoryBounds(new[] { "changed", "pair" }, new[] { "missing" }));
        var points = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 4, 5 }, UseDefaults: false);
        var chart = Plotly.NET.Chart.withShapes(new[] { shape }, null).Invoke(points);
        using var json = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        var s = json.RootElement.GetProperty("layout").GetProperty("shapes")[0];
        Assert.Equal("[\"A\",\"D\"]", s.GetProperty("x0").GetRawText());
        Assert.Equal("[\"B\",\"C\"]", s.GetProperty("x1").GetRawText());
        Assert.Equal(0.5, s.GetProperty("x1shift").GetDouble());
        Assert.Equal(1.0, s.GetProperty("y1shift").GetDouble());
    }
}
