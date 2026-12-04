module Plotly.NET.Verso.BrowserTests.MissingHeatmapDataTests

open Expecto
open Plotly.NET
open BrowserHarness

let private heatmap () =
    let trace = Trace2D.initHeatmap id
    trace.SetProperty("z", [| [| box 5; null |] |])
    trace.SetProperty("text", [| [| "present"; "missing" |] |])
    trace.SetProperty("texttemplate", "%{text}: %{z:.1f}")
    trace.SetProperty("colorscale", [| [| box 0; box "black" |]; [| box 1; box "black" |] |])
    trace.SetProperty("showscale", false)
    GenericChart.ofTraceObject false trace
    |> Chart.withLayoutStyle(PlotBGColor = Color.fromString "white")
    |> Chart.withSize(560., 260.)

[<Tests>]
let tests =
    testCaseAsync "heatmap labels on missing cells use plot background contrast without formatting missing values (#6924)" (
        run "2.30.1-heatmap-missing-data" rejectNetwork false (fun session -> task {
            do! renderBundledFigure session (heatmap ())
            let! background = session.Page.EvaluateExpressionAsync<string>(
                "getComputedStyle(document.querySelector('#upstream-figure .bglayer rect.bg')).fill")
            Expect.equal background "rgb(255, 255, 255)" "The plot background behind the missing cell is white"
            let! labels = session.Page.EvaluateFunctionAsync<string[][]>(
                """() => Array.from(document.querySelectorAll('#upstream-figure .heatmap-label text'))
                    .filter(node => node.getBoundingClientRect().width > 0)
                    .map(node => [node.textContent.trim(), getComputedStyle(node).fill])""")
            Expect.equal labels.Length 2 "Both present and missing cells have a label"
            Expect.sequenceEqual labels[0] [ "present: 5.0"; "rgb(255, 255, 255)" ] "Present cell uses its value and scale contrast"
            // In 2.30.0 this read 'missing: 0.0' in white on white.
            Expect.sequenceEqual labels[1] [ "missing:"; "rgb(68, 68, 68)" ] "Missing cell has no numeric value and contrasts with the plot background"
        }))
