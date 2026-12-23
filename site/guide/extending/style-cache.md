# The style cache

Before it draws a diagram, a render resolves the config and the theme of the diagram's type: mermaid.js's defaults,
the look, the site config, the front matter and the directives, and the theme variables they give. That costs more
than drawing a small diagram. The result is a `MermaidStyles`, and each `Mermaid` keeps it in an `IMermaidStyleCache`,
so only the first render of a type and config pays for it.

The default, a new `MermaidStyleCache` per `Mermaid`, keeps one entry per diagram type for the instance's own config.
It also keeps the 64 most recently used entries of diagrams that set config of their own in front matter or a
directive, or of calls that pass a `SiteConfig`, because their number has no bound.

## Sharing, sizing or turning off the cache

In TypeScript and Dart, `MermaidStyleCache` takes its capacity without a default, and
`MermaidStyleCache.DefaultCapacity` is the 64 that C# gives it:

::: code-group

```csharp [C#]
using SplashTheMusical;

const string source = "---\nconfig:\n  theme: forest\n---\nflowchart LR\n  a --> b";

// One cache for several instances, which keeps up to 256 entries of diagrams with config of their own.
var shared = new MermaidStyleCache(capacity: 256);
var light = new Mermaid(styleCache: shared);
var calm = new Mermaid(new MermaidOptions { Look = "calm" }, styleCache: shared);

// A cache that keeps nothing, so each render resolves its styles.
var uncached = new Mermaid(styleCache: MermaidStyleCache.None);

string svg = light.RenderSvg(source);
Console.WriteLine($"{shared.Count} entries");
```

```ts [TypeScript]
import { MermaidOptions, MermaidStyleCache, createMermaid, renderSvg } from 'splash-the-musical';

const source = '---\nconfig:\n  theme: forest\n---\nflowchart LR\n  a --> b';

// One cache for several instances, which keeps up to 256 entries of diagrams with config of their own.
const shared = new MermaidStyleCache(256);
const light = createMermaid({ styleCache: shared });
const calmOptions = new MermaidOptions();
calmOptions.look = 'calm';
const calm = createMermaid({ options: calmOptions, styleCache: shared });

// A cache that keeps nothing, so each render resolves its styles.
const uncached = createMermaid({ styleCache: MermaidStyleCache.none });

const svg = renderSvg(source, undefined, light);
console.log(`${shared.count} entries`);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  const source = '---\nconfig:\n  theme: forest\n---\nflowchart LR\n  a --> b';

  // One cache for several instances, which keeps up to 256 entries of diagrams with config of their own.
  final shared = MermaidStyleCache(256);
  final light = createMermaid(styleCache: shared);
  final calm = createMermaid(options: MermaidOptions()..look = 'calm', styleCache: shared);

  // A cache that keeps nothing, so each render resolves its styles.
  final uncached = createMermaid(styleCache: MermaidStyleCache.none);

  print(renderSvg(source, mermaid: light));
  print(renderSvg(source, mermaid: calm));
  print(renderSvg(source, mermaid: uncached));
  print('${shared.count} entries');
}
```

:::

