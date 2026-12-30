# The ELK layout

STM lays out the graph diagrams the way mermaid.js picks a layout for them: flowchart, state, class, ER, requirement,
agentflow and usecase. Their default `layout` is `elk`. STM has no ELK engine of its own. The owner decided on
2026-12-14 to delete STM's port of ELK from this repository and ship 0.3.0-alpha with dagre for those diagrams. The
port, ReindeerRenderingKernel (RRK), lives in ipjohnson/ReindeerRenderingKernal under ELK's licence.

STM reaches an ELK engine only through `IElkLayoutEngine` in `src/SplashTheMusical.Layout/Elk`. It takes the graph
mermaid.js gives elkjs, as `ElkNode`, `ElkEdge` and `ElkLabel`, and writes elkjs's layout into it. A host passes one to
the `Mermaid` constructor or registers one in its container before `AddSplashTheMusical`. Without one, `elk` and
`elk.box` are laid out with STM's own engine, the layout `dread`, and no warning. The owner decided
this on 2026-12-17: "I think dread is good enough to be used when layout: elk if the user wants very close to elk they
can use RRK". That engine does not reproduce ELK's layouts, and
[death-rattle-dazzle-layout.md](death-rattle-dazzle-layout.md) describes it. The conformance harness draws its pictures,
which L4, `corpus/l4`, the site's compare pages, `mise run screenshots` and the same-picture tasks use, the same way. The
owner decided this on 2026-12-22 in ipjohnson/SplashTheMusical#1041. L3 sets the internal `MermaidOptions.DagreForElk`,
so its facts and boxes lay out `elk` without an engine with the dagre port and measure it against the oracle.

## How a module chooses the dagre port or the engine

mermaid.js's flowchart renderer, `flowRenderer-v3-unified.ts`, sets `layoutAlgorithm` from
`getRegisteredLayoutAlgorithm(config.layout)` in `rendering-util/render.ts`. The registered names are `dagre`,
`swimlane`, `cose-bilkent`, `elk`, and `elk.stress`, `elk.force`, `elk.mrtree`, `elk.sporeOverlap`, `elk.box` and
`elk.rectpacking`. A name that is not registered falls back to `dagre` with a warning. `elk` is ELK layered.

STM's graph modules read the resolved `layout` once in their layout step, through one core helper,
`GraphLayoutChoice`, and `GraphDrawing.Choose`:

| `layout` | Engine | Diagnostics |
|---|---|---|
| a name a host's registered `ILayoutEngine` answers to, `dagre` and `elk` included | The host's engine, through `FlowchartElk.LayOutWith` | none |
| `elk`, the default, and `elk.box`, with an `IElkLayoutEngine` | That engine, through the ELK glue | none |
| `elk`, the default, and `elk.box`, without an `IElkLayoutEngine` | STM's own engine of `layout: dread`, through `FlowchartElk.LayOutWith` | none |
| `dagre` | The dagre port, through `FlowchartDagre` | none |
| any other ELK name, `swimlane` or `cose-bilkent` | The dagre port | A warning that STM lays out the name with dagre |
| a name mermaid does not register | The dagre port | The warning mermaid.js logs |
| `elk` with a `config.elk` value outside what the glue passes on, with an `IElkLayoutEngine` | The dagre port | A warning that names the value |

## A host's engine

An `IElkLayoutEngine` is not an `ILayoutEngine`, and the built-in engines are not reached through it. A host's
engine is. These are the decisions, made on 2026-11-29 as defaults the owner asked for, each with what it costs to
reverse:

1. **The built-in engines keep their own glue.** `elk` and `dagre` go through `FlowchartElk` and `FlowchartDagre`
   with no conversion through `LayoutGraph`, so with no host engine every corpus SVG is byte for byte what it was and
   no `render` or `layout` row of `mise run bench` grows. The only work added to their path is one name lookup in an
   empty list. Reversing it would add a conversion each way to every render.
