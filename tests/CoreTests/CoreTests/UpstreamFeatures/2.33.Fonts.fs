module CoreTests.UpstreamFeatures.PlotlyJS_2_33_Fonts

open System
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open TestUtils.HtmlCodegen
open PlotlyJS_2_32_Fonts_TestCharts
open PlotlyJS_2_33_Fonts_TestCharts

// Reject duplicate keys instead of letting JObject silently keep the last value.
let private textFont chart =
    let settings = JsonLoadSettings(DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error)
    (JObject.Parse(GenericChart.toFigureJson chart, settings)).["data"].[0].["textfont"]

[<Tests>]
let weights =
    testList "Plotly.js 2.33 numeric font weight (#6990)" [
        // Full statements rendered from the fixtures using generate-chart-markup.fsx.
        testCase "Scalar and mixed arrays preserve JSON token types and input order" (fun () ->
            let chart = numericWeight ()
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5],"y":[1,1,1,1,1],"text":["Minimum","Normal","Exact","Bold","Maximum"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":[1,"normal",537,"bold",1000]}}];""" |> chartGeneratedContains chart
            """var layout = {"title":{"text":"Exact title","font":{"family":"Arial","size":20.0,"color":"purple","weight":537}},"width":800,"height":320};""" |> chartGeneratedContains chart
            let kinds = (textFont chart).["weight"] |> Seq.map _.Type
            Expect.sequenceEqual kinds
                [ JTokenType.Integer; JTokenType.String; JTokenType.Integer; JTokenType.String; JTokenType.Integer ]
                "Mixed weights have distinct numeric and named token types")
        testCase "Scalar, numeric array and named weight replace the same key and leave weightsrc alone" (fun () ->
            let font = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithWeightSource("account:grid:weight")
            let chart () = labels [ "first"; "second" ] font
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weightsrc":"account:grid:weight"}}];""" |> chartGeneratedContains (chart ())
            Expect.isTrue (obj.ReferenceEquals(font, font.WithNumericWeight(1))) "Scalar returns the same font"
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weightsrc":"account:grid:weight","weight":1}}];""" |> chartGeneratedContains (chart ())
            Expect.isTrue (obj.ReferenceEquals(font, font.WithNumericWeights [ 1000; 537 ])) "Array returns the same font"
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weightsrc":"account:grid:weight","weight":[1000,537]}}];""" |> chartGeneratedContains (chart ())
            font.WithNumericWeight(1000) |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weightsrc":"account:grid:weight","weight":1000}}];""" |> chartGeneratedContains (chart ())
            font.WithWeight(StyleParam.FontWeight.Normal) |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weightsrc":"account:grid:weight","weight":"normal"}}];""" |> chartGeneratedContains (chart ()))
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
            Expect.equal encodedFont.["weight"].Type JTokenType.Object "Not converted into a plain array"
            Expect.equal (string encodedFont.["weight"].["dtype"]) "i4" "Existing integer dtype"
            Expect.isFalse (String.IsNullOrEmpty(string encodedFont.["weight"].["bdata"])) "Existing encoded payload"
            Expect.isNull encodedFont.["weightsrc"] "No implicit source")
    ]

[<Tests>]
let shadowTests =
    testList "Plotly.js 2.33 SVG shadow (#6983)" [
        testCase "Ordered labels and scalar title serialize exact shadow values" (fun () ->
            let chart = shadowedLabels ()
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3],"y":[1,1,1],"text":["No shadow","Red shadow","Contrast shadow"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","variant":"small-caps","shadow":["none","1px 2px 3px red","auto"]}}];""" |> chartGeneratedContains chart
            """var layout = {"title":{"text":"Title with two shadows","font":{"family":"Arial","size":20.0,"color":"purple","shadow":"1px 2px 3px red, 0px 0px 2px blue"}},"width":650,"height":320};""" |> chartGeneratedContains chart)
        testCase "Fluent shadow is explicit and independent of defaults and other styles" (fun () ->
            let f = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithNumericWeight(537).WithVariant(StyleParam.FontVariant.SmallCaps)
            let chart = labels [ "No shadow"; "Red shadow"; "Contrast shadow" ] f
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3],"y":[1,1,1],"text":["No shadow","Red shadow","Contrast shadow"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps"}}];""" |> chartGeneratedContains chart
            Expect.isTrue (obj.ReferenceEquals(f, f.WithShadow("1px 2px 3px red, 0px 0px 2px blue"))) "Scalar returns same instance"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithShadows [ "none"; "1px 2px 3px red"; "auto" ])) "Array returns same instance"
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3],"y":[1,1,1],"text":["No shadow","Red shadow","Contrast shadow"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps","shadow":["none","1px 2px 3px red","auto"]}}];""" |> chartGeneratedContains chart
            Expect.isTrue (obj.ReferenceEquals(f, f.WithShadowSource("account:grid:shadow"))) "Source returns same instance"
            f.WithShadow("1px 2px 3px red, 0px 0px 2px blue") |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3],"y":[1,1,1],"text":["No shadow","Red shadow","Contrast shadow"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps","shadow":"1px 2px 3px red, 0px 0px 2px blue","shadowsrc":"account:grid:shadow"}}];""" |> chartGeneratedContains chart)
    ]

