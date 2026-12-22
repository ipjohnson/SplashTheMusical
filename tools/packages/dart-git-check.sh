#!/usr/bin/env bash
# Checks the tree of tools/packages/dart-git.sh as an app outside the checkout gets it. It writes the tree with a file://
# url of a throwaway git repository, commits it there with tools/packages/dart-git-commit.sh as release.yml does and tags
# it dart-v<version>. Then the app of tools/packages/dart-git-app, copied out of the checkout, names
# splash_the_musical_viewer and splash_the_musical_icons by git at that url, tag and path, and flutter pub get and
# flutter test pump StmDiagram over the packages of the tag. It fails when pub does not resolve them from git, when a
# diagram does not draw, when a second commit of the same tag does not fail, or when the next commit does not follow
# the tag.
#
#   tools/packages/dart-git-check.sh
#
# It needs flutter on PATH and .artifacts/transpiled/pub and pub-icons, which mise run transpiled writes.
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

if ! command -v flutter >/dev/null 2>&1; then
	echo "dart-git-check: flutter is not on PATH." >&2
	exit 2
fi

work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
origin="$work/origin"
url="file://$origin"
git init -q -b main "$origin"

version="$(sed -n 's/^version: *//p' "$here/../../.artifacts/transpiled/pub/pubspec.yaml" 2>/dev/null | head -n 1 || true)"
tag="dart-v${version:-unknown}"
bash "$here/dart-git.sh" "$url" "$tag" "$work/tree"

commit="$(cd "$origin" && bash "$here/dart-git-commit.sh" "$work/tree" "$tag")"
git -C "$origin" update-ref refs/heads/dart "$commit"
echo "dart-git-check: committed the tree to dart at ${commit:0:12} with the tag $tag"

if (cd "$origin" && bash "$here/dart-git-commit.sh" "$work/tree" "$tag" dart) 2>"$work/again.txt"; then
	echo "dart-git-check: a second commit of the tag $tag did not fail." >&2
	exit 1
fi
if [[ "$(git -C "$origin" rev-parse "refs/tags/$tag^{commit}")" != "$commit" ]]; then
	echo "dart-git-check: the second commit of the tag $tag moved it." >&2
	exit 1
fi
next="$(cd "$origin" && bash "$here/dart-git-commit.sh" "$work/tree" "$tag-next" dart)"
if [[ "$(git -C "$origin" rev-parse "$next^")" != "$commit" ]]; then
	echo "dart-git-check: the next commit does not follow $tag." >&2
	exit 1
fi
echo "dart-git-check: a second commit of $tag fails and the next one follows it"

app="$work/app"
cp -R "$here/dart-git-app" "$app"
sed -e "s|__URL__|$url|g" -e "s|__REF__|$tag|g" "$here/dart-git-app/pubspec.yaml" > "$app/pubspec.yaml"
(cd "$app" && flutter pub get) > "$work/pub-get.txt" 2>&1 || {
	cat "$work/pub-get.txt" >&2
	echo "dart-git-check: flutter pub get did not resolve the packages of $tag." >&2
	exit 1
}
for package in splash_the_musical splash_the_musical_icons splash_the_musical_viewer; do
	source="$(awk -v name="  $package:" '$0 == name { found = 1; next } found && /^    source:/ { print $2; exit }' "$app/pubspec.lock")"
	if [[ "$source" != git ]]; then
		echo "dart-git-check: pubspec.lock resolves $package from ${source:-nothing}, not git." >&2
		exit 1
	fi
done
echo "dart-git-check: flutter pub get resolved the three packages from git"
(cd "$app" && flutter test --no-pub)
