# The DeathRattleDazzle layout

DeathRattleDazzle is STM's own layout engine for graph diagrams, the layout `dread`. It draws every edge at right
angles, gives each end a place of its own on its node's side, and frames every group. It is mermaid 13's `layered`
engine, which is pele's, with rules of STM's own that the owner's picks chose.
[decisions/dread-on-pele.md](decisions/dread-on-pele.md) is its plan and record: its stages and where each comes from,
the rules and their switches, what was measured and what the owner decided.

Its code is `src/SplashTheMusical.Layout/DeathRattleDazzle`, in the namespace
`SplashTheMusical.Layout.DeathRattleDazzle`, and its types use the prefix `Dread`. `DreadLayoutEngine` in
`src/SplashTheMusical/Diagrams` runs it behind the seam a host's `ILayoutEngine` uses. Lowercase `dread` is only the name a diagram's config uses to pick it,
`GraphLayoutChoice.Dread` in the core.

Until 2026-12-26 the name picked a first engine, written from the research of ipjohnson/SplashTheMusical#824. The new
engine took the name that day, and the owner had the first one removed the same day: "remove the first dread engine and
then we'll do the release". Its folder, its seam classes, its tests, its transpile probe and its tasks are in the
repository's history before that change. On 2026-12-28 the new engine took the first one's folder, namespace and type
prefix, as ipjohnson/SplashTheMusical#1111 asked.

DeathRattleDazzle does not reproduce mermaid.js 11, dagre or ELK, and STM claims no parity for it. A diagram laid out
with it does not match mermaid.js and has no ledger entries. The pictures of the conformance harness lay out `elk` and
`elk.box` without an ELK engine with this engine, as a library user's `Mermaid` does. These are the SVGs of
`mise run stm-svg`, which L4, `corpus/l4`, the site's compare pages and `mise run screenshots` rasterize, and those of
the same-picture tasks. The owner decided this on 2026-12-22 in ipjohnson/SplashTheMusical#1041. L3 keeps the internal
`MermaidOptions.DagreForElk`, so L3 measures STM's dagre port and not this engine.

## What it draws

Nodes sit in ranks that follow the diagram's direction, `TB`, `BT`, `LR` or `RL`. Every segment of an edge is
horizontal or vertical. An edge leaves and enters a node at a place of its own on the node's side, and two lines side
by side keep the config's `dread.separation` apart, on a node's side, past a rank and in the gap between two ranks. The
edges on a side too short for that come closer together and nearer its corners, down to 10 px apart. They share a place
only when even that does not fit, which on a box of one line is five arrows into its short side. A node's edges meet its
side only where its outline lies on that side of its box, so the lines of a diamond or a circle meet it at its point.

Two entities of an ER diagram side by side stand 50 px apart, as the nodes of the other graph diagrams do.
`er.nodeSpacing` in the config sets it. mermaid's default of 140 is for its dagre layout, and `layout: dagre` keeps it.

Every group gets a frame, with its padding round its members and its title's height above them. A group is a level of
its own: its members are laid out first, and the level that holds it places it as one box. An edge that crosses a
frame has a place of its own on the frame's side.

The parts of a diagram, or of a group, that no edge joins are each laid out alone and then set against each other's
outlines, unless `dread.pack` is false.

An edge's label is an item of its rank, with room of its own. A drawing this engine laid out draws each label as
mermaid 13's label tag in every look, as the owner chose on 2026-12-26: "Every look". `FlowchartDrawing.LabelTags` marks
such a drawing, and [looks-and-svg-writers.md](looks-and-svg-writers.md) has the tag.

After the routes are final, a group's title that an edge runs through moves along its band to the nearest place inside
the frame's side padding where no edge runs through it. A title with no such place stays. This pass is
`FlowchartTitleClearing` in `src/SplashTheMusical/Diagrams/Flowchart`, which follows `clearTitles` of mermaid 13's
`layered` engine. It runs on the drawing of every host `ILayoutEngine`.

No stage reads a clock, so a graph gives the same drawing on any machine. The TypeScript, Dart and Java that
InauguralSwim writes from the folder give the same coordinates as .NET.

STM draws each route with straight runs and rounded corners, as the curve `rounded` does, because a smooth curve such as
the default `basis` pulls a level or upright run off its axis. An edge whose curve is `linear`, `step`, `stepBefore` or
`stepAfter` keeps it. The routes of a host's `ILayoutEngine` keep every curve.

