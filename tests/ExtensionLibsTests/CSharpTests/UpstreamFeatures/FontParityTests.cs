#nullable enable

using System.Linq;
using Microsoft.FSharp.Core;
using Newtonsoft.Json.Linq;
using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.UpstreamFeatures;

public class Plotly233FontParityTests
{
    private static GenericChart Labels(Font font)
    {
        var chart = Chart.Scatter<int, int, string>(new[] { 1, 2 }, new[] { 1, 1 }, StyleParam.Mode.Text,
            MultiText: new[] { "first", "second" }, UseDefaults: false);
        var trace = GenericChart.getTraces(chart).Single();
        TraceStyle.TextLabel<string, Trace>(null, null, null, null, null, null, null, null, null, null, null,
            FSharpOption<Font>.Some(font)).Invoke(trace);
        return chart;
    }

    private static JToken Figure(GenericChart chart) => JObject.Parse(GenericChart.toFigureJson(chart));

    [Fact]
    public void Plotly233NumericAndMixedWeightsSerializeWithoutChangingLegacyWeightCalls()
    {
        var font = new Font().WithWeight(StyleParam.FontWeight.Normal);
        Assert.Same(font, font.WithNumericWeights(new[] { 1, 1000 }));
        Assert.Equal(new[] { 1, 1000 }, Figure(Labels(font))["data"]![0]!["textfont"]!["weight"]!.Values<int>());
        Assert.Same(font, font.WithWeightValues(new[] {
            StyleParam.FontWeightValue.NewNamed(StyleParam.FontWeight.Bold), StyleParam.FontWeightValue.NewNumeric(537)
        }));
        var chart = Labels(font).WithLegendStyle(Font: new Font().WithNumericWeight(617));
        var weights = Figure(chart)["data"]![0]!["textfont"]!["weight"]!;
        Assert.Equal(JTokenType.String, weights[0]!.Type);
        Assert.Equal("bold", (string?)weights[0]);
        Assert.Equal(JTokenType.Integer, weights[1]!.Type);
        Assert.Equal(537, (int)weights[1]!);
        Assert.Equal(617, (int)Figure(chart)["layout"]!["legend"]!["font"]!["weight"]!);
        Assert.Throws<System.ArgumentException>(() => font.WithNumericWeights(new[] { 300, 1001 }));
        Assert.True(JToken.DeepEquals(weights, Figure(chart)["data"]![0]!["textfont"]!["weight"]));
    }

    [Fact]
    public void Plotly233ShadowUsesOrdinaryScalarArrayAndSourceCalls()
    {
        var font = new Font().WithNumericWeight(537);
        Assert.Same(font, font.WithShadows(new[] { "none", "1px 2px 3px red", "auto" }));
        Assert.Same(font, font.WithShadowSource("account:grid:shadow"));
        var chart = Labels(font).WithLegendStyle(Font: new Font().WithShadow("1px 2px 3px red, 0px 0px 2px blue"));
        var figure = Figure(chart);
        var text = figure["data"]![0]!["textfont"]!;
        Assert.Equal(new[] { "none", "1px 2px 3px red", "auto" }, text["shadow"]!.Values<string>());
        Assert.Equal("account:grid:shadow", (string?)text["shadowsrc"]);
        Assert.Equal(537, (int)text["weight"]!);
        Assert.Equal("1px 2px 3px red, 0px 0px 2px blue", (string?)figure["layout"]!["legend"]!["font"]!["shadow"]);
    }

    [Fact]
    public void Plotly233LinePositionUsesOrdinaryScalarArrayAndSourceCalls()
    {
        var font = new Font().WithNumericWeight(537);
        Assert.Same(font, font.WithLinePositions(new[] { StyleParam.FontLinePosition.None, StyleParam.FontLinePosition.Under, StyleParam.FontLinePosition.Over, StyleParam.FontLinePosition.Through, StyleParam.FontLinePosition.UnderOver, StyleParam.FontLinePosition.UnderThrough, StyleParam.FontLinePosition.OverThrough, StyleParam.FontLinePosition.UnderOverThrough }));
        Assert.Same(font, font.WithLinePositionSource("account:grid:lineposition"));
        var chart = Labels(font).WithLegendStyle(Font: new Font().WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough));
        var figure = Figure(chart);
        var text = figure["data"]![0]!["textfont"]!;
        Assert.Equal(new[] { "none", "under", "over", "through", "under+over", "under+through", "over+through", "under+over+through" }, text["lineposition"]!.Values<string>());
        Assert.Equal("account:grid:lineposition", (string?)text["linepositionsrc"]);
        Assert.Equal(537, (int)text["weight"]!);
        Assert.Equal("under+over+through", (string?)figure["layout"]!["legend"]!["font"]!["lineposition"]);
    }

    [Fact]
    public void Plotly233TextCaseUsesOrdinaryScalarArrayAndSourceCalls()
    {
        var font = new Font().WithNumericWeight(537);
        Assert.Same(font, font.WithTextCases(new[] { StyleParam.FontTextCase.Normal, StyleParam.FontTextCase.WordCaps, StyleParam.FontTextCase.Upper, StyleParam.FontTextCase.Lower }));
        Assert.Same(font, font.WithTextCaseSource("account:grid:textcase"));
        var chart = Labels(font).WithLegendStyle(Font: new Font().WithTextCase(StyleParam.FontTextCase.Upper));
        var figure = Figure(chart);
        var text = figure["data"]![0]!["textfont"]!;
        Assert.Equal(new[] { "normal", "word caps", "upper", "lower" }, text["textcase"]!.Values<string>());
        Assert.Equal("account:grid:textcase", (string?)text["textcasesrc"]);
        Assert.Equal(537, (int)text["weight"]!);
        Assert.Equal("upper", (string?)figure["layout"]!["legend"]!["font"]!["textcase"]);
    }
}
