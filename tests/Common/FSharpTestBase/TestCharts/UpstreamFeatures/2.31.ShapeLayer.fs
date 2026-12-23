module PlotlyJS_2_31_ShapeLayer_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let rectangle () =
    Shape.init(ShapeType = StyleParam.ShapeType.Rectangle, X0 = 0.5, X1 = 2.5, Y0 = 0.5, Y1 = 2.5,
               Xref = "x", Yref = "y", FillColor = Color.fromString "gold", Opacity = 0.4)

let newRectangle () = NewShape.init(FillColor = Color.fromString "orchid", Opacity = 0.35)

let drawing shape newShape =
    Chart.Line([ 0; 3 ], [ 0; 3 ], UseDefaults = false)
    |> Chart.withShapes([ shape ])
    |> Chart.withLayoutStyle(DragMode = StyleParam.DragMode.DrawRect, NewShape = newShape)
    |> Chart.withXAxisStyle(MinMax = (0, 3), ShowGrid = true)
    |> Chart.withYAxisStyle(MinMax = (0, 3), ShowGrid = true)
    |> Chart.withSize(560., 400.)

let between () =
    drawing (rectangle().WithLayer(StyleParam.ShapeLayer.Between)) (newRectangle().WithLayer(StyleParam.ShapeLayer.Between))

let defaultLayers () = drawing (rectangle ()) (newRectangle ())

let legacyLayers () =
    drawing
        (rectangle () |> Shape.style(Layer = StyleParam.Layer.Below))
        (newRectangle () |> NewShape.style(Layer = StyleParam.Layer.Above))

let typedLayers () =
    drawing (rectangle().WithLayer(StyleParam.ShapeLayer.Below)) (newRectangle().WithLayer(StyleParam.ShapeLayer.Above))
