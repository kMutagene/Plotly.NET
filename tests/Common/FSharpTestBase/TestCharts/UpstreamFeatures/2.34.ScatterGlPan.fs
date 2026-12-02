module PlotlyJS_2_34_ScatterGlPan_TestCharts

open System
open Plotly.NET
open Plotly.NET.LayoutObjects
open Plotly.NET.TraceObjects

let chart dateAxis =
    let y = [ 2; 4; 3; 6; 5; 3; 4; 2 ]
    let marker = Marker.init(Color = Color.fromString "#ee11cc", Size = 14)
    let a = DateTime(2024, 2, 12, 1, 0, 0, DateTimeKind.Utc)
    let iso i = a.AddMinutes(float i).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'")
    let points =
        if dateAxis then
            Chart.Point([for i in 0..7 -> iso i], y, Marker = marker, UseWebGL = true, UseDefaults = false)
            |> Chart.withXAxis (LinearAxis.init(AxisType = StyleParam.AxisType.Date, Range = StyleParam.Range.MinMax(iso -2,iso 9)))
        else
            Chart.Point([0..7], y, Marker = marker, UseWebGL = true, UseDefaults = false)
            |> Chart.withXAxis (LinearAxis.init(AxisType = StyleParam.AxisType.Linear, Range = StyleParam.Range.MinMax(-2,9)))
    points
    |> Chart.withLayoutStyle(DragMode = StyleParam.DragMode.Pan)
    |> Chart.withYAxis (LinearAxis.init(Range = StyleParam.Range.MinMax(0,8)))
    |> Chart.withSize(650.,450.)
