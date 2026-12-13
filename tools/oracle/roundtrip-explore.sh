#!/usr/bin/env bash
# Runs the random half of the oracle round trip with another seed than CI's: OracleSampleTests writes the random
# documents of every generator with STM_ORACLE_SEED=<seed>, and the oracle reads them.
#
#   tools/oracle/roundtrip-explore.sh [seed]        mise run oracle-explore [seed]
#
# The seed defaults to the current time in seconds. The run writes the documents, their facts and report.md to
# STM_EXPLORE_DIR, .artifacts/oracle-explore when it is not set. report.md lists each document mermaid.js refused
# with its text. The script fails only when a step fails, not when mermaid.js refuses a document, and prints the
# number of refused documents last.
set -Eeuo pipefail
trap 'echo "oracle-explore failed at tools/oracle/roundtrip-explore.sh:$LINENO: $BASH_COMMAND" >&2' ERR

repo="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$repo"
seed="${1:-$(date +%s)}"
folder="${STM_EXPLORE_DIR:-$repo/.artifacts/oracle-explore}"

test -d tools/oracle/node_modules || npm ci --prefix tools/oracle --no-audit --no-fund

echo "random documents with STM_ORACLE_SEED=$seed, written to $folder"
mkdir -p "$folder"
STM_ROUNDTRIP_DIR="$folder" STM_ORACLE_SEED="$seed" \
	dotnet run --project tests/SplashTheMusical.Tests -- --filter "FullyQualifiedName=SplashTheMusical.Tests.Generation.OracleSampleTests.WritesRandomDocumentsWhenAsked"
node tools/oracle/facts.mjs "$folder/random" "$folder/random" > "$folder/oracle.log"

report="$folder/report.md"
refused=$(grep -c '^err ' "$folder/oracle.log" || true)
{
	echo "# Oracle round trip with STM_ORACLE_SEED=$seed"
	echo
	echo "mermaid.js refused $refused of the random documents. To write the same documents:"
	echo
	echo '```bash'
	echo "STM_ORACLE_SEED=$seed mise run oracle-roundtrip"
	echo '```'
	{ grep '^err ' "$folder/oracle.log" || true; } | while IFS= read -r line; do
		rest="${line#err }"
		rest="${rest#"${rest%%[! ]*}"}"
		name="${rest%%: *}"
		echo
		echo "## random/$name"
		echo
		echo "${rest#*: }"
		echo
		echo '```mermaid'
		cat "$folder/random/$name.mmd"
		echo '```'
	done
} > "$report"

echo "mermaid.js refused $refused random documents of STM_ORACLE_SEED=$seed. The report is $report"
