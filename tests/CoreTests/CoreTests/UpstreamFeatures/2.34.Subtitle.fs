module CoreTests.UpstreamFeatures.PlotlyJS_2_34_Subtitle

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_34_Subtitle_TestCharts

let private title (chart: GenericChart) = JObject.Parse(GenericChart.toFigureJson chart).["layout"].["title"]

[<Tests>]
let tests =
    testList "Plotly.js 2.34 subtitle (#7012)" [
        testCase "Only the plot-title object gets the opt-in subtitle" (fun () ->
            Expect.isNull ((title (plain "A simple plot")).["subtitle"]) "No implicit key"
            let nested = (title (textOnly ())).["subtitle"]
            Expect.equal (string nested.["text"]) "With a subtitle" "Preserve text"
            Expect.isNull nested.["font"] "Inherit font size in the browser, not in Plotly.NET"
            let layout = JObject.Parse(GenericChart.toFigureJson(textOnly ())).["layout"]
            Expect.isNull (layout.["xaxis"].["title"].["subtitle"]) "The X axis title stays unchanged"
            Expect.isNull (layout.["yaxis"].["title"].["subtitle"]) "The Y axis title stays unchanged")
        testCase "Init, style and fluent members retain existing state" (fun () ->
            let font = Font.init(Size = 19.)
            let subtitle = Subtitle.init(Font = font)
            Expect.isNone (subtitle.TryGetTypedPropertyValue<string>("text")) "Font-only omits text"
            let styled = subtitle |> Subtitle.style(Text = "line 1<br>line 2") |> Subtitle.style()
            Expect.isTrue (obj.ReferenceEquals(subtitle, styled)) "Style keeps identity"
            Expect.isTrue (obj.ReferenceEquals(subtitle.WithText("new text").WithFont(font), subtitle)) "Fluent setters keep identity"
            Expect.equal (subtitle.TryGetTypedPropertyValue<Font>("font")) (Some font) "Text changes preserve font"
            let main = Title.init(Text = "Main", X = 0.2)
            Expect.isTrue (obj.ReferenceEquals(main.WithSubtitle subtitle, main)) "Title keeps identity"
            Expect.equal (main.TryGetTypedPropertyValue<string>("text")) (Some "Main") "Keep the main title"
            Expect.equal (main.TryGetTypedPropertyValue<float>("x")) (Some 0.2) "Keep main title placement")
        testCase "Multiline text and scalar font follow the wire schema" (fun () ->
            let main = title (styled ())
            let subtitle = main.["subtitle"]
            let font = subtitle.["font"]
            Expect.equal (string main.["text"]) "Main title<br>2nd line" "Existing main title"
            Expect.equal (string subtitle.["text"]) "subtitle<br>2nd line" "Raw rich text"
            Expect.equal font.["weight"].Type JTokenType.Integer "Numeric scalar font weight"
            Expect.equal (int font.["weight"]) 637 "Numeric font weight"
            for key, value in [ "color", "purple"; "style", "italic"; "variant", "small-caps"; "textcase", "word caps"; "lineposition", "under"; "shadow", "2px 2px 4px yellow" ] do
                Expect.equal (string font[key]) value key
            Expect.equal (float main.["font"].["size"]) 24. "Subtitle styling does not change the main font")
    ]
