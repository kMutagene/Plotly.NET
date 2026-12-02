module PlotlyJS_2_34_HoverToggle_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let chart buttons =
    let point = Chart.Point([0;1;2], [1;3;1], Name = "Mouse target", UseDefaults = false)
    let modebar = buttons |> Option.map(fun names -> ModeBar.init(Add = names))
    point
    |> Chart.withSize(600.,400.)
    |> Chart.withLayout (Layout.init(HoverMode = StyleParam.HoverMode.Closest, ?ModeBar = modebar))
    |> Chart.withConfig (Config.init(DisplayModeBar = true))
