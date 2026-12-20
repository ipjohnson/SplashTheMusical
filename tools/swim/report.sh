#!/usr/bin/env bash
# Reports what InauguralSwim refuses in all of STM, the units of tools/swim/stm.swim.json, and exits 0 whatever it finds.
#
# It fetches InauguralSwim at the head of its main into .artifacts/inauguralswim-main, builds its command, and runs swim
# check. It writes the number of problems by rule and by folder to .artifacts/swim-stm/report.md, and to the step summary
# of a GitHub job. When swim check reports no problem, it runs swim build, tsc on the TypeScript and dart analyze on the
# Dart, and reports each. It does not fail on a problem, a refusal, a build that fails or a missing tool. Each of those
# goes in the report, and on GitHub as a warning. The pinned jobs of tools/swim/check.sh and run.sh fail on problems.
#
#   tools/swim/report.sh                        InauguralSwim at the head of its main
#   SWIM_REF=<commit> tools/swim/report.sh      InauguralSwim at that commit or branch
#   SWIM_ROOT=<folder> tools/swim/report.sh     the checkout of InauguralSwim in that folder, as it is
set -uo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
config="$repo/tools/swim/stm.swim.json"
run="$repo/.artifacts/swim-stm"
report="$run/report.md"
url=https://github.com/ipjohnson/InauguralSwim
ref="${SWIM_REF:-main}"
rm -rf "$run"
mkdir -p "$run"

say() { printf '%s\n' "$*" >> "$report"; }
warn() {
	echo "$*" >&2
	[[ -n "${GITHUB_ACTIONS:-}" ]] && echo "::warning title=swim-stm::$*"
	say "$*"
	say ""
}
finish() {
	cat "$report"
	[[ -n "${GITHUB_STEP_SUMMARY:-}" ]] && cat "$report" >> "$GITHUB_STEP_SUMMARY"
	exit 0
}

say "## InauguralSwim on all of STM"
say ""

if [[ -n "${SWIM_ROOT:-}" ]]; then
	root="$(cd "$SWIM_ROOT" && pwd)"
else
	root="$repo/.artifacts/inauguralswim-main"
	if [[ ! -d "$root/.git" ]]; then
		rm -rf "$root"
		git init -q "$root" && git -C "$root" remote add origin "$url.git"
	fi
	if ! { git -C "$root" fetch -q --depth 1 origin "$ref" && git -C "$root" checkout -q --force --detach FETCH_HEAD; }; then
		warn "The fetch of InauguralSwim at $ref failed, so nothing was checked."
		finish
	fi
fi
commit="$(git -C "$root" rev-parse HEAD 2>/dev/null || echo unknown)"
say "InauguralSwim at \`$commit\`, on \`tools/swim/stm.swim.json\`."
say ""

cli="$root/src/InauguralSwim.Cli"
if ! (cd "$root" && dotnet build "$cli" -c Release -v q --nologo) > "$run/build.txt" 2>&1; then
	tail -n 30 "$run/build.txt" >&2
	warn "The build of swim failed, so nothing was checked. .artifacts/swim-stm/build.txt has its output."
	finish
fi

swim() { (cd "$root" && dotnet run --no-build --project "$cli" -c Release -- "$@"); }

status=0
swim check --config "$config" > "$run/swim.txt" 2>&1 || status=$?
sed -i.bak -e "s|$repo/||g" "$run/swim.txt" && rm -f "$run/swim.txt.bak"

# A problem is a line `file:line: rule: message`. Warnings and blank lines are not problems.
grep -v -e ': warning: ' -e '^$' "$run/swim.txt" > "$run/problems.txt" || true
problems="$(wc -l < "$run/problems.txt" | tr -d ' ')"
warnings="$(grep -c -e ': warning: ' "$run/swim.txt" || true)"

if [[ $problems -ne 0 || $status -ne 0 ]]; then
	warn "swim check exited with $status and reported $problems problems and $warnings warnings."
	if grep -q -e ': csharp: ' "$run/problems.txt"; then
		say "A \`csharp\` problem means a unit does not compile, and swim checks nothing else until it does."
		say ""
	fi
	say "| Rule | Problems |"
	say "|---|---:|"
	awk -F': ' 'NF >= 3 { print $2 } NF < 3 { print "(other)" }' "$run/problems.txt" | sort | uniq -c | sort -rn |
		awk '{ n = $1; $1 = ""; sub(/^ /, ""); printf("| %s | %d |\n", $0, n) }' >> "$report"
	say ""
	say "| Project | Problems |"
	say "|---|---:|"
	awk -F':' '{ print $1 }' "$run/problems.txt" | awk -F'/' '{ print ($1 == "src" ? $1 "/" $2 : "(other)") }' |
		sort | uniq -c | sort -rn | awk '{ printf("| %s | %d |\n", $2, $1) }' >> "$report"
	say ""
	say "| Folder | Problems |"
	say "|---|---:|"
	# The folder is the file's path up to its third part, such as src/SplashTheMusical/Diagrams, or its fourth under Diagrams.
	awk -F':' '{ print $1 }' "$run/problems.txt" |
		awk -F'/' '{ if ($1 != "src") { print "(other)"; next } d = $1 "/" $2; if (NF > 3) d = d "/" $3; if ($3 == "Diagrams" && NF > 4) d = d "/" $4; print d }' |
		sort | uniq -c | sort -rn | head -n 40 |
		awk '{ printf("| %s | %d |\n", $2, $1) }' >> "$report"
	say ""
	say "\`.artifacts/swim-stm/swim.txt\` lists every problem."
	finish
fi

say "swim check reported no problem and $warnings warnings."
say ""

if ! swim build --config "$config" > "$run/build-files.txt" 2> "$run/refused.txt"; then
	sed -e "s|$repo/||g" "$run/refused.txt" | tail -n 30 >&2
	warn "swim build failed. .artifacts/swim-stm/refused.txt has its output."
	finish
fi
say "swim build wrote $(wc -l < "$run/build-files.txt" | tr -d ' ') files."
say ""

if npm --version > /dev/null 2>&1; then
	if ! (cd "$run/ts" && npm install --no-audit --no-fund --loglevel=error) > "$run/npm.txt" 2>&1; then
		warn "npm install in .artifacts/swim-stm/ts failed, so tsc did not run."
	elif (cd "$run/ts" && npx --no-install tsc --noEmit -p .) > "$run/tsc.txt" 2>&1; then
		say "tsc: no error."
		say ""
	else
		warn "tsc: $(grep -c 'error TS' "$run/tsc.txt" || true) errors. .artifacts/swim-stm/tsc.txt lists them."
	fi
else
	warn "tsc did not run, because npm is not on the path."
fi

if dart --version > /dev/null 2>&1; then
	if ! (cd "$run/dart" && dart pub get) > "$run/pub.txt" 2>&1; then
		warn "dart pub get in .artifacts/swim-stm/dart failed, so dart analyze did not run."
	elif (cd "$run/dart" && dart analyze --fatal-infos) > "$run/analyze.txt" 2>&1; then
		say "dart analyze: no issue."
		say ""
	else
		warn "dart analyze: $(grep -c -E '^ *(error|warning|info) ' "$run/analyze.txt" || true) issues. .artifacts/swim-stm/analyze.txt lists them."
	fi
else
	warn "dart analyze did not run, because the Dart SDK is not on the path."
fi

finish
