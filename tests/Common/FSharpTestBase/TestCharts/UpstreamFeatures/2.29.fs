module PlotlyJS_2_29_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects
open Plotly.NET.TraceObjects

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
