(**
---
title: Fonts
category: Chart Layout
categoryindex: 2
index: 13
---
*)

(*** hide ***)

(*** condition: prepare ***)
#r "nuget: Newtonsoft.JSON, 13.0.3"
#r "nuget: DynamicObj, 8.0.0"
#r "nuget: Giraffe.ViewEngine, 1.4.0"
#r "../../src/Plotly.NET/bin/Release/netstandard2.0/Plotly.NET.dll"

Plotly.NET.Defaults.DefaultDisplayOptions <-
    Plotly.NET.DisplayOptions.init (PlotlyJSReference = Plotly.NET.PlotlyJSReference.NoReference)

(**
# Fonts

Plotly.js 2.32.0 supports font weight on layout fonts, titles, and supported trace text.
Use the same `Font` objects you pass to chart APIs today. The fluent setters update
that `Font` and return it; construct a new font if other charts should not see the change.

## Weight

Choose `Normal` or `Bold`. Here the title uses a single weight and the SVG scatter
uses one weight per label. The array follows the order of the points.
*)

open Plotly.NET

let labelChart (text: string list) (font: Font) =
    Chart.Scatter(
        x = [ 1 .. text.Length ], y = [ for _ in text -> 1 ], mode = StyleParam.Mode.Text,
        MultiText = text, UseDefaults = false)
    |> fun chart -> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = font)) chart

let labelFont () = Font.init(Family = StyleParam.FontFamily.Arial, Size = 20., Color = Color.fromString "purple")

let weights =
    labelFont().WithWeights [ StyleParam.FontWeight.Normal; StyleParam.FontWeight.Bold ]

let weightedChart =
    labelChart [ "Normal weight"; "Bold weight" ] weights
    |> Chart.withTitle("Bold title", TitleFont = labelFont().WithWeight StyleParam.FontWeight.Bold)
    |> Chart.withSize(560, 320)

(*** hide ***)
weightedChart |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
Layout fonts and titles take scalar weights. Use the plural setter only where the
Plotly.js schema supports per-point values, such as `scatter.textfont`. Calling
`WithWeight` after `WithWeights` replaces the list with a scalar. If you call neither,
Plotly.NET leaves `weight` out and Plotly.js picks its default.

`WithWeightSource` writes the `weightsrc` reference on fonts that support Chart Studio
sources. It does not fetch data, and it is not necessary for a local array.

C# uses the same fluent calls, for example
`new Font().WithWeight(StyleParam.FontWeight.Bold)` or
`new Font().WithWeights(new[] { StyleParam.FontWeight.Normal, StyleParam.FontWeight.Bold })`.
*)

(**
### Numeric and mixed weights

Plotly.js 2.33.0 also accepts integers from 1 to 1000 on fonts that support numeric
weight. `WithNumericWeight` sets a scalar; `WithNumericWeights` sets a sequence of
integers. Use `WithWeightValues` to mix integers with the existing named weights.
These calls reject out-of-range values before changing the font.
*)

let numericChart =
    let mixed =
        labelFont().WithWeightValues [
            StyleParam.FontWeightValue.Numeric 400
            StyleParam.FontWeightValue.Named StyleParam.FontWeight.Bold
            StyleParam.FontWeightValue.Numeric 537
        ]
    labelChart [ "Numeric 400"; "Named bold"; "Numeric 537" ] mixed
    |> Chart.withTitle("Numeric title", TitleFont = labelFont().WithNumericWeight(537))
    |> Chart.withSize(650, 320)

(*** hide ***)
numericChart |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
`scatter3d.textfont` supports numeric arrays. `scattergl.textfont` and
`scatterpolargl.textfont` still specify `normal` and `bold`, not numeric weights;
an array reaching the GL renderer may be reduced to those two weights. The Mapbox
trace and symbol-layer text fonts take scalar weights and map them to weights
available for supported families, such as Metropolis or Open Sans. They do not
use arbitrary CSS weights. Font availability also affects how SVG renders a weight.

From C#, call `font.WithNumericWeight(537)`, `font.WithNumericWeights(new[] { 400, 537 })`,
or pass values created with `StyleParam.FontWeightValue.NewNamed` and
`StyleParam.FontWeightValue.NewNumeric` to `WithWeightValues`.
*)

(**
## Style

Use `Normal` or `Italic`. Style can be combined with weight.
*)

let styleChart =
    labelChart [ "Normal style"; "Italic style" ]
        (labelFont().WithWeight(StyleParam.FontWeight.Normal).WithStyles [ StyleParam.FontStyle.Normal; StyleParam.FontStyle.Italic ])
    |> Chart.withTitle("Italic title", TitleFont = labelFont().WithStyle StyleParam.FontStyle.Italic)
    |> Chart.withSize(560., 320.)

(*** hide ***)
styleChart |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
`WithStyle` sets one value and `WithStyles` sets a sequence in a font that accepts a per-point array.
`WithStyleSource` writes an explicit Chart Studio `stylesrc` reference where supported.
Omitting all three does not change the font or its Chart Studio reference.
*)

(**
## Variant

An SVG scatter can use all six variants shown below. A font may synthesize variants or lack particular glyph forms; the setting does not install a font.
*)

let variantChart =
    labelChart [ "normal glyphs"; "small caps"; "all small caps"; "all petite caps"; "petite caps"; "unicase" ]
        (labelFont().WithWeight(StyleParam.FontWeight.Normal).WithVariants [ StyleParam.FontVariant.Normal; StyleParam.FontVariant.SmallCaps; StyleParam.FontVariant.AllSmallCaps; StyleParam.FontVariant.AllPetiteCaps; StyleParam.FontVariant.PetiteCaps; StyleParam.FontVariant.Unicase ])
    |> Chart.withTitle("small caps title", TitleFont = labelFont().WithVariant StyleParam.FontVariant.SmallCaps)
    |> Chart.withSize(860., 320.)

