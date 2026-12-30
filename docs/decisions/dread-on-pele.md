# Plan: DeathRattleDazzle on pele's pipeline

Status: built and swapped in, and the first engine is removed, as [The swap](#the-swap) records. The plan was written on 2026-12-25 in the chat "Mermaid 13 layout algorithm for a new
engine" and built in that chat, and on 2026-12-26 `layout: dread`, `layout: dread.levels` and `elk` without an ELK
engine went to the new engine. [Progress](#progress) says what is built, and it
names the layout `dread.next`, as the engine answered to until the swap. The owner set its direction that day: "My plan is to make the changes to move to pele + combined and call it
dread", built in that chat and swapped in "when we're happy". The owner also set two rules for it:

- **No direct port.** "looking at pele planning our changes and then applying logic/values from mermaid when there is
  questions on how we should implement".
- **Today's features are table stakes.** `dread.levels` with its holds, `dread.compaction`, `dread.joinTargets` and the
  transpile to TypeScript, Dart and Java are part of the algorithm from the start: "why aren't we incorporating what we
  learning for these things into the algo to begin with?"

"pele" is `pele@1.13.0` of obsidianmd/pele, MIT, © 2026 kepano. mermaid 13's `layered` engine in `@mermaid-js/core`
13.0.0, MIT, is pele's layout with changes its file headers list. "combined" is the spike of 2026-12-23 that the picks
call `combo`: one lane separation, ports chosen after placement, shapes met at their point and centred ranks.

## Why

The owner judged 141 pairs on 2026-12-23. mermaid 13 was in 97 of them.

| Split | mermaid 13 won | An STM drawing won | No difference |
|---|---:|---:|---:|
| All pairs with mermaid 13 | 68 | 17 | 12 |
| 10 edges or fewer | 44 | 6 | 8 |
| 11 to 25 edges | 19 | 6 | 3 |
| Over 25 edges | 5 | 5 | 1 |
| State diagrams | 15 | 0 | 1 |
| Against today's `dread` | 42 | 7 | 7 |
| Against `combo` | 26 | 10 | 5 |

The edge counts are rough, counted from each diagram's source text.

mermaid 13 wins because pele ranks its aims and its stages follow them: lines that can be told apart, few crossings, a
straight edge where one fits, ends at the middle of a side, balance, and compactness last. pele picks where an edge
meets its node after the nodes are placed. Today's `DreadPorts` runs before `DreadCross`, which the spikes named as the
cause of its needless bends.

mermaid 13 loses on large graphs, on trees and on width. On 7 graphs `combo` beat it where today's `dread` did not.

## What was traced

Each cause below was traced on 2026-12-25 by running the pinned `@mermaid-js/core` 13.0.0 with parts of a graph taken
out, and by reading pele's `layered.ts` and `compound.ts` in full.

### Long edges round the outside

The case is `flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-3`, which the owner picked both STM
drawings over, one "clearly". Three causes add up.

| Cause | What the engine does | Measured on the case |
|---|---|---|
| A cycle that only the boxes have | A group is one box in one rank. `ACA` holds `FE`, `BE` and `FN`, and `BE --> STORE --> EG --> FN` has no cycle among the nodes, but `ACA --> STORE --> EG --> ACA` is one among the boxes. `orient` turns `EG --> FN`, and it is drawn as a loop | The edge is 1,908 px long against 1,143 px between its ends, with 16 bends. Without it the drawing's line falls from 23,868 to 21,773 px |
| A hub in the first rank | `MI` has seven edges out and one of them, to `ACR`, holds it before `FE`. Each of the other six passes every rank on its way and takes a place in each. `reduceCrossings` counts only crossings, so a long edge ends on the outside of each rank it passes | Without `MI`'s edges the line falls from 23,868 to 11,882 px |
| A rank for labels | When any edge has a label, every edge gets a middle rank. The flat layout of these 14 nodes has 15 ranks and 120 items, of which 106 are bends and labels | Without labels the drawing is 1,532 px wide against 1,988, and its line 15,721 px |

Of the corpus's 221 flowcharts with groups, 10 have a cycle that only the boxes have and 22 more have a cycle among both.
19 of its 1,205 flowcharts have a node with six or more edges out, and 418 of the 989 with an edge have a label.

`flowchart/ms-azure-samples-durable-task-extension-for-agent-framework-1` shows a fourth cause in its picture, which was
not run: a group laid out in its own direction is tall across its parent's flow, and every edge that passes its rank
goes round the whole box.

### A parent off centre

`position` is Brandes and Köpf's method: four layouts, each aligning a node with its median neighbour, and the mean of
the two middle results. So a parent stands over its middle child and not over the middle of its children. A root with
three children, whose subtrees have four leaves, three leaves and none, was placed at 1,043, over the middle child at
1,040.5. The middle of its children's span is 796.8. This is `class/ms-dotnet-arcade-1`. The lean of
`er/mermaider-db-erd-20-content` was not traced, and the same rule is its likely cause.

### Jogs where a child could go straight

`sideEnds` keeps the ends of a side around its middle, 16 px apart. When a side is short of room it squeezes them in
three steps: ends that leave side by side go to half the pitch, then neighbours that run the same way share one place,
and the pitch may fall to 8 px. `settle` then slides ends only as far as that spacing allows. This is the squeezing the
owner objected to on 2026-12-23: "we take width separation and compact it when they get close".

### The order stage

`reduceCrossings` runs up to 24 barycentre sweeps and stops after 4 that find nothing. A graph of at most 600 items is
swept twice, down first and up first, then improved by swaps of neighbours, and its mirror image is tried. Among orders
with equally few crossings it keeps the one nearest declared order. A node's `pin` sends it to an end of its rank, a
port rank with `hint`s is not reordered, and `key` gives a rank its first order. Nothing in it needs to change for the
aims above.

### What mermaid 13 changed in pele's flat layout

mermaid 13's `layered.ts` differs from pele 1.13.0's in five ways that change a drawing. With the five switched off,
mermaid 13's code gave pele's own result on all 3,729 of the recorded calls that could be compared. Each was measured
on the corpus's 989 flowcharts with an edge, with right-angle routes, by switching it off alone.

| Change | Graphs it changes | What it does to them |
|---|---:|---|
| The label shift also applies to right-angle routes | 386 | A label moves 3.5 px toward its edge's tail |
| Room beside an arrowhead on an outer track | 145 | A gap grows by up to 7 px. The line grows by 1.1% at the median |
| `pullToHeld` | 45, all with groups | The line is shorter in 18 and longer in 24, and bends are fewer in 11 and more in 16 |
| The search for cycles starts from the sources | 6 | Mixed |
| The rule for edges with ports | 0 | The corpus has no such edge |

So the quality the owner's picks found in mermaid 13 is pele's. `pullToHeld` is the one change that rearranges a
drawing, and it is not better on every graph: `ms-microsoft-healthcare-ai-model-evaluator-1` has 8 bends with it and 16
without, and `ms-azure-samples-chat-with-your-data-solution-accelerator-3` has 94 with it and 76 without. It is a
switch in the new engine, judged on the pick page of stage 6.

## The engine

One pipeline draws every graph. No stage switches on the kind or the size of a graph, because the picks show no size at
which one engine wins, and a switch would redraw a whole picture after one edit. Each rule acts on an edge, a node or a
group.

Each stage is one of two kinds:

- **Kept.** It follows pele's logic, with mermaid 13's values. With every rule of ours off, it gives the reference's
  ranks, order and places on the corpus graphs, and each difference is listed with its cause.
- **Ours.** It is written from the design below. pele and mermaid 13 are read for how they solve a detail.

### One level

| Stage | From | Kind | Our part |
|---|---|---|---|
| Cycles | `orient`, mermaid 13's, which starts from the sources | Kept | The rule of `DreadCycles`, turning the edge written last, is tested on a pick page |
| Ranks | `rank`: longest path, then eight passes that move a node toward the side with more edges | Kept | Labels of one fan share a row |
| Items | A bend in every rank an edge passes, a label as an item of its rank | Ours | Shared bends, below |
| Order | `reduceCrossings` | Kept | A rank whose order is given is not reordered, for the levels |
| Places | `position` | Kept | Centring and lanes, below |
| Ends | `sideEnds`, `spread`, `settle` | Ours | Lanes and sharing, below |
| Straightening | `snap`, `alignLabels`, `straighten`, `pastLabels` | Kept | |
| Tracks | `assignTracks` | Kept for which piece goes above which | The pitch is the separation |

### Groups

| Stage | From | Kind | Our part |
|---|---|---|---|
| Levels and ports | `compoundLayout`: a group is a level, and an edge that crosses a border has a port on the facing side | Kept | A collapsed group is a leaf of its level |
| Order across groups | An order-only layout of all leaves gives each item its `key` | Ours | It runs on the fully open graph |
| Placement | Children first, each group in its own direction | Kept | |
| An edge between a group and its own member | A straight line in pele | From mermaid 13 | |
| A cycle that only the boxes have | Not handled | Ours | Below |

## Our parts

### Lanes

One separation S, 24 px by default, replaces pele's port pitch of 16, least pitch of 8, track pitch of 10 to 14 and level
pitch of 12.

- **Ends on a side stand S apart where they fit.** On a shorter side they move closer, down to 10 px, and use the side
  to 6 px from each corner. They share a place only when that does not fit. The first form of this rule grew the node,
  which was not built, and sides shorter than two lanes shared a place from two ends on. In the owner's picks of
  2026-12-29 the drawing of STM that lost to mermaid's had arrows that met in 4 of 9 pairs, some of them at a diamond's
  point, which stays. The owner then asked for this fix. The 10 px and the 6 px are my choice.
- **Tracks in a gap stand S apart.**
- **A lane belongs to one trace.** In a gap, no end and no bend shares a lane with another trace of that gap.
- **Every node and bend centre lies on a multiple of S/2.** `position`'s result is snapped after its balance.
- **pele's order of work is kept.** Ends are spread before placement, so the order stage sees them, and settled after
  it, so an edge whose two sides overlap is drawn straight.

### Shapes

pele's `span` says how much of a node's side its ends may use. A box has its side less a lane at each corner. A diamond,
a circle or any shape that meets its box at a point has a `span` of 0, so its lines meet it there. A node narrower
than its two corners takes its ends at one point. No arrowhead then points across its own line, which is the stop
circle fault of `flowchart/e2e-flowchart-nightly-check-shape-themes-07-connect-all-shapes-with-each-other`.

### Sharing

`dread.compaction`, from 0 to 1, and `dread.joinTargets` become one rule in two stages, in place of today's passes after
the engine.

- **Shared bends.** Edges that leave one node with one line style and no label share their bends over the ranks they
  both pass, and part at the last rank they share. The six long edges of `MI` become one trunk. This is built when the
  items are made, so the order stage and the lanes see one line.
- **Shared ends.** The ends of such edges share one place on the side, which is pele's last squeezing step used on
  purpose. `joinTargets` is the same for the edges that enter one node.
- **No node shares them by default.** `dread.trunk` sets the number of such edges from which a node shares them, and
  it is 0, which shares none. The owner first set 6, on 2026-12-25: "Let’s make this configurable and defualt of 6".
  After the two pick pages of 2026-12-26 the owner chose "Off by default".
- **`dread.compaction` lowers that number**, or 6 where none is set, down to 2 at 1. It stays 0, so nothing is shared.
  The owner's pick in ipjohnson/SplashTheMusical#824 was a port for each edge, made on trees.

### Centring

After `position`, a parent whose children each have it as their only parent moves to the middle of their span, deepest
first, and its block moves with it where the neighbours leave room. An only child with children of its own stays in
line with its parent, the owner's pick in #824. The rule acts on a node, so a tree, a fan inside a larger graph and a
forest are placed by one path, and `DreadTree`'s separate path is not carried over.

A level keeps the centred layout when it has more straight edges than the plain one, or as many and takes no more
room. The owner's picks of 2026-12-26 on the first centring page chose the rule off in 4 pairs, on in 2 and no
difference in 4. In the 5 pairs where the two drawings differ in their number of straight edges, the pick is the one
with more, and in the 4 pairs called no different the numbers are equal. They are equal in the sixth decided pair too,
`flowchart/ms-microsoft-vcpkg-tool-1`, where the pick was the rule on and the two drawings are the same size. No pick
was for a centred drawing that took more room without a straight edge more, which is where the rule about room comes
from. That it is the straight edges that decide is my reading of those picks, and the owner has not said so. On the
second centring page, with the rule changed to this, the picks of 2026-12-26 chose it in 2 pairs, off in none and no
difference in 5.

### Labels

A label stays an item of a rank, which gives it room and answers the owner's first complaint about today's `dread`,
"label spacing". Two rules limit what it costs:

- **The labels of one fan share a row**, as today's `dread` drew `building-ai-agents-from-zero-to-production-1`.
- **A middle rank is made only between ranks that need one.** pele gives every edge a middle rank once one edge has a
  label. This is the largest change to a kept stage, so it is tried last and kept only if the pick page prefers it.

### Edge labels

The owner asked on 2026-12-25, after the first drawings: "Let's change our labels to be like mermaid13 instead of the
gray boxes we have". STM draws an edge's label as mermaid 12.3.0 does, as text on a box of the theme's
`edgeLabelBackground`, which is a translucent grey in the default theme. mermaid 13 draws a tag: `edgeLabel` of its
`packages/shared/src/svg/graph.ts` draws a box with rounded corners, the label's size plus 16 across and 8 down, filled
with the theme's `flowchartEdgeLabelBackground` and bordered 1 px in the edge's own stroke or the nodes' line colour,
with the text in `flowchartEdgeLabelColor`.

- **The new engine's drawings take mermaid 13's label.** That is `dread.next` now, and `dread`, `dread.levels` and `elk`
  without an ELK engine at the swap.
- **The dagre port and a host's ELK engine keep mermaid 12.3.0's label**, which L3 and L4 hold them to. This scope is
  the Program Manager's pick, and the owner can widen it.

### A cycle that only the boxes have

At each level the engine checks whether the boxes have a cycle that their members do not. Two remedies are built as
switches and judged on the corpus's 32 cases:

1. **Open the group.** The members of the group that closes the cycle are ranked in their parent's level, and its frame
   is drawn around them, as `DreadBands` does today. The drawing has no turned edge.
2. **Keep the box and shorten the loop.** The turned edge takes the port and the side that give the shortest way back.

The levels layout always keeps the box, because a level's order must not depend on what is open. So remedy 1 applies
only to `layout: dread`.

### Levels, holds and collapse

`dread` and `dread.levels` use one group model, pele's, where each group is a level. What `DreadHolds` asks for today
maps onto inputs the flat layout already has:

| `DreadHolds` | In the new engine |
|---|---|
| `NodePin` first or last | A port item of the first or last rank, which is how pele draws an edge through a group's border |
| `NodePortsGiven`, `EdgeSourcePort`, `EdgeTargetPort` | An end held at a given offset |
| `NodePlace`, `PlaceWeight` | A rank whose order is given and not reordered |

- **A level's order does not depend on what is open.** The order-only layout runs on the fully open graph. A collapsed
  group takes the mean place of the leaves it hides, which is the place its box has when open. The choice between the
  order of the whole and the order of each group alone, and the refinement of port order, are also decided on the open
  graph.
- **A collapsed group is a leaf of its level** with the size of its title, and the edges into it end on its box.
- **Each edge keeps its own port on a frame.** Today's levels layout joins the edges between two groups into one line,
  and lists that as a limit. Sharing is then a setting, as above.
- **`DreadLevelsEngine` in the core goes away.** The engine lays out levels itself.

`dread.collapse`, `view: collapsed`, `RenderOptions.CollapsedGroups` and `Mermaid.Groups` stay as they are.

## From the first file

- **InauguralSwim's subset.** The folder is a unit of `tools/swim` from its first commit, and the transpile probe runs
  on each stage, so TypeScript, Dart and Java give .NET's coordinates.
- **An explicit scratch.** pele keeps its buffers in a module-level stack. Ours is an object in the render's pooled
  scratch, as `DreadScratch` is.
- **Counted work.** Sweeps, passes and items have bounds, a `DreadCheck` stops a layout, and a graph over the bound of
  items goes to the dagre port with a warning, as today.
- **Curves.** The engine gives right-angle routes for every curve, and reads none. The author's `curve` picks how a
  route is drawn: `linear` and the `step` curves draw as themselves, and every other curve, the default `basis` among
  them, draws as `rounded`, which keeps the level and upright runs straight. mermaid 12.3.0 draws them the same way. The
  plan also had pele's routes with levels for the smooth curves, which are not built.

## Settings

The config's `dread` block keeps its keys. Six are new. `dread.trunk` and its default are the owner's decisions of
2026-12-25 and 2026-12-26, and `dread.separation`, `dread.centre`, `dread.inLine`, `dread.narrow` and `dread.pack` are
proposed:

| Key | What it sets | Without it |
|---|---|---|
| `dread.separation` | S, the room between two lines side by side. 0 keeps mermaid 13's spacings | 24 |
| `dread.centre` | Whether a parent is centred over its children, where that costs no straight edge and no room | true |
| `dread.inLine` | Whether the ends that share out a side settle where the most of them are in line with their edges, where that costs no straight edge and no room | true |
| `dread.narrow` | Whether a group takes a one-sided layout where that is a fifth smaller and costs no straight edge | true |
| `dread.pack` | Whether the parts of a level that no edge joins are laid out alone and set against each other's outlines | true |
| `dread.trunk` | The number of edges that leave one node, with one line style and no label, from which they leave as one line. 0 shares none | 0 |
| `dread.compaction` | How far that number is lowered, from 0 to 1, where 1 makes it 2 | 0 |
| `dread.joinTargets` | Whether two or more such edges that enter one node enter as one line | false |
| `dread.collapse.depth`, `dread.collapse.over` | As today | As today |

`dread.levels.margin` and `dread.levels.strip` set room that the new group model takes from a group's padding. Whether
they are mapped onto it or dropped with a warning is decided at stage 7, with the data listed under the decisions below.

## How it is judged

- **The recorder.** `mise run pele-fixture` runs the pinned `@mermaid-js/core` on the 1,205 graphs of
  `tests/SplashTheMusical.Tests/Fixtures/Pele/graphs.txt` and writes each layout and every call to its flat
  layout. A kept stage is compared with it. It is a reference for those stages and not a gate on the engine.
- **The gate and the scores.** `DreadGate` and `DreadScore` read finished geometry, so they judge the new engine as they
  judge today's. Mean edge length, small jogs and a label's distance from the middle of its line are added, since they
  predicted the owner's picks and bends and crossings did not.
- **The pick page.** Each rule of ours is judged on pairs with the rule off and on, drawn in one plain look. The 50
  cases of 2026-12-23 stay, with mermaid 13 beside them, and the 14 graphs mermaid 13 lost on are always in the set.
- **A rule is kept when the owner's picks prefer it** and the gate loses no graph without a named cause.

## Order of building

Each stage ends with something to look at or a check that passes.

| # | Stage | What it gives | Checked by |
|---|---|---|---|
| 1 | Data model, scratch, cycles, ranks | Ranks of every corpus graph | The recorder's ranks and turned edges, and the transpile probe |
| 2 | Items and order | The order of every rank | The recorder's crossings and order |
| 3 | Places | Node places with every rule off | The recorder's places |
| 4 | Ends with lanes, shapes, tracks and routes, and mermaid 13's edge label | The first drawings, of graphs without groups, as `layout: dread.next` | The gate, and a pick page against today's `dread` and mermaid 13 |
| 5 | Centring | Trees and fans centred | A pick page on the class and ER cases |
| 6 | Groups: levels, ports, placement | Drawings of graphs with groups | The recorder with rules off, then the gate |
| 7 | Collapse and the given order | `dread.levels` on the new engine, and the data on `dread.levels.margin` and `dread.levels.strip` | `DreadLevelsTests`, `DreadPinsTests` and `DreadCollapseTests` moved to it |
| 8 | Sharing, and the width of large graphs | `dread.compaction` and `dread.joinTargets`, and a chain kept in one column | `DreadJoinsTests` and `DreadConfigTests` moved to it, and a pick page on the hub cases and on the large graphs |
| 9 | The cycle only the boxes have, and the label rules | The two remedies and the two label rules as switches | A pick page on the 32 cases and on the labelled cases |
| 10 | The swap | `dread`, `dread.levels` and `elk` without an ELK engine draw with the new engine | Below |

## Progress

As of 2026-12-25, in `src/SplashTheMusical.Layout/Pele`:

- **One level is laid out, with none of our rules.** `PeleLayout.Run` runs cycles, ranks, items, order, places, ends,
  lines, tracks and routes. This is stages 1 to 3 and the kept half of stage 4.
- **It gives mermaid 13's coordinates.** `PeleLayoutTests` holds every size, node place, label place and route point
  to `tests/SplashTheMusical.Tests/Fixtures/Pele/flat.txt`, the 3,753 calls `@mermaid-js/core` 13.0.0 makes to its
  flat layout on the corpus's flowcharts, with right-angle routes and with curves. The tests of each stage hold its
  ranks, order, places and end offsets to the same file.
- **InauguralSwim takes the folder.** `tools/swim/check.sh Pele` prints no problem. No probe runs the transpiled code
  yet.
- **A diagram with groups is laid out.** `PeleDiagramLayout` takes nodes, groups and edges, lays each group out as a
  level of its own in its own direction, places it in its parent as one box, and joins an edge's parts through a port
  on each border it crosses. An edge from a node to itself is a loop beside it, and a label at an end of an edge is
  placed off the line past its marker. This is stage 6. `PeleDiagramTests` holds every node, group, title, label and
  route point to `tests/SplashTheMusical.Tests/Fixtures/Pele/engine.txt`, mermaid 13's own layout of the 1,205 corpus
  flowcharts of `graphs.txt`, with right-angle routes and with curves.
- **Three parts of it follow mermaid 13's code with no recorded case to hold them**, because `graphs.txt` has none: an
  edge that ends on a group, a group with a direction of its own, and a label at an end of an edge. Tests of
  `PeleDrawingTests` hold an edge to a group and a loop by their geometry only.
- **`layout: dread.next` draws every graph** through `PeleLayoutEngine`. It gives the engine the nodes and edges in
  the order the author declared them, which the stages read as their order, gives an edge with no text a label of no
  size, and gives a group's frame its padding with its title's height above its members, as today's `dread` does. It
  does not read `LayoutGraph.SameRank`. STM's `FlowchartTitleClearing` moves a title a route runs through, as it does
  for today's `dread`. A group as narrow as its title has no clear place, so an edge into it still runs through the
  title, as in `flowchart/ms-microsoft-openaiworkshop-4`.

- **A shape is met where its outline lies on the side of its box.** `PeleLayoutEngine.Span` gives a diamond or a
  circle a span of 0, so its lines meet it at its point. This is the first of our rules.

- **An edge label is mermaid 13's tag.** `EdgeLabelBackground.InLook` gives the drawings of `dread.next` an
  `EdgeLabelTag`, and the seam keeps room for it.
- **`dread.separation` is read.** It sets the room between the ends on a side, between edges that pass a rank and
  between the tracks of a gap, 24 px by default. 0 keeps mermaid 13's spacings, which is the rule switched off. A side
  with too little room brings the ends that leave side by side to half the separation and then lets neighbours that
  run the same way share a place. The node does not grow, because an engine cannot change a node's size through the
  seam.

- **A level tries both rules below and keeps the layout with the most straight edges.** `PeleLayout.Run` lays a
  level out with centring and the in-line rule, and again without each one that changed anything, up to four times.
  It keeps the layout with the most edges that run straight from end to end, then the one that takes the least room,
  then the one with the rules on. With that, every pair the owner decided on the in-line page and the second centring
  page of 2026-12-26 comes out as picked. A level laid out four times costs up to four times the work, which the
  budgets of the swap have to weigh.
- **Every corpus flowchart passes the gate.** `PeleGateTests` runs the 1,205 graphs of `graphs.txt` through
  `DreadGate` with the rules and the separation of `layout: dread.next`: all 1,205 pass, against 1,185 for today's
  `dread` on the same graphs. One graph had a segment that leant by 0.38 px where the part of a route inside a group
  meets the part outside it, which mermaid 13 draws so on two of the corpus's flowcharts. `PeleDiagram.Square` moves
  the run after such a segment onto the line of the run before it, and the comparison with the recorder leaves it off.
- **Edges that leave one node leave as one line from `dread.trunk` of them, and none unless set.** The seam marks the
  edges with one line style and no label that leave a node, and neighbours on the side that are both marked take one
  place there, `PeleLevel.EdgeTailShared`. An edge with a label keeps a place of its own and parts the line either side
  of it. `dread.compaction` lowers the number, or 6 where none is set, down to 2 at 1, and `dread.joinTargets` does the
  same for two or more edges that enter one node. This is the sharing of stage 8. On its first pick page, of 2026-12-26,
  the owner chose the drawing without it in 4 pairs of 4. In those drawings the edges left one point and each still
  turned on a track of its own, because the track stage puts the piece that reaches further above the other, so a trunk
  was one stem with three or four bars under it. That this is why they lost is my reading, and the owner has not said
  so. The track stage now gives no order to two pieces that share an end, `PeleTracks.Shared`, so they take one track
  and a trunk is one stem and one bar. On the second page, of the 5 cases of 77 it changes, the owner's picks of
  2026-12-26 chose the drawing without it in 4 pairs, with it in none and no difference in 1. So in both rounds no pick
  was for the trunk. Asked on 2026-12-26 what the default of `dread.trunk` should be, the owner chose "Off by default",
  so it is 0, where it was 6.
- **A layout can be stopped part way.** `PeleCheck` is `DreadCheck`'s design: the engine asks it between its stages
  and for each rank of each sweep of the order stage, and the seam gives it the render's token.
- **TypeScript and Dart give .NET's coordinates.** `PeleProbe` lays out 11 diagrams that take the engine's paths and
  writes 232 lines of numbers, `tools/swim/run.sh Pele` transpiles the engine and the probe and runs them, and on
  2026-12-26 node and dart each gave .NET's 232 lines, with no error from tsc. Java was not run, because this machine
  has no JDK. The CI job `swim-pele` runs all three.
- **The engine's buffers are kept between renders.** `PeleLayoutEngine.PeleBuffers` holds a `PeleScratch` in the
  render's pooled scratch, as today's engine keeps its own, and a test holds that a second render reuses it. The
  group layout takes its arrays, routes and levels from the scratch's `PeleArena`.
- **The new engine takes 1.9 times today's layout time, and 0.6 of mermaid 13's.** Measured on 2026-12-26 in a release
  build, the best of 60 rounds over the 1,205 graphs of `graphs.txt`, the engines alone, on one machine one after the
  other: 14.8 ms for the new engine with our rules on, 11.0 ms with them off, where it gives mermaid 13's coordinates,
  7.9 ms for today's `dread`, and 25.9 ms for the `layered` of `@mermaid-js/core` 13.0.0 in node 22. So the port of
  mermaid 13's method runs in 0.42 of mermaid 13's time, our rules add a third to it, and the gap to today's `dread` is
  the price of the method: four placements of every level and an order found over several rounds. On the 984 graphs
  without a group the new engine takes 6.6 ms against 4.5 ms for today's, and on the 221 with one 7.9 ms against 3.0 ms.
  The comparison with mermaid 13 is .NET's JIT against V8 and leaves out parsing, measuring and drawing on both sides.
- **In a whole render the difference is small.** Measured the same day on the 12 flowchart, class, state and ER cases of
  `corpus/benchmarks/cases.txt`, a render with `layout: dread.next` takes from as long as one with `layout: dread` to
  20% longer, 16 µs to 3.1 ms a render, and allocates from 2.8% less to 9.6% more. `flowchart-medium` is the largest
  difference in both: 93 µs against 77 µs and 97,488 B against 88,952 B. Part of the bytes is the drawing and not the
  layout, since the label tags and the routes differ.
- **The owner chose the two cuts on 2026-12-26: "Make the two cuts, then swap".** Both are made. The first: the cycle,
  rank, item and order stages give one answer whatever our rules do, and each layout a level's choice tried ran them
  again. `PeleLayout.Order` now runs them once and keeps what the later stages write over, and `PeleLayout.Place` starts
  each layout from it, which took the corpus from 17.2 ms to 15.6 ms measured before and after. The second: `PeleArena`
  keeps the arrays, routes and levels one layout makes and hands them to the next by their place in the order they are
  asked for, the crossing counter lives in the scratch, and the seam builds the engine's input from the arena too. A
  layout of the diagram that was laid out last now allocates 1.4 KB on average where it allocated 13.8 KB, and 9.1 KB at
  most over the corpus. What is left is the objects of the group layout, about thirty small ones, which are made new. A
  layout of another diagram takes from the arena only the arrays whose sizes happen to match, so a host that draws many
  different diagrams still allocates about 8 KB a graph. 256 drawings of 32 corpus cases are the same bytes before and
  after both cuts.
- **Keeping a level's layout between rounds does not help.** mermaid keeps the layout of a level whose inputs have not
  changed between the rounds of one layout. It was tried and taken out: 0.7% of level layouts were repeats.
- **A level with a held end chooses whether to pull towards it.** mermaid 13 added `pullToHeld` to pele, and it is not
  better on every graph. With `PeleOptions.ChoosePull` such a level is laid out with it and without it and keeps the
  layout with more straight edges, or as many in less room. Measured on 2026-12-26 on the corpus's flowcharts, it
  changes 22 graphs, all of which still pass the gate: their bends fall from 636 to 596, their area by 3.3% and their
  line by 2.3%, and 3 of them have a straight edge fewer over the whole drawing.
- **A level takes a one-sided layout where that is a fifth smaller.** The place stage makes four layouts, each node in
  line with one neighbour, and takes the mean of the two middle ones. `PeleOptions.Narrow` lays the level out with one
  of the four alone where its places are a fifth narrower, and keeps it where the whole layout is a fifth smaller and
  has no fewer straight edges. `dread.narrow` switches it off. It is the first part of stage 8's width work. Of 77 cases
  drawn on 2026-12-26 it changes two: `flowchart/ms-dotnet-dotnet-docker-2`, 1,209 px wide to 628 against 502 for
  today's `dread`, where the chain of decisions now stands in one column, and `flowchart/ms-azure-agentops-2`, 532 to
  426 against 432. The owner's picks of 2026-12-26 chose the rule in both pairs, so it is kept. Taken on every graph a
  one-sided layout is wider on most of the large graphs, so the other wide cases have another cause.
- **The parts of a level that no edge joins are laid out alone and packed.** The place stage lays a level out as one
  graph, and it keeps a long edge in one line, so a part that stands after a long edge in its ranks stands beside the
  widest part of the drawing while the room over it is empty. With `PeleOptions.Pack` the place stage gives each part
  its four layouts and their mean on its own, and `PelePlaces.Pack` then sets the parts against each other's outlines,
  rank by rank: the part that takes the most room stays, and each other part keeps the side the order stage gave it
  unless it widens the level there and adds nothing on the other side. The parts of a side keep their order, and the
  parts are set again after centring. A level that keeps a given order, or has a port, is not packed. `dread.pack`
  switches it off. This is the cause of the width of `er/mermaider-db-erd-20-content`, where five pairs stood to the
  right of a long edge: it is 2,809 px wide where it was 3,925, against 2,111 for today's `dread`. Measured on
  2026-12-26 on the corpus's 2,909 graph diagrams, the rule changes 61 drawings, 9 of them at least 5% smaller and 8 at
  least 1% larger. The larger ones are more even: a part laid out alone has its parent over the middle of its children,
  where as one graph another part had pushed it to one side. The gate still passes on all 1,205 flowcharts. Its pick
  page had the 20 diagrams it changes by more than 1.5% and two where it changes a line, and the owner's picks of
  2026-12-26 chose the rule in 15 pairs, the rule off in 3 and no difference in 4, so it is kept. A part changed sides
  in 7 of the 22, and the picks chose the rule in 6 of those. The one against is `er/mermaider-db-erd-20-content`
  itself, the case the rule was made for and the only one where four parts moved: the owner chose the drawing 3,925 px
  wide, with the pairs in a row beside the tree, and gave no note. The other two against are
  `er/mermaider-db-erd-15-api-search`, with the note "but I like the B version of the left 3 nodes", where B was the
  rule on, and `flowchart/ms-dotnet-arcade-services-1`. The other wide ER diagram, `er/ms-microsoft-agent-learning-2`,
  is one part, 3,207 px wide against 1,515: the place stage keeps its edges straight where today's `dread` jogs them, so
  its width is the price of those straight edges and no fault was found in it.
- **`layout: dread.next` lays out by levels when collapse is in play.** `FlowchartElkHost.CallPele` asks for it when
  the render is given `RenderOptions.CollapsedGroups`, even an empty collection, or when the source or the config
  draws a group collapsed. Any other render takes its order from the whole diagram. `dread.levels.next` asks for it
  always. `dread` takes this at the swap, and today's `dread` and the viewers' own rule are not changed.
- **`layout: dread.levels.next` keeps the order of a level whatever is open.** This is stage 7. `PeleDiagram.Levels`
  lays each level out first with every member a box of no size and one line for each pair an edge joins, for the
  order alone, and the sized layout keeps the nodes of each rank in that order with `PeleOptions.KeepOrder`. No order
  comes from the whole diagram or from the routes outside a group. A collapsed group reaches the engine as a node and
  is laid out as one. `PeleLevelsTests` are the tests of `DreadLevelsTests` on the new engine, and they pass with one
  change: two items of different ranks may pass each other across the flow when a group between them changes size,
  so across the flow the test holds only pairs that share a rank. `dread.levels.margin` is room round a group's box
  and `dread.levels.strip` is room inside its frame, both 0 unless set. Nothing in the corpus, the site or the viewers
  sets either key, and three tests of `DreadConfigTests` do. Whether they stay is still the owner's.
  `LayoutGraph.SameRank` is not read: its pairs ask for the entry of a cycle with no source to stand first, and the
  cycle stage already starts such a cycle from its node declared first.
- **By levels, the edges are ordered for the nodes as their keys stand them.** The sized layout first ordered a level
  freely and then put its nodes in the order of their keys, in the places of the rank that nodes held, and left each
  bend and label where the free order had it. So a long edge wove round nodes that had since moved. On 2026-12-26 the
  owner sent three drawings of the page of levels and collapse where the new engine was worse than today's
  `dread.levels`: `flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-3` with every group closed,
  `flowchart/ms-microsoft-hve-core-7` with its first group closed and `flowchart/ms-azure-pod-nsg-controller-1` with its
  first group closed. `PeleOrder.Keys` now gives the order stage the keys: it starts from the nodes in their keys'
  order, puts them back in it after each rank of a sweep, swaps no two nodes, and takes no mirror image, so the sweeps
  and the swaps move the bends and labels to where they cross least with the nodes as they stand. Of 18 drawings of six
  grouped flowcharts it moves 8, and the three the owner sent are 13%, 22% and 27% smaller in area. With every group
  closed the new engine's drawing is still wider than today's on all six, 2,151 px against 282 on
  `flowchart/ms-microsoft-hve-core-7`: each of the labelled edges between two closed groups keeps a place and a label of
  its own, where today's engine draws their labels over each other. That is not changed.
- **A parent is centred over its children where that costs no straight edge and no room.** `PelePlaces.Centre` runs
  after the place stage, deepest rank first, and `dread.centre` switches it off. A parent is a node whose every edge
  down ends on a node of the next rank of nodes that no other edge reaches. It moves the parent alone and places its
  rank again, and does not yet move the block the parent is in line with. `flowchart/ms-microsoft-scope-8`, where the
  first pick was the rule off, comes out as neither of those two drawings, because each of its groups chooses for
  itself, and the owner picked the new drawing on the second page.
- **The ends of a side settle where the most of them are in line.** pele shares a side out between its ends and
  leaves a run of them at the mean of the places they ask for, so with three ends none may be in line with its edge.
  `PeleEnds.InLineFirst` moves the run to the place one of its ends asked for that leaves the most ends in line, and
  `dread.inLine` switches it off. It comes from the owner's note of 2026-12-26 on the jog out of State2, which was a
  step of 2.7 px, and it changes 14 of the 50 pick cases. The owner's picks of 2026-12-26 chose it in 4 pairs, the
  rule off in 1 and no difference in 10. The one against it was `flowchart/ms-azure-logicappsux-1`, where it had bent
  an edge that was straight, and the level's choice above now keeps the plain layout there.
- **The separation of 24 is kept.** The owner's picks of 2026-12-26 on the separation page chose it in 20 pairs, the
  rule off in 1, `flowchart/ms-azure-logicappsux-1`, and no difference in 14. Two notes came with them: on `flowchart/e2e-flowchart-nightly-check-handdrawn-render-cylindrical-shape`, "but I don't like the way the
  arrows leave go shopping nodes", and on
  `state/e2e-state-diagram-v2-nightly-check-basic-states-neo-look-neo-dark-theme`, "but I don't like the jog out of
  state 2 the middle line". The second is the step the rule above removes. The first the owner explained on
  2026-12-26: "it doesn't come out of the middle. It comes out at the bottom and comes up along the side to the
  middle."
- **An edge leaves a cylinder where its route starts.** mermaid's rule for a cylinder reads a hit on its side as one
  on its rim when a rounding error leaves the hit just inside the side, and moves the end by the rim's height, about
  20 px on that case. `FlowchartElkOutput.Intersect` now keeps the end on the box, on the line from the centre, when a
  shape's rule answers off that line and a host's engine placed the route. This is in the step every host engine's
  drawing goes through, so it changes today's `dread` and `dread.levels` drawings too, and the stub was in today's
  `dread` drawing of that case. mermaid's own layouts, dagre and a real ELK engine, are not changed.

- **On large graphs the kept place stage draws wider than today's `dread`.** Measured on 2026-12-25 on the 19 largest
  corpus graphs without a group, 17 flowcharts and 2 ER diagrams: its drawing has the larger area on
  16, and at least 1.28 times the area on 8. With `dread.separation` 0 and `dread.centre` off the widths are the same
  to within 6%, so the width is mermaid 13's own. `flowchart/ms-dotnet-dotnet-docker-2` is the plainest case, 1,209 px
  wide against 502: the place stage puts each decision half way between its two children, so a chain of eight
  decisions steps to the right, and the one long edge runs outside all of it. Today's `dread` keeps the chain in one
  column. The owner said on 2026-12-25 that large graphs are "where dread beats mermaid 13". What today's `dread` does
  there is brought in as a rule with a switch at stage 8, and judged on a pick page of these graphs.

Not built: centres on a grid of lanes, a lane owned by one trace, a node that grows for its ends and the label rules.
The remedies for a cycle only the boxes have are not built either, by the owner's picks of 2026-12-26, which
[Decisions](#decisions) records.

## The swap

The owner chose on 2026-12-26, asked how far performance should go first: "Make the two cuts, then swap". The cuts are
made, and the swap is done:

- **The names.** `GraphLayoutChoice.HostEngine` gives `PeleLayoutEngine.Instance` for `dread` and for `elk` and
  `elk.box` without an ELK engine, and `PeleLayoutEngine.Levels` for `dread.levels`. The names `dread.next` and
  `dread.levels.next` are gone.
- **It is the default drawing.** `MermaidConfig.Layout` is `elk` unless a diagram or a host sets it, and without an ELK
  engine that falls to this engine. So the swap changes the drawing of every flowchart, state, class, ER and requirement
  diagram that names no layout, and of the agentflow, use case and mindmap diagrams that draw through the same seam.
- **The label tag is in every look.** Asked on 2026-12-26 which drawings get mermaid 13's label tag in place of their
  own edge label box, the owner chose "Every look". `FlowchartDrawing.LabelTags` marks a drawing this engine laid out,
  and `EdgeLabelBackground.InLook` gives it the tag whatever the look. A block diagram lays itself out and keeps its
  look's box, and so does a drawing a host's engine lays out.
- **The first engine is removed.** It stayed in the tree at the swap, with no name to pick it. The owner said on
  2026-12-26: "remove the first dread engine and then we'll do the release". `src/SplashTheMusical.Layout/DeathRattleDazzle`,
  `DreadLayoutEngine`, `DreadLevelsEngine`, `DreadJoins` and `DreadRefinement` are gone, with their tests, fixture,
  transpile probe, benchmark, CI job `swim-death-rattle-dazzle` and the `death-rattle-dazzle-*` tasks. The gate and its
  graphs stay, as `PeleGate` and `tests/SplashTheMusical.Tests/Fixtures/Pele/graphs.txt`. The tests of `layout: dread`
  in `tests/SplashTheMusical.Tests/Diagrams` now hold this engine, and those that held the first engine's own geometry
  went with it: the label places of `DreadRefinement`, the bound on a graph's items, the frames of the shop example and
  `DreadLevelsTests`, which `PeleLevelsTests` repeats. What the rest of this document says of the first engine, of
  `dread.next` and of today's `dread` is of the time it was written.
- **The pool counts the scratch in its own slots.** `MermaidBufferPool` takes a slot of an engine's scratch for 64
  bytes. `PeleScratch.Size` counts numbers of at most 8 bytes, so `PeleLayoutEngine.PeleBuffers.Size` is an eighth of
  it. Without that a chain of 61 nodes kept more than the pool's 1 MiB and its buffers were dropped after every render.
- **Tests.** The trial below found 29 failing unit tests, and the swap found 46 of 8,532, because the label tag reaches
  the default drawing. They are changed as the trial's table says, with these differences: the tests of the label boxes
  hold mermaid.js's box with `layout: dagre` and the tag with the default layout; the test of the engine's bound gives
  the render the first engine, which has it, since this engine refuses no graph; and the test of the first engine's
  bytes allows the 32 B the seam's call of it with a pool holds. The conformance project passes unchanged, 310 tests,
  because it compares STM with mermaid.js through the dagre port.
- **The engine took the first one's names on 2026-12-28.** As ipjohnson/SplashTheMusical#1111 asked, the folder `Pele`
  and its `Pele*` types, tests, fixtures, probe, tools, tasks and CI job became `DeathRattleDazzle`, `Dread*`,
  `dread-probe.txt` and `swim-death-rattle-dazzle`, with no drawing changed.

Before the swap the owner had a page of the levels and collapse cases, sent three drawings from it where this engine was
worse, and [Progress](#progress) records the change to the order stage that followed.

### A trial of the swap

On 2026-12-26, before the label tag reached every look, `dread`, `dread.levels` and the `elk` fallback were pointed at
the new engine in this worktree, the unit project was run, and the change was taken back. 29 of 8,508 tests failed.
This is what the swap had to do:

| Tests | What they need |
|---|---|
| `StmLookSnapshotTests`, 10 rows, and `HandDrawnDetailTests.HeavyDrawsWhatTheLookDrewBeforeTheOption` | Their snapshots and hash are rewritten, since the drawings change |
| `DreadLayoutTests.EachGraphTypeIsDrawnByTheEngineWithNoWarning`, 5 rows, and `HostLayoutEngineTests.TheChoiceGoesToTheHostsEngineOnlyWhenOneAnswersToTheName` | They name `DreadLayoutEngine` as the engine of `dread`, and name the new one instead |
| `StateRenderTests.AnEdgeInsideACompositeStateInsideItselfIsAParseErrorWithElk` and `MermaidTests.RenderRefusesAFlowchartWhoseSubgraphHoldsItsOwnParent` | `GraphLayoutChoice.IsElkFallback` names the new engine, so a group that holds itself still gets mermaid.js's message |
| `DreadLayoutTests.AGraphOverTheEnginesBoundIsLaidOutWithDagreWithAWarning`, 2 rows | The new engine refuses no graph. Past 20,000 bends it draws the longest edges with no bend, which is pele's rule, and the render's deadline stops a layout that runs long. The test is replaced by one of that |
| `DreadConfigTests.TheSiteConfigSetsTheBlockAndALockedKeyKeepsIt` and `DreadJoinsTests.TheKeyReachesThePassThroughTheCore` | Their samples have nodes too short for two ends side by side, so the ends share a place with or without the setting. They take a sample with a longer side |
| `ViewerRenderTests.ACollapsibleFlowchartIsDrawnWithTheLevelsLayoutAndGivesItsGroups` | It expects `dread.levels` and `dread` to draw its sample differently, and they now draw it the same |
| `DreadAllocationTests`, 3 rows, and `MermaidBufferPoolTests`, 3 tests | They name `DreadLayoutEngine.DreadBuffers` and hold byte counts of today's engine. The new engine keeps its buffers in the pool too, as `PeleLayoutEngine.PeleBuffers`, and its counts are set by CI |
| `DreadLayoutTests.ATokenCancelledPartWayStopsTheLayout` | Nothing. It times today's engine, and on 2026-12-26 it failed six runs in six on this machine on the base commit, with none of this work |

Nothing in `src/SplashTheMusical.Layout/DeathRattleDazzle` changed at the swap. The new engine lives in
`src/SplashTheMusical.Layout/Pele`, a placeholder name.

## Not in this plan

- pele's grid mode for text output, mermaid 13's edge ports for JSON rows and its side hints for architecture diagrams
- Moving the oracle to mermaid 13
- `DreadRefinement`. pele's labels as items and its handling of twin edges do its work. Its tests become cases of the
  pick page.
- Parity with mermaid 13. The recorder checks kept stages, and the owner's picks judge the drawing.

## Decisions

Decided:

- **The number of edges from which a node shares a trunk is a setting, and it is off by default.** The owner,
  2026-12-25: "Let’s make this configurable and defualt of 6". The owner's picks of 2026-12-26 chose the drawing
  without the trunk in 8 of the 8 pairs that differed, and to what the default should then be: "Off by default".
- **The layout chooses by itself to lay out by levels.** The owner, 2026-12-26: "It's unclear how a host or user would
  know to switch", and to whether the layout should choose level-by-level ordering itself when a render has collapse
  in play, "Yes, in the new engine". Today only the viewers name `dread.levels`, when a host sets `collapsible`, so a
  host that gives `RenderOptions.CollapsedGroups` with `layout: dread` gets an order that can change when a group
  opens.

- **A cycle that only the boxes have keeps its box, and no remedy is built.** Measured on 2026-12-26 on the corpus's 10
  flowcharts with such a cycle, the new engine, which keeps each group as one box and draws one edge back, has lines 8%
  longer than today's `dread` at the median and drawings 19% smaller. Two of the 10 have lines more than 1.3 times as
  long. Of four looked at, three read better with the box kept, `flowchart/mermaider-agentdriver-mcp-1`,
  `flowchart/ms-azure-fleet-networking-1` and `flowchart/ms-microsoft-hve-core-7`, where today's `dread` stretches the
  opened group across its parent's ranks, and `flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-3`
  reads better opened. So opening the group, the first remedy, is not better on most of them, and it needs frame borders
  through the order and place stages, which is the largest piece of work left. The second remedy has no cheap form on
  that case: every shorter way back crosses four or five edges, and the order stage counts crossings first. On a blind
  page of the 10 cases, the new engine against today's `dread`, the owner's picks of 2026-12-26 chose the new engine in
  8 and today's in 2, `flowchart/ms-azure-pod-nsg-controller-1` and
  `flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-1`. The Program Manager had said it would build
  neither remedy unless the picks chose today's drawings in most of the 10, so neither is built.

- **The first engine does not stay in the packages.** The owner, 2026-12-26: "remove the first dread engine and then
  we'll do the release". [The swap](#the-swap) lists what went.

Still the owner's:

1. **Whether `dread.levels.margin` and `dread.levels.strip` are mapped or dropped**, at stage 7. The owner said on
   2026-12-25: "Let’s get some data to back up the decision on way or the other. That said can we make the decision
   later when we have a system more built?" The data is: which corpus cases, site pages, tests and viewer code set
   either key, how the size of each levels case changes between today's margins and the new model's padding, and
   whether either key still changes anything a person can see.

## Risks

- **A kept stage drifts.** The quality of small graphs and state diagrams, where mermaid 13 won 44 to 6 and 15 to 0, sits
  in details of ranking, ordering and straightening. The recorder holds those stages with our rules off.
- **Lanes cost room.** The lane spike grew the corpus's drawings by 0.5% in area and raised edges with over two bends by
  45%. The pick page of stage 4 looks at those edges first.
- **Centring and straight edges pull apart.** The combined spike kept 1,524 needless bends with centring on against 835
  without. Centring moves a parent's block only where its edges stay straight or the pick page prefers the bend.
- **Shared bends hide which edge is which.** No node shares by default, `dread.trunk` and `dread.compaction` turn
  sharing on, and an edge with a label never shares.
- **mermaid 13 moves.** It was published on 2026-12-16. The recorder is pinned to 13.0.0, and a later version is read for
  ideas, not merged.
