module CoreTests.UpstreamFeatures.PlotlyJS_2_32_TickAngles

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_32_TickAngles_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.32 automatic tick angles" [
        testCase "Boundary and divider fixtures exercise separate existing axis settings" (fun () ->
            for chart, divided in [ boundaryAngles (), false; dividerAngles (), true ] do
                let figure = JObject.Parse(GenericChart.toFigureJson chart)
                let axis = figure.["layout"].["xaxis"]
                if divided then Expect.equal (axis.["showdividers"].ToObject<bool>()) true "Dividers enabled"
                else Expect.isNull axis.["showdividers"] "Boundary behavior does not need dividers"
                Expect.equal (string axis.["tickson"]) (if divided then "labels" else "boundaries") "Boundary setting"
                Expect.isNull axis.["tickangle"] "Leave angle automatic"
                Expect.sequenceEqual (axis.["autotickangles"].ToObject<float array>()) [ 0.; 30.; 90. ] "Ordered candidates"
                Expect.equal (string axis.["type"]) (if divided then "multicategory" else "category") "Category type")
    ]
