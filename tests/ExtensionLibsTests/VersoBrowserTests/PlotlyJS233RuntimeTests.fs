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
