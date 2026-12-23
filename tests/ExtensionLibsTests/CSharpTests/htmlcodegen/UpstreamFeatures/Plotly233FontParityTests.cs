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
    private static GenericChart Labels(Font font, params string[] labels)
    {
        var chart = Chart.Scatter<int, int, string>(Enumerable.Range(1, labels.Length), Enumerable.Repeat(1, labels.Length),
            StyleParam.Mode.Text, MultiText: labels, UseDefaults: false);
        var trace = GenericChart.getTraces(chart).Single();
        TraceStyle.TextLabel<string, Trace>(null, null, null, null, null, null, null, null, null, null, null,
            FSharpOption<Font>.Some(font)).Invoke(trace);
        return chart;
    }

    private static JToken Weights(GenericChart chart) => JObject.Parse(GenericChart.toFigureJson(chart),
        new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error })["data"]![0]!["textfont"]!["weight"]!;

    private static GenericChart NumericWeights(Font font)
    {
        Assert.Same(font, font.WithNumericWeights(new[] { 1, 1000 }));
        return Labels(font, "first", "second");
    }

    private static GenericChart MixedWeights(Font font)
    {
        Assert.Same(font, font.WithWeightValues(new[] {
            StyleParam.FontWeightValue.NewNamed(StyleParam.FontWeight.Bold), StyleParam.FontWeightValue.NewNumeric(537)
        }));
        return Labels(font, "first", "second").WithLegendStyle(Font: new Font().WithNumericWeight(617));
    }

    private static GenericChart Shadow()
    {
        var font = new Font().WithNumericWeight(537);
        Assert.Same(font, font.WithShadows(new[] { "none", "1px 2px 3px red", "auto" }));
        Assert.Same(font, font.WithShadowSource("account:grid:shadow"));
        return Labels(font, "No shadow", "Red shadow", "Contrast shadow")
            .WithLegendStyle(Font: new Font().WithShadow("1px 2px 3px red, 0px 0px 2px blue"));
    }

    private static GenericChart LinePosition()
    {
        var font = new Font().WithNumericWeight(537);
        Assert.Same(font, font.WithLinePositions(new[] { StyleParam.FontLinePosition.None, StyleParam.FontLinePosition.Under, StyleParam.FontLinePosition.Over, StyleParam.FontLinePosition.Through, StyleParam.FontLinePosition.UnderOver, StyleParam.FontLinePosition.UnderThrough, StyleParam.FontLinePosition.OverThrough, StyleParam.FontLinePosition.UnderOverThrough }));
        Assert.Same(font, font.WithLinePositionSource("account:grid:lineposition"));
        return Labels(font, "No line", "Under", "Over", "Through", "Under and over", "Under and through", "Over and through", "All lines")
            .WithLegendStyle(Font: new Font().WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough));
    }

    private static GenericChart TextCase()
    {
        var font = new Font().WithNumericWeight(537);
        Assert.Same(font, font.WithTextCases(new[] { StyleParam.FontTextCase.Normal, StyleParam.FontTextCase.WordCaps, StyleParam.FontTextCase.Upper, StyleParam.FontTextCase.Lower }));
        Assert.Same(font, font.WithTextCaseSource("account:grid:textcase"));
        return Labels(font, "MiXeD original", "two words", "Make Upper", "Make Lower")
            .WithLegendStyle(Font: new Font().WithTextCase(StyleParam.FontTextCase.Upper));
    }

    // Full sections rendered from these C# builders with generate-chart-markup.fsx.
    [Fact]
    public void Plotly233NumericAndMixedWeightsSerializeWithoutChangingLegacyWeightCalls()
    {
        var font = new Font().WithWeight(StyleParam.FontWeight.Normal);
        TestUtils.ChartGeneratedSectionEquals(NumericWeights(font), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"weight":[1,1000]}}];""");
        var chart = MixedWeights(font);
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"weight":["bold",537]}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"weight":617}}};""");
        var weights = Weights(chart);
        Assert.Equal(new[] { JTokenType.String, JTokenType.Integer }, weights.Select(value => value.Type));
        Assert.Throws<System.ArgumentException>(() => font.WithNumericWeights(new[] { 300, 1001 }));
        Assert.True(JToken.DeepEquals(weights, Weights(chart)));
    }

    [Fact]
    public void Plotly233ShadowUsesOrdinaryScalarArrayAndSourceCalls()
    {
        var chart = Shadow();
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3],"y":[1,1,1],"text":["No shadow","Red shadow","Contrast shadow"],"marker":{},"line":{},"textfont":{"weight":537,"shadow":["none","1px 2px 3px red","auto"],"shadowsrc":"account:grid:shadow"}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"shadow":"1px 2px 3px red, 0px 0px 2px blue"}}};""");
    }

    [Fact]
    public void Plotly233LinePositionUsesOrdinaryScalarArrayAndSourceCalls()
    {
        var chart = LinePosition();
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6,7,8],"y":[1,1,1,1,1,1,1,1],"text":["No line","Under","Over","Through","Under and over","Under and through","Over and through","All lines"],"marker":{},"line":{},"textfont":{"weight":537,"lineposition":["none","under","over","through","under+over","under+through","over+through","under+over+through"],"linepositionsrc":"account:grid:lineposition"}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"lineposition":"under+over+through"}}};""");
    }

    [Fact]
    public void Plotly233TextCaseUsesOrdinaryScalarArrayAndSourceCalls()
    {
        var chart = TextCase();
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4],"y":[1,1,1,1],"text":["MiXeD original","two words","Make Upper","Make Lower"],"marker":{},"line":{},"textfont":{"weight":537,"textcase":["normal","word caps","upper","lower"],"textcasesrc":"account:grid:textcase"}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"textcase":"upper"}}};""");
    }
}
