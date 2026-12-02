module Plotly.NET.Verso.BrowserTests.RawConeTests

open Expecto
open Plotly.NET
open PlotlyJS_2_31_RawCone_TestCharts
open PuppeteerSharp
open BrowserHarness

[<Tests>]
let tests =
    testCaseAsync "raw cone vector lengths and fractional references change the rendered WebGL surface (#6938, #6937)" (
        run "2.31-raw-cone" rejectNetwork false (fun session -> task {
            use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
            let! pixels = session.Page.EvaluateFunctionAsync<int[][]>(
                """async figures => {
                    const gd = document.body.appendChild(document.createElement('div'));
                    const counts = [];
                    for (const json of figures) {
                        const {data, layout} = JSON.parse(json);
                        layout.scene.camera = {eye: {x: 0, y: 0, z: 2}, up: {x: 0, y: 1, z: 0}, projection: {type: 'orthographic'}};
                        await Plotly.newPlot(gd, data, layout, {staticPlot: true});
                        const image = new Image();
                        image.src = await Plotly.toImage(gd, {format: 'png', width: 480, height: 420});
                        await image.decode();
                        const canvas = document.createElement('canvas');
                        canvas.width = 480;
                        canvas.height = 420;
                        const ctx = canvas.getContext('2d');
                        ctx.drawImage(image, 0, 0);
                        const rgba = ctx.getImageData(0, 0, 480, 420).data;
                        const red = [0, 0];
                        for (let p = 0; p < rgba.length; p += 4) {
                            const row = (p / 4 / 480) | 0;
                            if (rgba[p] > 70 && rgba[p] > rgba[p+1] * 1.7 && rgba[p] > rgba[p+2] * 1.7) red[row < 220 ? 0 : 1]++;
                        }
                        counts.push(red);
                    }
                    return counts;
                }""", [| box ([| raw (); smaller (); cone () |] |> Array.map GenericChart.toFigureJson) |])
            let raw, half, scaled = pixels[0], pixels[1], pixels[2]
            Expect.isTrue (raw[0] > raw[1] && raw[1] > 0) $"Unequal vectors render as unequal red surfaces: %A{raw}"
            Expect.isTrue (half[0] > 0 && half[1] > 0 && half[0] < raw[0] && half[1] < raw[1]) $"Half reference shrinks both: %A{half} vs %A{raw}"
            Expect.isTrue (scaled[0] > 0 && scaled[1] > 0 && scaled <> raw) $"Legacy scaled mode renders different geometry: %A{scaled} vs %A{raw}"
        }))
