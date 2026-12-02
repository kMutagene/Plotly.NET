(**
---
title: 3D surface plots
category: 3D Charts
categoryindex: 4
index: 2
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
# 3D surface plots

[![Binder]({{root}}img/badge-binder.svg)](https://mybinder.org/v2/gh/plotly/plotly.net/gh-pages?urlpath=/tree/home/jovyan/{{fsdocs-source-basename}}.ipynb)&emsp;
[![Notebook]({{root}}img/badge-notebook.svg)]({{root}}{{fsdocs-source-basename}}.ipynb)

*Summary:* This example shows how to create 3D surface plots in F#.

Let's first create some data for the purpose of creating example charts:
*)
open System
open Plotly.NET

//---------------------- Generate linearly spaced vector ----------------------
let linspace (min, max, n) =
    if n <= 2 then
        failwithf "n needs to be larger then 2"

    let bw = float (max - min) / (float n - 1.)
    Array.init n (fun i -> min + (bw * float i))

//---------------------- Create example data ----------------------
let size = 100
let x = linspace (-2. * Math.PI, 2. * Math.PI, size)
let y = linspace (-2. * Math.PI, 2. * Math.PI, size)

let f x y = -(5. * x / (x ** 2. + y ** 2. + 1.))

let z = Array.init size (fun i -> Array.init size (fun j -> f x.[j] y.[i]))

let surface = Chart.Surface(zData = z)

(*** condition: ipynb ***)
#if IPYNB
surface
#endif // IPYNB

(***hide***)
surface |> GenericChart.toChartHTML
(*** include-it-raw ***)

// Create simple example data were x y and z is given (z is a xy-Matrix)
let x' = [ 0.; 2.5 ]
let y' = [ 0.; 2.5 ]

let z' =
    [ [ 1.; 1. ] // row wise (length x)
      [ 1.; 2. ] ] // column (length y)

open Plotly.NET.TraceObjects

let surface2 =
    Chart.Surface(zData = z', X = x', Y = y', Opacity = 0.5, Contours = Contours.initXyz (Show = true))

(*** condition: ipynb ***)
#if IPYNB
surface2
#endif // IPYNB

(***hide***)
surface2 |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## A surface over a short time range

With one hour between two February 2024 timestamps, the span is small compared with the absolute dates. This is the shape and camera of the [upstream fixture](https://github.com/plotly/plotly.js/blob/v2.33.0/test/image/mocks/zz-gl3d_surface_small_timerange.json). Plotly.js 2.33.0 preserves local surface coordinates when drawing it. The trace data is unchanged.
*)

open Plotly.NET.LayoutObjects

let smallTimeSurface () =
    let camera = Camera.init(
        Center = CameraCenter.init(X = 0.11, Y = 0.19, Z = -0.3),
        Eye = CameraEye.init(X = 1.44, Y = 1.53, Z = 1.02))
    Chart.Surface(
        [ [ 1001; 1002 ]; [ 1002; 1001 ] ],
        X = [ 0.1; 0.2 ], Y = [ "2024-02-03T10:00:00"; "2024-02-03T11:00:00" ], UseDefaults = false)
    |> Chart.withScene(Scene.init(Camera = camera, AspectRatio = AspectRatio.init(X = 1., Y = 2., Z = 0.5),
                                  YAxis = LinearAxis.init(AxisType = StyleParam.AxisType.Date)))
    |> Chart.withTitle("Surface plot with time axis with small timerange")
    |> Chart.withSize(600, 400)

(*** hide ***)
(smallTimeSurface ()) |> GenericChart.toChartHTML
(*** include-it-raw ***)
