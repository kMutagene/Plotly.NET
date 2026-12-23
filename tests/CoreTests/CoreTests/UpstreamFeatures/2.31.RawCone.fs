module CoreTests.UpstreamFeatures.PlotlyJS_2_31_RawCone

open Expecto
open TestUtils.HtmlCodegen
open PlotlyJS_2_31_RawCone_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.31 raw cone sizing" [
        // Full sections from generate-chart-markup.fsx check both renderers.
        testCase "raw is opt-in and omission does not write a size reference" (fun () ->
            """var data = [{"type":"cone","x":[0.0,0.0],"y":[-1.0,1.0],"z":[0.0,0.0],"u":[1.0,2.0],"v":[0.0,0.0],"w":[0.0,0.0],"colorscale":[[0.0,"red"],[1.0,"red"]],"showscale":false,"anchor":"tail","sizemode":"scaled"}];"""
            |> chartGeneratedContains (cone ())

            """var data = [{"type":"cone","x":[0.0,0.0],"y":[-1.0,1.0],"z":[0.0,0.0],"u":[1.0,2.0],"v":[0.0,0.0],"w":[0.0,0.0],"colorscale":[[0.0,"red"],[1.0,"red"]],"showscale":false,"anchor":"tail","sizemode":"raw"}];"""
            |> chartGeneratedContains (raw ())

            """var data = [{"type":"cone","x":[0.0,0.0],"y":[-1.0,1.0],"z":[0.0,0.0],"u":[1.0,2.0],"v":[0.0,0.0],"w":[0.0,0.0],"colorscale":[[0.0,"red"],[1.0,"red"]],"showscale":false,"anchor":"tail","sizemode":"raw","sizeref":0.5}];"""
            |> chartGeneratedContains (smaller ()))

        testCase "low-level raw style preserves a prior numeric reference" (fun () ->
            """var data = [{"type":"cone","x":[0,1],"y":[0,1],"z":[0,1],"u":[1,3],"v":[0,0],"w":[0,0],"sizemode":"absolute","sizeref":0.75}];"""
            |> chartGeneratedContains (absolute ())

            """var data = [{"type":"cone","x":[0,1],"y":[0,1],"z":[0,1],"u":[1,3],"v":[0,0],"w":[0,0],"sizemode":"raw","sizeref":0.75}];"""
            |> chartGeneratedContains (rawWithPriorReference ()))

        testCase "chart raw sizing leaves scatter3d marker and streamtube unchanged" (fun () ->
            """var data = [{"type":"cone","x":[0.0,0.0],"y":[-1.0,1.0],"z":[0.0,0.0],"u":[1.0,2.0],"v":[0.0,0.0],"w":[0.0,0.0],"colorscale":[[0.0,"red"],[1.0,"red"]],"showscale":false,"anchor":"tail","sizemode":"scaled"},{"type":"scatter3d","mode":"markers","x":[0,1],"y":[1,2],"z":[2,3],"marker":{"size":4},"line":{}},{"type":"streamtube","x":[0,1],"y":[0,1],"z":[0,1],"u":[1,2],"v":[0,0],"w":[0,0],"sizeref":0.8}];"""
            |> chartGeneratedContains (mixed ())

            """var data = [{"type":"cone","x":[0.0,0.0],"y":[-1.0,1.0],"z":[0.0,0.0],"u":[1.0,2.0],"v":[0.0,0.0],"w":[0.0,0.0],"colorscale":[[0.0,"red"],[1.0,"red"]],"showscale":false,"anchor":"tail","sizemode":"raw","sizeref":0.25},{"type":"scatter3d","mode":"markers","x":[0,1],"y":[1,2],"z":[2,3],"marker":{"size":4},"line":{}},{"type":"streamtube","x":[0,1],"y":[0,1],"z":[0,1],"u":[1,2],"v":[0,0],"w":[0,0],"sizeref":0.8}];"""
            |> chartGeneratedContains (mixedWithRawCone ()))
    ]
