module PlotlyJS_2_32_TickAngles_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let longLabels = [ "A very long title"; "short"; "Another very long title" ]

// Reproduces the overlapping and relayout cases in plotly.js #6967's axes_test.js.
let boundaryAngles () =
    Chart.Scatter(longLabels, [ 1; 4; 2 ], StyleParam.Mode.Markers, UseDefaults = false)
    |> Chart.withXAxis(LinearAxis.initCategorical(
        StyleParam.CategoryOrder.Trace, Domain = StyleParam.Range.ofMinMax(0.22, 0.78),
        TicksOn = StyleParam.CategoryTickAnchor.Boundaries, Ticks = StyleParam.TickOptions.Outside,
        AutoTickAngles = [ 0.; 30.; 90. ]))
    |> Chart.withSize(500., 500.)

// A separate multicategory route: tickson remains labels, so only the dividers trigger the fix.
let dividerAngles () =
    Chart.Scatter(MultiX = [ [ "North"; "North"; "South" ]; longLabels ], Y = [ 1; 4; 2 ],
        Mode = StyleParam.Mode.Markers, UseDefaults = false)
    |> Chart.withXAxis(LinearAxis.init(
        AxisType = StyleParam.AxisType.MultiCategory, Domain = StyleParam.Range.ofMinMax(0.22, 0.78),
        ShowDividers = true, TicksOn = StyleParam.CategoryTickAnchor.Labels, Ticks = StyleParam.TickOptions.Outside,
        AutoTickAngles = [ 0.; 30.; 90. ]))
    |> Chart.withSize(500., 500.)
