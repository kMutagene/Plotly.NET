module CoreTests.UpstreamFeatures.PlotlyJS_2_34_TickLabelIndex

open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open Plotly.NET.LayoutObjects
open PlotlyJS_2_34_TickLabelIndex_TestCharts

let private wire chart = JObject.Parse(GenericChart.toFigureJson chart).["layout"].["xaxis"]

[<Tests>]
let tests =
    testList "2.34.0 tick-label index (#7036)" [
        testCase "Signed scalar, array and string source are separate major-axis keys" (fun () ->
            let scalar=wire (scalarOffset ())
            Expect.equal scalar.["ticklabelindex"].Type JTokenType.Integer "Integer scalar"
            Expect.equal (int scalar.["ticklabelindex"]) -1 "Previous minor tick"
            let array=wire (arrayOffsets ())
            Expect.sequenceEqual (array.["ticklabelindex"] |> Seq.map int) [-1;0;6] "Offsets preserved in order"
            Expect.isNull array.["minor"].["ticklabelindex"] "Not a Minor property"
            let src=wire (numeric (fun axis -> axis.WithTickLabelIndexSource("grid:offsets")))
            Expect.equal (string src.["ticklabelindexsrc"]) "grid:offsets" "Separate source string"
            Expect.isNull src.["ticklabelindex"] "Source does not imply a numeric value")
        testCase "Omission, replacement, explicit zero and same object" (fun () ->
            let axis=LinearAxis.init()
            Expect.isNone (axis.TryGetTypedPropertyValue<int>("ticklabelindex")) "Default is omitted"
            let same=axis.WithTickLabelIndices([1;2]).WithTickLabelIndexSource("offsets").WithTickLabelIndex(0)
            Expect.isTrue (obj.ReferenceEquals(axis,same)) "Fluent methods keep identity"
            Expect.equal (axis.TryGetTypedPropertyValue<int>("ticklabelindex")) (Some 0) "Array replaced by explicit scalar zero"
            Expect.equal (axis.TryGetTypedPropertyValue<string>("ticklabelindexsrc")) (Some "offsets") "Scalar preserves source")
    ]
