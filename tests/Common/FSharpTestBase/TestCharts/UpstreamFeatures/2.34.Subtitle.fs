module PlotlyJS_2_34_Subtitle_TestCharts

open Plotly.NET

// Plotly.js #7012: the same trace and title text from the two tagged subtitle mocks.
let plain text =
    Chart.Line([1; 2; 3; 4], [10; 12; 11; 13], UseDefaults = false)
    |> Chart.withSize(580., 420.)
    |> Chart.withXAxisStyle(TitleText = "x-axis")
    |> Chart.withYAxisStyle(TitleText = "y-axis")
    |> Chart.withTitle (Title.init(Text = text, Font = Font.init(Size = 24.)))

let textOnly () =
    plain "A simple plot"
    |> Chart.withTitle (Title.init(Text = "A simple plot", Font = Font.init(Size = 24.)).WithSubtitle(Subtitle.init(Text = "With a subtitle")))

let styled () =
    let main = "Main title<br>2nd line"
    let font =
        Font.init(Size = 19., Color = Color.fromString "purple")
            .WithNumericWeight(637)
            .WithStyle(StyleParam.FontStyle.Italic)
            .WithVariant(StyleParam.FontVariant.SmallCaps)
            .WithTextCase(StyleParam.FontTextCase.WordCaps)
            .WithLinePosition(StyleParam.FontLinePosition.Under)
            .WithShadow("2px 2px 4px yellow")
    let subtitle = Subtitle().WithText("subtitle<br>2nd line").WithFont(font)
    plain main |> Chart.withTitle (Title.init(Text = main, Font = Font.init(Size = 24.)).WithSubtitle(subtitle))
