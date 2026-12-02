(**
---
title: 3D Cone plots
category: 3D Charts
categoryindex: 4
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
# 3D Cone plots

[![Binder]({{root}}img/badge-binder.svg)](https://mybinder.org/v2/gh/plotly/plotly.net/gh-pages?urlpath=/tree/home/jovyan/{{fsdocs-source-basename}}.ipynb)&emsp;
[![Notebook]({{root}}img/badge-notebook.svg)]({{root}}{{fsdocs-source-basename}}.ipynb)

*Summary:* This example shows how to create 3D-Cone charts in F#.

*)

open System
open Plotly.NET


let cone =
    Chart.Cone(x = [ 1; 1; 1 ], y = [ 1; 2; 3 ], z = [ 1; 1; 1 ], u = [ 1; 2; 3 ], v = [ 1; 1; 2 ], w = [ 4; 4; 1 ])

(*** condition: ipynb ***)
#if IPYNB
cone
#endif // IPYNB

(***hide***)
cone |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
## Cone lengths in vector units

`Chart.withConeRawSizeMode()` (C#: `.WithConeRawSizeMode()`) displays cone lengths in the original vector units instead of
normalizing the vector field. The two vectors below have lengths 1 and 2, and their tails sit at the same x coordinate.
Plotly.js uses a size reference of 1 when none is supplied. An explicit `SizeRef = 0.5` halves both cone lengths without
modifying the vector data. This styling applies only to cones, not to other traces in the scene.
*)

open Plotly.NET.LayoutObjects

let vectorCones name =
    let red = Color.fromString "red"
    let camera =
        Camera.init(
            Eye = CameraEye.init(X = 0., Y = 0., Z = 2.),
            Up = CameraUp.init(X = 0., Y = 1., Z = 0.),
            Projection = CameraProjection.init(ProjectionType = StyleParam.CameraProjectionType.Orthographic)
        )
    Chart.Cone(
        x = [ 0.; 0. ], y = [ -1.; 1. ], z = [ 0.; 0. ], u = [ 1.; 2. ], v = [ 0.; 0. ], w = [ 0.; 0. ],
        Name = name, ConeAnchor = StyleParam.ConeAnchor.Tail, ShowScale = false,
        ColorScale = StyleParam.Colorscale.Custom [ 0., red; 1., red ], UseDefaults = false
    )
    |> Chart.withScene(
        Scene.init(
            Camera = camera,
            XAxis = LinearAxis.init(Range = StyleParam.Range.MinMax(-3., 3.)),
            YAxis = LinearAxis.init(Range = StyleParam.Range.MinMax(-3., 3.)),
            ZAxis = LinearAxis.init(Range = StyleParam.Range.MinMax(-3., 3.))
        )
    )
    |> Chart.withSize(480., 420.)

let rawCones = vectorCones "Vector sizing: raw" |> Chart.withConeRawSizeMode()
let halfCones = vectorCones "Vector sizing: half" |> Chart.withConeRawSizeMode(SizeRef = 0.5)

(*** condition: ipynb ***)
#if IPYNB
rawCones
halfCones
#endif // IPYNB

(*** hide ***)
rawCones |> GenericChart.toChartHTML
(*** include-it-raw ***)

(*** hide ***)
halfCones |> GenericChart.toChartHTML
(*** include-it-raw ***)
