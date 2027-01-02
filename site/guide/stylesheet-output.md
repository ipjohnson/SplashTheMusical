# The stylesheet output

`SvgOutput.Stylesheet` is STM's default output and mermaid.js's own: an `svg` element whose first child is a `style`
element, the stylesheet of the diagram's type, theme and look. Browsers, and any viewer with CSS, draw it as mermaid.js
draws the same source. For a viewer without CSS, such as flutter_svg, write the
[attribute output](./attribute-output) instead.

::: code-group

```csharp [C#]
using System.Buffers;
using SplashTheMusical;

var mermaid = Mermaid.Default;

// Two diagrams for one HTML page, each with an id of its own.
string order = mermaid.RenderSvg("flowchart LR\n  a[Order] --> b[Ship]", new RenderOptions { SvgId = "order-flow" });
string refund = mermaid.RenderSvg("flowchart LR\n  a[Refund] --> b[Credit]", new RenderOptions { SvgId = "refund-flow" });

// Or UTF-8 straight into a buffer, such as a response body's.
var document = mermaid.Parse("pie\n  \"Cats\": 3\n  \"Dogs\": 2");
var buffer = new ArrayBufferWriter<byte>();
mermaid.RenderSvg(document, buffer);
```

```ts [TypeScript]
import { RenderOptions, parse, renderDocumentSvg, renderSvg } from 'splash-the-musical';

function withId(svgId: string): RenderOptions {
	const options = new RenderOptions();
	options.svgId = svgId;
	return options;
}

// Two diagrams for one HTML page, each with an id of its own.
const order = renderSvg('flowchart LR\n  a[Order] --> b[Ship]', withId('order-flow'));
const refund = renderSvg('flowchart LR\n  a[Refund] --> b[Credit]', withId('refund-flow'));

// Or parse once and render the document.
const document = parse('pie\n  "Cats": 3\n  "Dogs": 2');
const pie = renderDocumentSvg(document);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  // Two diagrams for one HTML page, each with an id of its own.
  final order = renderSvg('flowchart LR\n  a[Order] --> b[Ship]', options: RenderOptions()..svgId = 'order-flow');
  final refund = renderSvg('flowchart LR\n  a[Refund] --> b[Credit]', options: RenderOptions()..svgId = 'refund-flow');

  // Or parse once and render the document.
  final document = parse('pie\n  "Cats": 3\n  "Dogs": 2');
  final pie = renderDocumentSvg(document);
  print([order, refund, pie]);
}
```

:::

Writing UTF-8 into an `IBufferWriter<byte>` is C#'s alone. TypeScript and Dart render to a string.
`stm render diagram.mmd` writes the stylesheet output on the command line.

## What it holds

- The root `svg` with the id of `RenderOptions.SvgId`, `mermaid` by default, a `viewBox`, `role` and
  `aria-roledescription`, and the diagram's `accTitle` and `accDescr` as its title and description.
- A `style` element whose every rule starts with the SVG's id, such as `#order-flow .node rect`, so its rules reach
  only its own SVG.
- The `marker` definitions of arrowheads, and the `filter` of a theme's drop shadows, with ids that start with the SVG's
  id.
- Labels as SVG `text`, never as HTML in a `foreignObject`.
- An animation's `@keyframes` and its `metadata`, when the source has an [`animation:` block](./animation).

## Many diagrams on one page

A stylesheet's rules and a marker's id hold the SVG's id, so two SVGs of one id on a page style and mark each other.
Give each its own `SvgId`, or put each in a shadow root, as this site does. An id is a CSS identifier.

## The font

The stylesheet names the font of the config's `fontFamily`, which the theme or the look sets. STM sizes each label
for Liberation Sans, the font mermaid.js's test browser draws in, whatever family the stylesheet names. A browser that
draws in a font of other widths draws labels wider or narrower than their boxes. To draw in another font, set
`fontFamily` in the site config and give STM a [text measurer](./extending/text-measurer) for that font.

## What STM guarantees

- The output is the same for the same source, options and STM version. STM uses no randomness. A gantt chart reads
  today's date for its today marker, which `RenderOptions.Now` sets.
- Besides the `style` element, every element and attribute STM writes is on its allowlist, which holds no `script`,
  no event handler and no `foreignObject`. The stylesheet is built from typed CSS rules, which refuse a property outside their allowlist and a
  value outside its grammar, so a diagram's `classDef` or `style` cannot write arbitrary CSS.
- STM never fetches an image. An image node's `http` or `https` URL is drawn only when `AllowRemoteImages` is set, and
  then the viewer loads it.
- In the [look](./looks) `mermaid`, STM draws what mermaid.js draws for the same source. The default look `stm` does too,
  apart from the gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey and the git
  graph, which have an enhanced layout, and a treemap with `%% @view bars` or a flowchart with
  `%% @view matrix`. The [parity report](/parity) gives how close each diagram type comes, and the
  [comparison](/compare/) shows both drawings of every corpus case.

## What it does not do

- The SVG has no background. Paint the theme's or the look's background behind it.
- It does not embed a font. The viewer draws in a font it has.
- STM writes the stylesheet whole for each diagram type and config, also rules for elements the diagram does not have.
  The [compact output](./compact-output) shortens the rest of the SVG, not the stylesheet.
