module Plotly.NET.Verso.BrowserTests.PlotlyJS234SubtitleTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_Subtitle_TestCharts
open PuppeteerSharp
open BrowserHarness

let measureSubtitle source (session: Session) = task {
    use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
    return! session.Page.EvaluateFunctionAsync<string>(
        """async inputs => {
            const g=document.body.appendChild(document.createElement('div'));
            const state=()=>{
                const main=g.querySelector('.g-gtitle .gtitle'), sub=g.querySelector('.g-gtitle .gtitle-subtitle');
                const box=n=>{const r=n.getBoundingClientRect();return [r.left,r.top,r.width,r.height,r.bottom];};
                const css=n=>{const s=getComputedStyle(n);return [s.fontSize,s.fontWeight,s.fontStyle,s.fontVariantCaps,s.textTransform,s.textDecorationLine,s.textShadow];};
                return {main: main.textContent,mainBox:box(main),mainCss:css(main),sub:sub?.textContent??null,
                    subBox:sub?box(sub):null,subCss:sub?css(sub):null,subCount:g.querySelectorAll('.gtitle-subtitle').length,
                    lines:sub?.querySelectorAll('.line').length??0,axes:g.querySelectorAll('.xtitle-subtitle,.ytitle-subtitle').length,
                    resolved:g._fullLayout.title.subtitle?.font.size??null};
            };
            const states=[];
            for(const input of inputs){
                const {data,layout}=JSON.parse(input);
                await Plotly.newPlot(g,data,layout,{staticPlot:true});states.push(state());
            }
            await Plotly.relayout(g, {'title.subtitle.text':'Updated subtitle','title.subtitle.font.size':17});
            states.push(state());
            return JSON.stringify({version:Plotly.version,states});
        }""", [| box ([|plain "A simple plot"; textOnly (); styled ()|] |> Array.map GenericChart.toFigureJson) |])
}

[<Tests>]
let tests =
    testCaseAsync "SVG subtitle follows the title and updates in place (#7012)" (
        run "2.34-subtitle" rejectNetwork false (fun session -> task {
            let! result = measureSubtitle plotlySource.Value session
            printfn "Subtitle geometry and computed SVG styles: %s" result
            let r = JObject.Parse(result)
            let states = r.["states"]
            Expect.equal (string r.["version"]) Globals.PLOTLYJS_VERSION "Use the pinned script"
            Expect.equal states.[0].["sub"].Type JTokenType.Null "Omitted means no element"
            Expect.equal (string states.[1].["sub"]) "With a subtitle" "Text-only subtitle"
            Expect.equal (int states.[1].["resolved"]) 17 "24 × 0.7 rounded, not truncated"
            Expect.equal (string states.[1].["subCss"].[0]) "17px" "Rendered default size"
            let styled = states.[2]
            Expect.equal (int styled.["lines"]) 2 "Visible multiline SVG"
            let css = styled.["subCss"] |> Seq.map string |> Seq.toArray
            Expect.sequenceEqual (css[0..5]) [|"19px";"637";"italic";"small-caps";"capitalize";"underline"|] "Scalar font styles applied to the subtitle"
            Expect.stringContains css.[6] "rgb(255, 255, 0)" "Subtitle shadow is yellow"
            Expect.equal (string styled.["mainCss"].[2]) "normal" "No style leak to the title"
            for i in [1;2;3] do
                let s=states[i]
                Expect.isGreaterThan (float s.["subBox"].[2]) 0. "Visible subtitle"
                Expect.isGreaterThanOrEqual (float s.["subBox"].[1]) (float s.["mainBox"].[4] - 1.) "Subtitle placed under title"
                Expect.equal (int s.["axes"]) 0 "No axis subtitle nodes"
                Expect.equal (int s.["subCount"]) 1 "No duplicate labels"
            Expect.equal (string states.[3].["sub"]) "Updated subtitle" "Updated rendered text"
            Expect.equal (string states.[3].["subCss"].[0]) "17px" "Updated rendered size"
            Expect.equal (string states.[3].["main"]) (string styled.["main"]) "Relayout leaves the main text alone"
        }))