## How to pick it

A diagram picks it in its front matter or a directive:

```yaml
---
config:
  layout: dread
---
flowchart LR
  a --> b --> c
```

`layout: dread` lays out flowchart, state, class, ER and requirement diagrams with DeathRattleDazzle, and the agentflow,
use case and mindmap diagrams that draw through the same `GraphDrawing.Draw`. No engine needs to be registered. A host
makes it the default of every diagram by putting `layout: dread` in `MermaidOptions.SiteConfig`, and stops a diagram
changing it with `LockedKeys`, as the site's [layout engines guide](../site/guide/layout-engines.md) shows for an engine
of the host's own.

`elk` is the default `layout` of these types. Without an `IElkLayoutEngine`, `elk` and `elk.box` are laid out with
DeathRattleDazzle too, and with no warning. The owner decided this on 2026-12-17: "I think dread is good enough to be
used when layout: elk if the user wants very close to elk they can use RRK". With an `IElkLayoutEngine`, such as
ReindeerRenderingKernel's, `elk` goes to that engine and `dread` still goes to DeathRattleDazzle.
[elk-layout.md](elk-layout.md#how-a-module-chooses-the-dagre-port-or-the-engine) has the whole table.

`GraphLayoutChoice.HostEngine` picks it, and `DreadLayoutEngine` maps the `LayoutGraph` to a `DreadDiagram` and writes
the result back. The nodes and edges go in the order of the internal `LayoutNode.Declared` and `LayoutEdge.Declared`,
which the stages read as their order. `FlowchartElk.HostGraph` sets the declared order to the place of each node and
edge in the diagram's lists, which is the order the author wrote them in, and not the graph's index, which lists a
group's members together. A graph a host builds has no declared order, and each node and edge takes its index. A host's
`ILayoutEngine` named `dread` comes first and replaces it.

The render's token reaches the engine through a `DreadCheck`, so a cancelled token or a passed `RenderDeadline` stops
the layout part way. The engine refuses no graph. A render keeps the engine's buffers, `DreadLayoutEngine.DreadBuffers`,
in its pooled scratch, so a `MermaidBufferPool` reuses them, and [render-performance.md](render-performance.md) has what
a render allocates.

### Settings

The config's `dread` block holds the settings of `dread` and `dread.levels`. It is STM's own: config.schema.yaml does
not have it, and mermaid.js drops it. A host's site config, the front matter and a directive set it,
`MermaidOptions.LockedKeys` keeps a diagram from changing it, and of what a diagram writes only the block's numbers are
kept. `DreadConfig` in `src/SplashTheMusical/Config` reads it, and `MermaidConfig.Dread` holds it.

```yaml
---
config:
  layout: dread.levels
  dread:
    compaction: 0.5
    joinTargets: true
    levels:
      margin: 16
      strip: 12
    collapse:
      depth: 2
      over: 40
---
```

| Key | What it sets | Without it |
|---|---|---|
| `dread.compaction` | How readily edges that leave one node share a line, from 0 to 1. A value outside is held to the nearer end | 0 |
| `dread.separation` | The room between two lines side by side. 0 keeps mermaid 13's spacings | 24 |
| `dread.inLine` | Whether the ends that share out one side of a node settle where the most of them are in line with their edges, where that costs a group no straight edge and no room. False leaves them at the mean of the places they ask for, as mermaid 13 does | true |
| `dread.trunk` | The number of edges that leave one node, with one line style and no label, from which they leave it as one line. 0 shares none. There `dread.compaction` lowers the number, or 6 without one, down to 2 at 1, and `dread.joinTargets` does the same for the edges that enter one node | 0 |
| `dread.narrow` | Whether a group takes a one-sided layout, each node in line with one neighbour, where that is a fifth smaller and costs it no straight edge. False keeps each node between its neighbours, as mermaid 13 does | true |
| `dread.pack` | Whether the parts of a diagram, or of a group, that no edge joins are each laid out alone and then set against each other's outlines. A small part then moves to the other side of the largest where it adds no width there. False lays them out as one graph, as mermaid 13's `layered` does | true |
| `dread.centre` | Whether a parent stands over the middle of its children, where that gives a group more straight edges, or as many in no more room. False leaves it over its middle child, as mermaid 13 does | true |
| `dread.levels.margin` | The room a group's box keeps clear around its frame in the level that holds it, in a layout by levels | 0 |
| `dread.levels.strip` | The room between a frame's border and its members, beyond the group's padding, in a layout by levels | 0 |
| `dread.joinTargets` | Whether two or more edges that enter one node, with one line style and no label, enter it as one line | false |
| `dread.collapse.depth` | The depth from which a flowchart's subgraphs are drawn collapsed, where a subgraph no subgraph holds is at depth 1 | 1 when `over` is set, and none without it |
| `dread.collapse.over` | The number of nodes a flowchart must have more than for `dread.collapse` to collapse anything | 0 |

### Joined targets

With `dread.joinTargets`, two or more edges that enter one node with one line style and no label enter it as one line.
`DreadLayoutEngine.Share` marks them, and the stages give the marked edges one place on the node's side and one track
before it. Every edge on such a line has the same target, so the line hides no edge's end. An edge with a label keeps
its own line. `dread.trunk` and `dread.compaction` do the same for the edges that leave one node.

### Collapsed groups

A flowchart draws a subgraph collapsed, as one node, where the source says `view: collapsed`, as mermaid.js reads it.
Three more things are STM's own, and `FlowchartCollapse` in `src/SplashTheMusical/Diagrams/Flowchart` decides between
them. They work with every layout. With `dread` a render with collapse in play is laid out by levels, as
[The levels layout](#the-levels-layout) says, so the order of a level stays whichever of its groups are collapsed.

- **The config's `dread.collapse` block** collapses the subgraphs from a depth on, in a diagram of more than a number of
  nodes. Without the block nothing is collapsed that the source does not collapse.
- **`view: expanded`** on a subgraph keeps it open under the block.
- **`RenderOptions.CollapsedGroups`** names the collapsed subgraphs for a host that lets a person collapse and expand
  them. It replaces the source's and the block's choice, so an empty collection draws every subgraph open.

`Mermaid.Groups` gives a host a diagram's subgraphs before it renders: each one's id, title, parent, depth and number
of nodes, and whether a render with the same options draws it collapsed. A diagram of another type has no such group.

## The levels layout

A layout by levels decides the order of each level on that level's members alone, so a group that opens, or is drawn
as one node, leaves the order of every level as it was. A level is the direct members of one group, or of the top of
the diagram. It is for a host that lets a person collapse and expand groups.

```yaml
---
config:
  layout: dread.levels
---
flowchart LR
  subgraph shop [Shop]
    orders --> db
  end
  gateway --> orders
  shop@{ view: collapsed }
```

`layout: dread.levels` always lays out by levels, with `DreadLayoutEngine.Levels`. `layout: dread`, and `elk` without an
ELK engine, lay out by levels when the render has collapse in play: a host gave `RenderOptions.CollapsedGroups`, even
an empty collection, or the source or the config draws a group collapsed. The owner decided on 2026-12-26 that the
layout chooses this itself: "It's unclear how a host or user would know to switch". `FlowchartElkHost.CallDread` makes
the choice.

- **Each level is laid out twice.** The first layout gives every member a box of no size and one line for each pair an
  edge joins, so it is the same in every state, and the sized layout keeps the nodes of each rank in that order with
  `DreadOptions.KeepOrder`.
- **A collapsed group is one node** of the level that holds it, and the edges into it end on its box.
- **Each edge keeps its own place on a frame.**
- **`dread.levels.margin` and `dread.levels.strip` add room** round a group's box and inside its frame. Both are 0
  unless set.

What it does not do:

- **Two items of different ranks may pass each other across the flow** when a group between them changes size. The
  order holds within a rank.
- **A drawing with every group closed can be wide.** Each edge with a label between two closed groups keeps its own
  label, so many such edges between two groups stand side by side.

## Where it comes from

The engine follows the `layered` layout of obsidianmd/pele 1.13.0, as `@mermaid-js/core` 13.0.0 carries it, both MIT.
`THIRD-PARTY-NOTICES.md` lists them, and each source file of the folder names the functions it follows. The owner set
the rule for it on 2026-12-25: "looking at pele planning our changes and then applying logic/values from mermaid when
there is questions on how we should implement". [decisions/dread-on-pele.md](decisions/dread-on-pele.md) says which
stage is kept from pele and which is STM's own.

## What it does not do

- **It claims no parity**, with mermaid.js 11, with mermaid 13 or with ELK.
- **Edges that leave one node do not share a line** unless `dread.trunk` or `dread.compaction` is set. The owner's
  picks of 2026-12-26 chose the drawing without the shared line, and the owner then chose "Off by default".
- **A cycle that only the boxes have keeps its box.** A group stays one box, and one edge is drawn back.
  [decisions/dread-on-pele.md](decisions/dread-on-pele.md#decisions) has what was measured.
- **`LayoutGraph.SameRank` is not read.**

## Tests and tasks

| What | Where | What it holds |
|---|---|---|
| The gate | `DreadGate` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle`, held by `DreadGateTests` | The faults a drawing must not have, as counts, on the graphs of `tests/SplashTheMusical.Tests/Fixtures/DeathRattleDazzle/graphs.txt`, the flowcharts of `corpus/flowchart` with STM's measured sizes. It reads only finished geometry. The gate and the file come from the research of ipjohnson/SplashTheMusical#824 |
| The reference | `tests/SplashTheMusical.Tests/Fixtures/DeathRattleDazzle/engine.txt` and `flat.txt`, which `mise run death-rattle-dazzle-fixture` writes | What the pinned `@mermaid-js/core` lays out for those graphs, with every call it makes to its flat layout. `DreadDiagramTests`, `DreadLayoutTests`, `DreadRanksTests`, `DreadOrderTests`, `DreadPlacesTests` and `DreadEndsTests` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle` hold the kept stages to it, with every rule of STM's own off |
| The seam | `DreadLayoutTests`, `ElkLayoutEngineTests` and `GraphLayoutChoiceTests` in `tests/SplashTheMusical.Tests/Diagrams`, and `DreadDrawingTests` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle` | `layout: dread` reaches the engine in each type, `elk` without an `IElkLayoutEngine` is drawn by it, a host's engine named `dread` comes first, a cancelled token stops the layout, and each rule of STM's own draws what its switch says |
| The collapse | `DreadCollapseTests` in `tests/SplashTheMusical.Tests/Diagrams` | The source collapses a subgraph, a host's groups replace the source's, the block collapses from a depth and only over a number of nodes, `view: expanded` keeps a subgraph open, and `Mermaid.Groups` gives each subgraph and whether a render collapses it |
| The joins | `DreadJoinsTests` in `tests/SplashTheMusical.Tests/Diagrams` | With `dread.joinTargets` the plain edges into one node share their last line in the four directions, an edge with a label keeps its own, and every route stays square |
| The settings | `DreadConfigTests` in `tests/SplashTheMusical.Tests/Diagrams` | The front matter and the site config set the `dread` block, a locked key keeps the site's, a value of another type reads as null, compaction lets edges that leave one node share a line, and the margin and the strip of the levels layout widen the drawing |
| The levels | `DreadLevelsTests` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle` | With `layout: dread.levels`, every route is square and ends on its nodes in the four directions, nothing overlaps, every member is inside its frame, a collapsed subgraph leaves the order of its level as it was, and a render with collapse in play is laid out by levels without naming the layout |
| The buffers | `DreadArenaTests` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle` and `MermaidBufferPoolTests` | A layout takes again what the last one was handed, and a render keeps the engine's buffers in the pool |
| The transpile | `mise run swim-death-rattle-dazzle`, which runs `tools/swim/run.sh`, and the CI job of the same name | InauguralSwim writes the folder in TypeScript, Dart and Java, and each target runs the probe of `tests/SplashTheMusical.Tests/Transpile/DeathRattleDazzle` and must print the lines of `dread-probe.txt`, which `DreadProbeTests` holds to .NET. `tools/swim/death-rattle-dazzle.swim.json` names the units |

`DreadDrawingTests` writes the drawings of the corpus cases `STM_DREAD_CASES` names to the folder `STM_DREAD_SVG_DIR`
names, for a person to look at.

## The research

ipjohnson/SplashTheMusical#824 records the research the first engine came from: the survey of real flowcharts, the
measures of a drawing, what was tried and dropped, and the owner's picks. The gate and its graphs are from it.
[decisions/dread-on-pele.md](decisions/dread-on-pele.md) records why the engine was rebuilt on pele's pipeline and the
owner's picks that chose each rule.
