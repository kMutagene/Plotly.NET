module PlotlyJS_2_34_TickLabelPosition_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

// Degenerate-free equivalent of the fixed-range axes in the tagged
// zzz_ticklabelshift_ticklabelstandoff.json mock, with labeled real tick marks.
let chart onY side inside reversed configure =
    let lo,hi = if reversed then 10,0 else 0,10
    let position = if inside then StyleParam.TickLabelPosition.Inside else StyleParam.TickLabelPosition.Outside
    let axis =
        LinearAxis.init(AxisType = StyleParam.AxisType.Linear, Side = side, ShowLine = true,
            Range = StyleParam.Range.MinMax(lo,hi), TickMode = StyleParam.TickMode.Linear, Tick0 = 0,
            DTick = 5, TickLabelPosition = position, TickAngle = 0, Ticks = StyleParam.TickOptions.Outside,
            TickLen = 7, Title = Title.init(Text = "Fixed title standoff", Standoff = 24))
        |> configure
    Chart.Line([1; 5; 9], [1; 5; 9], UseDefaults = false)
    |> (if onY then Chart.withYAxis axis else Chart.withXAxis axis)
    |> Chart.withSize(620., 440.)

let withStandoff onY side inside pixels =
    chart onY side inside false (fun axis -> axis.WithTickLabelStandoff(pixels))

let withShift onY reversed shift standoff =
    let side = if onY then StyleParam.Side.Left else StyleParam.Side.Bottom
    chart onY side false reversed (fun axis -> axis.WithTickLabelShift(shift).WithTickLabelStandoff(standoff))
