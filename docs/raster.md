# PNG output: SplashTheMusical.Raster

The package `SplashTheMusical.Raster` turns an SVG STM wrote in the attribute output, `SvgOutput.Attributes`, into the
bytes of a PNG. It draws in-process with SkiaSharp and needs no browser. It works for every render, a Mermaid diagram or
a mockup, because each one goes through `SvgWriter` and the attribute output has no CSS to apply. The core takes no new
package: only `SplashTheMusical.Raster` depends on SkiaSharp.

The package is AOT compatible. Its sources use no reflection and no LINQ, as the core's do.

## Write a PNG with stm

The `stm` command writes a PNG when `-o` ends in `.png`, or when `--png` is given with an `-o` of any name:

```bash
stm render plans.mockup -o plans.png
stm render diagram.mmd -o diagram.png --scale 1 --look calm
stm render diagram.mmd -o diagram.out --png
```

`stm` renders the attribute output for the PNG whatever `--attributes` says, and draws it with `RasterImage.Png`.
`--scale` sets `RasterOptions.Scale`, 2 by default. The text is set in Liberation Sans, whose regular and bold faces the
command embeds from `tools/oracle/fonts`. The command is not a package, so it may carry a font under the SIL Open Font
License. `stm` exits with 1 when `RasterImage.Png` refuses the SVG, such as for a PNG over `RasterImage.MaxPixels`, and
with 2 when a PNG goes with `--animated` or `--bundle`, or `--scale` with no PNG.

The native `stm` loads SkiaSharp's native library, `libSkiaSharp`, which `dotnet publish` puts beside it. CI's build job
publishes `stm` with native AOT on Linux, macOS and Windows, writes a PNG of a flowchart and of a mockup with it, and
fails when either is missing, empty or not a PNG.

## How a host calls it

```csharp
using SplashTheMusical;
using SplashTheMusical.Raster;

var svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
byte[] png = RasterImage.Png(svg, new RasterOptions
{
	Fonts = [File.ReadAllBytes("LiberationSans-Regular.ttf"), File.ReadAllBytes("LiberationSans-Bold.ttf")],
});
```

A mockup is drawn the same way, from `Mockup.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes })`.

`RasterOptions` has three properties:

| Property | Default | What it does |
|---|---|---|
| `Scale` | 2 | Pixels per unit of the viewBox. The PNG is the viewBox's width and height times the scale, each rounded to a whole pixel. An SVG without a viewBox takes its `width` and `height` from the origin. |
| `Background` | `#ffffff` | The colour under the drawing, in any form CSS reads. `transparent` leaves the PNG transparent where nothing is drawn. |
| `Fonts` | none | The bytes of the font files the text is drawn in, one file per face. |

The size is the viewBox's, not the root's `width` and `height`. The attribute output gives its root the viewBox's width
and height, but the stylesheet output keeps mermaid.js's, whose sequence diagram writes a `height` that differs from its
viewBox. Chromium in the oracle draws the same viewBox.

`RasterImage.Png` throws `ArgumentException` when the SVG is not well-formed, when its root is not an `svg` of the SVG
namespace, when it has no size, or when the PNG would have more than `RasterImage.MaxPixels` (64 megapixels). It throws
`ArgumentOutOfRangeException` for a scale that is not a positive number, and `ArgumentException` for a background that is
not a colour or a font file SkiaSharp cannot read.

## The font

STM positions every line itself. Each `text` and `tspan` is drawn at the `x` and `y` the SVG gives, and the chunk from one
absolute position to the next is moved by its `text-anchor`. The text should be drawn in the font STM measured it with,
which is Liberation Sans unless the host built its own `ITextMeasurer`.

Liberation Sans is under the SIL Open Font License 1.1, and the raster package is MIT. So the package ships no
font. The host gives the font files as bytes in `RasterOptions.Fonts`. A text takes the face nearest its `font-weight`,
and bold text with only a regular face is emboldened by SkiaSharp. The `font-family` the SVG names is not matched against
the given fonts, because the attribute output writes one family on every text. A character none of the given fonts has
is drawn in a system font that has it, as SkiaSharp's font manager finds it.

Without fonts, a text is drawn in the system's font of its `font-family`. When the system has no font of that family, it
is drawn in SkiaSharp's default typeface. Both depend on the machine, so labels may then be wider or narrower than the
boxes STM sized for them.

A text in a given font is kerned with the pairs of the font's `GPOS` `kern` feature, or of its `kern` table, which the
core's `OpenTypeFont` reads as STM's measurer does. So a line ends where STM measured it to end, as in Chromium. A text in
a system font is drawn at its glyphs' advances without kerning, and pairs are not kerned across two `tspan`s.

## What it draws

These elements of `SvgValues.AttributeOutputElements`:

- `svg` as the root, and `g`, with their presentation attributes inherited by their children.
- `rect` with `rx` and `ry`, `circle`, `ellipse`, `line`, `polyline`, `polygon` and `path`. A path's `d` is read by
  SkiaSharp's SVG path parser.
