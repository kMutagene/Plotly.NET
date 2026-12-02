(**
---
title: Axis styling
category: Chart Layout
categoryindex: 2
index: 1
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
# Axis styling

[![Binder]({{root}}img/badge-binder.svg)](https://mybinder.org/v2/gh/plotly/plotly.net/gh-pages?urlpath=/tree/home/jovyan/{{fsdocs-source-basename}}.ipynb)&emsp;
[![Notebook]({{root}}img/badge-notebook.svg)]({{root}}{{fsdocs-source-basename}}.ipynb)

*Summary:* This example shows how to style chart axes in F#.

Let's first create some data for the purpose of creating example charts:
*)

open Plotly.NET

let x = [ 1.; 2.; 3.; 4.; 5.; 6.; 7.; 8.; 9.; 10. ]
let y = [ 2.; 1.5; 5.; 1.5; 3.; 2.5; 2.5; 1.5; 3.5; 1. ]
let y' = y |> List.map (fun y -> y * 2.) |> List.rev
(**
## Single axis styling

To style a specific axis of a plot, use the respective `Chart.with*_AxisStyle` function:

*)

let plot1 =
    Chart.Point(x = x, y = y)
    |> Chart.withXAxisStyle (TitleText = "X axis title", MinMax = (-1., 10.))
    |> Chart.withYAxisStyle (TitleText = "Y axis title", MinMax = (-1., 10.))

(*** condition: ipynb ***)
#if IPYNB
plot1
#endif // IPYNB

(***hide***)
plot1 |> GenericChart.toChartHTML
(***include-it-raw***)

(**
On Cartesian axes, `AutoTickAngles` lets you control the order of candidate rotations,
in degrees. When the tick angle is automatic, Plotly picks the first angle that avoids
overlap. Candidates can be fractional. This option is not supported on 3D scene axes.
*)

let labelAngles =
    Chart.Column([ 2; 6; 4 ], Keys = [ "North America"; "South America"; "Northern Europe" ])
    |> Chart.withXAxisStyle(AutoTickAngles = [ 0.; 30.5; 90. ])

(**
From C#, pass an `IEnumerable<double>` to `WithXAxisStyle` or `WithYAxisStyle`:

[lang=csharp]
```
using Plotly.NET.CSharp;

var chart = Chart.Column<int, string, string>(new[] { 2, 6, 4 },
        Keys: new[] { "North America", "South America", "Northern Europe" })
    .WithXAxisStyle<int, int, string>(AutoTickAngles: new[] { 0.0, 30.5, 90.0 });
```
*)

(**
For even more fine-grained control, initialize a new axis and replace the old one of the plot with `Chart.with*_Axis`.
The following example creates two mirrored axes with inside ticks, one of them with a log scale:
*)

open Plotly.NET.LayoutObjects // this namespace contains all object abstractions for layout styling

let mirroredXAxis =
    LinearAxis.init (
        Title = Title.init (Text = "Mirrored axis"),
        ShowLine = true,
        Mirror = StyleParam.Mirror.AllTicks,
        ShowGrid = false,
        Ticks = StyleParam.TickOptions.Inside
    )

let mirroredLogYAxis =
    LinearAxis.init (
        Title = Title.init (Text = "Log axis"),
        AxisType = StyleParam.AxisType.Log,
        ShowLine = true,
        Mirror = StyleParam.Mirror.AllTicks,
        ShowGrid = false,
        Ticks = StyleParam.TickOptions.Inside
    )

let plot2 =
    Chart.Point(x = x, y = y)
    |> Chart.withXAxis mirroredXAxis
    |> Chart.withYAxis mirroredLogYAxis

(*** condition: ipynb ***)
#if IPYNB
plot2
#endif // IPYNB

(***hide***)
plot2 |> GenericChart.toChartHTML
(***include-it-raw***)

(**
### Formatting the tick label

You can use `TickFormat` to format the tick label. The formatting rule uses the d3 formatting mini-languages which are very similar to those in Python. See [here](https://github.com/d3/d3-3.x-api-reference/blob/master/Formatting.md#d3_format) for numbers and [here](https://github.com/d3/d3-time-format#locale_format) for dates. Plotly adds two items to d3's date formatter: "%h" for half of the year as a decimal number as well as "%{n}f" for fractional seconds with n digits. For example, "2016-10-13 09:15:23.456" with TickFormat "%H~%M~%S.%2f" would display "09~15~23.46".

This example styles the x-axis tick labels as dollars and the y-axis tick label as percentages with one decimal place.
*)

let dollarAxis = LinearAxis.init (TickFormat = "$")
let percentAxis = LinearAxis.init (TickFormat = ".1%")

let plot3 =
    Chart.Point(x = x, y = y)
    |> Chart.withXAxis dollarAxis
    |> Chart.withYAxis percentAxis

(*** condition: ipynb ***)
#if IPYNB
plot3
#endif // IPYNB

(***hide***)
plot3 |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Multiple axes

Assign different axis anchors to subplots to map them to different axes.

### Multiple axes on different sides of the chart

The following example first creates a multichart containing two plots with different axis anchors.
Subsequently, multiple axes with the respective anchors are added to the plot. 
Note that the same can be done as above, defining axes beforehand.

*)

let anchoredAt1 =
    Chart.Line(x = x, y = y, Name = "anchor 1") |> Chart.withAxisAnchor (Y = 1)

let anchoredAt2 =
    Chart.Line(x = x, y = y', Name = "anchor 2") |> Chart.withAxisAnchor (Y = 2)

let twoXAxes1 =
    [ anchoredAt1; anchoredAt2 ]
    |> Chart.combine
    |> Chart.withYAxisStyle (TitleText = "axis 1", Side = StyleParam.Side.Left, Id = StyleParam.SubPlotId.YAxis 1)
    |> Chart.withYAxisStyle (
        TitleText = "axis2",
        Side = StyleParam.Side.Right,
        Id = StyleParam.SubPlotId.YAxis 2,
        Overlaying = StyleParam.LinearAxisId.Y 1
    )

(*** condition: ipynb ***)
#if IPYNB
twoXAxes1
#endif // IPYNB

(***hide***)
twoXAxes1 |> GenericChart.toChartHTML
(***include-it-raw***)

(**
### Multiple axes on the same side of the chart

Analogous to above, but move the whole plot to the right by adjusting its domain, and then add a second axis to the left:

*)

let twoXAxes2 =
    [ anchoredAt1; anchoredAt2 ]
    |> Chart.combine
    |> Chart.withYAxisStyle (TitleText = "first y-axis", ShowLine = true)
    |> Chart.withXAxisStyle (
        TitleText = "x-axis",
        Domain = (0.3, 1.0) // moves the first axis and the whole plot to the right
    )
    |> Chart.withYAxisStyle (
        TitleText = "second y-axis",
        Side = StyleParam.Side.Left,
        Id = StyleParam.SubPlotId.YAxis 2,
        Overlaying = StyleParam.LinearAxisId.Y 1,
        Position = 0.10, // position the axis beteen the leftmost edge and the firt axis at 0.3
        //Anchor=StyleParam.AxisAnchorId.Free,
        ShowLine = true
    )

(*** condition: ipynb ***)
#if IPYNB
twoXAxes2
#endif // IPYNB

(***hide***)
twoXAxes2 |> GenericChart.toChartHTML
(***include-it-raw***)

(**
## Automatic rotation with boundary ticks and dividers

With Plotly.js 2.32.0, automatic tick rotation respects `AutoTickAngles` when
category ticks are on the boundaries or a multicategory axis shows dividers.
Here the long labels need an angle and both axes select 30° from the list.
An explicit `TickAngle` still takes precedence.
*)

open Plotly.NET.LayoutObjects

let categoryLabels = [ "A very long title"; "short"; "Another very long title" ]
let candidates = [ 0.; 30.; 90. ]
let narrowDomain = StyleParam.Range.ofMinMax(0.22, 0.78)

let boundaryExample =
    Chart.Scatter(categoryLabels, [ 1; 4; 2 ], StyleParam.Mode.Markers, UseDefaults = false)
    |> Chart.withXAxis(LinearAxis.initCategorical(
        StyleParam.CategoryOrder.Trace, Domain = narrowDomain, Ticks = StyleParam.TickOptions.Outside,
        TicksOn = StyleParam.CategoryTickAnchor.Boundaries, AutoTickAngles = candidates))
    |> Chart.withSize(500., 500.)

let dividerExample =
    Chart.Scatter(MultiX = [ [ "North"; "North"; "South" ]; categoryLabels ], Y = [ 1; 4; 2 ],
        Mode = StyleParam.Mode.Markers, UseDefaults = false)
    |> Chart.withXAxis(LinearAxis.init(
        AxisType = StyleParam.AxisType.MultiCategory, Domain = narrowDomain, ShowDividers = true,
        Ticks = StyleParam.TickOptions.Outside, TicksOn = StyleParam.CategoryTickAnchor.Labels,
        AutoTickAngles = candidates))
    |> Chart.withSize(500., 500.)

(*** hide ***)
boundaryExample |> GenericChart.toChartHTML
(*** include-it-raw ***)

(*** hide ***)
dividerExample |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
## Multiline axis-title spacing

An axis title can use `<br>` for line breaks. In Plotly.js 2.32.0 the line
nearest the tick labels stays in the same place when you add another line.
Set `TitleStandoff` (or `Title.init(Standoff = …)`) to request a gap in pixels.
Leave enough margin for the title; standoff does not create unlimited space.
The visible gap can differ from the requested offset because of font metrics
and Plotly's collision avoidance.
These examples use the same two-line titles and change the requested gap from
0 to 24 pixels, with the axes on opposite sides.
*)

let titleSpacing flipped standoff =
    let horizontal, vertical =
        if flipped then StyleParam.Side.Top, StyleParam.Side.Left
        else StyleParam.Side.Bottom, StyleParam.Side.Right
    let axis side text =
        LinearAxis.init(
            Side = side, Ticks = StyleParam.TickOptions.Outside,
            Title = Title.init(Text = text, Font = Font.init(Size = 24.), Standoff = standoff))
    Chart.Point([ 100; 200; 300; 400; 500 ], [ 200; 300; 400; 500; 600 ], UseDefaults = false)
    |> Chart.withXAxis(axis horizontal "Elapsed<br>Time")
    |> Chart.withYAxis(axis vertical "Measured<br>Distance")
    |> Chart.withMarginSize(Left = 115, Right = 115, Top = 115, Bottom = 115)
    |> Chart.withSize(600., 480.)

let closeTitles = titleSpacing false 0
let spacedTitles = titleSpacing true 24

(*** hide ***)
closeTitles |> GenericChart.toChartHTML
(*** include-it-raw ***)

(*** hide ***)
spacedTitles |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Order categories by geometric mean

`WithGeometricMeanCategoryOrder` sorts categories on a Cartesian axis using their values
across traces. It is separate from the arithmetic `CategoryOrder.MeanAscending` and
`MeanDescending` options. For example, values 1 and 25 give the category `skewed` a geometric
mean of 5 instead of an arithmetic mean of 13. Angular, radial and scene axes also declare
these strings in the schema, but this release leaves the tested polar axes in trace order
and can fail to draw a categorical 3D scene when asked to sort by value. Use these options
for Cartesian sorting only.
*)

