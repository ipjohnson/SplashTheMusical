# SplashTheMusical.Layout.Sugiyama

The layout `sugiyama` for [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical). It lays out flowchart,
state, class, ER and requirement diagrams with the layered engine of [Mermaider](https://github.com/nullean/mermaider),
the [`Sugiyama`](https://www.nuget.org/packages/Sugiyama) package. That engine ranks with network simplex, orders by
barycentre sweeps, places with Brandes and Köpf, and routes edges orthogonally. STM draws the result with its own
shapes, markers, labels and looks.

The engine does not reproduce dagre or ELK. A diagram laid out with it does not match mermaid.js, and STM claims no
parity for it. STM's own engines, `elk` and `dagre`, are the ones that match mermaid.js.

The package is AOT compatible. It depends on `SplashTheMusical` and `Sugiyama`.

## Use it

Register it next to `AddSplashTheMusical`. A diagram then picks it with `layout: sugiyama`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Layout.Sugiyama;

var services = new ServiceCollection();
services.AddSplashTheMusical();
services.AddSugiyamaLayout();
using var provider = services.BuildServiceProvider();
var mermaid = provider.GetRequiredService<IMermaid>();

var svg = mermaid.RenderSvg("""
	---
	config:
	  layout: sugiyama
	---
	flowchart LR
	  a --> b --> c
	""");
```

To make it the default of every diagram, put `layout: sugiyama` in the site config. A diagram can still ask for `elk`
or `dagre` in its front matter, unless `layout` is one of the `LockedKeys`:

```csharp
services.AddSplashTheMusical();
services.AddSugiyamaLayout();
services.ConfigureMermaid(options => options with
{
	SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["layout"] = MermaidValue.FromString(SugiyamaLayoutEngine.LayoutName),
	}),
});
```

Without dependency injection, give the engine to `Mermaid`:

```csharp
var mermaid = new Mermaid(layoutEngines: [new SugiyamaLayoutEngine()]);
```

## What the mapping drops

STM gives an engine a `LayoutGraph`. This package maps it to `HierarchicalLayout.Compute` of `Sugiyama` and maps the
result back. These parts of the graph do not reach `Sugiyama`, or reach it changed:

- **A group's own direction**, such as a subgraph's `direction LR`. Every group is laid out in the diagram's direction.
- **Same-rank pairs** (`LayoutGraph.SameRank`), which `HierarchicalLayout.Compute` does not honour.
- **Head and tail labels**, such as a class relation's multiplicities. `Sugiyama` places one label per edge, the centre
  label. The package puts each head or tail label beside the end of the route after the layout, so no room is made
  for it. A second centre label goes where the first does.
- **Group padding and title height per group.** `Sugiyama` takes one of each for all groups, so every group gets the
  largest padding and the tallest title.
- **The title's width.** `Sugiyama` 0.19.0 sizes a title from the length of its text, so the package passes a title of
  the length that is as wide as the measured title with the padding on each side.
- **Node outlines.** An outline becomes the closest of `Sugiyama`'s box, diamond and ellipse, or attaches edges at the
  middle of a side when it is none of them.
- **Fractional minimum lengths**, which are rounded to whole ranks.
- **An edge to a group's border.** `Sugiyama` takes it as an edge to the group's first node with the group as its end.
  A group without members gets one of no size, because `Sugiyama` refuses an edge to an empty group.

An invisible edge, such as a flowchart's `~~~`, is laid out like any other, and STM draws no line for it.

## License

MIT. `Sugiyama` is MIT licensed by Nullean.
