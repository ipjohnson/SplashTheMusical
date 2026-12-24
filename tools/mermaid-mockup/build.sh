#!/usr/bin/env bash
# Builds the npm package splash-the-musical-mermaid from tools/mermaid-mockup over the tarball of splash-the-musical
# that tools/packages/transpiled.sh writes to .artifacts/transpiled/npm, and the project its Chromium test runs in.
#
# The package's source goes to .artifacts/mermaid-mockup/package with its dependency on splash-the-musical as a file:
# path to the tarball, and tsc compiles it. npm pack writes its tarball to .artifacts/mermaid-mockup/npm with the
# dependency at the library's version, as npm would publish the two together. The test project is
# .artifacts/mermaid-mockup/test, which installs both tarballs, esbuild and puppeteer. esbuild bundles the package as a
# host's bundler would, into one script that sets the global stmMermaidMockup, which the test adds to its page beside
# the oracle's mermaid.min.js. test/cases.mjs writes the cases the test draws.
#
#   tools/mermaid-mockup/build.sh
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/mermaid-mockup"
out="$repo/.artifacts/mermaid-mockup"

tarballs=("$repo"/.artifacts/transpiled/npm/splash-the-musical-[0-9]*.tgz)
if [[ ${#tarballs[@]} -ne 1 || ! -f "${tarballs[0]}" ]]; then
	echo "This needs one tarball of splash-the-musical in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi
tarball="${tarballs[0]}"
version="$(tar -xOzf "$tarball" package/package.json | node -e 'let s = ""; process.stdin.on("data", (d) => (s += d)).on("end", () => console.log(JSON.parse(s).version))')"
echo "splash-the-musical: $(basename "$tarball")"

rm -rf "$out"
mkdir -p "$out/package" "$out/npm" "$out/test"

echo "splash-the-musical-mermaid $version"
cp -R "$here/src" "$here/tsconfig.json" "$here/README.md" "$out/package/"
cp "$repo/LICENSE" "$out/package/LICENSE"
manifest="$repo/viewers/web/manifest.mjs"
node "$manifest" "$here/package.json" "$out/package/package.json" "$version" "splash-the-musical=file:$tarball"
(cd "$out/package" && npm install --no-audit --no-fund --loglevel=error) > "$out/npm-install.txt" 2>&1 || {
	cat "$out/npm-install.txt" >&2
	echo "npm install in .artifacts/mermaid-mockup/package failed." >&2
	exit 1
}
if ! (cd "$out/package" && npx --no-install tsc -p .) > "$out/tsc.txt" 2>&1; then
	cat "$out/tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$out/tsc.txt" || true) errors in .artifacts/mermaid-mockup/package." >&2
	exit 1
fi
echo "tsc: no error"
node "$manifest" "$out/package/package.json" "$out/package/package.json" - "splash-the-musical=$version"
(cd "$out/package" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/npm-pack.txt"
adapter="$out/npm/$(tail -n 1 "$out/npm-pack.txt")"
echo "npm pack: $(basename "$adapter"), $(du -k "$adapter" | cut -f1) KB"

echo "test"
cp "$here/test/mermaid.test.mjs" "$here/test/entry.js" "$out/test/"
node "$manifest" "$here/test/package.json" "$out/test/package.json" - \
	"splash-the-musical=file:$tarball" "splash-the-musical-mermaid=file:$adapter"
(cd "$out/test" && npm install --no-audit --no-fund --loglevel=error) > "$out/test-npm-install.txt" 2>&1 || {
	cat "$out/test-npm-install.txt" >&2
	echo "npm install in .artifacts/mermaid-mockup/test failed." >&2
	exit 1
}
(cd "$out/test" && npx --no-install esbuild entry.js --bundle --format=iife --global-name=stmMermaidMockup --target=es2022 \
	--outfile=adapter.js --log-level=warning)
echo "esbuild: adapter.js $(du -k "$out/test/adapter.js" | cut -f1) KB"
node "$here/test/cases.mjs" "$repo" "$out/test"
echo "Wrote .artifacts/mermaid-mockup/npm/$(basename "$adapter") and the test in .artifacts/mermaid-mockup/test."
