module CoreTests.UpstreamFeatures.PlotlyJS_2_30_LegendIndentation

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open Plotly.NET.LayoutObjects
open PlotlyJS_2_30_LegendIndentation_TestCharts

let private figure chart = JObject.Parse(GenericChart.toFigureJson chart)

[<Tests>]
let tests =
    testList "Plotly.js 2.30 legend indentation" [
        testCase "fractional and minimum indentation merge into their own legends" (fun () ->
            let actual = figure (indentedLegends ())
            let before = figure (legends ())
            for id, value in [ "legend", 12.5; "legend2", -15. ] do
                let legend = actual.["layout"].[id] :?> JObject
                Expect.equal (float legend.["indentation"]) value "Emit a JSON number for the selected legend"
                legend.Remove("indentation") |> ignore
                Expect.isTrue (JToken.DeepEquals(before.["layout"].[id], legend)) "Preserve all existing legend styles"
            Expect.isTrue (JToken.DeepEquals(before.["data"], actual.["data"])) "Preserve trace legend IDs")
        testCase "explicit zero is different from omitted indentation" (fun () ->
            let old = (figure (legends ())).["layout"]
            Expect.isNull old.["legend"].["indentation"] "Old legend methods do not emit indentation"
            let actual = legends () |> Chart.withLegendIndentation(0., ?Id = None) |> figure
            Expect.equal (float actual.["layout"].["legend"].["indentation"]) 0. "Write an explicit zero"
            Expect.isNull actual.["layout"].["legend2"].["indentation"] "Leave the other legend alone")
        testCase "Legend.setIndentation composes with Legend.style" (fun () ->
            let legend = Legend.init(X = 0.5) |> Legend.setIndentation(2.75) |> Legend.style(Y = 1.)
            let chart = Chart.Point([ 0; 1 ], [ 2; 3 ], UseDefaults = false) |> Chart.withLegend legend
            let output = (figure chart).["layout"].["legend"]
            Expect.equal (float output.["x"], float output.["y"], float output.["indentation"]) (0.5, 1., 2.75) "Compose settings")
    ]
