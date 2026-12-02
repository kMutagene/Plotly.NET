(**
---
title: Shapes
category: Chart Layout
categoryindex: 2
index: 4
---
*)

(*** hide ***)

(*** condition: prepare ***)
#r "nuget: Newtonsoft.JSON, 13.0.3"
#r "nuget: DynamicObj, 8.0.0"
#r "nuget: Giraffe.ViewEngine, 1.4.0"
#r "../../src/Plotly.NET/bin/Release/netstandard2.0/Plotly.NET.dll"

Plotly.NET.Defaults.DefaultDisplayOptions <-
    Plotly.NET.DisplayOptions.init (PlotlyJSReference = Plotly.NET.PlotlyJSReference.NoReference)

(*** condition: ipynb ***)
#if IPYNB
#r "nuget: Plotly.NET, {{fsdocs-package-version}}"
#r "nuget: Plotly.NET.Interactive, {{fsdocs-package-version}}"
#endif // IPYNB

(** 
# Shapes

[![Binder]({{root}}img/badge-binder.svg)](https://mybinder.org/v2/gh/plotly/plotly.net/gh-pages?urlpath=/tree/home/jovyan/{{fsdocs-source-basename}}.ipynb)&emsp;
[![Notebook]({{root}}img/badge-notebook.svg)]({{root}}{{fsdocs-source-basename}}.ipynb)

*Summary:* This example shows how to create Shapes and add them to the Charts in F#.

Let's first create some data for the purpose of creating example charts:

*)

open Plotly.NET

let x = [ 1.; 2.; 3.; 4.; 5.; 6.; 7.; 8.; 9.; 10. ]
let y' = [ 2.; 1.5; 5.; 1.5; 3.; 2.5; 2.5; 1.5; 3.5; 1. ]

(**
Use the `Shape.init` function to generate a shape, and either the `Chart.withShape` or the `Chart.withShapes` function to add
multiple shapes at once.

**Attention**: Adding a shape after you added a previous one currently removes the old one. This is a bug and will be fixed
*)

open Plotly.NET.LayoutObjects

let s1 =
    Shape.init (
        ShapeType = StyleParam.ShapeType.Rectangle,
        X0 = 2.,
        X1 = 4.,
        Y0 = 3.,
        Y1 = 4.,
        Opacity = 0.3,
        FillColor = Color.fromHex "#d3d3d3"
    )

let s2 =
    Shape.init (
        ShapeType = StyleParam.ShapeType.Rectangle,
        X0 = 5.,
        X1 = 7.,
        Y0 = 3.,
        Y1 = 4.,
        Opacity = 0.3,
        FillColor = Color.fromHex "#d3d3d3"
    )

let shapes = Chart.Line(x, y', Name = "line") |> Chart.withShapes ([ s1; s2 ])
//|> Chart.withShape(Options.Shape(StyleOption.ShapeType.Rectangle,2.,4.,3.,4.,Opacity=0.3,Fillcolor="#d3d3d3"))

(*** condition: ipynb ***)
#if IPYNB
shapes
#endif // IPYNB

(***hide***)
shapes |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Draw shapes between the grid and the traces

`ShapeLayer.Between` puts a shape above gridlines but behind the traces. `Shape.WithLayer` styles an existing shape;
`NewShape.WithLayer` sets the layer for shapes the viewer draws. Both methods work from F# and C#.
Drag a rectangle in the chart below to try the same layer with an interactive shape.
*)

let shadedRegion =
    Shape.init(
        ShapeType = StyleParam.ShapeType.Rectangle, X0 = 0.5, X1 = 2.5, Y0 = 0.5, Y1 = 2.5,
        Xref = "x", Yref = "y", FillColor = Color.fromString "gold", Opacity = 0.4
    ).WithLayer(StyleParam.ShapeLayer.Between)

let drawingDefaults =
    NewShape.init(FillColor = Color.fromString "orchid", Opacity = 0.35)
        .WithLayer(StyleParam.ShapeLayer.Between)

let shapeBetween =
    Chart.Line([ 0; 3 ], [ 0; 3 ], Name = "shape layer control", UseDefaults = false)
    |> Chart.withShapes([ shadedRegion ])
    |> Chart.withLayoutStyle(DragMode = StyleParam.DragMode.DrawRect, NewShape = drawingDefaults)
    |> Chart.withXAxisStyle(MinMax = (0, 3), ShowGrid = true)
    |> Chart.withYAxisStyle(MinMax = (0, 3), ShowGrid = true)
    |> Chart.withSize(560., 400.)

(*** condition: ipynb ***)
#if IPYNB
shapeBetween
#endif // IPYNB

(*** hide ***)
shapeBetween |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Align a shape with category edges

On a category or multicategory axis, shape bounds refer to category centers. Shift a bound
by `-0.5` or `0.5` to place it on an edge. The four `WithX0Shift`, `WithX1Shift`, `WithY0Shift`
and `WithY1Shift` setters are independent. Values are fractions of one category interval,
not pixels, and must be finite and between −1 and 1. Plotly.js ignores them on numeric and
paper coordinates. Use `WithXMultiCategoryBounds` or `WithYMultiCategoryBounds` to specify
both bounds as two-level category names.
*)

let labeledBand =
    Shape.init(ShapeType = StyleParam.ShapeType.Rectangle, Xref = "paper", X0 = 0.05, X1 = 0.3,
        Label = ShapeLabel.init(Text = "Category A,D"))
        .WithYMultiCategoryBounds([ "A"; "D" ], [ "A"; "D" ])
        .WithY0Shift(-0.5).WithY1Shift(0.5)

let categoryEdges =
    let keys = [ [ "A"; "A"; "B"; "B" ]; [ "C"; "D"; "C"; "D" ] ] |> Seq.map Seq.ofList
    Chart.Bar([ 1; 2; 3; 4 ], MultiKeys = keys, UseDefaults = false)
    |> Chart.withShapes [ labeledBand ]

(*** condition: ipynb ***)
#if IPYNB
categoryEdges
#endif // IPYNB

(*** hide ***)
categoryEdges |> GenericChart.toChartHTML
(*** include-it-raw ***)
