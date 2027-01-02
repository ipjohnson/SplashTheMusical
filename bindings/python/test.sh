#!/usr/bin/env bash
# Installs a wheel in an environment of its own and runs tests/ with it, which hold its SVGs to .NET's.
#
#   bindings/python/test.sh [<wheel>]      the wheel that build.sh wrote when none is given
#   STM_APP_PROBE_DIR=<folder> ...         the files of AppProbeTests.WritesTheFilesWhenAsked, when they are written
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/../.."
python="${PYTHON:-python3}"
wheel="${1:-$(ls .artifacts/python/wheels/*.whl)}"

if [ -z "${STM_APP_PROBE_DIR:-}" ]; then
	export STM_APP_PROBE_DIR=.artifacts/python/probe
	dotnet run --project tests/SplashTheMusical.Tests -- \
		--filter "FullyQualifiedName~SplashTheMusical.Tests.Transpile.AppProbeTests.WritesTheFilesWhenAsked"
fi

environment=.artifacts/python/environment
rm -rf "$environment"
"$python" -m venv "$environment"
bin="$environment/bin"
[ -d "$bin" ] || bin="$environment/Scripts"
"$bin/python" -m pip install --no-index --disable-pip-version-check "$wheel"
"$bin/python" -I -m unittest discover -v -s bindings/python/tests
