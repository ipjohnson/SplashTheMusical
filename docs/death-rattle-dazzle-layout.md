# The DeathRattleDazzle layout

## Which engine the name picks

Since 2026-12-26 `layout: dread`, `layout: dread.levels` and `elk` without an ELK engine are drawn by the engine of
`src/SplashTheMusical.Layout/Pele`, which `PeleLayoutEngine` in `src/SplashTheMusical/Diagrams` runs. It is mermaid 13's
`layered` engine, which is pele's, with rules of STM's own that the owner's picks chose.
[decisions/dread-on-pele.md](decisions/dread-on-pele.md) describes it: its stages and where each comes from, the rules
and their switches, what was measured and what the owner decided. [Settings](#settings) below lists its keys.

The rest of this document, from here to [Settings](#settings) and from [The levels layout](#the-levels-layout) on,
describes the engine those names picked before that day: the first DeathRattleDazzle, from the research of
ipjohnson/SplashTheMusical#824. It is still in `src/SplashTheMusical.Layout/DeathRattleDazzle` with its tests, its
fixture and its transpile probe, and no layout name picks it. `DreadLayoutEngine` runs it, and it is internal, so only a
test can give it to a render, as a host's engine of the name `dread`. Whether it stays in the packages is the owner's to
decide.

## The first engine

DeathRattleDazzle is STM's own layout engine for graph diagrams. It draws every edge as an orthogonal trace, with a port
of its own on each node it joins, and frames every group. Its code is `src/SplashTheMusical.Layout/DeathRattleDazzle`,
in the namespace `SplashTheMusical.Layout.DeathRattleDazzle`, and its entry point is `DreadLayout.Run`. Its types use
the prefix `Dread`, such as `DreadInput`, `DreadResult`, `DreadOptions` and `DreadScratch`. Lowercase `dread` is only
the name a diagram's config uses to pick it, `GraphLayoutChoice.Dread` in the core.

DeathRattleDazzle does not reproduce mermaid.js, dagre or ELK, and STM claims no parity for it. A diagram laid out with
it does not match mermaid.js and has no ledger entries. The pictures of the conformance harness lay out `elk` and
`elk.box` without an ELK engine with this engine, as a library user's `Mermaid` does. These are the SVGs of
`mise run stm-svg`, which L4, `corpus/l4`, the site's compare pages and `mise run screenshots` rasterize, and those of
the same-picture tasks. The owner decided this on 2026-12-22 in ipjohnson/SplashTheMusical#1041. L3 keeps the internal
`MermaidOptions.DagreForElk`, so L3 measures STM's dagre port and not this engine.

The engine is the research of ipjohnson/SplashTheMusical#824 written as production code. That issue holds the research,
the survey of real flowcharts that shaped the engine, the measures a drawing is judged by, and the owner's picks between
drawings.

## What it draws

Nodes sit in ranks that follow the diagram's direction, `TB`, `BT`, `LR` or `RL`. Every segment of a trace is horizontal
or vertical. An edge leaves and enters a node at a port of its own on the node's side, and the ports of a side follow
the order of what they lead to. In the layered path a node grows across its rank to hold its ports. Where a trace has to
move across between two ranks, it takes a track of the channel between them that no overlapping jog shares.

Every group gets a frame, at every depth, with its padding and its title. A group that holds no node gets a frame of its
title's size, or one that holds the frames of its groups. A trace keeps out of the frame of a group that holds neither
of its ends wherever an order of the ranks allows it. A frame keeps half the rank gap from a track, as a node does, so
the frames of two ranks lie at least a rank gap apart.

After the routes are final, a group's title that a trace runs through moves along its band to the nearest place inside
the frame's side padding where no trace runs through it. A title with no such place stays. This pass is
`FlowchartTitleClearing` in `src/SplashTheMusical/Diagrams/Flowchart`, which follows `clearTitles` of mermaid 13's
`layered` engine. It runs on the drawing of every host `ILayoutEngine`, so it is not part of `DreadLayout.Run`.

An edge's centre label sits on its trace just before its target. A label at an edge's head or tail sits beside the
trace's last or first segment. Each label keeps clear of the marker STM draws at its end of the trace. A self loop is
drawn beside its node, an edge between two nodes of one rank runs across inside the rank gap, and an edge that ends on a
group ends on the border of the group's frame.

The work of each search stage is counted in steps and never in time, so a graph gives the same drawing on any machine.
The TypeScript, Dart and Java that InauguralSwim writes from the folder give the same coordinates as.NET. STM draws
each route with the edge's own curve, as it draws a host engine's routes.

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

`GraphLayoutChoice.HostEngine` picks it, and `DreadLayoutEngine` in `src/SplashTheMusical/Diagrams` runs it behind the
seam a host's `ILayoutEngine` uses. It maps the `LayoutGraph` to a `DreadInput`, with each node's and each edge's
declared order from the internal `LayoutNode.Declared` and `LayoutEdge.Declared` and each edge's line style from
`LayoutEdge.Line`, and writes the `DreadResult` back. `FlowchartElk.HostGraph` sets the declared order to the place of
each node and edge in the diagram's lists, which is the order the author wrote them in, and not the graph's index, which
lists a group's members together. A graph a host builds has no declared order, and each node and edge takes its index. A host's `ILayoutEngine`
named `dread` comes first and replaces it. The render's token reaches the engine through a `DreadCheck`, so a cancelled
token or a passed `RenderDeadline` stops the layout part way. A graph whose layered path would make more items than
`DreadOptions.MostItems` throws `DreadTooLargeException` before it allocates them, and the diagram is laid out with the
dagre port with a warning that names the bound. A render keeps the engine's buffers in its pooled scratch, so a
`MermaidBufferPool` reuses them.

The engine has a compaction factor, `DreadInput.Compaction`, from 0 to 1, which lets edges that leave one node with one
line style share a line over the ranks they both pass. It is 0 unless the config's `dread` block sets it.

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
| `dread.levels.margin` | The room a group's box keeps clear around its frame in the level that holds it | 16 |
| `dread.levels.strip` | The room between a frame's border and the stubs on that side, beyond the group's padding | 12 |
| `dread.joinTargets` | Whether the edges that enter one node come together on one line | false |
| `dread.collapse.depth` | The depth from which a flowchart's subgraphs are drawn collapsed, where a subgraph no subgraph holds is at depth 1 | 1 when `over` is set, and none without it |
| `dread.collapse.over` | The number of nodes a flowchart must have more than for `dread.collapse` to collapse anything | 0 |

### Joined targets

With `dread.joinTargets`, `DreadJoins` in `src/SplashTheMusical/Diagrams` runs after the engine and `DreadRefinement`.
The edges that enter one node from one side, with one line style and no label, come together on one line before the
node and enter it at one port. Every edge on such a line has the same target, so the line hides no edge's end. Each
edge keeps its route up to its last turn. The shared line takes the place of the turn nearest the node, or a place
between it and the node, where no part of the new routes lies on another edge's line, and edges with no such place
stay as they are. The pass is our own.

- **It frees no room.** The ports and tracks the edges had stay empty, so the drawing keeps its size.
- **An edge with a label keeps its own line.**
- **`dread.levels` does not run it.**

### Collapsed groups

A flowchart draws a subgraph collapsed, as one node, where the source says `view: collapsed`, as mermaid.js reads it.
Three more things are STM's own, and `FlowchartCollapse` in `src/SplashTheMusical/Diagrams/Flowchart` decides between
them. They work with every layout, and `dread.levels` keeps the order of a level whichever of its groups are collapsed.

- **The config's `dread.collapse` block** collapses the subgraphs from a depth on, in a diagram of more than a number of
  nodes. Without the block nothing is collapsed that the source does not collapse.
- **`view: expanded`** on a subgraph keeps it open under the block.
- **`RenderOptions.CollapsedGroups`** names the collapsed subgraphs for a host that lets a person collapse and expand
  them. It replaces the source's and the block's choice, so an empty collection draws every subgraph open.

`Mermaid.Groups` gives a host a diagram's subgraphs before it renders: each one's id, title, parent, depth and number
of nodes, and whether a render with the same options draws it collapsed. A diagram of another type has no such group.

## The levels layout

`layout: dread.levels` lays a diagram out one level of its groups at a time, for a host that lets a person collapse and
expand groups. A level is the direct members of one group, or of the top of the diagram. `DreadLevelsEngine` in
`src/SplashTheMusical/Diagrams` runs `DreadLayout.Run` on each level as a graph with no group, the levels inside a level
first, and joins the results. ipjohnson/SplashTheMusical#991 has what it is for and what it leaves out.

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

What it draws differs from `dread` in four ways:

- **A group is one box in the level that holds it.** Two groups never share a rank, so a group can grow where it is.
- **The edges between two items of a level, where one is a group, are one line.** The line meets the group's frame at a
  stub, a node of no depth pinned to the first or last rank of the level inside, and the legs to the group's members
  come together there a pitch apart. A node that stands for a collapsed group counts as a group here.
- **The level that holds a group orders the stubs on each side of its frame**, by where its lines meet the group's box.
- **A level's order does not depend on what is open.** Each level is laid out twice. The first layout gives every group
  one size and no edge a label, so it is the same in every state, and the second is held to its order. The order given
  to the engine is the declared order, and a collapsed flowchart subgraph has the place of the first node it hides.

It asks three things of the layered path, which `DreadHolds` carries: `NodePin`, `NodePortsGiven` with `EdgeSourcePort`
and `EdgeTargetPort`, and `NodePlace` with `PlaceWeight`. A layout with holds takes the layered path. The holds are an
object of their own that `DreadLayout.Run` is given, so a layout without them allocates nothing for them. All of it is
our own.

What it does not do, each checked against the code:

- **Two groups that are both open are joined by one line.** The edges between them cannot be told apart between the
  frames.
- **A label has no room on a line that carries more than one edge.** The labels of the line's edges stand along it.
- **Groups that no edge joins stand in one rank.** Nothing packs them.
- **Drawings are wide.** A group's box keeps 16 clear around its frame, and a side with stubs 12 more inside it, unless
  `dread.levels.margin` and `dread.levels.strip` set them.
- **A group's own direction is honoured only when no edge crosses its frame.**
- **An edge between a node and a group that holds it is a straight line between their centres.**
- **`DreadRefinement` does not run**, and the bytes a render allocates are not held to a budget.

## How it works and where each part comes from

`DreadLayout.Run` asks `DreadForest.Classify` what the graph is. A graph whose every component is a rooted tree, with no
group and nothing else the tree path does not keep, goes to the tree path, `DreadTree`. Every other graph goes to the
layered path, `DreadLayered`. Each source file starts with what it does, why, and which work each part comes from, or
that it is our own. "Our own" means the research of #824 or the production work after it.

### The tree path

A tree has no crossing by construction, so the tree path needs no search.

| Part | File | What it does | Source |
|---|---|---|---|
| Forest test | `DreadForest` | Finds whether every component is a rooted tree, with its edges all running outward or all inward, and gives each node its parent and children | Our own. The components are found with a disjoint-set forest, which is textbook |
| Placement | `DreadTree` | Places each subtree by its contour, the leftmost and rightmost extent of each level, and pushes siblings apart until no level overlaps | [Reingold and Tilford][rt], who place binary trees of points this way and sketch the extension to any degree. Contours of nodes of varied size are our own |
| Sibling and parent rules | `DreadTree` | Keeps children in declared order, but an only child with children of its own moves to the middle of its siblings, and its parent sits in line with it | The owner's picks in #824. Reingold and Tilford centre a parent over its children instead |
| Ports, tracks and labels | `DreadTree` | Gives each edge a port of its own on its parent's side and routes it as an orthogonal trace, with its label before the child | Our own, from the owner's pick of a port per edge |

### The layered path

The layered path draws every other graph: cycles, edges past a tree, groups, self loops, edges that end on a group and
nodes that must share a rank. `DreadLayered` runs its stages in this order.

| Stage | File | What it does | Source |
|---|---|---|---|
| Bands | `DreadBands` | Makes a band for every group that holds a node, inside the band of its parent, and sizes the frame of each group that holds none | A frame around each group's nodes on one layering of the whole graph is the aim of [Sander][sander], as its abstract says. The bands, and their border items, are our own and not taken from that report |
| Cycles | `DreadCycles` | Takes the edges in declared order and turns each one whose head already reaches its tail, so each cycle is broken at the edge the author wrote last, such as a feedback edge | Our own. Section 2.1 of [Gansner, Koutsofios, North and Vo][gknv] turns the back edges of a depth-first search instead, as the research code did. The search for a path stays inside the edge's strong component, which the walk of [Tarjan][tarjan] finds |
| Ranks | `DreadRanks` | Gives each node the least rank its incoming edges allow, then moves each source next to its nearest target and the end points of an outermost group to its last rank | The initial ranking `init_rank` of section 2.3 of [Gansner et al.][gknv], with an edge's least length as their δ. The two moves are our own |
| Items | `DreadItems`, `DreadEnds` | Makes an item for each node, a dummy item in every rank an edge passes, a border item at each side of a band in every rank, and a work graph for edges that end on a group | The dummies are the virtual nodes of section 3 of [Gansner et al.][gknv]. Border items, compaction and the work graph are our own |
| Group order | `DreadGroupOrder`, `DreadSides`, `DreadClauses` | Orders the groups before the items, and puts each item on the side of each band where the fewest segments pass a frame that holds neither of their ends | Our own. A minimum cut gives a band's sides at least cost, as a maximum flow gives the best binary image in [Greig, Porteous and Seheult][gps], and the cut uses the shortest augmenting paths of [Edmonds and Karp][ek]. Whether every frame can be kept clear is 2-satisfiability, solved with the limited backtracking of [Even, Itai and Shamir][eis] |
| Order | `DreadBlocks`, `DreadOrder`, `DreadCost` | Walks each block to every place of its rank one swap at a time and keeps the place of least cost, until no move helps or the steps run out | The search is our own, possible because real diagrams are small. Crossings between neighbouring ranks are what the layered method of [Sugiyama, Tagawa and Toda][stt] lowers. A long channel's crossings are counted as inversions, as [Barth, Jünger and Mutzel][bjm] show |
| Sweeps | `DreadSweeps` | Starts a crowded graph from barycentre sweeps down and up the ranks | The barycentric method of [Sugiyama, Tagawa and Toda][stt], as section 3 of [Gansner et al.][gknv] credits it |
| Swap rule | `DreadSwapRule` | Trades two edges that share an end and cross further on, up to the crossing | Our own |
| Same rank | `DreadSameRank` | Puts the two nodes of each pair that must share a rank in their order | Our own |
| Ports | `DreadPorts` | Gives each edge a port of its own on its node's side, in the order of what it leads to, and widens the node to hold them | Our own, from the owner's pick |
| Cross coordinates | `DreadCross` | Stacks each rank, aligns each band's borders across its ranks, moving each later item of a rank only as far as its gap needs, and slides each item toward the median of what it joins | The heuristic `medianpos` of section 4.1 of [Gansner et al.][gknv]. The band alignment and the order of the slides are our own |
| Tracks | `DreadTracks` | Gives each jog between two ranks a track no overlapping jog shares, in an order that keeps traces from crossing in the channel | The channel assignment of [Hashimoto and Stevens][hs], which later work calls the left-edge algorithm. The order of the jogs is our own |
| Routes | `DreadRoutes`, `DreadLoops` | Turns the coordinates to the page and writes each route, label and frame, and draws self loops, edges inside a rank and loops on a frame | Our own |
| Slide rules | `DreadSlides` | Slides one inner segment of a finished trace sideways when that shortens it or takes out a bend, and keeps the slide only when it stays clear and crosses no more traces | Our own |

### After the engine

`DreadLayoutEngine` writes the engine's result into the `LayoutGraph`, and then `DreadRefinement` in
`src/SplashTheMusical/Diagrams` finishes the routes on a graph of 2 to 256 edges where at least one edge has a centre
label and no other. It lines up the labels that end in one rank where their runs are clear. On a graph with no group it
also slides an inner run of a trace off another edge's label. On a graph of up to 8 nodes and 10 edges with no group, it
spreads two labelled edges that run opposite ways between the same two nodes, and the branches of a fork, onto lanes of
their own. The engine keeps room for those lanes when `DreadOptions.ReservePairSpace` is set, which `DreadLayoutEngine`
sets for such a graph. Each move is kept only when it leaves every label, node and other line clear. This pass is our
own. It lives in the core and not in the engine's folder, so InauguralSwim does not transpile it, and `DreadLayout.Run`
alone gives the engine's drawing without it.

`DreadSort` sorts as.NET's introsort does, which is [Musser][musser]'s algorithm. `DreadCheck`, `DreadOptions`,
`DreadScratch`, `DreadInput` and `DreadResult` are our own design.

### References

Each work was checked against the publication: its publisher's record, and its text where it could be reached.

- [Reingold and Tilford, Tidier drawings of trees, IEEE Transactions on Software Engineering 7(2), 1981][rt]
- [Sugiyama, Tagawa and Toda, Methods for visual understanding of hierarchical system structures, IEEE Transactions on
  Systems, Man, and Cybernetics 11(2), 1981][stt]
- [Tarjan, Depth-first search and linear graph algorithms, SIAM Journal on Computing 1(2), 1972][tarjan]
- [Gansner, Koutsofios, North and Vo, A technique for drawing directed graphs, IEEE Transactions on Software Engineering
  19(3), 1993][gknv]
- [Sander, Layout of compound directed graphs, Technical Report A/03/96, Universität des Saarlandes, 1996][sander]
- [Barth, Jünger and Mutzel, Simple and efficient bilayer cross counting, Graph Drawing 2002, LNCS 2528][bjm]
- [Hashimoto and Stevens, Wire routing by optimizing channel assignment within large apertures, 8th Design Automation
  Workshop, 1971][hs]
- [Even, Itai and Shamir, On the complexity of timetable and multicommodity flow problems, SIAM Journal on Computing
  5(4), 1976][eis]
- [Greig, Porteous and Seheult, Exact maximum a posteriori estimation for binary images, Journal of the Royal
  Statistical Society Series B 51(2), 1989][gps]
- [Edmonds and Karp, Theoretical improvements in algorithmic efficiency for network flow problems, Journal of the ACM
  19(2), 1972][ek]
- [Musser, Introspective sorting and selection algorithms, Software: Practice and Experience 27(8), 1997][musser]

[rt]: https://doi.org/10.1109/TSE.1981.234519
[stt]: https://doi.org/10.1109/TSMC.1981.4308636
[tarjan]: https://doi.org/10.1137/0201010
[gknv]: https://doi.org/10.1109/32.221135
[sander]: https://publikationen.sulb.uni-saarland.de/handle/20.500.11880/25862
[bjm]: https://doi.org/10.1007/3-540-36151-0_13
[hs]: https://doi.org/10.1145/800158.805069
[eis]: https://doi.org/10.1137/0205048
[gps]: https://doi.org/10.1111/j.2517-6161.1989.tb01764.x
[ek]: https://doi.org/10.1145/321694.321699
[musser]: https://doi.org/10.1002/%28SICI%291097-024X%28199708%2927:8%3C983::AID-SPE117%3E3.0.CO;2-%23

## Independent work

DeathRattleDazzle is independent work. Every part was written from a published paper or from first principles. No
session that wrote it read or ported the source of another layout engine. Until 2026-12-23 none compared the drawings
of another engine with its own either. The owner allowed one comparison in the research: the time the dagre port and
the `sugiyama` package take, and nothing they draw. Its sources are the works cited in the headers, which were checked
against the publications themselves.

On 2026-12-23 the owner decided that a session that tunes the engine may look at what mermaid.js 13 draws, as a
reference for quality, and may not read its source: "Drawings yes, source no". A change to the engine keeps the rule on
source. A part that takes an idea from such a drawing says so in its header, with the case it was seen in.

`DreadSort` is the one part of the folder taken from code outside STM. It ports the introsort of `ArraySortHelper<T>`
from dotnet/runtime under the MIT license, as `THIRD-PARTY-NOTICES.md` lists, because the research code sorts with
.NET's unstable sort and only.NET's own steps give its order where keys are equal.

## What it does not do

Each item below was checked against the code. The headers of the files it names say the same.

- **A node is its box.** `DreadInput` holds each node's outline, but no stage routes to it. A diamond, a cylinder or a
  circle is routed to as its box, and STM clips the end of the trace at the node's outline when it draws it.
- **Few edges come out straight.** `DreadCross` lines an item up with the median of what it joins only as far as its
  neighbours leave room, so most edges of the layered path have a bend.
- **Ranks are the longest path from a source.** `DreadRanks` does not minimise the length of the edges, and a long edge
  gets a dummy item in every rank it passes. Dense diagrams make many items, take longer, and are drawn with many
  crossings. A graph over `DreadOptions.MostItems` items is refused and laid out with the dagre port.
- **A group's end points share its last rank.** `DreadRanks` moves the nodes of an outermost group that no edge leaves
  to the group's last rank, which can make edges long.
- **Labels in a top-to-bottom graph have little room.** A centre label sits on its trace just before its target. That
  fits a left-to-right graph, but a wide label in a top-to-bottom graph can touch another trace or label.
  `DreadRefinement` moves some labels clear on small graphs, but keeps no room for them. The labels of a self loop are
  given room. The labels of an edge inside a rank, of a loop on a frame and of a route cut at a frame are not.
- **Two traces can share a line**, more often with compaction on.
- **A group's own direction is not honoured.** Every group is laid out in the graph's direction.
- **Some frames cannot be kept clear.** When no order of the ranks keeps every trace out of the frames of groups that
  hold neither of its ends, such as three groups on the same ranks with an edge between each pair, `DreadSides` keeps
  the passes few.
- **The two paths are separate.** A graph is drawn by the tree path or by the layered path, so an edit that adds a cycle
  or a group to a tree changes the whole picture.
- **A merged line keeps its detours.** At a compaction over 0, `DreadSlides` leaves a trace that shares a line alone.

## Tests and tasks

| What | Where | What it holds |
|---|---|---|
| The gate | `DreadGate` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle`, held by `DreadGateTests` | The faults a drawing must not have, as counts: two nodes that overlap, a trace through a node or a label, two traces on one line, a slanted segment, an end off its node's border, and the frame and marker rules. It reads only finished geometry. `DreadTreeTests`, `DreadLayeredTests`, `DreadFramesTests`, `DreadSlidesTests`, `DreadMarkerTests` and `DreadWholeTests` hold hand-made and random graphs to it. `DreadFrameOracle` tells the graphs whose frames no order can keep clear |
| The fixture | `tests/SplashTheMusical.Tests/Fixtures/DeathRattleDazzle`, held by `DreadFixtureTests` | `graphs.txt` holds the flowcharts of `corpus/flowchart` with STM's measured sizes, and `coordinates.txt` a hash of every coordinate `DreadLayout.Run` gives each at compaction 0, 0.5 and 1. When it was written, every hash was the research code's. A change that moves a drawing rewrites it with `mise run death-rattle-dazzle-fixture` and says why |
| The seam | `DreadLayoutTests` and `ElkLayoutEngineTests` in `tests/SplashTheMusical.Tests/Diagrams` | `layout: dread` reaches the engine in each type, `elk` without an `IElkLayoutEngine` draws the same bytes as `dread`, a host's engine named `dread` comes first, a cancelled token stops the layout, and a graph over the bound goes to dagre with its warning |
| The refinement | `DreadRefinementTests` in `tests/SplashTheMusical.Tests/Diagrams` | `DreadRefinement` lines labels up only when the whole row is clear, slides a run only into a free lane, keeps a head label with its marker, spreads pairs only on small graphs without frames, and puts both routes and labels back when a lane is blocked |
| The collapse | `DreadCollapseTests` in `tests/SplashTheMusical.Tests/Diagrams` | The source collapses a subgraph, a host's groups replace the source's, the block collapses from a depth and only over a number of nodes, `view: expanded` keeps a subgraph open, and `Mermaid.Groups` gives each subgraph and whether a render collapses it |
| The joins | `DreadJoinsTests` in `tests/SplashTheMusical.Tests/Diagrams` | With `dread.joinTargets` the plain edges into one node share their last line in the four directions, an edge with a label keeps its own, every route stays square and keeps its start, and no node moves |
| The settings | `DreadConfigTests` in `tests/SplashTheMusical.Tests/Diagrams` | The front matter and the site config set the `dread` block, a locked key keeps the site's, a value of another type reads as null, compaction lets edges that leave one node share a line, and the margin and the strip of the levels layout widen the drawing |
| The levels | `DreadPinsTests` in `tests/SplashTheMusical.Tests/Layout/DeathRattleDazzle` and `DreadLevelsTests` in `tests/SplashTheMusical.Tests/Diagrams` | A pinned node has its rank to itself, legs meet it a pitch apart, a given port is where the route meets its node and a held place orders a rank. With `layout: dread.levels`, every route is square and ends on its nodes in the four directions, nothing overlaps, every member is inside its frame, and a collapsed subgraph leaves the order of its level as it was |
| The transpile | `mise run swim-death-rattle-dazzle`, which runs `tools/swim/run.sh`, and the CI job of the same name | InauguralSwim writes the folder in TypeScript, Dart and Java, and each target runs the probe of `tests/SplashTheMusical.Tests/Transpile/DeathRattleDazzle` and must print the lines of `dread` in `layout-probe.txt`, which `LayoutProbeTests` holds to.NET. `tools/swim/death-rattle-dazzle.swim.json` names the units |

| The scores | `mise run death-rattle-dazzle-scores`, which runs `DreadMeasureTests` in `tests/SplashTheMusical.Conformance/DeathRattleDazzle` through `tools/death-rattle-dazzle/measure.sh` | The gate and the scores of the research code's `Scorer.cs`, which `DreadScore` measures and `DreadScoreTests` holds on drawings made by hand, of what STM draws with `layout: dread` on the corpus's cases of the five types and on the research data set when it is readable. It writes them by size class to `.artifacts/death-rattle-dazzle/scores.md` for a labelled commit, build or this checkout, and `--difference` writes the difference of two labelled runs. `--engine` scores the engine's result before `DreadRefinement` |
| The sheet | `mise run death-rattle-dazzle-sheet` | Draws the cases of `tests/SplashTheMusical.Conformance/Fixtures/death-rattle-dazzle-sheet-cases.txt`, or the cases named, to an HTML page and a PNG per case in `.artifacts/death-rattle-dazzle/sheets/<label>`. `--pair` puts two labels side by side at one scale, with each drawing's crossings and bends as drawn, its line drawn and its gate. A change to the layout shows the fixture's cases before and after it |

A commit is measured with this checkout's gate and scores: `measure.sh` builds the commit's core from `git archive` under
`.artifacts/death-rattle-dazzle/builds` and runs this checkout's tool with that core's two assemblies. The data set is
read from `~/layout-research-seed/data`, or from the folder `STM_DREAD_DATA` names, with at most three diagrams of one
repository. `STM_DREAD_DATA=none` leaves it out, and `STM_DREAD_DATA_LIMIT` takes only its first diagrams, the same ones
on every build. The whole data set takes long, because each large graph is laid out three times: by the engine alone,
as STM draws it, and without a leaf.

`DreadTimes` writes a table of each stage's time to `.artifacts/dread/times.md` when `STM_DREAD_TIMES` is set, and
`DreadFramesTests` writes its pictures to `.artifacts/death-rattle-dazzle` when `STM_DREAD_PICTURES=1`.

## The research

ipjohnson/SplashTheMusical#824 records the research the engine comes from: the survey of real flowcharts, the measures
of a drawing, the variants of the tree path that were compared, what was tried and dropped, the owner's picks and the
decisions still open, such as the default compaction. The data set the survey used is not in the repository, so its
numbers are in the issue and not here.
