module Plotly.NET.Verso.BrowserTests.PlotlyJS233RuntimeTests

open System
open Expecto
open Plotly.NET
open PlotlyJS_2_33_RuntimeFixes_TestCharts
open PuppeteerSharp
open BrowserHarness

let private json = GenericChart.toFigureJson
let unicodeExpected = [| "µ mean"; "σ scale"; "São Paulo"; "東京" |]

let private waitForUnicodeLabels (session: Session) =
    task {
        use! _ready = session.Page.WaitForFunctionAsync("() => document.querySelectorAll('.textpoint text').length === 4")
        return! session.Page.EvaluateFunctionAsync<string[]>(
            "() => [Plotly.version, ...Array.from(document.querySelectorAll('.textpoint text'), n => n.textContent)]")
    }

let unicodeTagged source session =
    task {
        use! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
        do! session.Page.EvaluateFunctionAsync(
            """async json => {const f=JSON.parse(json); await Plotly.newPlot(document.body.appendChild(document.createElement('div')), f.data, f.layout, {staticPlot:true});}""",
            [|box (json (unicodeLabels ()))|])
        return! waitForUnicodeLabels session
    }

[<Tests>]
let unicode =
    testCaseAsync "Full offline bundle parses and renders unchanged Unicode labels (#6992 dependency control)" (
        run "2.33-unicode-labels" rejectNetwork false (fun s -> task {
            let embedded =
                unicodeLabels ()
                |> Chart.withDisplayOptions(DisplayOptions.init(PlotlyJSReference = PlotlyJSReference.Full))
                |> GenericChart.toEmbeddedHTML
            do! insert s "unicode" embedded
            let! labels = waitForUnicodeLabels s
            Expect.sequenceEqual labels (Array.append [| "2.33.0" |] unicodeExpected) "Offline browser chart; this is not a change to the user data"
            Expect.isEmpty s.ScriptRequests "Full does not fetch a script"
        }))

let shadowPointer source useShadow scaled (session: Session) =
    task {
        do! session.Page.SetViewportAsync(ViewPortOptions(Width = 1150, Height = 450))
        use! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
        let! target = session.Page.EvaluateFunctionAsync<float[]>(
            """async (wire, useShadow, scaled) => {
                const f=JSON.parse(wire);
                const host=document.body.appendChild(document.createElement('div'));
                host.style.cssText='width:480px;height:300px;transform-origin:0 0;';
                if (scaled) host.style.transform='scale(2,1)';
                const container=useShadow?host.attachShadow({mode:'open'}):host;
                if (useShadow) {
                    // The page's Plotly stylesheet does not cross the shadow boundary.
                    // Both versions receive their unmodified CSS rules inside this root.
                    const global=document.getElementById('plotly.js-style-global');
                    const local=container.appendChild(document.createElement('style'));
                    local.textContent=Array.from(global.sheet.cssRules, rule=>rule.cssText).join('\n');
                }
                const graph=container.appendChild(document.createElement('div'));
                await Plotly.newPlot(graph,f.data,f.layout,{displayModeBar:false});
                window.hoverPoint='none';
                graph.on('plotly_hover',e=>{window.hoverPoint=`${e.points[0].pointNumber}:${e.points[0].x}:${e.points[0].y}`;});
                const el=graph.querySelectorAll('.scatterlayer .point')[1];
                if (!el) throw Error('Missing the second plotted marker');
                const r=el.getBoundingClientRect();
                const xy=[r.x+r.width/2,r.y+r.height/2];
                const hit=(useShadow?container:document).elementFromPoint(...xy);
                if (!hit?.closest('.nsewdrag')) throw Error('Mouse would miss the actual drag layer: '+JSON.stringify({xy,hit:hit?.outerHTML.slice(0,150)}));
                const m=host.getBoundingClientRect();
                if (m.width!==(scaled?960:480)) throw Error('Host scale did not affect the geometry');
                return xy;
            }""", [|box (json (pointerPoints ()));box useShadow;box scaled|])
        do! session.Page.Mouse.MoveAsync(1100M, 420M)
        do! session.Page.Mouse.MoveAsync(decimal target[0], decimal target[1])
        let! point = session.Page.EvaluateFunctionAsync<string>(
            """async () => {
                const end=performance.now()+250;
                while (window.hoverPoint==='none' && performance.now()<end) await new Promise(requestAnimationFrame);
                return window.hoverPoint;
            }""")
        let! version = session.Page.EvaluateExpressionAsync<string>("Plotly.version")
        return version, target, point
    }

