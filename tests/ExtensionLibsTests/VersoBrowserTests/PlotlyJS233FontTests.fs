module Plotly.NET.Verso.BrowserTests.PlotlyJS233FontTests

open System
open System.Collections.Generic
open System.Net
open System.Threading.Tasks
open Expecto
open Plotly.NET
open PlotlyJS_2_32_Fonts_TestCharts
open PlotlyJS_2_33_Fonts_TestCharts
open PuppeteerSharp
open BrowserHarness

let private json = GenericChart.toFigureJson

[<Tests>]
let weights =
    testList "Plotly.js 2.33 numeric font rendering (#6990)" [
        testCaseAsync "SVG keeps exact computed weights and omits only normal or 400 from export" (
            run "2.33-weight-svg" rejectNetwork false (fun session -> task {
                do! renderBundledFigure session (numericWeight ())
                let! weights = session.Page.EvaluateFunctionAsync<string[][]>(
                    """async encodedJson => {
                        const g = document.getElementById('upstream-figure');
                        const css = [...g.querySelectorAll('.textpoint text, .gtitle')]
                            .map(n => `${n.textContent}:${getComputedStyle(n).fontWeight}`).sort();
                        const wantedCss = ['Bold:700','Exact title:537','Exact:537','Maximum:1000','Minimum:1','Normal:400'];
                        if (JSON.stringify(css)!==JSON.stringify(wantedCss)) throw Error('Computed SVG weights: '+css);
                        const expected = [1,'normal',537,'bold',1000];
                        const resolved = g._fullData[0].textfont.weight;
                        const validation = (Plotly.validate(g.data,g.layout) || []).filter(issue =>
                            !(issue.code === 'dynamic' && issue.container === 'data' && issue.astr === 'textfont.weight' &&
                              JSON.stringify(g.data[0].textfont.weight) === JSON.stringify(resolved)));
                        if (validation.length || JSON.stringify(resolved) !== JSON.stringify(expected)) {
                            throw Error(JSON.stringify({validation,resolved}));
                        }
                        const readExport = async () => {
                            const uri = await Plotly.toImage(g,{format:'svg'});
                            const doc = new DOMParser().parseFromString(await (await fetch(uri)).text(),'image/svg+xml');
                            return [...doc.querySelectorAll('.textpoint text')].map(n=>`${n.textContent}:${n.style.fontWeight || 'omitted'}`);
                        };
                        const mixedExport = await readExport();
                        const enc = JSON.parse(encodedJson);
                        await Plotly.newPlot(g, enc.data, enc.layout, {staticPlot:true});
                        const value = g._fullData[0].textfont.weight;
                        if (!(value instanceof Int32Array) || value.join(',') !== '400,537') throw Error('Weight encoding did not resolve to an Int32Array');
                        const encodedExport = await readExport();
                        return [css.sort(),mixedExport,encodedExport];
                    }""", [| box (json (encodedWeight ())) |])
                printfn "2.33 SVG weights and export: %A" weights
                Expect.sequenceEqual weights.[1] [ "Minimum:1"; "Normal:omitted"; "Exact:537"; "Bold:bold"; "Maximum:1000" ] "Named normal stripped, exact numeric weights survive"
                Expect.sequenceEqual weights.[2] [ "Encoded 400:omitted"; "Encoded 537:537" ] "Encoded 400 strips like normal; non-normal does not"
            }))
        testCaseAsync "Numeric schema and 3D array resolution are distinct from the two GL fallbacks" (
            run "2.33-weight-context" rejectNetwork false (fun session -> task {
                do! renderBundledFigure session (spatialWeights ())
                let! observation = session.Page.EvaluateFunctionAsync<string>(
                    """async () => {
                        const schema = Plotly.PlotSchema.get();
                        const nodes = [];
                        const visit = n => {
                            if (!n || typeof n !== 'object' || Array.isArray(n)) return;
                            if (n.weight?.valType === 'integer') nodes.push(n);
                            Object.values(n).forEach(visit);
                        };
                        visit(schema);
                        const bounds = nodes.every(n => n.weight.min === 1 && n.weight.max === 1000 && n.weight.extras.join(',') === 'normal,bold');
                        const withArrays = nodes.filter(n => n.weight.arrayOk).length;
                        const withSrc = nodes.filter(n => n.weightsrc).length;
                        const subtitle = schema.layout.layoutAttributes.title.subtitle.font;
                        if (!nodes.includes(subtitle) || subtitle.weight.arrayOk || subtitle.weightsrc) {
                            throw Error('Plot subtitle adds one scalar weight, not an array or source');
                        }
                        if (!bounds || nodes.length !== 321 || withArrays !== 82 || withSrc !== 81) {
                            throw Error(JSON.stringify({bounds,paths:nodes.length,withArrays,withSrc}));
                        }
                        const g = document.getElementById('upstream-figure');
                        const spatial = g._fullData[0];
                        if (spatial.type !== 'scatter3d' || spatial.textfont.weight.join(',') !== '400,700') {
                            throw Error('Expected resolved numeric 3D labels');
                        }
                        const purplePixels = async () => {
                            const image = new Image();
                            image.src = await Plotly.toImage(g,{format:'png',width:560,height:420});
                            await image.decode();
                            const c = document.createElement('canvas'); c.width=560; c.height=420;
                            const ctx = c.getContext('2d'); ctx.drawImage(image,0,0);
                            const rgba = ctx.getImageData(0,0,560,420).data;
                            const pixels = [];
                            for (let i=0; i<rgba.length; i+=4) if (rgba[i]>rgba[i+1]+40 && rgba[i+2]>rgba[i+1]+40) pixels.push(i/4);
                            return pixels;
                        };
                        const numericPixels = await purplePixels();
                        await Plotly.newPlot(g,[{...g.data[0],textfont:{...g.data[0].textfont,weight:'normal'}}],g.layout,{staticPlot:true});
                        const normalPixels = await purplePixels();
                        if (!numericPixels.length || !normalPixels.length || numericPixels.join()===normalPixels.join()) throw Error('Numeric and all-normal 3D labels need distinct nonempty text rasters');
                        const gl = {};
                        for (const type of ['scattergl','scatterpolargl']) {
                            const attr = schema.traces[type].attributes.textfont.weight;
                            if (attr.valType !== 'enumerated' || attr.values.join(',') !== 'normal,bold') throw Error(type + ' schema changed');
                            const coordinates = type === 'scattergl' ? {x:[1,2],y:[1,2]} : {r:[1,2],theta:[45,120]};
                            const trace = {...coordinates,type,mode:'text',text:['Five hundred','Five oh one'],
                                textfont:{family:'Arial',size:24,color:'purple',weight:501}};
                            const invalidScalar = (Plotly.validate([trace],{}) || []).some(x => x.path.join('.') === 'textfont.weight' && x.code === 'value');
                            if (!invalidScalar) throw Error(type + ' accepted numeric scalar');
                            const draw = async weight => {
                                await Plotly.newPlot(g,[{...trace,textfont:{...trace.textfont,weight}}],
                                    {width:560,height:420,template:{}},{staticPlot:true});
                                return new Set(await purplePixels());
                            };
                            // Keep all controls on the per-point array raster path.
                            const numeric = await draw([500,501]);
                            const named = await draw(['normal','bold']);
                            const swapped = await draw(['bold','normal']);
                            const distance = (a,b) => [...a].filter(p=>!b.has(p)).length + [...b].filter(p=>!a.has(p)).length;
                            const same = distance(numeric,named), other = distance(numeric,swapped);
                            if (!numeric.size || !named.size || !swapped.size || other<=12 || 4*same>=other) {
                                throw Error(type+' numeric fallback must draw normal at 500 and bold at 501: '+JSON.stringify({same,other}));
                            }
                            gl[type] = {numeric:numeric.size,named:named.size,swapped:swapped.size,same,other};
                        }
                        return JSON.stringify({paths:nodes.length,withArrays,withSrc,spatial:spatial.textfont.weight,
                            numeric3dPixels:numericPixels.length,normal3dPixels:normalPixels.length,gl});
                    }""")
                printfn "2.33 numeric-weight contexts: %s" observation
            }))
        testCaseAsync "Mapbox converts scalar weights into available family-specific font stacks" (
            run "2.33-weight-mapbox" rejectNetwork false (fun session -> task {
                // Serve a valid empty glyph stack locally. The assertion is about the
                // resulting font stack, not downloadable glyphs or a Mapbox account.
                use! page = session.Page.Browser.NewPageAsync()
                page.Console.Add(fun event -> printfn "Mapbox browser %A: %s" event.Message.Type event.Message.Text)
                let headers = Dictionary<string, obj>()
                headers.Add("access-control-allow-origin", "*")
                page.AddRequestInterceptor(Func<IRequest,Task>(fun request ->
                    if request.Url.StartsWith("https://fonts.openmaptiles.org/", StringComparison.Ordinal) then
                        request.RespondAsync(ResponseData(Status = HttpStatusCode.OK, ContentType = "application/x-protobuf",
                            Headers = headers, BodyData = [| 0x0Auy; 0x04uy; 0x0Auy; 0uy; 0x12uy; 0uy |]))
                    elif request.Url.StartsWith("data:") || request.Url.StartsWith("blob:") then request.ContinueAsync()
                    else
                        printfn "Mapbox browser blocked request: %s" request.Url
                        request.AbortAsync()))
                do! page.SetRequestInterceptionAsync(true)
                use! _ = page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
                let! observed = page.EvaluateFunctionAsync<string[]>(
                    """async figures => {
                        const schema = Plotly.PlotSchema.get();
                        const font = schema.traces.scattermapbox.attributes.textfont;
                        const layer = schema.layout.layoutAttributes.mapbox.layers.items.layer.symbol.textfont;
                        if (![font,layer].every(f=>f.weight.valType==='integer' && !f.weight.arrayOk)) throw Error('Mapbox needs scalar weights');
                        const g = document.body.appendChild(document.createElement('div'));
                        const result = [];
                        for (const figure of figures.map(s=>JSON.parse(s))) {
                            await Plotly.newPlot(g,figure.data,figure.layout);
                            const {uid,textfont} = g._fullData[0];
                            const subplot = g._fullLayout.mapbox._subplot;
                            const id = subplot.traceHash[uid].layerIds.symbol;
                            result.push(`${textfont.weight}:${subplot.map.getLayoutProperty(id,'text-font').join(',')}`);
                        }
                        Plotly.purge(g);
                        return result;
                    }""", [| box [| json (mapboxWeights "Metropolis Regular" 500); json (mapboxWeights "Open Sans Regular" 500); json (mapboxWeights "Klokantech Noto Sans Regular" 501) |] |])
                printfn "2.33 Mapbox font stacks: %A" observed
                Expect.sequenceEqual observed [ "500:Metropolis Medium"; "500:Open Sans Regular"; "501:Klokantech Noto Sans Bold" ] "Font stack decisions, without claiming glyph availability"
            }))
    ]

