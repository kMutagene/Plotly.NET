using System;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.FSharp.Core;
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

    // The 2.28 arities are intentional: F# optional syntax alone does not let C# omit an argument.
    [Theory]
    [InlineData(typeof(Plotly.NET.Chart), "withLayoutStyle", 74, "BarCornerRadius")]
    [InlineData(typeof(Plotly.NET.Chart), "withMarkerStyle", 34, "BarCornerRadius")]
    [InlineData(typeof(Plotly.NET.Layout), "init", 74, "BarCornerRadius")]
    [InlineData(typeof(Plotly.NET.Layout), "style", 74, "BarCornerRadius")]
    [InlineData(typeof(Marker), "init", 34, "BarCornerRadius")]
    [InlineData(typeof(Marker), "style", 34, "BarCornerRadius")]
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
}
