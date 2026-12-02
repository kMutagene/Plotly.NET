module PlotlyJS_2_34_MixedHover_TestCharts

open Plotly.NET

// Plotly.js #6954 Jasmine hover label fixture, including alternating trace order.
let chart mixed =
    let x = [ "CAT 1"; "CAT 2"; "CAT 3" ]
    let data delta = [ delta; 1. + delta; 2. + delta ]
    [ for i in 0 .. 2 do
          if mixed then Chart.Column(data 0., x, Name = $"bar_{i}", UseDefaults = false)
          else Chart.Point(x, data (float i + 0.6), Name = $"control_{i}", UseDefaults = false)
          Chart.Point(x, data 0.1, Name = $"scatter_{i}", UseDefaults = false) ]
    |> Chart.combine
    |> Chart.withSize(600.,400.)
    |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.X)
