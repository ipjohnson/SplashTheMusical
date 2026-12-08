# The style cache

Before it draws a diagram, a render resolves the config and the theme of the diagram's type: mermaid.js's defaults,
the look, the site config, the front matter and the directives, and the theme variables they give. That costs more
than drawing a small diagram. The result is a `MermaidStyles`, and each `Mermaid` keeps it in an `IMermaidStyleCache`,
so only the first render of a type and config pays for it.

The default, a new `MermaidStyleCache` per `Mermaid`, keeps one entry per diagram type for the instance's own config.
It also keeps the 64 most recently used entries of diagrams that set config of their own in front matter or a
directive, or of calls that pass a `SiteConfig`, because their number has no bound.

## Sharing, sizing or turning off the cache

```csharp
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

`MermaidStyleCache.Clear` removes every entry. With dependency injection, register the cache as the
`IMermaidStyleCache` before or after `AddSplashTheMusical`, as the
[sample host](https://github.com/ipjohnson/SplashTheMusical/blob/main/samples/SplashTheMusical.Sample/Program.cs)
does:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;

var services = new ServiceCollection();
services.AddSingleton<IMermaidStyleCache>(new MermaidStyleCache(capacity: 16));
services.AddSplashTheMusical();

using var provider = services.BuildServiceProvider();
string svg = provider.GetRequiredService<IMermaid>().RenderSvg("pie\n  \"a\": 1");
```

## Resolving styles once

A host that renders many documents of one type and config resolves their styles once and passes them to each render,
which then skips the cache:

```csharp
using SplashTheMusical;

var mermaid = new Mermaid();
var document = mermaid.Parse("---\nconfig:\n  theme: dark\n---\npie\n  \"a\": 1\n  \"b\": 2");
MermaidStyles styles = mermaid.ResolveStyles(document);

string svg = mermaid.RenderSvg(document, new RenderOptions { Styles = styles });
```

A render uses the styles it is passed when their `Key` equals the document's: the same diagram type, site config,
themes and config of the document's own. Otherwise it asks the cache. `ResolveStyles("flowchart-v2")` resolves the
styles of a diagram of a type that sets no config of its own, without a document. The type is the id of mermaid.js's
detector, which `MermaidDocument.DiagramType` gives.

## A cache of your own

A host implements `IMermaidStyleCache` to evict by its own rule or to report what the cache does. `GetOrAdd` returns the
styles kept for a key, or those `create` makes for it. This one counts how often STM resolves styles, and keeps them in
a `MermaidStyleCache`:

```csharp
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

`MermaidStyleKey.HasCallConfig` tells a key of the instance's own config from one of a diagram with config of its own,
whose number a diagram's author decides. A cache that keeps every key of the second kind grows with every diagram an
untrusted author writes.

## What STM guarantees

- `create` is a pure function of the key, so a cache may call it more than once for one key, or drop an entry at any
  time. A render draws the same SVG either way.
- Two keys are equal when their inputs are equal by value, so two documents whose front matter differs only in its
  title share one entry. The theme provider and the look's themes are compared by reference.
- `MermaidStyles` is immutable, so one instance serves any number of threads and renders.
- `MermaidStyleCache` publishes each entry whole, so a thread reads an entry another thread adds or none.

## What it does not do

- The cache holds nothing that depends on a diagram's content, such as its SVG or its layout. Only the type and the
  config decide an entry.
- STM calls `GetOrAdd` from many threads at once, so an implementation is thread safe.
- `create` throws `MermaidParseException` when a theme variable is a colour STM cannot read, and a cache passes it on.
