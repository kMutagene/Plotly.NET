# Plotly.NET parity for plotly.js 2.31.0–2.31.1

**Base:** reviewed 2.30.1, `96beef4a55ec13451abd739e2ec1002b8a767f55` (tree `fcaa7f8361eabbff37a06b8855321d2cd4479928`). Ship only the last patch, **2.31.1**. The [previous plan](PlotlyJS_2_30_Parity.md) records the baseline, not test evidence for this update.

## What changed upstream

The two stable 2.31 tags are `v2.31.0` and `v2.31.1`.[1][2]

A recursive comparison with the 2.30.1 schema found 23 changed paths at 2.31.0: fifteen `zorder` properties, `layout.hoversubplots`, and changes to the values or descriptions of shape/newshape `layer`, cone `sizemode` and cone `sizeref`.[3][4]

The 2.31.0 and 2.31.1 schemas are byte-identical.[4][5]

| Tag | Official release item | Disposition / test to run |
| --- | --- | --- |
| 2.31.0 | SVG trace stacking, #6918 / #6953.[1] | Typed `zorder`; check eligible trace names against the schema and actual paint order on a subplot. |
| 2.31.0 | Shapes between gridlines and traces, #6927.[1] | Cover both preconfigured `shapes[]` and defaults for interactively drawn shapes (`newshape`); not `images` or axes. |
| 2.31.0 | Raw cone size, #6938.[1] | Typed access to actual vector lengths; demonstrate the difference from scaled/absolute and preserve explicit size references. |
| 2.31.0 | Hover across Cartesian subplots, #6947 / #6950.[1] | Typed layout setting; exercise a real shared axis, not merely two axes with equal ranges. |
| 2.31.0 | Regenerated `stackgl_modules/index.js`, #6937.[1] | Upstream dependency/build change carried by the official runtime; no .NET dependency update. Include a WebGL cone render in the evidence. |
| 2.31.0 | Parallel categories hover count, #6944.[1] | Runtime only. Hover a known colour group and assert its displayed count; compare with 2.30.1. |
| 2.31.1 | Original draw order when similar traces are sent behind others, #6962.[2] | Runtime only. Reuse the upstream stacking scenario and compare the actual SVG order on 2.31.0 and 2.31.1. |
| 2.31.1 | Winning hover points first when sorting by distance with `hoversubplots: axis`, #6963.[2] | Runtime only. Exercise the primary subplot against a shared-axis neighbour; inspect the ordered hover points, not just label count. |
| 2.31.1 | Duplicate SPLOM hover points with `hoversubplots: axis`, #6965.[2] | Runtime only. Exercise a scatterplot matrix with a real hover and inspect identities/multiplicity of the resulting points. |

## Commit series and public API

