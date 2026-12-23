module PlotlyJS_2_33_RuntimeFixes_TestCharts

open Plotly.NET

let unicodeLabels () =
    let labels = [ "µ mean"; "σ scale"; "São Paulo"; "東京" ]
    Chart.Scatter([ 1; 2; 3; 4 ], [ 1; 2; 3; 4 ], StyleParam.Mode.Text, MultiText = labels, UseDefaults = false)
    |> Chart.withSize(540, 360)

let pointerPoints () =
    Chart.Point([ 1; 5 ], [ 2; 2 ], UseDefaults = false)
    |> Chart.withMarkerStyle(Size = 18)
    |> Chart.withSize(480, 300)
    |> Chart.withXAxisStyle(MinMax = (0., 6.))
    |> Chart.withYAxisStyle(MinMax = (0., 4.))

let overflowingLegend () =
    [ 1 .. 22 ]
    |> List.map (fun i -> Chart.Point([ 0; 1 ], [ i; i + 1 ], Name = $"Series {i:D2}", ShowLegend = true, UseDefaults = false))
    |> Chart.combine
    |> Chart.withSize(620, 330)
    |> Chart.withLegendStyle(X = 0.68, Y = 1., XAnchor = StyleParam.XAnchorPosition.Left, YAnchor = StyleParam.YAnchorPosition.Top)
    |> Chart.withConfig (Config.init(Edits = Plotly.NET.ConfigObjects.Edits.init(LegendPosition = true)))

open Plotly.NET.LayoutObjects
open DynamicObj

let highMeshOffset = 134217600.

let projectedTriangle offset =
    let axis () = LinearAxis.init(Visible = false, AxisType = StyleParam.AxisType.Linear, Range = StyleParam.Range.MinMax(offset - 256., offset + 256.))
    let camera = Camera.init(
        Eye = CameraEye.init(X = 1.4, Y = 1.7, Z = 1.3),
        Projection = CameraProjection.init(ProjectionType = StyleParam.CameraProjectionType.Orthographic))
    Chart.Mesh3D(
        [ offset - 128.; offset + 128.; offset - 128. ],
        [ offset - 128.; offset - 128.; offset + 128. ],
        [ offset - 128.; offset + 128.; offset ],
        I = [ 0 ], J = [ 1 ], K = [ 2 ], Color = Color.fromString "#ff00ff", FlatShading = true, UseDefaults = false)
    |> GenericChart.mapTrace (DynObj.withProperty "lighting" {| ambient = 1.; diffuse = 0.; specular = 0. |})
    |> Chart.withScene(Scene.init(AspectMode = StyleParam.AspectMode.Cube, Camera = camera, XAxis = axis (), YAxis = axis (), ZAxis = axis ()))
    |> Chart.withSize(640, 640)
    |> Chart.withLayoutStyle(Margin = Margin.init(Left = 0, Right = 0, Top = 0, Bottom = 0))

let smallTimeSurface () =
    let camera = Camera.init(
        Center = CameraCenter.init(X = 0.11, Y = 0.19, Z = -0.3),
        Eye = CameraEye.init(X = 1.44, Y = 1.53, Z = 1.02))
    Chart.Surface(
        [ [ 1001; 1002 ]; [ 1002; 1001 ] ],
        X = [ 0.1; 0.2 ], Y = [ "2024-02-03T10:00:00"; "2024-02-03T11:00:00" ], UseDefaults = false)
    |> Chart.withScene(Scene.init(Camera = camera, AspectRatio = AspectRatio.init(X = 1., Y = 2., Z = 0.5),
                                  YAxis = LinearAxis.init(AxisType = StyleParam.AxisType.Date)))
    |> Chart.withTitle("Surface plot with time axis with small timerange")
    |> Chart.withSize(600, 400)

let isoGrid () =
    let x,y,z = [ for x in 0..3 do for y in 0..3 do for z in 0..3 do yield x,y,z ] |> List.unzip3
    x,y,z,List.map (fun x -> 2 + 2*x) x

let isoGridChart volume =
    let x,y,z,value = isoGrid ()
    let noCap = Plotly.NET.TraceObjects.CapFill.init(Show = false)
    let caps = Plotly.NET.TraceObjects.Caps.init(X = noCap, Y = noCap, Z = noCap)
    let surface = Plotly.NET.TraceObjects.Surface.init(Count = 1)
    let chart =
        if volume then Chart.Volume(x, y, z, value, Opacity = 1., Caps = caps, Surface = surface, ShowScale = false, UseDefaults = false)
        else Chart.IsoSurface(x, y, z, value, Caps = caps, Surface = surface, ShowScale = false, UseDefaults = false)
    let axis () = LinearAxis.init(Visible = false, Range = StyleParam.Range.MinMax(0, 3))
    let camera = Camera.init(Eye = CameraEye.init(X = 0.85, Y = 0.55, Z = 1.7),
                             Projection = CameraProjection.init(ProjectionType = StyleParam.CameraProjectionType.Orthographic))
    chart
    |> GenericChart.mapTrace (fun trace ->
        trace
        |> DynObj.withProperty "lighting" {| ambient = 1.; diffuse = 0.; specular = 0. |}
        |> DynObj.withProperty "colorscale" [| [|box 0.; box "red"|]; [|box 1.; box "red"|] |]
        |> DynObj.withProperty "cauto" true
        |> fun t -> if volume then t |> DynObj.withProperty "opacityscale" [| [|0.;1.|]; [|1.;1.|] |] else t)
    |> Chart.withScene(Scene.init(Camera = camera, AspectMode = StyleParam.AspectMode.Cube, XAxis = axis (), YAxis = axis (), ZAxis = axis ()))
    |> Chart.withSize(420, 360)
    |> Chart.withLayoutStyle(Margin = Margin.init(Left = 0, Top = 0, Right = 0, Bottom = 0))
