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
