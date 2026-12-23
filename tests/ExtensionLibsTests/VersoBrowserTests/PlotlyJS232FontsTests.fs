module Plotly.NET.Verso.BrowserTests.PlotlyJS232FontsTests

open Expecto
open Plotly.NET
open PlotlyJS_2_32_Fonts_TestCharts
open BrowserHarness

let private assertValidFonts (session: Session) =
    task {
        let! validation = session.Page.EvaluateFunctionAsync<string[]>(
            """() => {
                const g = document.getElementById('upstream-figure');
                // The public validator compares some arrays by identity after defaulting.
                // Use resolved values only to distinguish that diagnostic from lost input.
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

let private glyphMasks (session: Session) controls (expectedScalarFamily: string option) =
    session.Page.EvaluateFunctionAsync<int[][]>(
            """async (controls, expectedScalarFamily) => {
                const graph = document.getElementById('upstream-figure');
                const control = document.body.appendChild(document.createElement('div'));
                const width = 560, height = 420;
                const spatial = graph.data[0].type === 'scatter3d';
                const masks = async g => {
                    if (spatial) {
                        await Plotly.relayout(g, {'scene.camera': {
                            eye: {x: 0, y: -2, z: 0}, up: {x: 0, y: 0, z: 1}, projection: {type: 'orthographic'}
                        }});
                    }
                    const image = new Image();
                    image.src = await Plotly.toImage(g, {format: 'png', width, height});
                    await image.decode();
                    const canvas = document.createElement('canvas');
                    canvas.width = width;
                    canvas.height = height;
                    const ctx = canvas.getContext('2d');
                    ctx.drawImage(image, 0, 0);
                    const rgba = ctx.getImageData(0, 0, width, height).data;
                    const labels = [new Set(), new Set()];
                    for (let p = 0; p < rgba.length; p += 4) {
                        if (rgba[p] > rgba[p + 1] + 40 && rgba[p + 2] > rgba[p + 1] + 40) {
                            labels[p / 4 < width * height / 2 ? 1 : 0].add(p / 4);
                        }
                    }
                    return labels;
                };
                const perPoint = await masks(graph);
                const scalar = [];
                for (const json of controls) {
                    const {data, layout} = JSON.parse(json);
                    await Plotly.newPlot(control, data, layout, {staticPlot: true});
                    scalar.push(await masks(control));
                    if (expectedScalarFamily != null) {
                        const family = control._fullData[0].textfont.family;
                        if (family !== expectedScalarFamily)
                            throw Error(`Resolved scalar control family: expected ${JSON.stringify(expectedScalarFamily)}, got ${JSON.stringify(family)}`);
                    }
                }
                Plotly.purge(control);
                control.remove();
                const distance = (a, b) => [...a].filter(p => !b.has(p)).length + [...b].filter(p => !a.has(p)).length;
                return perPoint.map((pixels, i) => [pixels.size,
                    ...scalar.flatMap(c => [c[i].size, distance(pixels, c[i])])]);
            }""", [| box (Array.map GenericChart.toFigureJson controls); box (Option.toObj expectedScalarFamily) |])

[<Tests>]
let tests =
    testList "Plotly.js 2.32 font rendering" [
        testCaseAsync "Weight applies to rendered title and individual SVG labels" (
            run "2.32-weight" rejectNetwork false (fun session -> task {
                do! renderBundledFigure session (weight ())
                let! textStyles = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .gtitle, #upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontWeight}`).sort()""")
                printfn "2.32 weight: %A" textStyles
                Expect.sequenceEqual textStyles [ "Bold title:700"; "Bold weight:700"; "Normal weight:400" ] "Actual CSS weight by label."
                do! assertValidFonts session
            }))
        testCaseAsync "Style applies to rendered title and individual SVG labels" (
            run "2.32-style" rejectNetwork false (fun session -> task {
                do! renderBundledFigure session (style ())
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontStyle}`)""")
                let! title = session.Page.EvaluateFunctionAsync<string>(
                    """() => getComputedStyle(document.querySelector('#upstream-figure .gtitle')).fontStyle""")
                printfn "2.32 style: title=%s; labels=%A" title labels
                Expect.equal title "italic" "Title computed style"
                Expect.sequenceEqual labels [ "Normal style:normal"; "Italic style:italic" ] "Computed styles by label"
                do! assertValidFonts session
            }))
        testCaseAsync "Variant applies to rendered title and individual SVG labels" (
            run "2.32-variant" rejectNetwork false (fun session -> task {
                do! renderBundledFigure session (variant ())
                let! labels = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => [...document.querySelectorAll('#upstream-figure .textpoint text')]
                        .map(n => `${n.textContent}:${getComputedStyle(n).fontVariantCaps}`)""")
                let! title = session.Page.EvaluateFunctionAsync<string>(
                    """() => getComputedStyle(document.querySelector('#upstream-figure .gtitle')).fontVariantCaps""")
                printfn "2.32 variant: title=%s; labels=%A" title labels
                Expect.equal title "small-caps" "Title computed style"
                Expect.sequenceEqual labels [ "normal glyphs:normal"; "small caps:small-caps"; "all small caps:all-small-caps"; "all petite caps:all-petite-caps"; "petite caps:petite-caps"; "unicase:unicase" ] "Computed styles by label"
                do! assertValidFonts session
            }))
        testCaseAsync "GL and Mapbox schema restrictions are scoped to their exact text fonts" (
            run "2.32-font-variant-context" rejectNetwork false (fun s -> task {
                do! renderBundledFigure s (restrictedGlVariant ())
                // Keep array inputs in the controls as well: scattergl uses a different raster path for scalar fonts.
                let uniform variant = glVariant (baseFont().WithVariants [ variant; variant ])
                let normal = uniform StyleParam.FontVariant.Normal
                let smallCaps = uniform StyleParam.FontVariant.SmallCaps
                let! raster = glyphMasks s [| normal; smallCaps |] None
                printfn "2.32 scattergl normal and small-caps controls (count; control count/difference): %A" raster
                for i in 0..1 do
                    let pixels, normalCount, normalDistance = raster[i][0], raster[i][1], raster[i][2]
                    let capsCount, capsDistance = raster[i][3], raster[i][4]
                    Expect.isTrue (pixels > 0 && normalCount > 0 && capsCount > 0) $"Label {i + 1} is visible in all three renders."
                    // The first label is in the lower half of this Cartesian plot.
                    let same, other = if i = 0 then normalDistance, capsDistance else capsDistance, normalDistance
                    Expect.isTrue (other > 12 && 4 * same < other)
                        $"Label {i + 1} resembles its own variant: {same} vs {other} changed pixels."
                do! assertValidFonts s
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
                        return restricted && rejected && validMapFont && invalidMapFont &&
                            [mapFont,layer].every(font => !font.variant && !font.style.arrayOk && !font.weight.arrayOk);
                    }""", [| box (GenericChart.toFigureJson (scalarMapboxFont ())) |])
                Expect.isTrue controls "Restricted GL choices and scalar-only Mapbox font without a network fetch."
            }))
        testCaseAsync "Scatter3d resolves a distinct font family for each WebGL label" (
            run "2.32-families" rejectNetwork false (fun session -> task {
                do! renderBundledFigure session (families ())
                let! raster = glyphMasks session [| spatialLabels (baseFont ()) |] (Some "Arial")
                printfn "2.32 scatter3d Arial control (count; control count/difference): %A" raster
                for region in raster do
                    Expect.isTrue (region[0] > 0 && region[1] > 0) "Each plot renders text in both regions."
                Expect.isTrue (raster |> Array.exists (fun region -> region[2] > 12)) "The family array changes the visible raster compared with all Arial."
                // gl-scatter3d 1.3.0 computes a per-point glyph but overwrites it with one
                // from the entire font object. Pixels show a change, not the resolved order.
                let! familiesByLabel = session.Page.EvaluateFunctionAsync<string[]>(
                    """() => {
                        const trace = document.getElementById('upstream-figure')._fullData[0];
                        const family = trace.textfont.family;
                        return trace.text.map((text, i) => `${text}:${Array.isArray(family) ? family[i] : family}`);
                    }""")
                printfn "2.32 scatter3d resolved families: %A" familiesByLabel
                Expect.sequenceEqual familiesByLabel [ "Arial label:Arial"; "Monospace label:monospace" ] "Resolved family assigned to each label."
                do! assertValidFonts session
            }))
    ]
