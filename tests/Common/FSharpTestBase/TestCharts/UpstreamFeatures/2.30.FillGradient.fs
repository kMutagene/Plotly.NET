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

let replacementGradient () =
    mixed ()
    |> Chart.withFillGradient(
        FillGradient.init(Type = StyleParam.GradientType.Vertical, ColorScale = StyleParam.Colorscale.Viridis)
    )

let private scatterWithMarkerGradient () =
    let markerGradient = Gradient()
    markerGradient |> Gradient.style(Type = StyleParam.GradientType.Radial)
    let marker = Marker.init(Gradient = markerGradient)
    Trace2D.initScatter (Trace2DStyle.Scatter(X = [ 1; 2 ], Y = [ 2; 3 ], Marker = marker))

let markerGradientOnly () = scatterWithMarkerGradient () |> GenericChart.ofTraceObject false

let explicitNone () =
    let gradient = FillGradient.init() |> FillGradient.style(Type = StyleParam.GradientType.None)
    scatterWithMarkerGradient () |> Trace2DStyle.SetFillGradient(gradient) |> GenericChart.ofTraceObject false
