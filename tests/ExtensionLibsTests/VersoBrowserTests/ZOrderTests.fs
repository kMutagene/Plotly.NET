module Plotly.NET.Verso.BrowserTests.ZOrderTests

open Expecto
open PlotlyJS_2_31_ZOrder_TestCharts
open BrowserHarness

[<Tests>]
let tests =
    testCaseAsync "negative zorder moves only the line; default bar and scatter retain SVG paint order (#6962)" (
        run "2.31-zorder" rejectNetwork false (fun session -> task {
            do! renderBundledFigure session (stacking ())
            let! order = session.Page.EvaluateFunctionAsync<string[]>(
                """() => Array.from(document.querySelectorAll('#upstream-figure .subplot.xy .mlayer'),
                       node => node.querySelector('g.trace')?.__data__?.[0]?.trace?.name)""")
            Expect.sequenceEqual order [ "line"; "bar"; "scatter" ] "Back to front painting, not data array order or Plotly's internal class suffixes"
        }))
