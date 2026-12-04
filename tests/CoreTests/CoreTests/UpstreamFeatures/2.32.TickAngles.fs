module CoreTests.UpstreamFeatures.PlotlyJS_2_32_TickAngles

open Expecto
open TestUtils.HtmlCodegen
open PlotlyJS_2_32_TickAngles_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.32 automatic tick angles" [
        testCase "Boundary and divider fixtures exercise separate existing axis settings" (fun () ->
            let boundary = boundaryAngles ()
            """var data = [{"type":"scatter","mode":"markers","x":["A very long title","short","Another very long title"],"y":[1,4,2],"marker":{},"line":{}}];"""
            |> chartGeneratedContains boundary
            """var layout = {"xaxis":{"type":"category","ticks":"outside","tickson":"boundaries","autotickangles":[0.0,30.0,90.0],"domain":[0.22,0.78],"categoryorder":"trace"},"width":500,"height":500};"""
            |> chartGeneratedContains boundary

            let divided = dividerAngles ()
            """var data = [{"type":"scatter","mode":"markers","x":[["North","North","South"],["A very long title","short","Another very long title"]],"y":[1,4,2],"marker":{},"line":{}}];"""
            |> chartGeneratedContains divided
            """var layout = {"xaxis":{"type":"multicategory","ticks":"outside","tickson":"labels","autotickangles":[0.0,30.0,90.0],"showdividers":true,"domain":[0.22,0.78]},"width":500,"height":500};"""
            |> chartGeneratedContains divided)
    ]
