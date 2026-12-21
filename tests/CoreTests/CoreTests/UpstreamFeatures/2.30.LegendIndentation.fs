module CoreTests.UpstreamFeatures.PlotlyJS_2_30_LegendIndentation

open Expecto
open TestUtils.HtmlCodegen
open PlotlyJS_2_30_LegendIndentation_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.30 legend indentation" [
        // Expected sections were rendered from the shared fixtures by generate-chart-markup.fsx.
        testCase "fractional and minimum indentation merge into their own legends" (fun () ->
            let chart = indentedLegends ()

            """var layout = {"legend":{"borderwidth":1.0,"x":0.1,"indentation":12.5},"legend2":{"borderwidth":2.0,"x":0.65,"indentation":-15.0}};"""
            |> chartGeneratedContains chart

            """var data = [{"type":"scatter","name":"Primary","showlegend":true,"mode":"lines","x":[0,1],"y":[0,2],"marker":{},"line":{}},{"type":"scatter","name":"Secondary","showlegend":true,"mode":"lines","x":[0,1],"y":[2,0],"marker":{},"line":{},"legend":"legend2"}];"""
            |> chartGeneratedContains chart)
        testCase "explicit zero is different from omitted indentation" (fun () ->
            """var layout = {"legend":{"borderwidth":1.0,"x":0.1},"legend2":{"borderwidth":2.0,"x":0.65}};"""
            |> chartGeneratedContains (legends ())

            """var layout = {"legend":{"borderwidth":1.0,"x":0.1,"indentation":0.0},"legend2":{"borderwidth":2.0,"x":0.65}};"""
            |> chartGeneratedContains (unindentedDefaultLegend ()))
        testCase "reusing an indentation function keeps each chart's legend independent" (fun () ->
            let first, second, later = reusedIndentation ()
            let plain = """var layout = {"legend":{"indentation":7.0}};"""
            plain |> chartGeneratedContains first
            """var layout = {"legend":{"indentation":7.0,"borderwidth":4.0}};"""
            |> chartGeneratedContains second
            plain |> chartGeneratedContains later)
        testCase "Legend.setIndentation composes with Legend.style" (fun () ->
            """var layout = {"legend":{"x":0.5,"indentation":2.75,"y":1.0}};"""
            |> chartGeneratedContains (styledLegend ()))
    ]
