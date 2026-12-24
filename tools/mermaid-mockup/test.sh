#!/usr/bin/env bash
# Builds splash-the-musical-mermaid with build.sh, writes .NET's SVG of each case of cases.json with
# MermaidMockupSvgsTests, and runs the Chromium test test/mermaid.test.mjs, which draws each case in the oracle's pinned
# mermaid.js with the package registered and holds each SVG to .NET's. It needs the tarball of splash-the-musical that
# tools/packages/transpiled.sh writes, and runs npm ci in tools/oracle when its node_modules is missing. The rest goes
# to .artifacts/mermaid-mockup.
#
#   tools/mermaid-mockup/test.sh
#   tools/mermaid-mockup/test.sh --no-build     tests what build.sh wrote last
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/mermaid-mockup"
test="$repo/.artifacts/mermaid-mockup/test"
oracle="$repo/tools/oracle"

if [[ ! -d "$oracle/node_modules" ]]; then
	npm ci --prefix "$oracle" --no-audit --no-fund --loglevel=error
fi
(cd "$oracle" && node --input-type=module -e '
	import { checkPinned } from "./pinned.mjs"
	const problems = checkPinned(".")
	if (problems.length > 0) {
		console.error(problems.join("\n") + "\nRun npm ci in tools/oracle.")
		process.exit(1)
	}')
mermaid_js="$oracle/node_modules/mermaid/dist/mermaid.min.js"
echo "mermaid.js $(node -p "require('$oracle/node_modules/mermaid/package.json').version")"

if [[ "${1:-}" != "--no-build" ]]; then
	bash "$here/build.sh"
fi
if [[ ! -f "$test/cases.json" || ! -f "$test/adapter.js" ]]; then
	echo "This needs the test that tools/mermaid-mockup/build.sh writes to .artifacts/mermaid-mockup/test." >&2
	exit 1
fi

echo ".NET"
rm -rf "$test/dotnet" "$test/mermaid"
(cd "$repo" && STM_MERMAID_MOCKUP_DIR="$test" dotnet run --project tests/SplashTheMusical.Tests -- \
	--filter "FullyQualifiedName=SplashTheMusical.Tests.Mockups.MermaidMockupSvgsTests.WritesTheSvgsWhenAsked") > "$test/dotnet-run.txt" 2>&1 || {
	cat "$test/dotnet-run.txt" >&2
	echo "The .NET run of MermaidMockupSvgsTests failed." >&2
	exit 1
}
echo ".NET: $(find "$test/dotnet" -name '*.svg' | wc -l | tr -d ' ') SVGs and $(find "$test/dotnet" -name '*.error' | wc -l | tr -d ' ') sources that do not draw"

echo "Chromium"
(cd "$test" && STM_MERMAID_JS="$mermaid_js" node --test --test-reporter=spec mermaid.test.mjs)
