# Plotly.NET parity for plotly.js 2.32.0

**Incremental base:** `feat/plotlyjs-2.31.1`, commit `3d261c3a906895723730085827176b25305d560c`, tree `de3bcb4a3463551848e119b9cd95805c18a30d0d`. The positive independent 2.31.1 verdict and live fork ref matched at admission. Build only on this base in `feat/plotlyjs-2.32.0`; the [2.31 parity plan](PlotlyJS_2_31_Parity.md) is history, not evidence for 2.32.0.

## Release and tagged schema

The published 2.32.0 release has one addition (font weight, style and variant, #6956) and two Cartesian axis fixes (#6967 and #6970).[1] An exact `git ls-remote --tags` query for `refs/tags/v2.32.*` returned only `v2.32.0` (tag object `157533275240862bcd33ef6423e3e72c3598d851`, peeled commit `d9308bd2be1dd129281e61c27a55599d6571cf9f`). No intervening patch release to skip.

Recursive comparison of the two `dist/plot-schema.json` files found **1,216** changed paths (new properties counted as one object; sequences compared as values). The old/new SHA-256 values were `4a71ac053e6e6351937c328593c6b7dcd3dd50f6d5939a938a4d14e9e5245b6d` / `f01f057f8515e772e460a14da2c028dca9979ef6949b3c37dbbba4b80589d794`.[5][6] Count schema paths, including aliases/deprecated entries, not distinct .NET methods:

| Tagged change | Reach and constraints |
|---|---|
| `weight`, `style` | 322 paths each; `normal` / `bold` and `normal` / `italic`, respectively. No numeric weights at this tag.[6] |
| `variant` | 320 paths. At 317 the values are `normal`, `small-caps`, `all-small-caps`, `all-petite-caps`, `petite-caps`, `unicase`. **Only** `normal` / `small-caps` at `scatter3d.textfont`, `scattergl.textfont`, `scatterpolargl.textfont`. **No `variant`** at `scattermapbox.textfont` or `layout.mapbox.layers[].symbol.textfont` (both have scalar weight and style). These exceptions are about these exact objects, not all fonts anywhere on those traces.[6] |
| Per-point values and Chart Studio source keys | For each of weight/style/variant, 84 locations have `arrayOk: true` and 83 have a corresponding `weightsrc` / `stylesrc` / `variantsrc`; the deprecated `pie._deprecated.titlefont` is array-enabled without the `*src` additions. `layout.font` is scalar. Source strings reference data in Chart Studio, not glyph styles, URLs to fetch, or the font-family CSS fallback list.[6] |
| `scatter3d.textfont` | `family.arrayOk` changes **false → true**. `familysrc` and the font-object description are new. Distinguish one family per point from a single family/fallback string.[5][6] |

Implementation and review should independently regenerate the audit. The coordinator's full path list and upstream fix filenames are in local evidence `tests/VersoTests/artifacts/coord-2.32.0/tagged-audit.json`; evidence alone does not exercise the library.

## Commit sequence and shared API contract

Keep the series linear. Each feature includes its own real chart fixture, F# and ordinary C# tests, docs and browser coverage; do not defer the tests to a rollup. Use small red/green steps. Keep the former `Font()` / `Font.init(?Family,?Size,?Color)` / `Font.style(...)` and all chart/wrapper signatures, parameter names, defaults and existing union cases. New methods are additive instance members on the existing **`Plotly.NET.Font`**, return the same `Font`, and modify only the named key. They are accessible to F# and C# through existing layout, trace, annotation, axis, etc. APIs that accept a `Font`; do not add optional arguments to existing methods or blanket-set fonts on every trace. Test the actual chart path, not just `Font.ToString()`.

1. [x] **Official bundle, notices and pins.** Ship only `plotly-2.32.0.min.js` and matching license/third-party notices. The official tag, CDN and npm package gave the same 3,632,287 bytes, SHA-256 `0a17719a72751704861215da0e5c5cdb3f9a8d50eff5cb84cb6f8b80786682b0`.[7][8][9]
   - Tagged and npm MIT license SHA-256 `67a26cf80f03ff388f26945dfc1f6caed1a0746ff43871190339b3aee49b94bb`; the npm root license alone does not replace the additional notices distributed with the .NET resource.[9][10] Check core and test project embedded script **and notice** bytes, runtime header, `Globals.PLOTLYJS_VERSION`, default CDN and `Full` offline HTML, exact-version browser assertions, README, AGENTS.md, docs `_head.html`, live config/locale and encoded-array examples, unreleased notes. Preserve historical release notes, plans and the intentional 2.23.0 legend iframe. Do not change .NET package versions, CI or build targets. Include this plan and mark progress against measured results.
   - Re-fetching the tagged schemas reproduced 1,216 changes, and all three official sources matched byte for byte. Runtime resource and CDN tests both failed against 2.31.1 before updating the pins. The tagged MIT text matches the sidecar prefix; all ten existing third-party notice blocks are retained.
2. [x] **Font weight.** New `StyleParam.FontWeight` (`Normal`, `Bold`). `Font.WithWeight(FontWeight)`, `WithWeights(seq<FontWeight>)`, `WithWeightSource(string)` → scalar/list `weight`, optional explicit `weightsrc`. Never emit a default when omitted. Use an existing layout title/annotation or legend route for a scalar and an SVG `scatter.textfont` with distinct point labels for an array. Assert actual computed weight alongside normal controls; do not equate CSS computed weight with the wire string. Start `docs/chart-layout/fonts.fsx` (Chart Layout, index 13).
   - The legacy assembly does not compile `WithWeight`; chart tests cover bidirectional replacement and retain family, color and size. Chromium compares the title and two SVG labels.
3. [x] **Font style.** New `StyleParam.FontStyle` (`Normal`, `Italic`); `Font.WithStyle`, `WithStyles`, `WithStyleSource` on the same pattern for `style`/`stylesrc`. Show a scalar and per-point italic setting on real text and verify computed style. Chaining with weight or the old font family, size and color must preserve them.
4. [x] **Font variant.** New `StyleParam.FontVariant` (`Normal`, `SmallCaps`, `AllSmallCaps`, `AllPetiteCaps`, `PetiteCaps`, `Unicase`), `Font.WithVariant`, `WithVariants`, `WithVariantSource` → `variant`/`variantsrc`. Test all six exact spellings on a full-capability SVG context; show a visible caps choice with lower/mixed-case text. Include valid restricted-WebGL and scalar-only Mapbox fixtures/controls without introducing a map service dependency. Verify the tag-specific limitations above from the actual runtime schema and distinguish schema acceptance from a real glyph/render assertion. Document these restrictions at the API and in the example; no universal Mapbox/GL font promise.[2][6]
5. [x] **Per-point scatter3d font families.** `Font.WithFamilies(seq<StyleParam.FontFamily>)` writes an ordered string array to `family` using the existing family conversion (including `Custom`); `WithFamilySource(string)` sets only `familysrc`. Use a labeled 3D scatter with two distinct families; exercise F# and C#, the scalar family control, `Plotly.newPlot` and the actual resolved per-point values. Do not describe coercion as proof of a glyph raster if not measured. Treat the new description as documentation, not an extra API.
6. [x] **Automatic tick angles on divided and boundary axes (#6967).** Runtime-only; use the existing `LinearAxis` `TicksOn`, `ShowDividers` and `AutoTickAngles`. Test **both** `tickson="boundaries"` and a real multicategory axis with `showdividers=true` (isolate each condition). Reuse the upstream cases and the repo's 2.29 category fixtures where applicable. Read the rotations of actual SVG tick labels at controlled widths/ranges, before/after relayout where applicable, and retain a no-overlap or explicit-angle control. Compare identical drawings on 2.31.1 vs the embedded 2.32.0; the upstream overlapping case changed from 90° to about 30°, not a new wire property.[3][11] Include a concise runnable illustration in `docs/chart-layout/axis-styling.fsx`.
7. [x] **Multiline axis-title standoff (#6970).** Runtime-only; use existing title/axis calls. Base the reproducer on the tagged `axis-title-standoff` / `zz-axis_title_standoff0` cases. For identical data, dimensions and fonts, measure nearest title line versus tick-label edge on the actual page, with one/two lines, zero and an explicit positive standoff; exercise opposite sides (bottom/right vs top/left). Record the old/new geometry and tolerant relational assertions; a `layout.xaxis.title.standoff` value or screenshot by itself cannot show correct positioning.[4][12] Extend the axis docs and close the implementation checklist with real results.

Scalar/plural methods write **the same value key**: the last explicit call replaces the earlier scalar/array, preserving order and unrelated properties; string values are not serialized as F# union objects. A source setter neither synthesizes source refs on omission nor resolves or authenticates to Chart Studio. Do not infer `arrayOk` or `*src` support at a parent from another font: a reusable low-level `Font` has no parent context. Document which routes accept arrays and six variants, demonstrate only supported combinations, and add negative schema controls. Preserve chart data order, untouched traces/fonts and all old omissions. Do not bake a future weight representation, unrelated CSS properties, MapLibre or a new rendering backend into this minor.

## Observed implementation results

Staged-tree clean FAKE results through the tick-angle slice (each also has two
inherited image-export skips):

| Slice | Commit | Passed |
|---|---|---:|
| Runtime and pins | `d761eeb8214c` | 1222 |
| Weight | `e2e04c6e0648` | 1226 |
| Style | `57cf2eef61e1` | 1230 |
| Variant | `51c58feb7e43` | 1235 |
| Scatter3d families | `b23e71fc9851` | 1238 |
| Automatic tick rotation | `df34beb23e6c` | 1241 |

Chromium measured SVG weight `400`/`700`, normal/italic and all six variants
against the submitted labels. The fonts browser suite also checks the actual
GL and Mapbox variant schema controls, resolved scatter3d families, and the
nonempty changed glyph raster against an otherwise identical scalar family.

In the tagged controls, both boundary ticks and dividers went from 90° to 30°
with overlap. No-overlap stayed 0° and explicit 45° took precedence on both
runtimes. For the multiline title with zero standoff, bottom/right gaps went
from about 25.5/24.5 pixels to near zero; top/left gaps went from about 10.3
pixels to 1.9 pixels. A positive standoff increased the gap with both line
counts. These are measured text-box gaps, not a claim that the gap exactly
matches the configured baseline offset.

Evidence for this last staged tree, the exact committed head and the remaining
compatibility/docs/packaged checks belongs in the handoff under
`tests/VersoTests/artifacts/impl-2.32.0/`, not in a self-referential commit hash.

## What counts as evidence

- Use [AGENTS.md](../AGENTS.md), [tests/README.md](../tests/README.md) and feature-local `2.32.*.fs` files under `tests/Common/FSharpTestBase/TestCharts/UpstreamFeatures` and `tests/CoreTests/CoreTests/UpstreamFeatures`; include ordinary calls from `Plotly.NET.CSharp` tests. Start from real fixtures (`2.29.fs` has category axes); use `UseDefaults = false` and the canonical FSI markup harness when baselining. Keep executable behavior assertions for the fonts and both fixes, not just schema or embedded text. Label each browser result by runtime version and evidence type.
- Run clean FAKE `bash ./build.sh runTestsAll` before committing every feature tree; record each index/tree, command, TRX counts/skips and ordered commit. Repeat on the final **committed** SHA and check assembly informational versions, not just source tree equivalence. No direct `dotnet build`. Retain failures and diagnose any change to inherited tests; no silencing/waivers. Name suites absent from the aggregate.
- **Source compatibility:** compile and run the identical predecessor F# and C# source against both library sets, comparing legacy JSON. Exercise `Font.init`/`style`, old omissions and parameter names, `FontFamily.Custom`, a legacy exhaustive match under warnings-as-errors, axis options and representative 2.31 calls. **Binary compatibility:** compile each consumer against verified base assemblies and run the very same precompiled bytes with only candidate core/C# DLLs substituted, without rebuild; verify loaded DLL paths, hashes/identities and outputs. Diff previous public/protected signatures separately; don't describe a representative run as universal binary compatibility.
- Strictly evaluate every changed `.fsx` against candidate assemblies. In Chromium open each complete generated page with the actual docs head, assert runtime version **when each relevant plot is created**, and inspect the example's observable font/axis behavior. Run `bash tools/docs-regression/check-legends.sh <new-ignored-directory>`; preserve the isolated 2.23.0 frame. Record the distinction between validation, draw, computed styles and geometry.
- Run the unmodified `bash ./build.sh RunVersoIntegrationTests` before handoff on exact head (and follow the repo's pre-commit directions). Report **packaged CLI online**, **CLI offline** and **sandboxed web host** separately, including actual target exit, per-mode cells/charts and fresh package/load provenance. A repeat of Chromium `No usable sandbox!` before web-host startup means zero host assertions, **not** a pass. It remains a mandatory pre-merge rerun on a sandbox-capable runner. Never change CI/environment flags or bypass the sandbox to pass it. New failures or unexplained regressions block handoff.
- The final independent review is of the directly tested local commit and tree. Return ordered full SHAs/trees, subjects, test commands and just `3d261c3a906895723730085827176b25305d560c...<reviewed-sha>`. Neither this plan nor implementer completion authorizes publication, a merge, release or advancing to the next minor.

## Sources

[1] https://github.com/plotly/plotly.js/releases/tag/v2.32.0 — Official plotly.js v2.32.0 release notes
[2] https://github.com/plotly/plotly.js/pull/6956
[3] https://github.com/plotly/plotly.js/pull/6967
[4] https://github.com/plotly/plotly.js/pull/6970
[5] https://raw.githubusercontent.com/plotly/plotly.js/v2.31.1/dist/plot-schema.json
[6] https://raw.githubusercontent.com/plotly/plotly.js/v2.32.0/dist/plot-schema.json
[7] https://raw.githubusercontent.com/plotly/plotly.js/v2.32.0/dist/plotly.min.js
[8] https://cdn.plot.ly/plotly-2.32.0.min.js
[9] https://registry.npmjs.org/plotly.js-dist-min/-/plotly.js-dist-min-2.32.0.tgz
[10] https://raw.githubusercontent.com/plotly/plotly.js/v2.32.0/LICENSE
[11] https://api.github.com/repos/plotly/plotly.js/pulls/6967/files?per_page=100
[12] https://api.github.com/repos/plotly/plotly.js/pulls/6970/files?per_page=100
