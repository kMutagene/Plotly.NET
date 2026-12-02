module PlotlyJS_2_34_TickLabelIndex_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

// Same calendar boundaries and offsets as zzz_ticklabelindex.json; the
// single visible trace makes the tick-label and tick-mark controls independent.
let calendar reversed (labelStep: int) format hasMinor configure =
    let dateA, dateB = "2019-10-01", "2023-04-01"
    let a,b = if reversed then dateB,dateA else dateA,dateB
    let minor =
        if hasMinor then Some(Minor.init(DTick = "M1", Ticks = StyleParam.TickOptions.Outside, TickLen = 5))
        else None
    let axis = LinearAxis.init(AxisType = StyleParam.AxisType.Date, DTick = "M12", Tick0 = "2020-01-01",
                               TickMode = StyleParam.TickMode.Linear, TickFormat = format, TickLabelMode = StyleParam.TickLabelMode.Period,
                               TickLabelStep = labelStep, TickLen = 11, Ticks = StyleParam.TickOptions.Outside,
                               Range = StyleParam.Range.MinMax(a,b), ?Minor = minor)
    Chart.Line(["2020-01-01";"2021-01-01";"2022-01-01";"2023-01-01"], [3;5;4;8], UseDefaults = false)
    |> Chart.withXAxis (configure axis)
    |> Chart.withSize(840.,360.)

let numeric configure =
    let minor = Minor.init(DTick = 2, Ticks = StyleParam.TickOptions.Outside, TickLen = 5)
    let axis = LinearAxis.init(AxisType = StyleParam.AxisType.Linear, DTick = 10, Tick0 = 0, TickMode = StyleParam.TickMode.Linear,
                               TickLen = 11, Ticks = StyleParam.TickOptions.Outside, Range = StyleParam.Range.MinMax(0,31), Minor = minor)
    Chart.Point([0;10;20;30],[2;5;1;6],UseDefaults = false)
    |> Chart.withXAxis (configure axis)
    |> Chart.withSize(650.,360.)

let arrayOffsets () = calendar true 1 "%b %Y" true (fun a -> a.WithTickLabelIndices([-1;0;6]))
let scalarOffset () = calendar false 1 "%b %Y" true (fun a -> a.WithTickLabelIndex(-1))
