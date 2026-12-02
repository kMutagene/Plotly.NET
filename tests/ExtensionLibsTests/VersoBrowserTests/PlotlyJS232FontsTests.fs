module Plotly.NET.Verso.BrowserTests.PlotlyJS232FontsTests

open Expecto
open Plotly.NET
open PlotlyJS_2_32_Fonts_TestCharts
open BrowserHarness

let private render session chart =
    task {
        do! renderBundledFigure session chart
        let! validation = session.Page.EvaluateFunctionAsync<string[]>(
            """() => {
                const g = document.getElementById('upstream-figure');
                // 2.32's validator compares some arrays by identity after defaulting.
                // Accept that diagnostic only if the resolved array has identical values.
                return (Plotly.validate(g.data, g.layout) || []).filter(issue => {
                    if (issue.code !== 'dynamic' || issue.container !== 'data' || issue.path[0] !== 'textfont') return true;
                    const [, key] = issue.path;
                    const input = g.data[issue.trace].textfont[key];
                    const resolved = g._fullData[issue.trace].textfont[key];
                    return !Array.isArray(input) || JSON.stringify(input) !== JSON.stringify(resolved);
                }).map(issue => issue.msg);
            }""")
        Expect.equal validation [||] "Plotly must accept the chart and retain every supplied font array."
    }

[<Tests>]
let tests =
    testList "Plotly.js 2.32 font rendering" [
        testCaseAsync "Weight applies to rendered title and individual SVG labels" (
            run "2.32-weight" rejectNetwork false (fun session -> task {
                do! render session (weight ())
                let! textStyles = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .gtitle, #upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontWeight}`).sort()""")
                printfn "2.32 weight: %A" textStyles
                Expect.sequenceEqual textStyles [ "Bold title:700"; "Bold weight:700"; "Normal weight:400" ] "Actual CSS weight by label."
            }))
        testCaseAsync "Style applies to rendered title and individual SVG labels" (
            run "2.32-style" rejectNetwork false (fun session -> task {
                do! render session (style ())
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontStyle}`)""")
                let! title = session.Page.EvaluateFunctionAsync<string>(
                    """() => getComputedStyle(document.querySelector('#upstream-figure .gtitle')).fontStyle""")
                printfn "2.32 style: title=%s; labels=%A" title labels
                Expect.equal title "italic" "Title computed style"
                Expect.sequenceEqual labels [ "Normal style:normal"; "Italic style:italic" ] "Computed styles by label"
            }))
        testCaseAsync "Variant applies to rendered title and individual SVG labels" (
            run "2.32-variant" rejectNetwork false (fun session -> task {
                do! render session (variant ())
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontVariantCaps}`)""")
                let! title = session.Page.EvaluateFunctionAsync<string>(
                    """() => getComputedStyle(document.querySelector('#upstream-figure .gtitle')).fontVariantCaps""")
                printfn "2.32 variant: title=%s; labels=%A" title labels
                Expect.equal title "small-caps" "Title computed style"
                Expect.sequenceEqual labels [ "normal glyphs:normal"; "small caps:small-caps"; "all small caps:all-small-caps"; "all petite caps:all-petite-caps"; "petite caps:petite-caps"; "unicase:unicase" ] "Computed styles by label"
            }))
        testCaseAsync "GL and Mapbox schema restrictions are scoped to their exact text fonts" (
            run "2.32-font-variant-context" rejectNetwork false (fun s -> task {
                do! render s (restrictedGlVariant ())
                let! controls = s.Page.EvaluateFunctionAsync<bool>(
                    """mapJson => {
                        const g = document.getElementById('upstream-figure');
                        const map = JSON.parse(mapJson);
                        const schema = Plotly.PlotSchema.get();
                        const attrs = type => schema.traces[type].attributes.textfont;
                        const allowed = ['normal', 'small-caps'];
                        const restricted = ['scatter3d','scattergl','scatterpolargl'].every(type =>
                            JSON.stringify(attrs(type).variant.values) === JSON.stringify(allowed));
                        const gl = JSON.parse(JSON.stringify(g.data));
                        gl[0].textfont.variant = 'all-small-caps';
                        const rejected = (Plotly.validate(gl, g.layout) || []).some(issue =>
                            issue.astr === 'textfont.variant' && issue.code === 'value');
                        const layer = schema.layout.layoutAttributes.mapbox.layers.items.layer.symbol.textfont;
                        const mapFont = attrs('scattermapbox');
                        const mapIssues = d => (Plotly.validate(d, map.layout) || []).filter(issue => issue.path[0] === 'textfont');
                        const validMapFont = mapIssues(map.data).length === 0;
                        map.data[0].textfont.variant = 'small-caps';
                        const invalidMapFont = mapIssues(map.data).some(issue => issue.astr === 'textfont.variant');
                        return g._fullData[0].type === 'scattergl' && g._fullData[0].textfont.variant.join(',') === allowed.join(',') &&
                            restricted && rejected && validMapFont && invalidMapFont &&
                            [mapFont,layer].every(font => !font.variant && !font.style.arrayOk && !font.weight.arrayOk);
                    }""", [| box (GenericChart.toFigureJson (scalarMapboxFont ())) |])
                Expect.isTrue controls "Resolved GL variant, restricted GL choice, and scalar-only Mapbox font without a network fetch."
            }))
        testCaseAsync "Scatter3d resolves a distinct font family for each WebGL label" (
            run "2.32-families" rejectNetwork false (fun session -> task {
                do! render session (families ())
                let! applied = session.Page.EvaluateFunctionAsync<string[]>(
                    """async scalarJson => {
                        const g = document.getElementById('upstream-figure');
                        const trace = g._fullData[0];
                        const observePixels = async () => {
                            const image = new Image();
                            image.src = await Plotly.toImage(g, {format: 'png', width: 560, height: 420});
                            await image.decode();
                            const canvas = document.createElement('canvas');
                            canvas.width = 560;
                            canvas.height = 420;
                            const ctx = canvas.getContext('2d');
                            ctx.drawImage(image, 0, 0);
                            const rgba = ctx.getImageData(0, 0, 560, 420).data;
                            const purple = [];
                            for (let p = 0; p < rgba.length; p += 4) {
                                if (rgba[p] > rgba[p + 1] + 40 && rgba[p + 2] > rgba[p + 1] + 40) purple.push(p / 4);
                            }
                            return purple;
                        };
                        const observed = trace.text.map((t, i) => `${t}:${trace.textfont.family[i]}`);
                        const perPointPixels = await observePixels();
                        const scalar = JSON.parse(scalarJson);
                        await Plotly.newPlot(g, scalar.data, scalar.layout, {staticPlot: true});
                        const scalarPixels = await observePixels();
                        if (!perPointPixels.length || !scalarPixels.length || perPointPixels.join(',') === scalarPixels.join(',')) {
                            throw Error(`Expected different nonempty text rasters: ${perPointPixels.length}, ${scalarPixels.length}`);
                        }
                        return [...observed, g._fullData[0].textfont.family, `${perPointPixels.length}:${scalarPixels.length}`];
                    }""", [| box (GenericChart.toFigureJson (spatialLabels (baseFont ()))) |])
                printfn "2.32 scatter3d: %A" applied
                Expect.sequenceEqual (Array.take 3 applied) [ "Arial label:Arial"; "Monospace label:monospace"; "Arial" ] "Resolved per-point families and scalar control."
            }))
    ]
