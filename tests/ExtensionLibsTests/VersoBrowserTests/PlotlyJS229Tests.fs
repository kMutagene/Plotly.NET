module Plotly.NET.Verso.BrowserTests.PlotlyJS229Tests

open Expecto
open Plotly.NET
open PlotlyJS_2_29_TestCharts
open PuppeteerSharp
open BrowserHarness

let private render session chart =
    task {
        use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
        let! version = session.Page.EvaluateFunctionAsync<string>(
            """async json => {
                const {data, layout} = JSON.parse(json);
                const gd = document.body.appendChild(document.createElement('div'));
                gd.id = 'regression';
                await Plotly.newPlot(gd, data, layout, {staticPlot: true});
                return Plotly.version;
            }""",
            [| box (GenericChart.toFigureJson chart) |])
        Expect.equal version Globals.PLOTLYJS_VERSION "The regression must run against the exact core bundle."
    }

[<Tests>]
let tests =
    testList "Plotly.js 2.29.1 bundled regressions" [
        testCaseAsync "category axis renders boundary grid with array ticks (#6885)" (
            run "2.29.1-category-grid" rejectNetwork false (fun session -> task {
                // Keep the final half-category boundary in view. The 2.30.0 fix
                // moves grid lines to boundaries, which otherwise clips that line.
                let chart =
                    categoryBoundaries ()
                    |> Chart.withXAxisStyle(MinMax = (-0.45, 4.6))
                do! render session chart
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    "() => Array.from(document.querySelectorAll('#regression .xtick text'), node => node.textContent)")
                let! grid = session.Page.EvaluateFunctionAsync<int>("() => document.querySelectorAll('#regression .xgrid').length")
                Expect.sequenceEqual labels [ "One"; "Three"; "Five" ] "Requested array tick labels are drawn."
                Expect.equal grid 3 "The x grid is drawn rather than the plot throwing during layout."
            }))
        testCaseAsync "both overlaid axes reserve inside-label space (#6817)" (
            run "2.29.1-overlaid-inside-range" rejectNetwork false (fun session -> task {
                do! render session (overlaidInsideRange ())
                let! range = session.Page.EvaluateFunctionAsync<float[]>(
                    "() => document.getElementById('regression')._fullLayout.xaxis.range")
                let! hasLabels = session.Page.EvaluateFunctionAsync<bool>(
                    "() => !!document.querySelector('#regression .ytick text') && !!document.querySelector('#regression .y2tick text')")
                Expect.isTrue hasLabels "Both sets of labels are visible."
                Expect.isTrue (range[0] < 1. && range[1] > 2.) $"Both ends of the inside range [1, 2] must reserve label space; got %A{range}."
            }))
    ]
