#nullable enable

using System.Linq;
using Microsoft.FSharp.Core;
using Newtonsoft.Json.Linq;
using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.UpstreamFeatures;

public class FontParityTests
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
    public void Plotly232WeightUsesOrdinaryScalarAndPerPointFontCalls()
    {
        var font = Font.init(StyleParam.FontFamily.Arial, 20.0, Color.fromString("purple"));
        Assert.Same(font, font.WithWeights(new[] { StyleParam.FontWeight.Normal, StyleParam.FontWeight.Bold }));
        font.WithWeightSource("account:grid:weights");
        var figure = Figure(Labels(font).WithLegendStyle(Font: new Font().WithWeight(StyleParam.FontWeight.Bold)));
        var text = figure["data"]![0]!["textfont"]!;
        Assert.Equal(new[] { "normal", "bold" }, text["weight"]!.Values<string>());
        Assert.Equal("account:grid:weights", (string?)text["weightsrc"]);
        Assert.Equal("Arial", (string?)text["family"]);
        Assert.Equal("bold", (string?)figure["layout"]!["legend"]!["font"]!["weight"]);
    }

    [Fact]
    public void Plotly232StyleUsesOrdinaryScalarAndPerPointFontCalls()
    {
        var font = new Font().WithWeight(StyleParam.FontWeight.Bold);
        Assert.Same(font, font.WithStyles(new[] { StyleParam.FontStyle.Normal, StyleParam.FontStyle.Italic }));
        font.WithStyleSource("account:grid:styles");
        var figure = Figure(Labels(font).WithLegendStyle(Font: new Font().WithStyle(StyleParam.FontStyle.Italic)));
        var text = figure["data"]![0]!["textfont"]!;
        Assert.Equal(new[] { "normal", "italic" }, text["style"]!.Values<string>());
        Assert.Equal("account:grid:styles", (string?)text["stylesrc"]);
        Assert.Equal("bold", (string?)text["weight"]);
        Assert.Equal("italic", (string?)figure["layout"]!["legend"]!["font"]!["style"]);
    }

    [Fact]
    public void Plotly232VariantUsesOrdinaryScalarAndPerPointFontCalls()
    {
        var font = new Font().WithWeight(StyleParam.FontWeight.Bold);
        Assert.Same(font, font.WithVariants(new[] { StyleParam.FontVariant.Normal, StyleParam.FontVariant.SmallCaps, StyleParam.FontVariant.AllSmallCaps, StyleParam.FontVariant.AllPetiteCaps, StyleParam.FontVariant.PetiteCaps, StyleParam.FontVariant.Unicase }));
        font.WithVariantSource("account:grid:variants");
        var figure = Figure(Labels(font).WithLegendStyle(Font: new Font().WithVariant(StyleParam.FontVariant.SmallCaps)));
        var text = figure["data"]![0]!["textfont"]!;
        Assert.Equal(new[] { "normal", "small-caps", "all-small-caps", "all-petite-caps", "petite-caps", "unicase" }, text["variant"]!.Values<string>());
        Assert.Equal("account:grid:variants", (string?)text["variantsrc"]);
        Assert.Equal("bold", (string?)text["weight"]);
        Assert.Equal("small-caps", (string?)figure["layout"]!["legend"]!["font"]!["variant"]);
    }

    [Fact]
    public void Plotly232FamiliesReachScatter3dText()
    {
        var font = Font.init(StyleParam.FontFamily.Arial, 20.0, null);
        Assert.Same(font, font.WithFamilies(new[] { StyleParam.FontFamily.Courier_New, StyleParam.FontFamily.NewCustom("serif") }));
        font.WithFamilySource("account:grid:family");
        var chart = Chart.Scatter3D<int, int, int, string>(new[] { 1, 2 }, new[] { 1, 2 }, new[] { 1, 2 },
            StyleParam.Mode.Text, MultiText: new[] { "one", "two" }, UseDefaults: false);
        TraceStyle.TextLabel<string, Trace>(null, null, null, null, null, null, null, null, null, null, null,
            FSharpOption<Font>.Some(font)).Invoke(GenericChart.getTraces(chart).Single());
        var trace = Figure(chart)["data"]![0]!;
        Assert.Equal("scatter3d", (string?)trace["type"]);
        Assert.Equal(new[] { "Courier New", "serif" }, trace["textfont"]!["family"]!.Values<string>());
        Assert.Equal("account:grid:family", (string?)trace["textfont"]!["familysrc"]);
    }
}
