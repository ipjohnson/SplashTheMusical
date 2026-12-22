#!/usr/bin/env bash
# Builds the npm package splash-the-musical-editor from viewers/editor-web over the tarball of splash-the-musical that
# tools/packages/transpiled.sh writes to .artifacts/transpiled/npm, and measures the bytes it adds to a page.
#
# The package's source goes to .artifacts/editor-web/package with its dependency on splash-the-musical as a file: path
# to the tarball, and tsc compiles it. npm pack writes its tarball to .artifacts/editor-web/npm with the dependency at
# the library's version, as viewers/web/build.sh does. The host is the npm project .artifacts/editor-web/host, which
# installs both tarballs as a page would. size.mjs bundles a page of the editor there with esbuild and writes the bytes,
# minified and gzipped, to .artifacts/editor-web/size.md. test.sh runs the tests in the host.
#
#   viewers/editor-web/build.sh
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/viewers/editor-web"
out="$repo/.artifacts/editor-web"

tarballs=("$repo"/.artifacts/transpiled/npm/splash-the-musical-[0-9]*.tgz)
if [[ ${#tarballs[@]} -ne 1 || ! -f "${tarballs[0]}" ]]; then
	echo "This needs one tarball of splash-the-musical in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi
tarball="${tarballs[0]}"
version="$(tar -xOzf "$tarball" package/package.json | node -e 'let s = ""; process.stdin.on("data", (d) => (s += d)).on("end", () => console.log(JSON.parse(s).version))')"
echo "splash-the-musical: $(basename "$tarball")"

rm -rf "$out"
mkdir -p "$out/package" "$out/npm" "$out/host"

echo "splash-the-musical-editor $version"
cp -R "$here/src" "$here/tsconfig.json" "$here/README.md" "$out/package/"
cp "$repo/LICENSE" "$out/package/LICENSE"
node "$repo/viewers/web/manifest.mjs" "$here/package.json" "$out/package/package.json" "$version" "splash-the-musical=file:$tarball"
(cd "$out/package" && npm install --no-audit --no-fund --loglevel=error) > "$out/npm-install.txt" 2>&1 || {
	cat "$out/npm-install.txt" >&2
	echo "npm install in .artifacts/editor-web/package failed." >&2
	exit 1
}
if ! (cd "$out/package" && npx --no-install tsc -p .) > "$out/tsc.txt" 2>&1; then
	cat "$out/tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$out/tsc.txt" || true) errors in .artifacts/editor-web/package." >&2
	exit 1
fi
echo "tsc: no error"
node "$repo/viewers/web/manifest.mjs" "$out/package/package.json" "$out/package/package.json" - "splash-the-musical=$version"
(cd "$out/package" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/npm-pack.txt"
editor="$out/npm/$(tail -n 1 "$out/npm-pack.txt")"
echo "npm pack: $(basename "$editor"), $(du -k "$editor" | cut -f1) KB"

echo "host"
cp "$here/size.mjs" "$here"/test/*.test.mjs "$out/host/"
node "$repo/viewers/web/manifest.mjs" "$here/test/package.json" "$out/host/package.json" - \
	"splash-the-musical=file:$tarball" "splash-the-musical-editor=file:$editor"
(cd "$out/host" && npm install --no-audit --no-fund --loglevel=error) > "$out/host-npm-install.txt" 2>&1 || {
	cat "$out/host-npm-install.txt" >&2
	echo "npm install in .artifacts/editor-web/host failed." >&2
	exit 1
}
(cd "$out/host" && node size.mjs "$out/size.md")
echo "Wrote .artifacts/editor-web/npm/$(basename "$editor") and .artifacts/editor-web/size.md."
