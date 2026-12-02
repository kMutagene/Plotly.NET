module Plotly.NET.Verso.BrowserTests.PlotlyJS232TickAnglesTests

open Expecto
open Plotly.NET
open PlotlyJS_2_32_TickAngles_TestCharts
open PuppeteerSharp
open BrowserHarness

/// Read geometry rather than the layout tickangle setting, which is still 'auto'.
let private measure (page: IPage) chart divided expectedVersion =
    page.EvaluateFunctionAsync<string[][]>(
        """async (json, divided, version) => {
            const {data, layout} = JSON.parse(json);
            const g = document.body.appendChild(document.createElement('div'));
            if (Plotly.version !== version) throw Error('Wrong Plotly runtime: ' + Plotly.version);
            await Plotly.newPlot(g, data, layout, {staticPlot: true});
            const visiblePaths = selector => [...g.querySelectorAll(selector)]
                .map(n => n.getBoundingClientRect()).filter(r => r.height > 0).map(r => r.left);
            const ticks = visiblePaths('path.xtick');
            const dividers = visiblePaths('path.xdivider');
            const points = [...g.querySelectorAll('.scatterlayer path.point')].map(n => {
                const r = n.getBoundingClientRect();
                return r.left + r.width / 2;
            });
            const near = (a, b) => Math.abs(a - b) < 1;
            const mid = (a, b) => (a + b) / 2;
            if (points.length !== 3) throw Error(`Expected three category landmarks, got ${points}`);
            if (divided) {
                if (!dividers.some(x => near(x, mid(points[1], points[2]))) ||
                    !points.every(p => ticks.some(x => near(x, p)))) {
                    throw Error(`Expected a group divider and ticks at category centers: ${points}; ${ticks}; ${dividers}`);
                }
            } else if (dividers.length || ![0, 1].every(i => ticks.some(x => near(x, mid(points[i], points[i + 1])))) ||
                       points.some(p => ticks.some(x => near(x, p)))) {
                throw Error(`Expected boundary ticks without dividers: ${points}; ${ticks}; ${dividers}`);
            }
            const read = () => [...g.querySelectorAll('.xtick > text')].map(n => {
                const m = /rotate\(([-\d.]+)/.exec(n.getAttribute('transform') || '');
                return `${n.textContent}:${Math.round(Number(m?.[1] || 0) * 100) / 100}`;
            });
            const result = [read()];
            if (!divided) {
                await Plotly.relayout(g, 'xaxis.range', [-0.4, 1.4]);
                result.push(read());
                await Plotly.relayout(g, 'xaxis.tickwidth', 30);
                result.push(read());
            }
            await Plotly.relayout(g, 'xaxis.tickangle', 45);
            result.push(read());
            Plotly.purge(g);
            g.remove();
            return result;
        }""", [| box (GenericChart.toFigureJson chart); box divided; box expectedVersion |])

let private angles angle labels = labels |> List.map (fun text -> $"{text}:{angle}") |> List.toArray

[<Tests>]
let tests =
    testList "Plotly.js 2.32 automatic tick angles" [
        testCaseAsync "Boundary ticks select 30 degrees on overlap before and after relayout (#6967)" (
            run "2.32-boundary-angles" rejectNetwork false (fun s -> task {
                use! _script = s.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
                let! obs = measure s.Page (boundaryAngles ()) false Globals.PLOTLYJS_VERSION
                printfn "2.32 boundary labels: %A" obs
                let cropped = List.take 2 longLabels
                Expect.sequenceEqual obs [ angles 30 longLabels; angles 0 cropped; angles 30 cropped; angles 45 cropped ] "Main, no-overlap, wide-tick, and explicit-angle labels"
            }))
        testCaseAsync "Dividers select an automatic angle independently of boundary ticks (#6967)" (
            run "2.32-divider-angles" rejectNetwork false (fun s -> task {
                use! _script = s.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
                let! obs = measure s.Page (dividerAngles ()) true Globals.PLOTLYJS_VERSION
                printfn "2.32 divider labels: %A" obs
                Expect.sequenceEqual obs [ angles 30 longLabels; angles 45 longLabels ] "Automatic and explicit rotations with actual multicategory dividers"
            }))
    ]
