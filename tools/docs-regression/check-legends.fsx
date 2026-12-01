#r "DynamicObj.dll"
#r "Fable.Core.dll"
#r "Giraffe.ViewEngine.dll"
#r "Newtonsoft.Json.dll"
#r "Plotly.NET.dll"
#r "Plotly.NET.Verso.dll"
#r "PuppeteerSharp.dll"
#r "Expecto.dll"
#r "FSharpTestBase.dll"
#r "VersoBrowserTests.dll"

open System
open System.IO
open System.Net
open System.Text.Json
open System.Threading.Tasks
open Plotly.NET
open Plotly.NET.Verso.BrowserTests.BrowserHarness
open PuppeteerSharp

let output = fsi.CommandLineArgs.[1]
let site = Path.Combine(output, "site")
let origin = "https://plotly-docs.invalid"
let path = "/chart-layout/legends.html"
let cdn version = $"https://cdn.plot.ly/plotly-{version}.min.js"
let legacyVersion = "2.23.0"
let legacyScript = File.ReadAllText(Path.Combine(output, $"plotly-{legacyVersion}.min.js"))
let version = Globals.PLOTLYJS_VERSION
let html = File.ReadAllText(Path.Combine(site, "chart-layout", "legends.html"))
let assets =
    Directory.EnumerateFiles(Path.Combine(site, "content"), "*", SearchOption.AllDirectories)
    |> Seq.choose (fun file ->
        match Path.GetExtension file with
        | ".css" -> Some (file, "text/css")
        | ".js" -> Some (file, "application/javascript")
        | _ -> None)
    |> Seq.map (fun (file, mime) -> origin + "/" + Path.GetRelativePath(site, file).Replace('\\', '/'), (file, mime))
    |> Map.ofSeq

// Keep generated HTML and script order unchanged. Only fulfill each Plotly URL
// with its own pinned bytes, and serve the local fsdocs CSS/JS.
let route (req: IRequest) =
    let serve mime body = req.RespondAsync(ResponseData(Status = HttpStatusCode.OK, ContentType = mime, Body = body))
    match req.Url with
    | url when url = origin + path -> serve "text/html" html
    | url when url = cdn version -> respondWithPlotly req
    | url when url = cdn legacyVersion -> serve "application/javascript" legacyScript
    | url when url.StartsWith("data:") || url.StartsWith("blob:") -> req.ContinueAsync()
    | url ->
        match Map.tryFind (Uri(url).GetLeftPart(UriPartial.Path)) assets with
        | Some (file, mime) -> serve mime (File.ReadAllText file)
        | None -> req.RespondAsync(ResponseData(Status = HttpStatusCode.NoContent))

let observeNewPlot = """() => {
    window.plotVersions = new Map();
    let plotly;
    Object.defineProperty(window, 'Plotly', {
        configurable: true,
        get: () => plotly,
        set: value => {
            plotly = value;
            const newPlot = value.newPlot;
            value.newPlot = function (target, ...args) {
                window.plotVersions.set(typeof target === 'string' ? target : target.id, value.version);
                return newPlot.call(this, target, ...args);
            };
        }
    });
}"""

let require message condition = if not condition then failwith message
let readArray (json: JsonElement) (name: string) f =
    json.GetProperty(name).EnumerateArray() |> Seq.map f |> Seq.toArray