[<Tests>]
let shadowDom =
    testCaseAsync "Pointer at a real marker crosses a transformed shadow host (#6996)" (async {
        for useShadow, scaled in [true,true; true,false; false,true] do
            do! run $"2.33-shadow-host-{useShadow}-{scaled}" rejectNetwork false (fun session -> task {
                let! version, cursor, point = shadowPointer plotlySource.Value useShadow scaled session
                printfn "2.33 pointer shadow=%b scaled=%b cursor=%A point=%s" useShadow scaled cursor point
                Expect.equal version "2.33.0" "Exact bundled script"
                Expect.equal point "1:5:2" "The real pointer lands on the second data point"
            })
    })

let private drag (page: IPage) (xy: float array) dx dy =
    task {
        do! page.Mouse.MoveAsync(decimal xy[0], decimal xy[1])
        do! page.Mouse.DownAsync()
        for i in 1..6 do
            do! page.Mouse.MoveAsync(decimal xy[0] + (decimal i/6M)*dx, decimal xy[1] + (decimal i/6M)*dy)
        do! page.Mouse.UpAsync()
    }

/// Measure a real scrollbox, the anchor and the first entry after each physical drag.
let legendInteraction (page: IPage) (graphId: string) =
    let point kind =
        page.EvaluateFunctionAsync<float[]>(
            """(id,kind) => {
                const g=document.getElementById(id), l=g.querySelector('.legend');
                const selector=kind==='thumb'?'.scrollbar':'.bg';
                const n=l.querySelector(selector), r=n.getBoundingClientRect();
                const xy=kind==='thumb'?[r.left+r.width/2,r.top+r.height/2]:[r.left+3,r.top+3];
                if (r.width<=0 || r.height<=0 || !l.contains(document.elementFromPoint(...xy))) throw Error('Drag target not rendered: '+kind);
                if (kind==='thumb' && document.elementFromPoint(...xy)!==n) throw Error('Pointer cannot reach scrollbar');
                return xy;
            }""", [|box graphId;box kind|])
    let metric () =
        page.EvaluateFunctionAsync<float[]>(
            """async id => {
                await new Promise(r=>requestAnimationFrame(()=>requestAnimationFrame(r)));
                const g=document.getElementById(id), l=g.querySelector('.legend');
                const scroll=l.querySelector('.scrollbox');
                const t=l.transform.baseVal.consolidate().matrix;
                return [t.e,t.f,g._fullLayout.legend.x,g._fullLayout.legend.y,
                    scroll.transform.baseVal.consolidate()?.matrix.f || 0,scroll.querySelector('.legendtext').getBoundingClientRect().top];
            }""", [|box graphId|])
    task {
        let! before = metric ()
        let! thumb = point "thumb"
        do! drag page thumb 0M 23M
        let! afterThumb = metric ()
        let! body = point "body"
        do! drag page body -32M 19M
        let! afterBody = metric ()
        return [|before; afterThumb; afterBody|]
    }

let editLegend source editable (session: Session) =
    task {
        do! session.Page.SetViewportAsync(ViewPortOptions(Width=1050, Height=620))
        let! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
        let! version = session.Page.EvaluateFunctionAsync<string>(
            """async (wire, editable) => {
                const f=JSON.parse(wire), g=document.body.appendChild(document.createElement('div'));
                if (f.config?.edits?.legendPosition!==true) throw Error('Expected Edits.init legend-position config');
                g.id='legend-scroll-control';
                await Plotly.newPlot(g,f.data,f.layout,{...f.config,edits:{legendPosition:editable},displayModeBar:false});
                if (g._context.edits.legendPosition!==editable || g.querySelectorAll('.legend .legendtext').length!==22 ||
                    g._fullLayout.legend._height<=g._fullLayout.legend._maxHeight) throw Error('Legend must overflow with intended editing setting');
                return Plotly.version;
            }""", [|box (GenericChart.toJson (overflowingLegend ()));box editable|])
        let! obs = legendInteraction session.Page "legend-scroll-control"
        return version, obs
    }

