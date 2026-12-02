module PlotlyJS_2_33_RuntimeFixes_TestCharts

open Plotly.NET

let unicodeLabels () =
    let labels = [ "µ mean"; "σ scale"; "São Paulo"; "東京" ]
    Chart.Scatter([ 1; 2; 3; 4 ], [ 1; 2; 3; 4 ], StyleParam.Mode.Text, MultiText = labels, UseDefaults = false)
    |> Chart.withSize(540, 360)
