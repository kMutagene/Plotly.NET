module CoreTests.UpstreamFeatures.PlotlyJS_2_29

open System.Globalization
open System.Text.RegularExpressions
open Expecto
open Newtonsoft.Json.Linq
open Plotly.NET
open PlotlyJS_2_29_TestCharts
open TestUtils.HtmlCodegen

// Only omission tests need to parse the rendered section rather than compare markup.
let private section name html =
    let json = Regex.Match(html, $@"var {name} = (.*?);")
    Expect.isTrue json.Success $"Rendered HTML must contain {name}"
    JToken.Parse(json.Groups[1].Value, JsonLoadSettings(DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error))

[<Tests>]
let tests =
    testList "UpstreamFeatures.PlotlyJS_2_29" [
        // Data and layout expectations come from generate-chart-markup.fsx with these shared fixtures.
        testCase "bar marker percentage wins over legacy pixels in a comma-decimal culture" (fun () ->
            let previous = CultureInfo.CurrentCulture
            try
                CultureInfo.CurrentCulture <- CultureInfo.GetCultureInfo "fr-FR"
                let chart = roundedColumn ()
                """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"cornerradius":"12.5%","pattern":{}}}];"""
                |> chartGeneratedContains chart
                """var layout = {"barcornerradius":6};""" |> chartGeneratedContains chart
            finally
                CultureInfo.CurrentCulture <- previous)
        testCase "histogram uses the same bar radius schema" (fun () ->
            let chart = roundedHistogram ()
            """var data = [{"type":"histogram","x":[1,2,2,3],"marker":{"cornerradius":4,"pattern":{}}}];"""
            |> chartGeneratedContains chart
            """var layout = {"barcornerradius":"25%"};""" |> chartGeneratedContains chart)
        testCase "chart marker styling keeps the old integer path and accepts the typed override" (fun () ->
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"pattern":{},"cornerradius":8}}];"""
            |> chartGeneratedContains (legacyColumnMarker ())
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"pattern":{},"cornerradius":"17.5%"}}];"""
            |> chartGeneratedContains (overriddenColumnMarker ()))
        testCase "trace marker styling forwards the typed radius" (fun () ->
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"pattern":{},"cornerradius":5}}];"""
            |> chartGeneratedContains (traceStyledColumn ()))
        testCase "treemap still accepts the integer radius" (fun () ->
            """var data = [{"type":"treemap","parents":["","Root"],"labels":["Root","Child"],"marker":{"line":{},"pattern":{},"cornerradius":8}}];"""
            |> chartGeneratedContains (legacyTreemap ()))
        testCase "bar radius only rounds bars and histograms in a mixed chart" (fun () ->
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"pattern":{},"cornerradius":"25%"}},{"type":"histogram","x":[1,2,2,3],"marker":{"pattern":{},"cornerradius":"25%"}},{"type":"treemap","parents":["","Root"],"labels":["Root","Child"],"marker":{"line":{},"pattern":{},"cornerradius":8}},{"type":"scatter","mode":"markers","x":[1,2],"y":[3,4],"marker":{},"line":{}}];"""
            |> chartGeneratedContains (mixedBarRadius ()))
        testCase "trace styling selects the supported radius without dropping other marker styles" (fun () ->
            """var data = [{"type":"bar","x":["A","B"],"y":[2,3],"orientation":"v","marker":{"pattern":{},"color":"red","cornerradius":4}},{"type":"histogram","x":[1,2,2,3],"marker":{"pattern":{},"color":"red","cornerradius":4}},{"type":"treemap","parents":["","Root"],"labels":["Root","Child"],"marker":{"line":{},"pattern":{},"cornerradius":6,"color":"red"}},{"type":"scatter","mode":"markers","x":[1,2],"y":[3,4],"marker":{"color":"red"},"line":{}}];"""
            |> chartGeneratedContains (mixedRadiiAndColor ()))
        testCase "an unsupported radius does not add an empty marker" (fun () ->
            """var data = [{"type":"sankey","node":{"label":["A","B"],"line":{}},"link":{"line":{},"source":[0],"target":[1],"value":[2]}}];"""
            |> chartGeneratedContains (barRadiusOnSankey ()))
        testCase "radius is omitted when not provided" (fun () ->
            let chart = column ()
            for render in [ GenericChart.toChartHTML; GenericChart.toEmbeddedHTML ] do
                let html = render chart
                Expect.isNull ((section "layout" html).["barcornerradius"]) "No default is emitted"
                let marker = (section "data" html).[0].["marker"]
                if not (isNull marker) then Expect.isNull (marker.["cornerradius"]) "No marker radius is emitted")
        testCase "Cartesian candidates survive categorical, axis style, and chart helper paths" (fun () ->
            """var layout = {"xaxis":{"type":"category","autotickangles":[30.5,0.0,-45.25],"categoryorder":"trace"},"yaxis":{"autotickangles":[30.5,0.0,-45.25]}};"""
            |> chartGeneratedContains (cartesianAngles ())
            """var layout = {"xaxis":{"title":{},"autotickangles":[30.5,0.0,-45.25]},"yaxis":{"title":{},"autotickangles":[30.5,0.0,-45.25]}};"""
            |> chartGeneratedContains (cartesianAnglesStyles ()))
        testCase "polar candidates target radial axis, not angular axis" (fun () ->
            """var layout = {"polar":{"radialaxis":{"autotickangles":[30.5,0.0,-45.25]},"angularaxis":{}}};"""
            |> chartGeneratedContains (polarAngles ())
            """var layout = {"polar":{"radialaxis":{"autotickangles":[30.5,0.0,-45.25]}}};"""
            |> chartGeneratedContains (polarAnglesStyle ()))
        testCase "both renderers can use Cartesian angles from a single-use sequence" (fun () ->
            """var layout = {"xaxis":{"title":{},"autotickangles":[30.5,0.0,-45.25]}};"""
            |> chartGeneratedContains (singleUseCartesianAngles ()))
        testCase "both renderers can use radial angles from a single-use sequence" (fun () ->
            """var layout = {"polar":{"radialaxis":{"autotickangles":[30.5,0.0,-45.25]}}};"""
            |> chartGeneratedContains (singleUseRadialAngles ()))
        testCase "axis candidates are omitted when not provided" (fun () ->
            let chart = column () |> Chart.withXAxisStyle(TitleText = "Category")
            for render in [ GenericChart.toChartHTML; GenericChart.toEmbeddedHTML ] do
                Expect.isNull ((section "layout" (render chart)).["xaxis"].["autotickangles"]) "Let Plotly choose the defaults")
        testCase "Sankey convenience emits per-link hover colors" (fun () ->
            """var data = [{"type":"sankey","node":{"label":["A","B","C"],"line":{}},"link":{"line":{},"source":[0,1],"target":[2,2],"value":[2,3],"hovercolor":["rgba(255, 0, 0, 1.0)","rgba(0, 0, 255, 1.0)"]}}];"""
            |> chartGeneratedContains (sankeyWithHoverColor ()))
        testCase "SankeyLinks.init emits per-link hover colors on the object overload" (fun () ->
            """var data = [{"type":"sankey","node":{"label":["A","B","C"]},"link":{"source":[0,1],"target":[2,2],"value":[2,3],"hovercolor":["rgba(255, 0, 0, 1.0)","rgba(0, 0, 255, 1.0)"]}}];"""
            |> chartGeneratedContains (sankeyWithInitialLinkObject ()))
        testCase "SankeyLinks.style changes a nested hover color to a scalar" (fun () ->
            """var data = [{"type":"sankey","node":{"label":["A","B","C"]},"link":{"source":[0,1],"target":[2,2],"value":[2,3],"hovercolor":"rgba(255, 215, 0, 1.0)"}}];"""
            |> chartGeneratedContains (sankeyWithLinkObject ()))
        testCase "Sankey omission retains Plotly's default hover behavior" (fun () ->
            let chart = sankeyWithoutHoverColor ()
            for render in [ GenericChart.toChartHTML; GenericChart.toEmbeddedHTML ] do
                let link = (section "data" (render chart)).[0].["link"]
                Expect.isNull (link.["hovercolor"]) "Do not synthesize a hover color")
    ]
