# Mockup corpus

The cases of the diagram type `mockup`, which [docs/mockup.md](../../docs/mockup.md) designs. mermaid.js has no such
type, so the oracle of a case is Chromium's layout of the same tree as an HTML page.

| File | What it is | Written by |
|---|---|---|
| `<case>.mockup` | The source | By hand |
| `<case>.chromium.txt` | Chromium's boxes of the case's page | `mise run mockup-oracle` |

A case with `states` has a page for each state, and so a file for each: `<case>@<state>.chromium.txt`, with the state's
name as its class has it, such as `plans@in-review`. Each state is compared on a canvas as tall as its own content. A
render gives every state the height of the tallest, which a unit test holds.

`MockupCorpusTests` in `tests/SplashTheMusical.Conformance/Mockups` lays out each source and fails when an edge of one
of STM's boxes is more than its `Tolerance` from Chromium's. It reads only the committed files, so it needs no Node
and no Chromium.

A `.chromium.txt` has a line for each element in document order: its path from the canvas, its tag and its border box
as `x y width height` from the canvas's corner. The canvas is `/ html`. A line `#text` follows an element for each
line of its text, with the box of that line's glyphs. A line that an ellipsis cuts has a second `#text`, the box of
the part kept before the ellipsis. An element with `display: none` is `none`, and nothing under it
is listed.

`MockupWriterTests` in `tests/SplashTheMusical.Tests/Mockups` writes each source back in its canonical form, and fails
when the written text gives another document or another SVG in any state.

`mise run stm-attribute-svg` writes STM's attribute output of each case to `.artifacts/stm/attribute-svg/mockup` with
`MockupSvgs`, and the flutter probe draws the cases `tools/flutter-svg-probe/cases/mockup.txt` names.
`hand-drawn.mockup` is drawn in the `handDrawn` look, which moves no box, so the probe draws its rough strokes.

`mise run mockup-oracle` writes three files of each case to `.artifacts/mockup/pages`: the page as `MockupPage`
builds it, STM's SVG, and STM's boxes in the same format. It then runs `tools/oracle/mockup.mjs`, which rewrites the
`.chromium.txt` files and writes Chromium's picture beside STM's to `.artifacts/mockup/screenshots/<case>.png`. Run it
after adding a case, and after a change to STM's own stylesheets in `MockupPresets`, which the pages hold.
