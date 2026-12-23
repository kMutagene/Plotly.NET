module CoreTests.UpstreamFeatures.PlotlyJS_2_34_TickLabelIndex

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open TestUtils.HtmlCodegen
open Plotly.NET.LayoutObjects
open PlotlyJS_2_34_TickLabelIndex_TestCharts

let private wire chart = JObject.Parse(GenericChart.toFigureJson chart).["layout"].["xaxis"]

[<Tests>]
let tests =
    testList "2.34.0 tick-label index (#7036)" [
        testCase "Signed scalar, array and string source are separate major-axis keys" (fun () ->
            let scalarChart = scalarOffset ()
            """var layout = {"xaxis":{"type":"date","range":["2019-10-01","2023-04-01"],"tickmode":"linear","tick0":"2020-01-01","dtick":"M12","ticks":"outside","ticklabelmode":"period","ticklabelstep":1,"ticklen":11,"minor":{"dtick":"M1","ticklen":5,"ticks":"outside"},"tickformat":"%b %Y","ticklabelindex":-1},"width":840,"height":360};""" |> chartGeneratedContains scalarChart
            Expect.equal (wire scalarChart).["ticklabelindex"].Type JTokenType.Integer "Integer scalar"

            let arrayChart = arrayOffsets ()
            """var layout = {"xaxis":{"type":"date","range":["2023-04-01","2019-10-01"],"tickmode":"linear","tick0":"2020-01-01","dtick":"M12","ticks":"outside","ticklabelmode":"period","ticklabelstep":1,"ticklen":11,"minor":{"dtick":"M1","ticklen":5,"ticks":"outside"},"tickformat":"%b %Y","ticklabelindex":[-1,0,6]},"width":840,"height":360};""" |> chartGeneratedContains arrayChart
            Expect.isNull ((wire arrayChart).["minor"].["ticklabelindex"]) "Not a Minor property"

            let sourceChart = numeric (fun axis -> axis.WithTickLabelIndexSource("grid:offsets"))
            """var layout = {"xaxis":{"type":"linear","range":[0,31],"tickmode":"linear","tick0":0,"dtick":10,"ticks":"outside","ticklen":11,"minor":{"dtick":2,"ticklen":5,"ticks":"outside"},"ticklabelindexsrc":"grid:offsets"},"width":650,"height":360};""" |> chartGeneratedContains sourceChart
            Expect.isNull ((wire sourceChart).["ticklabelindex"]) "Source does not imply a numeric value")
        testCase "Omission, replacement, explicit zero and same object" (fun () ->
            let axis=LinearAxis.init()
            Expect.isNone (axis.TryGetTypedPropertyValue<int>("ticklabelindex")) "Default is omitted"
            let same=axis.WithTickLabelIndices([1;2]).WithTickLabelIndexSource("offsets").WithTickLabelIndex(0)
            Expect.isTrue (obj.ReferenceEquals(axis,same)) "Fluent methods keep identity"
            Expect.equal (axis.TryGetTypedPropertyValue<int>("ticklabelindex")) (Some 0) "Array replaced by explicit scalar zero"
            Expect.equal (axis.TryGetTypedPropertyValue<string>("ticklabelindexsrc")) (Some "offsets") "Scalar preserves source")
    ]
