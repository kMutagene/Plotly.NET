(**
---
title: Hover across subplots
category: Chart Layout
index: 12
---
*)

(*** hide ***)

(*** condition: prepare ***)
#r "nuget: Newtonsoft.JSON, 13.0.3"
#r "nuget: DynamicObj, 8.0.0"
#r "nuget: Giraffe.ViewEngine, 1.4.0"
#r "../../src/Plotly.NET/bin/Release/netstandard2.0/Plotly.NET.dll"

Plotly.NET.Defaults.DefaultDisplayOptions <-
    Plotly.NET.DisplayOptions.init(PlotlyJSReference = Plotly.NET.PlotlyJSReference.NoReference)

(*** condition: ipynb ***)
#if IPYNB
#r "nuget: Plotly.NET, {{fsdocs-package-version}}"
#r "nuget: Plotly.NET.Interactive, {{fsdocs-package-version}}"
#endif // IPYNB

(**
# Hover across subplots

Use `Chart.withHoverSubplots(StyleParam.HoverSubplots.Axis)` (C#: `.WithHoverSubplots(StyleParam.HoverSubplots.Axis)`) to extend an `x`, `y`, `x unified`, or `y unified` hover to stacked Cartesian subplots sharing that axis. The setting does not select a hover mode. `Single` limits hover to the active axis pair; `Overlaying` includes overlapping subplots that use the same axis and is Plotly.js's default.

Hover over a marker in either panel below. The two traces use the same `x` axis, but different y axes (`y` and `y2`), so both report the value at that x coordinate.
*)

open Plotly.NET

let hoverPanels shareX =
    let x = [ 0; 1; 2 ]
    let top = Chart.Point(x, [ 1; 2; 3 ], Name = "Top shared-hover", UseDefaults = false)
    let bottom =
        Chart.Point(x, [ 10; 20; 30 ], Name = "Bottom shared-hover", UseDefaults = false)
        |> Chart.withAxisAnchor(X = (if shareX then 1 else 2), Y = 2)
    Chart.combine [ top; bottom ]
    |> Chart.withLayoutGridStyle(
        Rows = 2, Columns = 1,
        Pattern = (if shareX then StyleParam.LayoutGridPattern.Coupled else StyleParam.LayoutGridPattern.Independent)
    )
    |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.XUnified, ShowLegend = false)
    |> Chart.withHoverSubplots(StyleParam.HoverSubplots.Axis)
    |> Chart.withSize(540., 500.)

let sharedHover = hoverPanels true

(*** condition: ipynb ***)
#if IPYNB
sharedHover
#endif // IPYNB

(*** hide ***)
sharedHover |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
Matching numeric ranges do not make axes shared. The chart below uses `x` and `x2` instead; the same hover setting no longer extends from one panel to the other.
*)

let separateHover = hoverPanels false

(*** condition: ipynb ***)
#if IPYNB
separateHover
#endif // IPYNB

(*** hide ***)
separateHover |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Compare bars and scatter points on hover

In `HoverMode.X`, bars and scatter traces can report values for the same category.
Plotly.js 2.34.0 positions the labels together so they do not overlap.
*)

let mixedLabels =
    let categories = [ "CAT 1"; "CAT 2"; "CAT 3" ]
    [ for i in 1 .. 3 do
          Chart.Column([ 0.; 1.; 2. ], categories, Name = $"Bars {i}", UseDefaults = false)
          Chart.Point(categories, [ 0.1; 1.1; 2.1 ], Name = $"Points {i}", UseDefaults = false) ]
    |> Chart.combine
    |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.X)
    |> Chart.withTitle("Compare six series")
    |> Chart.withSize(600., 400.)

(*** condition: ipynb ***)
#if IPYNB
mixedLabels
#endif // IPYNB

(*** hide ***)
mixedLabels |> GenericChart.toChartHTML
(*** include-it-raw ***)
