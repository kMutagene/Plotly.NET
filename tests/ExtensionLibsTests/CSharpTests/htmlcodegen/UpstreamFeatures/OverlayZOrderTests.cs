using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class OverlayZOrderTests
{
    [Fact]
    public void SvgZOrderDoesNotReorderTheChartData()
    {
        var first = Chart.Point<int, int, string>(new[] { 0, 1 }, new[] { 2, 3 }, Name: "first", UseDefaults: false).WithZOrder(4);
        var second = Chart.Point<int, int, string>(new[] { 0, 1 }, new[] { 3, 2 }, Name: "second", UseDefaults: false).WithZOrder(1);
        var chart = Chart.Combine(new[] { first, second });

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","name":"first","mode":"markers","x":[0,1],"y":[2,3],"marker":{},"line":{},"zorder":4},{"type":"scatter","name":"second","mode":"markers","x":[0,1],"y":[3,2],"marker":{},"line":{},"zorder":1}];""");
    }
}
