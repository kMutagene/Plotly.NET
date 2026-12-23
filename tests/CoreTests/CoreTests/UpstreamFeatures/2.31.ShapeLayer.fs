module CoreTests.UpstreamFeatures.PlotlyJS_2_31_ShapeLayer

open Expecto
open TestUtils.HtmlCodegen
open PlotlyJS_2_31_ShapeLayer_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.31 shape layering" [
        // Full sections from generate-chart-markup.fsx check both renderers.
        testCase "shape and newshape both serialize between without losing their styles" (fun () ->
            """var layout = {"shapes":[{"fillcolor":"gold","opacity":0.4,"type":"rect","x0":0.5,"x1":2.5,"xref":"x","y0":0.5,"y1":2.5,"yref":"y"}],"dragmode":"drawrect","newshape":{"fillcolor":"orchid","opacity":0.35},"xaxis":{"title":{},"range":[0,3],"showgrid":true},"yaxis":{"title":{},"range":[0,3],"showgrid":true},"width":560,"height":400};"""
            |> chartGeneratedContains (defaultLayers ())

            """var layout = {"shapes":[{"fillcolor":"gold","opacity":0.4,"type":"rect","x0":0.5,"x1":2.5,"xref":"x","y0":0.5,"y1":2.5,"yref":"y","layer":"between"}],"dragmode":"drawrect","newshape":{"fillcolor":"orchid","opacity":0.35,"layer":"between"},"xaxis":{"title":{},"range":[0,3],"showgrid":true},"yaxis":{"title":{},"range":[0,3],"showgrid":true},"width":560,"height":400};"""
            |> chartGeneratedContains (between ()))

        testCase "typed above and below match the existing shared layer values on shapes only" (fun () ->
            let expected = """var layout = {"shapes":[{"fillcolor":"gold","opacity":0.4,"type":"rect","x0":0.5,"x1":2.5,"xref":"x","y0":0.5,"y1":2.5,"yref":"y","layer":"below"}],"dragmode":"drawrect","newshape":{"fillcolor":"orchid","opacity":0.35,"layer":"above"},"xaxis":{"title":{},"range":[0,3],"showgrid":true},"yaxis":{"title":{},"range":[0,3],"showgrid":true},"width":560,"height":400};"""
            expected |> chartGeneratedContains (legacyLayers ())
            expected |> chartGeneratedContains (typedLayers ()))
    ]
