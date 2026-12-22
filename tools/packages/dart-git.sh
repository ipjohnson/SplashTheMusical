#!/usr/bin/env bash
# Writes the tree that the branch dart holds: the pub packages splash_the_musical and splash_the_musical_icons of
# tools/packages/transpiled.sh and the Flutter viewer splash_the_musical_viewer of viewers/flutter, each a folder at the
# root of the tree, at the Version of Directory.Build.props. The icons and the viewer depend on splash_the_musical by git
# with the url and ref given and the path splash_the_musical, so an app resolves all three from one tag. pub.dev is not
# used.
#
# The viewer's folder holds its lib, its pubspec, a README, the licence and the notices. Its example, tests, goldens and
# tool are left out, because pub needs none of them to resolve the package.
#
#   tools/packages/dart-git.sh [<url> [<ref> [<out>]]]
#
# url defaults to https://github.com/ipjohnson/SplashTheMusical, ref to dart-v<version> and out to .artifacts/dart-git.
# CI's flutter-viewer job passes a file:// url of a local repository. It needs .artifacts/transpiled/pub and
# .artifacts/transpiled/pub-icons, which mise run transpiled writes.
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
pub="$repo/.artifacts/transpiled/pub"
pub_icons="$repo/.artifacts/transpiled/pub-icons"
viewer="$repo/viewers/flutter"

for folder in "$pub" "$pub_icons"; do
	if [[ ! -f "$folder/pubspec.yaml" ]]; then
		echo "dart-git: ${folder#"$repo/"} is missing. Run mise run transpiled first." >&2
		exit 2
	fi
done

# transpiled.sh writes the Version of Directory.Build.props into both pub packages, so this needs no .NET.
version_of() {
	sed -n 's/^version: *//p' "$1/pubspec.yaml" | head -n 1
}
version="$(version_of "$pub")"
if [[ -z "$version" ]]; then
	echo "dart-git: .artifacts/transpiled/pub/pubspec.yaml has no line version:." >&2
	exit 1
fi
if [[ "$(version_of "$pub_icons")" != "$version" ]]; then
	echo "dart-git: .artifacts/transpiled/pub-icons is at $(version_of "$pub_icons"), not $version." >&2
	exit 1
fi

url="${1:-https://github.com/ipjohnson/SplashTheMusical}"
ref="${2:-dart-v$version}"
out="${3:-$repo/.artifacts/dart-git}"

rm -rf "$out"
mkdir -p "$out"

# Writes the pubspec $1 to $2 with its version set to $version and its dependency on splash_the_musical, a version or a
# path, replaced by the git dependency of the tree.
rewrite_pubspec() {
	awk -v version="$version" -v url="$url" -v ref="$ref" '
		/^version:/ { print "version: " version; next }
		/^#/ { next }
		skipping && /^    / { next }
		{ skipping = 0 }
		/^  splash_the_musical:/ {
			print "  splash_the_musical:"
			print "    git:"
			print "      url: " url
			print "      ref: " ref
			print "      path: splash_the_musical"
			skipping = 1
			next
		}
		{ print }
	' "$1" > "$2"
	if [[ "$(grep -c '^      path: splash_the_musical$' "$2")" != 1 ]]; then
		echo "dart-git: ${1#"$repo/"} has no dependency on splash_the_musical to point at the tree." >&2
		exit 1
	fi
	if [[ "$(grep -c "^version: $version\$" "$2")" != 1 ]]; then
		echo "dart-git: ${1#"$repo/"} has no line version:." >&2
		exit 1
	fi
}

cp -R "$pub" "$out/splash_the_musical"

cp -R "$pub_icons" "$out/splash_the_musical_icons"
rewrite_pubspec "$pub_icons/pubspec.yaml" "$out/splash_the_musical_icons/pubspec.yaml"

mkdir -p "$out/splash_the_musical_viewer"
cp -R "$viewer/lib" "$viewer/README.md" "$out/splash_the_musical_viewer/"
cp "$repo/LICENSE" "$repo/THIRD-PARTY-NOTICES.md" "$out/splash_the_musical_viewer/"
rewrite_pubspec "$viewer/pubspec.yaml" "$out/splash_the_musical_viewer/pubspec.yaml"

rm -rf "$out"/*/.dart_tool "$out"/*/pubspec.lock "$out"/*/pubspec_overrides.yaml "$out"/*/build

commit="$(git -C "$repo" rev-parse HEAD 2>/dev/null || echo unknown)"
cp "$repo/LICENSE" "$out/LICENSE"
cat > "$out/README.md" <<EOF
# The Dart packages of SplashTheMusical $version

This branch holds the Dart packages of [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical), written by
tools/packages/dart-git.sh from its commit $commit. Each release adds one commit here with the tag dart-v<version>.
They are not on pub.dev.

| Folder | Package |
|---|---|
| splash_the_musical | Mermaid diagrams in Dart, the .NET library transpiled |
| splash_the_musical_icons | The icon packs of SplashTheMusical.IconPacks |
| splash_the_musical_viewer | The Flutter viewer StmDiagram and the source editor StmSourceField |

A Flutter app depends on the viewer by git, and pub resolves splash_the_musical from the same tag:

\`\`\`yaml
dependencies:
  splash_the_musical_viewer:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v$version
      path: splash_the_musical_viewer
\`\`\`

Each folder holds its licence. The icon packs keep the licences their README lists.
EOF

echo "dart-git: wrote ${out#"$repo/"} at $version, with splash_the_musical at $url, ref $ref"
