(**
---
title: Chart config
category: General
categoryindex: 1
index: 4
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
# Chart config

[![Binder]({{root}}img/badge-binder.svg)](https://mybinder.org/v2/gh/plotly/plotly.net/gh-pages?urlpath=/tree/home/jovyan/{{fsdocs-source-basename}}.ipynb)&emsp;
[![Notebook]({{root}}img/badge-notebook.svg)]({{root}}{{fsdocs-source-basename}}.ipynb)

`Config` is an object that configures high level properties of the chart like making all chart elements editable or the tool bar on top

## Image button options

Options for chart export can be set in the config at `ToImageButtonOptions`:

  - Three file formats for chart exports are supported (SVG, PNG, JPEG) and can be set as `Format`. 

  - A predefined name for the downloaded chart can be set at `Filename`. 

  - The dimensions of the downloaded chart are set at `Width` and `Height`.

  - The `Scale` defines the size of the exported svg.

The settings do not apply for the html document containing the chart but for charts that are exported by clicking the camera icon in the menu bar.

*)

open Plotly.NET
open Plotly.NET.ConfigObjects

let svgConfig =
    Config.init (
        ToImageButtonOptions =
            ToImageButtonOptions.init (
                Format = StyleParam.ImageFormat.JPEG,
                Filename = "mySvgChart",
                Width = 900.,
                Height = 600.,
                Scale = 10.
            )
    )

let svgButtonChart = Chart.Point(xy = [ (1., 2.) ]) |> Chart.withConfig svgConfig


(*** condition: ipynb ***)
#if IPYNB
svgButtonChart
#endif // IPYNB

(***hide***)
svgButtonChart |> GenericChart.toChartHTML
(***include-it-raw***)

(** 
## Static plots

To create a static plot that has no hoverable elements, use `StaticPlot=true` on the Config:

*)

let staticConfig = Config.init (StaticPlot = true)

let staticPlot = Chart.Point(xy = [ (1., 2.) ]) |> Chart.withConfig staticConfig

(*** condition: ipynb ***)
#if IPYNB
staticPlot
#endif // IPYNB

(***hide***)
staticPlot |> GenericChart.toChartHTML
(***include-it-raw***)

(** 
## Editable charts

You can define fields that can be edited on the chart by setting `Editable = true` on the config, optionally explicitly setting the editable parts via `EditableAnnotations`

*)

let editableConfig =
    Config.init (Editable = true, Edits = Edits.init (LegendPosition = true, AxisTitleText = true, LegendText = true))

let editablePlot = Chart.Point(xy = [ (1., 2.) ]) |> Chart.withConfig editableConfig

(*** condition: ipynb ***)
#if IPYNB
editablePlot
#endif // IPYNB

(***hide***)
editablePlot |> GenericChart.toChartHTML
(***include-it-raw***)

(** 
## Responsive charts

To create a chart that is responsive to its container size, use `Responsive=true` on the Config:

(try resizing the window)
*)

let responsiveConfig = Config.init (Responsive = true)

let responsivePlot =
    Chart.Point(xy = [ (1., 2.) ]) |> Chart.withConfig responsiveConfig

(*** condition: ipynb ***)
#if IPYNB
responsivePlot
#endif // IPYNB

(***hide***)
responsivePlot |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Brazilian Portuguese locale

The Plotly.js core bundle does not register `pt-BR`. In a page you host, load the separate locale
script **after** Plotly.js and **before** any charts using that locale are rendered. With the
2.34.0 locale, the formatted number `1,234.5` becomes `1.234,5`.

[lang=html]
```
<script src="https://cdn.plot.ly/plotly-2.34.0.min.js"></script>
<script src="https://cdn.plot.ly/plotly-locale-pt-br-2.34.0.js"></script>
```

When embedding chart markup in such a page, use `PlotlyJSReference.NoReference` so the markup
uses the scripts already on the page. For offline hosting, serve both files locally in the same
order. Select the registered locale with `Config.init(Locale = "pt-BR")`.
*)

let brazilianPortuguesePlot =
    Chart.Point(x = [ 1; 2 ], y = [ 1234.5; 2345.6 ])
    |> Chart.withConfig (Config.init (Locale = "pt-BR"))


(**
## Charts inside a shadow root

Plotly.js 2.33.0 accounts for a transformed shadow host (for example, `transform: scale(2, 1)`) when translating pointer coordinates. Hover and drag can now use the plotted position even when the host is scaled. This is a runtime fix; there is no new Plotly.NET setting.
*)


(**
## Editing legend position

Use `Edits.init(LegendPosition = true)` to let readers move the legend by dragging its body. In Plotly.js 2.33.0, dragging the thumb on an overflowing legend scrolls the entries without moving the legend. See the [legend example]({{root}}chart-layout/legends.html#Scrolling-an-editable-legend).
*)


(**
## Toggle Cartesian hover from the modebar

With Plotly.js 2.34.0, the Cartesian hover toggle is opt-in. The example below adds
the lowercase name `togglehover` to `layout.modebar.add`. Click once to hide hover
labels and again to enable comparison hover (along the x axis in this example).
The toggle is not included by default or by the legacy `v1hovermode` group.
*)

let hoverToggle =
    Chart.Point([ 0; 1; 2 ], [ 1; 3; 1 ], UseDefaults = false)
    |> Chart.withLayoutStyle(HoverMode = StyleParam.HoverMode.Closest,
        ModeBar = LayoutObjects.ModeBar.init(Add = [ "togglehover" ]))
    |> Chart.withConfig (Config.init(DisplayModeBar = true))
    |> Chart.withTitle("Toggle Cartesian hover")
    |> Chart.withSize(600., 400.)

(*** condition: ipynb ***)
#if IPYNB
hoverToggle
#endif // IPYNB

(*** hide ***)
hoverToggle |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
Alternatively, leave `layout.modebar.add` unset and apply the following config with
`Chart.withConfig hoverToggleConfig`. The typed button `StyleParam.ModeBarButton.ToggleHover`
serializes as the camel-case `"toggleHover"` in `config.modeBarButtonsToAdd`.
*)

let hoverToggleConfig =
    Config.init (
        DisplayModeBar = true,
        ModeBarButtonsToAdd = [ StyleParam.ModeBarButton.ToggleHover ]
    )
