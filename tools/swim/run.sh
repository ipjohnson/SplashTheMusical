#!/usr/bin/env bash
# Transpiles DeathRattleDazzle with InauguralSwim and holds its TypeScript, Dart and Java to .NET's coordinates.
#
# It runs tools/swim/check.sh, which installs swim and fails when swim check prints a problem of
# tools/swim/death-rattle-dazzle.swim.json. That file's units are the engine's folder and its probe's,
# tests/SplashTheMusical.Tests/Transpile/DeathRattleDazzle. It then writes the three targets with swim build,
# type-checks the TypeScript with tsc, which npm installs at the version of the package's package.json, under the
# package's tsconfig.json, and runs the probe with node, dart and java, the mains of tools/swim/death-rattle-dazzle. Each
# target's lines are held to the lines of the layout dread in tests/SplashTheMusical.Tests/Transpile/layout-probe.txt,
# which .NET's run of the same probe writes. It fails on a refusal of swim, on an error of tsc, on a target that does
# not build or run, and on a line that differs from .NET's. A target whose tool is missing is skipped, and so is tsc
# without npm, unless STM_REQUIRE_TARGETS is true, as CI sets it, and then it fails. Everything goes to
# .artifacts/swim-death-rattle-dazzle.
#
# The way it builds, type-checks, runs and compares the targets follows tests/rrk/run.sh of InauguralSwim, which
# THIRD-PARTY-NOTICES.md lists.
#
# With the argument Pele it does the same for src/SplashTheMusical.Layout/Pele, the engine of the layout dread.next:
# tools/swim/pele.swim.json, the probe of tests/SplashTheMusical.Tests/Transpile/Pele, the mains of tools/swim/pele and
# the lines of tests/SplashTheMusical.Tests/Transpile/pele-probe.txt, in .artifacts/swim-pele.
#
#   tools/swim/run.sh                         the InauguralSwim.Tool of .config/dotnet-tools.json
#   tools/swim/run.sh Pele                    the same for the engine of the layout dread.next
#   SWIM_ROOT=<folder> tools/swim/run.sh      the checkout of InauguralSwim in that folder, as it is
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/tools/swim"
engine="${1:-DeathRattleDazzle}"
name="$(sed -e 's/\([a-z]\)\([A-Z]\)/\1-\2/g' <<< "$engine" | tr '[:upper:]' '[:lower:]')"
main="$here/$name"
config="$here/$name.swim.json"
run="$repo/.artifacts/swim-$name"
if [[ "$engine" == Pele ]]; then
	expected="$repo/tests/SplashTheMusical.Tests/Transpile/pele-probe.txt"
	layout=pele
else
	expected="$repo/tests/SplashTheMusical.Tests/Transpile/layout-probe.txt"
	layout=dread
fi

case "${STM_REQUIRE_TARGETS:-}" in
	[Tt][Rr][Uu][Ee]) require=true ;;
	*) require=false ;;
esac

# check.sh empties the run's folder, installs swim, and runs swim check.
bash "$here/check.sh" "$engine"
source "$here/swim.sh"
swim_setup "$run/setup.txt" > /dev/null

echo "swim build"
if ! swim build --config "$config" > "$run/build-files.txt" 2> "$run/refused.txt"; then
	sed -e "s|$repo/||g" "$run/refused.txt" >&2
	echo "swim build failed. Its problems are above." >&2
	exit 1
fi
echo "swim build wrote $(wc -l < "$run/build-files.txt" | tr -d ' ') files"

grep "^$layout " "$expected" > "$run/dotnet.txt" || true
if [[ ! -s "$run/dotnet.txt" ]]; then
	echo "${expected#"$repo/"} has no line of $layout. mise run probe writes them." >&2
	exit 1
fi
echo ".NET: $(wc -l < "$run/dotnet.txt" | tr -d ' ') lines of $layout in ${expected##*/}"

failed=()
skipped=()
ran=()

# Compares a target's lines with .NET's and prints each line that differs with both values.
compare() {
	local target="$1"
	if awk -v target="$target" '
		FILENAME == ARGV[1] { expected[FNR] = $0; e = FNR; next }
		{ actual[FNR] = $0; a = FNR }
		END {
			bad = 0
			for (i = 1; i <= (e > a ? e : a); i++) {
				left = i in expected ? "\"" expected[i] "\"" : "no line"
				right = i in actual ? "\"" actual[i] "\"" : "no line"
				if (left != right) {
					printf("%s: line %d differs. .NET gives %s and %s gives %s.\n", target, i, left, target, right)
					bad = 1
				}
			}
			exit bad
		}' "$run/dotnet.txt" "$run/$target.txt" >&2; then
		echo "$target: the $(wc -l < "$run/dotnet.txt" | tr -d ' ') lines are .NET's"
		ran+=("$target")
	else
		failed+=("$target")
	fi
}

