# Layout engines

mermaid's `layout` config key names the engine that places a graph diagram's nodes and routes its edges. STM reads it
for flowchart, state, class, ER, requirement, use case and agentflow diagrams, and for a mindmap whose `layout` names
one of the engines below. A diagram names its engine in its front matter:

```yaml
---
config:
  layout: dagre
---
flowchart LR
  a --> b --> c
```

## The built-in engines

| `layout` | Engine |
|---|---|
| `elk`, the default | The host's `IElkLayoutEngine`, such as ReindeerRenderingKernel's, which reproduces the layouts of the ELK layered algorithm mermaid.js uses. Without one, `elk` is laid out with STM's own engine DeathRattleDazzle, which draws orthogonal edges and does not reproduce ELK's layouts |
| `dread` | DeathRattleDazzle, STM's own engine, which draws every edge as an orthogonal trace with a port of its own and frames every group. It does not reproduce mermaid.js, dagre or ELK. [Its document](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/death-rattle-dazzle-layout.md) says what it draws and what it does not do |
| `dagre` | A port of dagre-d3-es, the dagre mermaid.js uses |
| `swimlane`, `cose-bilkent` and the other ELK algorithms, such as `elk.force` | The dagre port, with a warning that STM lays the name out with dagre |
| a name nobody registers | The dagre port, with the warning mermaid.js logs |

A host gives its `IElkLayoutEngine` to the `Mermaid` constructor, or registers it before `AddSplashTheMusical` in C#.
In TypeScript and Dart it gives it to `createMermaid` as `elkEngine`.

With a host's `IElkLayoutEngine`, `elk` with a `config.elk` option the ELK glue does not pass on falls back to the
dagre port, with a warning that names the option. A graph over DeathRattleDazzle's item bound is laid out with the
dagre port, with a warning that names the bound. The warnings go to `RenderOptions.Diagnostics`.

A mindmap is laid out with ports of cytoscape's force-directed layouts unless its `layout` names `elk`, `dagre` or a
host's engine. A swimlane diagram is laid out with a port of mermaid.js's swimlane layout. The
[parity report](/parity) shows how close each type's layouts are to mermaid.js's.

## An engine of your own

A host adds an engine by implementing `ILayoutEngine`. `Layout` gets a `LayoutGraph` of measured nodes, groups and
edges with their labels. It writes each node's centre, each group's box, each edge's route and each label's centre
into it. STM then draws the result with its own shapes, markers, labels and looks.

In TypeScript and Dart the interface's method is `layoutLayoutGraphCancellationToken`. The packages do not export
`CancellationToken`, so a TypeScript engine types the token by the member it calls, and a Dart engine takes it as
`dynamic`.

This engine puts the nodes in one row in the diagram's order and draws each edge straight:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Diagrams;

sealed class RowEngine : ILayoutEngine
{
	public string Name => "row";

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		var x = 0.0;
		foreach (var node in graph.Nodes)
		{
			cancellationToken.ThrowIfCancellationRequested();
			node.X = x + node.Width / 2;
			node.Y = node.Height / 2;
			x += node.Width + graph.NodeSpacing;
		}

		// A group comes before the groups it holds, so the inner frames are placed first.
		for (var i = graph.Groups.Count - 1; i >= 0; i--)
		{
			var group = graph.Groups[i];
			var members = group.Nodes.Select(n => Box(graph.Nodes[n]))
				.Concat(group.Groups.Select(g => Box(graph.Groups[g])))
				.ToList();
			if (members.Count == 0)
			{
				continue;
			}

			var left = members.Min(b => b.Left) - group.Padding;
			var right = members.Max(b => b.Right) + group.Padding;
			var top = members.Min(b => b.Top) - group.Padding - group.LabelHeight;
			var bottom = members.Max(b => b.Bottom) + group.Padding;
			(group.X, group.Y, group.Width, group.Height) = ((left + right) / 2, (top + bottom) / 2, right - left, bottom - top);
		}

		foreach (var edge in graph.Edges)
		{
			var from = Centre(graph, edge.Source, edge.SourceGroup);
			var to = Centre(graph, edge.Target, edge.TargetGroup);
			foreach (var label in edge.Labels)
			{
				(label.X, label.Y) = ((from.X + to.X) / 2, (from.Y + to.Y) / 2 - label.Height);
			}
		}

