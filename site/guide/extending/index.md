# Extending STM

A host changes how STM measures, draws and lays out a diagram through six extension points. Each is an interface with
a default that STM uses when the host gives none.

| Extension point | What it decides | Default | `Mermaid` parameter |
|---|---|---|---|
| [`ITextMeasurer`](./text-measurer) | The width and height of each label | `TextMeasurer.Default`, the widths of Liberation Sans | `textMeasurer` |
| [`IIconProvider`](./icons) | The icons a diagram names, such as `logos:aws` | `IconRegistry.Default`, mermaid.js's architecture icons | `icons` |
| [`ILayoutEngine`](./layout-engine) | Where the nodes, groups and edges of a graph diagram go | None, so STM's `elk` and `dagre` lay out | `layoutEngines` |
| [`IThemeProvider`](./theme-provider) | The themes a diagram's `theme` can name | `MermaidThemes.Default`, mermaid.js's 11 themes | `themes` |
| [`IDiagramLook`](./looks) | Config defaults, a theme, class styles and drawing options for every diagram | `MermaidJsLook`, plus STM's own looks and colour schemes | `looks` |
| [`IMermaidStyleCache`](./style-cache) | Where the resolved config and theme of each diagram type is kept | A new `MermaidStyleCache` per `Mermaid` | `styleCache` |

## Registering an extension

Without dependency injection, pass each extension to the `Mermaid` constructor by name. Every parameter is optional:

```csharp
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

With dependency injection, `AddSplashTheMusical` registers `IMermaid` as a singleton. The `Mermaid` it makes takes
`ITextMeasurer`, `IIconProvider`, `IThemeProvider` and `IMermaidStyleCache` from the container, and every
`ILayoutEngine` and every `IDiagramLook`. Each of its registrations is a `TryAdd`, so a host's own registration wins
whether it comes before or after the call:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Layout.Sugiyama;
using SplashTheMusical.Looks;

var services = new ServiceCollection();
services.AddSingleton<IMermaidStyleCache>(new MermaidStyleCache(capacity: 16));
services.AddSingleton<IDiagramLook>(new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b")));
services.AddSplashTheMusical();
services.AddSugiyamaLayout();
services.ConfigureMermaid(options => options with { Look = "brand" });

using var provider = services.BuildServiceProvider();
var mermaid = provider.GetRequiredService<IMermaid>();
string svg = mermaid.RenderSvg("flowchart LR\n  a --> b");
```

`ConfigureMermaid` adds a step to the `MermaidOptions` the container gives `Mermaid`. The steps run in the order they
were added, from `MermaidOptions.Default`. A `MermaidOptions` the host registers itself replaces them.

[`samples/SplashTheMusical.Sample`](https://github.com/ipjohnson/SplashTheMusical/tree/main/samples/SplashTheMusical.Sample)
is a host that registers STM this way, with its own style cache and the layout `sugiyama`. CI publishes it with native
AOT and runs it.

## What every extension point shares

STM calls an extension from many threads at once, because one `Mermaid` serves concurrent renders. Each
implementation is immutable or thread safe, as its interface's documentation asks. STM calls them through their
interfaces with no reflection, so a host published with native AOT stays AOT compatible when its extensions are.
