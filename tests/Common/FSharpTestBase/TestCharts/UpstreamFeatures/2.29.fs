module PlotlyJS_2_29_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects
open Plotly.NET.TraceObjects

let angles = [ 30.5; 0.; -45.25 ]

let column () = Chart.Column([ 2; 3 ], [ "A"; "B" ], UseDefaults = false)

let roundedColumn () =
    Chart.Column(
        [ 2; 3 ], [ "A"; "B" ],
        Marker = Marker.init(CornerRadius = 1, BarCornerRadius = StyleParam.BarCornerRadius.Percent 12.5),
        UseDefaults = false
    )
    |> Chart.withLayoutStyle(BarCornerRadius = StyleParam.BarCornerRadius.Pixels 6)

let roundedHistogram () =
    Chart.Histogram(
        X = [ 1; 2; 2; 3 ],
        Marker = (Marker.init() |> Marker.style(BarCornerRadius = StyleParam.BarCornerRadius.Pixels 4)),
        UseDefaults = false
    )
    |> Chart.withLayout(Layout.init(BarCornerRadius = StyleParam.BarCornerRadius.Percent 25.))

let cartesianAngles () =
    column ()
    |> Chart.withXAxis(LinearAxis.initCategorical(StyleParam.CategoryOrder.Trace, AutoTickAngles = angles))
    |> Chart.withYAxis(LinearAxis.init() |> LinearAxis.style(AutoTickAngles = angles))

let cartesianAnglesStyles () =
    column ()
    |> Chart.withXAxisStyle(AutoTickAngles = angles)
    |> Chart.withYAxisStyle(AutoTickAngles = angles)

let polarAngles () =
    Chart.PointPolar(r = [ 1; 2 ], theta = [ 0; 90 ], UseDefaults = false)
    |> Chart.withRadialAxis(RadialAxis.init(AutoTickAngles = angles))
    |> Chart.withAngularAxis(AngularAxis.init())

let polarAnglesStyle () =
    Chart.PointPolar(r = [ 1; 2 ], theta = [ 0; 90 ], UseDefaults = false)
    |> Chart.withPolarStyle(RadialAxis = (RadialAxis.init() |> RadialAxis.style(AutoTickAngles = angles)))

let hoverColors = Color.fromColors [ Color.fromKeyword Red; Color.fromKeyword Blue ]

let sankeyWithHoverColor () =
    Chart.Sankey([ "A"; "B"; "C" ], [ (0, 2); (1, 2) ], [ 2; 3 ], LinkHoverColor = hoverColors, UseDefaults = false)

let sankeyWithoutHoverColor () =
    Chart.Sankey([ "A"; "B"; "C" ], [ (0, 2); (1, 2) ], [ 2; 3 ], UseDefaults = false)

let sankeyWithLinkObject () =
    let links =
        SankeyLinks.init(Source = [ 0; 1 ], Target = [ 2; 2 ], Value = [ 2; 3 ], HoverColor = hoverColors)
        |> SankeyLinks.style(HoverColor = Color.fromKeyword Gold)
    Chart.Sankey(SankeyNodes.init(Label = [ "A"; "B"; "C" ]), links, UseDefaults = false)

// Adapted from plotly.js #6885, with an explicit category axis type.
let categoryBoundaries () =
    Chart.Column([ 1; 2; 3; 4; 5 ], [ "a"; "b"; "c"; "d"; "e" ], UseDefaults = false)
    |> Chart.withXAxis(
        LinearAxis.initCategorical(
            StyleParam.CategoryOrder.Trace,
            TickMode = StyleParam.TickMode.Array,
            TickVals = [ 0; 2; 4 ],
            TickText = [ "One"; "Three"; "Five" ],
            TicksOn = StyleParam.CategoryTickAnchor.Boundaries,
            ShowGrid = true
        )
    )
    |> Chart.withSize(600., 300.)

// Reduced from plotly.js #6817: the two Y axes reserve label space at opposite ends of X.
let overlaidInsideRange () =
    let values = [ 1000; 10; 100; 1 ]
    let insideAxis side overlaying =
        LinearAxis.init(
            Anchor = StyleParam.LinearAxisId.X 1,
            Range = StyleParam.Range.ofMinMax(-100, 1100),
            Ticks = StyleParam.TickOptions.Inside,
            TickLabelPosition = StyleParam.TickLabelPosition.Inside,
            TickLen = 8,
            Side = side,
            ?Overlaying = overlaying
        )

    [ Chart.Column(values, UseDefaults = false)
      Chart.Line([ 0; 1; 2; 3 ], values, UseDefaults = false) |> Chart.withAxisAnchor(Y = 2) ]
    |> Chart.combine
    |> Chart.withXAxis(LinearAxis.init(Anchor = StyleParam.LinearAxisId.Y 1, InsideRange = StyleParam.Range.ofMinMax(1, 2)))
    |> Chart.withYAxis(insideAxis StyleParam.Side.Right None)
    |> Chart.withYAxis(insideAxis StyleParam.Side.Left (Some (StyleParam.LinearAxisId.Y 1)), Id = StyleParam.SubPlotId.YAxis 2)
    |> Chart.withLayoutStyle(ShowLegend = false)
    |> Chart.withSize(500., 400.)
