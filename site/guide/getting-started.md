# Getting started

STM renders a Mermaid source to SVG. In C# it does so through `IMermaid`, and `Mermaid.Default` is a ready instance.
The npm package `splash-the-musical` and the pub package `splash_the_musical` are STM transpiled to TypeScript and
Dart, and their `renderSvg` draws with `Mermaid.default_`. Pick a language in any tab, and every example on the site
shows that language.

## Install

::: code-group

```bash [C#]
dotnet add package SplashTheMusical --prerelease
```

```bash [TypeScript]
npm install splash-the-musical
```

```yaml [Dart]
dependencies:
  splash_the_musical:
    git:
      url: https://github.com/ipjohnson/SplashTheMusical
      ref: dart-v<version>
      path: splash_the_musical
```

:::

The Dart package is not on pub.dev. Each release adds a commit to the branch `dart` with the tag `dart-v<version>`,
and an app depends on the package by git at that tag.

## Render

::: code-group

```csharp [C#]
using SplashTheMusical;

string svg = Mermaid.Default.RenderSvg("""
	flowchart TD
	  A[Order placed] --> B{In stock?}
	  B -->|yes| C[Ship]
	  B -->|no| D[Back-order]
	""");
```

```ts [TypeScript]
import { renderSvg } from 'splash-the-musical';

const svg = renderSvg(`
flowchart TD
  A[Order placed] --> B{In stock?}
  B -->|yes| C[Ship]
  B -->|no| D[Back-order]
`);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final svg = renderSvg('''
flowchart TD
  A[Order placed] --> B{In stock?}
  B -->|yes| C[Ship]
  B -->|no| D[Back-order]
''');
  print(svg);
}
```

:::

`RenderOptions` changes one call, such as the look it draws in:

::: code-group

```csharp [C#]
string calm = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "calm" });
```

```ts [TypeScript]
import { RenderOptions, renderSvg } from 'splash-the-musical';

const options = new RenderOptions();
options.look = 'calm';
const calm = renderSvg(source, options);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final calm = renderSvg(source, options: RenderOptions()..look = 'calm');
  print(calm);
}
```

:::

## Render through dependency injection

This section is C# only. TypeScript and Dart have no service collection, and their `createMermaid` builds a `Mermaid`
of the parts it is given.

`AddSplashTheMusical` registers `IMermaid` in a service collection:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;

services.AddSplashTheMusical();
```

A class then takes `IMermaid` in its constructor and calls `RenderSvg` on it.

## Show a diagram in a page or an app

On the web, the custom element `<stm-diagram>` of the npm package `splash-the-musical-viewer` draws a source in a
Worker. In Flutter, the widget `StmDiagram` of the pub package `splash_the_musical_viewer` draws it. Both pan, zoom and
fit, and both play an `animation:` block, with no .NET and no server.
[The viewers' design](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/viewers.md) is their reference.

## Next

- [Parsing and diagnostics](/guide/parsing) reads a source into its document and reports why one does not parse.
- [Generating and writing documents](/guide/generating) builds or changes a document in C# and writes it as Mermaid.
- [The `stm` command](/guide/cli) renders, checks and formats `.mmd` files from a shell.
- [Limits for untrusted input](/guide/untrusted-input) sets the deadline and size limits and cancels a render.
- [Layout engines](/guide/layout-engines) picks `elk` or `dagre`, adds a host's own engine and the `sugiyama` package.
- [Strict styling](/guide/strict-styling) draws diagrams in the host's look whatever styling their authors wrote.
- [Performance](/guide/performance) shares the style cache and sizes the buffer pool.
- [Looks](/guide/looks) draws diagrams in STM's own looks and colour schemes.
- [SVG for viewers without CSS](/guide/attribute-output) writes SVG that flutter_svg and other viewers without CSS draw.
- [Labels in your own font](/guide/fonts) sizes labels for the font the SVG is drawn in.
- [Animated diagrams](/guide/animation) plays a diagram's steps.

## How close STM is to mermaid.js

The [parity report](/parity) gives the pass rate of each diagram type at each level. The [comparison](/compare/) shows
mermaid.js's drawing and STM's of every corpus case side by side.
