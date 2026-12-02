module CoreTests.UpstreamFeatures.PlotlyJS_2_32_TitleStandoff

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_32_TitleStandoff_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.32 axis title standoff" [
        testCase "Existing title APIs preserve line breaks and explicit zero standoff" (fun () ->
            for flipped in [ false; true ] do
                for multiline in [ false; true ] do
                    for standoff in [ 0; 24 ] do
                        let layout = (JObject.Parse(GenericChart.toFigureJson(titleStandoff flipped multiline standoff))).["layout"]
                        for axis, side in (if flipped then [ "xaxis", "top"; "yaxis", "left" ] else [ "xaxis", "bottom"; "yaxis", "right" ]) do
                            let title = layout.[axis].["title"]
                            Expect.equal (string layout.[axis].["side"]) side "Opposite-side controls"
                            Expect.equal (title.["standoff"].ToObject<int>()) standoff "Explicit standoff"
                            Expect.equal (string title.["text"]) (if multiline then "Measured<br>Measured" else "Measured") "Only one extra line")
    ]
