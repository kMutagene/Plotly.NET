using System;
using System.Text.Json;
using Plotly.NET;
using Plotly.NET.CSharp;
using Plotly.NET.TraceObjects;
using Xunit;
using Chart = Plotly.NET.CSharp.Chart;

namespace CSharp.Tests.HtmlCodegen.UpstreamFeatures;

public class FillGradientTests
{
    private static GenericChart FilledLine(bool webGl = false) =>
        Chart.Line<int, int, string>(new[] { 0, 1, 2 }, new[] { 2, 4, 3 }, Fill: StyleParam.Fill.ToZero_y,
            FillColor: Color.fromString("red"), UseWebGL: webGl, UseDefaults: false);

    private static JsonElement TraceJson(GenericChart chart)
    {
        using var doc = JsonDocument.Parse(GenericChart.toFigureJson(chart));
        return doc.RootElement.GetProperty("data")[0].Clone();
    }

    [Fact]
    public void GradientInitAndStyleHaveOmittableCSharpArguments()
    {
        var gradient = FillGradient.style(Stop: 1.75).Invoke(
            FillGradient.init(Type: StyleParam.GradientType.Horizontal, ColorScale: StyleParam.Colorscale.Viridis, Start: 0.25));
        var old = TraceJson(FilledLine());
        var styled = TraceJson(FilledLine().WithFillGradient(gradient));
        var fill = styled.GetProperty("fillgradient");
        Assert.Equal("horizontal", fill.GetProperty("type").GetString());
        Assert.Equal("Viridis", fill.GetProperty("colorscale").GetString());
        Assert.Equal(0.25, fill.GetProperty("start").GetDouble());
        Assert.Equal(1.75, fill.GetProperty("stop").GetDouble());
        Assert.Equal(old.GetProperty("fill").GetString(), styled.GetProperty("fill").GetString());
        Assert.Equal(old.GetProperty("fillcolor").GetString(), styled.GetProperty("fillcolor").GetString());
        Assert.False(old.TryGetProperty("fillgradient", out _));
    }

    [Fact]
    public void EmptyGradientAndExplicitNoneAreDistinct()
    {
        var empty = TraceJson(FilledLine().WithFillGradient(FillGradient.init()));
        Assert.Empty(empty.GetProperty("fillgradient").EnumerateObject());
        var none = TraceJson(FilledLine().WithFillGradient(FillGradient.init(Type: StyleParam.GradientType.None)));
        Assert.Equal("none", none.GetProperty("fillgradient").GetProperty("type").GetString());
    }

    [Fact]
    public void WebGlTraceIsUnchanged()
    {
        var old = TraceJson(FilledLine(webGl: true));
        var styled = TraceJson(FilledLine(webGl: true).WithFillGradient(FillGradient.init(Type: StyleParam.GradientType.Vertical)));
        Assert.Equal("scattergl", old.GetProperty("type").GetString());
        Assert.Equal(old.GetRawText(), styled.GetRawText());
    }
}
