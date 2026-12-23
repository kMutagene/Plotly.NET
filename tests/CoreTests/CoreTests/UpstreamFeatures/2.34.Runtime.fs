module CoreTests.UpstreamFeatures.PlotlyJS_2_34_Runtime

open System
open System.IO
open System.Reflection
open System.Security.Cryptography
open Expecto
open Plotly.NET
open TestUtils.HtmlCodegen

let private bundle = "plotly-2.34.0.min.js"
let private bundleHash = "bf9124cff25d3a1afb1924d16a9d1dadc49b4e9410fd1f63c682958b8720ba9b"
let private noticesHash = "fe0e8936506c60808d94f6f277ab09ab087f4112a21bd62c64a1df2a75e80582"

let private checkResource (assembly: Assembly) suffix size hash =
    let name = assembly.GetName().Name + "." + bundle + suffix
    use stream = assembly.GetManifestResourceStream(name)
    Expect.isNotNull stream $"{name} is embedded"
    Expect.equal stream.Length size $"{name} byte count"
    Expect.equal (Convert.ToHexString(SHA256.HashData stream).ToLowerInvariant()) hash $"{name} SHA-256"

[<Tests>]
let tests =
    testList "Plotly.js 2.34.0 runtime" [
        testCase "Core and both F# test assemblies embed the shipped bundle and notices" (fun () ->
            for assembly in [ typeof<GenericChart>.Assembly; Assembly.GetExecutingAssembly(); Assembly.Load("FSharpTestBase") ] do
                checkResource assembly "" 3644093L bundleHash
                checkResource assembly ".LICENSE.txt" 2297L noticesHash)
        testCase "A real chart defaults to the current CDN and embeds offline without it" (fun () ->
            let chart = Chart.Point([ 0; 1 ], [ 2; 3 ], UseDefaults = false)
            Expect.equal Globals.PLOTLYJS_VERSION "2.34.0" "Public runtime pin"
            let cdnScript = $"src=\"https://cdn.plot.ly/{bundle}\""
            // Only embedded HTML includes the runtime reference; chart HTML is a fragment.
            cdnScript |> substringIsInChart chart GenericChart.toEmbeddedHTML
            let offline =
                chart
                |> Chart.withDisplayOptions (DisplayOptions.init(PlotlyJSReference = PlotlyJSReference.Full))
            "plotly.js v2.34.0" |> substringIsInChart offline GenericChart.toEmbeddedHTML
            Expect.isFalse ((GenericChart.toEmbeddedHTML offline).Contains(cdnScript)) "No CDN script needed offline"
            "Plotly.newPlot(" |> chartGeneratedContains offline
            let data = """var data = [{"type":"scatter","mode":"markers","x":[0,1],"y":[2,3],"marker":{},"line":{}}];"""
            data |> chartGeneratedContains chart
            data |> chartGeneratedContains offline)
    ]
