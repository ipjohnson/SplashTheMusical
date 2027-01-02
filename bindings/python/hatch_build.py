"""Puts the native library into the wheel and names the wheel for its platform. build.sh sets the variables."""

import os
from pathlib import Path

from hatchling.builders.hooks.plugin.interface import BuildHookInterface


class NativeLibraryHook(BuildHookInterface):
    def initialize(self, version, build_data):
        library = os.environ.get("STM_LIBRARY")
        platform = os.environ.get("STM_WHEEL_PLATFORM")
        if not library or not platform:
            raise RuntimeError("Build the wheel with bindings/python/build.sh, which builds the native library first.")

        library = Path(library)
        repository = Path(self.root).parent.parent
        package = "splash_the_musical"
        build_data["pure_python"] = False
        build_data["tag"] = f"py3-none-{platform}"
        build_data["force_include"].update(
            {
                str(library): f"{package}/{library.name}",
                str(repository / "LICENSE"): f"{package}/licenses/LICENSE",
                str(repository / "THIRD-PARTY-NOTICES.md"): f"{package}/licenses/THIRD-PARTY-NOTICES.md",
                str(library.parent / "DOTNET-THIRD-PARTY-NOTICES.txt"): f"{package}/licenses/DOTNET-THIRD-PARTY-NOTICES.txt",
            }
        )
