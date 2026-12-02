module Plotly.NET.Verso.BrowserTests.PlotlyJS234GeometricMeanTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_GeometricMean_TestCharts
open PuppeteerSharp
open BrowserHarness

let measureGeometric source (session: Session) = task {
    use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
    let cart =
        [| for y in [false;true] do
               yield! [|geometric y StyleParam.GeometricMeanOrder.Ascending;
                        geometric y StyleParam.GeometricMeanOrder.Descending;
                        arithmetic y StyleParam.CategoryOrder.MeanAscending;
                        arithmetic y StyleParam.CategoryOrder.MeanDescending|] |]
    return! session.Page.EvaluateFunctionAsync<string>(
        """async figures => {
            const rows=[];
            for(const [i,json] of figures.entries()){
                const g = document.body.appendChild(document.createElement('div'));
                const {data,layout}=JSON.parse(json);
                if (i===11 || i===12) {
                    for(const axis of ['xaxis','yaxis','zaxis']) layout.scene[axis].categoryorder=i===11?'trace':'mean ascending';
                }
                try {await Plotly.newPlot(g,data,layout,{staticPlot:true});}
                catch(error){
                    if(i!==8 && i!==12) throw Error('Category case '+i+': '+error.stack);
                    rows.push({error:String(error),index:i,sceneCategoryOrder:g._fullLayout?.scene?.xaxis?.categoryorder});
                    Plotly.purge(g);g.remove();continue;
                }
                const f=g._fullLayout;
                const category=a=>({type:a.type,order:a.categoryorder??null,categories:a._categories??null});
                if(i<8){
                    const dir=i<4?'x':'y';
                    rows.push({...category(f[dir+'axis']), labels:[...g.querySelectorAll(`.${dir}tick text`)].map(n=>n.textContent)});
                } else if (i===8 || i===11 || i===12) {
                    const a=(f.scene._scene.fullSceneLayout??f.scene).xaxis;
                    rows.push({...category(a), rendered:!!f.scene._scene});
                } else {
                    const dir=i===9?'angular':'radial',a=f.polar[dir+'axis'];
                    rows.push({...category(a),labels:[...g.querySelectorAll(`.${dir}axistick text`)].map(n=>n.textContent),rendered:!!g.querySelector('.polarlayer .scatterlayer path')});
                }
                Plotly.purge(g);g.remove();
            }
            return JSON.stringify({version:Plotly.version,rows});
        }""",[|box (Array.concat [cart;[|scenes ()|];polars ();[|scenes (); scenes ()|]] |> Array.map GenericChart.toFigureJson)|])
}

[<Tests>]
let tests =
    testCaseAsync "Geometric mean visibly sorts both Cartesian axes across traces, unlike arithmetic mean (#6223)" (
        run "2.34-geometric-mean" rejectNetwork false (fun session -> task {
            let! result = measureGeometric plotlySource.Value session
            printfn "Category ordering measurements: %s" result
            let obs = JObject.Parse result
            let row: JToken = obs.["rows"]
            Expect.equal (string obs.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
            let expected =
                [|["skewed";"mid";"balanced"];["balanced";"mid";"skewed"]
                  ["mid";"balanced";"skewed"];["skewed";"balanced";"mid"]|]
            for i in 0..7 do
                let r = row.[i]
                Expect.sequenceEqual (r.["categories"] |> Seq.map string) expected[i%4] "Categories actually ordered after calc"
                Expect.sequenceEqual (r.["labels"] |> Seq.map string) expected[i%4] "Visible categories agree with calc"
            for i in [9;10;11] do
                Expect.isTrue (row.[i].["rendered"].ToObject<bool>()) "Polar plots and trace-order scene actually render"
                Expect.equal (string row.[i].["type"]) "category" "This is a categorical axis"
                Expect.sequenceEqual (row.[i].["categories"] |> Seq.map string) categories "No geometric sort on the polar plots or trace-order scene"
            Expect.equal (string row.[8].["sceneCategoryOrder"]) "geometric mean ascending" "The scene accepts the token in defaults"
            let sceneError = string row.[8].["error"]
            Expect.stringContains sceneError "TypeError: Cannot read properties of undefined (reading 'length')" "This upstream release cannot sort this scene by value"
            Expect.equal (string row.[12].["error"]) sceneError "Arithmetic mean has the same scene limitation"
        }))
