module CoreTests.UpstreamFeatures.PlotlyJS_2_31_RawCone

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_31_RawCone_TestCharts

let private data chart = JObject.Parse(GenericChart.toFigureJson chart).["data"]

[<Tests>]
let tests =
    testList "Plotly.js 2.31 raw cone sizing" [
        testCase "raw is opt-in and omission does not write a size reference" (fun () ->
            let legacy = (data (cone ())).[0]
            let actual = (data (raw ())).[0]
            let explicit = (data (smaller ())).[0]
            Expect.equal (string legacy.["sizemode"]) "scaled" "Existing scaled mode is unchanged"
            Expect.equal (string actual.["sizemode"]) "raw" "Opt into actual vector lengths"
            Expect.isNull actual.["sizeref"] "Leave the upstream default implicit"
            Expect.equal (float explicit.["sizeref"]) 0.5 "Keep fractional numeric references"
            Expect.isTrue (JToken.DeepEquals(legacy.["u"], actual.["u"])) "Vectors are not rewritten")
        testCase "low-level raw style preserves a prior numeric reference" (fun () ->
            let trace = lowLevel ()
            let before = trace |> GenericChart.ofTraceObject false |> data
            let after = trace |> Trace3DStyle.SetConeRawSizeMode() |> GenericChart.ofTraceObject false |> data
            Expect.equal (string before.[0].["sizemode"]) "absolute" "Legacy absolute mode remains available"
            Expect.equal (string after.[0].["sizemode"], float after.[0].["sizeref"]) ("raw", 0.75) "Only mode changes on omission")
        testCase "chart raw sizing leaves scatter3d marker and streamtube unchanged" (fun () ->
            let chart =
                Chart.combine [
                    cone ()
                    Chart.Point3D([ 0; 1 ], [ 1; 2 ], [ 2; 3 ], Marker = Plotly.NET.TraceObjects.Marker.init(Size = 4), UseDefaults = false)
                    Trace3D.initStreamTube (Trace3DStyle.StreamTube(X = [ 0; 1 ], Y = [ 0; 1 ], Z = [ 0; 1 ], U = [ 1; 2 ], V = [ 0; 0 ], W = [ 0; 0 ], SizeRef = 0.8))
                    |> GenericChart.ofTraceObject false
                ]
            let before = data chart
            let after = chart |> Chart.withConeRawSizeMode(0.25) |> data
            Expect.equal (float after.[0].["sizeref"]) 0.25 "Style the cone"
            for i in [ 1; 2 ] do
                Expect.isTrue (JToken.DeepEquals(before.[i], after.[i])) "Do not style other traces")
    ]
