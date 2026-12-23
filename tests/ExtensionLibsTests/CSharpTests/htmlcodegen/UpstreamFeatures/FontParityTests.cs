using System.Linq;
using Microsoft.FSharp.Core;
using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.UpstreamFeatures;

public class FontParityTests
{
    private static GenericChart Labels(Font font, string[] labels)
    {
        var chart = Chart.Scatter<int, int, string>(Enumerable.Range(1, labels.Length), Enumerable.Repeat(1, labels.Length),
            StyleParam.Mode.Text, MultiText: labels, UseDefaults: false);
        var trace = GenericChart.getTraces(chart).Single();
        TraceStyle.TextLabel<string, Trace>(null, null, null, null, null, null, null, null, null, null, null,
            FSharpOption<Font>.Some(font)).Invoke(trace);
        return chart;
    }

    private static GenericChart Weight()
    {
        var font = Font.init(StyleParam.FontFamily.Arial, 20.0, Color.fromString("purple"));
        Assert.Same(font, font.WithWeights(new[] { StyleParam.FontWeight.Normal, StyleParam.FontWeight.Bold }));
        font.WithWeightSource("account:grid:weights");
        return Labels(font, new[] { "first", "second" }).WithLegendStyle(Font: new Font().WithWeight(StyleParam.FontWeight.Bold));
    }

    private static GenericChart Style()
    {
        var font = new Font().WithWeight(StyleParam.FontWeight.Bold);
        Assert.Same(font, font.WithStyles(new[] { StyleParam.FontStyle.Normal, StyleParam.FontStyle.Italic }));
        font.WithStyleSource("account:grid:styles");
        return Labels(font, new[] { "first", "second" }).WithLegendStyle(Font: new Font().WithStyle(StyleParam.FontStyle.Italic));
    }

    private static GenericChart Variant()
    {
        var font = new Font().WithWeight(StyleParam.FontWeight.Bold);
        Assert.Same(font, font.WithVariants(new[] { StyleParam.FontVariant.Normal, StyleParam.FontVariant.SmallCaps, StyleParam.FontVariant.AllSmallCaps, StyleParam.FontVariant.AllPetiteCaps, StyleParam.FontVariant.PetiteCaps, StyleParam.FontVariant.Unicase }));
        font.WithVariantSource("account:grid:variants");
        return Labels(font, new[] { "normal", "small caps", "all small caps", "all petite caps", "petite caps", "unicase" })
            .WithLegendStyle(Font: new Font().WithVariant(StyleParam.FontVariant.SmallCaps));
    }

    private static GenericChart Families()
    {
        var font = Font.init(StyleParam.FontFamily.Arial, 20.0, null);
        Assert.Same(font, font.WithFamilies(new[] { StyleParam.FontFamily.Courier_New, StyleParam.FontFamily.NewCustom("serif") }));
        font.WithFamilySource("account:grid:family");
        var chart = Chart.Scatter3D<int, int, int, string>(new[] { 1, 2 }, new[] { 1, 2 }, new[] { 1, 2 },
            StyleParam.Mode.Text, MultiText: new[] { "one", "two" }, UseDefaults: false);
        TraceStyle.TextLabel<string, Trace>(null, null, null, null, null, null, null, null, null, null, null,
            FSharpOption<Font>.Some(font)).Invoke(GenericChart.getTraces(chart).Single());
        return chart;
    }

    // Full sections rendered from these C# builders with generate-chart-markup.fsx.
    [Fact]
    public void Plotly232WeightUsesOrdinaryScalarAndPerPointFontCalls()
    {
        var chart = Weight();
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":["normal","bold"],"weightsrc":"account:grid:weights"}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"weight":"bold"}}};""");
    }

    [Fact]
    public void Plotly232StyleUsesOrdinaryScalarAndPerPointFontCalls()
    {
        var chart = Style();
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"weight":"bold","style":["normal","italic"],"stylesrc":"account:grid:styles"}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"style":"italic"}}};""");
    }

    [Fact]
    public void Plotly232VariantUsesOrdinaryScalarAndPerPointFontCalls()
    {
        var chart = Variant();
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6],"y":[1,1,1,1,1,1],"text":["normal","small caps","all small caps","all petite caps","petite caps","unicase"],"marker":{},"line":{},"textfont":{"weight":"bold","variant":["normal","small-caps","all-small-caps","all-petite-caps","petite-caps","unicase"],"variantsrc":"account:grid:variants"}}];""");
        TestUtils.ChartGeneratedSectionEquals(chart, ChartMarkupSection.Layout,
            """var layout = {"legend":{"font":{"variant":"small-caps"}}};""");
    }

    [Fact]
    public void Plotly232FamiliesReachScatter3dText()
    {
        TestUtils.ChartGeneratedSectionEquals(Families(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter3d","mode":"text","x":[1,2],"y":[1,2],"z":[1,2],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":["Courier New","serif"],"size":20.0,"familysrc":"account:grid:family"}}];""");
    }
}