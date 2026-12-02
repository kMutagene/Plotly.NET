module CoreTests.UpstreamFeatures.PlotlyJS_2_31_HoverSubplots

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_31_HoverSubplots_TestCharts

let private figure chart = JObject.Parse(GenericChart.toFigureJson chart)

[<Tests>]
let tests =
    testList "Plotly.js 2.31 hover across subplots" [
        testCase "axis hover preserves layout, hovermode and actual shared axes" (fun () ->
            let before = figure (stacked ())
            let after = figure (axis ())
            let layout = after.["layout"] :?> JObject
            Expect.equal (string layout.["hoversubplots"]) "axis" "Opt into stacked shared axes"
            Expect.equal (string layout.["hovermode"]) "x" "Preserve the selected hover mode"
            layout.Remove("hoversubplots") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "No other figure properties change"
            let traces = after.["data"]
            Expect.isNull traces.[1].["xaxis"] "The middle trace uses x, not x2 matched to x"
            Expect.equal (string traces.[1].["yaxis"], string traces.[3].["xaxis"]) ("y2", "x2") "Keep separate-axis control")
        testCase "all supported values serialize and omission stays absent" (fun () ->
            let baseline = figure (stacked ())
            Expect.isNull baseline.["layout"].["hoversubplots"] "Do not emit the upstream default"
            for option, value in [ StyleParam.HoverSubplots.Single, "single"; StyleParam.HoverSubplots.Overlaying, "overlaying"; StyleParam.HoverSubplots.Axis, "axis" ] do
                let after = stacked () |> GenericChart.mapLayout (Layout.setHoverSubplots option) |> figure
                Expect.equal (string after.["layout"].["hoversubplots"]) value "Use the Plotly.js wire value")
    ]
