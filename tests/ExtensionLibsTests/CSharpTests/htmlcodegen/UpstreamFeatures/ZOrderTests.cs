using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class ZOrderTests
{
    private static GenericChart Mixed()
    {
        var svg = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 2, 3 }, UseDefaults: false);
        var webGl = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 2, 3 }, UseWebGL: true, UseDefaults: false);
        return Chart.Combine(new[] { svg, webGl });
    }

    private static GenericChart MixedWithZOrder() => Mixed().WithZOrder(-2);

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void OnlySvgTraceReceivesZOrderInAMixedChart()
    {
        TestUtils.ChartGeneratedSectionEquals(Mixed(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"markers","x":[1,2],"y":[2,3],"marker":{},"line":{}},{"type":"scattergl","mode":"markers","x":[1,2],"y":[2,3],"marker":{},"line":{}}];""");
        TestUtils.ChartGeneratedSectionEquals(MixedWithZOrder(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"markers","x":[1,2],"y":[2,3],"marker":{},"line":{},"zorder":-2},{"type":"scattergl","mode":"markers","x":[1,2],"y":[2,3],"marker":{},"line":{}}];""");
    }
}
