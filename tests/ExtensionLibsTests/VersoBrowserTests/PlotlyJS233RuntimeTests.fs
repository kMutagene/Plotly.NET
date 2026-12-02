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
