module PlotlyJS_2_31_RawCone_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let cone () =
    let red = Color.fromString "red"
    Chart.Cone(
        x = [ 0.; 0. ], y = [ -1.; 1. ], z = [ 0.; 0. ],
        u = [ 1.; 2. ], v = [ 0.; 0. ], w = [ 0.; 0. ],
        ShowScale = false, ColorScale = StyleParam.Colorscale.Custom [ 0., red; 1., red ],
        SizeMode = StyleParam.ConeSizeMode.Scaled, ConeAnchor = StyleParam.ConeAnchor.Tail,
        UseDefaults = false
    )
    |> Chart.withScene(
        Scene.init(
            XAxis = LinearAxis.init(Range = StyleParam.Range.MinMax(-3., 3.)),
            YAxis = LinearAxis.init(Range = StyleParam.Range.MinMax(-3., 3.)),
            ZAxis = LinearAxis.init(Range = StyleParam.Range.MinMax(-3., 3.))
        )
    )
    |> Chart.withSize(480., 420.)

let raw () = cone () |> Chart.withConeRawSizeMode()
let smaller () = cone () |> Chart.withConeRawSizeMode(SizeRef = 0.5)

let private lowLevel () =
    Trace3D.initCone (Trace3DStyle.Cone(X = [ 0; 1 ], Y = [ 0; 1 ], Z = [ 0; 1 ], U = [ 1; 3 ], V = [ 0; 0 ], W = [ 0; 0 ], SizeMode = StyleParam.ConeSizeMode.Absolute, SizeRef = 0.75))

let absolute () = lowLevel () |> GenericChart.ofTraceObject false

let rawWithPriorReference () =
    lowLevel () |> Trace3DStyle.SetConeRawSizeMode() |> GenericChart.ofTraceObject false

let mixed () =
    Chart.combine [
        cone ()
        Chart.Point3D([ 0; 1 ], [ 1; 2 ], [ 2; 3 ], Marker = Plotly.NET.TraceObjects.Marker.init(Size = 4), UseDefaults = false)
        Trace3D.initStreamTube (Trace3DStyle.StreamTube(X = [ 0; 1 ], Y = [ 0; 1 ], Z = [ 0; 1 ], U = [ 1; 2 ], V = [ 0; 0 ], W = [ 0; 0 ], SizeRef = 0.8))
        |> GenericChart.ofTraceObject false
    ]

let mixedWithRawCone () = mixed () |> Chart.withConeRawSizeMode(0.25)
