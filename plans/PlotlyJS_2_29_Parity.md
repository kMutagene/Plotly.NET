# Plotly.NET parity for plotly.js 2.29.0–2.29.1

Scope: upgrade the checkout from 2.28.0 to the official 2.29.1 distribution. Do not reopen the encoded-array backlog, take changes from subsequent releases, or publish anything from this stage.

## Commit plan

The wire-format and browser tests share fixtures and project registrations. The first local commit lands the upstream slices together with their tests and docs; the second is limited to the source-compatibility repair below. The checklist tracks implementation, not approval.

- [x] Runtime/resources: pin the official bundle, update project/resource/CDN/docs/test references, document external pt-BR loading, and exercise both patch regressions in Chromium.
- [x] Bar radius: add typed layout/marker styles with the original positional ordering and treemap integer path. Verify bar, histogram, trace/chart marker forwarding, culture-invariant percentages, precedence and omission. The C# bar/column constructors already accept the shared `Marker`.
- [x] Tick angles: append ordered fractional candidates to Cartesian and polar radial styles. The C# Cartesian extensions take `IEnumerable<double>`. Polar charts use the shared `RadialAxis`; no new C# polar helper or unsupported angular/scene/colorbar property was added. `LinearAxis` is shared, so do not set this option on a `LinearAxis` intended for a scene.
- [x] Sankey: append link hover color to shared links and the F#/C# label/link conveniences, with scalar/array/omission tests and examples. The existing node/link object overloads are unchanged.
- [x] Audit active version pins, including the maintainer's update to `AGENTS.md`. Its link points to the same 2.29.1 asset embedded by the core. Preserve historical references, the multi-legend example's explicit 2.23.0 regression workaround, and the unused private C# test helper (its old resource name is not an active pin).
- [ ] Pass the separate packaged Verso web-host smoke on a runner where pinned Chromium can start with a sandbox. The maintainer approved moving the local candidate to independent review with this check pending, not passed or waived. No publishing from this stage.

Appending F# optional arguments preserves F# calling forms, but C# could not omit them in the first candidate. The second commit gives only the new trailing parameters on all 17 affected core methods an explicit CLI default (`null`, the representation of F# `None`). The three native C# conveniences already had C# defaults. This preserves 2.28 **source** calls, not binary compatibility with already compiled clients.

## Upstream disposition

| Upstream | Classification | Evidence |
| --- | --- | --- |
| #6761 | Schema | Layout `barcornerradius` and `marker.cornerradius` on both `bar` and `histogram` accept integer pixels or percent strings. Treemap's numeric-only marker property predates the release. F#/C# serialization tests and the Chromium probe confirm percent support, including an arc in the rendered bar path.[1][3][4] |
| #6790 | Schema | `autotickangles` appears on Cartesian X/Y and polar radial axes, not angular, scene, or colorbar. F#/C# serialization tests preserve candidate order and fractions; the Chromium Cartesian probe observes `47.5°` rotation.[1][4] |
| #6864 | Schema, despite the “Changed” heading | `sankey.link.hovercolor` is color with `arrayOk: true`. F#/C# tests check nested scalar, array and omission. The generated Chart Studio `hovercolorsrc` is not a local style option.[1][4] |
| #6865 | Runtime | Reviewed `scatter/hover.js` and `scatter/plot.js` changes to `tonext*` fill hit detection. No wrapper change or direct hover interaction test.[1][5] |
| #5991 | Runtime | For centers `[1,10,100]`, the 2.29.1 Chromium probe rendered the heatmap image with positive, geometrically spaced bounds on both log axes. 2.28.0 produced a negative first bound. No wrapper change.[1][6] |
| #6866 | External asset | Tagged pt-BR script matches the versioned CDN file (SHA-256 `b8e9da8a77a8c5e18087a43755478a3d03ef520a686a5d34ccf335fb1273cb6a`). Chromium displayed `1,234.5` with the core alone and `1.234,5` after loading the separate locale.[1][7] |
| #6870 | Runtime | Reviewed `selections/select.js` changes for editing selections on overlaid axes. No schema change or direct selection interaction test.[1][8] |
| #6885 | Runtime | `type: "category"`, `tickson: "boundaries"`, `showgrid: true` with array ticks threw on 2.29.0. The 2.29.1 probe and automated bundled test confirm the three labels and three grid lines render.[2][4][9] |
| #6817 | Runtime | Both overlaid axes render inside tick labels. For `insiderange: [1,2]`, the 2.29.0 probe did not pad the right edge; 2.29.1 pads both ends, also asserted by the bundled browser test.[2][4][10] |

The versioned 2.29.0 and 2.29.1 schemas are byte-identical (SHA-256 `f9c81f689db57d12bd3e671a6be996eeab413ea59373dd86786059782879a1dc`). Structural comparison to 2.28.0 is in `schema-diff.log`.[3][4] The bundled 2.29.1 runtime matches the official CDN, tagged distribution, and npm `plotly.js-dist-min@2.29.1` bytes (SHA-256 `84400fe2eb2b2b9f0cba130d450d5a1bc6fca83bb5c51529a981598ece579d9b`).[11][12]

## Verification log

Artifacts are under ignored `tests/VersoTests/artifacts/plotly-2.29.1-evidence/`, with command logs also in `.cache/plotly-2.29.1/`.

