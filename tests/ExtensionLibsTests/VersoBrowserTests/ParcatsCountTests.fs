module Plotly.NET.Verso.BrowserTests.ParcatsCountTests

open Expecto
open Plotly.NET
open Plotly.NET.LayoutObjects
open Plotly.NET.TraceObjects
open PuppeteerSharp
open BrowserHarness

let private chart () =
    // Upstream parcats_hoveron_color mock (#6944). For One=1, color 0 represents rows 0,1,6,8.
    let dims = [
        Dimension.initParallel(Label = "One", Values = [ 1; 1; 2; 1; 2; 1; 1; 2; 1 ])
        Dimension.initParallel(Label = "Two", Values = [ "A"; "B"; "A"; "B"; "C"; "C"; "A"; "B"; "C" ])
        Dimension.initParallel(Label = "Three", Values = List.replicate 9 11)
    ]
    let line = Line()
    line.SetProperty("color", [ 0; 0; 1; 1; 0; 1; 0; 0; 0 ])
    line.SetProperty("shape", "hspline")
    let trace = TraceDomain.initParallelCategories (TraceDomainStyle.ParallelCategories(Dimensions = dims, Line = line, BundleColors = false))
    trace.SetProperty("hoveron", "color")
    trace.SetProperty("hoverinfo", "count+probability")
    trace
    |> GenericChart.ofTraceObject false
    |> Chart.withSize(592., 602.)

[<Tests>]
let tests =
    testCaseAsync "parallel categories color hover displays the count of that color in the category (#6944)" (
        run "2.31-parcats-color-count" rejectNetwork false (fun session -> task {
            use! _script = session.Page.AddScriptTagAsync(AddTagOptions(Content = plotlySource.Value))
            let! corner = session.Page.EvaluateFunctionAsync<float[]>(
                """async json => {
                    const {data, layout} = JSON.parse(json);
                    const gd = document.body.appendChild(document.createElement('div'));
                    gd.id = 'parcats-figure';
                    await Plotly.newPlot(gd, data, layout);
                    const dimension = [...gd.querySelectorAll('.dimension')]
                        .find(node => node.querySelector('.dimlabel')?.textContent === 'One');
                    const category = [...dimension.querySelectorAll('.category')]
                        .find(node => node.querySelector('.catlabel')?.textContent === '1');
                    // Color 0 is gray. The two gray bands in this category belong to the same group.
                    const band = [...category.querySelectorAll('rect.bandrect')]
                        .find(node => getComputedStyle(node).fill === 'rgb(220, 220, 220)');
                    const {left, top, width, height} = band.getBoundingClientRect();
                    return [left + width / 2, top + height / 2];
                }""", [| box (GenericChart.toFigureJson (chart ())) |])
            do! session.Page.Mouse.MoveAsync(decimal corner[0], decimal corner[1])
            use! _hover = session.Page.WaitForFunctionAsync("() => document.querySelector('#parcats-figure .hoverlayer').textContent.includes('Count:')")
            let! label = session.Page.EvaluateFunctionAsync<string>(
                """() => document.querySelector('#parcats-figure .hoverlayer').textContent.match(/Count:\s*(\d+)/)[1]""")
            Expect.equal label "4" "The color band has four rows; the old label incorrectly showed all nine rows"
        }))
