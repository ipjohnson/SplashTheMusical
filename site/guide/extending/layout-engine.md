# Layout engines

mermaid's `layout` config key names the engine that lays out a flowchart, state, class, ER, requirement, use case or
agentflow diagram, and a mindmap whose `layout` names `elk`, `dagre` or a host's engine. STM's own is `dagre`, a port of
mermaid.js's dagre, which also lays out `elk`, the default, unless the host gives an `IElkLayoutEngine`. A host adds an
engine by implementing `ILayoutEngine`. STM gives it a `LayoutGraph` of measured nodes, groups and edges, and the engine
writes where each goes. STM draws the result with its own shapes, markers, labels and looks.

## The layout `sugiyama`

This section is C# only. The package `SplashTheMusical.Layout.Sugiyama` is an engine STM ships for .NET: Mermaider's
`Sugiyama` engine, which routes edges orthogonally. It is not transpiled, so the npm and pub packages do not have it.
Add the package, pass the engine to `Mermaid`, and put `layout` in the site config to make it the default of every
diagram. A diagram can still ask for `elk` or `dagre`, unless `LockedKeys` holds `layout`:

```bash
dotnet add package SplashTheMusical.Layout.Sugiyama --prerelease
```

```csharp
using SplashTheMusical;
using SplashTheMusical.Layout.Sugiyama;

var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["layout"] = MermaidValue.FromString(SugiyamaLayoutEngine.LayoutName),
});
var mermaid = new Mermaid(
	new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] },
	layoutEngines: [new SugiyamaLayoutEngine()]);

string svg = mermaid.RenderSvg("flowchart TD\n  a --> b --> c");
```