		graph.Width = x;
		graph.Height = graph.Nodes.Select(Box).Concat(graph.Groups.Select(Box)).Max(b => b.Bottom);
	}

	private static LayoutPoint Centre(LayoutGraph graph, int node, int group) =>
		node >= 0 ? new(graph.Nodes[node].X, graph.Nodes[node].Y) : new(graph.Groups[group].X, graph.Groups[group].Y);

	private static (double Left, double Top, double Right, double Bottom) Box(LayoutNode n) =>
		(n.X - n.Width / 2, n.Y - n.Height / 2, n.X + n.Width / 2, n.Y + n.Height / 2);

	private static (double Left, double Top, double Right, double Bottom) Box(LayoutGroup g) =>
		(g.X - g.Width / 2, g.Y - g.Height / 2, g.X + g.Width / 2, g.Y + g.Height / 2);
}
```

```ts [TypeScript]
import { type ILayoutEngine, LayoutGraph, LayoutGroup, LayoutNode } from 'splash-the-musical';

type Box = { left: number; top: number; right: number; bottom: number };

class RowEngine implements ILayoutEngine {
	readonly name = 'row';

	layoutLayoutGraphCancellationToken(graph: LayoutGraph, cancellationToken: { throwIfCancellationRequested(): void }): void {
		let x = 0;
		for (const node of graph.nodes) {
			cancellationToken.throwIfCancellationRequested();
			node.x = x + node.width / 2;
			node.y = node.height / 2;
			x += node.width + graph.nodeSpacing;
		}

		// A group comes before the groups it holds, so the inner frames are placed first.
		for (let i = graph.groups.length - 1; i >= 0; i--) {
			const group = graph.groups[i];
			const members = [...group.nodes.map(n => box(graph.nodes[n])), ...group.groups.map(g => box(graph.groups[g]))];
			if (members.length === 0) {
				continue;
			}

			const left = Math.min(...members.map(b => b.left)) - group.padding;
			const right = Math.max(...members.map(b => b.right)) + group.padding;
			const top = Math.min(...members.map(b => b.top)) - group.padding - group.labelHeight;
			const bottom = Math.max(...members.map(b => b.bottom)) + group.padding;
			group.x = (left + right) / 2;
			group.y = (top + bottom) / 2;
			group.width = right - left;
			group.height = bottom - top;
		}

		for (const edge of graph.edges) {
			const from = centre(graph, edge.source, edge.sourceGroup);
			const to = centre(graph, edge.target, edge.targetGroup);
			for (const label of edge.labels) {
				label.x = (from.x + to.x) / 2;
				label.y = (from.y + to.y) / 2 - label.height;
			}
		}

		graph.width = x;
		graph.height = Math.max(...[...graph.nodes, ...graph.groups].map(item => box(item).bottom));
	}
}

function centre(graph: LayoutGraph, node: number, group: number): LayoutNode | LayoutGroup {
	return node >= 0 ? graph.nodes[node] : graph.groups[group];
}

function box(item: LayoutNode | LayoutGroup): Box {
	return {
		left: item.x - item.width / 2,
		top: item.y - item.height / 2,
		right: item.x + item.width / 2,
		bottom: item.y + item.height / 2,
	};
}
```

```dart [Dart]
import 'dart:math' as math;

import 'package:splash_the_musical/splash_the_musical.dart';

typedef Box = ({double left, double top, double right, double bottom});

final class RowEngine implements ILayoutEngine {
  @override
  String get name => 'row';

  @override
  void layoutLayoutGraphCancellationToken(LayoutGraph graph, dynamic cancellationToken) {
    var x = 0.0;
    for (final node in graph.nodes) {
      cancellationToken.throwIfCancellationRequested();
      node.x = x + node.width / 2;
      node.y = node.height / 2;
      x += node.width + graph.nodeSpacing;
    }

    // A group comes before the groups it holds, so the inner frames are placed first.
    for (var i = graph.groups.length - 1; i >= 0; i--) {
      final group = graph.groups[i];
      final members = [
        for (final n in group.nodes) nodeBox(graph.nodes[n]),
        for (final g in group.groups) groupBox(graph.groups[g]),
      ];
      if (members.isEmpty) {
        continue;
      }

      final left = members.map((b) => b.left).reduce(math.min) - group.padding;
      final right = members.map((b) => b.right).reduce(math.max) + group.padding;
      final top = members.map((b) => b.top).reduce(math.min) - group.padding - group.labelHeight;
      final bottom = members.map((b) => b.bottom).reduce(math.max) + group.padding;
      group
        ..x = (left + right) / 2
        ..y = (top + bottom) / 2
        ..width = right - left
        ..height = bottom - top;
    }

    for (final edge in graph.edges) {
      final from = centre(graph, edge.source, edge.sourceGroup);
      final to = centre(graph, edge.target, edge.targetGroup);
      for (final label in edge.labels) {
        label
          ..x = (from.x + to.x) / 2
          ..y = (from.y + to.y) / 2 - label.height;
      }
    }

    graph.width = x;
    graph.height = [...graph.nodes.map(nodeBox), ...graph.groups.map(groupBox)].map((b) => b.bottom).reduce(math.max);
  }

