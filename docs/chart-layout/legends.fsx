(**
---
title: Legends
category: Chart Layout
categoryindex: 2
index: 9
---
*)

(*** hide ***)

(*** condition: prepare ***)
#r "nuget: Newtonsoft.JSON, 13.0.3"
#r "nuget: DynamicObj, 8.0.0"
#r "nuget: Giraffe.ViewEngine, 1.4.0"
#r "../../src/Plotly.NET/bin/Release/netstandard2.0/Plotly.NET.dll"

Plotly.NET.Defaults.DefaultDisplayOptions <-
    Plotly.NET.DisplayOptions.init (PlotlyJSReference = Plotly.NET.PlotlyJSReference.NoReference)

(*** condition: ipynb ***)
#if IPYNB
#r "nuget: Plotly.NET, {{fsdocs-package-version}}"
#r "nuget: Plotly.NET.Interactive, {{fsdocs-package-version}}"
#endif // IPYNB

(** 
# Legends

[![Binder]({{root}}img/badge-binder.svg)](https://mybinder.org/v2/gh/plotly/plotly.net/gh-pages?urlpath=/tree/home/jovyan/{{fsdocs-source-basename}}.ipynb)&emsp;
[![Notebook]({{root}}img/badge-notebook.svg)]({{root}}{{fsdocs-source-basename}}.ipynb)

*Summary:* This example shows how to create Legends and add them to the Charts in F#.

Let's first create some data for the purpose of creating example charts:

*)

open Plotly.NET

let x = [ 1.; 2.; 3.; 4.; 5.; 6.; 7.; 8.; 9.; 10. ]
let y = [ 2.; 1.5; 5.; 1.5; 3.; 2.5; 2.5; 1.5; 3.5; 1. ]

// note that legends are not shown on charts with only one trace, 
// which is why we need to set the trace to visible manually on this chart
let simple_chart = Chart.Point(x, y, ShowLegend = true, Name = "test_chart")

(**
## Creating a legend

Legends are `LayoutObjects` that can be added to a chart's `Layout`. The `LayoutLegend.init` function is used to create a legend object, which can then be added to a chart using the `Chart.withLegend` function:
*)
open Plotly.NET.LayoutObjects

let my_legend =
    Legend.init (
        Title = Title.init("my first legend!"),
        BorderColor = Color.fromString "black",
        BorderWidth = 1
    )

let first_legend_chart =
    simple_chart
    |> Chart.withLegend my_legend

(*** condition: ipynb ***)
#if IPYNB
first_legend_chart
#endif // IPYNB

(***hide***)
first_legend_chart |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Styling existing legends

The `Chart.withLegendStyle` function can be used to update the style of an existing legend. 
The following code will move the existing legend to the center bottom of the chart:
*)

let styled_legend_chart =
    first_legend_chart
    |> Chart.withLegendStyle(
        Orientation = StyleParam.Orientation.Horizontal,
        X = 0.5,
        XAnchor = StyleParam.XAnchorPosition.Center
    )

(*** condition: ipynb ***)
#if IPYNB
styled_legend_chart
#endif // IPYNB

(***hide***)
styled_legend_chart |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Grouping legend items

You can group multiple traces as a single legend item by setting the `LegendGroup` property of the individual traces to the same value:
*)

let grouped_legend_chart =
    [
        Chart.Point(x, y)
        |> GenericChart.mapTrace (
            Trace2DStyle.Scatter(
                LegendGroup = "Group A",
                LegendGroupTitle = (Title.init (Text = "Group A"))
            )
        )
        Chart.Point(y, x)
        |> GenericChart.mapTrace (
            Trace2DStyle.Scatter(
                LegendGroup = "Group A"
            )
        )
        Chart.Point(y, y)
        |> GenericChart.mapTrace (
            Trace2DStyle.Scatter(
                LegendGroup = "Group B",
                LegendGroupTitle = (Title.init (Text = "Group B"))
            )
        )
    ]
    |> Chart.combine

(*** condition: ipynb ***)
#if IPYNB
grouped_legend_chart
#endif // IPYNB

(***hide***)
grouped_legend_chart |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Multiple legends

Starting with Plotly.NET 5.0.0, the multiple legends feature from plotl.js v2.22+ is supported.

