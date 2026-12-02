module CoreTests.UpstreamFeatures.PlotlyJS_2_33_Fonts

open System
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_32_Fonts_TestCharts
open PlotlyJS_2_33_Fonts_TestCharts

let private figure chart = JObject.Parse(GenericChart.toFigureJson chart)
let private textFont chart = (figure chart).["data"].[0].["textfont"]

[<Tests>]
let weights =
    testList "Plotly.js 2.33 numeric font weight (#6990)" [
        testCase "Scalar and mixed arrays preserve JSON token types and input order" (fun () ->
            let chart = numericWeight ()
            let title = (figure chart).["layout"].["title"].["font"].["weight"]
            Expect.equal title.Type JTokenType.Integer "No string conversion of numeric weights"
            Expect.equal (int title) 537 "Title keeps a non-hundred integer"
            let values = (textFont chart).["weight"] |> Seq.toArray
            Expect.sequenceEqual (values |> Array.map _.Type)
                [ JTokenType.Integer; JTokenType.String; JTokenType.Integer; JTokenType.String; JTokenType.Integer ] "Mixed token kinds"
            Expect.sequenceEqual (values |> Array.map string) [ "1"; "normal"; "537"; "bold"; "1000" ] "Exact values in caller order")
        testCase "Scalar, numeric array and named weight replace the same key and leave weightsrc alone" (fun () ->
            let font = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithWeightSource("account:grid:weight")
            let read () = textFont (labels [ "first"; "second" ] font)
            let before = read ()
            Expect.isNull before.["weight"] "Setting a source does not emit a weight"
            Expect.isTrue (obj.ReferenceEquals(font, font.WithNumericWeight(1))) "Scalar returns the same font"
            Expect.equal (int (read().["weight"])) 1 "Inclusive lower bound"
            Expect.isTrue (obj.ReferenceEquals(font, font.WithNumericWeights [ 1000; 537 ])) "Array returns the same font"
            Expect.sequenceEqual ((read().["weight"]).ToObject<int array>()) [ 1000; 537 ] "Array replaces scalar"
            font.WithNumericWeight(1000) |> ignore
            Expect.equal (int (read().["weight"])) 1000 "Scalar replaces array; upper bound is inclusive"
            font.WithWeight(StyleParam.FontWeight.Normal) |> ignore
            Expect.equal (string (read().["weight"])) "normal" "Named setter still works"
            let after = read () :?> JObject
            after.Remove("weight") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "Existing styles and source are untouched")
        testCase "Invalid weights fail before mutating the font, including a later invalid sequence item" (fun () ->
            let font = baseFont().WithWeight(StyleParam.FontWeight.Bold)
            let read () = textFont (labels [ "first"; "second" ] font)
            let before = read ()
            for apply in [ (fun () -> font.WithNumericWeight(0)); (fun () -> font.WithNumericWeight(1001));
                           (fun () -> font.WithNumericWeights(seq { 400; -1 }));
                           (fun () -> font.WithWeightValues [ StyleParam.FontWeightValue.Named StyleParam.FontWeight.Normal; StyleParam.FontWeightValue.Numeric 1001 ]) ] do
                Expect.throwsT<ArgumentException> (apply >> ignore) "Outside the supported range"
                Expect.isTrue (JToken.DeepEquals(before, read ())) "Validation is atomic")
        testCase "Existing encoded-array route preserves its typed wire object for a numeric font" (fun () ->
            let encodedFont = textFont (encodedWeight ())
            Expect.equal (string encodedFont.["weight"].["dtype"]) "i4" "Not converted into a new wrapper"
            Expect.isFalse (String.IsNullOrEmpty(string encodedFont.["weight"].["bdata"])) "Existing encoded payload"
            Expect.isNull encodedFont.["weightsrc"] "No implicit source")
    ]
