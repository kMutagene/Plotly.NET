module Plotly.NET.Verso.BrowserTests.PlotlyJS232TickAnglesTests

open Expecto
open Plotly.NET
open PlotlyJS_2_32_TickAngles_TestCharts
open PuppeteerSharp
open BrowserHarness

/// Read geometry rather than the layout tickangle setting, which is still 'auto'.
let measure (page: IPage) chart divided expectedVersion =
    page.EvaluateFunctionAsync<string[][]>(
        """async (json, divided, version) => {
            const {data, layout} = JSON.parse(json);
            const g = document.body.appendChild(document.createElement('div'));
            if (Plotly.version !== version) throw Error('Wrong Plotly runtime: ' + Plotly.version);
            await Plotly.newPlot(g, data, layout, {staticPlot: true});
            const axis = g._fullLayout.xaxis;
            if (divided ? axis.type !== 'multicategory' || !axis.showdividers || axis.tickson !== 'labels' :
                          axis.type !== 'category' || axis.tickson !== 'boundaries' || axis.showdividers) {
                throw Error(`Wrong tick mode: ${axis.type} / ${axis.tickson} / ${axis.showdividers}`);
            }
            if (divided && !g.querySelector('.xdivider')) throw Error('No multicategory divider was drawn');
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
                let! _ = s.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
                let! obs = measure s.Page (boundaryAngles ()) false Globals.PLOTLYJS_VERSION
                printfn "2.32 boundary labels: %A" obs
                let cropped = List.take 2 longLabels
                Expect.sequenceEqual obs [ angles 30 longLabels; angles 0 cropped; angles 30 cropped; angles 45 cropped ] "Main, no-overlap, wide-tick, and explicit-angle labels"
            }))
        testCaseAsync "Dividers select an automatic angle independently of boundary ticks (#6967)" (
            run "2.32-divider-angles" rejectNetwork false (fun s -> task {
                let! _ = s.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
                let! obs = measure s.Page (dividerAngles ()) true Globals.PLOTLYJS_VERSION
                printfn "2.32 divider labels: %A" obs
                Expect.sequenceEqual obs [ angles 30 longLabels; angles 45 longLabels ] "Automatic and explicit rotations with actual multicategory dividers"
            }))
    ]