let legendOutcomes (obs: float[][]) =
    let a,b,c=obs[0],obs[1],obs[2]
    let sameAnchor (x:float[]) (y:float[]) = Array.forall2 (fun u v -> abs (u-v)<0.01) x.[0..3] y.[0..3]
    let scrollDiff = b[4]-a[4]
    let firstEntryRelativeY = (b[5]-b[1])-(a[5]-a[1])
    scrollDiff < -5. && abs (firstEntryRelativeY-scrollDiff)<1., sameAnchor a b, not (sameAnchor b c)

[<Tests>]
let legendScrollbar =
    testCaseAsync "Overflowing legend thumb scrolls without moving editable anchor; body still moves (#6997)" (async {
        for editable in [true;false] do
            do! run $"2.33-legend-scroll-{editable}" rejectNetwork false (fun session -> task {
                let! version, obs = editLegend plotlySource.Value editable session
                printfn "2.33 legend editable=%b: %A" editable obs
                Expect.equal version "2.33.0" "Exact bundled script"
                Expect.equal (legendOutcomes obs) (true, true, editable) "Measured scroll, stationary anchor, and body movement only when editable"
            })
    })

let projection source (session: Session) =
    task {
        let! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
        return! session.Page.EvaluateFunctionAsync<float[]>(
            """async figures => {
                const width=640, height=640;
                const g=document.body.appendChild(document.createElement('div'));
                const canvas=document.createElement('canvas'); canvas.width=width; canvas.height=height;
                const ctx=canvas.getContext('2d');
                const masks=[];
                for(const f of figures.map(s=>JSON.parse(s))) {
                    if (f.data[0].type!=='mesh3d') throw Error('Not the non-surface mesh3d probe');
                    await Plotly.newPlot(g,f.data,f.layout,{staticPlot:true});
                    if(!g._fullLayout.scene._scene || g._fullLayout.scene.camera.projection.type!=='orthographic') throw Error('Expected fixed 3D scene');
                    const img=new Image(); img.src=await Plotly.toImage(g,{format:'png',width,height,scale:1}); await img.decode();
                    ctx.clearRect(0,0,width,height); ctx.drawImage(img,0,0);
                    const d=ctx.getImageData(0,0,width,height).data, mask=new Set();
                    for(let i=0;i<d.length;i+=4) if(d[i]>180 && d[i+1]<80 && d[i+2]>180) mask.add(i/4);

                    // Ensure the old/new samples use the exact same Float32-visible coordinates.
                    if(!['x','y','z'].every(k=>f.data[0][k].every(v=>Math.fround(v)===v))) throw Error('A vertex is itself unrepresentable');
                    masks.push(mask);
                }
                const [reference,high,ordinary]=masks;
                if(reference.size<100 || ordinary.size<100) throw Error('Recentered or ordinary mesh did not draw');
                const compare = a => {
                    const inter=[...a].filter(k=>reference.has(k)).length;
                    return inter/(a.size+reference.size-inter);
                };
                const right = a => [...a].reduce((x,k)=>Math.max(x,k%width),0);
                const center = a => a.size ? [...a].reduce((x,k)=>x+(k%width),0)/a.size : -1;
                return [compare(high),compare(ordinary),reference.size,high.size,ordinary.size,
                    right(reference),right(high),right(ordinary),center(reference),center(high),center(ordinary)];
            }""", [|box ([| 0.; highMeshOffset; 1024. |] |> Array.map (projectedTriangle >> json))|])
    }

[<Tests>]
let projectionPrecision =
    testCaseAsync "Large translated mesh preserves the recentered face projection (#6998)" (
        run "2.33-3d-projection" rejectNetwork false (fun session -> task {
            let! obs = projection plotlySource.Value session
            printfn "2.33 mesh projection [IoU high/ordinary, areas, right edges, x centroids]: %A" obs
            Expect.isGreaterThan obs[0] 0.95 "Large offsets preserve the reference silhouette"
            Expect.isGreaterThan obs[1] 0.99 "Ordinary scale agrees with recentered reference"
            Expect.isLessThan (abs(obs[5]-obs[6])) 2. "Projected right edge near recentered landmark"
        }))
