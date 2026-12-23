using System;
using CSharp.Tests;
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

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"shapes":[{"x0":["A","D"],"x1":["B","C"],"y0":["North","one"],"y1":["South","two"],"x0shift":-0.5,"x1shift":0.5,"y0shift":-1.0,"y1shift":1.0}]};""");
    }
}
