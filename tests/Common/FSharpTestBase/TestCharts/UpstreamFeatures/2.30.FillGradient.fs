module PlotlyJS_2_30_FillGradient_TestCharts

open Plotly.NET
open Plotly.NET.TraceObjects

let area () =
    Chart.Area([ 0.; 1.; 2. ], [ 1.; 3.; 2. ], FillColor = Color.fromString "red", UseDefaults = false)

let scale =
    StyleParam.Colorscale.Custom [ 0., Color.fromString "red"; 1., Color.fromString "blue" ]

let shadedArea () =
    area ()
    |> Chart.withFillGradient(
        FillGradient.init(Type = StyleParam.GradientType.Horizontal, ColorScale = scale, Start = 0.25, Stop = 1.75)
    )

let mixed () =
    Chart.combine [
        shadedArea ()
        Chart.Line([ 0.; 1.; 2. ], [ 2.; 1.; 3. ], Fill = StyleParam.Fill.ToZero_y, UseDefaults = false)
        Chart.Line([ 0.; 1.; 2. ], [ 3.; 2.; 1. ], UseWebGL = true, UseDefaults = false)
        Chart.Column([ 1; 2 ], [ "A"; "B" ], UseDefaults = false)
    ]
