module PlotlyJS_2_30_LegendIndentation_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let legends () =
    let first = Chart.Line([ 0; 1 ], [ 0; 2 ], Name = "Primary", ShowLegend = true, UseDefaults = false)
    let second =
        Chart.Line([ 0; 1 ], [ 2; 0 ], Name = "Secondary", ShowLegend = true, UseDefaults = false)
        |> Chart.withLegendAnchor 2

    Chart.combine [ first; second ]
    |> Chart.withLegend(Legend.init(X = 0.1, BorderWidth = 1.))
    |> Chart.withLegendStyle(Id = 2, X = 0.65, BorderWidth = 2.)

let indentedLegends () =
    legends ()
    |> Chart.withLegendIndentation(12.5)
    |> Chart.withLegendIndentation(-15., Id = 2)

let unindentedDefaultLegend () =
    legends () |> Chart.withLegendIndentation(0., ?Id = None)

let styledLegend () =
    let legend = Legend.init(X = 0.5) |> Legend.setIndentation(2.75) |> Legend.style(Y = 1.)
    Chart.Point([ 0; 1 ], [ 2; 3 ], UseDefaults = false) |> Chart.withLegend legend

let reusedIndentation () =
    let indent = Chart.withLegendIndentation 7.
    let chart () = Chart.Point([ 0; 1 ], [ 2; 3 ], UseDefaults = false) |> indent
    let first = chart ()
    let second = chart () |> Chart.withLegendStyle(BorderWidth = 4.)
    first, second, chart ()
