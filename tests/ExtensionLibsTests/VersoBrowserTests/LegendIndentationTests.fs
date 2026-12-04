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
                    const gaps = () => [['legend', 'Primary'], ['legend2', 'Secondary']].map(([id, name]) => {
                        const legend = gd.querySelector(`.${id}`);
                        const label = legend?.querySelector(`.${id}text`);
                        const frame = legend?.querySelector('rect.bg');
                        if (!label || label.textContent !== name || !frame) throw Error(`Missing ${name} label or frame in ${id}`);
                        const textBox = label.getBoundingClientRect();
                        const frameBox = frame.getBoundingClientRect();
                        if (!textBox.width || !frameBox.width) throw Error(`Hidden label or frame in ${id}`);
                        // Indentation moves the symbol with the text, so measure from the legend frame.
                        return textBox.left - frameBox.left;
                    });
                    const indented = gaps();
                    await Plotly.relayout(gd, {'legend.indentation': 0, 'legend2.indentation': 0});
                    return gaps().map((gap, i) => indented[i] - gap);
                }""")
            Expect.hasLength shifts 2 "Both legends have a measured offset"
            Expect.isTrue (abs (shifts[0] - 12.5) < 0.25) $"Primary label shifts right by 12.5 px; got {shifts[0]:g} px"
            Expect.isTrue (abs (shifts[1] + 15.) < 0.25) $"Secondary label shifts left by 15 px; got {shifts[1]:g} px"
        }))
