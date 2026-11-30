using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.TraceObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class PlotlyJS229Tests
{
    private static JsonDocument RenderSection(GenericChart chart, string section) =>
        JsonDocument.Parse(Regex.Match(GenericChart.toChartHTML(chart), $@"var {section} = (.*?);").Groups[1].Value);

    [Fact]
    public void ColumnWrapperAcceptsTypedMarkerRadius()
    {
        var marker = Marker.init(
            Angle: default, AngleRef: default, AutoColorScale: default, CAuto: default,
            CMax: default, CMid: default, CMin: default, Color: default, Colors: default,
            ColorAxis: default, ColorBar: default, Colorscale: default, CornerRadius: 3,
            Gradient: default, Outline: default, MaxDisplayed: default, Opacity: default,
            MultiOpacity: default, Pattern: default, ReverseScale: default, ShowScale: default,
            Size: default, MultiSize: default, SizeMin: default, SizeMode: default, SizeRef: default,
            StandOff: default, MultiStandOff: default, Symbol: default, MultiSymbol: default,
            Symbol3D: default, MultiSymbol3D: default, OutlierColor: default, OutlierWidth: default,
            BarCornerRadius: StyleParam.BarCornerRadius.NewPercent(12.5));
        var chart = Chart.Column<int, string, string>(new[] { 2, 3 }, Keys: new[] { "A", "B" },
            Marker: marker, UseDefaults: false);
        using var data = RenderSection(chart, "data");
        Assert.Equal("12.5%", data.RootElement[0].GetProperty("marker").GetProperty("cornerradius").GetString());
    }

    [Fact]
    public void CartesianWrappersAcceptEnumerableFractionalAnglesInOrder()
    {
        double[] expected = { 30.5, 0, -45.25 };
        IEnumerable<double> candidates = expected.Select(v => v);
        var chart = Chart.Column<int, string, string>(new[] { 2, 3 }, Keys: new[] { "A", "B" }, UseDefaults: false)
            .WithXAxisStyle<int, int, string>(AxisType: StyleParam.AxisType.Category, AutoTickAngles: candidates)
            .WithYAxisStyle<int, int, int>(AutoTickAngles: candidates);

        using var layout = RenderSection(chart, "layout");
        foreach (var axis in new[] { "xaxis", "yaxis" })
        {
            var actual = layout.RootElement.GetProperty(axis).GetProperty("autotickangles");
            Assert.Equal(expected, actual.EnumerateArray().Select(a => a.GetDouble()));
        }
    }

    [Fact]
    public void SankeyWrapperAcceptsSingleAndPerLinkHoverColorsAndKeepsOmission()
    {
        GenericChart Sankey(Optional<Color> hover = default) => Chart.Sankey<int, string>(
            new[] { "A", "B", "C" }, new[] { (0, 2), (1, 2) }, new[] { 2, 3 },
            UseDefaults: false, LinkHoverColor: hover);

        var colors = new[] { "red", "blue" };
        using var scalar = RenderSection(Sankey(Color.fromString("gold")), "data");
        using var array = RenderSection(Sankey(Color.fromColors(colors.Select(Color.fromString))), "data");
        using var omitted = RenderSection(Sankey(), "data");

        Assert.Equal("gold", scalar.RootElement[0].GetProperty("link").GetProperty("hovercolor").GetString());
        Assert.Equal(colors, array.RootElement[0].GetProperty("link").GetProperty("hovercolor").EnumerateArray().Select(c => c.GetString()));
        Assert.False(omitted.RootElement[0].GetProperty("link").TryGetProperty("hovercolor", out _));
    }
}