| Check | Actual result |
| --- | --- |
| Toolchain | Official Linux x64 .NET SDK **10.0.404** at `/opt/data/dotnet-sdk-10.0.404`, checked against Microsoft's archive SHA-512 `577d0eb17fec33d029104c5c63a1ab0accc3e28776274abef2218dbac5af18d2109b5406d26b31d76f5c245215e3ba0926a94c20246c672c41847c9e1eb1dc50`. Put it on `PATH` and use `LD_LIBRARY_PATH=$DOTNET_ROOT/native/usr/lib/x86_64-linux-gnu` for the companion ICU 76. Chromium **155.0.8059.84** is in `.cache/verso-browser`. |
| Canonical chart baselines | The canonical FSI markup harness generated eight real fixtures with `UseDefaults = false` from a temporary copy. The original harness is unchanged. See `baseline-render.log` and the saved markup. |
| Focused FAKE | `bash ./build.sh RunTestsCoreFast`, exit **0**, 984 passed, including the final trace marker and legacy treemap assertions. Earlier incremental aggregate evidence is separate. |
| Clean FAKE | `bash ./build.sh runTestsAll`, exit **0**; `Clean`, build, test build and test targets succeeded. **984** core, **142** C#, **6** ImageExport passed (**2** existing pending base64 cases), **14** Verso formatter and **19** Verso browser passed. TRX includes both bundled 2.29.1 regressions. The first clean run with these counts is recorded in `clean-all-inputs.json` / `clean-all-after.json`; the `candidate-clean/` evidence identifies the exact staged tree after the maintainer's doc update. The aggregate does not include Node/Mocha, Interactive, or the separate packaged-host smoke. |
| Strict documentation | `dotnet fsdocs build --eval --strict --clean --ignoreprojects --noapidocs` against a staged copy of all six changed `.fsx` pages and `_head.html`, with `fsdocs-package-version 6.0.0`, exit **0**. Checked the generated HTML for the new content, chart markup, and live 2.29.1 CDN tag. The earlier full-site strict evaluation exited **137**; this check covers the changed pages, not the whole site/API docs. |
| Packaged Verso | Separate `bash ./build.sh RunVersoIntegrationTests`, exit **1**. Verso 1.2.3 packaged CLI online and offline both passed and verified local assembly hashes. Its web-host browser step did not run: Chromium reported “No usable sandbox” and this container rejects `unshare --user`. The retry kept the sandbox enabled; a suitable runner must pass the full target. See `verso-integration-sandboxed-final.log` and `tests/VersoTests/artifacts/runs/20261130T170719-27675199/`. |

The earlier `clean-all-final.log` (before the `AGENTS.md` update) has SHA-256 `17fc8bf5924b5be24fe5e3212108f24357f288c3de719984a91d9eabd75ec86a`. The packaged web-host check is still required to close delivery; the independent review handoff identifies the local candidate and is not a publication or release approval.

## Second commit: 2.28 source compatibility

- RED on `6ee20ce2`: Roslyn reported CS7036 for the unchanged 34-argument `Marker.init` (integer radius `7`) and 18-argument `SankeyLinks.init<string, int>` calls. Restored both existing C# Sankey fixtures to their exact 2.28 calls. The new C# regressions compile the old positional marker call, assert integer JSON, and check the CLI defaults across the 17 methods. Sankey link init/style now use summaries instead of incomplete parameter docs.
- The verification gate for this commit is `RunCSharpTestsFast`, `RunTestsCoreFast`, separately compiled C# and F# consumer checks, and clean `bash ./build.sh runTestsAll` against the staged tree. Logs, five clean TRX files, consumer output and commit/tree identity are recorded separately under ignored `tests/VersoTests/artifacts/compat-9aeb1e2f/`; the table above records the first commit's checks, not this run.
- The separate packaged web host still needs a sandbox-capable runner. The earlier packaged CLI and six changed docs pages passed as described above; whole-site docs exited 137. Neither docs, Node/Mocha, Interactive, nor the packaged web-host smoke are part of the aggregate. Scatter fill hit detection and overlaid selection editing still have source inspection only. No change to the nine upstream dispositions or publication status.

## Sources

[1] https://github.com/plotly/plotly.js/releases/tag/v2.29.0
[2] https://github.com/plotly/plotly.js/releases/tag/v2.29.1
[3] https://raw.githubusercontent.com/plotly/plotly.js/v2.28.0/dist/plot-schema.json
[4] https://raw.githubusercontent.com/plotly/plotly.js/v2.29.1/dist/plot-schema.json (also compared to the same path under v2.29.0)
[5] https://github.com/plotly/plotly.js/pull/6865
[6] https://github.com/plotly/plotly.js/issues/5991
[7] https://raw.githubusercontent.com/plotly/plotly.js/v2.29.1/dist/plotly-locale-pt-br.js
[8] https://github.com/plotly/plotly.js/pull/6870
[9] https://github.com/plotly/plotly.js/pull/6885
[10] https://github.com/plotly/plotly.js/pull/6817
[11] https://cdn.plot.ly/plotly-2.29.1.min.js
[12] https://raw.githubusercontent.com/plotly/plotly.js/v2.29.1/dist/plotly.min.js
