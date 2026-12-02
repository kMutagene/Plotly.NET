module Plotly.NET.Verso.BrowserTests.PlotlyJS234OverlayZOrderTests

open System
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_OverlayZOrder_TestCharts
open PuppeteerSharp
open BrowserHarness

let observeOverlay source overlays (session: Session) = task {
    let p=session.Page
    let! _ = p.AddScriptTagAsync(AddTagOptions(Content=source))
    let! setup=p.EvaluateFunctionAsync<string>("""async json=>{
        const g=document.body.appendChild(document.createElement('div'));g.id='overlay-z';
        const {data,layout,config}=JSON.parse(json);await Plotly.newPlot(g,data,layout,config);
        if(g._context.doubleClick!==false) throw Error('Separate pointer checks must not trigger autoscale');
        const l=g._fullLayout, r=g.getBoundingClientRect(), xy=(x,y)=>[Math.round(r.left+l.xaxis._offset+l.xaxis.l2p(x)),Math.round(r.top+l.yaxis._offset+l.yaxis.l2p(y))];
        window.overlayEvents={hover:[],click:[],relayouts:0};
        const remember=(kind)=>e=>overlayEvents[kind].push(e.points.map(q=>[q.curveNumber,q.x,q.y]));
        g.on('plotly_hover',remember('hover'));g.on('plotly_click',remember('click'));
        g.on('plotly_relayout',()=>overlayEvents.relayouts++);
        const markers=[...g.querySelectorAll('.cartesianlayer .trace.scatter')].map(n=>{
            const index=n.__data__[0].trace.index;
            const p=n.querySelectorAll('.point')[index===3?1:0], b=p.getBoundingClientRect();
            const point=[b.left+b.width/2,b.top+b.height/2];
            return {index,point,hit:document.elementFromPoint(...point)?.getAttribute('class')};
        }).sort((a,b)=>a.index-b.index);
        const routes=Object.fromEntries(Object.entries(l._plots).map(([id,p])=>[id,p.overlays?.map(o=>o.id)]));
        return JSON.stringify({version:Plotly.version,crossing:xy(.75,1.75),markers,routes,overlay:[l.xaxis2?.overlaying??null,l.yaxis2?.overlaying??null],anchors:g._fullData.map(t=>t.xaxis+t.yaxis)});
    }""",[|box (chart overlays |> GenericChart.toJson)|])
    let info=JObject.Parse setup
    let capture () = task {
        do! p.EvaluateFunctionAsync("() => new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)))")
        let! screenshot=p.ScreenshotDataAsync(ScreenshotOptions())
        let! result=p.EvaluateFunctionAsync<string>("""async (image,x,y)=>{
            const img=new Image();img.src='data:image/png;base64,'+image;await img.decode();
            const c=document.createElement('canvas');c.width=img.width;c.height=img.height;
            const ctx=c.getContext('2d');ctx.drawImage(img,0,0);
            const color=[...ctx.getImageData(x,y,1,1).data];
            const g=document.getElementById('overlay-z');
            const paths=[...g.querySelectorAll('.cartesianlayer .trace.scatter .lines path.js-line')].map(n=>getComputedStyle(n).stroke);
            return JSON.stringify({color,paths});
        }""",[|box (Convert.ToBase64String screenshot);box (int info.["crossing"].[0]);box (int info.["crossing"].[1])|])
        return JObject.Parse result
    }
    let! first=capture ()
    for marker in info.["markers"] do
        do! p.Mouse.MoveAsync(3M,3M)
        let point=marker.["point"]
        let x,y=decimal(float point.[0]),decimal(float point.[1])
        do! p.Mouse.MoveAsync(x,y)
        do! Threading.Tasks.Task.Delay(180)
        do! p.Mouse.ClickAsync(x,y)
    let! routed=p.EvaluateFunctionAsync<string>("() => JSON.stringify(window.overlayEvents)")
    do! p.EvaluateFunctionAsync("""async()=>{
        const g=document.getElementById('overlay-z');
        await Plotly.restyle(g,{zorder:[0,0,0,9]},[0,1,2,3]);
    }""")
    let! updated=capture ()
    do! p.EvaluateFunctionAsync("""async()=>{
        await Plotly.restyle(document.getElementById('overlay-z'),{visible:false},[3]);
    }""")
    let! removed=capture ()
    return info,first,JObject.Parse routed,updated,removed
}

[<Tests>]
let tests =
    testCaseAsync "zorder determines real crossing pixels on four overlaid subplots and preserves pointer routing (#7032)" (async {
        for overlays in [true;false] do
            do! run $"2.34-overlay-zorder-{overlays}" rejectNetwork false (fun s -> task {
                let! setup,first,routed,updated,removed=observeOverlay plotlySource.Value overlays s
                printfn "zorder overlays=%b: %O; %O; %O; %O; %O" overlays setup first routed updated removed
                let tokens (node:JToken) = node |> Seq.map string |> List.ofSeq
                Expect.equal (string setup.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
                Expect.sequenceEqual (tokens setup.["anchors"]) (if overlays then ["xy";"xy2";"x2y";"x2y2"] else List.replicate 4 "xy") "Tagged axis references"
                if overlays then Expect.sequenceEqual (tokens setup.["overlay"]) ["x";"y"] "Truly overlaying axes"
                let verify (frame:JObject) rgba count =
                    Expect.sequenceEqual (frame.["color"] |> Seq.map int) rgba "Crossing pixel color"
                    let paths=tokens frame.["paths"]
                    Expect.hasLength paths count "No stale SVG paths"
                    Expect.hasLength (List.distinct paths) count "Each visible trace appears only once"
                verify first [223;0;48;255] 4
                verify updated [16;48;223;255] 4
                verify removed [223;0;48;255] 3
                Expect.equal (int routed.["relayouts"]) 0 "Each pointer action leaves the measured scales intact"
                for name in ["hover";"click"] do
                    let curves=routed.[name] |> Seq.collect id |> Seq.map(fun p->int p.[0])
                    Expect.sequenceEqual (curves |> Seq.distinct) [0;1;2;3] $"{name} reaches data on every axis pair"
            })
    })
