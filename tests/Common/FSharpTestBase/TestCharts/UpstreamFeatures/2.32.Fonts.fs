module PlotlyJS_2_32_Fonts_TestCharts

open Plotly.NET

let baseFont () = Font.init(Family = StyleParam.FontFamily.Arial, Size = 20., Color = Color.fromString "purple")

let labels (text: string list) (font: Font) =
    Chart.Scatter(
        x = [ 1 .. text.Length ], y = [ for _ in text -> 1 ], mode = StyleParam.Mode.Text,
        MultiText = text, UseDefaults = false)
    |> fun chart -> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = font)) chart

let weight () =
    labels [ "Normal weight"; "Bold weight" ] (baseFont().WithWeights [ StyleParam.FontWeight.Normal; StyleParam.FontWeight.Bold ])
    |> Chart.withTitle("Bold title", TitleFont = baseFont().WithWeight StyleParam.FontWeight.Bold)
    |> Chart.withSize(560, 320)

let style () =
    labels [ "Normal style"; "Italic style" ]
        (baseFont().WithWeight(StyleParam.FontWeight.Normal).WithStyles [ StyleParam.FontStyle.Normal; StyleParam.FontStyle.Italic ])
    |> Chart.withTitle("Italic title", TitleFont = baseFont().WithStyle StyleParam.FontStyle.Italic)
    |> Chart.withSize(560., 320.)

let variant () =
    labels [ "normal glyphs"; "small caps"; "all small caps"; "all petite caps"; "petite caps"; "unicase" ]
        (baseFont().WithWeight(StyleParam.FontWeight.Normal).WithVariants [ StyleParam.FontVariant.Normal; StyleParam.FontVariant.SmallCaps; StyleParam.FontVariant.AllSmallCaps; StyleParam.FontVariant.AllPetiteCaps; StyleParam.FontVariant.PetiteCaps; StyleParam.FontVariant.Unicase ])
    |> Chart.withTitle("small caps title", TitleFont = baseFont().WithVariant StyleParam.FontVariant.SmallCaps)
    |> Chart.withSize(860., 320.)

let glVariant (textFont: Font) =
    Chart.Scatter([ 1; 2 ], [ 1; 2 ], StyleParam.Mode.Text,
        MultiText = [ "plain"; "small caps" ], UseWebGL = true, UseDefaults = false)
    |> fun chart -> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = textFont)) chart
    |> Chart.withSize(560., 420.)

let restrictedGlVariant () =
    glVariant (baseFont().WithVariants [ StyleParam.FontVariant.Normal; StyleParam.FontVariant.SmallCaps ])

let scalarMapboxFont () =
    let textFont = Font.init(Size = 20.).WithStyle(StyleParam.FontStyle.Italic).WithWeight(StyleParam.FontWeight.Bold)
    Chart.ScatterMapbox([ -1.; 0. ], [ 52.; 53. ], StyleParam.Mode.Text,
        MapboxStyle = StyleParam.MapboxStyle.WhiteBG, MultiText = [ "west"; "east" ], UseDefaults = false)
    |> fun chart -> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = textFont)) chart

let spatialLabels (font: Font) =
    Chart.Scatter3D(
        x = [ 1; 2 ], y = [ 1; 2 ], z = [ 1; 2 ], mode = StyleParam.Mode.Text,
        MultiText = [ "Arial label"; "Monospace label" ], UseDefaults = false)
    |> fun chart -> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = font)) chart
    |> Chart.withSize(560., 420.)

let families () =
    spatialLabels (baseFont().WithFamilies [ StyleParam.FontFamily.Arial; StyleParam.FontFamily.Custom "monospace" ])
