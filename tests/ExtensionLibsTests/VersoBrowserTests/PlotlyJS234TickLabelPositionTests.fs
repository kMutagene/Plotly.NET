module Plotly.NET.Verso.BrowserTests.PlotlyJS234TickLabelPositionTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_TickLabelPosition_TestCharts
open PuppeteerSharp
open BrowserHarness

let measurePositions source (cases: (bool * GenericChart) array) (session: Session) = task {
    use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
    return! session.Page.EvaluateFunctionAsync<string>(
        """async cases => {
            const g=document.body.appendChild(document.createElement('div')), rows=[];
            const xy=n=>{const b=n.getBoundingClientRect(); return [b.left+b.width/2,b.top+b.height/2];};
            for(const [axis,json] of cases){
                const {data,layout}=JSON.parse(json);
                await Plotly.newPlot(g,data,layout,{staticPlot:true});
                const label=[...g.querySelectorAll(`.${axis}tick text`)].find(n=>n.textContent==='5');
                const line=g.querySelector(`path.${axis}lines-above`);
                const ticks=[...g.querySelectorAll(`path.${axis}tick.ticks`)];
                if(!label||!line||!ticks.length) throw Error(`Missing visible nodes for ${axis}`);
                rows.push({loc:xy(label), line:line.getAttribute('d'), marks:ticks.map(p=>[p.getAttribute('d'),p.getAttribute('transform')]),
                    titleStandoff:g._fullLayout[axis+'axis'].title.standoff});
            }
            return JSON.stringify({version:Plotly.version,rows});
        }""",[|box (cases |> Array.map (fun (onY,c) -> [| (if onY then "y" else "x"); GenericChart.toFigureJson c |]))|])
}

let delta (rows:JToken) i j =
    Array.init 2 (fun k -> float rows.[i].["loc"].[k] - float rows.[j].["loc"].[k])

let axisUnchanged (rows:JToken) i j =
    for k in ["line";"marks";"titleStandoff"] do
        Expect.isTrue (JToken.DeepEquals(rows.[i].[k],rows.[j].[k])) $"The {k} did not change"

let closeTo (actual: float array) (want: float array) =
    for i in 0 .. 1 do
        Expect.isLessThan (abs(actual[i]-want[i])) 0.15 $"Measured {actual}, expected {want}"

let standoffCases =
    [|false,StyleParam.Side.Bottom,1.; false,StyleParam.Side.Top,-1.
      true,StyleParam.Side.Left,-1.; true,StyleParam.Side.Right,1.|]
    |> Array.collect (fun (onY,side,sign) -> [|for inside in [false;true] -> (onY,side,inside,sign*(if inside then -1. else 1.))|])

let standoffFigures () =
    standoffCases |> Array.collect(fun (onY,side,inside,_) -> [|for p in [0;19;-12] -> onY,withStandoff onY side inside p|])

[<Tests>]
let standoff =
    testCaseAsync "Standoff only displaces the tick labels perpendicular to x and y (#7006)" (
        run "2.34-ticklabel-standoff" rejectNetwork false (fun session -> task {
            let! result = measurePositions plotlySource.Value (standoffFigures ()) session
            let observed=JObject.Parse result
            let rows=observed.["rows"]
            Expect.equal (string observed.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
            for i in 0 .. standoffCases.Length - 1 do
                let y,side,inside,sign=standoffCases[i]
                let wanted p=if y then [|p*sign;0.|] else [|0.;p*sign|]
                for n,p in [1,19.;2,-12.] do
                    let d=delta rows (3*i+n) (3*i)
                    printfn "Standoff %A inside=%b %gpx -> %A" side inside p d
                    closeTo d (wanted p)
                    axisUnchanged rows (3*i+n) (3*i)
        }))
