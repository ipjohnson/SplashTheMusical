#!/usr/bin/env bash
# Merges the run folders of the shards of a differential fuzz, which .github/workflows/fuzz-differential.yml downloads,
# into one folder that tools/fuzz/pull-request.sh prepare reads.
#
#   tools/fuzz/merge.sh <out folder> <shard folder>...
#
# Each shard folder is what tools/fuzz/differential.sh writes to STM_FUZZ_DIR: report.md, finds/<type>/ and
# original/<type>/. The out folder gets the finds/ and original/ of every shard, which hold different types, and a
# report.md that counts the finds and then has each shard's report in turn, or says that a shard wrote none. It prints
# the count of finds.
set -Eeuo pipefail
trap 'echo "merge failed at tools/fuzz/merge.sh:$LINENO: $BASH_COMMAND" >&2' ERR

if [ $# -lt 2 ]; then
	echo "usage: tools/fuzz/merge.sh <out folder> <shard folder>..." >&2
	exit 2
fi
out="$1"
shift
rm -rf "$out"
mkdir -p "$out/finds" "$out/original"

reports=()
for shard in "$@"; do
	for folder in finds original; do
		if [ -d "$shard/$folder" ]; then
			cp -R "$shard/$folder/." "$out/$folder/"
		fi
	done
	if [ -f "$shard/report.md" ]; then
		reports+=("$(cat "$shard/report.md")")
	else
		reports+=("The shard \`$(basename "$shard")\` wrote no report, so it ended before its run did. Its log is in its artifact.")
	fi
done

finds="$(find "$out/finds" -name '*.mmd' | wc -l | tr -d ' ')"
{
	shards="$([ $# -eq 1 ] && echo "1 shard" || echo "$# shards")"
	echo "Differential fuzzing in $shards made $([ "$finds" -eq 1 ] && echo "1 find" || echo "$finds finds"). The report of each shard follows."
	for report in "${reports[@]}"; do
		printf '\n---\n\n%s\n' "$report"
	done
} >"$out/report.md"
echo "$finds"
