#!/usr/bin/env bash
# Rewrites tests/SplashTheMusical.Tests/Fixtures/TomlTest from toml-test at the pinned commit: the cases its
# tests/files-toml-1.0.0 lists, that list, and its LICENSE. TomlTestSuiteTests reads them.
#
#   bash tools/toml-test/fixture.sh
#
# The cases are copied byte for byte, and .gitattributes keeps git from changing their line ends.
set -euo pipefail

repo_url=https://github.com/toml-lang/toml-test
tag=v2.2.0
commit=ce08da1ddb075d1c7596d663c7fcba9a2ae02c5c
list=tests/files-toml-1.0.0

root=$(cd "$(dirname "$0")/../.." && pwd)
out="$root/tests/SplashTheMusical.Tests/Fixtures/TomlTest"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

git -C "$work" init -q
git -C "$work" fetch -q --depth 1 "$repo_url" "$commit"
git -C "$work" checkout -q FETCH_HEAD
if [ "$(git -C "$work" rev-parse HEAD)" != "$commit" ]; then
	echo "toml-test fetched another commit than $commit ($tag)" >&2
	exit 1
fi

rm -rf "$out"
mkdir -p "$out"
cp "$work/LICENSE" "$out/LICENSE"
cp "$work/$list" "$out/files-toml-1.0.0"
while IFS= read -r file; do
	[ -n "$file" ] || continue
	mkdir -p "$out/$(dirname "$file")"
	cp "$work/tests/$file" "$out/$file"
done < "$work/$list"

echo "Wrote $(grep -c . "$out/files-toml-1.0.0") files of toml-test $tag to $out"
