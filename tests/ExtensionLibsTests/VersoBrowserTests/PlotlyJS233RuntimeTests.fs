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
            Expect.sequenceEqual labels (Array.append [| Globals.PLOTLYJS_VERSION |] unicodeExpected) "Offline browser chart; this is not a change to the user data"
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
                host.id='shadow-pointer-host';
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
                graph.id='shadow-pointer-plot';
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
        let! hover = session.Page.EvaluateFunctionAsync<string[]>(
            """async () => {
                const end=performance.now()+250;
                while (window.hoverPoint==='none' && performance.now()<end) await new Promise(requestAnimationFrame);
                const host=document.getElementById('shadow-pointer-host');
                const plot=(host.shadowRoot || host).querySelector('#shadow-pointer-plot');
                const label=plot.querySelector('.hoverlayer .hovertext .nums');
                const visible=label && label.getBoundingClientRect().width>0 && getComputedStyle(label).visibility==='visible';
                return [window.hoverPoint,visible?label.textContent:''];
            }""")
        let! version = session.Page.EvaluateExpressionAsync<string>("Plotly.version")
        return version, target, hover
    }

[<Tests>]
let shadowDom =
    testCaseAsync "Pointer at a real marker crosses a transformed shadow host (#6996)" (async {
        for useShadow, scaled in [true,true; true,false; false,true] do
            do! run $"2.33-shadow-host-{useShadow}-{scaled}" rejectNetwork false (fun session -> task {
                let! version, cursor, hover = shadowPointer plotlySource.Value useShadow scaled session
                printfn "2.33 pointer shadow=%b scaled=%b cursor=%A hover=%A" useShadow scaled cursor hover
                Expect.equal version Globals.PLOTLYJS_VERSION "Exact bundled script"
                Expect.sequenceEqual hover [ "1:5:2"; "(5, 2)" ] "The pointer shows the second marker's coordinates and emits the matching point"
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
                const frame=l.querySelector('.bg').getBoundingClientRect();
                const labels=[...l.querySelectorAll('.legendtext')];
                const visible=labels.filter(n=>{
                    const r=n.getBoundingClientRect(), y=r.top+r.height/2;
                    return y>=frame.top && y<=frame.bottom;
                });
                return [frame.left,frame.top,g.layout.legend.x,g.layout.legend.y,
                    labels[0].getBoundingClientRect().top-frame.top,labels.indexOf(visible[0]),visible.length];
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
                    !g.querySelector('.legend .scrollbar')?.getBoundingClientRect().height) throw Error('Legend must visibly overflow with intended editing setting');
                return Plotly.version;
            }""", [|box (GenericChart.toJson (overflowingLegend ()));box editable|])
        let! obs = legendInteraction session.Page "legend-scroll-control"
        return version, obs
    }

let legendOutcomes editable (obs: float[][]) =
    let a,b,c=obs[0],obs[1],obs[2]
    let sameAnchor (x:float[]) (y:float[]) = Array.forall2 (fun u v -> abs (u-v)<0.01) x.[0..3] y.[0..3]
    let scrolled = b[4]-a[4] < -5. && a[5]=0. && b[5]>0. && b[6]>0.
    let moved = c[0] < b[0]-5. && c[1] > b[1]+5. && c[2] < b[2] && c[3] < b[3]
    let unchangedScroll = abs (c[4]-b[4])<1. && b[5]=c[5]
    scrolled, sameAnchor a b, unchangedScroll && (if editable then moved else sameAnchor b c)

[<Tests>]
let legendScrollbar =
    testCaseAsync "Overflowing legend thumb scrolls without moving editable anchor; body still moves (#6997)" (async {
        for editable in [true;false] do
            do! run $"2.33-legend-scroll-{editable}" rejectNetwork false (fun session -> task {
                let! version, obs = editLegend plotlySource.Value editable session
                printfn "2.33 legend editable=%b: %A" editable obs
                Expect.equal version Globals.PLOTLYJS_VERSION "Exact bundled script"
                let scrolled, anchorStable, bodyAsExpected = legendOutcomes editable obs
                Expect.isTrue scrolled "Later entries replace the first visible entry when the thumb is dragged"
                Expect.isTrue anchorStable "The thumb leaves both the visible frame and saved anchor stationary"
                Expect.isTrue bodyAsExpected "The body moves only when editable and retains the visible scroll position"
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
                    if(f.layout.scene.camera.projection.type!=='orthographic') throw Error('Expected fixed orthographic input');
                    await Plotly.newPlot(g,f.data,f.layout,{staticPlot:true});
                    // Matching silhouettes alone cannot detect a shared perspective fallback.
                    const projection=g._fullLayout.scene.camera.projection.type;
                    if(projection!=='orthographic') throw Error('Mesh3D must render with an orthographic camera: '+projection);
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

let private taggedSurface () =
    let a = typeof<Session>.Assembly
    let name = a.GetManifestResourceNames() |> Array.find (fun n -> n.EndsWith("2.33.SurfaceTimeRange.json", StringComparison.Ordinal))
    use stream = a.GetManifestResourceStream(name)
    use reader = new System.IO.StreamReader(stream)
    reader.ReadToEnd()

let surfacePrecision source (session: Session) =
    task {
        let! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
        return! session.Page.EvaluateFunctionAsync<float[]>(
            """async (tagged,wired) => {
                const input=JSON.parse(tagged), f=JSON.parse(wired);
                const trace=input.data[0], wrapped=f.data[0];
                const equals=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
                for(const k of ['type','x','y','z']) if(!equals(trace[k],wrapped[k])) throw Error('Tag and .NET differ on '+k);
                if (!['center','eye'].every(k=>['x','y','z'].every(c=>input.layout.scene.camera[k][c]===f.layout.scene.camera[k][c]))) {
                    throw Error('Tag and .NET camera differ');
                }
                if (f.layout.scene.yaxis.type!=='date' || !equals(f.layout.scene.aspectratio,input.layout.scene.aspectratio)) {
                    throw Error('Tag and .NET date axis or aspect ratio differ');
                }
                // Give only the surface a distinctive color so the public PNG can
                // separate its silhouette from the chart's axes and title.
                Object.assign(wrapped,{showscale:false,colorscale:[[0,'#ff00ff'],[1,'#ff00ff']],
                    lighting:{ambient:1,diffuse:0,specular:0}});
                const width=800,height=600,scale=2;
                const g=document.body.appendChild(document.createElement('div'));
                const canvas=document.createElement('canvas'); canvas.width=width*scale; canvas.height=height*scale;
                const ctx=canvas.getContext('2d');
                const plot=figure=>Plotly.newPlot(g,figure.data,figure.layout,{staticPlot:true,plotGlPixelRatio:scale});
                const capture=async ()=>{
                    const img=new Image(); img.src=await Plotly.toImage(g,{format:'png',width,height,scale}); await img.decode();
                    ctx.clearRect(0,0,canvas.width,canvas.height); ctx.drawImage(img,0,0);
                    const d=ctx.getImageData(0,0,canvas.width,canvas.height).data, mask=new Set();
                    for(let i=0;i<d.length;i+=4) if(d[i]>180 && d[i+1]<80 && d[i+2]>180) mask.add(i/4);
                    if(mask.size<1000) throw Error('No actual surface pixels: '+mask.size);
                    return mask;
                };
                await plot(f);
                const dated=await capture();
                // Use the fitted date range, not a differently cropped numerical plot.
                const axis=g._fullLayout.scene.yaxis;
                const t=wrapped.y.map(value=>axis.r2l(value));
                const center=(t[0]+t[1])/2;
                const span=t[1]-t[0];
                if(center<1e12 || span!==3600000) throw Error('Expected a short span at a large date offset');
                const fittedRange=axis.range.map(y=>axis.r2l(y)-center);
                const control=structuredClone(f);
                control.data[0].y=t.map(y=>y-center);
                control.layout.scene.yaxis={type:'linear',range:[...fittedRange]};
                await plot(control);
                // A second far-offset plot can match the dated silhouette even on the affected tag.
                const y=g._fullData[0].y;
                if(y.length!==2 || y[0]!==-span/2 || y[1]!==span/2) {
                    throw Error('Surface reference y endpoints must be centered at zero: '+y);
                }
                const linear=g._fullLayout.scene.yaxis;
                const [lo,hi]=linear.range;
                if(linear.type!=='linear' || ![lo,hi].every((v,i)=>Math.abs(v-fittedRange[i])<1) || !(Math.abs(lo+hi)<2)) {
                    throw Error('Surface reference must use the recentered fitted y range: '+linear.range);
                }
                const near=await capture();
                const inter=[...dated].filter(k=>near.has(k)).length;
                const union=dated.size+near.size-inter;
                return [inter/union,union-inter,dated.size,near.size];
            }""", [|box (taggedSurface ()); box (json (smallTimeSurface ()))|])
    }

[<Tests>]
let smallTimeRange =
    testCaseAsync "Small time-range surface agrees with its recentered geometry (#6999)" (
        run "2.33-surface-local" rejectNetwork false (fun session -> task {
            let! obs = surfacePrecision plotlySource.Value session
            printfn "2.33 surface [IoU, changed pixels, coverage sizes]: %A" obs
            Expect.isGreaterThan obs[0] 0.985 "Projected surface coverage must agree with the recentered reference"
        }))

let private isoWires volume =
    let cases = [|
        [ "isomin", Some 3.; "isomax", None ]; [ "isomin", None; "isomax", Some 5. ]; []
        [ "isomin", Some 3.; "isomax", Some 5. ]; [ "isomin", Some 3.; "isomax", Some 8. ]
        [ "isomin", Some 2.; "isomax", Some 5. ]; [ "isomin", Some 2.; "isomax", Some 8. ]
    |]
    cases |> Array.map (fun bounds ->
        let f = Newtonsoft.Json.Linq.JObject.Parse(json (isoGridChart volume))
        let data = f.["data"].[0]
        for key,value in bounds do
            data.[key] <- match value with Some limit -> new Newtonsoft.Json.Linq.JValue(limit) | None -> Newtonsoft.Json.Linq.JValue.CreateNull()
        f.ToString(Newtonsoft.Json.Formatting.None))

let isoLimits source expectedVersion (session: Session) =
    task {
        let! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
        return! session.Page.EvaluateFunctionAsync<string>(
            """async (expectedVersion, collections) => {
                if(Plotly.version!==expectedVersion) throw Error('Wrong runtime '+Plotly.version);

                const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
                const bounds=(t,k)=>Object.hasOwn(t,k)?t[k]:'omitted';
                const actual=t=>[t._vMin,t._vMax,t.cmin,t.cmax];
                const expectedWire=[[3,null],[null,5],['omitted','omitted'],[3,5],[3,8],[2,5],[2,8]];
                const expected=[[3,8,3,8],[2,5,2,5],[2,8,2,8],[3,5,3,5],[3,8,3,8],[2,5,2,5],[2,8,2,8]];
                const canvas=document.createElement('canvas'); canvas.width=420;canvas.height=360;
                const ctx=canvas.getContext('2d');
                const g=document.body.appendChild(document.createElement('div'));
                const result=[];
                let calc;
                for(const figs of collections) {
                    const rows=[], pixels=[];
                    for(const [i,text] of figs.entries()) {
                        const f=JSON.parse(text), t=f.data[0];
                        const wire=['isomin','isomax'].map(k=>bounds(t,k));
                        if(!same(wire,expectedWire[i])) throw Error('Unexpected .NET wire at '+i+': '+JSON.stringify(wire));
                        await Plotly.newPlot(g,f.data,f.layout,{staticPlot:true});
                        const full=g._fullData[0];
                        if(calc && calc!==full._module.calc) throw Error('The volume and isosurface hooks are not shared');
                        calc=full._module.calc;
                        const publicBounds=['isomin','isomax'].map(k=>bounds(full,k));
                        if (!same(publicBounds,wire.map(v=>v===null?'omitted':v)) || !same(actual(full),expected[i])) {
                            throw Error(JSON.stringify({publicBounds,actual:actual(full),wire}));
                        }
                        const img=new Image(); img.src=await Plotly.toImage(g,{format:'png',width:420,height:360,scale:1}); await img.decode();
                        ctx.clearRect(0,0,420,360);ctx.drawImage(img,0,0);
                        const d=ctx.getImageData(0,0,420,360).data, p=[];
                        for(let j=0;j<d.length;j+=4) if(d[j]>70 && d[j]>1.5*d[j+1] && d[j]>1.5*d[j+2]) p.push(j/4);
                        if(!p.length) throw Error('No rendered trace pixels in '+full.type+' case '+i);
                        pixels.push(p);
                        // Public defaulting has already normalized away the nulls. This
                        // separate hook probe restores the exact tested inputs on a copy.
                        const normalized={...full};
                        for(const [k,v] of ['isomin','isomax'].map((k,j)=>[k,wire[j]])) {
                            if(v==='omitted') delete normalized[k]; else normalized[k]=v;
                        }
                        delete normalized.cmin;delete normalized.cmax;
                        calc(g,normalized);
                        rows.push({type:full.type,wire,publicBounds,publicResolved:actual(full),internal:actual(normalized),pixelCount:p.length,
                            centroidX:p.reduce((sum,k)=>sum+k%420,0)/p.length});
                        Plotly.purge(g);
                    }
                    const overlap=(a,b)=>{
                        const other=new Set(b), shared=a.filter(k=>other.has(k)).length;
                        return shared/(a.length+b.length-shared);
                    };
                    const matched=[[0,4],[1,5],[2,6]].map(([a,b])=>overlap(pixels[a],pixels[b]));
                    const restricted=overlap(pixels[3],pixels[2]);
                    if (matched.some(v=>v<0.995) || restricted > 0.995) {
                        throw Error(JSON.stringify({type:rows[0].type,matched,restricted,measurements:rows.map(r=>[r.pixelCount,r.centroidX])}));
                    }
                    for(const row of rows) row.publicMaskOverlap={matched,restricted};
                    result.push(rows);
                }
                return JSON.stringify(result);
            }""", [|box expectedVersion;box [|isoWires false;isoWires true|]|])
    }

let assertIndependentIsoLimits observation =
    let rows = Newtonsoft.Json.Linq.JArray.Parse(observation)
    let expected = [ [ 3; 8; 3; 8 ]; [ 2; 5; 2; 5 ]; [ 2; 8; 2; 8 ]; [ 3; 5; 3; 5 ];
                     [ 3; 8; 3; 8 ]; [ 2; 5; 2; 5 ]; [ 2; 8; 2; 8 ] ]
    Expect.equal rows.Count 2 "Isosurface and volume are both exercised"
    for i, kind in [ 0, "isosurface"; 1, "volume" ] do
        let samples = rows[i] :?> Newtonsoft.Json.Linq.JArray
        Expect.equal samples.Count expected.Length $"All {kind} limit permutations"
        for j, limits in List.indexed expected do
            let row = samples[j]
            Expect.equal (string row["type"]) kind "Trace kind"
            let actual, wire = row["internal"], row["wire"]
            let want = Newtonsoft.Json.Linq.JArray.FromObject(List.toArray limits)
            Expect.isTrue (Newtonsoft.Json.Linq.JToken.DeepEquals(actual, want))
                $"{kind} calc must independently fill {wire}: expected {want}, got {actual}"

[<Tests>]
let automaticIsoMax =
    testCaseAsync "Null upper and lower limits are independent in shared isosurface/volume calc (#7002)" (
        run "2.33-iso-limits" rejectNetwork false (fun session -> task {
            let! obs = isoLimits plotlySource.Value Globals.PLOTLYJS_VERSION session
            printfn "2.33 isosurface and volume: %s" obs
            assertIndependentIsoLimits obs
        }))
