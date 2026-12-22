#!/usr/bin/env bash
# Builds splash-the-musical-editor with build.sh, and runs its tests in node in the host project, which installs the
# package's tarball as a page would: the language against SourceClassifier.classify, the lint marks and the pairing
# with a fake <stm-diagram>. It needs the tarball of splash-the-musical that tools/packages/transpiled.sh writes.
#
#   viewers/editor-web/test.sh
#   viewers/editor-web/test.sh --no-build     tests what build.sh wrote last
set -euo pipefail

repo="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
here="$repo/viewers/editor-web"
host="$repo/.artifacts/editor-web/host"

if [[ "${1:-}" != "--no-build" ]]; then
	bash "$here/build.sh"
fi
if [[ ! -d "$host/node_modules/splash-the-musical-editor" ]]; then
	echo "This needs the host that viewers/editor-web/build.sh writes to .artifacts/editor-web/host." >&2
	exit 1
fi

cp "$here"/test/*.test.mjs "$host/"
(cd "$host" && node --test --test-reporter=spec ./*.test.mjs)
