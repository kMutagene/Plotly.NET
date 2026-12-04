using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.FSharp.Core;
using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.LayoutObjects;
using Plotly.NET.TraceObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class PlotlyJS229Tests
{
    // The 2.28 arities are intentional: F# optional syntax alone does not let C# omit an argument.
    [Theory]
    [InlineData(typeof(Plotly.NET.Chart), "withLayoutStyle", 74, "BarCornerRadius")]
    [InlineData(typeof(Plotly.NET.Chart), "withMarkerStyle", 34, "BarCornerRadius")]
    [InlineData(typeof(Plotly.NET.Chart), "withXAxisStyle", 30, "AutoTickAngles")]
    [InlineData(typeof(Plotly.NET.Chart), "withYAxisStyle", 32, "AutoTickAngles")]
    [InlineData(typeof(Plotly.NET.ChartDomain_Relations.Chart), "Sankey", 22, "LinkHoverColor")]
    [InlineData(typeof(Plotly.NET.Layout), "init", 74, "BarCornerRadius")]
    [InlineData(typeof(Plotly.NET.Layout), "style", 74, "BarCornerRadius")]
    [InlineData(typeof(LinearAxis), "init", 87, "AutoTickAngles")]
    [InlineData(typeof(LinearAxis), "initCategorical", 79, "AutoTickAngles")]
    [InlineData(typeof(LinearAxis), "style", 104, "AutoTickAngles")]
    [InlineData(typeof(RadialAxis), "init", 51, "AutoTickAngles")]
    [InlineData(typeof(RadialAxis), "style", 51, "AutoTickAngles")]
    [InlineData(typeof(Marker), "init", 34, "BarCornerRadius")]
    [InlineData(typeof(Marker), "style", 34, "BarCornerRadius")]
    [InlineData(typeof(SankeyLinks), "init", 18, "HoverColor")]
    [InlineData(typeof(SankeyLinks), "style", 18, "HoverColor")]
    [InlineData(typeof(TraceStyle), "Marker", 34, "BarCornerRadius")]
    public void CSharpCanOmitTheNewCoreParameter(Type owner, string methodName, int oldArity, string parameterName)
    {
        var parameter = Assert.Single(
            from method in owner.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            where method.Name == methodName
            let parameters = method.GetParameters()
            where parameters.Length == oldArity + 1 && parameters[oldArity].Name == parameterName
            select parameters[oldArity]);

        Assert.Equal(typeof(FSharpOption<>), parameter.ParameterType.GetGenericTypeDefinition());
        Assert.True(parameter.IsOptional);
        Assert.True(parameter.HasDefaultValue);
        Assert.Null(parameter.RawDefaultValue); // FSharpOption<T>.None
    }

    private static GenericChart LegacyMarkerColumn()
    {
        var marker = Marker.init(
            default, default, default, default, default, default,
            default, default, default, default, default, default,
            /* CornerRadius */ 7, default, default, default, default, default,
            default, default, default, default, default, default,
            default, default, default, default, default, default,
            default, default, default, default);

        return Chart.Column<int, string, string>(new[] { 2, 3 }, Keys: new[] { "A", "B" },
            Marker: marker, UseDefaults: false);
    }

    private static GenericChart TypedMarkerColumn()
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
        return Chart.Column<int, string, string>(new[] { 2, 3 }, Keys: new[] { "A", "B" },
            Marker: marker, UseDefaults: false);
    }

    private static GenericChart FractionalAngleColumn()
    {
        IEnumerable<double> candidates = new double[] { 30.5, 0, -45.25 }.Select(v => v);
        return Chart.Column<int, string, string>(new[] { 2, 3 }, Keys: new[] { "A", "B" }, UseDefaults: false)
            .WithXAxisStyle<int, int, string>(AxisType: StyleParam.AxisType.Category, AutoTickAngles: candidates)
            .WithYAxisStyle<int, int, int>(AutoTickAngles: candidates);
    }

    private static GenericChart Sankey(Optional<Color> hover = default) => Chart.Sankey<int, string>(
        new[] { "A", "B", "C" }, new[] { (0, 2), (1, 2) }, new[] { 2, 3 },
        UseDefaults: false, LinkHoverColor: hover);

    private static GenericChart SankeyWithSingleHoverColor() => Sankey(Color.fromString("gold"));

    private static GenericChart SankeyWithPerLinkHoverColors() =>
        Sankey(Color.fromColors(new[] { "red", "blue" }.Select(Color.fromString)));

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void OriginalPositionalMarkerInitStillWritesIntegerCornerRadius()
    {
        TestUtils.ChartGeneratedSectionEquals(LegacyMarkerColumn(), ChartMarkupSection.Data,
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"cornerradius":7,"pattern":{}}}];""");
    }

    [Fact]
    public void ColumnWrapperAcceptsTypedMarkerRadius()
    {
        TestUtils.ChartGeneratedSectionEquals(TypedMarkerColumn(), ChartMarkupSection.Data,
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"cornerradius":"12.5%","pattern":{}}}];""");
    }

    [Fact]
    public void CartesianWrappersAcceptEnumerableFractionalAnglesInOrder()
    {
        TestUtils.ChartGeneratedSectionEquals(FractionalAngleColumn(), ChartMarkupSection.Layout,
            """var layout = {"xaxis":{"title":{},"type":"category","autotickangles":[30.5,0.0,-45.25]},"yaxis":{"title":{},"autotickangles":[30.5,0.0,-45.25]}};""");
    }

    [Fact]
    public void SankeyWrapperAcceptsSingleAndPerLinkHoverColors()
    {
        TestUtils.ChartGeneratedSectionEquals(SankeyWithSingleHoverColor(), ChartMarkupSection.Data,
            """var data = [{"type":"sankey","node":{"label":["A","B","C"],"line":{}},"link":{"line":{},"source":[0,1],"target":[2,2],"value":[2,3],"hovercolor":"gold"}}];""");
        TestUtils.ChartGeneratedSectionEquals(SankeyWithPerLinkHoverColors(), ChartMarkupSection.Data,
            """var data = [{"type":"sankey","node":{"label":["A","B","C"],"line":{}},"link":{"line":{},"source":[0,1],"target":[2,2],"value":[2,3],"hovercolor":["red","blue"]}}];""");
    }

    [Fact]
    public void SankeyWrapperKeepsHoverColorOmitted()
    {
        // Omit the new argument at the call site and require an absent key, not a JSON null.
        var chart = Chart.Sankey<int, string>(new[] { "A", "B", "C" }, new[] { (0, 2), (1, 2) },
            new[] { 2, 3 }, UseDefaults: false);
        foreach (var render in new Func<GenericChart, string>[] { GenericChart.toChartHTML, GenericChart.toEmbeddedHTML })
        {
            var match = Regex.Match(render(chart), @"var data = (.*?);");
            Assert.True(match.Success, "Generated HTML contains chart data.");
            using var data = JsonDocument.Parse(match.Groups[1].Value);
            Assert.False(data.RootElement[0].GetProperty("link").TryGetProperty("hovercolor", out _));
        }
    }
}
