module Plotly.NET.Verso.BrowserTests.PlotlyJS234HoverToggleTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_HoverToggle_TestCharts
open PuppeteerSharp
open BrowserHarness

let probeToggle source (session: Session) = task {
    let p=session.Page
    let! _ = p.AddScriptTagAsync(AddTagOptions(Content=source))
    let! arrangement=p.EvaluateFunctionAsync<string>("""async figs=>{
        const g=document.body.appendChild(document.createElement('div'));g.id='toggle-main';
        const buttons=[]; const buttonNames=()=>[...g.querySelectorAll('.modebar-btn')].map(n=>n.getAttribute('data-title'));
        for(const json of figs){
            const f=JSON.parse(json);
            if(f.config.modeBarButtonsToAdd?.length) throw Error('This is a layout modebar test, not config');
            await Plotly.newPlot(g,f.data,f.layout,f.config);
            buttons.push({add:f.layout.modebar?.add??null,names:buttonNames()});
        }
        const r=g.querySelectorAll('.scatterlayer .point')[1].getBoundingClientRect();
        const xy=[r.x+r.width/2,r.y+r.height/2];
        if(!document.elementFromPoint(...xy)?.classList.contains('nsewdrag'))throw Error('Hover point missed drag layer');
        return JSON.stringify({version:Plotly.version,buttons,xy});
    }""",[|box ([|chart None;chart (Some ["v1hovermode"]);chart (Some ["togglehover";"togglehover"]);chart (Some ["togglehover"])|] |> Array.map GenericChart.toJson)|])
    let info=JObject.Parse arrangement
    let states=ResizeArray<JObject>()
    let toggle=".modebar-btn[data-title='Toggle show closest data on hover']"
    let! present=p.QuerySelectorAsync(toggle)
    if not (isNull present) then
        let sample expected = task {
            do! p.Mouse.MoveAsync(5M, 5M)
            let x=decimal(float info.["xy"].[0])
            let y=decimal(float info.["xy"].[1])
            do! p.Mouse.MoveAsync(x,y)
            if expected then
                let! _ = p.WaitForSelectorAsync(".hoverlayer .hovertext",WaitForSelectorOptions(Timeout=5000))
                ()
            // Let a natural pointer sample flush Plotly's throttled hover on both paths.
            do! System.Threading.Tasks.Task.Delay(150)
            let! sample=p.EvaluateFunctionAsync<string>("""()=>{
                const g=document.getElementById('toggle-main');
                return JSON.stringify({mode:g._fullLayout.hovermode,labels:[...g.querySelectorAll('.hoverlayer .hovertext')].map(n=>n.textContent)});
            }""")
            states.Add(JObject.Parse sample)
        }
        do! sample true
        do! p.ClickAsync(toggle)
        do! sample false
        do! p.ClickAsync(toggle)
        do! sample true
        do! p.ClickAsync(".modebar-btn[data-title='Pan']")
        let! pan=p.EvaluateFunctionAsync<string>("() => document.getElementById('toggle-main')._fullLayout.dragmode")
        info.Add("pan",JValue(pan))
    return info,states.ToArray()
}

[<Tests>]
let tests =
    testCaseAsync "Layout togglehover switches actual Cartesian hover off and back on with no duplicates (#5879/#7044)" (
        run "2.34-togglehover" rejectNetwork false (fun session -> task {
            let! obs,states=probeToggle plotlySource.Value session
            printfn "Layout modebar and natural hover states: %O; %s" obs (Newtonsoft.Json.JsonConvert.SerializeObject(states))
            let count i = obs.["buttons"].[i].["names"] |> Seq.filter (fun n->string n="Toggle show closest data on hover") |> Seq.length
            Expect.equal (string obs.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
            Expect.isNull ((obs.["buttons"].[0].["add"] :?> JValue).Value) "Omission is not a request"
            Expect.sequenceEqual [for i in 0..3 -> count i] [0;0;1;1] "Default, v1hovermode, duplicates, one explicit toggle"
            Expect.contains (obs.["buttons"].[1].["names"] |> Seq.map string) "Show closest data on hover" "Legacy group retains its comparison controls"
            Expect.equal states.Length 3 "Initial and two click/hover states"
            Expect.equal (string states[0].["mode"]) "closest" "Initially enabled"
            Expect.equal (states[1].["mode"].ToObject<bool>()) false "First real click disables hover"
            Expect.equal (string states[2].["mode"]) "x" "Second real click enables Cartesian comparison hover"
            Expect.sequenceEqual (states |> Array.map(fun st->Seq.length st.["labels"])) [|1;0;1|] "Actual pointer response changes and recovers"
            Expect.equal (string obs.["pan"]) "pan" "Another Cartesian button still works"
        }))
