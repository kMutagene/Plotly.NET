module Plotly.NET.Verso.BrowserTests.PlotlyJS229Tests

open Expecto
open Plotly.NET
open Plotly.NET.Verso
open PlotlyJS_2_29_TestCharts
open BrowserHarness

let private assetUrl = $"https://assets.example.invalid/plotly-{Globals.PLOTLYJS_VERSION}.min.js?fixture=2.29-regressions"

let private render session cell chart =
    task {
        let html =
            chart
            |> Chart.withConfigStyle(StaticPlot = true)
            |> Chart.withDisplayOptions(DisplayOptions.init(PlotlyJSReference = CDN assetUrl))
            |> Formatters.toVersoHTML

        do! insert session cell html
        do! waitForState session cell "ready"
        let! version = session.Page.EvaluateExpressionAsync<string>("window.Plotly.version")
        Expect.equal version Globals.PLOTLYJS_VERSION "The regression must run against the exact core bundle."
        Expect.sequenceEqual (session.Requests.ToArray()) [ assetUrl ] "Only the locally served bundle is requested."
    }

[<Tests>]
let tests =
    testSequencedGroup "VersoBrowser" (
        testList "Plotly.js 2.29.1 bundled regressions" [
            testCaseAsync "category axis renders boundary grid with array ticks (#6885)" (
                run "2.29.1-category-grid" servePlotly false (fun session -> task {
                    // Keep the outer boundary grid line in view after the 2.30.0 positioning fix.
                    let chart = categoryBoundaries () |> Chart.withXAxisStyle(MinMax = (-0.45, 4.6))
                    do! render session "regression" chart
                    let! labels = session.Page.EvaluateExpressionAsync<string[]>(
                        "Array.from(document.querySelectorAll('#regression .xtick text'), node => node.textContent)")
                    let! grid = session.Page.EvaluateExpressionAsync<int>("document.querySelectorAll('#regression .xgrid').length")
                    Expect.sequenceEqual labels [ "One"; "Three"; "Five" ] "Requested array tick labels are drawn."
                    Expect.equal grid 3 "The x grid is drawn rather than the plot throwing during layout."
                }))
            testCaseAsync "both overlaid axes reserve inside-label space (#6817)" (
                run "2.29.1-overlaid-inside-range" servePlotly false (fun session -> task {
                    do! render session "regression" (overlaidInsideRange ())
                    let! hasLabels = session.Page.EvaluateFunctionAsync<bool>(
                        """() => ['.ytick text', '.y2tick text'].every(selector =>
                            [...document.querySelectorAll('#regression ' + selector)].some(label =>
                                label.textContent && label.getBoundingClientRect().width > 0))""")
                    Expect.isTrue hasLabels "Both sets of inside Y labels are drawn."

                    // Plotly can hide overlapping X ticks, so use the drawn markers at x=1 and x=2.
                    let! clearance = session.Page.EvaluateFunctionAsync<float[]>(
                        """() => {
                            // The visible horizontal grid spans the plot from edge to edge.
                            const plot = document.querySelector('#regression .ygrid').getBoundingClientRect();
                            const markers = Array.from(document.querySelectorAll('#regression .scatterlayer path.point'),
                                mark => mark.getBoundingClientRect()).filter(rect => rect.width > 0 && rect.height > 0);
                            if (markers.length !== 2) return [];
                            const [first, last] = markers.map(rect => rect.left + rect.width / 2).sort((a, b) => a - b);
                            return [first - plot.left, plot.right - last];
                        }""")
                    Expect.hasLength clearance 2 "Both endpoint markers have rendered geometry."
                    Expect.isTrue (clearance[0] > 1.) $"The left endpoint must clear the plot edge; got %g{clearance[0]} px."
                    Expect.isTrue (clearance[1] > 1.) $"The right endpoint must clear the plot edge; got %g{clearance[1]} px."
                }))
        ])
