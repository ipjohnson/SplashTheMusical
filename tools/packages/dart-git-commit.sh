#!/usr/bin/env bash
# Commits a tree of tools/packages/dart-git.sh in the git repository of the current folder, with the parent given or
# with none, tags the commit and prints it. It fails, and writes nothing, when the tag already exists. It moves no
# branch, so the caller sets or pushes the branch to the commit. release.yml runs it for the branch dart, and
# tools/packages/dart-git-check.sh runs it in a throwaway repository.
#
#   tools/packages/dart-git-commit.sh <tree> <tag> [<parent>]
set -euo pipefail

if [[ $# -lt 2 || $# -gt 3 ]]; then
	echo "usage: tools/packages/dart-git-commit.sh <tree> <tag> [<parent>]" >&2
	exit 2
fi
tree="$(cd "$1" && pwd)"
tag="$2"
parent="${3:-}"

if git rev-parse -q --verify "refs/tags/$tag" >/dev/null; then
	echo "dart-git-commit: the tag $tag already exists at $(git rev-parse --short "refs/tags/$tag^{commit}")." >&2
	exit 1
fi
parents=()
if [[ -n "$parent" ]]; then
	parents=(-p "$(git rev-parse --verify "$parent^{commit}")")
fi
if [[ -z "$(git config user.email || true)" ]]; then
	export GIT_AUTHOR_NAME="${GIT_AUTHOR_NAME:-github-actions[bot]}"
	export GIT_AUTHOR_EMAIL="${GIT_AUTHOR_EMAIL:-41898282+github-actions[bot]@users.noreply.github.com}"
	export GIT_COMMITTER_NAME="${GIT_COMMITTER_NAME:-$GIT_AUTHOR_NAME}"
	export GIT_COMMITTER_EMAIL="${GIT_COMMITTER_EMAIL:-$GIT_AUTHOR_EMAIL}"
fi

git_dir="$(git rev-parse --absolute-git-dir)"
index="$(mktemp -d)/index"
trap 'rm -rf "$(dirname "$index")"' EXIT
# -f adds every file of the tree, whatever an ignore file of the repository names.
GIT_INDEX_FILE="$index" git --git-dir="$git_dir" --work-tree="$tree" -C "$tree" add -A -f .
tree_id="$(GIT_INDEX_FILE="$index" git --git-dir="$git_dir" write-tree)"
commit="$(git commit-tree "$tree_id" ${parents[@]+"${parents[@]}"} -m "Dart packages $tag")"
git tag "$tag" "$commit"
echo "$commit"