However, plotly.js has a [regression bug starting from 2.24.3](https://github.com/plotly/plotly.js/issues/7023), which causes multiple legends to not display correctly

This example uses plotly.js 2.23.0 to demonstrate the workaround. Its preview runs in a separate frame so that later examples can use the current plotly.js version. Features introduced after 2.23.0 will not work with the older reference.

Similarily to how multiple axes are handled, multiple legends are added by providing an additional `Id` argument when using the `Chart.withLegend` function:

To select which legend a trace should belong to, use `Chart.withLegendAnchor` with the corresponding `id` argument.
*)


let multi_legend_chart =
    [
        Chart.Point(x, y)
        |> Chart.withLegendAnchor 1
        Chart.Point(y, x)
        |> Chart.withLegendAnchor 2
    ]
    |> Chart.combine
    |> Chart.withLegend(
        Legend.init(
            BorderColor = Color.fromKeyword Blue,
            BorderWidth = 2,
            Title = Title.init(
                Text = "Legend 1"
            )
        )
    )
    |> Chart.withLegend(
        Legend.init(
            X = 0.75,
            Y = 0.75,
            BorderColor = Color.fromKeyword Red,
            BorderWidth = 2,
            Title = Title.init(
                Text = "Legend 2"
            )
        ),
        Id = 2
    )
    // set lower plotly.js version to avoid regression bug
    |> Chart.withDisplayOptionsStyle(
        PlotlyJSReference = Plotly.NET.PlotlyJSReference.CDN "https://cdn.plot.ly/plotly-2.23.0.min.js"
    )

(*** condition: ipynb ***)
#if IPYNB
multi_legend_chart
#endif // IPYNB

(***hide***)
multi_legend_chart
|> GenericChart.toEmbeddedHTML
|> System.Net.WebUtility.HtmlEncode
|> sprintf """<iframe title="Multiple legends (Plotly.js 2.23.0)" sandbox="allow-scripts" style="display:block;width:100%%;height:620px;border:0" srcdoc="%s"></iframe>"""
(***include-it-raw***)

(**
## Indenting legend entries

`Chart.withLegendIndentation` sets indentation in pixels for the default
legend or a numbered legend. It preserves other settings on that legend.
Plotly.js accepts fractional values and values down to −15. If you omit the
setting, Plotly.js uses 0. Explicitly passing 0 resets a previous indentation.
*)

let indentedLegends =
    [ Chart.Point(x, y, Name = "Primary", ShowLegend = true, UseDefaults = false)
      Chart.Point(y, x, Name = "Secondary", ShowLegend = true, UseDefaults = false)
      |> Chart.withLegendAnchor 2 ]
    |> Chart.combine
    |> Chart.withLegendStyle(X = 0.05, Y = 1., BorderWidth = 1.)
    |> Chart.withLegendStyle(Id = 2, X = 0.65, Y = 1., BorderWidth = 1.)
    |> Chart.withLegendIndentation(12.5)
    |> Chart.withLegendIndentation(-15., Id = 2)

(*** condition: ipynb ***)
#if IPYNB
indentedLegends
#endif // IPYNB

(*** hide ***)
indentedLegends |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
Use `.WithLegendIndentation(12.5)` for the default legend or
`.WithLegendIndentation(-15.0, Id: 2)` to style legend 2 from C#.
At the layout-object level, compose `Legend.setIndentation` with `Legend.style`.
*)

(**
## Scrolling an editable legend

Drag the scrollbar thumb to see more series. In Plotly.js 2.33.0 the thumb does not move the legend, even with `LegendPosition = true`. Drag the legend body to move it.
*)

let editableLegend =
    [ 1 .. 22 ]
    |> List.map (fun i -> Chart.Point([ 0; 1 ], [ i; i + 1 ], Name = $"Series {i:D2}", ShowLegend = true, UseDefaults = false))
    |> Chart.combine
    |> Chart.withSize(620, 330)
    |> Chart.withLegendStyle(X = 0.68, Y = 1., XAnchor = StyleParam.XAnchorPosition.Left, YAnchor = StyleParam.YAnchorPosition.Top)
    |> Chart.withConfig (Config.init(Edits = Plotly.NET.ConfigObjects.Edits.init(LegendPosition = true)))
    |> Chart.withTitle("Editable overflow legend")

(*** hide ***)
editableLegend |> GenericChart.toChartHTML
(*** include-it-raw ***)