# Skips a target whose tool is missing, or fails it when STM_REQUIRE_TARGETS is true.
missing() {
	local target="$1" reason="$2"
	if [[ "$require" == true ]]; then
		echo "$target: $reason STM_REQUIRE_TARGETS is true, so a missing tool fails the run." >&2
		failed+=("$target")
	else
		echo "$target: skipped. $reason"
		skipped+=("$target")
	fi
}

# Type-checks the TypeScript package with its own typescript and tsconfig.json, writing nothing, and prints each error.
check_ts() {
	if ! (cd "$run/ts" && npm install --no-audit --no-fund --loglevel=error) > "$run/npm.txt" 2>&1; then
		cat "$run/npm.txt" >&2
		echo "tsc: npm install in $run/ts failed, so tsc did not run." >&2
		return 1
	fi
	if (cd "$run/ts" && npx --no-install tsc --noEmit -p .) > "$run/tsc.txt" 2>&1; then
		echo "tsc: no error"
		return 0
	fi
	cat "$run/tsc.txt" >&2
	echo "tsc: $(grep -c 'error TS' "$run/tsc.txt" || true) errors in the TypeScript." >&2
	return 1
}

# Each runs in an if, where set -e does not stop at a failed command, so the commands are joined with &&.
run_ts() {
	cp "$main/main.ts" "$run/ts/main.ts" &&
		(cd "$run/ts" && node --experimental-strip-types --no-warnings main.ts) > "$run/ts.txt"
}

run_dart() {
	mkdir -p "$run/dart/bin" &&
		cp "$main/main.dart" "$run/dart/bin/main.dart" &&
		(cd "$run/dart" && dart pub get > /dev/null && dart run bin/main.dart) > "$run/dart.txt"
}

run_java() {
	local folder="$run/java"
	cp "$main/Main.java" "$folder/src/main/java/stm/Main.java" &&
		find "$folder/src/main/java" -name '*.java' > "$folder/sources.txt" &&
		"$javac" -Xlint:all -Werror -d "$folder/classes" "@$folder/sources.txt" &&
		"$java" -cp "$folder/classes" stm.Main > "$run/java.txt"
}

echo "TypeScript"
if ! node --experimental-strip-types -e 0 > /dev/null 2>&1; then
	missing ts "This needs a node that strips types, 22.6 or later."
else
	echo "node $(node --version)"
	if ! npm --version > /dev/null 2>&1; then
		missing tsc "This needs npm on the path, which installs the package's typescript."
	elif ! check_ts; then
		failed+=(tsc)
	fi
	if run_ts; then
		compare ts
	else
		echo "ts: the probe did not build or run." >&2
		failed+=(ts)
	fi
fi

echo "Dart"
if ! dart --version > /dev/null 2>&1; then
	missing dart "This needs the Dart SDK on the path."
else
	dart --version 2>&1
	if run_dart; then
		compare dart
	else
		echo "dart: the probe did not build or run." >&2
		failed+=(dart)
	fi
fi

echo "Java"
if [[ -n "${JAVA_HOME:-}" ]]; then
	javac="$JAVA_HOME/bin/javac"
	java="$JAVA_HOME/bin/java"
else
	javac=javac
	java=java
fi
if ! { "$javac" -version && "$java" -version; } > /dev/null 2>&1; then
	missing java "This needs a JDK on the path or in JAVA_HOME."
else
	"$java" -version 2>&1 | head -n 1
	if run_java; then
		compare java
	else
		echo "java: the probe did not build or run." >&2
		failed+=(java)
	fi
fi

if [[ ${#failed[@]} -gt 0 ]]; then
	echo "Failed: ${failed[*]}." >&2
	exit 1
fi
if [[ ${#skipped[@]} -gt 0 ]]; then
	echo "Passed on ${ran[*]:-no target}, with ${skipped[*]} skipped."
else
	echo "Passed: ${ran[*]} each gave .NET's $(wc -l < "$run/dotnet.txt" | tr -d ' ') lines, and tsc found no error."
fi
