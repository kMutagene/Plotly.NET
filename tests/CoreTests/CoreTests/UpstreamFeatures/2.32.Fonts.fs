module CoreTests.UpstreamFeatures.PlotlyJS_2_32_Fonts

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_32_Fonts_TestCharts

let private figure chart = JObject.Parse(GenericChart.toFigureJson chart)
let private textFont chart = (figure chart).["data"].[0].["textfont"]
let private strings (value: JToken) = value.ToObject<string array>()

[<Tests>]
let tests =
    testList "Plotly.js 2.32 fonts" [
        testCase "Weight reaches a scalar title and ordered scatter labels" (fun () ->
            let chart = weight ()
            Expect.equal (string (figure chart).["layout"].["title"].["font"].["weight"]) "bold" "Title font"
            Expect.sequenceEqual (strings (textFont chart).["weight"]) [ "normal"; "bold" ] "Per-point weights")
        testCase "Weight is omitted unless set and replaces the same property" (fun () ->
            let font = baseFont ()
            let read () = textFont (labels [ "first"; "second" ] font)
            let before = read ()
            Expect.isNull before.["weight"] "Legacy omission"
            Expect.isNull before.["weightsrc"] "No implicit source"
            Expect.isTrue (obj.ReferenceEquals(font, font.WithWeight StyleParam.FontWeight.Bold)) "Same Font instance"
            font.WithWeights [ StyleParam.FontWeight.Bold; StyleParam.FontWeight.Normal ] |> ignore
            Expect.sequenceEqual (strings (read().["weight"])) [ "bold"; "normal" ] "List replaces scalar"
            font.WithWeight(StyleParam.FontWeight.Normal).WithWeightSource("account:grid:weights") |> ignore
            let after = read () :?> JObject
            Expect.equal (string after.["weight"]) "normal" "Scalar replaces list"
            Expect.equal (string after.["weightsrc"]) "account:grid:weights" "Explicit reference"
            after.Remove("weight") |> ignore
            after.Remove("weightsrc") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "All former font keys remain intact")
        testCase "Style reaches a scalar title and ordered scatter labels" (fun () ->
            let chart = style ()
            Expect.equal (string (figure chart).["layout"].["title"].["font"].["style"]) "italic" "Title font"
            Expect.sequenceEqual (strings (textFont chart).["style"]) [ "normal"; "italic" ] "Per-point style")
        testCase "Style replaces its value and does not affect other settings" (fun () ->
            let font = baseFont().WithWeight StyleParam.FontWeight.Bold
            let read () = textFont (labels [ "one"; "two" ] font)
            let before = read ()
            Expect.isNull before.["style"] "Omitted style retains the runtime default"
            Expect.isNull before.["stylesrc"] "No implicit reference"
            Expect.isTrue (obj.ReferenceEquals(font, font.WithStyle StyleParam.FontStyle.Italic)) "Same font instance"
            font.WithStyles [ StyleParam.FontStyle.Italic; StyleParam.FontStyle.Normal ] |> ignore
            Expect.sequenceEqual (strings (read().["style"])) [ "italic"; "normal" ] "List replaces scalar"
            font.WithStyle(StyleParam.FontStyle.Normal).WithStyleSource("account:grid:styles") |> ignore
            let after = read () :?> JObject
            Expect.equal (string after.["style"]) "normal" "Scalar replaces list"
            Expect.equal (string after.["stylesrc"]) "account:grid:styles" "Explicit source"
            after.Remove("style") |> ignore
            after.Remove("stylesrc") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "Weight and all older fields are retained")
        testCase "Variant reaches a scalar title and ordered scatter labels" (fun () ->
            let chart = variant ()
            Expect.equal (string (figure chart).["layout"].["title"].["font"].["variant"]) "small-caps" "Title font"
            Expect.sequenceEqual (strings (textFont chart).["variant"]) [ "normal"; "small-caps"; "all-small-caps"; "all-petite-caps"; "petite-caps"; "unicase" ] "Per-point variant")
        testCase "Variant replaces its value and does not affect other settings" (fun () ->
            let font = baseFont().WithWeight StyleParam.FontWeight.Bold
            let read () = textFont (labels [ "one"; "two" ] font)
            let before = read ()
            Expect.isNull before.["variant"] "Omitted style retains the runtime default"
            Expect.isNull before.["variantsrc"] "No implicit reference"
            Expect.isTrue (obj.ReferenceEquals(font, font.WithVariant StyleParam.FontVariant.SmallCaps)) "Same font instance"
            font.WithVariants [ StyleParam.FontVariant.SmallCaps; StyleParam.FontVariant.Normal ] |> ignore
            Expect.sequenceEqual (strings (read().["variant"])) [ "small-caps"; "normal" ] "List replaces scalar"
            font.WithVariant(StyleParam.FontVariant.Normal).WithVariantSource("account:grid:variants") |> ignore
            let after = read () :?> JObject
            Expect.equal (string after.["variant"]) "normal" "Scalar replaces list"
            Expect.equal (string after.["variantsrc"]) "account:grid:variants" "Explicit source"
            after.Remove("variant") |> ignore
            after.Remove("variantsrc") |> ignore
            Expect.isTrue (JToken.DeepEquals(before, after)) "Weight and all older fields are retained")
        testCase "Scatter3d families preserve data order and replace the old scalar" (fun () ->
            let font = baseFont().WithStyle StyleParam.FontStyle.Italic
            let read () = textFont (spatialLabels font)
            Expect.equal (string (read().["family"])) "Arial" "Old scalar API"
            Expect.isNull (read().["familysrc"]) "Omission doesn't add a reference"
            Expect.isTrue (obj.ReferenceEquals(font, font.WithFamilies [ StyleParam.FontFamily.Courier_New; StyleParam.FontFamily.Arial ])) "Same font"
            Expect.sequenceEqual (strings (read().["family"])) [ "Courier New"; "Arial" ] "Ordered families"
            font.WithFamilySource("account:grid:family") |> Font.style(Family = StyleParam.FontFamily.Custom "serif") |> ignore
            let after = read ()
            Expect.equal (string after.["family"]) "serif" "Old scalar setter replaces the array"
            Expect.equal (string after.["familysrc"]) "account:grid:family" "Explicit Chart Studio reference"
            Expect.equal (string after.["style"]) "italic" "Other settings survive"
            Expect.sequenceEqual (strings ((textFont (families ())).["family"])) [ "Arial"; "monospace" ] "Custom family conversion")
    ]