With dependency injection, `AddSugiyamaLayout` registers the engine next to `AddSplashTheMusical`, as
[Hosting in .NET](/guide/hosting/dotnet#extensions) shows.

`sugiyama` does not reproduce dagre or ELK, so a diagram laid out with it does not match mermaid.js. Its
[README](https://github.com/ipjohnson/SplashTheMusical/blob/main/src/SplashTheMusical.Layout.Sugiyama/README.md)
lists what of the graph it drops: a group's own direction, the same-rank pairs, room for head and tail labels, padding
per group and fractional minimum lengths.

## An engine of your own

An engine answers to a `Name` and lays out a graph in `Layout`. It sets each node's centre, each group's box by its
centre, each edge's route and each label's centre, and the graph's `Width` and `Height`. This one puts the nodes on one
line, across for `LR` and `RL` and down for `TB` and `BT`, boxes each group around its members, and leaves each edge's
`Points` empty, which STM draws as a straight line.

TypeScript and Dart name `Layout` by its parameters, `layoutLayoutGraphCancellationToken`. Neither package exports
`CancellationToken`, so the TypeScript engine is an object typed `ILayoutEngine`, which gives the method's parameters
their types, and the Dart engine leaves the token's type to the interface:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Diagrams;

var mermaid = new Mermaid(layoutEngines: [new LineLayoutEngine()]);
string svg = mermaid.RenderSvg("""
	---
	config:
	  layout: line
	---
	flowchart LR
	  subgraph warehouse [Warehouse]
	    a[Pack] --> b[Ship]
	  end
	  b -->|carrier| c[Deliver]
	""");

sealed class LineLayoutEngine : ILayoutEngine
{
	public string Name => "line";

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		cancellationToken.ThrowIfCancellationRequested();
		var across = graph.Direction is LayoutDirection.LeftToRight or LayoutDirection.RightToLeft;
		var thickness = graph.Nodes.Count == 0 ? 0 : graph.Nodes.Max(node => across ? node.Height : node.Width);

		// The gap between two nodes holds the widest edge label.
		var gap = graph.RankSpacing + graph.Edges.SelectMany(e => e.Labels).Select(l => across ? l.Width : l.Height).DefaultIfEmpty(0).Max();
		var at = 0.0;
		foreach (var node in graph.Nodes)
		{
			var length = across ? node.Width : node.Height;
			(node.X, node.Y) = across ? (at + (length / 2), thickness / 2) : (thickness / 2, at + (length / 2));
			at += length + gap;
		}

		// A group comes before the groups it holds, so the innermost are boxed first, from the end.
		for (var g = graph.Groups.Count - 1; g >= 0; g--)
		{
			var group = graph.Groups[g];
			var members = group.Nodes.Select(n => graph.Nodes[n]).Select(n => (n.X, n.Y, n.Width, n.Height))
				.Concat(group.Groups.Select(c => graph.Groups[c]).Select(c => (c.X, c.Y, c.Width, c.Height)))
				.DefaultIfEmpty((0, 0, 0, 0))
				.ToList();
			var left = members.Min(m => m.X - (m.Width / 2)) - group.Padding;
			var right = members.Max(m => m.X + (m.Width / 2)) + group.Padding;
			var top = members.Min(m => m.Y - (m.Height / 2)) - group.Padding - group.LabelHeight;
			var bottom = members.Max(m => m.Y + (m.Height / 2)) + group.Padding;
			var width = Math.Max(right - left, group.LabelWidth + (2 * group.Padding));
			(group.X, group.Y, group.Width, group.Height) = ((left + right) / 2, (top + bottom) / 2, width, bottom - top);
		}

		// A group's title sticks out above the line, so move everything to start at 0, 0, the corner of the graph's box.
		var boxes = graph.Nodes.Select(n => (n.X, n.Y, n.Width, n.Height)).Concat(graph.Groups.Select(g => (g.X, g.Y, g.Width, g.Height))).ToList();
		var minX = boxes.Select(b => b.X - (b.Width / 2)).DefaultIfEmpty(0).Min();
		var minY = boxes.Select(b => b.Y - (b.Height / 2)).DefaultIfEmpty(0).Min();
		graph.Nodes.ForEach(node => (node.X, node.Y) = (node.X - minX, node.Y - minY));
		graph.Groups.ForEach(group => (group.X, group.Y) = (group.X - minX, group.Y - minY));
		graph.Width = boxes.Select(b => b.X + (b.Width / 2) - minX).DefaultIfEmpty(0).Max();
		graph.Height = boxes.Select(b => b.Y + (b.Height / 2) - minY).DefaultIfEmpty(0).Max();

		foreach (var edge in graph.Edges)
		{
			var (fromX, fromY) = edge.Source >= 0 ? (graph.Nodes[edge.Source].X, graph.Nodes[edge.Source].Y) : (graph.Groups[edge.SourceGroup].X, graph.Groups[edge.SourceGroup].Y);
			var (toX, toY) = edge.Target >= 0 ? (graph.Nodes[edge.Target].X, graph.Nodes[edge.Target].Y) : (graph.Groups[edge.TargetGroup].X, graph.Groups[edge.TargetGroup].Y);
			foreach (var label in edge.Labels)
			{
				(label.X, label.Y) = ((fromX + toX) / 2, (fromY + toY) / 2);
			}
		}
	}
}
```

```ts [TypeScript]
import { LayoutDirection, createMermaid, renderSvg, type ILayoutEngine } from 'splash-the-musical';

interface Box { x: number; y: number; width: number; height: number }

const least = (values: number[]) => (values.length === 0 ? 0 : Math.min(...values));
const greatest = (values: number[]) => (values.length === 0 ? 0 : Math.max(...values));

const lineLayoutEngine: ILayoutEngine = {
  name: 'line',

  layoutLayoutGraphCancellationToken(graph, cancellationToken) {
    cancellationToken.throwIfCancellationRequested();
    const across = graph.direction === LayoutDirection.LeftToRight || graph.direction === LayoutDirection.RightToLeft;
    const thickness = greatest(graph.nodes.map(node => (across ? node.height : node.width)));

    // The gap between two nodes holds the widest edge label.
    const labels = graph.edges.flatMap(edge => edge.labels);
    const gap = graph.rankSpacing + greatest(labels.map(label => (across ? label.width : label.height)));
    let at = 0;
    for (const node of graph.nodes) {
      const length = across ? node.width : node.height;
      node.x = across ? at + length / 2 : thickness / 2;
      node.y = across ? thickness / 2 : at + length / 2;
      at += length + gap;
    }

    // A group comes before the groups it holds, so the innermost are boxed first, from the end.
    for (let g = graph.groups.length - 1; g >= 0; g--) {
      const group = graph.groups[g];
      const members: Box[] = [...group.nodes.map(n => graph.nodes[n]), ...group.groups.map(c => graph.groups[c])];
      if (members.length === 0) {
        members.push({ x: 0, y: 0, width: 0, height: 0 });
      }

      const left = least(members.map(m => m.x - m.width / 2)) - group.padding;
      const right = greatest(members.map(m => m.x + m.width / 2)) + group.padding;
      const top = least(members.map(m => m.y - m.height / 2)) - group.padding - group.labelHeight;
      const bottom = greatest(members.map(m => m.y + m.height / 2)) + group.padding;
      group.x = (left + right) / 2;
      group.y = (top + bottom) / 2;
      group.width = Math.max(right - left, group.labelWidth + 2 * group.padding);
      group.height = bottom - top;
    }

    // A group's title sticks out above the line, so move everything to start at 0, 0, the corner of the graph's box.
    const boxes: Box[] = [...graph.nodes, ...graph.groups];
    const minX = least(boxes.map(b => b.x - b.width / 2));
    const minY = least(boxes.map(b => b.y - b.height / 2));
    graph.width = greatest(boxes.map(b => b.x + b.width / 2 - minX));
    graph.height = greatest(boxes.map(b => b.y + b.height / 2 - minY));
    for (const box of boxes) {
      box.x -= minX;
      box.y -= minY;
    }

    for (const edge of graph.edges) {
      const from = edge.source >= 0 ? graph.nodes[edge.source] : graph.groups[edge.sourceGroup];
      const to = edge.target >= 0 ? graph.nodes[edge.target] : graph.groups[edge.targetGroup];
      for (const label of edge.labels) {
        label.x = (from.x + to.x) / 2;
        label.y = (from.y + to.y) / 2;
      }
    }
  },
};

const mermaid = createMermaid({ layoutEngines: [lineLayoutEngine] });
const svg = renderSvg(`---
config:
  layout: line
---
flowchart LR
  subgraph warehouse [Warehouse]
    a[Pack] --> b[Ship]
  end
  b -->|carrier| c[Deliver]
`, undefined, mermaid);
```

```dart [Dart]
import 'dart:math';

import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(layoutEngines: [LineLayoutEngine()]);
  print(renderSvg('''
---
config:
  layout: line
---
flowchart LR
  subgraph warehouse [Warehouse]
    a[Pack] --> b[Ship]
  end
  b -->|carrier| c[Deliver]
''', mermaid: mermaid));
}

