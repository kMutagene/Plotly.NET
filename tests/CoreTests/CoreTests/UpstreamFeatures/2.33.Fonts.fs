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

[<Tests>]
let shadowTests =
    testList "Plotly.js 2.33 SVG shadow (#6983)" [
        testCase "Ordered labels and scalar title serialize exact shadow values" (fun () ->
            let chart = shadowedLabels ()
            let title = (figure chart).["layout"].["title"].["font"].["shadow"]
            Expect.equal (string title) "1px 2px 3px red, 0px 0px 2px blue" "Scalar title"
            let labelTrace = (figure chart).["data"].[0]
            Expect.sequenceEqual (labelTrace.["textfont"].["shadow"].ToObject<string array>()) [ "none"; "1px 2px 3px red"; "auto" ] "Ordered per-label wire values"
            Expect.sequenceEqual (labelTrace.["text"].ToObject<string array>()) [ "No shadow"; "Red shadow"; "Contrast shadow" ] "Source strings are unchanged"
            Expect.equal (string labelTrace.["textfont"].["variant"]) "small-caps" "Variant is independent")
        testCase "Fluent shadow is explicit and independent of defaults and other styles" (fun () ->
            let f = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithNumericWeight(537).WithVariant(StyleParam.FontVariant.SmallCaps)
            let chart = labels [ "No shadow"; "Red shadow"; "Contrast shadow" ] f
            let read () = (figure chart).["data"].[0]
            let before = read ()
            Expect.isNull before.["textfont"].["shadow"] "No .NET default"
            Expect.isNull before.["textfont"].["shadowsrc"] "No implicit source"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithShadow("1px 2px 3px red, 0px 0px 2px blue"))) "Scalar returns same instance"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithShadows [ "none"; "1px 2px 3px red"; "auto" ])) "Array returns same instance"
            Expect.sequenceEqual ((read()).["textfont"].["shadow"].ToObject<string array>()) [ "none"; "1px 2px 3px red"; "auto" ] "Array replaces scalar"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithShadowSource("account:grid:shadow"))) "Source returns same instance"
            f.WithShadow("1px 2px 3px red, 0px 0px 2px blue") |> ignore
            let after = read ()
            let font = after.["textfont"] :?> JObject
            Expect.equal (string font.["shadow"]) "1px 2px 3px red, 0px 0px 2px blue" "Scalar replaces array"
            Expect.equal (string font.["shadowsrc"]) "account:grid:shadow" "Explicit source survives"
            font.Remove("shadow") |> ignore
            font.Remove("shadowsrc") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "Other styles and trace data remain intact")
    ]

