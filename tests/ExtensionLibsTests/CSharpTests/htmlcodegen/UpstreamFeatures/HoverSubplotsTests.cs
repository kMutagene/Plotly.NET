using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class HoverSubplotsTests
{
    private static GenericChart UnifiedHover()
    {
        var chart = Chart.Point<int, int, string>(new[] { 1, 2 }, new[] { 3, 4 }, UseDefaults: false).WithSize(520, 400);
        var layout = chart.GetLayout();
        layout.SetProperty("hovermode", "x unified");
        return chart;
    }

    private static GenericChart UnifiedHoverOnAxis() => UnifiedHover().WithHoverSubplots(StyleParam.HoverSubplots.Axis);

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void HoverSubplotsDoesNotReplaceHoverModeOrLayout()
    {
        TestUtils.ChartGeneratedSectionEquals(UnifiedHover(), ChartMarkupSection.Layout,
            """var layout = {"width":520,"height":400,"hovermode":"x unified"};""");
        TestUtils.ChartGeneratedSectionEquals(UnifiedHoverOnAxis(), ChartMarkupSection.Layout,
            """var layout = {"width":520,"height":400,"hovermode":"x unified","hoversubplots":"axis"};""");
    }
}