let private checkSvgStyle (session: Session) chart key css labels expected title =
    task {
        do! renderBundledFigure session chart
        let! obs = session.Page.EvaluateFunctionAsync<string>(
            """(key, css, labels, expected, title) => {
                const same = (a,b) => JSON.stringify(a)===JSON.stringify(b);
                const g = document.getElementById('upstream-figure');
                const data = g._fullData[0];
                const svg = [...g.querySelectorAll('.textpoint text')];
                const cssMatches = (node, want) => {
                    const value = getComputedStyle(node)[css];
                    if (want === 'auto') return (value.match(/rgb\(/g)||[]).length === 4;
                    return value === want;
                };
                const read = svg.map(n=>[n.textContent,getComputedStyle(n)[css]]);
                const titleNode = g.querySelector('.gtitle');
                if (!same(read.map(v=>v[0]),labels) ||
                    !svg.every((n,i)=>cssMatches(n,expected[i]) && getComputedStyle(n).fontVariantCaps==='small-caps') ||
                    !cssMatches(titleNode,title)) {
                    throw Error('Computed SVG '+key+': '+JSON.stringify({read,title:getComputedStyle(titleNode)[css]}));
                }
                const issues = (Plotly.validate(g.data,g.layout) || []).filter(e =>
                    !(e.code==='dynamic' && e.container==='data' && e.astr === 'textfont.'+key &&
                      Array.isArray(g.data[0].textfont[key]) && same(g.data[0].textfont[key],data.textfont[key])));
                if (issues.length) throw Error(JSON.stringify(issues));
                const schema = Plotly.PlotSchema.get();
                const layer = schema.layout.layoutAttributes.mapbox.layers.items.layer.symbol.textfont;
                const restricted = ['scatter3d','scattergl','scatterpolargl','scattermapbox'].map(t=>schema.traces[t].attributes.textfont);
                if ([...restricted,layer].some(f=>f[key] || f[key+'src'])) throw Error('Found unexpected '+key+' in a non-SVG font');
                const nodes = [];
                const valType = {shadow:'string',lineposition:'flaglist',textcase:'enumerated'}[key];
                const visit = n => {
                    if (!n || typeof n !== 'object' || Array.isArray(n)) return;
                    if (n[key]?.valType===valType) nodes.push(n);
                    Object.values(n).forEach(visit);
                };
                visit(schema);
                const count = [nodes.length,nodes.filter(n=>n[key].arrayOk).length,nodes.filter(n=>n[key+'src']).length];
                const subtitle = schema.layout.layoutAttributes.title.subtitle.font;
                if (!nodes.includes(subtitle) || subtitle[key].arrayOk || subtitle[key+'src']) {
                    throw Error('Plot subtitle adds one scalar ' + key + ', not an array or source');
                }
                if (!same(count,[318,81,80])) throw Error('Unexpected schema counts for '+key+': '+count);
                return JSON.stringify({read,title:getComputedStyle(titleNode)[css],count,restricted:restricted.length+1});
            }""", [|box key; box css; box labels; box expected; box title|])
        printfn "2.33 SVG %s: %s" key obs
    }

