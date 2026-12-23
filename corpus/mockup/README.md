# Mockup corpus

The cases of the diagram type `mockup`, which [docs/mockup.md](../../docs/mockup.md) designs. mermaid.js has no such
type, so the oracle of a case is Chromium's layout of the same tree as an HTML page.

| File | What it is | Written by |
|---|---|---|
| `<case>.mockup` | The source | By hand |
| `html/<case>.mockup` | The case with its tree in the html form, which docs/mockup.md's "The html form" gives | By hand |
| `<case>.chromium.txt` | Chromium's boxes of the case's page | `mise run mockup-oracle` |
| `<case>.chromium.png` | Chromium's picture of the case's page | `mise run mockup-oracle` |
| `picture-scores.txt` | The picture score of each page: how close STM's raster is to Chromium's picture | `mise run mockup-pictures` |
| `picture-exceptions.txt` | The pages whose score is under the threshold, each with its cause and issue | By hand |

A case with `states` has a page for each state, and so a file of each kind for each: `<case>@<state>.chromium.txt`, with the state's
name as its class has it, such as `plans@in-review`. Each state is compared on a canvas as tall as its own content. A
render gives every state the height of the tallest, which a unit test holds.

`MockupCorpusTests` in `tests/SplashTheMusical.Conformance/Mockups` lays out each source and fails when an edge of one
of STM's boxes is more than its `Tolerance` from Chromium's. It reads only the committed files, so it needs no Node
and no Chromium.

A `.chromium.txt` has a line for each element in document order: its path from the canvas, its tag and its border box
as `x y width height` from the canvas's corner. The canvas is `/ html`. A line `#text` follows an element for each
line of its text, with the box of that line's glyphs. A text of runs is listed as the page holds it: a `#text` for each
line of each part of the element's own text, then each run as an element with the box of its parts on every line, and
its own parts and runs under it. A `br` is not listed, and neither is the box of no width that Chromium gives a line
break `white-space: pre` keeps. A line that an ellipsis cuts has a second `#text`, the box of
the part kept before the ellipsis. An element with `display: none` is `none`, and nothing under it
is listed.

`EachHtmlTwinDrawsTheBoxesOfItsCase` in `MockupCorpusTests` fails when an html twin draws a box or an SVG that its case
does not. A twin has no Chromium files of its own. The twins write HTML as an author does, with end tags left out,
unquoted attributes and comments, where the canonical form would not.

`MockupWriterTests` in `tests/SplashTheMusical.Tests/Mockups` writes each source and each html twin back in its canonical form, and fails
when the written text gives another document or another SVG in any state.

`mise run stm-attribute-svg` writes STM's attribute output of each case to `.artifacts/stm/attribute-svg/mockup` with
`MockupSvgs`, and the flutter probe draws the cases `tools/flutter-svg-probe/cases/mockup.txt` names.
`hand-drawn.mockup` is drawn in the `handDrawn` look, which moves no box, so the probe draws its rough strokes.

`mise run mockup-oracle` writes three files of each case to `.artifacts/mockup/pages`: the page as `MockupPage`
builds it, STM's SVG, and STM's boxes in the same format. It then runs `tools/oracle/mockup.mjs`, which rewrites the
`.chromium.txt` and `.chromium.png` files and writes Chromium's picture beside STM's SVG drawn in Chromium to
`.artifacts/mockup/screenshots/<case>.png`. Last it runs `mise run mockup-pictures`. Run it after adding a case, and
after a change to STM's own stylesheets in `MockupPresets`, which the pages hold.

## Pictures

`MockupPictureTests` in `tests/SplashTheMusical.Tests/Mockups` holds STM's paint to Chromium's. For each page it
renders the attribute output, draws it at scale 1 in Liberation Sans with `RasterImage.Png` of
[SplashTheMusical.Raster](../../docs/raster.md), and scores that raster against the page's `.chromium.png` with the
structural similarity of L4, ported from `tools/oracle/l4-page.mjs` to `PictureSimilarity`. The score is the mean over
the picture's windows, and the worst region is the least mean of one 32 by 32 pixel block. Where STM's raster is smaller
than Chromium's picture, the rest is compared with white. Chromium's page has no title, so the band a title takes above
STM's canvas is left out. The test reads only committed files, so it needs no Node and no Chromium.

`picture-scores.txt` has a comment line and then a line for each page: the page, a tab, the similarity, a tab and the
worst region, both to 4 decimals. The scores are Linux's. SkiaSharp draws glyphs with the platform's font engine,
except on Linux, where it uses the FreeType its package links in, so Linux's rasters depend only on the package's
version. A page's similarity on macOS differs from Linux's by up to 0.02, and its worst region by up to 0.07. So only
Linux, which CI's gate job tests on, compares a page's score with its line. The test fails there when a page's
similarity falls more than `MeanMargin` (0.002) under its line, or its worst region more than `WorstMargin` (0.02)
under its line. A better score passes. A pull request that improves a page commits its new line from
`mise run mockup-pictures`, so a later change cannot lose the gain unnoticed. One that makes a page worse on purpose
commits its new line too, so the review shows it. On every platform the test fails on a page without a line, a line
without a page, and a `.chromium.png` of no page.

A page whose similarity is under `Threshold` (0.95) cannot match yet. `picture-exceptions.txt` names each such page on a
line with the page, a tab, the cause, a tab and the issue as `#<number>`. The test fails on a page under the threshold
that the file does not name, and on a page it names that reaches the threshold, so a fix removes the entry.

`mise run mockup-pictures` rewrites `picture-scores.txt` from the committed `.chromium.png` files, and needs no Chromium.
It also writes STM's raster of each page to `.artifacts/mockup/pictures/<page>.png`, to compare with the
`.chromium.png` by eye. Off Linux it runs in the .NET SDK's Linux container, `mcr.microsoft.com/dotnet/sdk:10.0`, with
its build output in the container, so it needs Docker there. `WritesTheScoresWhenAsked` refuses to write the scores on
another platform. `mise run mockup-oracle` runs it after it rewrites the Chromium files. Run that on macOS, as the
`l4` job draws its rasters, because Chromium's text differs between platforms.