- `text` and `tspan`, with `x`, `y`, `dx` and `dy`. Of a list of numbers, such as `x="1 2 3"`, only the first is read.
  White space collapses as CSS collapses it.
- `linearGradient` and `radialGradient` with their `stop` children, in `objectBoundingBox` or `userSpaceOnUse` units, as
  a `fill` or a `stroke` of `url(#id)`. A `url(#id)` that names no gradient takes its fallback colour, or paints nothing.
- `clipPath`, as a `clip-path` of `url(#id)`: the union of its shapes. A `clip-path` that names no `clipPath` clips
  nothing.
- `defs`, whose children are drawn only where an element names them.

And these attributes of `SvgValues.AttributeOutputAttributes`: `id`, `transform` (`matrix`, `translate`, `scale`,
`rotate`, `skewX` and `skewY`), `viewBox`, `width`, `height`, `x`, `y`, `cx`, `cy`, `r`, `rx`, `ry`, `x1`, `y1`, `x2`,
`y2`, `points`, `d`, `fill`, `stroke`, `stroke-width`, `stroke-dasharray`, `stroke-linecap`, `stroke-linejoin`,
`stroke-miterlimit`, `stroke-opacity`, `fill-opacity`, `fill-rule`, `opacity`, `font-family`, `font-size`, `font-weight`,
`text-anchor`, `text-decoration` (`underline`, `overline` and `line-through`), `dx`, `dy`, `offset`, `stop-color`,
`stop-opacity`, `gradientUnits`, `display` and `visibility`, and `clip-path`.

A colour is read in every form CSS reads, with the core's port of khroma. A value that does not parse, such as
`x="NaN"`, is ignored, and the element is drawn as if the attribute were absent, as Chromium draws it. An `opacity` below 1
draws the element and its children in a layer, so overlapping children are not darkened twice.

## What it does not draw

`RasterSubset` in `src/SplashTheMusical.Raster` holds the two lists below. `RasterSubsetTests` fails when the attribute
output gains an element or attribute that neither the drawn lists nor these hold, and when this section does not name one
of these.

| Element or attribute | Why |
|---|---|
| `title`, `desc` | They hold text for assistive technology, which a browser does not draw either. |
| `mask` | Nothing in the attribute output applies a mask, because the `mask` attribute is outside it. |
| `class`, `role`, `name` | The attribute output has no stylesheet, so they change nothing that is drawn. |
| `preserveAspectRatio` | The PNG has its viewBox's proportions, so the viewBox always fills it. |

It also does not draw:

- The stylesheet output, `SvgOutput.Stylesheet`. Its `style` element, `marker` and `filter` elements are outside what
  the drawer reads, so its labels lose their colours and its edges their arrowheads. Render with `SvgOutput.Attributes`.
- A nested `svg`, which the attribute output writes as a `g`.
- A `text` inside a `clipPath`. STM clips with shapes only.
- `data-*` and `aria-*` attributes, which hold data for scripts and assistive technology.

## Why a drawer of its own

The issue (ipjohnson/SplashTheMusical#862) preferred a drawer of STM's subset to a general SVG library, in case such a
library used reflection. Svg.Skia 5.2.5 was checked first, on 2026-12-17: a console app that draws an SVG with it
publishes with native AOT on macOS with no trim or AOT warning. It was not chosen for its weight. The native executable
was 14.4 MB with Svg.Skia against 1.7 MB with SkiaSharp alone, and Svg.Skia brings seven more packages, among them
HarfBuzzSharp with a native library of 3 MB per platform. The attribute output is a small subset of SVG, and
`RasterSubsetTests` holds the drawer to `SvgValues.AttributeOutputElements` and `SvgValues.AttributeOutputAttributes`.

## Native libraries

SkiaSharp brings its native library for macOS and Windows. The package adds `SkiaSharp.NativeAssets.Linux.NoDependencies`,
whose library needs no fontconfig, so it loads in a container without fonts. A host on another platform adds that
platform's `SkiaSharp.NativeAssets` package.

## Comparing with Chromium

`mise run raster-package` writes the attribute output of a few corpus cases and two mockups, draws each with the package
at scale 1 in Liberation Sans, and scores it against Chromium's raster of the same SVG with the structural similarity of
L4 (`tools/oracle/l4-page.mjs`). It writes `.artifacts/raster-package/scores/scores.txt` and, for each case, the two rasters
side by side. A comma-separated list of case names, such as `flowchart/docs-flowchart-001,mockup/text`, replaces the
default cases. The task fails no case. Its scores are a report, and no committed file holds them.

`MockupPictureTests` holds the package's raster of every page of `corpus/mockup` to Chromium's picture of the same tree
as an HTML page, with the same structural similarity ported to C#. It fails when a page scores worse than its committed
score. [corpus/mockup/README.md](../corpus/mockup/README.md#pictures) describes the files and the task that writes them.
