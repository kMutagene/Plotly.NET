using System.Collections.Generic;
using Microsoft.FSharp.Core;
using Plotly.NET.LayoutObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class HoverToggleTests
{
    [Fact]
    public void ToggleHoverRemainsALayoutModeBarButton()
    {
        var bar = ModeBar.init(ActiveColor: null, Add: FSharpOption<IEnumerable<string>>.Some(new[] { "togglehover" }),
            BGColor: null, Color: null, Orientation: null, Remove: null, UIRevision: null);
        var layout = new Plotly.NET.Layout();
        layout.SetProperty("modebar", bar);
        var points = Chart.Point<int, int, string>(new[] { 0, 1 }, new[] { 2, 3 }, UseDefaults: false);
        var chart = Plotly.NET.Chart.withLayout(layout).Invoke(points);

        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"modebar":{"add":["togglehover"]}};""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Config,
            """var config = {};""");
    }
}
