using System.Text.Json;
using CSharp.Tests;
using Plotly.NET;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharpTests;

public class TickLabelPositionTests
{
    [Fact]
    public void StandoffIsAnOptionalSignedPixelDistance()
    {
        var axis = new LinearAxis();
        var points = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 4, 5 }, UseDefaults: false);
        using var omitted = JsonDocument.Parse(GenericChart.toFigureJson(Plotly.NET.Chart.withXAxis(axis, null).Invoke(points)));
        var layout = omitted.RootElement.GetProperty("layout");
        Assert.False(layout.TryGetProperty("xaxis", out var xaxis) && xaxis.TryGetProperty("ticklabelstandoff", out _));
        Assert.Same(axis, axis.WithTickLabelStandoff(-12));
        var chart = Plotly.NET.Chart.withXAxis(axis, null).Invoke(points);

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"xaxis":{"ticklabelstandoff":-12}};""");

        using var json = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        var x = json.RootElement.GetProperty("layout").GetProperty("xaxis");
        Assert.False(x.TryGetProperty("ticklabelstandoffsrc", out _));
    }

    [Fact]
    public void ShiftAndStandoffAreIndependentSignedScalars()
    {
        var axis = new LinearAxis().WithTickLabelStandoff(19);
        Assert.Same(axis, axis.WithTickLabelShift(-8));
        var points = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 4, 5 }, UseDefaults: false);
        var chart = Plotly.NET.Chart.withYAxis(axis, null).Invoke(points);

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"yaxis":{"ticklabelstandoff":19,"ticklabelshift":-8}};""");

        using var json = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        var y = json.RootElement.GetProperty("layout").GetProperty("yaxis");
        Assert.False(y.TryGetProperty("ticklabelshiftsrc", out _));
    }
}
