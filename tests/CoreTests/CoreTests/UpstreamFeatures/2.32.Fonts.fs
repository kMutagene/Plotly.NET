module CoreTests.UpstreamFeatures.PlotlyJS_2_32_Fonts

open Expecto
open Plotly.NET
open TestUtils.HtmlCodegen
open PlotlyJS_2_32_Fonts_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.32 fonts" [
        // Full statements from generate-chart-markup.fsx cover both HTML renderers.
        testCase "Weight reaches a scalar title and ordered scatter labels" (fun () ->
            let chart = weight ()
            """var layout = {"title":{"text":"Bold title","font":{"family":"Arial","size":20.0,"color":"purple","weight":"bold"}},"width":560,"height":320};"""
            |> chartGeneratedContains chart
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["Normal weight","Bold weight"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":["normal","bold"]}}];"""
            |> chartGeneratedContains chart)
        testCase "Weight is omitted unless set and replaces the same property" (fun () ->
            let font = baseFont ()
            let chart () = labels [ "first"; "second" ] font
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple"}}];"""
            |> chartGeneratedContains (chart ())
            Expect.isTrue (obj.ReferenceEquals(font, font.WithWeight StyleParam.FontWeight.Bold)) "Same Font instance"
            font.WithWeights [ StyleParam.FontWeight.Bold; StyleParam.FontWeight.Normal ] |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":["bold","normal"]}}];"""
            |> chartGeneratedContains (chart ())
            font.WithWeight(StyleParam.FontWeight.Normal).WithWeightSource("account:grid:weights") |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["first","second"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"normal","weightsrc":"account:grid:weights"}}];"""
            |> chartGeneratedContains (chart ()))
        testCase "Style reaches a scalar title and ordered scatter labels" (fun () ->
            let chart = style ()
            """var layout = {"title":{"text":"Italic title","font":{"family":"Arial","size":20.0,"color":"purple","style":"italic"}},"width":560,"height":320};"""
            |> chartGeneratedContains chart
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["Normal style","Italic style"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"normal","style":["normal","italic"]}}];"""
            |> chartGeneratedContains chart)
        testCase "Style replaces its value and does not affect other settings" (fun () ->
            let font = baseFont().WithWeight StyleParam.FontWeight.Bold
            let chart () = labels [ "one"; "two" ] font
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"bold"}}];"""
            |> chartGeneratedContains (chart ())
            Expect.isTrue (obj.ReferenceEquals(font, font.WithStyle StyleParam.FontStyle.Italic)) "Same Font instance"
            font.WithStyles [ StyleParam.FontStyle.Italic; StyleParam.FontStyle.Normal ] |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"bold","style":["italic","normal"]}}];"""
            |> chartGeneratedContains (chart ())
            font.WithStyle(StyleParam.FontStyle.Normal).WithStyleSource("account:grid:styles") |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"bold","style":"normal","stylesrc":"account:grid:styles"}}];"""
            |> chartGeneratedContains (chart ()))
        testCase "Variant reaches a scalar title and ordered scatter labels" (fun () ->
            let chart = variant ()
            """var layout = {"title":{"text":"small caps title","font":{"family":"Arial","size":20.0,"color":"purple","variant":"small-caps"}},"width":860,"height":320};"""
            |> chartGeneratedContains chart
            """var data = [{"type":"scatter","mode":"text","x":[1,2,3,4,5,6],"y":[1,1,1,1,1,1],"text":["normal glyphs","small caps","all small caps","all petite caps","petite caps","unicase"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"normal","variant":["normal","small-caps","all-small-caps","all-petite-caps","petite-caps","unicase"]}}];"""
            |> chartGeneratedContains chart

            """var data = [{"type":"scattergl","mode":"text","x":[1,2],"y":[1,2],"text":["plain","small caps"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","variant":["normal","small-caps"]}}];"""
            |> chartGeneratedContains (restrictedGlVariant ())
            """var data = [{"type":"scattermapbox","mode":"text","lat":[52.0,53.0],"lon":[-1.0,0.0],"cluster":{},"text":["west","east"],"marker":{},"line":{},"textfont":{"size":20.0,"style":"italic","weight":"bold"}}];"""
            |> chartGeneratedContains (scalarMapboxFont ()))
        testCase "Variant replaces its value and does not affect other settings" (fun () ->
            let font = baseFont().WithWeight StyleParam.FontWeight.Bold
            let chart () = labels [ "one"; "two" ] font
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"bold"}}];"""
            |> chartGeneratedContains (chart ())
            Expect.isTrue (obj.ReferenceEquals(font, font.WithVariant StyleParam.FontVariant.SmallCaps)) "Same Font instance"
            font.WithVariants [ StyleParam.FontVariant.SmallCaps; StyleParam.FontVariant.Normal ] |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"bold","variant":["small-caps","normal"]}}];"""
            |> chartGeneratedContains (chart ())
            font.WithVariant(StyleParam.FontVariant.Normal).WithVariantSource("account:grid:variants") |> ignore
            """var data = [{"type":"scatter","mode":"text","x":[1,2],"y":[1,1],"text":["one","two"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","weight":"bold","variant":"normal","variantsrc":"account:grid:variants"}}];"""
            |> chartGeneratedContains (chart ()))
        testCase "Scatter3d families preserve data order and replace the old scalar" (fun () ->
            let font = baseFont().WithStyle StyleParam.FontStyle.Italic
            let chart () = spatialLabels font
            """var data = [{"type":"scatter3d","mode":"text","x":[1,2],"y":[1,2],"z":[1,2],"text":["Arial label","Monospace label"],"marker":{},"line":{},"textfont":{"family":"Arial","size":20.0,"color":"purple","style":"italic"}}];"""
            |> chartGeneratedContains (chart ())
            Expect.isTrue (obj.ReferenceEquals(font, font.WithFamilies [ StyleParam.FontFamily.Courier_New; StyleParam.FontFamily.Arial ])) "Same Font instance"
            """var data = [{"type":"scatter3d","mode":"text","x":[1,2],"y":[1,2],"z":[1,2],"text":["Arial label","Monospace label"],"marker":{},"line":{},"textfont":{"family":["Courier New","Arial"],"size":20.0,"color":"purple","style":"italic"}}];"""
            |> chartGeneratedContains (chart ())
            font.WithFamilySource("account:grid:family") |> Font.style(Family = StyleParam.FontFamily.Custom "serif") |> ignore
            """var data = [{"type":"scatter3d","mode":"text","x":[1,2],"y":[1,2],"z":[1,2],"text":["Arial label","Monospace label"],"marker":{},"line":{},"textfont":{"family":"serif","size":20.0,"color":"purple","style":"italic","familysrc":"account:grid:family"}}];"""
            |> chartGeneratedContains (chart ())
            """var data = [{"type":"scatter3d","mode":"text","x":[1,2],"y":[1,2],"z":[1,2],"text":["Arial label","Monospace label"],"marker":{},"line":{},"textfont":{"family":["Arial","monospace"],"size":20.0,"color":"purple"}}];"""
            |> chartGeneratedContains (families ()))
    ]
