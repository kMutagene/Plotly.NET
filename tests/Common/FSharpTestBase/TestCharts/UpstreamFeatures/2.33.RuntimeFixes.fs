module PlotlyJS_2_33_RuntimeFixes_TestCharts

open Plotly.NET

let unicodeLabels () =
    let labels = [ "µ mean"; "σ scale"; "São Paulo"; "東京" ]
    Chart.Scatter([ 1; 2; 3; 4 ], [ 1; 2; 3; 4 ], StyleParam.Mode.Text, MultiText = labels, UseDefaults = false)
    |> Chart.withSize(540, 360)

let pointerPoints () =
    Chart.Point([ 1; 5 ], [ 2; 2 ], UseDefaults = false)
    |> Chart.withMarkerStyle(Size = 18)
    |> Chart.withSize(480, 300)
    |> Chart.withXAxisStyle(MinMax = (0., 6.))
    |> Chart.withYAxisStyle(MinMax = (0., 4.))
