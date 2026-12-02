module PlotlyJS_2_33_Fonts_TestCharts

open Plotly.NET
open DynamicObj
open PlotlyJS_2_32_Fonts_TestCharts

let numericWeight () =
    let named = StyleParam.FontWeightValue.Named
    let numeric = StyleParam.FontWeightValue.Numeric
    labels [ "Minimum"; "Normal"; "Exact"; "Bold"; "Maximum" ]
        (baseFont().WithWeightValues [ numeric 1; named StyleParam.FontWeight.Normal; numeric 537; named StyleParam.FontWeight.Bold; numeric 1000 ])
    |> Chart.withTitle("Exact title", TitleFont = baseFont().WithNumericWeight(537))
    |> Chart.withSize(800, 320)

let encodedWeight () =
    let font = baseFont() |> DynObj.withProperty "weight" (EncodedTypedArray.ofInt32Array [| 400; 537 |])
    labels [ "Encoded 400"; "Encoded 537" ] font

let spatialWeights () =
    spatialLabels (baseFont().WithNumericWeights [ 400; 700 ])

let mapboxWeights family weight =
    let font = Font.init(Family = StyleParam.FontFamily.Custom family, Size = 20.).WithNumericWeight(weight)
    Chart.ScatterMapbox([ -1.; 0. ], [ 52.; 53. ], StyleParam.Mode.Text,
        MapboxStyle = StyleParam.MapboxStyle.WhiteBG, MultiText = [ "west"; "east" ], UseDefaults = false)
    |> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = font))