let geometricOrder =
    let groups = [ "mid"; "balanced"; "skewed" ]
    let axis = LinearAxis.init(AxisType = StyleParam.AxisType.Category)
    [ Chart.Point(groups, [ 6; 8; 1 ], Name = "First sample", UseDefaults = false)
      Chart.Point(groups, [ 6; 8; 25 ], Name = "Second sample", UseDefaults = false) ]
    |> Chart.combine
    |> Chart.withXAxis (axis.WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Ascending))

(*** condition: ipynb ***)
#if IPYNB
geometricOrder
#endif // IPYNB

(*** hide ***)
geometricOrder |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Label a nearby minor tick

On a Cartesian date or linear axis, `WithTickLabelIndex(-1)` moves each major label to the
previous minor tick without moving the tick marks. With yearly major ticks, monthly minor
ticks and period labels, this labels the last month of the preceding year. The format must
be precise enough for the minor interval: `%b %Y` describes a month; `%Y` does not.
`WithTickLabelIndices` applies several offsets to each major tick, not one offset per data point.
*)

let periodEnds =
    let months = Minor.init(DTick = "M1", Ticks = StyleParam.TickOptions.Outside)
    let calendar =
        LinearAxis.init(AxisType = StyleParam.AxisType.Date, TickMode = StyleParam.TickMode.Linear,
            Tick0 = "2020-01-01", DTick = "M12", TickLabelMode = StyleParam.TickLabelMode.Period,
            TickFormat = "%b %Y", Minor = months, Ticks = StyleParam.TickOptions.Outside)
            .WithTickLabelIndex(-1)
    Chart.Line([ "2019-10-01"; "2020-10-01"; "2021-10-01"; "2022-10-01" ], [ 3; 6; 4; 7 ], UseDefaults = false)
    |> Chart.withXAxis calendar

