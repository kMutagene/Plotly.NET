module Plotly.NET.Verso.BrowserTests.PlotlyJS234TickLabelIndexTests

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_TickLabelIndex_TestCharts
open PuppeteerSharp
open BrowserHarness

let measureTickLabelIndex source (session: Session) = task {
    use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = source))
    let offsets (a: Plotly.NET.LayoutObjects.LinearAxis) = a.WithTickLabelIndices([-1;0;6])
    let neg (a: Plotly.NET.LayoutObjects.LinearAxis) = a.WithTickLabelIndex(-1)
    let cases = [|calendar false 1 "%b %Y" true id; scalarOffset (); arrayOffsets ()
                  calendar true 2 "%b %Y" true offsets; calendar true 1 "%b %Y" true id
                  calendar false 1 "%Y" true neg; calendar false 1 "%Y" true id
                  calendar false 1 "%b %Y" false neg; calendar false 1 "%b %Y" false id
                  numeric neg; numeric id|]
    return! session.Page.EvaluateFunctionAsync<string>(
        """async cases => {
            const g=document.body.appendChild(document.createElement('div')); const rows=[];
            for(const json of cases){
                const {data,layout}=JSON.parse(json);
                await Plotly.newPlot(g,data,layout,{staticPlot:true});
                const labels=[...g.querySelectorAll('.xtick text')].map(t=>({text:t.textContent,x:t.getBoundingClientRect().left,val:t.__data__.value})).sort((a,b)=>a.x-b.x);
                const marks=[...g.querySelectorAll('path.xtick.ticks')].map(p=>[p.getAttribute('d'),p.getAttribute('transform')]);
                rows.push({labels,marks,range:g._fullLayout.xaxis.range});
            }
            return JSON.stringify({version:Plotly.version,rows});
        }""",[|box (cases |> Array.map GenericChart.toFigureJson)|])
}

[<Tests>]
let tests =
    testCaseAsync "Minor offsets move real labels but keep major and minor marks (#7036)" (
        run "2.34-ticklabel-index" rejectNetwork false (fun session -> task {
            let! result = measureTickLabelIndex plotlySource.Value session
            let r=JObject.Parse result
            let rows=r.["rows"]
            let labels i=rows.[i].["labels"] |> Seq.map (fun t -> string t.["text"]) |> Seq.toList
            printfn "Tick label offsets: %A" [for i in 0..10 -> labels i]
            Expect.equal (string r.["version"]) Globals.PLOTLYJS_VERSION "Pinned runtime"
            Expect.isTrue (labels 1 |> List.exists (fun text -> text.StartsWith("Dec 2020"))) "-1 labels December at the end of the year"
            Expect.notEqual (labels 1) (labels 0) "Omission labels a different set of dates"
            let reversed=labels 2
            Expect.contains reversed "Dec 2021" "Negative member"
            Expect.contains reversed "Jan 2022" "Zero member"
            Expect.contains reversed "Jul 2022" "Positive member"
            Expect.isTrue ((reversed |> List.findIndex ((=) "Jul 2022")) < (reversed |> List.findIndex ((=) "Jan 2022"))) "Physical axis direction reversed"
            Expect.isLessThan (List.length (labels 3)) (List.length reversed) "Step applies to the anchored major ticks"
            for withOption,withoutOption in [5,6;7,8] do
                Expect.equal (labels withOption) (labels withoutOption) "Incompatible format or missing minors keeps standard labels"
            Expect.equal (labels 9) ["8";"18";"28"] "Numeric axis labels the previous minor ticks"
            for a,b in [0,1;2,3;2,4;5,6;7,8;9,10] do
                Expect.isNonEmpty (rows.[a].["marks"] |> Seq.toList) "Actual tick marks were measured"
                Expect.isTrue (JToken.DeepEquals(rows.[a].["marks"],rows.[b].["marks"])) "Labels don't move tick marks"
        }))
