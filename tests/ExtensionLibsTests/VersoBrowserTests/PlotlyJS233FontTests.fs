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
                            .map(n => `${n.textContent}:${getComputedStyle(n).fontWeight}`);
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
                Expect.sequenceEqual weights.[0] [ "Bold:700"; "Exact title:537"; "Exact:537"; "Maximum:1000"; "Minimum:1"; "Normal:400" ] "Actual computed text"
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
                        if (!bounds || nodes.length !== 320 || withArrays !== 82 || withSrc !== 81) {
                            throw Error(JSON.stringify({bounds,paths:nodes.length,withArrays,withSrc}));
                        }
                        const g = document.getElementById('upstream-figure');
                        const spatial = g._fullData[0];
                        if (spatial.type !== 'scatter3d' || spatial.textfont.weight.join(',') !== '400,700' || !g._fullLayout.scene._scene) {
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
                            const trace = {...coordinates,type,mode:'text',text:['Five hundred','Five oh one'],textfont:{weight:501}};
                            const invalidScalar = (Plotly.validate([trace],{}) || []).some(x => x.path.join('.') === 'textfont.weight' && x.code === 'value');
                            if (!invalidScalar) throw Error(type + ' accepted numeric scalar');
                            trace.textfont.weight = [500,501];
                            await Plotly.newPlot(g,[trace],{width:480,height:360},{staticPlot:true});
                            const stash = g.calcdata[0][0].t;
                            const renderWeights = stash._scene.textOptions[stash.index].font.map(f => f.weight);
                            if (renderWeights.join(',') !== 'normal,bold') throw Error(JSON.stringify(renderWeights));
                            gl[type] = renderWeights;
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
