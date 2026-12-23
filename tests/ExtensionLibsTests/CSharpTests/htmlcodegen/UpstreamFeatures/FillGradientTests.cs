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

    private static GenericChart GradientLine()
    {
        var gradient = FillGradient.style(Stop: 1.75).Invoke(
            FillGradient.init(Type: StyleParam.GradientType.Horizontal, ColorScale: StyleParam.Colorscale.Viridis, Start: 0.25));
        return FilledLine().WithFillGradient(gradient);
    }

    private static GenericChart EmptyGradientLine() => FilledLine().WithFillGradient(FillGradient.init());

    private static GenericChart ExplicitNoneLine() =>
        FilledLine().WithFillGradient(FillGradient.init(Type: StyleParam.GradientType.None));

    private static GenericChart StyledWebGlLine() =>
        FilledLine(webGl: true).WithFillGradient(FillGradient.init(Type: StyleParam.GradientType.Vertical));

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void GradientInitAndStyleHaveOmittableCSharpArguments()
    {
        TestUtils.ChartGeneratedSectionEquals(FilledLine(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"lines","x":[0,1,2],"y":[2,4,3],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red"}];""");
        TestUtils.ChartGeneratedSectionEquals(GradientLine(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"lines","x":[0,1,2],"y":[2,4,3],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillgradient":{"type":"horizontal","colorscale":"Viridis","start":0.25,"stop":1.75}}];""");
    }

    [Fact]
    public void EmptyGradientAndExplicitNoneAreDistinct()
    {
        TestUtils.ChartGeneratedSectionEquals(EmptyGradientLine(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"lines","x":[0,1,2],"y":[2,4,3],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillgradient":{}}];""");
        TestUtils.ChartGeneratedSectionEquals(ExplicitNoneLine(), ChartMarkupSection.Data,
            """var data = [{"type":"scatter","mode":"lines","x":[0,1,2],"y":[2,4,3],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillgradient":{"type":"none"}}];""");
    }

    [Fact]
    public void WebGlTraceIsUnchanged()
    {
        const string expected = """var data = [{"type":"scattergl","mode":"lines","x":[0,1,2],"y":[2,4,3],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red"}];""";
        TestUtils.ChartGeneratedSectionEquals(FilledLine(webGl: true), ChartMarkupSection.Data, expected);
        TestUtils.ChartGeneratedSectionEquals(StyledWebGlLine(), ChartMarkupSection.Data, expected);
    }
}
