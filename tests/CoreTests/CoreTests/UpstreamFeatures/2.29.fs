module CoreTests.UpstreamFeatures.PlotlyJS_2_29

open System.Globalization
open System.Text.RegularExpressions
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_29_TestCharts

let private section name chart =
    let html = GenericChart.toChartHTML chart
    let json = Regex.Match(html, $@"var {name} = (.*?);")
    Expect.isTrue json.Success $"Rendered HTML must contain {name}"
    JToken.Parse(json.Groups[1].Value, JsonLoadSettings(DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error))

let private marker chart = (section "data" chart).[0].["marker"]
let private sankeyLink chart = (section "data" chart).[0].["link"]

let private expectAngles (axis: JToken) =
    let actual = axis.["autotickangles"]
    Expect.equal actual.Type JTokenType.Array "Candidates are an array"
    Expect.isTrue (actual |> Seq.forall (fun value -> value.Type = JTokenType.Float || value.Type = JTokenType.Integer)) "Candidates are numeric"
    Expect.sequenceEqual (actual.Values<float>()) angles "Preserve candidate order and fractions"

[<Tests>]
let tests =
    testList "UpstreamFeatures.PlotlyJS_2_29" [
        testCase "bar marker percentage wins over legacy pixels in a comma-decimal culture" (fun () ->
            let previous = CultureInfo.CurrentCulture
            try
                CultureInfo.CurrentCulture <- CultureInfo.GetCultureInfo "fr-FR"
                let chart = roundedColumn ()
                let radius = (marker chart).["cornerradius"]
                Expect.equal radius.Type JTokenType.String "Marker percentage is a string"
                Expect.equal (string radius) "12.5%" "Decimal separator is invariant"
                let defaultRadius = (section "layout" chart).["barcornerradius"]
                Expect.equal defaultRadius.Type JTokenType.Integer "Layout pixels are an integer"
                Expect.equal (int defaultRadius) 6 "Layout radius uses its own value"
            finally
                CultureInfo.CurrentCulture <- previous)
        testCase "histogram uses the same bar radius schema" (fun () ->
            let chart = roundedHistogram ()
            let radius = (marker chart).["cornerradius"]
            Expect.equal radius.Type JTokenType.Integer "Histogram radius uses pixels"
            Expect.equal (int radius) 4 "Marker.style forwards the radius"
            Expect.equal (string (section "layout" chart).["barcornerradius"]) "25%" "Layout.init supports a percent default")
        testCase "chart marker styling keeps the old integer path and accepts the typed override" (fun () ->
            let chart = column () |> Chart.withMarkerStyle(CornerRadius = 8)
            Expect.equal (int (marker chart).["cornerradius"]) 8 "Legacy pixels stay numeric"
            let overridden = chart |> Chart.withMarkerStyle(CornerRadius = 3, BarCornerRadius = StyleParam.BarCornerRadius.Percent 17.5)
            Expect.equal (string (marker overridden).["cornerradius"]) "17.5%" "Typed value overrides legacy input")
        testCase "trace marker styling forwards the typed radius" (fun () ->
            let chart = column () |> GenericChart.mapTrace (TraceStyle.Marker(BarCornerRadius = StyleParam.BarCornerRadius.Pixels 5))
            let radius = (marker chart).["cornerradius"]
            Expect.equal radius.Type JTokenType.Integer "A typed pixel radius is numeric"
            Expect.equal (int radius) 5 "Trace styling forwards the value")
        testCase "treemap still accepts the integer radius" (fun () ->
            let chart =
                Chart.Treemap(labels = [ "Root"; "Child" ], parents = [ ""; "Root" ], UseDefaults = false)
                |> Chart.withMarkerStyle(CornerRadius = 8)
            let radius = (marker chart).["cornerradius"]
            Expect.equal radius.Type JTokenType.Integer "Treemap radius uses the pre-existing numeric setting"
            Expect.equal (int radius) 8 "Treemap radius is preserved")
        testCase "radius is omitted when not provided" (fun () ->
            let chart = column ()
            Expect.isNull ((section "layout" chart).["barcornerradius"]) "No default is emitted"
            let m = marker chart
            if not (isNull m) then Expect.isNull (m.["cornerradius"]) "No marker radius is emitted")
        testCase "Cartesian candidates survive categorical, axis style, and chart helper paths" (fun () ->
            for createChart in [ cartesianAngles; cartesianAnglesStyles ] do
                let layout = section "layout" (createChart ())
                expectAngles layout.["xaxis"]
                expectAngles layout.["yaxis"])
        testCase "polar candidates target radial axis, not angular axis" (fun () ->
            let polar = (section "layout" (polarAngles ())).["polar"]
            expectAngles polar.["radialaxis"]
            Expect.isNull (polar.["angularaxis"].["autotickangles"]) "The angular axis does not emit candidates"
            expectAngles ((section "layout" (polarAnglesStyle ())).["polar"].["radialaxis"]))
        testCase "axis candidates are omitted when not provided" (fun () ->
            let chart = column () |> Chart.withXAxisStyle(TitleText = "Category")
            Expect.isNull ((section "layout" chart).["xaxis"].["autotickangles"]) "Let Plotly choose the defaults")
        testCase "Sankey convenience emits per-link hover colors" (fun () ->
            let link = sankeyLink (sankeyWithHoverColor ())
            Expect.equal link.["hovercolor"].Type JTokenType.Array "Per-link colors stay an array"
            Expect.sequenceEqual (link.["hovercolor"].Values<string>()) [ "rgba(255, 0, 0, 1.0)"; "rgba(0, 0, 255, 1.0)" ] "Preserve link order")
        testCase "SankeyLinks.style changes a nested hover color to a scalar" (fun () ->
            let link = sankeyLink (sankeyWithLinkObject ())
            Expect.equal link.["hovercolor"].Type JTokenType.String "An override can be a scalar"
            Expect.equal (string link.["hovercolor"]) "rgba(255, 215, 0, 1.0)" "Scalar hover color survives the object overload")
        testCase "Sankey omission retains Plotly's default hover behavior" (fun () ->
            Expect.isNull ((sankeyLink (sankeyWithoutHoverColor ())).["hovercolor"]) "Do not synthesize a hover color")
    ]
