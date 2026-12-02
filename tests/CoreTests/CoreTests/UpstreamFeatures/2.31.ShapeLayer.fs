module CoreTests.UpstreamFeatures.PlotlyJS_2_31_ShapeLayer

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open Plotly.NET.LayoutObjects
open PlotlyJS_2_31_ShapeLayer_TestCharts

let private layout chart = JObject.Parse(GenericChart.toFigureJson chart).["layout"]

[<Tests>]
let tests =
    testList "Plotly.js 2.31 shape layering" [
        testCase "shape and newshape both serialize between without losing their styles" (fun () ->
            let before = layout (drawing (rectangle ()) (newRectangle ()))
            let after = layout (between ())
            for previous, styled in [ before.["shapes"].[0], after.["shapes"].[0]; before.["newshape"], after.["newshape"] ] do
                Expect.isNull previous.["layer"] "Omission adds no layer"
                Expect.equal (string styled.["layer"]) "between" "The shape-specific wire value"
                let withoutLayer = styled.DeepClone() :?> JObject
                withoutLayer.Remove("layer") |> ignore
                Expect.isTrue (JToken.DeepEquals(previous, withoutLayer)) "Preserve all coordinates and styles"
            Expect.equal (string after.["dragmode"]) "drawrect" "Keep the drawing mode")
        testCase "typed above and below match the existing shared layer values on shapes only" (fun () ->
            let before =
                drawing (rectangle () |> Shape.style(Layer = StyleParam.Layer.Below)) (newRectangle () |> NewShape.style(Layer = StyleParam.Layer.Above))
            let after = drawing (rectangle().WithLayer(StyleParam.ShapeLayer.Below)) (newRectangle().WithLayer(StyleParam.ShapeLayer.Above))
            Expect.isTrue (JToken.DeepEquals(layout before, layout after)) "The previous wire format is unchanged")
    ]
