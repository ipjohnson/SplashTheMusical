# The native library

`src/SplashTheMusical.Native` publishes STM as a shared library with native AOT, so a program in another language draws a
diagram with no .NET installed. `bindings/c/stm.h` declares its C interface, and `bindings/c/example.c` calls it. The
Python package `splash-the-musical`, in `bindings/python`, is built on it.

On 2027-01-02 the owner chose this over transpiling STM to Python, Go and Rust: "for now I think the easy route is ABI
and then we can figure out transpile". A package therefore keeps the library to itself. It exports no pointer, handle or
file name of it, so transpiled code can take the library's place with no change for the package's users.

## The interface

| Function | What it does |
|---|---|
| `stm_render` | Draws a source with options, and gives a status, the SVG and a report |
| `stm_free` | Releases a buffer that `stm_render` filled |
| `stm_version` | STM's version |
| `stm_abi_version` | The interface's version, which a package compares with the one it was written for |

Text crosses as UTF-8 with a length. No exception crosses, because one would end the host's process. Every function may
be called from many threads, and they share `Mermaid.Default` with its caches.

| Status | When |
|---|---|
| 0, drawn | The SVG is written. |
| 1, diagram error | The source is not a diagram STM draws, or it is past one of `ResourceLimits.Default`. |
| 2, argument error | An option has a wrong name or value, or the source is not UTF-8. |
| 3, internal error | STM has a fault. |

The report is a JSON object. `diagnostics` lists what STM found, which a drawn diagram may have too, and `message` says
why nothing was drawn:

```json
{
  "message": "2:13: error: Parse error on line 2: ...",
  "diagnostics": [{ "severity": "error", "message": "Parse error on line 2: ...", "line": 2, "column": 13, "length": 1 }]
}
```

`line` and `column` count from 1 and are 0 when the place is not known. `column` and `length` count UTF-16 code units, as
in .NET, and the Python package gives them in characters. A diagnostic has `code` and `file` when `MermaidDiagnostic`
has them.

## The options

The options are a JSON object. Each key is the property of `RenderOptions` of that name. An unknown key and a repeated
key are errors, and `null` is an option left out.

| Key | Value | In Python |
|---|---|---|
| `svgId` | A CSS identifier | `svg_id` |
| `output` | `stylesheet` or `attributes` | `output` |
| `look` | The name of a look | `look` |
| `siteConfig` | An object, as `initialize` of mermaid.js takes it | `site_config` |
| `allowRemoteImages` | `true` or `false` | `allow_remote_images` |
| `state` | The name of a mockup's state | `state` |
| `data` | An object of a mockup's data sets, each YAML or JSON text | `data` |
| `collapsedGroups` | An array of group ids | `collapsed_groups` |
| `focus`, `levelPage`, `levelFilter` | The level a diagram drawn one level at a time shows | `focus`, `level_page`, `level_filter` |
| `openRows` | An array of rows | `open_rows` |
| `now` | An ISO 8601 time with an offset | `now`, a `datetime` with a time zone |

The limits, strict styling, the animation policy, icons, themes, looks, layout engines and text measurers of the host's
own, PNG, and a parse without a drawing are not in the interface. A new option is a case of `RenderOptionsReader`, a row
here and an argument of each package, and it leaves the interface's version as it is.

## The platforms

Native AOT builds only for the operating system it runs on, so `.github/workflows/native-library.yml` builds on a runner
of each platform: Windows, macOS and Linux with glibc, each on x64 and arm64. The Linux libraries are linked in the
image `manylinux_2_28`, because a library needs at least the glibc it was linked against. The library is published with
`InvariantGlobalization`, because slim images have no ICU. Alpine and other systems with musl have no library.

A host cannot unload the library, because .NET does not support it.

## The Python package

`mise run python` publishes the library, writes the wheel and tests it. `bindings/python/build.sh` does the first two and
`bindings/python/test.sh` the last, and the workflow runs them on each platform with the oldest and the newest Python.

- The package calls the library with `ctypes`, so one wheel, tagged `py3-none-<platform>`, serves every Python from 3.10.
  Other threads of Python run during a call.
- The library loads on the first render and not on import.
- The tests draw each source of `AppProbe` in both outputs and compare the SVGs with .NET's. They also draw from eight
  threads and in a forked process, and measure the memory of 10,000 renders.
- There is no source distribution, because `pip` cannot build the library.
- A wheel holds STM's licence and notices and those of the .NET runtime, which the library contains.
- The version is the `VersionPrefix` of `Directory.Build.props`.

No workflow publishes the wheels to PyPI yet.
