module CoreTests.UpstreamFeatures.PlotlyJS_2_31_HoverSubplots

open Expecto
open TestUtils.HtmlCodegen
open Plotly.NET
open PlotlyJS_2_31_HoverSubplots_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.31 hover across subplots" [
        // Full sections from generate-chart-markup.fsx check both renderers.
        testCase "axis hover preserves layout, hovermode and actual shared axes" (fun () ->
            let expectedData = """var data = [{"type":"scatter","name":"top","mode":"markers","x":[0,1,2],"y":[1,2,3],"marker":{},"line":{}},{"type":"scatter","name":"middle","mode":"markers","x":[0,1,2],"y":[10,20,30],"marker":{},"line":{},"yaxis":"y2"},{"type":"scatter","name":"bottom","mode":"markers","x":[0,1,2],"y":[100,200,300],"marker":{},"line":{},"yaxis":"y3"},{"type":"scatter","name":"right","mode":"markers","x":[0,1,2],"y":[10,20,30],"marker":{},"line":{},"xaxis":"x2","yaxis":"y2"}];"""
            expectedData |> chartGeneratedContains (stacked ())
            expectedData |> chartGeneratedContains (axis ())

            """var layout = {"grid":{"rows":3,"columns":2,"pattern":"coupled"},"hovermode":"x","width":600,"height":550};"""
            |> chartGeneratedContains (stacked ())

            """var layout = {"grid":{"rows":3,"columns":2,"pattern":"coupled"},"hovermode":"x","width":600,"height":550,"hoversubplots":"axis"};"""
            |> chartGeneratedContains (axis ()))

        testCase "all supported values serialize and omission stays absent" (fun () ->
            """var layout = {"grid":{"rows":3,"columns":2,"pattern":"coupled"},"hovermode":"x","width":600,"height":550};"""
            |> chartGeneratedContains (stacked ())

            """var layout = {"grid":{"rows":3,"columns":2,"pattern":"coupled"},"hovermode":"x","width":600,"height":550,"hoversubplots":"single"};"""
            |> chartGeneratedContains (withLayoutHoverSubplots StyleParam.HoverSubplots.Single)

            """var layout = {"grid":{"rows":3,"columns":2,"pattern":"coupled"},"hovermode":"x","width":600,"height":550,"hoversubplots":"overlaying"};"""
            |> chartGeneratedContains (withLayoutHoverSubplots StyleParam.HoverSubplots.Overlaying)

            """var layout = {"grid":{"rows":3,"columns":2,"pattern":"coupled"},"hovermode":"x","width":600,"height":550,"hoversubplots":"axis"};"""
            |> chartGeneratedContains (withLayoutHoverSubplots StyleParam.HoverSubplots.Axis))
    ]
