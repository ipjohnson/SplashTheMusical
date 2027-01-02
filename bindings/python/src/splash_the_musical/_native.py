"""The call of the native library, whose C interface is bindings/c/stm.h in STM's repository."""

from __future__ import annotations

import ctypes
import json
import sys
from dataclasses import dataclass
from functools import cache
from pathlib import Path

_ABI_VERSION = 1
_DRAWN = 0
_DIAGRAM_ERROR = 1
_ARGUMENT_ERROR = 2


@dataclass(frozen=True)
class Diagnostic:
    """A problem of a source. ``line`` and ``column`` count from 1, and are 0 when the place is not known."""

    severity: str
    """``error``, ``warning`` or ``info``."""
    message: str
    line: int
    column: int
    length: int
    """How many characters from the column on the problem is about, or 0."""
    code: str | None = None
    file: str | None = None
    """The file the problem is in, when it is not the source."""


@dataclass(frozen=True)
class Rendered:
    svg: str
    diagnostics: tuple[Diagnostic, ...]
    """What STM has to say of a diagram it drew, such as an icon it does not have."""


class DiagramError(ValueError):
    """The source is not a diagram STM draws, or it is past a limit."""

    def __init__(self, message: str, diagnostics: tuple[Diagnostic, ...] = ()) -> None:
        super().__init__(message, diagnostics)
        self.diagnostics = diagnostics
        first = next((item for item in diagnostics if item.severity == "error"), None)
        self.message = first.message if first else message
        """The first error, without its place."""
        self.line = first.line if first else 0
        self.column = first.column if first else 0

    def __str__(self) -> str:
        return f"{self.line}:{self.column}: {self.message}" if self.line else self.message


class _Buffer(ctypes.Structure):
    _fields_ = [("data", ctypes.c_void_p), ("length", ctypes.c_size_t)]

    def text(self) -> str:
        return ctypes.string_at(self.data, self.length).decode("utf-8") if self.length else ""


def draw(source: str, options: str) -> Rendered:
    library = _library()
    source_bytes = source.encode("utf-8")
    option_bytes = options.encode("utf-8")
    svg, report = _Buffer(), _Buffer()
    try:
        status = library.stm_render(
            source_bytes, len(source_bytes), option_bytes, len(option_bytes), ctypes.byref(svg), ctypes.byref(report)
        )
        svg_text, report_text = svg.text(), report.text()
    finally:
        library.stm_free(ctypes.byref(svg))
        library.stm_free(ctypes.byref(report))

    facts = json.loads(report_text) if report_text else {}
    diagnostics = _diagnostics(facts.get("diagnostics", ()), source)
    if status == _DRAWN:
        return Rendered(svg_text, diagnostics)

    message = facts.get("message", "STM ran out of memory.")
    if status == _DIAGRAM_ERROR:
        raise DiagramError(message, diagnostics)
    if status == _ARGUMENT_ERROR:
        raise ValueError(message)
    raise RuntimeError(f"STM failed: {message}")


def _diagnostics(items: list[dict], source: str) -> tuple[Diagnostic, ...]:
    if items and any(character > "\uffff" for character in source):
        lines = source.split("\n")
        for item in items:
            if "file" not in item and 0 < item["line"] <= len(lines) and item["column"] > 0:
                _count_characters(item, lines[item["line"] - 1])

    return tuple(Diagnostic(**item) for item in items)


def _count_characters(item: dict, line: str) -> None:
    """STM counts UTF-16 code units, and a Python string has one character where UTF-16 has a surrogate pair."""
    units = line.encode("utf-16-le", "surrogatepass")
    start = (item["column"] - 1) * 2
    end = start + item["length"] * 2
    item["column"] = len(units[:start].decode("utf-16-le", "replace")) + 1
    item["length"] = len(units[start:end].decode("utf-16-le", "replace"))


@cache
def _library() -> ctypes.CDLL:
    extension = {"win32": "dll", "darwin": "dylib"}.get(sys.platform, "so")
    path = Path(__file__).with_name(f"SplashTheMusical.Native.{extension}")
    if not path.is_file():
        raise OSError(
            f"{path} is missing. splash-the-musical has wheels for Windows, macOS and Linux with glibc, on x64 and arm64."
        )

    library = ctypes.CDLL(str(path))
    library.stm_abi_version.restype = ctypes.c_int32
    library.stm_abi_version.argtypes = []
    if library.stm_abi_version() != _ABI_VERSION:
        raise OSError(f"{path} is not the library of this version of splash-the-musical.")

    library.stm_render.restype = ctypes.c_int32
    library.stm_render.argtypes = [
        ctypes.c_char_p,
        ctypes.c_size_t,
        ctypes.c_char_p,
        ctypes.c_size_t,
        ctypes.POINTER(_Buffer),
        ctypes.POINTER(_Buffer),
    ]
    library.stm_free.restype = None
    library.stm_free.argtypes = [ctypes.POINTER(_Buffer)]
    return library
