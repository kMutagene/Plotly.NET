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

let overflowingLegend () =
    [ 1 .. 22 ]
    |> List.map (fun i -> Chart.Point([ 0; 1 ], [ i; i + 1 ], Name = $"Series {i:D2}", ShowLegend = true, UseDefaults = false))
    |> Chart.combine
    |> Chart.withSize(620, 330)
    |> Chart.withLegendStyle(X = 0.68, Y = 1., XAnchor = StyleParam.XAnchorPosition.Left, YAnchor = StyleParam.YAnchorPosition.Top)
    |> Chart.withConfig (Config.init(Edits = Plotly.NET.ConfigObjects.Edits.init(LegendPosition = true)))
