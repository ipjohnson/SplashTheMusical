# Sourced by tools/swim/check.sh, tools/swim/run.sh and tools/packages/transpiled.sh, which set repo to the repository's
# folder first. swim_setup installs the command swim, and swim runs it with its arguments.
#
# The command is InauguralSwim.Tool at the version of .config/dotnet-tools.json, which dotnet tool restore installs. With
# SWIM_ROOT set, it is the command of the checkout of InauguralSwim in that folder, as it is, which swim_setup builds.

# Installs or builds the command, writing the output of the restore or the build to the file $1.
swim_setup() {
	local log="$1"
	if [[ -n "${SWIM_ROOT:-}" ]]; then
		swim_root="$(cd "$SWIM_ROOT" && pwd)"
		echo "InauguralSwim: the checkout in $swim_root"
		# InauguralSwim's own global.json and props apply only from its folder.
		if ! (cd "$swim_root" && dotnet build src/InauguralSwim.Cli -c Release -v q --nologo) > "$log" 2>&1; then
			cat "$log" >&2
			echo "The build of swim in $swim_root failed." >&2
			return 1
		fi
	else
		swim_root=""
		if ! (cd "$repo" && dotnet tool restore) > "$log" 2>&1; then
			cat "$log" >&2
			echo "dotnet tool restore of .config/dotnet-tools.json failed." >&2
			return 1
		fi
		echo "InauguralSwim: InauguralSwim.Tool $(sed -n -e 's/.*"version": *"\([^"]*\)".*/\1/p' "$repo/.config/dotnet-tools.json" | tail -n 1)"
	fi
}

swim() {
	if [[ -n "${swim_root:-}" ]]; then
		(cd "$swim_root" && dotnet run --no-build --project src/InauguralSwim.Cli -c Release -- "$@")
	else
		(cd "$repo" && dotnet tool run swim -- "$@")
	fi
}
