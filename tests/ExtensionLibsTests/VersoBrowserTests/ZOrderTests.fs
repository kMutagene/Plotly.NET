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
                """() => {
                    const cartesian = document.querySelector('#upstream-figure .cartesianlayer');
                    const marks = [
                        ['line', cartesian.querySelector('.subplot path.js-line')],
                        ['bar', cartesian.querySelector('.subplot .trace.bars .point path')],
                        ['scatter', cartesian.querySelector('.subplot .points path.point')]
                    ];
                    return marks.filter(([, node]) => node && node.getBoundingClientRect().height > 0)
                        .sort(([, a], [, b]) => a.compareDocumentPosition(b) & Node.DOCUMENT_POSITION_FOLLOWING ? -1 : 1)
                        .map(([name]) => name);
                }""")
            Expect.sequenceEqual order [ "line"; "bar"; "scatter" ] "Visible SVG marks in back-to-front painting order"
        }))
