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
                    const centers = selector => Array.from(gd.querySelectorAll(selector), node => node.getBoundingClientRect())
                        .filter(box => box.height > 0)
                        .map(box => box.left + box.width / 2);
                    return [centers('.barlayer .point path'), centers('.xgrid'), centers('.xtick text')];
                }""")
            let! labels = session.Page.EvaluateExpressionAsync<string[]>(
                "Array.from(document.querySelectorAll('#upstream-figure .xtick text'), node => node.textContent)")
            Expect.sequenceEqual labels [ "One"; "Three"; "Five" ] "All requested category labels are drawn"

            let bars, grid, ticks = positions[0], positions[1], positions[2]
            Expect.hasLength bars 5 "Five bars mark the category centers"
            Expect.hasLength grid 3 "Three vertical grid lines are visible"
            Expect.hasLength ticks 3 "Three tick labels have visible geometry"
            let near actual expected message =
                Expect.isTrue (abs (actual - expected) < 1.) $"{message}: expected {expected:g} px, got {actual:g} px"

            // 2.29.1 drew the grid through the first, third and fifth bar centers.
            let halfPitch = (bars[4] - bars[3]) / 2.
            near grid[0] ((bars[1] + bars[2]) / 2.) "First grid line is between bars two and three"
            near grid[1] ((bars[3] + bars[4]) / 2.) "Second grid line is between bars four and five"
            near grid[2] (bars[4] + halfPitch) "Last grid line is half a category beyond bar five"
            near ticks[0] bars[0] "One is centered on bar one"
            near ticks[1] bars[2] "Three is centered on bar three"
            near ticks[2] bars[4] "Five is centered on bar five"
        }))
