# flutter_svg probe

Draws SVG through Flutter's `flutter_svg`, to see what a viewer without CSS draws of STM's output.
[docs/looks-and-svg-writers.md](../../docs/looks-and-svg-writers.md) rests on it, and the attribute output of that
design is held to it. It needs the Flutter SDK, which `mise.toml` does not provide, and `npm ci` in `tools/oracle` for
Chromium.

`pubspec.yaml` pins `flutter_svg` 2.5.1, and overrides `vector_graphics` 1.2.3, `vector_graphics_codec` 1.1.13 and
`vector_graphics_compiler` 1.3.0, the versions AgentDriver's `ui/pubspec.lock` resolves with `flutter_svg` 2.3.0. Those
two packages parse and draw the picture. Without the overrides pub takes
the newest `vector_graphics_compiler`, and 1.3.7 draws differently: it applies a `dy` in `em`, and reports a `filter`'s
children instead of the `filter`. `svg/`, `png/` and `pubspec.lock` are not committed.

## The check

```bash
export PATH="$HOME/flutter/flutter/bin:$PATH"   # where the Flutter SDK is
mise run flutter-probe <svg-folder> [png-folder]
```

`check.sh` draws every `.svg` file of the folder through `flutter_svg` with `test/probe_test.dart`, and writes each
picture as a PNG to the second folder, `.artifacts/flutter-probe/png` by default. It fails and names the file and the
element when `flutter_svg` prints `unhandled element <name/>` for a file, and names the file and the message when it
prints a `Warning:` or cannot draw the file. It fails with a message when `flutter` is not on `PATH`.

`vector_graphics_compiler` prints each unhandled element once per isolate, and `flutter_svg` parses in the calling
isolate in debug mode. The test therefore parses each file in a new isolate, so every file's elements are reported.

`flutter_svg` prints nothing for an attribute it ignores, so the check finds a discarded element and not an ignored
attribute. `SvgValues.AttributeOutputAttributes` holds the attribute output to the attributes of the table below.

## The corpus cases

`cases/<type>.txt` names 20 accepted corpus cases of the type, the first by name, one `<type>/<case>` per line, and
`cases/info.txt` all 7 of `info`. A case of `corpus/mockup` or `corpus/figure` has no facts, so it counts as accepted when
STM draws it, and the attribute output of every one is written to the folder's `mockup` by `MockupSvgs` or to its
`figure` by `FigureSvgs`. There is a file for each type STM draws, so a type's pull request adds only its own.
`mise run flutter-probe-corpus` writes STM's attribute output of every corpus case, copies the cases of every file of
`cases` to `.artifacts/flutter-probe/corpus/svg` as `<type>__<case>.svg`, and draws them with `check.sh`.
`corpus.sh --write-list <attribute-svg-folder> corpus <type>...` rewrites the files of the types named, and without a
type it removes every file and writes one for each type of the attribute-svg folder. `.github/workflows/flutter-probe.yml` runs `corpus.sh` weekly and on
`workflow_dispatch`, on the Flutter SDK's stable channel, and uploads the PNGs and the log as its `flutter-probe`
artifact.

## What flutter_svg 2.3.0 draws

`features.mjs` writes one small SVG per element and attribute, and Chromium's raster of each, drawn in Liberation
Sans. `check.sh` draws them through `flutter_svg`, and `features.mjs compare` puts each pair side by side:

```bash
node tools/flutter-svg-probe/features.mjs write .artifacts/flutter-probe/features
mise run flutter-probe .artifacts/flutter-probe/features/svg .artifacts/flutter-probe/features/flutter
node tools/flutter-svg-probe/features.mjs compare .artifacts/flutter-probe/features
```

It writes `report.md`, the share of inked pixels whose colour differs by more than 64 in a channel, and
`sheet-<n>.png`. Text differs by its antialiasing alone, and `flutter_svg` draws a baseline up to 1 px lower than
Chromium, so a text row was read from the sheets.

"In" means the name is in `SvgValues.AttributeOutputElements` or `SvgValues.AttributeOutputAttributes`. A name that is
in draws as Chromium draws it, for the values the row gives. The last column says what the attribute output does
where `flutter_svg` does not.

### Elements

