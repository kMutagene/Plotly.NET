module PlotlyJS_2_34_GeometricMean_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let categories = [ "mid"; "balanced"; "skewed" ]
let values = [ [ 6; 8; 1 ]; [ 6; 8; 25 ] ]

let pair onY (axis: LinearAxis) =
    values
    |> List.map (fun sample ->
        if onY then Chart.Point(sample, categories, UseDefaults = false)
        else Chart.Point(categories, sample, UseDefaults = false))
    |> Chart.combine
    |> (if onY then Chart.withYAxis axis else Chart.withXAxis axis)
    |> Chart.withSize(580., 360.)

let geometric onY order =
    let axis = LinearAxis.init(AxisType = StyleParam.AxisType.Category)
    pair onY (axis.WithGeometricMeanCategoryOrder order)

let arithmetic onY order =
    pair onY (LinearAxis.init(AxisType = StyleParam.AxisType.Category, CategoryOrder = order))

let scenes () =
    let geom () = LinearAxis.init().WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Ascending)
    values
    |> List.map (fun ys -> Chart.Point3D(categories, ys, [1;1;1], UseDefaults = false))
    |> Chart.combine
    |> Chart.withScene (Scene.init(XAxis = geom(), YAxis = geom(), ZAxis = geom()))
    |> Chart.withSize(580., 360.)

let polars () =
    let angular = AngularAxis.init(AxisType = StyleParam.AxisType.Category).WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Ascending)
    let radial = RadialAxis.init(AxisType = StyleParam.AxisType.Category).WithGeometricMeanCategoryOrder(StyleParam.GeometricMeanOrder.Descending)
    let chart f = values |> List.map f |> Chart.combine |> Chart.withSize(580., 360.)
    [| chart (fun r -> Chart.PointPolar(r, categories, UseDefaults = false)) |> Chart.withAngularAxis angular
       chart (fun theta -> Chart.PointPolar(categories, theta, UseDefaults = false)) |> Chart.withRadialAxis radial |]