typedef Box = ({double x, double y, double width, double height});

double least(Iterable<double> values) => values.isEmpty ? 0 : values.reduce(min);
double greatest(Iterable<double> values) => values.isEmpty ? 0 : values.reduce(max);

class LineLayoutEngine implements ILayoutEngine {
  @override
  String get name => 'line';

  @override
  void layoutLayoutGraphCancellationToken(LayoutGraph graph, cancellationToken) {
    cancellationToken.throwIfCancellationRequested();
    final across = graph.direction == LayoutDirection.LeftToRight || graph.direction == LayoutDirection.RightToLeft;
    final thickness = greatest(graph.nodes.map((node) => across ? node.height : node.width));

    // The gap between two nodes holds the widest edge label.
    final labels = graph.edges.expand((edge) => edge.labels);
    final gap = graph.rankSpacing + greatest(labels.map((label) => across ? label.width : label.height));
    var at = 0.0;
    for (final node in graph.nodes) {
      final length = across ? node.width : node.height;
      node.x = across ? at + length / 2 : thickness / 2;
      node.y = across ? thickness / 2 : at + length / 2;
      at += length + gap;
    }

    // A group comes before the groups it holds, so the innermost are boxed first, from the end.
    for (var g = graph.groups.length - 1; g >= 0; g--) {
      final group = graph.groups[g];
      final members = <Box>[
        for (final n in group.nodes) (x: graph.nodes[n].x, y: graph.nodes[n].y, width: graph.nodes[n].width, height: graph.nodes[n].height),
        for (final c in group.groups) (x: graph.groups[c].x, y: graph.groups[c].y, width: graph.groups[c].width, height: graph.groups[c].height),
      ];
      if (members.isEmpty) {
        members.add((x: 0, y: 0, width: 0, height: 0));
      }

      final left = least(members.map((m) => m.x - m.width / 2)) - group.padding;
      final right = greatest(members.map((m) => m.x + m.width / 2)) + group.padding;
      final top = least(members.map((m) => m.y - m.height / 2)) - group.padding - group.labelHeight;
      final bottom = greatest(members.map((m) => m.y + m.height / 2)) + group.padding;
      group.x = (left + right) / 2;
      group.y = (top + bottom) / 2;
      group.width = max(right - left, group.labelWidth + 2 * group.padding);
      group.height = bottom - top;
    }

    // A group's title sticks out above the line, so move everything to start at 0, 0, the corner of the graph's box.
    final boxes = <Box>[
      for (final n in graph.nodes) (x: n.x, y: n.y, width: n.width, height: n.height),
      for (final g in graph.groups) (x: g.x, y: g.y, width: g.width, height: g.height),
    ];
    final minX = least(boxes.map((b) => b.x - b.width / 2));
    final minY = least(boxes.map((b) => b.y - b.height / 2));
    graph.width = greatest(boxes.map((b) => b.x + b.width / 2 - minX));
    graph.height = greatest(boxes.map((b) => b.y + b.height / 2 - minY));
    for (final node in graph.nodes) {
      node.x -= minX;
      node.y -= minY;
    }
    for (final group in graph.groups) {
      group.x -= minX;
      group.y -= minY;
    }

    for (final edge in graph.edges) {
      final (fromX, fromY) = edge.source >= 0
          ? (graph.nodes[edge.source].x, graph.nodes[edge.source].y)
          : (graph.groups[edge.sourceGroup].x, graph.groups[edge.sourceGroup].y);
      final (toX, toY) = edge.target >= 0
          ? (graph.nodes[edge.target].x, graph.nodes[edge.target].y)
          : (graph.groups[edge.targetGroup].x, graph.groups[edge.targetGroup].y);
      for (final label in edge.labels) {
        label.x = (fromX + toX) / 2;
        label.y = (fromY + toY) / 2;
      }
    }
  }
}
```

:::

A diagram picks the engine with `layout: line` in its front matter or an `%%{init}%%` directive. In .NET, a host with
dependency injection registers each engine as an `ILayoutEngine`, as [Hosting in .NET](/guide/hosting/dotnet#extensions)
shows.

This engine does not reverse `RL` and `BT`, and a node outside a group can fall inside the group's box. An engine for
real diagrams orders the nodes by rank and keeps each group's members together.

## What the graph holds

| Member | What it is |
|---|---|
| `LayoutGraph.Direction`, `NodeSpacing`, `RankSpacing` | The diagram's direction, and the spacing of its config's `nodeSpacing` and `rankSpacing` |
| `LayoutGraph.Nodes` | Each node's id, measured `Width` and `Height`, its `Group`, and its `Outline` as a polygon around its centre, or `null` for a box. The engine sets `X` and `Y`, the centre |
| `LayoutGraph.Groups` | Each subgraph or composite state, before the groups it holds, with its members, its title's size, its `Padding` and its own `Direction`. The engine sets `X`, `Y`, `Width` and `Height` |
| `LayoutGraph.Edges` | Each edge's ends by index, a node or a group's border, its `MinLength` in ranks, whether it is `Invisible`, and its `Labels`: the centre label first, then head and tail labels. The engine fills `Points` and sets each label's `X` and `Y` |
| `LayoutGraph.SameRank` | Pairs of nodes that share a rank, such as the entry nodes ELK keeps on the first rank |

Nodes, groups and edges are referred to by their index in these lists. The engine chooses the origin of its
coordinates, and STM reads the graph's box as running from 0, 0 to `Width`, `Height`.

## What STM guarantees

- A registered engine that answers to the resolved `layout` lays the diagram out before STM's own engines are asked.
  An engine named `elk` or `dagre` replaces STM's engine of that name.
- A host that registers no engine, or whose engines no diagram names, gets the same SVG as before.
- STM leaves out route points inside an end's box, draws the rest from the source's centre to the target's centre, and
  clips the line at each end's outline. An edge keeps its own curve.
- The render's limits hold. `MaxNodesAfterLayout` counts the graph before the call. The engine's token is cancelled with
  the render's and at `RenderDeadline`, and a cancellation by the deadline becomes a `MermaidResourceLimitException`.
- An engine that writes a value that is not finite, or adds or removes nodes, groups or edges, is refused with an
  `InvalidOperationException` that names it.
- The style cache keys its entries by the resolved config, which holds `layout`, so two engines of one `Mermaid` never
  share a cached layout value.

## What it does not do

- Only the diagram types named at the top of this page read `layout`. Every other type lays itself out.
- A `layout` no engine answers to and STM does not know falls back to `dagre` with the warning mermaid.js logs:
  `Layout algorithm grid is not registered. Using dagre as fallback.`
- An engine of your own gets no parity claim. Only `elk` and `dagre` are held to mermaid.js's drawings.
