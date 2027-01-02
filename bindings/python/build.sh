#!/usr/bin/env bash
# Publishes the native library for this machine and writes the wheel that holds it to .artifacts/python/wheels. The last
# line it prints is the wheel's path from the root of the repository.
#
#   bindings/python/build.sh                a wheel for this machine, whose Linux tag only installs here
#   PYTHON=<python> bindings/python/build.sh
#
# Native AOT builds for the operating system it runs on, so CI runs this on each platform. A wheel for other Linux
# machines needs a library linked against an old glibc, so CI runs it in a manylinux image, which sets AUDITWHEEL_PLAT.
# auditwheel then fails on a library that needs a newer glibc than the tag says.
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")/../.."
python="${PYTHON:-python3}"
wheels=.artifacts/python/wheels

case "$(uname -s)" in
	Darwin) os=osx extension=dylib ;;
	Linux) os=linux extension=so ;;
	MINGW* | MSYS* | CYGWIN*) os=win extension=dll ;;
	*) echo "There is no wheel for $(uname -s)." >&2; exit 2 ;;
esac

# The machine Python runs on. Git's bash on Windows for Arm is an x64 program, so its uname gives x86_64.
case "$("$python" -c 'import sysconfig; print(sysconfig.get_platform())')" in
	*arm64 | *aarch64) cpu=arm64 ;;
	*amd64 | *x86_64) cpu=x64 ;;
	*) cpu=$([ "$(uname -m)" = arm64 ] && echo arm64 || echo x64) ;;
esac

rid="$os-$cpu"
published=".artifacts/python/native/$rid"
rm -rf "$published" "$wheels"
dotnet publish src/SplashTheMusical.Native -r "$rid" -o "$published" -warnaserror -nologo >&2
library="$published/SplashTheMusical.Native.$extension"

case "$rid" in
	osx-*)
		minimum=$(otool -l "$library" | awk '/minos/ { print $2; exit }')
		platform="macosx_${minimum//./_}_$([ "$cpu" = x64 ] && echo x86_64 || echo arm64)"
		;;
	linux-*) platform="${AUDITWHEEL_PLAT:-linux_$(uname -m)}" ;;
	win-*) platform="win_$([ "$cpu" = x64 ] && echo amd64 || echo arm64)" ;;
esac

root=$("$python" -c 'import os; print(os.getcwd())')
STM_LIBRARY="$root/$library" STM_WHEEL_PLATFORM="$platform" \
	"$python" -m pip wheel --no-deps --disable-pip-version-check -w "$wheels" bindings/python >&2

wheel=$(ls "$wheels"/*.whl)
if [ -n "${AUDITWHEEL_PLAT:-}" ]; then
	auditwheel repair --plat "$AUDITWHEEL_PLAT" -w "$wheels/checked" "$wheel" >&2
	rm "$wheel"
	mv "$wheels"/checked/*.whl "$wheels"
	rmdir "$wheels/checked"
	wheel=$(ls "$wheels"/*.whl)
fi

ls -l "$library" "$wheel" >&2
echo "$wheel"
