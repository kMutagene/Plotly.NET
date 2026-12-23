module CoreTests.UpstreamFeatures.PlotlyJS_2_34_ShapeShift

open System
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open TestUtils.HtmlCodegen
open Plotly.NET.LayoutObjects
open PlotlyJS_2_34_ShapeShift_TestCharts

let private shapes chart = JObject.Parse(GenericChart.toFigureJson chart).["layout"].["shapes"]

[<Tests>]
let tests =
    testList "2.34.0 shape vertex shifts (#7005)" [
        testCase "Signed shifts and named bounds use exact distinct keys" (fun () ->
            let legacy=(shapes (reversed false)).[0]
            Expect.equal (string legacy.["x0"]) "A" "Old scalar category"
            Expect.isNull legacy.["x0shift"] "Shift is opt-in"
            """var layout = {"xaxis":{"type":"category","autorange":"reversed"},"yaxis":{"range":[0,5]},"shapes":[{"label":{"texttemplate":"slope: %{slope:.1f}"},"type":"line","x0":"A","x1":"C","y0":4.5,"y1":3.0,"x0shift":0.5,"x1shift":-0.5},{"label":{"text":"paper and linear"},"type":"line","x0":0.05,"x1":0.25,"xref":"paper","y0":1.0,"y1":2.0,"x0shift":0.5,"x1shift":-0.5,"y0shift":-0.5,"y1shift":0.5}],"width":600,"height":470};""" |> chartGeneratedContains (reversed true)
            """var layout = {"shapes":[{"label":{"text":"around A,D"},"type":"rect","x0":0.05,"x1":0.25,"xref":"paper","y0":["A","D"],"y1":["A","D"],"y0shift":-0.5,"y1shift":0.5},{"label":{"text":"A,D to B,D"},"type":"line","x0":0.3,"x1":0.8,"xref":"paper","y0":["A","D"],"y1":["B","D"],"y0shift":-0.5,"y1shift":0.25}],"width":600,"height":430};""" |> chartGeneratedContains (nested true))
        testCase "All setters enforce finite [-1,1] before changing a value" (fun () ->
            let shape=Shape.init(Name = "keep")
            for setter,key in [ shape.WithX0Shift,"x0shift";shape.WithX1Shift,"x1shift";shape.WithY0Shift,"y0shift";shape.WithY1Shift,"y1shift" ] do
                Expect.isTrue (obj.ReferenceEquals(shape,setter 1.)) "Return the same shape"
                setter -1. |> ignore
                for invalid in [Double.NaN; Double.PositiveInfinity; Double.NegativeInfinity; -1.001; 1.001] do
                    Expect.throwsT<ArgumentException> (fun () -> setter invalid |> ignore) "Reject invalid shifts"
                    Expect.equal (shape.TryGetTypedPropertyValue<float>(key)) (Some -1.) "Keep the previous value"
            Expect.equal (shape.TryGetTypedPropertyValue<string>("name")) (Some "keep") "Preserve unrelated state")
        testCase "Both endpoints must be valid and are snapshotted before either write" (fun () ->
            let shape=Shape().WithLayer(StyleParam.ShapeLayer.Between)
            let setters: ((seq<string> * seq<string> -> Shape) * string) list =
                [ shape.WithXMultiCategoryBounds, "x"; shape.WithYMultiCategoryBounds, "y" ]
            for setter,prefix in setters do
                let first=[|"A";"D"|]
                let second=[|"B";"C"|]
                Expect.isTrue (obj.ReferenceEquals(shape,setter(first,second))) "Same shape"
                first[0]<-"changed"; second[1]<-"changed"
                Expect.throwsT<ArgumentException> (fun () -> setter(["new";"pair"],["missing-second"]) |> ignore) "Invalid second endpoint"
                Expect.throwsT<ArgumentException> (fun () -> setter(["A";null],["B";"D"]) |> ignore) "Reject null components"
                for i,want in [0,[|"A";"D"|]; 1,[|"B";"C"|]] do
                    Expect.equal (shape.TryGetTypedPropertyValue<string array>($"{prefix}{i}")) (Some want) "Snapshot and no partial write"
            Expect.equal (shape.TryGetTypedPropertyValue<string>("layer")) (Some "between") "Preserve existing layer")
    ]
