module Plotly.NET.Verso.BrowserTests.PlotlyJS232TitleStandoffTests

open Expecto
open Plotly.NET
open PlotlyJS_2_32_TitleStandoff_TestCharts
open PuppeteerSharp
open BrowserHarness

let private measure (page: IPage) flipped expectedVersion =
    let figures =
        [| for standoff in [ 0; 24 ] do
               for multiline in [ false; true ] do
                   GenericChart.toFigureJson (titleStandoff flipped multiline standoff) |]
    page.EvaluateFunctionAsync<float[][]>(
        """async (figures, flipped, version) => {
            const results = [];
            for (const [i, json] of figures.entries()) {
                const {data, layout} = JSON.parse(json);
                const g = document.body.appendChild(document.createElement('div'));
                if (Plotly.version !== version) throw Error('Wrong Plotly runtime: ' + Plotly.version);
                await Plotly.newPlot(g, data, layout, {staticPlot: true});
                const measure = (axis, side) => {
                    const title = g.querySelector(`.${axis}title`);
                    const labels = [...g.querySelectorAll(`.${axis}tick > text`)].map(t => t.getBoundingClientRect());
                    if (!title || labels.length !== 4 || labels.some(r => !r.width || !r.height)) {
                        throw Error('Expected a title and four rendered ticks');
                    }
                    const lines = title.querySelectorAll('.line');
                    if ((lines.length || 1) !== 1 + (i % 2)) throw Error('Wrong title line count');
                    const rect = title.getBoundingClientRect();
                    if (!rect.width || !rect.height) throw Error('Empty title geometry');
                    const horizontal = axis === 'x';
                    const low = horizontal ? 'top' : 'left';
                    const high = horizontal ? 'bottom' : 'right';
                    const center = r => (r[low] + r[high]) / 2;
                    if (side === low) {
                        if (!labels.every(r => center(rect) < center(r))) throw Error(`Title not drawn to the ${side}`);
                        return Math.min(...labels.map(r => r[low])) - rect[high];
                    }
                    if (!labels.every(r => center(rect) > center(r))) throw Error(`Title not drawn to the ${side}`);
                    return rect[low] - Math.max(...labels.map(r => r[high]));
                };
                results.push([measure('x', flipped ? 'top' : 'bottom'), measure('y', flipped ? 'left' : 'right')]);
                Plotly.purge(g);
                g.remove();
            }
            return results;
        }""", [| box figures; box flipped; box expectedVersion |])

let private assertSide flipped =
    run $"2.32-title-standoff-{flipped}" rejectNetwork false (fun s -> task {
        use! _script = s.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
        let! geometry = measure s.Page flipped Globals.PLOTLYJS_VERSION
        printfn "2.32 title gaps (flipped=%b): %A" flipped geometry
        for axis in 0..1 do
            let oneZero, twoZero = geometry[0][axis], geometry[1][axis]
            let onePositive, twoPositive = geometry[2][axis], geometry[3][axis]
            Expect.isTrue (abs oneZero < 5.) $"Zero standoff keeps the nearest line by the ticks: {oneZero}px"
            Expect.isTrue (abs (oneZero - twoZero) < 2.) "At zero standoff another line does not move the nearest line"
            Expect.isTrue (abs (onePositive - twoPositive) < 2.) "At positive standoff another line does not move the nearest line"
            // Text boxes include font ascenders and descenders, and Plotly can scoot
            // a title to avoid overlap. The visual gap need not equal the baseline offset.
            for displacement in [ onePositive - oneZero; twoPositive - twoZero ] do
                Expect.isTrue (displacement > 15. && displacement < 27.) $"A 24px request noticeably increases the measured gap: {displacement}px"
    })

[<Tests>]
let tests =
    testList "Plotly.js 2.32 multiline title standoff" [
        testCaseAsync "Bottom and right measure standoff from the nearest line (#6970)" (assertSide false)
        testCaseAsync "Top and left measure standoff from the nearest line (#6970)" (assertSide true)
    ]
