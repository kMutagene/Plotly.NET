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

    private static GenericChart NumberedLegend() => StyledChart().WithLegendIndentation(-15.0, Id: 2);

    private static GenericChart FractionalLegend() => StyledChart().WithLegendIndentation(12.5);

    private static GenericChart ExplicitZeroLegend() => FractionalLegend().WithLegendIndentation(0.0);

    private static GenericChart CoreLegend() => Plotly.NET.Chart.withLegendIndentation(7.25).Invoke(StyledChart());

    private static GenericChart LowLevelLegend()
    {
        var chart = StyledChart();
        var legend2 = Plotly.NET.Layout.getLegendById(StyleParam.SubPlotId.NewLegend(2)).Invoke(chart.GetLayout());
        var legend = Legend.setIndentation(2.75).Invoke(legend2);
        return chart.WithLegend(legend, Id: 2);
    }

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void NumberedLegendMergesOnlySelectedLegend()
    {
        TestUtils.ChartGeneratedSectionEquals(NumberedLegend(), ChartMarkupSection.Layout,
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1},"legend2":{"borderwidth":2.0,"x":0.65,"indentation":-15.0}};""");
    }

    [Fact]
    public void DefaultLegendAcceptsFractionsAndExplicitZero()
    {
        TestUtils.ChartGeneratedSectionEquals(StyledChart(), ChartMarkupSection.Layout,
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1},"legend2":{"borderwidth":2.0,"x":0.65}};""");
        TestUtils.ChartGeneratedSectionEquals(FractionalLegend(), ChartMarkupSection.Layout,
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1,"indentation":12.5},"legend2":{"borderwidth":2.0,"x":0.65}};""");
        TestUtils.ChartGeneratedSectionEquals(ExplicitZeroLegend(), ChartMarkupSection.Layout,
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1,"indentation":0.0},"legend2":{"borderwidth":2.0,"x":0.65}};""");
        TestUtils.ChartGeneratedSectionEquals(CoreLegend(), ChartMarkupSection.Layout,
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1,"indentation":7.25},"legend2":{"borderwidth":2.0,"x":0.65}};""");
    }

    [Fact]
    public void LowLevelSetterComposesWithLegacyLegendStyles()
    {
        TestUtils.ChartGeneratedSectionEquals(LowLevelLegend(), ChartMarkupSection.Layout,
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1},"legend2":{"borderwidth":2.0,"x":0.65,"indentation":2.75}};""");
    }
}
