module Plotly.NET.Verso.BrowserTests.CategoryBoundaryTests

open Expecto
open Plotly.NET
open PlotlyJS_2_29_TestCharts
open BrowserHarness

[<Tests>]
let tests =
    testCaseAsync "array ticks keep labels centered and move grid lines to category boundaries (#6912)" (
        run "2.30-category-boundaries" rejectNetwork false (fun session -> task {
            let chart = categoryBoundaries () |> Chart.withXAxisStyle(MinMax = (-0.45, 4.6))
            do! renderBundledFigure session chart
            let! positions = session.Page.EvaluateFunctionAsync<float[][]>(
                """() => {
                    const gd = document.getElementById('upstream-figure');
                    const ax = gd._fullLayout.xaxis;
                    const read = selector => Array.from(gd.querySelectorAll(selector), node => {
                        const x = node.transform.baseVal.getItem(0).matrix.e - ax._offset;
                        return Math.round(ax.p2l(x) * 100) / 100;
                    });
                    return [read('.xgrid'), read('.xtick text')];
                }""")
            // 2.29.1 drew grid lines at the label centers [0, 2, 4].
            Expect.sequenceEqual positions[0] [ 1.5; 3.5; 4.5 ] "SVG grid lines lie on visible half-category boundaries"
            Expect.sequenceEqual positions[1] [ 0.; 2.; 4. ] "Labels are still at the requested category centers"
        }))