run "docs-legends" rejectNetwork false (fun session -> task {
    use! page = session.Page.Browser.NewPageAsync()
    page.DefaultTimeout <- 20000
    do! page.SetViewportAsync(ViewPortOptions(Width = 1440, Height = 1000))
    page.AddRequestInterceptor(Func<IRequest, Task>(route))
    do! page.SetRequestInterceptionAsync(true)
    let! _ = page.EvaluateFunctionOnNewDocumentAsync(observeNewPlot)
    let! _ = page.GoToAsync(origin + path)
    let! _ = page.WaitForFunctionAsync("""() => [...document.querySelectorAll('.js-plotly-plot')]
        .some(g => g.data?.[0]?.name === 'Primary' && g.querySelector('.legend2 .legend2text'))""")

    // Also find the legacy chart on the pre-fix page, where it was inline.
    let legacy = page.Frames |> Seq.tryFind (fun f -> f.Url = "about:srcdoc") |> Option.defaultValue page.MainFrame
    let! _ = legacy.WaitForFunctionAsync(
        """() => [...document.querySelectorAll('.js-plotly-plot')]
            .some(g => g.querySelector('.legendtitletext')?.textContent === 'Legend 1' && g.querySelector('.legend2titletext'))""",
        WaitForFunctionOptions(Timeout = 20000))
    let! old = legacy.EvaluateFunctionAsync<string>("""() => {
        const plot = [...document.querySelectorAll('.js-plotly-plot')]
            .find(g => g.querySelector('.legendtitletext')?.textContent === 'Legend 1');
        const titles = ['.legendtitletext', '.legend2titletext'].map(s => plot.querySelector(s).textContent);
        const entries = ['.legend .legendtext', '.legend2 .legend2text'].map(s => plot.querySelector(s)?.textContent);
        return JSON.stringify({titles, entries, runtimeAtNewPlot: window.plotVersions.get(plot.id), frameUrl: location.href});
    }""")
    do! page.ScreenshotAsync(Path.Combine(output, "legends.png"), ScreenshotOptions(FullPage = true))
    let! current = page.EvaluateFunctionAsync<string>("""async () => {
        const plot = [...document.querySelectorAll('.js-plotly-plot')].find(g => g.data?.[0]?.name === 'Primary');
        const legends = ['legend', 'legend2'];
        const values = layout => legends.map(k => layout[k]?.indentation ?? null);
        const x = () => legends.map(k => Number(plot.querySelector(`.${k} .${k}text`).getAttribute('x')));
        const result = {runtimeAtNewPlot: window.plotVersions.get(plot.id), input: values(plot.layout),
            coerced: values(plot._fullLayout), svgX: x()};
        await Plotly.relayout(plot, {'legend.indentation': 0, 'legend2.indentation': 0});
        result.zeroX = x();
        result.shift = result.svgX.map((value, i) => value - result.zeroX[i]);
        return JSON.stringify(result);
    }""")
    File.WriteAllText(Path.Combine(output, "legend-page.json"), $"{{\"legacy\":{old},\"indentation\":{current}}}\n")
    printfn "Legacy: %s\nIndentation: %s" old current

    use oldJson = JsonDocument.Parse(old)
    let oldChart = oldJson.RootElement
    let text (x: JsonElement) = x.GetString()
    require "Both historical legend titles must be visible" (readArray oldChart "titles" text = [| "Legend 1"; "Legend 2" |])
    require "Both historical legend entries must be visible" (readArray oldChart "entries" text |> Array.forall (String.IsNullOrWhiteSpace >> not))
    require $"Historical chart must render on {legacyVersion}" (oldChart.GetProperty("runtimeAtNewPlot").GetString() = legacyVersion)

    use newJson = JsonDocument.Parse(current)
    let newChart = newJson.RootElement
    let actual = newChart.GetProperty("runtimeAtNewPlot").GetString()
    require $"Indentation example must render on {version}, got {actual}" (actual = version)
    let wanted = [| 12.5; -15.0 |]
    let number (x: JsonElement) = x.GetDouble()
    require "Requested indentation must survive Plotly defaults" (readArray newChart "input" number = wanted && readArray newChart "coerced" number = wanted)
    let shifts = readArray newChart "shift" number
    let measured = String.Join(", ", shifts)
    require $"Expected rendered legend shifts from zero of +12.5 and -15 px, got {measured}"
        (Array.forall2 (fun got expected -> abs (got - expected) < 0.05) shifts wanted)
}) |> Async.RunSynchronously
