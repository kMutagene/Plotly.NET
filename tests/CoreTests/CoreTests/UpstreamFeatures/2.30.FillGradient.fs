module CoreTests.UpstreamFeatures.PlotlyJS_2_30_FillGradient

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open Plotly.NET.TraceObjects
open PlotlyJS_2_30_FillGradient_TestCharts

let private data chart = (JObject.Parse(GenericChart.toFigureJson chart)).["data"]

[<Tests>]
let tests =
    testList "Plotly.js 2.30 fill gradient" [
        testCase "area writes custom scale and fractional bounds without changing the fill" (fun () ->
            let trace = (data (shadedArea ())).[0]
            let gradient = trace.["fillgradient"]
            Expect.equal (string gradient.["type"]) "horizontal" "type is the wire key"
            Expect.equal (float gradient.["start"], float gradient.["stop"]) (0.25, 1.75) "Numeric data-axis bounds"
            Expect.equal (float gradient.["colorscale"].[1].[0], string gradient.["colorscale"].[1].[1]) (1., "blue") "Colorscale stop"
            let legacy = (data (area ())).[0]
            Expect.equal (string trace.["fill"], string trace.["fillcolor"]) (string legacy.["fill"], string legacy.["fillcolor"]) "Keep legacy fill and hover color"
            Expect.isNull legacy.["fillgradient"] "Omission adds no gradient property")
        testCase "chart helper replaces only SVG scatter gradients in a mixed chart" (fun () ->
            let chart = mixed ()
            let before = data chart
            let after =
                chart
                |> Chart.withFillGradient(FillGradient.init(Type = StyleParam.GradientType.Vertical, ColorScale = StyleParam.Colorscale.Viridis))
                |> data
            for i in [ 0; 1 ] do
                let g = after.[i].["fillgradient"]
                Expect.equal (string g.["type"], string g.["colorscale"]) ("vertical", "Viridis") "Replace gradient on both area and line"
                Expect.isNull g.["start"] "Do not merge old bounds"
                Expect.isNull g.["stop"] "Do not merge old bounds"
            for i in [ 2; 3 ] do
                Expect.isTrue (JToken.DeepEquals(before.[i], after.[i])) "Unrelated trace is byte-equivalent as JSON")
        testCase "trace helper preserves marker gradient and writes explicit none" (fun () ->
            let markerGradient = Gradient()
            markerGradient |> Gradient.style(Type = StyleParam.GradientType.Radial)
            let marker = Marker.init(Gradient = markerGradient)
            let trace = Trace2D.initScatter (Trace2DStyle.Scatter(X = [ 1; 2 ], Y = [ 2; 3 ], Marker = marker))
            let legacy = trace |> GenericChart.ofTraceObject false |> data
            let g = FillGradient.init() |> FillGradient.style(Type = StyleParam.GradientType.None)
            let actual = trace |> Trace2DStyle.SetFillGradient(g) |> GenericChart.ofTraceObject false |> data
            Expect.equal (string actual.[0].["fillgradient"].["type"]) "none" "Explicit none is not omission"
            Expect.isTrue (JToken.DeepEquals(legacy.[0].["marker"].["gradient"], actual.[0].["marker"].["gradient"])) "Keep the legacy marker gradient unchanged"
            Expect.isNull actual.[0].["fill"] "Do not set fill implicitly")
    ]
