module CoreTests.UpstreamFeatures.PlotlyJS_2_31_ZOrder

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_31_ZOrder_TestCharts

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
        testCase "stacking leaves trace array order and unstyled traces alone" (fun () ->
            let traces = data (stacking ())
            Expect.sequenceEqual (traces |> Seq.map (fun t -> string t.["name"])) [ "scatter"; "bar"; "line" ] "Input order is preserved"
            Expect.isNull traces.[0].["zorder"] "Omit zorder on the scatter"
            Expect.isNull traces.[1].["zorder"] "Omit zorder on the bar"
            Expect.equal (int traces.[2].["zorder"]) -1 "The line is sent back")
        testCase "style a mixed chart without reassigning axes or changing WebGL traces" (fun () ->
            let figure = mixed ()
            let before = data figure
            let after = data (figure |> Chart.withZOrder 3)
            Expect.equal (int after.[0].["zorder"]) 3 "The SVG trace accepts positive zorder"
            Expect.equal (string after.[0].["xaxis"], string after.[0].["yaxis"]) ("x2", "y2") "Retain subplot assignments"
            for i in [ 1; 2 ] do
                Expect.isTrue (JToken.DeepEquals(before.[i], after.[i])) "Other traces are unchanged")
    ]
