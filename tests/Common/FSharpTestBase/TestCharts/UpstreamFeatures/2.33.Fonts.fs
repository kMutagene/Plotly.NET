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

let shadowedLabels () =
    labels [ "No shadow"; "Red shadow"; "Contrast shadow" ]
        (baseFont().WithVariant(StyleParam.FontVariant.SmallCaps).WithShadows [ "none"; "1px 2px 3px red"; "auto" ])
    |> Chart.withTitle("Title with two shadows", TitleFont = baseFont().WithShadow("1px 2px 3px red, 0px 0px 2px blue"))
    |> Chart.withSize(650, 320)

let decoratedLabels () =
    labels [ "No line"; "Under"; "Over"; "Through"; "Under and over"; "Under and through"; "Over and through"; "All lines" ]
        (baseFont().WithVariant(StyleParam.FontVariant.SmallCaps).WithLinePositions [ StyleParam.FontLinePosition.None; StyleParam.FontLinePosition.Under; StyleParam.FontLinePosition.Over; StyleParam.FontLinePosition.Through; StyleParam.FontLinePosition.UnderOver; StyleParam.FontLinePosition.UnderThrough; StyleParam.FontLinePosition.OverThrough; StyleParam.FontLinePosition.UnderOverThrough ])
    |> Chart.withTitle("Title with all lines", TitleFont = baseFont().WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough))
    |> Chart.withSize(900, 320)

let transformedLabels () =
    labels [ "MiXeD original"; "two words"; "Make Upper"; "Make Lower" ]
        (baseFont().WithVariant(StyleParam.FontVariant.SmallCaps).WithTextCases [ StyleParam.FontTextCase.Normal; StyleParam.FontTextCase.WordCaps; StyleParam.FontTextCase.Upper; StyleParam.FontTextCase.Lower ])
    |> Chart.withTitle("Mixed Case Title", TitleFont = baseFont().WithTextCase(StyleParam.FontTextCase.Upper))
    |> Chart.withSize(650, 320)
