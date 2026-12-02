module Plotly.NET.Verso.BrowserTests.PlotlyJS234MixedHoverTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_MixedHover_TestCharts
open PuppeteerSharp
open BrowserHarness

let measureOverlap source mixed (session: Session) = task {
    let p=session.Page
    let! _ = p.AddScriptTagAsync(AddTagOptions(Content=source))
    let! xy=p.EvaluateFunctionAsync<float[]>("""async json=>{
        const g=document.body.appendChild(document.createElement('div'));g.id='mixed-hover';
        const {data,layout}=JSON.parse(json);await Plotly.newPlot(g,data,layout);
        const a=g._fullLayout.xaxis, rect=g.getBoundingClientRect(), size=g._fullLayout._size;
        if(g._fullLayout.hovermode!=='x') throw Error('Wrong hover mode');
        const point=[rect.x+a._offset+a.l2p(1),rect.y+size.t+size.h/2];
        if(!document.elementFromPoint(...point)?.classList.contains('nsewdrag')) throw Error('Pointer does not hit the plot');
        return point;
    }""",[|box(chart mixed |> GenericChart.toFigureJson)|])
    do! p.Mouse.MoveAsync(decimal xy[0],decimal xy[1])
    let! _ = p.WaitForSelectorAsync(".hoverlayer .hovertext")
    return! p.EvaluateFunctionAsync<string>("""async()=>{
        await new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)));
        const g=document.getElementById('mixed-hover');
        const boxes=[...g.querySelectorAll('.hoverlayer .hovertext')].map(n=>{
            const rect=n.querySelector('rect')?.getBoundingClientRect();
            if(!rect || rect.width<=0 || rect.height<=0) throw Error('Missing label box');
            return {name:n.querySelector('.name').textContent,text:n.querySelector('.nums').textContent,top:rect.top,bottom:rect.bottom,left:rect.left,right:rect.right};
        }).sort((a,b)=>a.top-b.top);
        const maxOverlap=boxes.reduce((max,b,i)=> Math.max(max,...boxes.slice(i+1).map(a=>Math.min(a.bottom,b.bottom)-Math.max(a.top,b.top))),0);
        return JSON.stringify({version:Plotly.version,types:g.data.map(d=>d.type),boxes,maxOverlap});
    }""")
}

[<Tests>]
let tests =
    testCaseAsync "A real pointer finds all six separated scatter and bar hover labels (#6954)" (async {
        for mixed in [true;false] do
            do! run $"2.34-mixed-hover-{mixed}" rejectNetwork false (fun session -> task {
                let! json=measureOverlap plotlySource.Value mixed session
                printfn "Hover boxes mixed=%b: %s" mixed json
                let obs=JObject.Parse json
                let boxes=obs.["boxes"]
                let expected =
                    [ for i in 0..2 do
                          yield $"scatter_{i}", "1.1"
                          if mixed then yield $"bar_{i}", "1"
                          else yield $"control_{i}", $"{i + 1}.6" ] |> List.sort
                let actual = boxes |> Seq.map (fun b -> string b.["name"], string b.["text"]) |> Seq.sort
                Expect.equal (string obs.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
                Expect.sequenceEqual actual expected "Correct name and value for all six CAT 2 labels"
                Expect.isLessThanOrEqual (float obs.["maxOverlap"]) 2.5 "No box overlap beyond the tagged Jasmine tolerance"
            })
    })
