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

    private static GenericChart Raw() => Cone().WithConeRawSizeMode();
    private static GenericChart Fractional() => Cone().WithConeRawSizeMode(0.625);
    private static GenericChart OmitAfterFractional() => Fractional().WithConeRawSizeMode();

    // Expected sections were rendered from these C# fixtures by generate-chart-markup.fsx.
    [Fact]
    public void OptionalDoubleCanBeOmittedOrPassedNormally()
    {
        TestUtils.ChartGeneratedSectionEquals(Cone(), ChartMarkupSection.Data,
            """var data = [{"type":"cone","x":[0,0],"y":[0,2],"z":[0,0],"u":[1,2],"v":[0,0],"w":[0,0],"sizemode":"absolute"}];""");
        TestUtils.ChartGeneratedSectionEquals(Raw(), ChartMarkupSection.Data,
            """var data = [{"type":"cone","x":[0,0],"y":[0,2],"z":[0,0],"u":[1,2],"v":[0,0],"w":[0,0],"sizemode":"raw"}];""");
        const string fractional = """var data = [{"type":"cone","x":[0,0],"y":[0,2],"z":[0,0],"u":[1,2],"v":[0,0],"w":[0,0],"sizemode":"raw","sizeref":0.625}];""";
        TestUtils.ChartGeneratedSectionEquals(Fractional(), ChartMarkupSection.Data, fractional);
        TestUtils.ChartGeneratedSectionEquals(OmitAfterFractional(), ChartMarkupSection.Data, fractional);
    }
}