[<Tests>]
let linepositionTests =
    testList "Plotly.js 2.33 SVG lineposition (#6983)" [
        testCase "Ordered labels and scalar title serialize exact lineposition values" (fun () ->
            let chart = decoratedLabels ()
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6,7,8],"y":[1,1,1,1,1,1,1,1],"text":["No line","Under","Over","Through","Under and over","Under and through","Over and through","All lines"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","variant":"small-caps","lineposition":["none","under","over","through","under+over","under+through","over+through","under+over+through"]}}];""" |> chartGeneratedContains chart
            """var layout = {"title":{"text":"Title with all lines","font":{"family":"Arial","size":20.0,"color":"purple","lineposition":"under+over+through"}},"width":900,"height":320};""" |> chartGeneratedContains chart)
        testCase "Fluent lineposition is explicit and independent of defaults and other styles" (fun () ->
            let f = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithNumericWeight(537).WithVariant(StyleParam.FontVariant.SmallCaps)
            let chart = labels [ "No line"; "Under"; "Over"; "Through"; "Under and over"; "Under and through"; "Over and through"; "All lines" ] f
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6,7,8],"y":[1,1,1,1,1,1,1,1],"text":["No line","Under","Over","Through","Under and over","Under and through","Over and through","All lines"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps"}}];""" |> chartGeneratedContains chart
            Expect.isTrue (obj.ReferenceEquals(f, f.WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough))) "Scalar returns same instance"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithLinePositions [ StyleParam.FontLinePosition.None; StyleParam.FontLinePosition.Under; StyleParam.FontLinePosition.Over; StyleParam.FontLinePosition.Through; StyleParam.FontLinePosition.UnderOver; StyleParam.FontLinePosition.UnderThrough; StyleParam.FontLinePosition.OverThrough; StyleParam.FontLinePosition.UnderOverThrough ])) "Array returns same instance"
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6,7,8],"y":[1,1,1,1,1,1,1,1],"text":["No line","Under","Over","Through","Under and over","Under and through","Over and through","All lines"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps","lineposition":["none","under","over","through","under+over","under+through","over+through","under+over+through"]}}];""" |> chartGeneratedContains chart
            Expect.isTrue (obj.ReferenceEquals(f, f.WithLinePositionSource("account:grid:lineposition"))) "Source returns same instance"
            f.WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough) |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6,7,8],"y":[1,1,1,1,1,1,1,1],"text":["No line","Under","Over","Through","Under and over","Under and through","Over and through","All lines"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps","lineposition":"under+over+through","linepositionsrc":"account:grid:lineposition"}}];""" |> chartGeneratedContains chart)
    ]

[<Tests>]
let textcaseTests =
    testList "Plotly.js 2.33 SVG textcase (#6983)" [
        testCase "Ordered labels and scalar title serialize exact textcase values" (fun () ->
            let chart = transformedLabels ()
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4],"y":[1,1,1,1],"text":["MiXeD original","two words","Make Upper","Make Lower"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","variant":"small-caps","textcase":["normal","word caps","upper","lower"]}}];""" |> chartGeneratedContains chart
            """var layout = {"title":{"text":"Mixed Case Title","font":{"family":"Arial","size":20.0,"color":"purple","textcase":"upper"}},"width":650,"height":320};""" |> chartGeneratedContains chart)
        testCase "Fluent textcase is explicit and independent of defaults and other styles" (fun () ->
            let f = baseFont().WithStyle(StyleParam.FontStyle.Italic).WithNumericWeight(537).WithVariant(StyleParam.FontVariant.SmallCaps)
            let chart = labels [ "MiXeD original"; "two words"; "Make Upper"; "Make Lower" ] f
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4],"y":[1,1,1,1],"text":["MiXeD original","two words","Make Upper","Make Lower"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps"}}];""" |> chartGeneratedContains chart
            Expect.isTrue (obj.ReferenceEquals(f, f.WithTextCase(StyleParam.FontTextCase.Upper))) "Scalar returns same instance"
            Expect.isTrue (obj.ReferenceEquals(f, f.WithTextCases [ StyleParam.FontTextCase.Normal; StyleParam.FontTextCase.WordCaps; StyleParam.FontTextCase.Upper; StyleParam.FontTextCase.Lower ])) "Array returns same instance"
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4],"y":[1,1,1,1],"text":["MiXeD original","two words","Make Upper","Make Lower"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps","textcase":["normal","word caps","upper","lower"]}}];""" |> chartGeneratedContains chart
            Expect.isTrue (obj.ReferenceEquals(f, f.WithTextCaseSource("account:grid:textcase"))) "Source returns same instance"
            f.WithTextCase(StyleParam.FontTextCase.Upper) |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4],"y":[1,1,1,1],"text":["MiXeD original","two words","Make Upper","Make Lower"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic","weight":537,"variant":"small-caps","textcase":"upper","textcasesrc":"account:grid:textcase"}}];""" |> chartGeneratedContains chart)
    ]
