#!/usr/bin/env bash
# Adds finds of the differential fuzzer to the corpus and rewrites every file the new cases change, so the conformance
# tests pass on the result. .github/workflows/fuzz-differential.yml runs it on macOS, where the committed oracle output
# was written, before it opens its pull request.
#
#   tools/fuzz/add-finds.sh <finds folder> [issue]
#
# It runs tools/oracle/add.mjs, which writes the cases with their oracle files, and stops when that adds no case. It
# then rewrites corpus/l4 from both SVGs of every case and lists each new difference in corpus/ledger/<type>.txt under
# `bug <issue>`, #286 when no issue is given. It changes no committed oracle file of an existing case.
set -Eeuo pipefail
trap 'echo "add-finds failed at tools/fuzz/add-finds.sh:$LINENO: $BASH_COMMAND" >&2' ERR

if [ $# -lt 1 ]; then
	echo "usage: tools/fuzz/add-finds.sh <finds folder> [issue]" >&2
	exit 2
fi
finds="$(cd "$1" && pwd)"
issue="${2:-#286}"
repo="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$repo"

test -d tools/oracle/node_modules || npm ci --prefix tools/oracle --no-audit --no-fund

node tools/oracle/add.mjs "$finds"
if [ -z "$(git status --porcelain -- corpus)" ]; then
	echo "add.mjs added no case, because every find is already a case of its type"
	exit 0
fi

conformance() {
	dotnet run --project tests/SplashTheMusical.Conformance -- --filter "$1" >"$work/$2.log" 2>&1 ||
		{ tail -40 "$work/$2.log" >&2; return 1; }
}

work="$repo/.artifacts/fuzz/add-finds"
rm -rf "$work"
mkdir -p "$work"

# facts.mjs writes the oracle files to a scratch folder, because only its SVGs are needed.
echo "writing STM's and mermaid.js's SVGs of every case"
STM_SVG_DIR="$work/stm-svg" conformance "FullyQualifiedName=SplashTheMusical.Conformance.StmSvgsTests.WritesStmsSvgsWhenAsked" stm-svg
node tools/oracle/facts.mjs corpus "$work/oracle" "$work/oracle-svg" >"$work/oracle.log"
echo "rewriting corpus/l4"
node tools/oracle/raster.mjs corpus "$work/oracle-svg" "$work/stm-svg" corpus/l4 "$work/raster" >"$work/raster.log"

echo "listing the new differences under bug $issue"
STM_WRITE_LEDGER="$issue" conformance "FullyQualifiedName=SplashTheMusical.Conformance.LedgerTests.StmDiffersOnlyWhereTheCommittedLedgersListIt" ledger

git status --short -- corpus