2. **`GraphLayoutChoice` has one more outcome.** A registered engine that answers to the resolved `layout` lays the
   diagram out, before every other row of the table, so an engine registered as `dagre` or `elk` replaces the
   built-in. A `flowchart-elk` diagram, whose detector sets `elk`, goes to an engine named `elk`. Reversing the
   replacement is one name check in `GraphLayoutChoice.HostEngine`.
3. **`LayoutGraph` is widened.** It carries what the dagre glue and the ELK graph carry and what
   Mermaider's `Sugiyama` takes in `LayoutGraph`, `LayoutNode`, `LayoutEdge`, `LayoutSubgraph` and `LayoutOptions`:
   `LayoutGroup`s with their members, title size, padding, direction and the box the engine gives each; each edge's
   `LayoutLabel`s, centre, head and tail, with their sizes going in and their centres coming out; its route in
   `Points`, its `MinLength`, whether it is `Invisible`, and the group whose border it ends on in `SourceGroup` and
   `TargetGroup`; the `Direction`, `NodeSpacing` and `RankSpacing`; the `SameRank` pairs, which STM fills from the
   entry nodes `elk.keepEntryNodeOnTop` puts on the first rank; and a node's `Outline`, sampled from its shape's
   intersect at 24 angles, or null for a box. It broke the public API of the packages once, before 1.0. Narrowing it again
   breaks it again for every host engine.
4. **One piece of core code serves the five types.** `FlowchartElk.LayOutWith` builds the graph from the `ElkGraph`
   that `FlowchartElk.Input` makes from the measured nodes and edges, the graph mermaid.js gives ELK layered, calls the
   engine, turns its absolute coordinates into an `ElkResult` and draws it with `FlowchartElk.DrawPlaced`.
   `DrawPlaced` is `Draw` without the changes mermaid's ELK renderer makes to ELK's result, its frames, anchors,
   terminals and labels, and without its line jumps, so the drawing is where the engine put it. An edge keeps its own
   curve, except that a route of `DreadLayoutEngine` draws a smooth curve as `rounded`. Route points inside an end's box
   are left out before the output step adds the ends' centres and clips at their outlines, so a route may run between
   centres or between borders. Reversing it would need a builder per type.
5. **The site config makes an engine the default.** `layout` in `MermaidOptions.SiteConfig` names it for every diagram,
   and `LockedKeys` with `layout` stops a diagram changing it. The style cache keys its entries by the resolved config,
   which holds `layout`, so two engines of one `Mermaid` never share a cached layout value, as
   `HostLayoutEngineTests.TwoEnginesOfOneInstanceNeverShareALayout` shows.
6. **The limits hold.** `MaxNodesAfterLayout` counts the graph's nodes and groups and the root before the call. The
   engine's token is the render's, linked to a source that is cancelled at `RenderDeadline`, and a cancellation by the
   deadline becomes `MermaidResourceLimitException`. The deadline is checked again after the call. An engine that
   writes a value that is not finite, or adds or removes nodes, groups or edges, is refused with
   `InvalidOperationException` naming it. Reversing any of these opens the render to an engine that ignores them.

`HostLayoutEngineTests` holds them with `GridLayoutEngine`, an engine of the tests that places nodes on a grid.

The package `SplashTheMusical.Layout.Sugiyama` is the first engine of this kind that STM ships. `SugiyamaLayoutEngine`
answers to `sugiyama` and maps the graph to `HierarchicalLayout.Compute` of Mermaider's `Sugiyama` package. Its README
lists what the mapping drops: a group's own direction, the `SameRank` pairs, room for head and tail labels, and the
padding and title height of each group apart from the largest.


## How ELK routes are drawn

STM ports mermaid's ELK glue, `packages/mermaid/src/rendering-util/layout-algorithms/elk/render.ts` at `mermaid@12.3.0`,
as `FlowchartElk`. The glue is mermaid's MIT code, and the port follows it function by function.

