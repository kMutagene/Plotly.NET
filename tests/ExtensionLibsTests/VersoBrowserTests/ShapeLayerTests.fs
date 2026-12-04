module Plotly.NET.Verso.BrowserTests.ShapeLayerTests

open Expecto
open Plotly.NET
open PlotlyJS_2_31_ShapeLayer_TestCharts
open PuppeteerSharp
open BrowserHarness

[<Tests>]
let tests =
    testCaseAsync "configured and interactively drawn rectangles paint between grid and trace (#6927)" (
        run "2.31-shape-between" rejectNetwork false (fun session -> task {
            use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
            let! corners = session.Page.EvaluateFunctionAsync<float[]>(
                """async json => {
                    const {data, layout} = JSON.parse(json);
                    const gd = document.body.appendChild(document.createElement('div'));
                    gd.id = 'shape-figure';
                    await Plotly.newPlot(gd, data, layout);
                    const {left, top, width, height} = gd.querySelector('.nsewdrag').getBoundingClientRect();
                    return [left + width * .10, top + height * .10, left + width * .24, top + height * .24];
                }""", [| box (GenericChart.toFigureJson (between ())) |])
            do! session.Page.Mouse.MoveAsync(decimal corners[0], decimal corners[1])
            do! session.Page.Mouse.DownAsync()
            do! session.Page.Mouse.MoveAsync(decimal corners[2], decimal corners[3])
            do! session.Page.Mouse.UpAsync()
            use! _drawn = session.Page.WaitForFunctionAsync("() => document.querySelectorAll('#shape-figure .shape-group path').length === 2")
            let! painted = session.Page.EvaluateFunctionAsync<string[]>(
                """() => {
                    const gd = document.querySelector('#shape-figure');
                    const grid = gd.querySelector('.gridlayer .xgrid');
                    const trace = gd.querySelector('.scatterlayer path.js-line');
                    const shapes = [...gd.querySelectorAll('.shape-group path')];
                    const follows = (a, b) => Boolean(a.compareDocumentPosition(b) & Node.DOCUMENT_POSITION_FOLLOWING);
                    return shapes.filter(s => {
                        const {width, height} = s.getBoundingClientRect();
                        return width > 0 && height > 0 && follows(grid, s) && follows(s, trace);
                    }).map(s => getComputedStyle(s).fill);
                }""")
            Expect.sequenceEqual painted [ "rgb(255, 215, 0)"; "rgb(218, 112, 214)" ] "The gold configured and orchid drawn rectangles both paint between the grid and the line"
        }))
