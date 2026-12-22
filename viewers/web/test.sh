#!/usr/bin/env bash
# Builds splash-the-musical-editor with viewers/editor-web/build.sh into .artifacts/editor-web, then
# splash-the-musical-viewer and its sample page with build.sh, writes .NET's SVG of each diagram of the page with
# WebViewerSvgsTests, and runs the Chromium test sample/element.test.mjs, which holds what <stm-diagram> draws to them
# and drives its input, its controller and the editor beside it. It needs the tarball of splash-the-musical that
# tools/packages/transpiled.sh writes. The rest goes to .artifacts/viewer-web.
#
#   viewers/web/test.sh
#   viewers/web/test.sh --no-build     tests what build.sh wrote last
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/viewers/web"
sample="$repo/.artifacts/viewer-web/sample"

if [[ "${1:-}" != "--no-build" ]]; then
	bash "$repo/viewers/editor-web/build.sh"
	bash "$here/build.sh"
fi
if [[ ! -f "$sample/cases.txt" || ! -d "$sample/site" ]]; then
	echo "This needs the sample that viewers/web/build.sh writes to .artifacts/viewer-web/sample." >&2
	exit 1
fi

echo ".NET"
rm -rf "$sample/dotnet"
(cd "$repo" && STM_WEB_VIEWER_DIR="$sample" dotnet run --project tests/SplashTheMusical.Tests -- \
	--filter "FullyQualifiedName=SplashTheMusical.Tests.Viewer.WebViewerSvgsTests.WritesTheSvgsWhenAsked") > "$sample/dotnet-run.txt" 2>&1 || {
	cat "$sample/dotnet-run.txt" >&2
	echo "The .NET run of WebViewerSvgsTests failed." >&2
	exit 1
}
echo ".NET: $(find "$sample/dotnet" -name '*.svg' | wc -l | tr -d ' ') SVGs and $(find "$sample/dotnet" -name '*.error' | wc -l | tr -d ' ') sources that do not draw"

echo "Chromium"
(cd "$sample" && node --test --test-reporter=spec element.test.mjs)
