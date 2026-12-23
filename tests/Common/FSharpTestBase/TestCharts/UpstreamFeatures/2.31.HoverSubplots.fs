module PlotlyJS_2_31_HoverSubplots_TestCharts

open Plotly.NET
open Plotly.NET.TraceObjects

// The #6963 x-hover case: three stacks share x; an adjacent trace uses x2.
let stacked () =
    let points name ys = Chart.Point([ 0; 1; 2 ], ys, Name = name, UseDefaults = false)
    Chart.combine [
        points "top" [ 1; 2; 3 ]
        points "middle" [ 10; 20; 30 ] |> Chart.withAxisAnchor(Y = 2)
        points "bottom" [ 100; 200; 300 ] |> Chart.withAxisAnchor(Y = 3)
        points "right" [ 10; 20; 30 ] |> Chart.withAxisAnchor(X = 2, Y = 2)
    ]
    |> Chart.withLayoutGridStyle(Rows = 3, Columns = 2, Pattern = StyleParam.LayoutGridPattern.Coupled)
    |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.X)
    |> Chart.withSize(600., 550.)

let axis () = stacked () |> Chart.withHoverSubplots(StyleParam.HoverSubplots.Axis)

let withLayoutHoverSubplots value = stacked () |> GenericChart.mapLayout (Layout.setHoverSubplots value)

// The #6965 duplicate probe leaves coincident points on distinct matrix cells intact.
let splom () =
    let dims = [
        Dimension.initSplom(Values = [ 1.; 1.; 1.; 1. ])
        Dimension.initSplom(Values = [ 1.; 2.; 3.; 4. ])
        Dimension.initSplom(Values = [ 1.; 2.; 3.; 4. ])
        Dimension.initSplom(Values = [ 1.; System.Double.NaN; 3.; 4. ])
    ]
    Chart.Splom(dims, UseDefaults = false)
    |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.X)
    |> Chart.withHoverSubplots(StyleParam.HoverSubplots.Axis)
    |> Chart.withSize(600., 600.)
