# Performance

A `Mermaid` keeps two things between calls: the styles it resolved, in its `IMermaidStyleCache`, and the buffers its
renders reuse, in its `MermaidBufferPool`. Both are safe on any number of threads. So keep one `Mermaid` for the life
of the app, as `Mermaid.Default` is, and do not make one per call. TypeScript and Dart name it `Mermaid.default_`, and
their `renderSvg` uses it when it is given no `Mermaid`. In C#, the singleton that `AddSplashTheMusical` registers is
one too.

## The style cache

A render resolves the config and the theme of its diagram type, which costs more than drawing a small diagram. Each
`Mermaid` keeps the result in an `IMermaidStyleCache`, so only the first render of a type and config pays for it. The
default `MermaidStyleCache` keeps one entry per diagram type for the instance's own config. It also keeps the 64 most
recently used entries of diagrams that set config in front matter or a directive, and of calls that pass a
`SiteConfig`.

::: code-group

```csharp [C#]
using SplashTheMusical;

// One cache for several instances, or one that keeps nothing.
var shared = new MermaidStyleCache(capacity: 256);
var light = new Mermaid(styleCache: shared);
var dark = new Mermaid(new MermaidOptions { Look = "calm-dark" }, styleCache: shared);
var uncached = new Mermaid(styleCache: MermaidStyleCache.None);
```

```ts [TypeScript]
import { MermaidOptions, MermaidStyleCache, createMermaid } from 'splash-the-musical';

// One cache for several instances, or one that keeps nothing.
const shared = new MermaidStyleCache(256);
const light = createMermaid({ styleCache: shared });
const darkOptions = new MermaidOptions();
darkOptions.look = 'calm-dark';
const dark = createMermaid({ options: darkOptions, styleCache: shared });
const uncached = createMermaid({ styleCache: MermaidStyleCache.none });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

// One cache for several instances, or one that keeps nothing.
final shared = MermaidStyleCache(256);
final light = createMermaid(styleCache: shared);
final dark = createMermaid(options: MermaidOptions()..look = 'calm-dark', styleCache: shared);
final uncached = createMermaid(styleCache: MermaidStyleCache.none);
```

:::

`MermaidStyleCache.Clear` empties a cache, and `Count` gives how many entries it holds. In C#, a host with dependency
injection registers its own `IMermaidStyleCache` before or after `AddSplashTheMusical`, and the `Mermaid` it registers
takes it:

```csharp continues
services.AddSingleton<IMermaidStyleCache>(new MermaidStyleCache(capacity: 16));
services.AddSplashTheMusical();
```

A host can also implement `IMermaidStyleCache` itself. Its one method, `GetOrAdd`, serves many threads at once, and
returns for a key styles that `create` made for an equal key. It may call `create` more than once for a key, because
`create` is a pure function of the key.

## Resolve the styles once

`ResolveStyles` resolves a document's styles through the cache. A later render that passes them in
`RenderOptions.Styles` uses them without asking the cache. TypeScript and Dart name it
`resolveStylesMermaidDocumentRenderOptions`, and take `null` for the options:

::: code-group

```csharp [C#] continues
var document = light.Parse(source);
MermaidStyles styles = light.ResolveStyles(document);
string svg = light.RenderSvg(document, new RenderOptions { Styles = styles });
```

```ts [TypeScript] continues
import { RenderOptions, parse, renderDocument } from 'splash-the-musical';

const document = parse(source, undefined, light);
const styles = light.resolveStylesMermaidDocumentRenderOptions(document, null);
const options = new RenderOptions();
options.styles = styles;
const svg = renderDocument(document, options, light).svg;
```

```dart [Dart] continues
void main() {
  final document = parse(source, mermaid: light);
  final styles = light.resolveStylesMermaidDocumentRenderOptions(document, null);
  final svg = renderDocument(document, options: RenderOptions()..styles = styles, mermaid: light).svg;
  print(svg);
}
```

:::

A render uses passed-in styles when their `Key` equals the document's: the same diagram type, site config, themes and
config of the document's own. Otherwise it ignores them and asks the cache, so styles of another document never draw
the wrong diagram.

## The buffer pool

A render takes a set of buffers from its `Mermaid`'s `MermaidBufferPool`: the output buffer, the SVG writer's stacks
and the layout's graphs. It gives the set back when it ends, so a render that follows another allocates little more
than the string it returns. A render that throws drops its set, because it may have stopped half way.

The pool keeps at most `MaxRetained` sets. By default that is the processor count in .NET, and 1 in TypeScript and
Dart, which render one diagram at a time on a thread. A set that holds more than `MaxRetainedBytes` when it comes back,
1 MiB by default, is cut back to the size of a new one first, so one large diagram does not leave the pool holding a
large buffer. `MermaidBufferPool.None` keeps nothing. TypeScript and Dart take both arguments, with `null` for the
default count, and TypeScript takes the bytes as a `bigint`:

::: code-group

```csharp [C#]
// A pool for a server that renders up to 32 diagrams at once, each set kept under 4 MiB.
var pooled = new Mermaid(bufferPool: new MermaidBufferPool(maxRetained: 32, maxRetainedBytes: 4 << 20));

// Every render makes its buffers and leaves them to the garbage collector.
var unpooled = new Mermaid(bufferPool: MermaidBufferPool.None);
```

```ts [TypeScript]
import { MermaidBufferPool, createMermaid } from 'splash-the-musical';

// The default count of sets, each kept under 4 MiB.
const pooled = createMermaid({ bufferPool: new MermaidBufferPool(null, 4n << 20n) });

// Every render makes its buffers and leaves them to the garbage collector.
const unpooled = createMermaid({ bufferPool: MermaidBufferPool.none });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

// The default count of sets, each kept under 4 MiB.
final pooled = createMermaid(bufferPool: MermaidBufferPool(null, 4 << 20));

// Every render makes its buffers and leaves them to the garbage collector.
final unpooled = createMermaid(bufferPool: MermaidBufferPool.none);
```

:::

In C# with dependency injection, register a `MermaidBufferPool` before or after `AddSplashTheMusical` to replace the
default.

## Render to a buffer

This section is C# only. TypeScript and Dart render to a string.

`RenderSvg(document, IBufferWriter<byte>)` writes the SVG as UTF-8 and returns no string. A host that writes the SVG to
a stream or a response saves the string, which takes two bytes per character, and the time to encode it:

```csharp
using System.Buffers;

var buffer = new ArrayBufferWriter<byte>();
Mermaid.Default.RenderSvg(Mermaid.Default.Parse(source), buffer);

using var output = Console.OpenStandardOutput();
output.Write(buffer.WrittenSpan);
```

## Native AOT

This section is .NET only. A host that publishes with native AOT renders about 9% faster with
`<OptimizationPreference>Speed</OptimizationPreference>` in its project, for about 4% more binary. The `stm` command is
published that way.

## How it is measured

CI's budget job compares the .NET package's parse and render benchmarks with
[Mermaider](https://github.com/nullean/mermaider)'s on each pull request, and fails a row that is slower or allocates
more. The rows that are over the budget for a known reason are listed with their cause in
`docs/benchmarks/over-budget.txt`. The
[render performance design](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/render-performance.md) records
what each part costs and why, and
[docs/benchmarks](https://github.com/ipjohnson/SplashTheMusical/tree/main/docs/benchmarks) holds the latest results.
