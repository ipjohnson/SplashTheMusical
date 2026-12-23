# Extending STM

A host changes how STM measures, draws and lays out a diagram through six extension points. Each is an interface with
a default that STM uses when the host gives none. The interfaces are the same in C#, TypeScript and Dart. TypeScript
and Dart name their members in camel case, and a name that is a keyword there takes a trailing underscore, so
`MermaidThemes.Default` is `MermaidThemes.default_`.

| Extension point | What it decides | Default | Parameter |
|---|---|---|---|
| [`ITextMeasurer`](./text-measurer) | The width and height of each label | `TextMeasurer.Default`, the widths of Liberation Sans | `textMeasurer` |
| [`IIconProvider`](./icons) | The icons a diagram names, such as `logos:aws` | `IconRegistry.Default`, mermaid.js's architecture icons | `icons` |
| [`ILayoutEngine`](./layout-engine) | Where the nodes, groups and edges of a graph diagram go | None, so STM's `elk` and `dagre` lay out | `layoutEngines` |
| [`IThemeProvider`](./theme-provider) | The themes a diagram's `theme` can name | `MermaidThemes.Default`, mermaid.js's 11 themes | `themes` |
| [`IDiagramLook`](./looks) | Config defaults, a theme, class styles and drawing options for every diagram | `MermaidJsLook`, plus STM's own looks and colour schemes | `looks` |
| [`IMermaidStyleCache`](./style-cache) | Where the resolved config and theme of each diagram type is kept | A new `MermaidStyleCache` per `Mermaid` | `styleCache` |

## Registering an extension

Pass each extension by its parameter's name: to the `Mermaid` constructor in C#, in the `MermaidParts` of
`createMermaid` in TypeScript, and to `createMermaid` in Dart. Every parameter is optional. In TypeScript and Dart, the
functions `renderSvg`, `render`, `parse` and the others take the `Mermaid` to use last:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

var mermaid = new Mermaid(
	new MermaidOptions { Look = "brand" },
	textMeasurer: TextMeasurer.Default,
	icons: IconRegistry.Default,
	themes: MermaidThemes.Default,
	styleCache: new MermaidStyleCache(capacity: 16),
	looks: [new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b"))]);

string svg = mermaid.RenderSvg("flowchart LR\n  a --> b");
```

```ts [TypeScript]
import {
  ColorScheme,
  ColorSchemeLook,
  IconRegistry,
  MermaidOptions,
  MermaidStyleCache,
  MermaidThemes,
  TextMeasurer,
  createMermaid,
  renderSvg,
} from 'splash-the-musical';

const options = new MermaidOptions();
options.look = 'brand';
const mermaid = createMermaid({
  options,
  textMeasurer: TextMeasurer.default_,
  icons: IconRegistry.default_,
  themes: MermaidThemes.default_,
  styleCache: new MermaidStyleCache(16),
  looks: [new ColorSchemeLook('brand', new ColorScheme('#fdfcf8', '#2b2b2b'))],
});

const svg = renderSvg('flowchart LR\n  a --> b', undefined, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(
    options: MermaidOptions()..look = 'brand',
    textMeasurer: TextMeasurer.default_,
    icons: IconRegistry.default_,
    themes: MermaidThemes.default_,
    styleCache: MermaidStyleCache(16),
    looks: [ColorSchemeLook('brand', ColorScheme('#fdfcf8', '#2b2b2b'))],
  );

  print(renderSvg('flowchart LR\n  a --> b', mermaid: mermaid));
}
```

:::

In .NET, `AddSplashTheMusical` registers an `IMermaid` that takes each extension from the service collection.
[Hosting in .NET](/guide/hosting/dotnet#extensions) shows how to register each one.

## What every extension point shares

STM calls an extension through its interface with no reflection. In .NET, STM calls an extension from many threads at
once, because one `Mermaid` serves concurrent renders, so each implementation is immutable or thread safe, as its
interface's documentation asks. A host published with native AOT stays AOT compatible when its extensions are. In
TypeScript and Dart, a `Mermaid` runs on the thread, worker or isolate that calls it, and an extension is called from
there alone.
