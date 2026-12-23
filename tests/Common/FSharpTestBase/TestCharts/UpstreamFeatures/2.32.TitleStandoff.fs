module PlotlyJS_2_32_TitleStandoff_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

// Reduced from #6970's four-side zz-axis_title_standoff0 fixture, holding data,
// margin, font and tick values constant while adding one line and changing standoff.
let titleStandoff flipped multiline standoff =
    let horizontal, vertical =
        if flipped then StyleParam.Side.Top, StyleParam.Side.Left
        else StyleParam.Side.Bottom, StyleParam.Side.Right
    let title = if multiline then "Measured<br>Measured" else "Measured"
    let axis side =
        LinearAxis.init(
            Side = side, Ticks = StyleParam.TickOptions.Outside,
            Title = Title.init(Text = title, Font = Font.init(Family = StyleParam.FontFamily.Arial, Size = 24.), Standoff = standoff),
            TickFont = Font.init(Family = StyleParam.FontFamily.Arial, Size = 12.),
            TickMode = StyleParam.TickMode.Array, TickVals = [ 200; 300; 400; 500 ])
    Chart.Point([ 100; 200; 300; 400; 500 ], [ 200; 300; 400; 500; 600 ], UseDefaults = false)
    |> Chart.withXAxis(axis horizontal)
    |> Chart.withYAxis(axis vertical)
    |> Chart.withMarginSize(Left = 115, Right = 115, Top = 115, Bottom = 115)
    |> Chart.withSize(600., 480.)
