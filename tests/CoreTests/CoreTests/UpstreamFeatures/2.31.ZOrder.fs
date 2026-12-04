module CoreTests.UpstreamFeatures.PlotlyJS_2_31_ZOrder

open Expecto
open Newtonsoft.Json.Linq
open TestUtils.HtmlCodegen
open Plotly.NET
open PlotlyJS_2_31_ZOrder_TestCharts

// This matrix checks the token type and omission for each low-level wire trace kind.
let private data chart = (JObject.Parse(GenericChart.toFigureJson chart)).["data"]

[<Tests>]
let tests =
    testList "Plotly.js 2.31 SVG stacking" [
        testCase "only the fifteen schema-listed wire types accept zorder" (fun () ->
            let supported = [
                "bar"; "box"; "candlestick"; "carpet"; "contour"; "contourcarpet"; "funnel"; "heatmap"
                "histogram"; "image"; "ohlc"; "scatter"; "scattercarpet"; "violin"; "waterfall"
            ]
            let unsupported = [ "scattergl"; "scatter3d"; "scatterpolar"; "heatmapgl"; "histogram2d"; "histogram2dcontour"; "splom"; "pie" ]
            for kind in supported @ unsupported do
                let trace = Trace(kind) |> Trace2DStyle.SetZOrder(0)
                let value = (data (GenericChart.ofTraceObject false trace)).[0].["zorder"]
                if List.contains kind supported then
                    Expect.equal (value.Type, int value) (JTokenType.Integer, 0) $"{kind} writes explicit integer zero"
                else
                    Expect.isNull value $"{kind} does not accept this attribute")

        // Full sections from generate-chart-markup.fsx check both renderers.
        testCase "stacking leaves trace array order and unstyled traces alone" (fun () ->
            """var data = [{"type":"scatter","name":"scatter","mode":"markers","x":[1,2,3,4,5],"y":[2,1,6,4,4],"marker":{},"line":{}},{"type":"bar","name":"bar","x":[1,2,3,4,5],"y":[1,6,3,6,1],"orientation":"v","marker":{"pattern":{}}},{"type":"scatter","name":"line","mode":"lines","x":[1,2,3,4,5],"y":[2,3,4,3,2],"marker":{},"line":{},"zorder":-1}];"""
            |> chartGeneratedContains (stacking ()))

        testCase "style a mixed chart without reassigning axes or changing WebGL traces" (fun () ->
            """var data = [{"type":"scatter","mode":"markers","x":[1,2],"y":[2,3],"marker":{},"line":{},"xaxis":"x2","yaxis":"y2"},{"type":"scattergl","mode":"markers","x":[1,2],"y":[3,4],"marker":{},"line":{}},{"type":"scatter3d","mode":"markers","x":[1,2],"y":[2,3],"z":[3,4],"marker":{},"line":{}}];"""
            |> chartGeneratedContains (mixed ())

            """var data = [{"type":"scatter","mode":"markers","x":[1,2],"y":[2,3],"marker":{},"line":{},"xaxis":"x2","yaxis":"y2","zorder":3},{"type":"scattergl","mode":"markers","x":[1,2],"y":[3,4],"marker":{},"line":{}},{"type":"scatter3d","mode":"markers","x":[1,2],"y":[2,3],"z":[3,4],"marker":{},"line":{}}];"""
            |> chartGeneratedContains (mixedWithZOrder ()))
    ]
