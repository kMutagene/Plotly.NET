module PlotlyJS_2_29_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects
open Plotly.NET.TraceObjects

let angles = [ 30.5; 0.; -45.25 ]

let column () = Chart.Column([ 2; 3 ], [ "A"; "B" ], UseDefaults = false)

let roundedColumn () =
    Chart.Column(
        [ 2; 3 ], [ "A"; "B" ],
        Marker = Marker.init(CornerRadius = 1, BarCornerRadius = StyleParam.BarCornerRadius.Percent 12.5),
        UseDefaults = false
    )
    |> Chart.withLayoutStyle(BarCornerRadius = StyleParam.BarCornerRadius.Pixels 6)

let roundedHistogram () =
    Chart.Histogram(
        X = [ 1; 2; 2; 3 ],
        Marker = (Marker.init() |> Marker.style(BarCornerRadius = StyleParam.BarCornerRadius.Pixels 4)),
        UseDefaults = false
    )
    |> Chart.withLayout(Layout.init(BarCornerRadius = StyleParam.BarCornerRadius.Percent 25.))

let cartesianAngles () =
    column ()
    |> Chart.withXAxis(LinearAxis.initCategorical(StyleParam.CategoryOrder.Trace, AutoTickAngles = angles))
    |> Chart.withYAxis(LinearAxis.init() |> LinearAxis.style(AutoTickAngles = angles))

let cartesianAnglesStyles () =
    column ()
    |> Chart.withXAxisStyle(AutoTickAngles = angles)
    |> Chart.withYAxisStyle(AutoTickAngles = angles)

let polarAngles () =
    Chart.PointPolar(r = [ 1; 2 ], theta = [ 0; 90 ], UseDefaults = false)
    |> Chart.withRadialAxis(RadialAxis.init(AutoTickAngles = angles))
    |> Chart.withAngularAxis(AngularAxis.init())

let polarAnglesStyle () =
    Chart.PointPolar(r = [ 1; 2 ], theta = [ 0; 90 ], UseDefaults = false)
    |> Chart.withPolarStyle(RadialAxis = (RadialAxis.init() |> RadialAxis.style(AutoTickAngles = angles)))
