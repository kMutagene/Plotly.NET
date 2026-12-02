module PlotlyJS_2_34_OverlayZOrder_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

// Four lines from plotly.js v2.34.0 zz-zorder-overlayed-subplots.json.
let chart overlays =
    let x = ["A";"B";"C";"D"]
    let line i (y,xa,ya,color) =
        Chart.Line(x,y,Name = $"trace {i}", LineColor = Color.fromString color, LineWidth = 15.,
            ShowMarkers = true, MarkerColor = Color.fromString color, UseDefaults = false)
        |> Chart.withAxisAnchor(X = (if overlays then xa else 1), Y = (if overlays then ya else 1))
        |> Chart.withZOrder(4-i)
    let mainX = LinearAxis.init(AxisType = StyleParam.AxisType.Category, Range = StyleParam.Range.MinMax(-0.4,3.4))
    let mainY = LinearAxis.init(Range = StyleParam.Range.MinMax(0.,5.))
    let result =
        [ [1;2;3;4],1,1,"#df0030"; [2;3;4;1],1,2,"#a50abb"; [3;4;1;2],2,1,"#009470"; [4;1;2;3],2,2,"#1030df" ]
        |> List.mapi line
        |> Chart.combine
        |> Chart.withXAxis mainX |> Chart.withYAxis mainY
        |> Chart.withSize(600.,400.)
        |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.Closest, ShowLegend = true)
        |> Chart.withConfig (Config.init(DoubleClick = StyleParam.DoubleClick.NoInteraction, DoubleClickDelay = 1))
    if not overlays then result
    else
        result
        |> Chart.withXAxis (LinearAxis.init(AxisType = StyleParam.AxisType.Category, Range = StyleParam.Range.MinMax(-0.4,3.4),
            Overlaying = StyleParam.LinearAxisId.X 1, Side = StyleParam.Side.Top), Id = StyleParam.SubPlotId.XAxis 2)
        |> Chart.withYAxis (LinearAxis.init(Range = StyleParam.Range.MinMax(0.,5.),
            Overlaying = StyleParam.LinearAxisId.Y 1, Side = StyleParam.Side.Right), Id = StyleParam.SubPlotId.YAxis 2)