(*** hide ***)
variantChart |> GenericChart.toChartHTML
(*** include-it-raw ***)

(**
`WithVariant` sets one value and `WithVariants` sets a sequence in a font that accepts a per-point array.
`WithVariantSource` writes an explicit Chart Studio `variantsrc` reference where supported.
On `scatter3d.textfont`, `scattergl.textfont` and `scatterpolargl.textfont`, use only `Normal` or `SmallCaps`. Neither `scattermapbox.textfont` nor `layout.mapbox.layers[].symbol.textfont` supports a variant. That restriction is on those exact font objects, not all fonts in a GL or map chart.
*)

(**
## One font family per 3D label

A scalar family can be a fallback list, such as `Custom "Arial, sans-serif"`.
A sequence passed to `WithFamilies` is different: `scatter3d.textfont` uses one
family string per point. Each entry can itself be a fallback list. Use this setter
only where the schema allows a family array. An explicit `WithFamilySource`
sets `familysrc` on supported fonts without loading Chart Studio data.
*)

let familyChart =
    let font = labelFont().WithFamilies [ StyleParam.FontFamily.Arial; StyleParam.FontFamily.Custom "monospace" ]
    Chart.Scatter3D(
        x = [ 1; 2 ], y = [ 1; 2 ], z = [ 1; 2 ], mode = StyleParam.Mode.Text,
        MultiText = [ "Arial label"; "Monospace label" ], UseDefaults = false)
    |> fun chart -> GenericChart.mapTrace (TraceStyle.TextLabel<string, Trace>(TextFont = font)) chart
    |> Chart.withSize(560., 420.)

(*** hide ***)
familyChart |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Text shadows

Use a CSS `text-shadow` string, `none`, or `auto` for a contrasting shadow. A comma-separated CSS shadow list is one scalar; use `WithShadows` for a different value per point. The default is `auto` on `parcats.tickfont`, `parcoords.tickfont` and `sankey.textfont`, otherwise `none`.

`WithShadowSource` writes an explicit `shadowsrc` reference in contexts that support it.
C# callers use the same fluent methods. A scalar call replaces an earlier array and vice versa.
The three SVG-only font fields are not available on `scatter3d.textfont`,
`scattergl.textfont`, `scatterpolargl.textfont`, `scattermapbox.textfont` or
`layout.mapbox.layers[].symbol.textfont`. This does not restrict SVG titles or
hover labels elsewhere on those figures.
*)

let shadowedLabels =
    labelChart [ "No shadow"; "Red shadow"; "Contrast shadow" ]
        (labelFont().WithVariant(StyleParam.FontVariant.SmallCaps).WithShadows [ "none"; "1px 2px 3px red"; "auto" ])
    |> Chart.withTitle("Title with two shadows", TitleFont = labelFont().WithShadow("1px 2px 3px red, 0px 0px 2px blue"))
    |> Chart.withSize(650, 320)

(*** hide ***)
shadowedLabels |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Decoration lines

Use `WithLinePosition` to set one decoration. `UnderOverThrough` draws all three lines on the same label; it is not an array. Use `WithLinePositions` to decorate different labels. `None` draws no line.

`WithLinePositionSource` writes an explicit `linepositionsrc` reference in contexts that support it.
C# callers use the same fluent methods. A scalar call replaces an earlier array and vice versa.

*)

let decoratedLabels =
    labelChart [ "No line"; "Under"; "Over"; "Through"; "Under and over"; "Under and through"; "Over and through"; "All lines" ]
        (labelFont().WithVariant(StyleParam.FontVariant.SmallCaps).WithLinePositions [ StyleParam.FontLinePosition.None; StyleParam.FontLinePosition.Under; StyleParam.FontLinePosition.Over; StyleParam.FontLinePosition.Through; StyleParam.FontLinePosition.UnderOver; StyleParam.FontLinePosition.UnderThrough; StyleParam.FontLinePosition.OverThrough; StyleParam.FontLinePosition.UnderOverThrough ])
    |> Chart.withTitle("Title with all lines", TitleFont = labelFont().WithLinePosition(StyleParam.FontLinePosition.UnderOverThrough))
    |> Chart.withSize(900, 320)

(*** hide ***)
decoratedLabels |> GenericChart.toChartHTML
(*** include-it-raw ***)


(**
## Text case

Use `WithTextCase` or `WithTextCases` to transform SVG text at display time. `WordCaps` uses CSS `capitalize`. `Upper` and `Lower` set uppercase and lowercase. The original strings and font variant are not changed.

`WithTextCaseSource` writes an explicit `textcasesrc` reference in contexts that support it.
C# callers use the same fluent methods. A scalar call replaces an earlier array and vice versa.

*)

let transformedLabels =
    labelChart [ "MiXeD original"; "two words"; "Make Upper"; "Make Lower" ]
        (labelFont().WithVariant(StyleParam.FontVariant.SmallCaps).WithTextCases [ StyleParam.FontTextCase.Normal; StyleParam.FontTextCase.WordCaps; StyleParam.FontTextCase.Upper; StyleParam.FontTextCase.Lower ])
    |> Chart.withTitle("Mixed Case Title", TitleFont = labelFont().WithTextCase(StyleParam.FontTextCase.Upper))
    |> Chart.withSize(650, 320)

(*** hide ***)
transformedLabels |> GenericChart.toChartHTML
(*** include-it-raw ***)
