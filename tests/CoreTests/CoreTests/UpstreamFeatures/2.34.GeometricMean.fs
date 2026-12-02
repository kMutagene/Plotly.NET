module CoreTests.UpstreamFeatures.PlotlyJS_2_34_GeometricMean

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open Plotly.NET.LayoutObjects
open PlotlyJS_2_34_GeometricMean_TestCharts

let private layout chart = JObject.Parse(GenericChart.toFigureJson chart).["layout"]

[<Tests>]
let tests =
    testList "2.34.0 geometric category order (#6223)" [
        testCase "Serializes the exact tokens at all seven category-order axis slots" (fun () ->
            let a = "geometric mean ascending"
            let d = "geometric mean descending"
            let x = layout (geometric false StyleParam.GeometricMeanOrder.Ascending)
            let y = layout (geometric true StyleParam.GeometricMeanOrder.Descending)
            Expect.equal (string x.["xaxis"].["categoryorder"]) a "xaxis"
            Expect.equal (string y.["yaxis"].["categoryorder"]) d "yaxis"
            let scene = (layout (scenes ())).["scene"]
            for k in ["xaxis";"yaxis";"zaxis"] do Expect.equal (string scene.[k].["categoryorder"]) a k
            let p = polars () |> Array.map layout
            Expect.equal (string p[0].["polar"].["angularaxis"].["categoryorder"]) a "polar angularaxis"
            Expect.equal (string p[1].["polar"].["radialaxis"].["categoryorder"]) d "polar radialaxis")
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