`MermaidStyleCache.Clear` removes every entry. In .NET, a host with dependency injection registers the cache as the
`IMermaidStyleCache`, as [Hosting in .NET](/guide/hosting/dotnet#extensions) and the
[sample host](https://github.com/ipjohnson/SplashTheMusical/blob/main/samples/SplashTheMusical.Sample/Program.cs) do.

## Resolving styles once

A host that renders many documents of one type and config resolves their styles once and passes them to each render,
which then skips the cache. TypeScript and Dart name `ResolveStyles` by its parameters,
`resolveStylesMermaidDocumentRenderOptions`, and `ResolveStyles` of a type's id `resolveStylesStringRenderOptions`:

::: code-group

```csharp [C#]
using SplashTheMusical;

var mermaid = new Mermaid();
var document = mermaid.Parse("---\nconfig:\n  theme: dark\n---\npie\n  \"a\": 1\n  \"b\": 2");
MermaidStyles styles = mermaid.ResolveStyles(document);

string svg = mermaid.RenderSvg(document, new RenderOptions { Styles = styles });
```

```ts [TypeScript]
import { RenderOptions, createMermaid, parse, renderDocument } from 'splash-the-musical';

const mermaid = createMermaid();
const document = parse('---\nconfig:\n  theme: dark\n---\npie\n  "a": 1\n  "b": 2', undefined, mermaid);
const options = new RenderOptions();
options.styles = mermaid.resolveStylesMermaidDocumentRenderOptions(document, null);

const svg = renderDocument(document, options, mermaid).svg;
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid();
  final document = parse('---\nconfig:\n  theme: dark\n---\npie\n  "a": 1\n  "b": 2', mermaid: mermaid);
  final styles = mermaid.resolveStylesMermaidDocumentRenderOptions(document, null);

  print(renderDocument(document, options: RenderOptions()..styles = styles, mermaid: mermaid).svg);
}
```

:::

A render uses the styles it is passed when their `Key` equals the document's: the same diagram type, site config,
themes and config of the document's own. Otherwise it asks the cache. `ResolveStyles("flowchart-v2")` resolves the
styles of a diagram of a type that sets no config of its own, without a document. The type is the id of mermaid.js's
detector, which `MermaidDocument.DiagramType` gives.

## A cache of your own

A host implements `IMermaidStyleCache` to evict by its own rule or to report what the cache does. `GetOrAdd` returns the
styles kept for a key, or those `create` makes for it. This one counts how often STM resolves styles, and keeps them in
a `MermaidStyleCache`. A `Mermaid` of TypeScript or Dart runs on one thread, so the count there needs no
`Interlocked`:

::: code-group

```csharp [C#]
using SplashTheMusical;

var cache = new CountingStyleCache(new MermaidStyleCache());
var mermaid = new Mermaid(styleCache: cache);
mermaid.RenderSvg("flowchart LR\n  a --> b");
mermaid.RenderSvg("flowchart LR\n  b --> c");
Console.WriteLine($"Resolved {cache.Resolved} times");

sealed class CountingStyleCache(IMermaidStyleCache inner) : IMermaidStyleCache
{
	private long _resolved;

	public long Resolved => Interlocked.Read(ref _resolved);

	public MermaidStyles GetOrAdd(MermaidStyleKey key, Func<MermaidStyleKey, MermaidStyles> create) =>
		inner.GetOrAdd(key, k =>
		{
			Interlocked.Increment(ref _resolved);
			return create(k);
		});
}
```

```ts [TypeScript]
import {
  MermaidStyleCache,
  MermaidStyleKey,
  MermaidStyles,
  createMermaid,
  renderSvg,
  type IMermaidStyleCache,
} from 'splash-the-musical';

class CountingStyleCache implements IMermaidStyleCache {
  private readonly inner: IMermaidStyleCache;
  resolved = 0;

  constructor(inner: IMermaidStyleCache) {
    this.inner = inner;
  }

  getOrAdd(key: MermaidStyleKey, create: (key: MermaidStyleKey) => MermaidStyles): MermaidStyles {
    return this.inner.getOrAdd(key, k => {
      this.resolved++;
      return create(k);
    });
  }
}

const cache = new CountingStyleCache(new MermaidStyleCache(MermaidStyleCache.DefaultCapacity));
const mermaid = createMermaid({ styleCache: cache });
renderSvg('flowchart LR\n  a --> b', undefined, mermaid);
renderSvg('flowchart LR\n  b --> c', undefined, mermaid);
console.log(`Resolved ${cache.resolved} times`);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final cache = CountingStyleCache(MermaidStyleCache(MermaidStyleCache.DefaultCapacity));
  final mermaid = createMermaid(styleCache: cache);
  renderSvg('flowchart LR\n  a --> b', mermaid: mermaid);
  renderSvg('flowchart LR\n  b --> c', mermaid: mermaid);
  print('Resolved ${cache.resolved} times');
}

class CountingStyleCache implements IMermaidStyleCache {
  CountingStyleCache(this._inner);

  final IMermaidStyleCache _inner;

  int resolved = 0;

  @override
  MermaidStyles getOrAdd(MermaidStyleKey key, MermaidStyles Function(MermaidStyleKey) create) =>
      _inner.getOrAdd(key, (k) {
        resolved++;
        return create(k);
      });
}
```

:::

`MermaidStyleKey.HasCallConfig` tells a key of the instance's own config from one of a diagram with config of its own,
whose number a diagram's author decides. A cache that keeps every key of the second kind grows with every diagram an
untrusted author writes.

## What STM guarantees

- `create` is a pure function of the key, so a cache may call it more than once for one key, or drop an entry at any
  time. A render draws the same SVG either way.
- Two keys are equal when their inputs are equal by value, so two documents whose front matter differs only in its
  title share one entry. The theme provider and the look's themes are compared by reference.
- `MermaidStyles` is immutable, so one instance serves any number of threads and renders.
- In .NET, `MermaidStyleCache` publishes each entry whole, so a thread reads an entry another thread adds or none.

## What it does not do

- The cache holds nothing that depends on a diagram's content, such as its SVG or its layout. Only the type and the
  config decide an entry.
- In .NET, STM calls `GetOrAdd` from many threads at once, so an implementation is thread safe.
- `create` throws `MermaidParseException` when a theme variable is a colour STM cannot read, and a cache passes it on.
