#!/usr/bin/env bash
# Checks that InauguralSwim takes a part of STM as the units of its file of tools/swim: DeathRattleDazzle, the engine of
# the layout dread, or the part the first argument names, such as PickwickTriplets, a layout engine's folder of
# src/SplashTheMusical.Layout, or Mockup, the mockup type with the code it reaches.
#
# It installs InauguralSwim.Tool at the version of .config/dotnet-tools.json, as tools/swim/swim.sh says, and runs swim
# check on the part's file of tools/swim, such as death-rattle-dazzle.swim.json, whose targets are ts, dart and java. An
# engine's first unit is its folder alone. A last unit may be a probe, as DeathRattleDazzle's and Mockup's are, which
# tools/swim/run.sh and tools/swim/mockup.sh build and run after this check. It prints what swim check prints, and fails
# when swim check fails or prints a line that is not a warning. The way it runs the check follows tests/stm/run.sh of
# InauguralSwim, which THIRD-PARTY-NOTICES.md lists.
#
#   tools/swim/check.sh                         DeathRattleDazzle, with the InauguralSwim.Tool of the manifest
#   tools/swim/check.sh PickwickTriplets        PickwickTriplets
#   tools/swim/check.sh Mockup                  the mockup type, tools/swim/mockup.swim.json
#   SWIM_ROOT=<folder> tools/swim/check.sh      the checkout of InauguralSwim in that folder, as it is
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/swim"
engine="${1:-DeathRattleDazzle}"
# PickwickTriplets gives pickwick-triplets, the name of the part's file and of its folder in .artifacts.
name="$(sed -e 's/\([a-z]\)\([A-Z]\)/\1-\2/g' <<< "$engine" | tr '[:upper:]' '[:lower:]')"
config="$here/$name.swim.json"
[[ -f "$config" ]] || { echo "No tools/swim/$name.swim.json for $engine." >&2; exit 1; }
run="$repo/.artifacts/swim-$name"
rm -rf "$run"
mkdir -p "$run"

source "$here/swim.sh"
swim_setup "$run/build.txt"

echo "swim check of tools/swim/$name.swim.json"
status=0
swim check --config "$config" > "$run/swim.txt" 2>&1 || status=$?
sed -e "s|$repo/||g" "$run/swim.txt"

problems="$(grep -v -c -e ': warning: ' -e '^$' "$run/swim.txt" || true)"
if [[ $status -ne 0 || $problems -ne 0 ]]; then
	echo "swim check exited with $status and printed $problems problems of tools/swim/$name.swim.json." >&2
	exit 1
fi
echo "swim check printed no problem of tools/swim/$name.swim.json."