(*** condition: ipynb ***)
#if IPYNB
periodEnds
#endif // IPYNB

(*** hide ***)
periodEnds |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Move tick labels away from the axis

`WithTickLabelStandoff` moves Cartesian tick labels **perpendicular** to their axis, in pixels.
A positive value sends outside labels farther out and inside labels deeper into the plot.
A negative value reverses that movement. This setting does not move the tick marks and is
separate from the axis title's `Standoff`.
*)

let labelsAwayFromXAxis =
    Chart.Point([ 1; 5; 9 ], [ 1; 5; 9 ], UseDefaults = false)
    |> Chart.withXAxis (LinearAxis.init(ShowLine = true, Ticks = StyleParam.TickOptions.Outside).WithTickLabelStandoff(19))

(*** condition: ipynb ***)
#if IPYNB
labelsAwayFromXAxis
#endif // IPYNB

(*** hide ***)
labelsAwayFromXAxis |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Move tick labels along the axis

`WithTickLabelShift` moves Cartesian labels **parallel** to the axis, in signed pixels.
Reversing the axis reverses that displacement. Combine it with `WithTickLabelStandoff`
for independent parallel and perpendicular offsets; neither moves the tick marks.
*)

let labelsAcrossXAxis =
    let axis = LinearAxis.init(ShowLine = true, Ticks = StyleParam.TickOptions.Outside)
    Chart.Point([ 1; 5; 9 ], [ 1; 5; 9 ], UseDefaults = false)
    |> Chart.withXAxis (axis.WithTickLabelShift(14).WithTickLabelStandoff(19))

(*** condition: ipynb ***)
#if IPYNB
labelsAcrossXAxis
#endif // IPYNB

(*** hide ***)
labelsAcrossXAxis |> GenericChart.toChartHTML
(*** include-it-raw ***)
