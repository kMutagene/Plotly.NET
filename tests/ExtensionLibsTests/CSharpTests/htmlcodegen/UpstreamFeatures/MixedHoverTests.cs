using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class MixedHoverTests
{
    [Fact]
    public void MixedChartKeepsBarAndScatterIdentitiesOnCommonCategories()
    {
        var categories = new[] { "CAT 1", "CAT 2", "CAT 3" };
        var bars = Chart.Column<double, string, string>(new[] { 0.0, 1.0, 2.0 }, Keys: categories, Name: "bar_0", UseDefaults: false);
        var points = Chart.Point<string, double, string>(categories, new[] { 0.1, 1.1, 2.1 }, Name: "scatter_0", UseDefaults: false);
        var chart = Chart.Combine(new[] { bars, points });

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"bar","name":"bar_0","x":["CAT 1","CAT 2","CAT 3"],"y":[0.0,1.0,2.0],"orientation":"v","marker":{"pattern":{}}},{"type":"scatter","name":"scatter_0","mode":"markers","x":["CAT 1","CAT 2","CAT 3"],"y":[0.1,1.1,2.1],"marker":{},"line":{}}];""");
    }
}
