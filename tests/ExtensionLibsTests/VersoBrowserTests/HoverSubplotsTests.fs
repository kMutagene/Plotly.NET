module Plotly.NET.Verso.BrowserTests.HoverSubplotsTests

open Expecto
open Plotly.NET
open PlotlyJS_2_31_HoverSubplots_TestCharts
open PuppeteerSharp
open BrowserHarness

let private hover session chart args subplot =
    task {
        use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
        return! session.Page.EvaluateFunctionAsync<string[]>(
            """async (json, args, subplot) => {
                const {data, layout} = JSON.parse(json);
                const gd = document.body.appendChild(document.createElement('div'));
                await Plotly.newPlot(gd, data, layout);
                Plotly.Fx.hover(gd, JSON.parse(args), subplot);
                await new Promise(requestAnimationFrame);
                return gd._hoverdata.map(p => `${p.curveNumber}:${p.pointNumber}:${p.xaxis._id}:${p.yaxis._id}`);
            }""", [| box (GenericChart.toFigureJson chart); box args; box subplot |])
    }

[<Tests>]
let tests =
    testList "Plotly.js 2.31 hover expansion" [
        testCaseAsync "shared x expands hover to the three stacked panels but not the separate x2 panel (#6947)" (
            run "2.31-hover-axis" rejectNetwork false (fun session -> task {
                let! points = hover session (axis ()) "{\"xval\":0}" "xy"
                Expect.sequenceEqual (Array.sort points) [ "0:0:x:y"; "1:0:x:y2"; "2:0:x:y3" ] "Include exactly the other traces on x"
            }))
        testCaseAsync "the primary subplot contributes the winning hover point first (#6963)" (
            run "2.31-hover-winning" rejectNetwork false (fun session -> task {
                let! points = hover session (axis ()) "{\"xval\":1}" "xy2"
                Expect.equal points.Length 3 "Hover expands over shared x"
                Expect.equal points[0] "1:1:x:y2" "The middle panel is the primary subplot"
            }))
        testCaseAsync "SPLOM hover gives each participating cell at most one point (#6965)" (
            run "2.31-splom-hover" rejectNetwork false (fun session -> task {
                let! points = hover session (splom ()) "{}" "xy"
                Expect.sequenceEqual (Array.sort points) [ "0:0:x:y"; "0:0:x:y2"; "0:0:x:y3"; "0:0:x:y4" ] "Retain genuine cross-cell points without reselecting the primary cell"
            }))
    ]
