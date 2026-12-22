#!/usr/bin/env bash
# Checks the Flutter viewer viewers/flutter and its example over the pub package of mise run transpiled: dart format,
# flutter analyze of both and the package's tests. The golden tests run on Linux only, as test/golden_test.dart says.
# A failed golden writes its images to viewers/flutter/test/failures.
#
#   viewers/flutter/tool/check.sh
set -euo pipefail

here="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
repo="$(cd "$here/../.." && pwd)"

if ! command -v flutter >/dev/null 2>&1; then
	echo "flutter-viewer: flutter is not on PATH. Install the Flutter SDK and add its bin folder to PATH, such as" >&2
	echo "  export PATH=\"\$HOME/flutter/flutter/bin:\$PATH\"" >&2
	exit 2
fi
if [ ! -f "$repo/.artifacts/transpiled/pub/pubspec.yaml" ]; then
	echo "flutter-viewer: .artifacts/transpiled/pub is missing. Run mise run transpiled first." >&2
	exit 2
fi

flutter --version | head -n 1
bash "$here/tool/prepare-example.sh"
(cd "$here" && flutter pub get >/dev/null)
(cd "$here/example" && flutter pub get >/dev/null)

echo "dart format"
(cd "$here" && dart format --line-length 120 --output none --set-exit-if-changed lib test tool example/lib)

echo "flutter analyze"
(cd "$here" && flutter analyze --fatal-infos --no-pub)
(cd "$here/example" && flutter analyze --fatal-infos --no-pub)

echo "flutter test"
(cd "$here" && flutter test --no-pub)
