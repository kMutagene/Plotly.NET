module Plotly.NET.Verso.BrowserTests.FillGradientTests

open Expecto
open PlotlyJS_2_30_FillGradient_TestCharts
open BrowserHarness

[<Tests>]
let tests =
    testCaseAsync "filled SVG scatter uses the specified gradient stops (#6905)" (
        run "2.30-fill-gradient" rejectNetwork false (fun session -> task {
            do! renderBundledFigure session (shadedArea ())
            let! stops = session.Page.EvaluateFunctionAsync<string[]>(
                """() => {
                    const path = document.querySelector('#upstream-figure .scatterlayer path.js-fill');
                    if (!path || !path.getBoundingClientRect().height || !path.getBoundingClientRect().width) return [];
                    const ref = getComputedStyle(path).fill.match(/#([^"')]+)/);
                    const gradient = ref && document.getElementById(ref[1]);
                    if (!gradient || gradient.tagName !== 'linearGradient') return [];
                    return Array.from(gradient.querySelectorAll('stop'), node => getComputedStyle(node).stopColor);
                }""")
            Expect.sequenceEqual stops [ "rgb(255, 0, 0)"; "rgb(0, 0, 255)" ] "The area path uses the specified SVG color stops"
        }))
