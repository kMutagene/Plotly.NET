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
    private static JsonDocument RenderSection(GenericChart chart, string section) =>
        JsonDocument.Parse(Regex.Match(GenericChart.toChartHTML(chart), $@"var {section} = (.*?);").Groups[1].Value);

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

    [Fact]
    public void OriginalPositionalMarkerInitStillWritesIntegerCornerRadius()
    {
        var marker = Marker.init(
            default, default, default, default, default, default,
            default, default, default, default, default, default,
            /* CornerRadius */ 7, default, default, default, default, default,
            default, default, default, default, default, default,
            default, default, default, default, default, default,
            default, default, default, default);

        var chart = Chart.Column<int, string, string>(new[] { 2, 3 }, Keys: new[] { "A", "B" },
            Marker: marker, UseDefaults: false);
        using var data = RenderSection(chart, "data");
        var radius = data.RootElement[0].GetProperty("marker").GetProperty("cornerradius");
        Assert.Equal(JsonValueKind.Number, radius.ValueKind);
        Assert.Equal(7, radius.GetInt32());
    }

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