[<Tests>]
let shadowTests =
    testList "Plotly.js 2.33 SVG shadow rendering (#6983)" [
        testCaseAsync "shadow reaches differentiated SVG labels and a scalar title" (
            run "2.33-shadow" rejectNetwork false (fun session -> task {
                let labels = [| "No shadow"; "Red shadow"; "Contrast shadow" |]
                let css = [| "none"; "rgb(255, 0, 0) 1px 2px 3px"; "auto" |]
                do! checkSvgStyle session (shadowedLabels ()) "shadow" "textShadow" labels css "rgb(255, 0, 0) 1px 2px 3px, rgb(0, 0, 255) 0px 0px 2px"
            }))
        testCaseAsync "Parcats, parcoords and Sankey render contrast shadows by default, not when explicitly disabled" (
            run "2.33-shadow-auto-defaults" rejectNetwork false (fun session -> task {
                use! _ = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
                let! obs = session.Page.EvaluateFunctionAsync<string>(
                    """async () => {
                        const controls = [
                            [{type:'parcats', dimensions:[{label:'Category',values:['North','South']},{label:'Result',values:['Yes','No']}]},'tickfont','North'],
                            [{type:'parcoords',dimensions:[{label:'Height',range:[1,3],values:[1,3],tickvals:[1,3],ticktext:['Low','High']},
                                {label:'Width',range:[1,3],values:[1,3]}]},'tickfont','Low'],
                            [{type:'sankey',node:{label:['Source','Sink']},link:{source:[0],target:[1],value:[1]}},'textfont','Source']
                        ];
                        const results = [];
                        for (const [trace,key,label] of controls) {
                            const g = document.body.appendChild(document.createElement('div'));
                            const layout = {width:540,height:320,template:{},font:{color:'black'}};
                            const css = () => [...g.querySelectorAll('svg text')].filter(n=>n.textContent===label)
                                .map(n=>getComputedStyle(n).textShadow);
                            await Plotly.newPlot(g,[trace],layout,{staticPlot:true});
                            const automatic = css();
                            await Plotly.newPlot(g,[{...trace,[key]:{shadow:'none'}}],layout,{staticPlot:true});
                            const explicitNone = css();
                            if (!automatic.some(v=>(v.match(/rgb\(255, 255, 255\)/g)||[]).length===4) ||
                                !explicitNone.length || !explicitNone.every(v=>v==='none')) {
                                throw Error('Rendered contrast shadow: '+JSON.stringify({trace:trace.type,automatic,explicitNone}));
                            }
                            results.push({trace:trace.type,label,automatic,explicitNone});
                            Plotly.purge(g); g.remove();
                        }
                        return JSON.stringify(results);
                    }""")
                printfn "2.33 context-dependent shadow defaults: %s" obs
            }))
    ]

