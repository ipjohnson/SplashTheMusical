# Mockup corpus

The cases of the diagram type `mockup`, which [docs/mockup.md](../../docs/mockup.md) designs. mermaid.js has no such
type, so the oracle of a case is Chromium's layout of the same tree as an HTML page.

| File | What it is | Written by |
|---|---|---|
| `<case>.mockup` | The source | By hand |
| `<case>.chromium.txt` | Chromium's boxes of the case's page | `mise run mockup-oracle` |

`MockupCorpusTests` in `tests/SplashTheMusical.Conformance/Mockups` lays out each source and fails when an edge of one
of STM's boxes is more than its `Tolerance` from Chromium's. It reads only the committed files, so it needs no Node
and no Chromium.

A `.chromium.txt` has a line for each element in document order: its path from the canvas, its tag and its border box
as `x y width height` from the canvas's corner. The canvas is `/ html`. A line `#text` follows an element for each
line of its text, with the box of that line's glyphs. An element with `display: none` is `none`, and nothing under it
is listed.

`mise run mockup-oracle` writes three files of each case to `.artifacts/mockup/pages`: the page as `MockupPage`
builds it, STM's SVG, and STM's boxes in the same format. It then runs `tools/oracle/mockup.mjs`, which rewrites the
`.chromium.txt` files and writes Chromium's picture beside STM's to `.artifacts/mockup/screenshots/<case>.png`. Run it
after adding a case, and after a change to STM's own stylesheets in `MockupPresets`, which the pages hold.
