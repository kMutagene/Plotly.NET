#!/usr/bin/env bash
# Run from the repository root after FAKE has built the Release libraries and browser tests.
# Usage: bash tools/docs-regression/check-legends.sh <new-artifacts-directory> [local-2.23.0.min.js]
set -euo pipefail

out=$(realpath -m "${1:?Provide a new directory for the generated site and browser evidence}")
mkdir -p "$(dirname "$out")"
mkdir "$out"
mkdir -p "$out/docs/chart-layout"
cp docs/_head.html "$out/docs/"
cp docs/chart-layout/legends.fsx "$out/docs/chart-layout/"
cp -R docs/content docs/img "$out/docs/"
ln -s "$PWD/src" "$out/src"

test_bin="$PWD/tests/ExtensionLibsTests/VersoBrowserTests/bin/Release/net10.0"
cmp src/Plotly.NET/bin/Release/netstandard2.0/Plotly.NET.dll "$test_bin/Plotly.NET.dll"
sha256sum docs/_head.html docs/chart-layout/legends.fsx "$test_bin/Plotly.NET.dll" > "$out/inputs.sha256"

if [[ -n ${2:-} ]]; then
    cp "$2" "$out/plotly-2.23.0.min.js"
else
    curl --fail --silent --show-error --location --output "$out/plotly-2.23.0.min.js" \
        https://cdn.plot.ly/plotly-2.23.0.min.js
fi
(cd "$out" && printf '%s  %s\n' 3aa22f347c54bc7199f29eada78b75402eb5ecdc8febdc88c5e8bd5649a7604c \
    plotly-2.23.0.min.js | sha256sum -c -)

dotnet tool restore > "$out/restore.log" 2>&1
dotnet fsdocs build --eval --strict --noapidocs --ignoreprojects \
    --input "$out/docs" --output "$out/site" \
    --parameters root https://plotly-docs.invalid/ fsdocs-package-version 6.0.0 > "$out/fsdocs.log" 2>&1
sha256sum "$out/site/chart-layout/legends.html" > "$out/page.sha256"

PLOTLY_VERSO_TEST_ARTIFACTS="$out/browser-failures" \
    dotnet fsi -I:"$test_bin" --exec tools/docs-regression/check-legends.fsx "$out" 2>&1 | tee "$out/browser.log"
