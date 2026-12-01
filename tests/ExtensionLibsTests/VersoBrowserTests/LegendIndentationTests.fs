module Plotly.NET.Verso.BrowserTests.LegendIndentationTests

open Expecto
open PlotlyJS_2_30_LegendIndentation_TestCharts
open BrowserHarness

[<Tests>]
let tests =
    testCaseAsync "indentation shifts the text in each SVG legend by the specified pixels (#6874)" (
        run "2.30-legend-indentation" rejectNetwork false (fun session -> task {
            do! renderBundledFigure session (indentedLegends ())
            let! shifts = session.Page.EvaluateFunctionAsync<float[]>(
                """async () => {
                    const gd = document.getElementById('upstream-figure');
                    const positions = () => ['legend', 'legend2'].map(id => {
                        const label = gd.querySelector(`.${id} .${id}text`);
                        if (!label) throw Error(`Missing ${id} SVG label`);
                        return Number(label.getAttribute('x'));
                    });
                    const withIndentation = positions();
                    await Plotly.relayout(gd, {'legend.indentation': 0, 'legend2.indentation': 0});
                    return positions().map((x, i) => withIndentation[i] - x);
                }""")
            Expect.sequenceEqual shifts [ 12.5; -15. ] "Offsets measured relative to the same unindented labels"
        }))