- **Input.** `buildElkGraphFromLayoutData`: `createRootElkGraph` with `resolveElkPreset`, `addSubGraphs`,
  `addVertices`, `addEdgesToElkGraph` with `terminalElkLabels`, `configureSubgraphNodes`,
  `configureCrossHierarchyEdges`, `setIncludeChildrenPolicy`, `reverseSubgraphFeedbackEdges` from
  `subgraphFeedbackEdges.ts`, `orderEdgesByNesting` from `nestedEdgeOrder.ts`, and `applyCyclicEntryConstraint`. Group
  labels are measured unwrapped, as `measureLayout` asks. `ElkInputTests` compares the input STM builds with the input
  lines of every recording but the hand-drawn ones. A label's text is the db's, which `encodeEntities` and
  `sanitizeText` give it, and an edge label's line breaks are line feeds, as `buildEdgeData` makes them.
- **Nodes.** `applyElkLayoutResult` and `applyElkNodePositions`, with `evenGroupFrames`, and `orderNodesForElkPaint`.
- **Edges.** `applyElkEdgeLayout`. A route is the first section's start, bends and end, offset to the root by
  `calcOffset`, and reversed back for an edge `reverseSubgraphFeedbackEdges` turned. `alignDegenerateNodeToAnchor` moves
  a small node onto its line. The node centres are added at both ends unless the shape is `rect33`, then
  `sanitizeElkEdgePoints` clips them at the node borders, because the paint step skips the intersect. Then
  `ensureEndMarkerSegmentLength` and `ensureStartMarkerSegmentLength` keep room for the markers. The curve is
  `rounded`, which `insertEdge` draws with `generateRoundedPath`. That is STM's `RoundedPath` in
  `src/SplashTheMusical.Layout/Paths`. An edge without sections, from `elk.box` or `elk.rectpacking`, is a straight line
  between the node centres with a `linear` curve.
- **Labels.** The centre label goes where ELK put it. `straightenEdgeTerminals` removes a step of up to 16 at either
  end of a route that turns within 30 of the node, and `projectLabelOntoStraightenedRun` moves the label with the run. Then
  `followMovedEndpoints`, `slideTerminalLabelsOffFrames`, `putTerminalLabelsOnTheirSide` and
  `separateOppositeEdgeLabels` place the end labels.
- **After paint.** `applyElkLineJumps` from `lineHops.ts` draws the hops where `config.elk.lineHops` asks.

The renderers draw the result through `FlowchartRenderer` as they draw dagre's. Only the points and the curve differ.

The output side is `FlowchartElk.Draw` in `src/SplashTheMusical/Diagrams/Flowchart/FlowchartElkOutput.cs`, and the
line jumps are `LineJumps` in `src/SplashTheMusical.Layout/Paths`. `Draw` reads an `ElkResult`: each node's box
relative to its parent, and each edge's first section with its labels' boxes in the order of the edge's labels. An edge
with no points has no sections. It paints through the dagre renderer's `InsertCluster`, `NodeDrawing` and
`SkipIntersectEdge`. `FlowchartModule.LayoutFromElk` takes the function that lays out the `ElkGraph`, and
`FlowchartModule.Layout` gives it the `IElkLayoutEngine`. A terminal label's centre is kept in `FlowEdge.TerminalLabelCenters`, because no
renderer of STM draws terminal labels yet.

`ElkDrawingTests` in `tests/SplashTheMusical.Conformance` draws every flowchart recording from ELK's recorded result
through `Draw`, the ceiling of an engine that reproduces ELK. When the glue was written, 771
of the 837 recordings (92.1%) passed L0 to L3 and 750 (89.6%) passed L4, against 164 (19.6%) and 124 (14.8%) with the
dagre port. Every miss is a renderer bug or a cause outside layout: the hand-drawn look, which the plan holds to L2;
cases whose ELK input differs under its issue; L1 bugs of the parser; and SVG labels, icons and themed shapes that the
dagre port draws the same way. `STM_ELK_SVG_DIR` writes the SVGs, which `raster.mjs` scores with `STM_RASTER_CASES`
set to the recordings.
