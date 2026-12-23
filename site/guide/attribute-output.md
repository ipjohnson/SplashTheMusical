# SVG for viewers without CSS

mermaid.js styles its SVG with a `style` element, which viewers such as flutter_svg ignore. `SvgOutput.Attributes`
writes SVG that such a viewer draws as a browser draws the default output. Choose it for an instance, or for one render:

::: code-group

```csharp [C#]
var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes });

// Or keep the default and choose it per call.
string svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
```

```ts [TypeScript]
import { MermaidOptions, RenderOptions, SvgOutput, createMermaid, renderSvg } from 'splash-the-musical';

const options = new MermaidOptions();
options.output = SvgOutput.attributes;
const mermaid = createMermaid({ options });

// Or keep the default and choose it per call.
const once = new RenderOptions();
once.output = SvgOutput.attributes;
const svg = renderSvg(source, once);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final mermaid = createMermaid(options: MermaidOptions()..output = SvgOutput.attributes);

// Or keep the default and choose it per call. A Flutter widget's build returns SvgPicture.string(diagramSvg(source)),
// which flutter_svg draws.
String diagramSvg(String source) {
  return renderSvg(source, options: RenderOptions()..output = SvgOutput.attributes);
}
```

:::

`stm render --attributes` does the same on the command line. The default stays the
[stylesheet output](./stylesheet-output), mermaid.js's own output with its scoped stylesheet. In Flutter, the widget
`StmDiagram` of the pub package `splash_the_musical_viewer` renders a source in this output in an isolate and draws it
with flutter_svg, with pan, zoom and fit.

## What it leaves out

The attribute output resolves the stylesheet and writes the result as presentation attributes on each element. It
leaves out what flutter_svg 2.3.0 does not draw:

- No `style` element and no `style` attribute.
- No `marker` element and no `marker-start` or `marker-end`. Each arrowhead is drawn as a `g` of shapes at the end of
  its line.
- No `filter`, and so no drop shadows.
- No animation, so an animated edge is drawn still.
- No `dominant-baseline`, `alignment-baseline` or `dy` on text. Each line's `y` is moved to the baseline Chromium draws
  it on.
- No `font-style`, because flutter_svg draws italic upright
  ([#322](https://github.com/ipjohnson/SplashTheMusical/issues/322)).
- No `mix-blend-mode` and no `shape-rendering`, so a sankey diagram's links are drawn over the labels they cross
  without blending, and its nodes' edges are antialiased ([#434](https://github.com/ipjohnson/SplashTheMusical/issues/434)).

## The font

Every `text` names the one family of `SvgOutput.FontFamily`, Liberation Sans by default, because STM sized every label
for that font. Bundle the four Liberation Sans faces of
[tools/oracle/fonts](https://github.com/ipjohnson/SplashTheMusical/tree/main/tools/oracle/fonts) in your app under
that family name. They are under the SIL Open Font License 1.1, in
[tools/oracle/fonts/LICENSE](https://github.com/ipjohnson/SplashTheMusical/blob/main/tools/oracle/fonts/LICENSE),
which lets you bundle them with the license text.

To draw in another font, build an `ITextMeasurer` from that font's files, one file per face, and name the same family
in `SvgOutput.FontFamily`, as [Labels in your own font](/guide/fonts) describes. A Flutter app reads the files from
its assets and declares the same family in its `pubspec.yaml`:

::: code-group

```csharp [C#]
using SplashTheMusical.Text;

var faces = new[] { "IBMPlexSans-Regular.ttf", "IBMPlexSans-Bold.ttf" }.Select(File.ReadAllBytes);
var measurer = FontFileTextMeasurer.FromBytes("IBM Plex Sans", faces);
var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" } }, textMeasurer: measurer);
```

```ts [TypeScript]
import { FontFileTextMeasurer, MermaidOptions, SvgOutput, createMermaid } from 'splash-the-musical';

const urls = ['/fonts/IBMPlexSans-Regular.ttf', '/fonts/IBMPlexSans-Bold.ttf'];
const faces = await Promise.all(urls.map(async url => Int32Array.from(new Uint8Array(await (await fetch(url)).arrayBuffer()))));
const measurer = FontFileTextMeasurer.fromBytes('IBM Plex Sans', faces);
const options = new MermaidOptions();
options.output = SvgOutput.attributes.copy();
options.output.fontFamily = 'IBM Plex Sans';
const mermaid = createMermaid({ options, textMeasurer: measurer });
```

```dart [Dart]
import 'dart:typed_data';

import 'package:splash_the_musical/splash_the_musical.dart';

// assets holds each font file's bytes, such as (await rootBundle.load(path)).buffer.asUint8List() in Flutter.
Mermaid plexSans(List<Uint8List> assets) {
  final measurer = FontFileTextMeasurer.fromBytes('IBM Plex Sans', [for (final bytes in assets) Int32List.fromList(bytes)]);
  return createMermaid(
    options: MermaidOptions()..output = (SvgOutput.attributes.copy()..fontFamily = 'IBM Plex Sans'),
    textMeasurer: measurer,
  );
}
```

:::

## How it is held to the default output

CI rasterizes both outputs of every accepted corpus case in Chromium and fails a pull request when an attribute output
scores under 0.99 against its stylesheet output, shadows and animation aside. The cases that cannot reach it are listed
with their issue in `tools/oracle/same-picture-exceptions.txt`. A weekly workflow draws the attribute output of 627
corpus cases through flutter_svg 2.3.0 and fails when it discards an element.
[docs/looks-and-svg-writers.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/looks-and-svg-writers.md)
is the design.
