module Plotly.NET.Verso.BrowserTests.PlotlyJS234InlineDecorationTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_InlineDecoration_TestCharts
open PuppeteerSharp
open BrowserHarness

let measureInline source (session: Session) = task {
    let page = session.Page
    use! _script = page.AddScriptTagAsync(AddTagOptions(Content = source))
    let! init = page.EvaluateFunctionAsync<string>(
        """async figs => {
            const g=document.body.appendChild(document.createElement('div')); g.id='inline-decoration';
            window.rich = n => {
                const decoration=t=>getComputedStyle(t).textDecorationLine;
                const styled=[...n.querySelectorAll('tspan')].filter(t=>['underline','line-through'].includes(decoration(t)));
                const walker=document.createTreeWalker(n,NodeFilter.SHOW_TEXT),plain=[];
                while(walker.nextNode()){
                    const t=walker.currentNode;
                    if(!styled.some(s=>s.contains(t))) plain.push(t.textContent);
                }
                return {text:n.textContent,whole:decoration(n),plain,
                    styled:styled.map(t=>[t.textContent,decoration(t),t.getBoundingClientRect().width])};
            };
            const render=async i=>{const f=JSON.parse(figs[i]);await Plotly.newPlot(g,f.data,f.layout,{staticPlot:false});};
            await render(0);
            const label=[...g.querySelectorAll('text.slicetext')].find(n=>n.textContent.includes('English'));
            const title=rich(g.querySelector('.gtitle')), pie=rich(label);
            await render(1);
            const note=rich(g.querySelector('.annotation-text')), whole=rich(g.querySelector('.gtitle'));
            return JSON.stringify({version:Plotly.version,title,pie,note,whole});
        }""", [|box ([|pie (); labeled ()|] |> Array.map GenericChart.toFigureJson)|])
    let! xy = page.EvaluateFunctionAsync<float[]>("""() => {
        const g=document.getElementById('inline-decoration');
        const p=g.querySelectorAll('.scatterlayer .point')[1]; const r=p.getBoundingClientRect();
        const xy=[r.x+r.width/2,r.y+r.height/2];
        if(!document.elementFromPoint(...xy)?.classList.contains('nsewdrag')) throw Error('Missed drag layer');
        return xy;
    }""")
    do! page.Mouse.MoveAsync(decimal xy[0], decimal xy[1])
    use! _hover = page.WaitForSelectorAsync(".hoverlayer .hovertext .nums")
    let! label = page.EvaluateFunctionAsync<string>("""() => JSON.stringify(rich(document.querySelector('.hoverlayer .hovertext .nums')))""")
    return JObject.Parse(init), JObject.Parse(label)
}

[<Tests>]
let tests =
    testCaseAsync "Inline underline and strike-through affect only tagged title, pie, annotation and hover runs (#7043)" (
        run "2.34-inline-decoration" rejectNetwork false (fun session -> task {
            let! result,label = measureInline plotlySource.Value session
            printfn "Inline SVG runs: %O; hover: %O" (result.ToString(Newtonsoft.Json.Formatting.None)) (label.ToString(Newtonsoft.Json.Formatting.None))
            Expect.equal (string result.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
            let check (r:JToken) expected (neighbor: string) =
                Expect.equal (string r.["whole"]) "none" "Whole font is not decorated"
                let runs = r.["styled"] |> Seq.toList
                let measured = runs |> List.map (fun n -> string n.[0], string n.[1])
                Expect.equal measured expected "Only requested substrings are decorated"
                for n in runs do Expect.isGreaterThan (float n.[2]) 0. "Styled substring is visible"
                Expect.isTrue (r.["plain"] |> Seq.exists (fun n -> (string n).Contains(neighbor))) "Undecorated neighbor"
            check result.["title"] ["10","line-through";"native","underline";"2009","line-through"] "5 languages"
            check result.["pie"] ["English","underline"] "%"
            check result.["note"] ["current","underline";"obsolete","line-through"] "plain"
            check label ["updated","underline";"prior","line-through"] "before"
            Expect.equal (string result.["whole"].["whole"]) "underline" "Existing whole-font option is unchanged"
        }))