| Element | flutter_svg 2.3.0 | In | The attribute output instead |
|---|---|---|---|
| `svg` | The root is drawn, and the picture's size is the `viewBox`. A root with a `width` and no `height` or `viewBox`, as the info diagram writes it, is not drawn: `Infinity or NaN toInt`. A nested `svg`, as an icon node writes it, draws nothing | Yes | Gives a root with one of `width` and `height` and no `viewBox` the other, 300 or 150, as Chromium sizes it. Writes no nested `svg`. An icon's content goes in a `g` whose `transform` maps its `viewBox`, clipped to its viewport by a `clipPath` |
| `g` | Drawn, with its paint and font attributes inherited | Yes | |
| `defs` | Drawn as Chromium does: its children only where referenced | Yes | |
| `title`, `desc` | Not drawn, without a warning | Yes | |
| `rect` with `rx`, `ry` | Drawn | Yes | |
| `circle`, `ellipse`, `polygon`, `polyline`, `line` | Drawn | Yes | |
| `path` | Drawn, with `M L C Q A Z H V` absolute and relative | Yes | |
| `text`, `tspan` | Drawn, `tspan` with `x` and `y`. A `tspan` inside a `tspan`, as C4 writes a word, is moved by the transforms of its ancestors twice, and so is a `tspan` with no `x` or `y` that continues a line. A run with `x` and `y` under a transform that scales is drawn at its own font size, unscaled. A text is drawn when the next `text` starts, under the clip and layer in force then, and so over the shapes between | Yes | Writes an inner `tspan` as its text, and throws on one with a style of its own. Gives a continuing `tspan` the opposite translation as its `transform`, which a browser ignores, and a run under a scale `dy` in place of `y`. When a text is still to be drawn, writes an empty `text` before a drawn shape, and before and at the end of a clipped element or a `g` drawn in a layer |
| `linearGradient`, `radialGradient`, `stop` | Drawn, with `gradientUnits` | Yes | |
| `clipPath`, `mask` | Drawn when referenced by `clip-path` and `mask`. `mask` is not in `WriterAttributes` | Yes | |
| `style` | Discarded: `unhandled element <style/>` | No | Writes each rule's winning declarations as attributes |
| `marker` | Discarded: `unhandled element <marker/>` | No | Draws the marker's shapes in a `g` at the path's end |
| `filter`, `feDropShadow`, `feGaussianBlur`, `feOffset`, `feBlend`, `feFlood`, `feComposite`, `feMerge`, `feMergeNode`, `feColorMatrix`, `feMorphology` | Discarded: `unhandled element <filter/>` | No | No shadow |
| `image` | A `data:` PNG is drawn, stretched to `width` and `height` whatever `preserveAspectRatio` says. A `data:` SVG is not drawn: `Warning: Unsupported image format svg+xml`. `SvgWriter.WriteImage` writes it, so it is not in `WriterElements` | No | A PNG image as today. An SVG image is to be drawn from its content, as an icon is |

### Attributes

