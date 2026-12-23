module CoreTests.UpstreamFeatures.PlotlyJS_2_34_Subtitle

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open TestUtils.HtmlCodegen
open PlotlyJS_2_34_Subtitle_TestCharts

let private title (chart: GenericChart) = JObject.Parse(GenericChart.toFigureJson chart).["layout"].["title"]

[<Tests>]
let tests =
    testList "Plotly.js 2.34 subtitle (#7012)" [
        testCase "Only the plot-title object gets the opt-in subtitle" (fun () ->
            Expect.isNull ((title (plain "A simple plot")).["subtitle"]) "No implicit key"
            let chart = textOnly ()
            """var layout = {"width":580,"height":420,"xaxis":{"title":{"text":"x-axis"}},"yaxis":{"title":{"text":"y-axis"}},"title":{"text":"A simple plot","font":{"size":24.0},"subtitle":{"text":"With a subtitle"}}};""" |> chartGeneratedContains chart
            let layout = JObject.Parse(GenericChart.toFigureJson chart).["layout"]
            Expect.isNull (layout.["title"].["subtitle"].["font"]) "Inherit font size in the browser, not in Plotly.NET"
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
            let chart = styled ()
            """var layout = {"width":580,"height":420,"xaxis":{"title":{"text":"x-axis"}},"yaxis":{"title":{"text":"y-axis"}},"title":{"text":"Main title<br>2nd line","font":{"size":24.0},"subtitle":{"text":"subtitle<br>2nd line","font":{"size":19.0,"color":"purple","weight":637,"style":"italic","variant":"small-caps","textcase":"word caps","lineposition":"under","shadow":"2px 2px 4px yellow"}}}};""" |> chartGeneratedContains chart
            let font = (title chart).["subtitle"].["font"]
            Expect.equal font.["weight"].Type JTokenType.Integer "Numeric scalar font weight")
    ]
