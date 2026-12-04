module Plotly.NET.Verso.BrowserTests.HoverSubplotsTests

open Expecto
open Plotly.NET
open PlotlyJS_2_31_HoverSubplots_TestCharts
open PuppeteerSharp
open BrowserHarness

let private hover session chart selector observePoints =
    task {
        use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
        let! target = session.Page.EvaluateFunctionAsync<float[]>(
            """async (json, selector, observePoints) => {
                const {data, layout} = JSON.parse(json);
                const gd = document.body.appendChild(document.createElement('div'));
                gd.id = 'hover-figure';
                await Plotly.newPlot(gd, data, layout);
                if (observePoints) gd.on('plotly_hover', event => {
                    const points = event.points;
                    window.hoverSummary = [points.length, new Set(points.map(p => p.xaxis)).size,
                        new Set(points.map(p => p.yaxis)).size,
                        points.filter(p => p.curveNumber === 0 && p.pointNumber === 0 && p.x === 1 && p.y === 1).length];
                });
                const {left, top, width, height} = gd.querySelector(selector).getBoundingClientRect();
                return [left + width / 2, top + height / 2];
            }""", [| box (GenericChart.toFigureJson chart); box selector; box observePoints |])
        do! session.Page.Mouse.MoveAsync(decimal target[0], decimal target[1])
        use! _label = session.Page.WaitForFunctionAsync(
            "() => document.querySelector('#hover-figure .hoverlayer .hovertext .nums')?.getBoundingClientRect().width > 0",
            WaitForFunctionOptions(Timeout = 5000))
        return ()
    }

let private namedLabels session =
    session.Page.EvaluateFunctionAsync<string[]>(
        """() => [...document.querySelectorAll('#hover-figure .hoverlayer .hovertext')]
            .filter(node => node.getBoundingClientRect().width > 0)
            .map(node => `${node.querySelector('.name').textContent}:${node.querySelector('.nums').textContent}`)""")

[<Tests>]
let tests =
    testList "Plotly.js 2.31 hover expansion" [
        testCaseAsync "shared x expands hover to the three stacked panels but not the separate x2 panel (#6947)" (
            run "2.31-hover-axis" rejectNetwork false (fun session -> task {
                do! hover session (axis ()) ".subplot.xy .points path:first-child" false
                let! labels = namedLabels session
                Expect.sequenceEqual (Array.sort labels) [ "bottom:100"; "middle:10"; "top:1" ] "Visible values are exactly the three points at x = 0 on the shared axis"
            }))
        testCaseAsync "the primary subplot contributes the winning hover point first (#6963)" (
            run "2.31-hover-winning" rejectNetwork false (fun session -> task {
                do! hover session (axis ()) ".subplot.xy2 .points path:nth-child(2)" false
                let! labels = namedLabels session
                Expect.sequenceEqual (Array.sort labels) [ "bottom:200"; "middle:20"; "top:2" ] "All three shared-axis points at x = 1 remain visible"
                let! anchor = session.Page.EvaluateFunctionAsync<string>(
                    """() => {
                        const gd = document.getElementById('hover-figure');
                        const label = gd.querySelector('.hoverlayer .axistext text');
                        const top = label.getBoundingClientRect().top;
                        const middle = gd.querySelector('.draglayer .xy2 .nsewdrag').getBoundingClientRect();
                        const bottom = gd.querySelector('.draglayer .xy3 .nsewdrag').getBoundingClientRect();
                        return top >= middle.bottom && top < bottom.top ? label.textContent : '';
                    }""")
                Expect.equal anchor "1" $"The winning point places the common x label below the hovered middle panel: %A{labels}"
                Expect.equal labels[0] "middle:20" "The winning value is the first drawn label"
            }))
        testCaseAsync "SPLOM hover gives each participating cell at most one point (#6965)" (
            run "2.31-splom-hover" rejectNetwork false (fun session -> task {
                // The center of the first cell is the WebGL point (1, 1).
                do! hover session (splom ()) ".draglayer .xy .nsewdrag" true
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#hover-figure .hoverlayer .hovertext .nums')]
                        .filter(node => node.getBoundingClientRect().width > 0).map(node => node.textContent)""")
                Expect.sequenceEqual labels [ "1"; "1"; "1"; "1" ] "Keep a visible label in each participating cell"
                // Duplicate points already shared a drawn label in 2.31.0; consumers still received both.
                let! points = session.Page.EvaluateExpressionAsync<int[]>("window.hoverSummary")
                Expect.sequenceEqual points [ 4; 1; 4; 4 ] "plotly_hover reports four point-zero entries on one x axis and four distinct y axes"
            }))
    ]
