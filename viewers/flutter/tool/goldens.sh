#!/usr/bin/env bash
# Rewrites test/goldens with flutter_svg's drawing on Linux x64, where the flutter-viewer job of ci.yml holds the
# goldens, in a Docker container with that job's Flutter. A host of another system or another processor draws glyphs
# otherwise, so the golden tests run on Linux only. It needs Docker and the pub package of mise run transpiled.
#
#   viewers/flutter/tool/goldens.sh
#
# The container copies the package and reads the corpus, the fonts and the animation fixtures from a read-only mount,
# so the checkout's .dart_tool and pubspec.lock stay as they are.
set -euo pipefail

# The Flutter of the flutter-viewer job of .github/workflows/ci.yml. Change both together.
flutter_version=3.50.1

here="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
repo="$(cd "$here/../.." && pwd)"
if [ ! -f "$repo/.artifacts/transpiled/pub/pubspec.yaml" ]; then
	echo "goldens: .artifacts/transpiled/pub is missing. Run mise run transpiled first." >&2
	exit 2
fi

image="stm-flutter-goldens:$flutter_version"
docker build --quiet --platform linux/amd64 --build-arg "FLUTTER_VERSION=$flutter_version" -t "$image" \
	-f "$here/tool/goldens.Dockerfile" "$here/tool" >/dev/null
mkdir -p "$here/test/goldens"
docker run --rm --platform linux/amd64 \
	-v "$repo:/repo:ro" \
	-v "$here/test/goldens:/goldens" \
	"$image" bash -euo pipefail -c '
		mkdir -p /work/viewers /work/.artifacts/transpiled /work/tools/oracle /work/tests/SplashTheMusical.Tests/Fixtures
		cp -R /repo/viewers/flutter /work/viewers/flutter
		rm -rf /work/viewers/flutter/.dart_tool /work/viewers/flutter/build /work/viewers/flutter/test/goldens
		cp -R /repo/.artifacts/transpiled/pub /work/.artifacts/transpiled/pub
		ln -s /repo/corpus /work/corpus
		ln -s /repo/tools/oracle/fonts /work/tools/oracle/fonts
		ln -s /repo/tests/SplashTheMusical.Tests/Fixtures/Animation /work/tests/SplashTheMusical.Tests/Fixtures/Animation
		cd /work/viewers/flutter
		flutter pub get >/dev/null
		flutter test --update-goldens test/golden_test.dart
		rm -f /goldens/*.png
		cp test/goldens/*.png /goldens/
	'
echo "goldens: wrote $(find "$here/test/goldens" -name '*.png' | wc -l | tr -d ' ') goldens to viewers/flutter/test/goldens"
