# splash-the-musical

Draws [Mermaid](https://mermaid.js.org) diagrams as SVG in Python. It needs no browser, no Node and no .NET, and it
depends on no other package.

```bash
pip install splash-the-musical
```

```python
from pathlib import Path

from splash_the_musical import render_svg

svg = render_svg("""
flowchart LR
  A[Order placed] --> B{In stock?}
  B -->|yes| C[Ship]
  B -->|no| D[Back-order]
""")
Path("order.svg").write_text(svg, encoding="utf-8")
```

It is [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) (STM), a .NET library compiled to native code,
and gives the SVG that the .NET package of the same version gives. It is an alpha, and its API may change.

## Options

Every option is a keyword, and `help(splash_the_musical.render)` describes each:

```python
render_svg(source, look="calm")
render_svg(source, look="mermaid", site_config={"theme": "forest"})
render_svg(source, output="attributes")
```

`look="mermaid"` draws as mermaid.js does. `output="attributes"` writes no stylesheet, for a viewer without CSS. Give
each diagram of one page an `svg_id` of its own, because its stylesheet is scoped by it.

## Errors and warnings

```python
from splash_the_musical import DiagramError, render

try:
    drawn = render(source)
except DiagramError as error:
    print(error.line, error.column, error.message)
else:
    for warning in drawn.diagnostics:
        print(warning.line, warning.message)
```

A `DiagramError` is a `ValueError`. An option with a wrong value raises a plain `ValueError`.

## In a web server

A render may run on any thread, and other threads of Python run while it draws. The library loads on the first render,
and a process may fork before or after it. A source from a user is held to the limits of
[Limits for untrusted input](https://ipjohnson.github.io/SplashTheMusical/guide/untrusted-input), such as 5 seconds, and
one past a limit raises `DiagramError`.

## Platforms

There are wheels for Python 3.10 and later on Windows, macOS 12 and Linux with glibc 2.28, or later versions of them, on
x64 and arm64. There is none for Alpine, and there is no source distribution, because building one needs the .NET SDK.

Icons, themes and fonts of your own, and PNG, are not in this package yet.

## Licence

MIT. The folder `licenses` of the package holds the notices of what STM and the .NET runtime include.