[<Tests>]
let linepositionTests =
    testList "Plotly.js 2.33 SVG lineposition (#6983)" [
        testCase "Ordered labels and scalar title serialize exact lineposition values" (fun () ->
            let chart = decoratedLabels ()
            let title = (figure chart).["layout"].["title"].["font"].["lineposition"]
            Expect.equal (string title) "under+over+through" "Scalar title"
            let labelTrace = (figure chart).["data"].[0]
            Expect.sequenceEqual (labelTrace.["textfont"].["lineposition"].ToObject<string array>()) [ "none"; "under"; "over"; "through"; "under+over"; "under+through"; "over+through"; "under+over+through" ] "Ordered per-label wire values"
            Expect.sequenceEqual (labelTrace.["text"].ToObject<string array>()) [ "No line"; "Under"; "Over"; "Through"; "Under and over"; "Under and through"; "Over and through"; "All lines" ] "Source strings are unchanged"
            Expect.equal (string labelTrace.["textfont"].["variant"]) "small-caps" "Variant is independent")
        testCase "Fluent lineposition is explicit and independent of defaults and other styles" (fun () ->
            let f = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithNumericWeight(537).WithVariant(StyleParam.FontVariant.SmallCaps)
            let chart = labels [ "No line"; "Under"; "Over"; "Through"; "Under and over"; "Under and through"; "Over and through"; "All lines" ] f
            let read () = (figure chart).["data"].[0]
            let before = read ()
            Expect.isNull before.["textfont"].["lineposition"] "No .NET default"
            Expect.isNull before.["textfont"].["linepositionsrc"] "No implicit source"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough))) "Scalar returns same instance"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithLinePositions [ StyleParam.FontLinePosition.None; StyleParam.FontLinePosition.Under; StyleParam.FontLinePosition.Over; StyleParam.FontLinePosition.Through; StyleParam.FontLinePosition.UnderOver; StyleParam.FontLinePosition.UnderThrough; StyleParam.FontLinePosition.OverThrough; StyleParam.FontLinePosition.UnderOverThrough ])) "Array returns same instance"
            Expect.sequenceEqual ((read()).["textfont"].["lineposition"].ToObject<string array>()) [ "none"; "under"; "over"; "through"; "under+over"; "under+through"; "over+through"; "under+over+through" ] "Array replaces scalar"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithLinePositionSource("account:grid:lineposition"))) "Source returns same instance"
            f.WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough) |> ignore
            let after = read ()
            let font = after.["textfont"] :?> JObject
            Expect.equal (string font.["lineposition"]) "under+over+through" "Scalar replaces array"
            Expect.equal (string font.["linepositionsrc"]) "account:grid:lineposition" "Explicit source survives"
            font.Remove("lineposition") |> ignore
            font.Remove("linepositionsrc") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "Other styles and trace data remain intact")
    ]

[<Tests>]
let textcaseTests =
    testList "Plotly.js 2.33 SVG textcase (#6983)" [
        testCase "Ordered labels and scalar title serialize exact textcase values" (fun () ->
            let chart = transformedLabels ()
            let title = (figure chart).["layout"].["title"].["font"].["textcase"]
            Expect.equal (string title) "upper" "Scalar title"
            let labelTrace = (figure chart).["data"].[0]
            Expect.sequenceEqual (labelTrace.["textfont"].["textcase"].ToObject<string array>()) [ "normal"; "word caps"; "upper"; "lower" ] "Ordered per-label wire values"
            Expect.sequenceEqual (labelTrace.["text"].ToObject<string array>()) [ "MiXeD original"; "two words"; "Make Upper"; "Make Lower" ] "Source strings are unchanged"
            Expect.equal (string labelTrace.["textfont"].["variant"]) "small-caps" "Variant is independent")
        testCase "Fluent textcase is explicit and independent of defaults and other styles" (fun () ->
            let f = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithNumericWeight(537).WithVariant(StyleParam.FontVariant.SmallCaps)
            let chart = labels [ "MiXeD original"; "two words"; "Make Upper"; "Make Lower" ] f
            let read () = (figure chart).["data"].[0]
            let before = read ()
            Expect.isNull before.["textfont"].["textcase"] "No .NET default"
            Expect.isNull before.["textfont"].["textcasesrc"] "No implicit source"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithTextCase(StyleParam.FontTextCase.Upper))) "Scalar returns same instance"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithTextCases [ StyleParam.FontTextCase.Normal; StyleParam.FontTextCase.WordCaps; StyleParam.FontTextCase.Upper; StyleParam.FontTextCase.Lower ])) "Array returns same instance"
            Expect.sequenceEqual ((read()).["textfont"].["textcase"].ToObject<string array>()) [ "normal"; "word caps"; "upper"; "lower" ] "Array replaces scalar"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithTextCaseSource("account:grid:textcase"))) "Source returns same instance"
            f.WithTextCase(StyleParam.FontTextCase.Upper) |> ignore
            let after = read ()
            let font = after.["textfont"] :?> JObject
            Expect.equal (string font.["textcase"]) "upper" "Scalar replaces array"
            Expect.equal (string font.["textcasesrc"]) "account:grid:textcase" "Explicit source survives"
            font.Remove("textcase") |> ignore
            font.Remove("textcasesrc") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "Other styles and trace data remain intact")
    ]
