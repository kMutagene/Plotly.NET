module PlotlyJS_2_34_InlineDecoration_TestCharts

open Plotly.NET
open Plotly.NET.LayoutObjects

let richTitle = "Top <s>10</s> 5 languages by number of <u>native</u> speakers (<s>2009</s> 2010, est.)"
let annotation = "plain <u>current</u> and <s>obsolete</s> <i>note</i>"
let hover = "before <u>updated</u> and <s>prior</s> after<extra></extra>"

// pie_title_middle_center_multiline.json, including the inner multiline pie title.
let pie () =
    let inside = Title.init(Text = "Number<br>of<br>speakers")
    inside.SetProperty("position", "middle center")
    Chart.Pie([955;405;360;310;295], Labels = ["Mandarin";"Spanish";"<u>English</u>";"Hindi";"Arabic"], Hole = 0.4, UseDefaults = false)
    |> GenericChart.mapTrace (fun t -> t.SetProperty("title", inside); t.SetProperty("textinfo", "label+percent"); t)
    |> Chart.withTitle richTitle
    |> Chart.withSize(600., 600.)

let labeled () =
    let whole = Font().WithLinePosition(StyleParam.FontLinePosition.Under)
    Chart.Point([0;1;2], [1;3;2], UseDefaults = false)
    |> GenericChart.mapTrace (fun t -> t.SetProperty("hovertemplate", hover); t)
    |> Chart.withAnnotation (Annotation.init(X = 1, Y = 2, Text = annotation, ShowArrow = false))
    |> Chart.withTitle (Title.init(Text = "Whole title", Font = whole))
    |> Chart.withSize(600., 440.)