  static ({double x, double y}) centre(LayoutGraph graph, int node, int group) => node >= 0
      ? (x: graph.nodes[node].x, y: graph.nodes[node].y)
      : (x: graph.groups[group].x, y: graph.groups[group].y);

  static Box nodeBox(LayoutNode n) =>
      (left: n.x - n.width / 2, top: n.y - n.height / 2, right: n.x + n.width / 2, bottom: n.y + n.height / 2);

  static Box groupBox(LayoutGroup g) =>
      (left: g.x - g.width / 2, top: g.y - g.height / 2, right: g.x + g.width / 2, bottom: g.y + g.height / 2);
}
```

:::

An edge with no route is drawn straight from centre to centre and clipped at each end's outline. A route may run from
centre to centre or from border to border: STM leaves out the points inside an end's box.

Give the engine to `Mermaid`, or to `createMermaid` in TypeScript and Dart, and a diagram picks it with `layout: row`.
Or name it in the site config to make it the default of every diagram, and lock the key so a diagram cannot choose
another:

::: code-group

```csharp [C#] continues
// A diagram picks it with `layout: row` in its front matter or a directive.
var mermaid = new Mermaid(layoutEngines: [new RowEngine()]);

var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["layout"] = MermaidValue.FromString("row"),
});
var rowOnly = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] }, layoutEngines: [new RowEngine()]);
```

```ts [TypeScript] continues
import { MermaidOptions, createMermaid, mermaidValue } from 'splash-the-musical';

// A diagram picks it with `layout: row` in its front matter or a directive.
const mermaid = createMermaid({ layoutEngines: [new RowEngine()] });

const rowOnlyOptions = new MermaidOptions();
rowOnlyOptions.siteConfig = mermaidValue({ layout: 'row' });
rowOnlyOptions.lockedKeys = ['layout'];
const rowOnly = createMermaid({ options: rowOnlyOptions, layoutEngines: [new RowEngine()] });
```

```dart [Dart] continues
// A diagram picks it with `layout: row` in its front matter or a directive.
final mermaid = createMermaid(layoutEngines: [RowEngine()]);

final rowOnly = createMermaid(
  options: MermaidOptions()
    ..siteConfig = MermaidValue.fromEntries({'layout': MermaidValue.fromString('row')})
    ..lockedKeys = ['layout'],
  layoutEngines: [RowEngine()],
);
```

:::

In C# with dependency injection, every `ILayoutEngine` the container holds is given to the `Mermaid` that
`AddSplashTheMusical` registers. An engine named `dagre` or `elk` replaces STM's engine of that name.

The render's limits hold for an engine. Its token is cancelled with the render's and at `RenderDeadline`, and a
cancellation by the deadline becomes `MermaidResourceLimitException`. `MaxNodesAfterLayout` counts the graph's nodes and
groups before the call. A value that is not finite, or a node, group or edge the engine adds or removes, throws
`InvalidOperationException` with the engine's name.

## The `sugiyama` package

The NuGet package `SplashTheMusical.Layout.Sugiyama` adds the layout `sugiyama`, the `Sugiyama` engine of
[Mermaider](https://github.com/nullean/mermaider), which routes edges orthogonally. It does not reproduce dagre or ELK,
so a diagram laid out with it does not match mermaid.js.

The engine is .NET only. The npm package `splash-the-musical` and the pub package `splash_the_musical` hold the core
and the layout project, and not this package. In TypeScript and Dart, `layout: sugiyama` is a name nobody registers,
so it is laid out with the dagre port and the warning mermaid.js logs.

```bash
dotnet add package SplashTheMusical.Layout.Sugiyama --prerelease
```

Register it next to `AddSplashTheMusical`, and make it the default with `ConfigureMermaid` if you want:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical.Layout.Sugiyama;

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

Without dependency injection, pass `new SugiyamaLayoutEngine()` in `layoutEngines`. The
[package's README](https://github.com/ipjohnson/SplashTheMusical/blob/main/src/SplashTheMusical.Layout.Sugiyama/README.md)
lists what of the graph the engine drops, such as a group's own direction and the room for head and tail labels.
