module CoreTests.UpstreamFeatures.PlotlyJS_2_32_TitleStandoff

open Expecto
open TestUtils.HtmlCodegen
open PlotlyJS_2_32_TitleStandoff_TestCharts

[<Tests>]
let tests =
    testList "Plotly.js 2.32 axis title standoff" [
        testCase "Existing title APIs preserve line breaks and explicit zero standoff" (fun () ->
            // Bottom/right, then top/left, each with one or two lines and zero or positive standoff.
            """var layout = {"xaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"bottom"},"yaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"right"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff false false 0)
            """var layout = {"xaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"bottom"},"yaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"right"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff false false 24)
            """var layout = {"xaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"bottom"},"yaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"right"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff false true 0)
            """var layout = {"xaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"bottom"},"yaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"right"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff false true 24)

            """var layout = {"xaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"top"},"yaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"left"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff true false 0)
            """var layout = {"xaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"top"},"yaxis":{"title":{"text":"Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"left"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff true false 24)
            """var layout = {"xaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"top"},"yaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":0},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"left"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff true true 0)
            """var layout = {"xaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"top"},"yaxis":{"title":{"text":"Measured<br>Measured","font":{"family":"Arial","size":24.0},"standoff":24},"tickmode":"array","tickvals":[200,300,400,500],"ticks":"outside","tickfont":{"family":"Arial","size":12.0},"side":"left"},"margin":{"l":115,"r":115,"t":115,"b":115},"width":600,"height":480};"""
            |> chartGeneratedContains (titleStandoff true true 24))
    ]
