module CoreTests.UpstreamFeatures.PlotlyJS_2_30_FillGradient

open Expecto
open TestUtils.HtmlCodegen
open PlotlyJS_2_30_FillGradient_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.30 fill gradient" [
        // Complete sections from generate-chart-markup.fsx also check omitted keys in both renderers.
        testCase "area writes custom scale and fractional bounds without changing the fill" (fun () ->
            """var data = [{"type":"scatter","mode":"lines","x":[0.0,1.0,2.0],"y":[1.0,3.0,2.0],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillpattern":{}}];"""
            |> chartGeneratedContains (area ())

            """var data = [{"type":"scatter","mode":"lines","x":[0.0,1.0,2.0],"y":[1.0,3.0,2.0],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillpattern":{},"fillgradient":{"type":"horizontal","colorscale":[[0.0,"red"],[1.0,"blue"]],"start":0.25,"stop":1.75}}];"""
            |> chartGeneratedContains (shadedArea ()))
        testCase "chart helper replaces only SVG scatter gradients in a mixed chart" (fun () ->
            """var data = [{"type":"scatter","mode":"lines","x":[0.0,1.0,2.0],"y":[1.0,3.0,2.0],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillpattern":{},"fillgradient":{"type":"horizontal","colorscale":[[0.0,"red"],[1.0,"blue"]],"start":0.25,"stop":1.75}},{"type":"scatter","mode":"lines","x":[0.0,1.0,2.0],"y":[2.0,1.0,3.0],"marker":{},"line":{},"fill":"tozeroy"},{"type":"scattergl","mode":"lines","x":[0.0,1.0,2.0],"y":[3.0,2.0,1.0],"marker":{},"line":{}},{"type":"bar","x":["A","B"],"y":[1,2],"orientation":"v","marker":{"pattern":{}}}];"""
            |> chartGeneratedContains (mixed ())

            """var data = [{"type":"scatter","mode":"lines","x":[0.0,1.0,2.0],"y":[1.0,3.0,2.0],"marker":{},"line":{},"fill":"tozeroy","fillcolor":"red","fillpattern":{},"fillgradient":{"type":"vertical","colorscale":"Viridis"}},{"type":"scatter","mode":"lines","x":[0.0,1.0,2.0],"y":[2.0,1.0,3.0],"marker":{},"line":{},"fill":"tozeroy","fillgradient":{"type":"vertical","colorscale":"Viridis"}},{"type":"scattergl","mode":"lines","x":[0.0,1.0,2.0],"y":[3.0,2.0,1.0],"marker":{},"line":{}},{"type":"bar","x":["A","B"],"y":[1,2],"orientation":"v","marker":{"pattern":{}}}];"""
            |> chartGeneratedContains (replacementGradient ()))
        testCase "trace helper preserves marker gradient and writes explicit none" (fun () ->
            """var data = [{"type":"scatter","x":[1,2],"y":[2,3],"marker":{"gradient":{"type":{"Case":"Radial"}}}}];"""
            |> chartGeneratedContains (markerGradientOnly ())

            """var data = [{"type":"scatter","x":[1,2],"y":[2,3],"marker":{"gradient":{"type":{"Case":"Radial"}}},"fillgradient":{"type":"none"}}];"""
            |> chartGeneratedContains (explicitNone ()))
    ]