| Attribute | flutter_svg 2.3.0 | In | The attribute output instead |
|---|---|---|---|
| `id`, `class`, `role`, `name` | Draw nothing, in either viewer without a stylesheet | Yes | |
| `data-*`, `aria-*` | Draw nothing. `SvgWriter` writes them outside these lists | | |
| `transform` | Drawn: `translate`, `rotate`, `scale`, `matrix`, and a list of them | Yes | |
| `viewBox` | Sets the picture's size. The root's `width` and `height` do not scale it, and the host's widget sizes the picture | Yes | |
| `width`, `height` | Drawn on shapes and images | Yes | |
| `preserveAspectRatio` | Ignored. An `image` is stretched as `none` does, and the root is fitted by the host's widget | Yes | Writes only `none`, on an `image` |
| `x`, `y`, `cx`, `cy`, `r`, `rx`, `ry`, `x1`, `y1`, `x2`, `y2`, `points`, `d` | Drawn | Yes | |
| `fill`, `stroke` | Drawn: 3- and 6-digit hex, 8-digit hex with alpha, names, `none`, `transparent`, `rgb()`, `rgba()`, `hsl()` with a negative hue, `hsla()`, `url(#id)`. 4-digit hex is drawn black. A colour it cannot read, such as the quadrant chart's `hsl(240, 100%, NaN%)`, fails the file | Yes | Writes 6-digit hex, and an alpha as `fill-opacity` or `stroke-opacity`. Drops a colour a browser cannot read, as Chromium does |
| `fill-opacity`, `stroke-opacity`, `opacity` | Drawn, `opacity` also on a `g`, in a layer. A `stroke-opacity` with no other stroke attribute beside it is ignored. An `opacity` of 0 on a `g` hides only the fills it gives its children, so their strokes and a child's own `fill-opacity` or `stroke-opacity` are drawn. A fractional `fill-opacity` on a `g` is drawn as the opacity of a layer, which fades the strokes too. A text inside a layer is drawn after the layer ends unless the next `text` starts in it | Yes | Writes the inherited `stroke` beside a `stroke-opacity` that stands alone, `display="none"` beside an `opacity` of 0 on a `g`, and an empty `text` at the start and end of a `g` drawn in a layer when a text is still to be drawn |
| `fill-rule` | Drawn | Yes | |
| `stroke-width` | Drawn, as a number and with `px` | Yes | |
| `stroke-dasharray` | Drawn. A dashed `line` or `path` without `fill="none"` gets a thin line through its gaps from the default fill. `1,0` on a straight `path` fails an assertion and the file is not drawn, while `1,0` on STM's marker shapes, `0`, `0, 0` and `none` draw solid. A list that starts with 0, such as `0,5,5,0`, draws solid | Yes | Writes `fill="none"` on a dashed path, no dash array whose gaps are all 0, and no 0 in a dash array |
| `stroke-linecap`, `stroke-linejoin`, `stroke-miterlimit` | Drawn | Yes | |
| `font-family` | Drawn when it names one family the host registered. A list such as `"trebuchet ms", verdana, arial, sans-serif` is drawn as boxes | Yes | Writes the one family `SvgOutput.FontFamily` names |
| `font-size` | Drawn, as a number and with `px` | Yes | |
| `font-weight` | Drawn: `normal`, `bold` and the numbers. `bolder` and `lighter` print `Warning: Invalid "font-weight"` and are ignored | Yes | Writes a keyword or a number |
| `text-anchor` | Drawn on `text`, `tspan` and inherited from a `g` | Yes | |
| `text-decoration` | Drawn: `underline`, `line-through`, `overline` | Yes | |
| `dx`, `dy` | Drawn as plain numbers, on `text` and `tspan`. A `dy` in `em` is ignored | Yes | Folds every `dy` on `text` and `tspan` into `y`, and writes a number as `dy` in place of `y` on a run with `x` under a transform that scales |
| `display`, `visibility` | Drawn: `display="none"` on a shape or a `g`, `visibility="hidden"` | Yes | |
| `clip-path` | Drawn, as a reference to a `clipPath` of the same document. It clips a text only when the next `text` starts before the clip ends | Yes | |
| `offset`, `stop-color`, `stop-opacity`, `gradientUnits` | Drawn | Yes | |
| `font-style` | Ignored: `italic` is drawn upright. `vector_graphics_compiler` 1.3.0 does not read it | No | Not written, so an italic label draws upright |
| `dominant-baseline`, `alignment-baseline` | Ignored: the text sits on its alphabetic baseline | No | Folds the shift into `y` |
| `baseline-shift` | Ignored | No | Not written. No renderer writes it |
| `letter-spacing`, `word-spacing` | Ignored | No | Not written. No renderer writes them |
| `paint-order` | Ignored: the stroke is painted over the fill | No | Not written. No renderer writes it |
| `color` | Ignored, and `currentColor` is drawn black | No | Writes the colour itself |
| `marker-start`, `marker-mid`, `marker-end`, `markerWidth`, `markerHeight`, `markerUnits`, `refX`, `refY`, `orient` | Ignored with their `marker` | No | Draws the marker's shapes in a `g` at the path's end |
| `filter`, `stdDeviation`, `flood-color`, `flood-opacity`, `in`, `in2`, `result`, `mode`, `operator`, `k1`, `k2`, `k3`, `k4`, `type`, `values`, `filterUnits`, `primitiveUnits`, `color-interpolation-filters` | Ignored with their `filter` | No | No shadow |
| `stroke-dashoffset`, `clip-rule`, `direction`, `unicode-bidi`, `writing-mode`, `color-interpolation`, `gradientTransform`, `spreadMethod`, `fx`, `fy`, `fr`, `clipPathUnits`, `maskUnits`, `maskContentUnits`, `patternUnits`, `patternContentUnits`, `patternTransform` | Not probed. No renderer writes them | No | Not written |

## The spike behind the design

```bash
dotnet run --project src/SplashTheMusical.Cli -- render tools/flutter-svg-probe/classes.mmd -o /tmp/classes.svg
node tools/flutter-svg-probe/flatten.mjs "$PWD/tools/oracle" tools/flutter-svg-probe classes=/tmp/classes.svg
cp tools/flutter-svg-probe/text.svg tools/flutter-svg-probe/svg/
cd tools/flutter-svg-probe && flutter pub get && flutter test
```

`flatten.mjs` writes each SVG twice to `svg/`: as STM wrote it, and flattened, with every computed style as a
presentation attribute, each marker as a `g` of its shapes at the path's end, and no `style`, `filter` or `marker`.
It also writes Chromium's raster of the SVG to `png/`. `test/probe_test.dart` draws every file of `svg/`, or of the
folder `SVG_PROBE_IN` names, with `vg.loadPicture`, and writes it to `png/`, or to the folder `SVG_PROBE_OUT` names.
It paints each picture on white, or on the `#rrggbb` colour `SVG_PROBE_BACKGROUND` names, as `tools/oracle/look-sheets.sh`
gives a dark look its background.

`text.svg` holds one line of text per attribute beside a rule at its `y`: `dy` in `em` and as a number, and three
`dominant-baseline` values.