One commit for the runtime and pins; one independently buildable commit per API feature (including its fixtures, F# and C# tests, rendered example and relevant runtime regression); keep unrelated runtime-only tests focused. Mark steps complete only against actual evidence. Preserve old parameter lists, overloads, discriminated-union cases and wire output. A new optional parameter on an existing method is not ABI-compatible. Do not introduce a new case into a closed union where it would break an existing exhaustive F# match compiled with warnings as errors.

- [x] **Runtime and active pins.** Replace the embedded script and its license/notices, project and test resources, `Globals`, default CDN reference, README, AGENTS.md, live docs/template, unreleased notes and exact-runtime checks. Keep historical release notes, plans, regression descriptions and the intentional **2.23.0** legend frame. No .NET package version, CI or build-pipeline change.
  - The 2.31.1 tag, CDN and npm script agree: 3,623,292 bytes, SHA-256 `d9557235bc8cc03c55cd9aab9d1c1a52c2b10a7da846e692d9565edb147bf89a`.[6][7][8]
  - Verify the actual compiled resource as well; retain applicable third-party notices in addition to the MIT license.[8][9]
- [x] **Trace stacking.** Add `Trace2DStyle.SetZOrder(int)`, `Chart.withZOrder` and C# `.WithZOrder(int)`. Match the trace's wire type, not its .NET superclass; carpet traces count. The `zorder` allowlist from the tagged schema is `bar`, `box`, `candlestick`, `carpet`, `contour`, `contourcarpet`, `funnel`, `heatmap`, `histogram`, `image`, `ohlc`, `scatter`, `scattercarpet`, `violin`, `waterfall`.[5] On mixed charts leave all other traces untouched, including WebGL and 3D traces. Preserve trace array order and subplot assignments. Test negative, zero, positive and omission; show setting one trace before combining it with another. Retain the #6962 same-type paint-order check with this feature.
- [x] **Shape layer.** Add a shape-specific `StyleParam.ShapeLayer` (`Below`, `Between`, `Above`), and fluent `Shape.WithLayer` / `NewShape.WithLayer` methods that return the styled object. Both F# and ordinary C# can use these with existing chart/layout APIs. Do not change existing `Layer` parameters or add `Between` to the shared axis/image `StyleParam.Layer`. Wire keys are `layout.shapes[i].layer` and `layout.newshape.layer`, value `"between"`.[4] Verify omission, old above/below values, preservation of coordinates/style; show an actual shape painted above the grid and behind the trace. Check the mode for newly drawn shapes with a drawing-enabled figure.
- [x] **Raw cone sizing.** Add `Trace3DStyle.SetConeRawSizeMode`, `Chart.withConeRawSizeMode(?SizeRef: float)` and C# `.WithConeRawSizeMode()` with an optional `double` size reference. These opt-in operations write `sizemode: "raw"` only on `cone`, never on `marker`, `streamtube` or other traces. An omitted reference leaves any existing `sizeref` intact; do not emit `1` for an absent key. The upstream default in raw mode is 1 and cone sizes express actual vector length.[4] Keep the old two-case `ConeSizeMode` and both languages' existing cone constructors/signatures intact. Test real vectors of unequal length, an explicit fractional reference, an old scaled/absolute control, and a mixed chart. Use the actual rendered WebGL scene/geometry or a controlled visual comparison; do not call JSON alone a rendering test.
- [x] **Hover across subplots.** Add `StyleParam.HoverSubplots` (`Single`, `Overlaying`, `Axis`), `Layout.setHoverSubplots`, `Chart.withHoverSubplots` and C# `.WithHoverSubplots(...)`. Set only `layout.hoversubplots`, preserve the existing layout and hover mode. The wire values are `single`, `overlaying` (upstream default; do not emit on omission), and `axis`. The cross-stacked-axis effect applies to `x`, `y`, `x unified` and `y unified` hover modes.[5] Demonstrate stacked plots sharing the **same** x or y axis and a separate-axis control. Keep the #6963/#6965 hover-order and duplicate-point probes identifiable from the basic feature test.
- [x] **Runtime-only evidence and audit.** Include the #6944 count regression. Record the fixture, versions, observable difference and artifact for each executable regression above. Distinguish interaction/render checks, coercion/validation, and source-only evidence. Do not invent new schema/API for a patch fix. Update this plan with actual results; if a check cannot run, record the failed stage rather than marking it passed.

## Verification before local handoff

Implementation log: clean FAKE `runTestsAll` passed on the staged trees for the runtime (`26c559e`), stacking (`2af1451`), shape layer (`b0a23ac`), raw cone sizing (`c2bc242`) and hover across subplots (`0b21531`) before those commits. The separate parcats test passed in `RunVersoBrowserTestsFast`. The release audit independently reproduced the tag/CDN/npm byte match, identical 2.31 schemas and 23 changed paths.

Chromium reproduced the 2.31.0 regressions and the 2.31.1 corrections: SVG order changed from line/scatter/bar to line/bar/scatter; the winning point from the primary y2 panel moved from last to first; and SPLOM hover returned four unique points rather than five with one duplicate. On the upstream parcats chart, the first category’s selected color showed nine rows on 2.30.1 and four on both 2.31 tags. The scaled cone rendered on all three runtimes; the raw option changed the measured cone surface on 2.31.x. This scaled WebGL control verifies runtime delivery after the stackgl regeneration, not a new API or behavior claim for #6937.

Strict fsdocs evaluation and complete-page Chromium checks on all six changed pages used 2.31.1 at `newPlot`. The shape painted between the grid and line, the raw/half cone examples produced 320/80 red surface pixels, and the shared/separate x examples yielded two/one hovered traces. On the complete legends page, the historical frame retained its two entries on 2.23.0 and the current chart measured +12.5 and −15 px indentation on 2.31.1. See the exact-head handoff at `tests/VersoTests/artifacts/impl-2.31.1/handoff.md` (local ignored evidence) for staged-tree and final logs, TRX, measurements, compatibility, and the distinct packaged-host result.

1. Re-audit both releases and all three tagged schemas (2.30.1 SHA-256 `b544c28335873613aa4f3b4ec4195cfd0485e6790c1c7108b48f2cc3f230119d`; 2.31.0/2.31.1 `4a71ac053e6e6351937c328593c6b7dcd3dd50f6d5939a938a4d14e9e5245b6d`).[3][4][5] Check measured bytes; do not change an expectation just to make a test pass.
2. Start with real chart fixtures in `tests/Common/*TestBase`, including the prior shape/cone examples. Follow the feature-local `2.30.*.fs` organization. Use `UseDefaults = false` and the canonical markup-generation FSI harness per [AGENTS.md](../AGENTS.md). Test the new calls in F# and ordinary C#, their wire JSON, and their behavior. Run strict fsdocs on every changed page, then open the complete generated pages in a real browser with the candidate assembly and the actual bundle. Keep the historical legends regression: `bash tools/docs-regression/check-legends.sh <new-ignored-directory>`.
3. Record each commit's SHA, tree, purpose and actual FAKE command/result; do not assign final-head results to earlier commits. Exercise the clean full `bash ./build.sh runTestsAll` before committing as required and again on the actual final committed SHA. Preserve individual TRX results, failures and existing skips. Name suites the aggregate does not run. No direct `dotnet build`.
4. **Source:** compile and execute unchanged representative predecessor F# and C# sources against each library set; compare legacy output and exercise old exhaustive matches. **Binary:** compile consumers against verified predecessor assemblies, record control outputs and hashes, then run those *same executable bytes*, without rebuilding, with only the candidate core/C# assemblies substituted. Verify live load paths, informational versions and hashes. Compare old public signatures as a separate check, not a substitute for either consumer run.
5. Run the unmodified `bash ./build.sh RunVersoIntegrationTests` at the exact candidate. Report fresh **packaged CLI online**, **packaged CLI offline**, and **sandboxed web host** separately with package/loaded-assembly provenance. If Chromium cannot launch the host sandbox, record target exit, error and which assertions did not run. The sandboxed-host result remains outstanding **before merge**; neither a CLI pass nor a regular browser test resolves it. No sandbox bypass, CI changes or lowered assertions.
6. Only an independent exact-SHA/tree local verdict can authorize a fork handoff. A changed SHA needs re-review; any new regression stops progression. Report the ordered commits and compare the reviewed head to the 2.30.1 base only. This plan is not implementation, review, publication or merge approval.

## Sources

[1] https://github.com/plotly/plotly.js/releases/tag/v2.31.0
[2] https://github.com/plotly/plotly.js/releases/tag/v2.31.1
[3] https://raw.githubusercontent.com/plotly/plotly.js/v2.30.1/dist/plot-schema.json
[4] https://raw.githubusercontent.com/plotly/plotly.js/v2.31.0/dist/plot-schema.json
[5] https://raw.githubusercontent.com/plotly/plotly.js/v2.31.1/dist/plot-schema.json
[6] https://raw.githubusercontent.com/plotly/plotly.js/v2.31.1/dist/plotly.min.js
[7] https://cdn.plot.ly/plotly-2.31.1.min.js
[8] https://registry.npmjs.org/plotly.js-dist-min/-/plotly.js-dist-min-2.31.1.tgz
[9] https://raw.githubusercontent.com/plotly/plotly.js/v2.31.1/LICENSE
