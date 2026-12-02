module Plotly.NET.Verso.BrowserTests.PlotlyJS234ScatterGlPanTests

open System
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_ScatterGlPan_TestCharts
open PuppeteerSharp
open PuppeteerSharp.Input
open BrowserHarness

let measurePan source dateAxis (session: Session) = task {
    let page=session.Page
    let! _=page.AddScriptTagAsync(AddTagOptions(Content=source))
    let! activation=page.EvaluateFunctionAsync<string>("""async json=>{
        const g=document.body.appendChild(document.createElement('div'));g.id='pan-repro';
        const {data,layout}=JSON.parse(json);await Plotly.newPlot(g,data,layout,{});
        if(g._fullData[0].type!=='scattergl'||g._fullLayout.dragmode!=='pan')throw Error('Not an interactive GL pan chart');
        window.gesture={down:false,ups:0,relayouts:0};
        document.addEventListener('mousedown',()=>gesture.down=true,true);
        document.addEventListener('mouseup',()=>{gesture.down=false;gesture.ups++;},true);
        g.on('plotly_relayout',()=>gesture.relayouts++);
        const rect=g.querySelector('.nsewdrag').getBoundingClientRect();
        const xy=[rect.x+rect.width*0.45,rect.y+rect.height*0.58];
        if(!document.elementFromPoint(...xy)?.classList.contains('nsewdrag'))throw Error('Pan does not hit the drag layer');
        return JSON.stringify({version:Plotly.version,type:g._fullLayout.xaxis.type,x:xy[0],y:xy[1]});
    }""",[|box (chart dateAxis |> GenericChart.toFigureJson)|])
    let info=JObject.Parse activation
    let x,y=decimal(float info.["x"]),decimal(float info.["y"])
    let capture () = task {
        do! page.EvaluateFunctionAsync("() => new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)))")
        let! png=page.ScreenshotDataAsync(ScreenshotOptions())
        let! values=page.EvaluateFunctionAsync<string>("""async png=>{
            const img=new Image();img.src='data:image/png;base64,'+png;await img.decode();
            const c=document.createElement('canvas');c.width=img.width;c.height=img.height;
            const ctx=c.getContext('2d');ctx.drawImage(img,0,0);
            const d=ctx.getImageData(0,0,c.width,c.height).data;
            let count=0,sum=0, min=c.width,max=0;
            for(let p=0;p<d.length;p+=4){
                if(d[p]>160&&d[p+1]<90&&d[p+2]>150){const x=(p/4)%c.width;count++;sum+=x;min=Math.min(min,x);max=Math.max(max,x);}
            }
            const g=document.getElementById('pan-repro');const range=g._fullLayout.xaxis.range;
            return JSON.stringify({count,cx:count?sum/count:null,min,max,range,finiteRange:range.map(g._fullLayout.xaxis.r2l).every(Number.isFinite),...gesture});
        }""",[|box(Convert.ToBase64String png)|])
        return JObject.Parse values
    }
    let! before=capture ()
    do! page.Mouse.MoveAsync(x,y)
    do! page.Mouse.DownAsync()
    do! page.Mouse.MoveAsync(x+82M,y,MoveOptions(Steps=5))
    let! held=capture ()  // Screenshot is taken while the physical button is still down.
    do! page.Mouse.UpAsync()
    let! after=capture ()
    return info,[|before;held;after|]
}

[<Tests>]
let tests =
    testCaseAsync "ScatterGL keeps visible points while the mouse is still held during an ISO-date pan (#7018)" (async {
        for date in [true;false] do
            do! run $"2.34-drag-gl-{date}" rejectNetwork false (fun session -> task {
                let! info,frames=measurePan plotlySource.Value date session
                printfn "ScatterGL during dateAxis=%b drag: %O; %s" date info (Newtonsoft.Json.JsonConvert.SerializeObject(frames))
                Expect.equal (string info.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
                Expect.equal (string info.["type"]) (if date then "date" else "linear") "Date input and numeric control"
                Expect.isTrue (frames[1].["down"].ToObject<bool>()) "Captured before mouseup, not a final redraw"
                Expect.equal (int frames[1].["ups"]) 0 "No release yet"
                Expect.equal (int frames[1].["relayouts"]) 0 "No finished relayout yet"
                Expect.equal (int frames[2].["ups"]) 1 "Finished frame follows release"
                for frame in frames do
                    Expect.isGreaterThan (int frame.["count"]) 400 "Actual visible magenta point pixels"
                    Expect.isTrue (frame.["finiteRange"].ToObject<bool>()) "Finite range diagnostic"
                let center i=float frames[i].["cx"]
                Expect.isGreaterThan (center 1 - center 0) 30. "Trace visibly moves while held"
                Expect.isGreaterThan (center 2 - center 0) 30. "Shift remains after the gesture"
            })
    })
