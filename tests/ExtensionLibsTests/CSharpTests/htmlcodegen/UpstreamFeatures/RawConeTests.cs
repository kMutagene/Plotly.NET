using System.Text.Json;
using Plotly.NET;
using Plotly.NET.CSharp;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class RawConeTests
{
    private static GenericChart Cone() => Chart.Cone<int, int, int, int, int, int, string>(
        new[] { 0, 0 }, new[] { 0, 2 }, new[] { 0, 0 }, new[] { 1, 2 }, new[] { 0, 0 }, new[] { 0, 0 },
        SizeMode: StyleParam.ConeSizeMode.Absolute, UseDefaults: false);

    private static JsonElement Trace(GenericChart chart)
    {
        using var doc = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        return doc.RootElement.GetProperty("data")[0].Clone();
    }

    [Fact]
    public void OptionalDoubleCanBeOmittedOrPassedNormally()
    {
        Assert.Equal("absolute", Trace(Cone()).GetProperty("sizemode").GetString());
        var omitted = Trace(Cone().WithConeRawSizeMode());
        Assert.Equal("raw", omitted.GetProperty("sizemode").GetString());
        Assert.False(omitted.TryGetProperty("sizeref", out _));
        Assert.Equal(0.625, Trace(Cone().WithConeRawSizeMode(0.625)).GetProperty("sizeref").GetDouble());
        Assert.Equal(0.625, Trace(Cone().WithConeRawSizeMode(0.625).WithConeRawSizeMode()).GetProperty("sizeref").GetDouble());
    }
}