[<Tests>]
let linepositionTests =
    testList "Plotly.js 2.33 SVG lineposition rendering (#6983)" [
        testCaseAsync "lineposition reaches differentiated SVG labels and a scalar title" (
            run "2.33-lineposition" rejectNetwork false (fun session -> task {
                let labels = [| "No line"; "Under"; "Over"; "Through"; "Under and over"; "Under and through"; "Over and through"; "All lines" |]
                let css = [| "none"; "underline"; "overline"; "line-through"; "underline overline"; "underline line-through"; "overline line-through"; "underline overline line-through" |]
                do! checkSvgStyle session (decoratedLabels ()) "lineposition" "textDecorationLine" labels css "underline overline line-through"
            }))
    ]

[<Tests>]
let textcaseTests =
    testList "Plotly.js 2.33 SVG textcase rendering (#6983)" [
        testCaseAsync "textcase reaches differentiated SVG labels and a scalar title" (
            run "2.33-textcase" rejectNetwork false (fun session -> task {
                let labels = [| "MiXeD original"; "two words"; "Make Upper"; "Make Lower" |]
                let css = [| "none"; "capitalize"; "uppercase"; "lowercase" |]
                do! checkSvgStyle session (transformedLabels ()) "textcase" "textTransform" labels css "uppercase"
            }))
    ]
