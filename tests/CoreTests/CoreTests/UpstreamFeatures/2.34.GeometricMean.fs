module CoreTests.UpstreamFeatures.PlotlyJS_2_34_GeometricMean

open Expecto
open Plotly.NET
open TestUtils.HtmlCodegen
open Plotly.NET.LayoutObjects
open PlotlyJS_2_34_GeometricMean_TestCharts

[<Tests>]
let tests =
    testList "2.34.0 geometric category order (#6223)" [
        testCase "Serializes the exact tokens at all seven category-order axis slots" (fun () ->
            """var layout = {"xaxis":{"type":"category","categoryorder":"geometric mean ascending"},"width":580,"height":360};""" |> chartGeneratedContains (geometric false StyleParam.GeometricMeanOrder.Ascending)
            """var layout = {"yaxis":{"type":"category","categoryorder":"geometric mean descending"},"width":580,"height":360};""" |> chartGeneratedContains (geometric true StyleParam.GeometricMeanOrder.Descending)
            """var layout = {"scene":{"camera":{"projection":{"type":"perspective"}},"xaxis":{"categoryorder":"geometric mean ascending"},"yaxis":{"categoryorder":"geometric mean ascending"},"zaxis":{"categoryorder":"geometric mean ascending"}},"width":580,"height":360};""" |> chartGeneratedContains (scenes ())
            let polar = polars ()
            """var layout = {"width":580,"height":360,"polar":{"angularaxis":{"type":"category","categoryorder":"geometric mean ascending"}}};""" |> chartGeneratedContains polar[0]
            """var layout = {"width":580,"height":360,"polar":{"radialaxis":{"type":"category","categoryorder":"geometric mean descending"}}};""" |> chartGeneratedContains polar[1])
        testCase "The old option and new fluent setter share one key with no default" (fun () ->
            let axis = LinearAxis.init(Title = Title.init(Text = "Category"))
            Expect.isNone (axis.TryGetTypedPropertyValue<string>("categoryorder")) "No implicit change"
            let same = axis.WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Ascending)
            Expect.isTrue (obj.ReferenceEquals(axis,same)) "Same axis instance"
            axis |> LinearAxis.style(CategoryOrder = StyleParam.CategoryOrder.MeanDescending) |> ignore
            Expect.equal (axis.TryGetTypedPropertyValue<string>("categoryorder")) (Some "mean descending") "Legacy option can overwrite"
            same.WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Descending) |> ignore
            Expect.equal (axis.TryGetTypedPropertyValue<string>("categoryorder")) (Some "geometric mean descending") "New option can overwrite"
            Expect.equal (axis.TryGetTypedPropertyValue<Title>("title") |> Option.bind(fun t -> t.TryGetTypedPropertyValue<string>("text"))) (Some "Category") "Title is untouched")
    ]
