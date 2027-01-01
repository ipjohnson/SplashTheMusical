#!/usr/bin/env bash
# Builds the npm package splash-the-musical-viewer from viewers/web over the tarball of splash-the-musical that
# tools/packages/transpiled.sh writes to .artifacts/transpiled/npm, and the sample page, a host of both.
#
# The package's source goes to .artifacts/viewer-web/package with its dependency on splash-the-musical as a file: path
# to the tarball, as tools/packages/transpiled-svg.sh installs it, and tsc compiles it. npm pack writes its tarball to
# .artifacts/viewer-web/npm with the dependency at the library's version, as npm would publish the two together. The
# sample is the npm project .artifacts/viewer-web/sample, which installs both tarballs and those of
# splash-the-musical-icons and splash-the-musical-editor. The editor's is the one viewers/editor-web/build.sh wrote to
# .artifacts/editor-web/npm. This runs that script when it finds no tarball of the library's version there, and test.sh
# runs it before this. sample/cases.mjs writes its diagrams from corpus, and esbuild bundles the page, the package's
# worker and the page's own workers into .artifacts/viewer-web/sample/site, with what they share and each icon pack in
# a chunk of its own, which sample/serve.mjs serves.
#
#   viewers/web/build.sh
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/viewers/web"
out="$repo/.artifacts/viewer-web"

tarballs=("$repo"/.artifacts/transpiled/npm/splash-the-musical-[0-9]*.tgz)
if [[ ${#tarballs[@]} -ne 1 || ! -f "${tarballs[0]}" ]]; then
	echo "This needs one tarball of splash-the-musical in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi
tarball="${tarballs[0]}"
icons_tarballs=("$repo"/.artifacts/transpiled/npm/splash-the-musical-icons-[0-9]*.tgz)
if [[ ${#icons_tarballs[@]} -ne 1 || ! -f "${icons_tarballs[0]}" ]]; then
	echo "This needs one tarball of splash-the-musical-icons in .artifacts/transpiled/npm, which tools/packages/transpiled.sh writes." >&2
	exit 1
fi
icons_tarball="${icons_tarballs[0]}"
version="$(tar -xOzf "$tarball" package/package.json | node -e 'let s = ""; process.stdin.on("data", (d) => (s += d)).on("end", () => console.log(JSON.parse(s).version))')"
echo "splash-the-musical: $(basename "$tarball")"

editor="$repo/.artifacts/editor-web/npm/splash-the-musical-editor-$version.tgz"
if [[ ! -f "$editor" ]]; then
	bash "$repo/viewers/editor-web/build.sh"
fi
echo "splash-the-musical-editor: $(basename "$editor")"

rm -rf "$out"
mkdir -p "$out/package" "$out/npm" "$out/sample/site"

echo "splash-the-musical-viewer $version"
cp -R "$here/src" "$here/tsconfig.json" "$here/README.md" "$out/package/"
cp "$repo/LICENSE" "$out/package/LICENSE"
node "$here/manifest.mjs" "$here/package.json" "$out/package/package.json" "$version" "splash-the-musical=file:$tarball"
(cd "$out/package" && npm install --no-audit --no-fund --loglevel=error) > "$out/npm-install.txt" 2>&1 || {
	cat "$out/npm-install.txt" >&2
	echo "npm install in .artifacts/viewer-web/package failed." >&2
	exit 1
}
if ! (cd "$out/package" && npx --no-install tsc -p .) > "$out/tsc.txt" 2>&1; then
	cat "$out/tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$out/tsc.txt" || true) errors in .artifacts/viewer-web/package." >&2
	exit 1
fi
echo "tsc: no error"
node "$here/manifest.mjs" "$out/package/package.json" "$out/package/package.json" - "splash-the-musical=$version"
(cd "$out/package" && npm pack --pack-destination "$out/npm" --loglevel=error) > "$out/npm-pack.txt"
viewer="$out/npm/$(tail -n 1 "$out/npm-pack.txt")"
echo "npm pack: $(basename "$viewer"), $(du -k "$viewer" | cut -f1) KB"

echo "sample"
cp "$here/sample/index.html" "$here/sample/main.ts" "$here/sample/icons.ts" "$here/sample/icons-worker.ts" "$here/sample/schema-worker.ts" "$here/sample/icons.json" \
	"$here/sample/serve.mjs" "$here/sample/element.test.mjs" "$out/sample/"
node "$here/manifest.mjs" "$here/sample/package.json" "$out/sample/package.json" - \
	"splash-the-musical=file:$tarball" "splash-the-musical-editor=file:$editor" "splash-the-musical-icons=file:$icons_tarball" \
	"splash-the-musical-viewer=file:$viewer"
(cd "$out/sample" && npm install --no-audit --no-fund --loglevel=error) > "$out/sample-npm-install.txt" 2>&1 || {
	cat "$out/sample-npm-install.txt" >&2
	echo "npm install in .artifacts/viewer-web/sample failed." >&2
	exit 1
}
node "$here/sample/cases.mjs" "$repo" "$out/sample"
mkdir -p "$out/sample/site/icon-sets"
cp "$here/sample/icons.json" "$out/sample/site/icon-sets/sample.json"
(cd "$out/sample" && npx --no-install esbuild main.ts icons-worker.ts schema-worker.ts worker=splash-the-musical-viewer/default-worker \
	--bundle --splitting --format=esm --target=es2022 --entry-names=[name] --chunk-names=chunks/[name]-[hash] --outdir=site --log-level=warning)
cp "$out/sample/index.html" "$out/sample/site/"
echo "esbuild: $(cd "$out/sample/site" && for f in *.js; do printf '%s %s KB, ' "$f" "$(du -k "$f" | cut -f1)"; done | sed -e 's/, $//'), and $(find "$out/sample/site/chunks" -name '*.js' | wc -l | tr -d ' ') chunks of $(du -sk "$out/sample/site/chunks" | cut -f1) KB"
echo "Wrote .artifacts/viewer-web/npm/$(basename "$viewer") and the sample page in .artifacts/viewer-web/sample/site."
