module Plotly.NET.Verso.BrowserTests.PlotlyJS232FontsTests

open Expecto
open Plotly.NET
open PlotlyJS_2_32_Fonts_TestCharts
open BrowserHarness

let private render session chart =
    task {
        do! renderBundledFigure session chart
        let! validation = session.Page.EvaluateFunctionAsync<string[]>(
            """() => {
                const g = document.getElementById('upstream-figure');
                // 2.32's validator compares some arrays by identity after defaulting.
                // Accept that diagnostic only if the resolved array has identical values.
                return (Plotly.validate(g.data, g.layout) || []).filter(issue => {
                    if (issue.code !== 'dynamic' || issue.container !== 'data' || issue.path[0] !== 'textfont') return true;
                    const [, key] = issue.path;
                    const input = g.data[issue.trace].textfont[key];
                    const resolved = g._fullData[issue.trace].textfont[key];
                    return !Array.isArray(input) || JSON.stringify(input) !== JSON.stringify(resolved);
                }).map(issue => issue.msg);
            }""")
        Expect.equal validation [||] "Plotly must accept the chart and retain every supplied font array."
    }

[<Tests>]
let tests =
    testList "Plotly.js 2.32 font rendering" [
        testCaseAsync "Weight applies to rendered title and individual SVG labels" (
            run "2.32-weight" rejectNetwork false (fun session -> task {
                do! render session (weight ())
                let! textStyles = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .gtitle, #upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontWeight}`).sort()""")
                printfn "2.32 weight: %A" textStyles
                Expect.sequenceEqual textStyles [ "Bold title:700"; "Bold weight:700"; "Normal weight:400" ] "Actual CSS weight by label."
            }))
        testCaseAsync "Style applies to rendered title and individual SVG labels" (
            run "2.32-style" rejectNetwork false (fun session -> task {
                do! render session (style ())
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontStyle}`)""")
                let! title = session.Page.EvaluateFunctionAsync<string>(
                    """() => getComputedStyle(document.querySelector('#upstream-figure .gtitle')).fontStyle""")
                printfn "2.32 style: title=%s; labels=%A" title labels
                Expect.equal title "italic" "Title computed style"
                Expect.sequenceEqual labels [ "Normal style:normal"; "Italic style:italic" ] "Computed styles by label"
            }))
    ]
