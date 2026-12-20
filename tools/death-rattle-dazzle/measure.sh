#!/usr/bin/env bash
# Measures layout: dread for mise run death-rattle-dazzle-scores and mise run death-rattle-dazzle-sheet.
#
#   measure.sh scores <label> [--commit <commit> | --build <folder>] [--engine]
#   measure.sh difference <before label> <after label>
#   measure.sh sheet <label> [--commit <commit> | --build <folder>] [--engine] [--cases <cases>]
#   measure.sh pair <label> <label>
#
# It builds tests/SplashTheMusical.Conformance from this checkout and runs the writers of DreadMeasureTests. With
# --commit it extracts the commit with git archive into .artifacts/death-rattle-dazzle/builds/<sha>, builds its core
# there, and runs this checkout's tool with that build's SplashTheMusical.dll and SplashTheMusical.Layout.dll in
# place of its own, so every build is measured with this checkout's gate and scores. --build names such a folder of
# a build. Without either it measures this checkout. Everything goes to .artifacts/death-rattle-dazzle.
set -euo pipefail
cd "$(dirname "$0")/../.."
root=$PWD
out="$root/.artifacts/death-rattle-dazzle"
tool="$root/.artifacts/bin/SplashTheMusical.Conformance/release"
filter="FullyQualifiedName=SplashTheMusical.Conformance.DeathRattleDazzle.DreadMeasureTests"

usage() {
	sed -n '4,7p' "$0" | sed 's/^# //' >&2
	exit 2
}

[ $# -ge 1 ] || usage
mode=$1
shift
labels=()
commit=""
build=""
engine=""
cases=""
while [ $# -gt 0 ]; do
	case $1 in
		--commit) commit=${2:-}; shift 2 ;;
		--build) build=${2:-}; shift 2 ;;
		--engine) engine=1; shift ;;
		--cases) cases=${2:-}; shift 2 ;;
		*) [ -n "$1" ] && labels+=("$1"); shift ;;
	esac
done

if [ -n "$commit" ] && [ -n "$build" ]; then
	echo "give --commit or --build, not both" >&2
	exit 2
fi

dotnet build tests/SplashTheMusical.Conformance -c Release -v q --nologo

# Runs one writer of DreadMeasureTests with the tool in folder $1 and the variables the caller exported.
run_writer() {
	dotnet "$1/SplashTheMusical.Conformance.dll" --filter "$filter.$2" --output Detailed
}

# Puts a copy of the tool in folder $1 with the core of $build, or this checkout's, and sets $described.
prepare() {
	described="this checkout at $(git rev-parse --short HEAD)"
	if [ -n "$(git status --porcelain -- src)" ]; then
		described="$described, with changes under src"
	fi
	if [ -n "$commit" ]; then
		local sha
		sha=$(git rev-parse --verify "$commit^{commit}")
		local source="$out/builds/$sha"
		if [ ! -f "$source/.built" ]; then
			rm -rf "$source"
			mkdir -p "$source"
			git archive "$sha" src Directory.Build.props Directory.Packages.props global.json nuget.config | tar -x -C "$source"
			dotnet build "$source/src/SplashTheMusical/SplashTheMusical.csproj" -c Release -v q --nologo
			touch "$source/.built"
		fi
		build="$source/.artifacts/bin/SplashTheMusical/release"
		described="$commit, $(git log -1 --format='%h %s' "$sha")"
	elif [ -n "$build" ]; then
		described="the build in $build"
	fi

	rm -rf "$1"
	mkdir -p "$1"
	cp -R "$tool/." "$1/"
	if [ -n "$build" ]; then
		for file in SplashTheMusical.dll SplashTheMusical.Layout.dll; do
			[ -f "$build/$file" ] || { echo "$build has no $file" >&2; exit 1; }
			cp "$build/$file" "$1/"
			rm -f "$1/${file%.dll}.pdb"
			[ -f "$build/${file%.dll}.pdb" ] && cp "$build/${file%.dll}.pdb" "$1/"
		done
	fi
}

case $mode in
	scores)
		[ ${#labels[@]} -eq 1 ] || usage
		prepare "$out/bin/${labels[0]}"
		STM_DREAD_SCORES="${labels[0]}" STM_DREAD_BUILD="$described" STM_DREAD_ENGINE="$engine" \
			run_writer "$out/bin/${labels[0]}" WritesTheScoresWhenAsked
		;;
	difference)
		[ ${#labels[@]} -eq 2 ] || usage
		STM_DREAD_DIFFERENCE="${labels[0]},${labels[1]}" run_writer "$tool" WritesTheDifferenceWhenAsked
		;;
	sheet)
		[ ${#labels[@]} -eq 1 ] || usage
		prepare "$out/bin/${labels[0]}"
		STM_DREAD_SHEET="${labels[0]}" STM_DREAD_SHEET_CASES="$cases" STM_DREAD_ENGINE="$engine" \
			run_writer "$out/bin/${labels[0]}" WritesTheSheetWhenAsked
		node tools/oracle/death-rattle-dazzle-sheet.mjs "$out/sheets/${labels[0]}/index.html" "$out/sheets/${labels[0]}/png"
		;;
	pair)
		[ ${#labels[@]} -eq 2 ] || usage
		STM_DREAD_PAIR="${labels[0]},${labels[1]}" run_writer "$tool" WritesThePairWhenAsked
		page="$out/sheets/${labels[0]}-against-${labels[1]}"
		node tools/oracle/death-rattle-dazzle-sheet.mjs "$page/index.html" "$page/png"
		;;
	*)
		usage
		;;
esac
