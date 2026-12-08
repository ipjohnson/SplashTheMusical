#!/usr/bin/env bash
# Splits the corpus folders that hold cases into shards of the differential fuzz, which .github/workflows/fuzz-differential.yml
# runs in parallel, and prints the matrix as one line of JSON:
#
#   tools/fuzz/shards.sh <shards>
#   {"include":[{"shard":0,"types":"block,gantt,...","cases":1150},...]}
#
# The types take the seconds of the run each, so the shards differ by at most one type. A type goes to a shard with the
# fewest types, and of those to the one with the fewest cases, in the order of most cases first. Each shard lists its
# types by name, and a shard without types is left out. A folder STM parses no case of is listed too, and FuzzRunTests
# skips it.
set -Eeuo pipefail
trap 'echo "shards failed at tools/fuzz/shards.sh:$LINENO: $BASH_COMMAND" >&2' ERR

if [ $# -ne 1 ] || [ "$1" -lt 1 ]; then
	echo "usage: tools/fuzz/shards.sh <shards>" >&2
	exit 2
fi
cd "$(dirname "$0")/../../corpus"

for folder in */; do
	cases="$(find "$folder" -maxdepth 1 -name '*.mmd' | wc -l | tr -d ' ')"
	if [ "$cases" -gt 0 ]; then
		echo "$cases ${folder%/}"
	fi
done | LC_ALL=C sort -k1,1nr -k2,2 | awk -v shards="$1" '
	{
		best = 0
		for (s = 1; s < shards; s++)
		{
			if (types[s] < types[best] || (types[s] == types[best] && cases[s] < cases[best]))
			{
				best = s
			}
		}
		list[best] = list[best] (types[best] ? "," : "") $2
		types[best]++
		cases[best] += $1
	}
	END {
		for (s = 0; s < shards; s++)
		{
			printf "{\"shard\":%d,\"types\":\"%s\",\"cases\":%d}\n", s, list[s], cases[s]
		}
	}' | jq -sc '{include: map(select(.types != "") | .types |= (split(",") | sort | join(",")))}'
