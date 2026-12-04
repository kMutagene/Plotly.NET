module PlotlyJS_2_31_ZOrder_TestCharts

open Plotly.NET

// The #6962 image fixture: move only the line behind the default bar and scatter layers.
let stacking () =
    let x = [ 1; 2; 3; 4; 5 ]
    Chart.combine [
        Chart.Point(x, [ 2; 1; 6; 4; 4 ], Name = "scatter", UseDefaults = false)
        Chart.Column([ 1; 6; 3; 6; 1 ], x, Name = "bar", UseDefaults = false)
        Chart.Line(x, [ 2; 3; 4; 3; 2 ], Name = "line", UseDefaults = false)
        |> Chart.withZOrder(-1)
    ]
    |> Chart.withSize(350., 350.)

let mixed () =
    Chart.combine [
        Chart.Point([ 1; 2 ], [ 2; 3 ], UseDefaults = false) |> Chart.withAxisAnchor(X = 2, Y = 2)
        Chart.Point([ 1; 2 ], [ 3; 4 ], UseWebGL = true, UseDefaults = false)
        Chart.Point3D([ 1; 2 ], [ 2; 3 ], [ 3; 4 ], UseDefaults = false)
    ]

let mixedWithZOrder () = mixed () |> Chart.withZOrder 3
