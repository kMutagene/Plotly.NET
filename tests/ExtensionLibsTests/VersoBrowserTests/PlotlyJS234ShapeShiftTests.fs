module Plotly.NET.Verso.BrowserTests.PlotlyJS234ShapeShiftTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_ShapeShift_TestCharts
open PuppeteerSharp
open BrowserHarness

let measureShapes source (session: Session) = task {
    use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
    return! session.Page.EvaluateFunctionAsync<string>(
        """async cases => {
            const rows=[];
            for(const [i,json] of cases.entries()){
                const g=document.body.appendChild(document.createElement('div'));
                const {data,layout}=JSON.parse(json);
                await Plotly.newPlot(g,data,layout,{staticPlot:true});
                const full=g._fullLayout,a=i<2?full.xaxis:full.yaxis;
                const path=[...g.querySelectorAll('.shapelayer .shape-group path')].map(p=>{
                    const length=p.getTotalLength(), u=p.getPointAtLength(0),v=p.getPointAtLength(length),b=p.getBBox();
                    return {ends:[u.x,u.y,v.x,v.y],box:[b.x,b.y,b.width,b.height]};
                });
                const labels=[...g.querySelectorAll('.shape-label-text')].map(n=>n.textContent);
                const centers=a._categories.map((_,j)=>a.l2p(j)+a._offset);
                rows.push({axis:a.type,path,labels,centers,labelsOnAxis:[...g.querySelectorAll(`.${i<2?'x':'y'}tick text`)].map(n=>n.textContent),categories:a._categories});
                Plotly.purge(g);g.remove();
            }
            return JSON.stringify({version:Plotly.version,rows});
        }""", [|box ([|reversed false;reversed true;nested false;nested true|] |> Array.map GenericChart.toFigureJson)|])
}

[<Tests>]
let tests =
    testCaseAsync "Category edges move each shape vertex, including named multicategory pairs (#7005)" (
        run "2.34-shape-shifts" rejectNetwork false (fun session -> task {
            let! json = measureShapes plotlySource.Value session
            printfn "Measured shape path endpoints and labels: %s" json
            let obs=JObject.Parse json
            let rows=obs.["rows"]
            let near actual expected = Expect.isLessThan (abs(actual-expected)) 0.7 $"Endpoint {actual}, expected {expected}"
            let center i j = float rows.[i].["centers"].[j]
            let endAt i s c = float rows.[i].["path"].[s].["ends"].[c]
            let boxDim i s c = float rows.[i].["path"].[s].["box"].[c]
            Expect.equal (string obs.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
            Expect.equal (string rows.[1].["axis"]) "category" "Named X coordinates on a category axis"
            Expect.isLessThan (center 1 1) (center 1 0) "The axis is genuinely reversed"
            let xHalf=(center 1 0 - center 1 1)/2.
            near (endAt 0 0 0) (center 0 0)
            near (endAt 0 0 2) (center 0 2)
            near (endAt 1 0 0) (center 1 0-xHalf)
            near (endAt 1 0 2) (center 1 2+xHalf)
            Expect.contains (rows.[1].["labels"] |> Seq.map string) "slope: -1.5" "The label also uses shifted data coordinates"
            for i in 0..3 do near (endAt 1 1 i) (endAt 0 1 i)
            Expect.equal (string rows.[3].["axis"]) "multicategory" "Named pairs reach the multicategory axis"
            Expect.sequenceEqual (rows.[3].["categories"].[1] |> Seq.map string) ["A";"D"] "First pair resolved"
            Expect.sequenceEqual (rows.[3].["categories"].[3] |> Seq.map string) ["B";"D"] "Second pair resolved"
            let yStep=center 3 0 - center 3 1
            near (boxDim 2 0 3) 0.
            near (boxDim 3 0 3) yStep
            near (boxDim 3 0 1 + yStep/2.) (center 3 1)
            near (endAt 3 1 1) (center 3 1+yStep/2.)
            near (endAt 3 1 3) (center 3 3-yStep/4.)
            Expect.contains (rows.[3].["labels"] |> Seq.map string) "around A,D" "Named rectangle label is present"
        }))
