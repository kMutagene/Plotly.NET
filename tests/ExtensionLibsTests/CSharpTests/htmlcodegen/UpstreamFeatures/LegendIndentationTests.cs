using System.Text.Json;
using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class LegendIndentationTests
{
    private static GenericChart StyledChart() =>
        Chart.Point<int, int, string>(new[] { 0, 1 }, new[] { 2, 3 }, Name: "sample", UseDefaults: false)
            .WithLegendStyle(X: 0.1, BorderWidth: 1)
            .WithLegendStyle(Id: 2, X: 0.65, BorderWidth: 2);

    private static JsonElement LayoutJson(GenericChart chart)
    {
        using var doc = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        return doc.RootElement.GetProperty("layout").Clone();
    }

    [Fact]
    public void NumberedLegendMergesOnlySelectedLegend()
    {
        var chart = StyledChart();
        var before = LayoutJson(chart);
        var after = LayoutJson(chart.WithLegendIndentation(-15.0, Id: 2));
        Assert.Equal(before.GetProperty("legend").GetRawText(), after.GetProperty("legend").GetRawText());
        var legend2 = after.GetProperty("legend2");
        Assert.Equal(0.65, legend2.GetProperty("x").GetDouble());
        Assert.Equal(2, legend2.GetProperty("borderwidth").GetDouble());
        Assert.Equal(-15, legend2.GetProperty("indentation").GetDouble());
    }

    [Fact]
    public void DefaultLegendAcceptsFractionsAndExplicitZero()
    {
        var chart = StyledChart();
        Assert.False(LayoutJson(chart).GetProperty("legend").TryGetProperty("indentation", out _));
        var fractional = chart.WithLegendIndentation(12.5);
        Assert.Equal(12.5, LayoutJson(fractional).GetProperty("legend").GetProperty("indentation").GetDouble());
        Assert.Equal(0.0, LayoutJson(fractional.WithLegendIndentation(0.0)).GetProperty("legend").GetProperty("indentation").GetDouble());
        var fromCore = Plotly.NET.Chart.withLegendIndentation(7.25).Invoke(chart);
        Assert.Equal(7.25, LayoutJson(fromCore).GetProperty("legend").GetProperty("indentation").GetDouble());
    }

    [Fact]
    public void LowLevelSetterComposesWithLegacyLegendStyles()
    {
        var chart = StyledChart();
        var legend2 = Plotly.NET.Layout.getLegendById(StyleParam.SubPlotId.NewLegend(2)).Invoke(chart.GetLayout());
        var legend = Legend.setIndentation(2.75).Invoke(legend2);
        var output = LayoutJson(chart.WithLegend(legend, Id: 2)).GetProperty("legend2");
        Assert.Equal(0.65, output.GetProperty("x").GetDouble());
        Assert.Equal(2.75, output.GetProperty("indentation").GetDouble());
    }
}
