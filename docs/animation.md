# Animated diagrams

The design for ipjohnson/SplashTheMusical#414. Of its [rollout](#rollout), the first step, mermaid.js parity, is built,
and so is the model: `MermaidDocument.Animation`, read by `AnimationReader` in `src/SplashTheMusical/Animations`, which
expands the basic syntax into tracks and marks, and `stm animate`. The stylesheet output is built for flowcharts,
sequence diagrams, and the class, ER and requirement diagrams of [other graph types](#other-graph-types), by
`AnimationStylesheet`. So is the layered attribute output: `Mermaid.Render`, whose `RenderedSvg`
holds an `AnimatedSvg` with its `FrameAt` and `FrameAtStep`, and `stm render --animated`. The browser's host controls are built in the
documentation site: `site/.vitepress/theme/animation/controller.js`, which `tools/site/animation.test.mjs` tests,
plays, pauses and steps the stylesheet output, and the site's [animation guide](../site/guide/animation.md) and
playground show it with a control bar. The [state actions](#state-actions) `mark`, `badge`, `count` and `fill` of
ipjohnson/SplashTheMusical#502 are built for every type that animates by `AnimationStates` and `StateDrawing`, and
so are the [attention actions](#attention-actions) `focus`, `callout`, `group` and `because` of
ipjohnson/SplashTheMusical#501, by `FocusLowering` and `AttentionDrawing`, the [failure actions](#failure-actions)
`hang`, `fail`, `cut`, `restore`, `cascade`, `retry`, `scale`, `recover` and `ghost` of ipjohnson/SplashTheMusical#503,
the [message actions](#message-actions) of ipjohnson/SplashTheMusical#504, by `AnimationMessages` and
`MessageDrawing`, the [endings](#endings) of ipjohnson/SplashTheMusical#506, by `AnimationReader` and
`AnimationEndings`, and the [sequence actions](#sequence-actions) `play` and `note` of ipjohnson/SplashTheMusical#512,
with ZenUML diagrams and the notes and activations of a sequence diagram as targets. State diagrams animate too, with
the [state diagram](#state-diagrams) actions `run` and `try` of ipjohnson/SplashTheMusical#511, and every action and
highlight the flowchart has. So do [block, use case and agentflow diagrams](#block-use-case-and-agentflow-diagrams), of
ipjohnson/SplashTheMusical#513, and [architecture and C4 diagrams](#architecture-and-c4-diagrams), of
ipjohnson/SplashTheMusical#514, where a C4 dynamic diagram plays its numbered relations in order. So do the
[gantt charts, timelines and journeys](#gantt-charts-timelines-and-journeys) of ipjohnson/SplashTheMusical#515, with a
gantt's `sweep`, and the [git graphs](#git-graphs) of the same issue, whose commits land in order. So do the
[kanban boards, mindmaps and tree views](#kanban-boards-mindmaps-and-tree-views) of ipjohnson/SplashTheMusical#516,
with a board's `move` and a tree's `expand`. So do the
[XY, pie, radar and quadrant charts](#xy-pie-radar-and-quadrant-charts) of ipjohnson/SplashTheMusical#517, with an XY
chart's `set`, and the [treemaps, Venn diagrams, packets and sankeys](#treemaps-venn-diagrams-packets-and-sankeys) of
the same issue, with `trace` and the lit region of a Venn overlap. So do the
[Ishikawa diagrams, Cynefin diagrams, Wardley maps and swimlanes](#ishikawa-diagrams-cynefin-diagrams-wardley-maps-and-swimlanes)
of ipjohnson/SplashTheMusical#518, and so do its
[railroad and event modeling diagrams](#railroad-and-event-modeling-diagrams). Its
[reversible decisions](#reversible-decisions) were taken without a user of the feature to ask, and each says what
reversing it costs.

An agent or a person writes one Mermaid source with an `animation:` block. A browser plays it as SVG with CSS
animation. STM's Flutter viewer plays it in Flutter, where `flutter_svg` draws no CSS and no animation, and AgentDriver
uses that viewer. mermaid.js draws the same source as the finished, still diagram.

AgentDriver's first use is a request-flow diagram in a chat, which the person starts, pauses and steps through with a
caption for each step. So steps are part of the model, and every output can be paused, sought and stepped by its host.

## What a host and an author get

- An author animates a diagram with one word, such as `animation: build`, and the diagram reveals itself in its
  natural order, one step per position.
- An author who wants a sequence writes a list of steps, each a set of actions that run together, with no times and
  an optional label.
- An author who wants exact control writes tracks: a target, a property, and keyframes or a span with times and
  easing. Marks between the tracks give it steps.
- An author who has several outcomes writes the steps they share and an ending per outcome. A host offers the endings
  as a choice.
- `stm animate --expand` prints the tracks and marks any basic form becomes, so an author can start with a word and
  edit the result.
- An agent that has the `SplashTheMusical` package finds the skill `skills/splashthemusical-animate/SKILL.md` in it,
  which says which action tells which story, how to name targets and which YAML values need quotes. Its source is
  `src/SplashTheMusical/skills/splashthemusical-animate/SKILL.md`. A change that adds a preset or an action adds its
  row to the skill's tables.
- Every form resolves to a list of steps, each with a begin, an end and a label, which a host shows as "Step 3 of 6"
  with previous and next buttons.
- A diagram plays as soon as it is shown. After its last step it holds the final state for a rest, returns to the
  start of its loop without a fade and plays again. Leading steps that only reveal the diagram play once as an intro.
  `loop: false` plays it once, and a host that wants a still start sets `AnimationOptions.Autoplay = false`.
- A viewer who asks for reduced motion can still step through the diagram. Each step shows its highlights and its end
  state, with no motion.
- A screen reader reads the step labels in order after the author's `accDescr`, and skips the travel dots. A printed
  page shows the frame at the last step's end.
- The stylesheet output plays the animation with scoped CSS, and carries its steps in the SVG, so a browser host needs
  no second document.
- The attribute output gives a Flutter host a base SVG, layers of the animated elements and a JSON manifest with the
  steps. The Dart player of STM's Flutter viewer animates them through a controller the host drives. A host without
  the player draws the final state.
- A mistake in the block is a typed problem with its code, its place in the frontmatter and a suggestion. It drops
  only the part it is in.
- mermaid.js, GitHub and every other Mermaid renderer ignore the block and draw the final state.
- A diagram type gets animation without code of its own, beyond saying what its natural order is.

## Decision summary

| Question | Decision |
|---|---|
| Where the animation is written | A top-level `animation:` key of the frontmatter |
| How many syntaxes | Two, basic and advanced, which compile to one model |
| How basic relates to advanced | Basic expands to advanced exactly, and `stm animate --expand` prints the expansion |
| What the players read | Only the resolved model: tracks with absolute times, and steps with their labels |
| What a host steps through | The resolved steps. Basic forms give them, and marks give them to tracks |
| How a diagram starts | Playing, unless the host sets `AnimationOptions.Autoplay = false`, which starts it paused at its final state |
| Whether it repeats | Unless the source says `loop: false`: it holds the final state for `hold`, returns to the end of its intro without a fade and plays again |
| What a loop repeats | The steps after the intro: the leading steps that only `show` and have no label, or the block's `intro` |
| Who repeats it | The host's player, from the `metadata` element or the manifest. The stylesheet output alone plays the cycle once |
| What reduced motion does | Steps without motion: each step jumps to its end state with its highlights |
| Which properties can be animated | Only those CSS and a Flutter `CustomPainter` both draw the same way |
| How the browser plays it | Scoped `@keyframes` in the stylesheet output, with the steps in a `metadata` element |
| How Flutter plays it | Static SVG layers and a JSON manifest, played by a Dart player through a controller the host drives |
| Where the Dart player lives | In STM, in the Flutter viewer's pub package `splash_the_musical_viewer`, which [viewers.md](viewers.md) describes. AgentDriver builds its control bars against its controller |
| How problems are reported | `DiagramAnimation.Problems` on the parsed document, each typed, and a copy in `RenderOptions.Diagnostics` |
| What holds the two players to each other | `FrameAt(t)`, STM's still frame of the diagram at time `t`, and `FrameAtStep(n)` |
| What mermaid.js draws | The final state |
| What an ending is | A whole animation: the shared steps followed by its own. The SVG plays the first, or the one `AnimationOptions.Ending` names |

## What mermaid.js has today

mermaid.js 12.3.0, the oracle's pin, animates flowchart edges in three ways. They are the only animation syntax
Mermaid has. Nodes, sequence diagrams and the other types have none.

| Source | What mermaid.js draws |
|---|---|
| `e1@{ animate: true }`, `e1@{ animation: fast }` or `slow` | The class `edge-animation-fast` or `edge-animation-slow` on the edge path, which the stylesheet animates with `@keyframes dash` (`edges.js`, lines 901 to 963 at the tag) |
| A `classDef` with an `animation` declaration, as in `corpus/flowchart/docs-flowchart-089.mmd` | The declaration in the class's rule, and in the `style` of each edge of the class |
| `e1@{ step: 1 }`, with `flowchart.stepDuration` and `flowchart.stepNumbers` | A dot moved along the edge with SMIL's `animateMotion`, a highlight while it moves, an optional badge with the number, and a `prefers-reduced-motion` rule (`rendering-util/rendering-elements/edgeStepAnimation.ts`) |

STM parses, writes and draws all three, as the rollout's first step made it:

- `FlowchartData` gives an edge its `AnimationClass` and its `FlowEdgeStep`, and `FlowchartDagre.InsertEdge` puts the
  class on the path and the step's timing and colour on the edge's drawing.
- `CssDeclaration.FromSource` takes `animation` only as the name of one of the stylesheet's own `@keyframes`,
  `MermaidStylesheet.KeyframeNames`, with at most a duration, a timing keyword and an iteration count. It writes the
  longhands in Chromium's order, so no text of the source reaches the stylesheet.
- `FlowchartRenderer` writes each step edge's highlight and dot after its path, and the badges of a `g.root` in a
  `g.edge-step-badges` after its nodes. `FlowchartStepBadges` places the badges as `chooseBadgePosition` does, sampling
  the drawn path with `PathSampler` where mermaid.js calls `getTotalLength`. The reduced-motion rule is a
  `CssReducedMotionRule` of the stylesheet, because the SVG writer writes one `style` element.
- `SvgValues` takes `animateMotion` and `animateTransform`, and `attributeName` only with the value `transform`.
- The attribute output plays nothing. It leaves out the dots and highlights, which the still diagram parks at
  `scale(0)`, and keeps the badges.

The facts record the animation: each edge path's `edge-animation-*` classes, the animation the path plays and the one
each `classDef` rule gives, each step edge's dot and highlight with their SMIL timing, the reduced-motion rule, and each
badge, with its box. `EdgeAnimationTests` in `tests/SplashTheMusical.Conformance` holds the cases that use them and
fails on a drawing that animates otherwise.

This design reads mermaid's three as basic actions: `step: N` is a `travel` in step `N`, and `animate` or `animation`
is a `flow` for the whole cycle. The stylesheet output keeps drawing them as mermaid.js does, playing on load, because
that is what mermaid.js draws.

`Mermaid.Render` plays them in the layers and the manifest of `RenderedSvg.Animation`, with or without an `animation:`
block, so a Flutter host moves them as a browser does. mermaid 13 draws `animate` and `animation` as SMIL on `stroke-dashoffset`, and
reading the source into the model keeps the Flutter path the same whichever form mermaid.js writes.
`FlowchartEdgeAnimations` reads each edge the layout drew, and `EdgeAnimations.With` adds its tracks to the document's
animation. The parsed document's `Animation` and the stylesheet output are unchanged.

| Source | Track |
|---|---|
| `animate` or `animation: fast` | `dash` of `[9, 5]` from offset 900 at 0 to the end of the cycle, `linear`, at 900 units in 20 s rounded to whole patterns |
| `animation: slow` | The same at 900 units in 50 s |
| A `classDef`, `style` or `linkStyle` `animation` of the `dash` keyframes | `dash` of the path's pattern from its offset, at the offset over the animation's duration, which is the speed the keyframes take the offset to 0 at |
| `step: N` | `travel` from the start of step `N` for one `flowchart.stepDuration`, `linear`, with a dot of radius 4 and a highlight of width 4 and opacity 0.6 until the step's end, as `insertEdgeStepDot` draws them |

The path's style outranks the `edge-animation-*` class for the offset and the animation, and the class's `!important`
`9,5` outranks the style's pattern, as the cascade does. Dashes a browser does not move are no track: a path without a
dash pattern or offset, an animation of other keyframes or of no duration. A flow is linear for the whole cycle, so it
does not read the animation's timing function or iteration count. A step's badges are drawn in the still, so the
layers keep them.

Without a block, the cycle is mermaid.js's cycle of steps, the highest step times `stepDuration`, or else the longest
animation of the flows. Its steps are mermaid.js's, each labelled as a `travel` of its first edge is, or one step for
flows alone, and it loops with no hold, as mermaid.js's animations repeat. With a block, the cycle is the longer of the
block's and the cycle of steps, and the steps, `loop`, `hold` and `intro` are the block's, with a last step "Step n"
when the cycle of steps runs past them. A track of the block replaces an edge's track of the same property that names
the edge, as a track replaces what a basic form gave. Edge animations that would pass `MaxAnimationTracks`,
`MaxAnimationKeyframes` or `MaxAnimationDuration` are left out with a warning in `RenderOptions.Diagnostics`.

## Where the animation is written

```yaml
---
title: Request path
animation: build
---
flowchart LR
  Client e1@--> API
  API e2@--> Cache
  Cache e3@-->|miss| DB
```

mermaid.js's `extractFrontMatter` keeps `title`, `displayMode` and `config` and drops every other key without an
error. So mermaid.js draws the diagram above as if the block were not there. STM's `PreambleParser` drops other keys
too today, and gets an `Animation` field on the document.

The block plays on [a matrix](enhanced-diagrams.md#its-animation) too, when a flowchart's source asks for one. A node's action
plays on the names of its row and its column, an edge's on its cell, and a dot is a highlight of the cell.

A key under `config:` was not chosen, because mermaid.js validates the config and copies it into every diagram's
settings. A key in `@{ }` was not chosen, because only flowchart nodes and edges have `@{ }`.

## Basic syntax

### Presets

A preset is a whole story: what is on screen at the start, the order, the actions each step combines, each step's
caption and what loops. Its name says what the viewer learns, and each diagram type tells it with its own actions. A
preset is one word, or a map with `preset` and its options.

The five stories answer five questions. `walk`, `build` and `tour` have steps, which a host shows as "Step 3 of 6".
`point` and `flow` are standing effects, as [highlights](#highlights) are: `point` has no steps, and `flow` plays as
one step.

| Preset | The viewer's question | Steps | What plays |
|---|---|---|---|
| `walk` | What happens, in order? | Yes | One hop per step, in the order things happen. On a type with links, the diagram appears as the request reaches it: a dot travels each link in the order the source declares them, a link waiting until its source is on screen, and the link and the node it reaches appear with it. With `reveal: false` the whole diagram is on screen and only the dots run. On a sequence or ZenUML diagram and a C4 dynamic diagram, each message or numbered relation draws from its sender to its receiver, with the notes and activations that come with it. On a state diagram, a `run` of each transition. On a gantt chart, a `sweep` through the plan. On a git graph, each commit lands, the arrows into it drawing first. On a timeline and a journey, each period or task arrives, as `build` shows it. On a mockup, a person fills the screen in, as [docs/mockup.md](mockup.md#a-walk) gives. |
| `build` | What is it made of? | Yes | Starts empty and shows each element in the diagram's natural order. On a mindmap, each level's edges draw from their parents as its nodes appear. On a pie, the slices and the legend start empty, and each slice slides in from `AnimationReader.ShowSlide`, 40 units, out along the middle of its arc as it fades in, with its legend entry fading in beside it. |
| `tour` | What is each part? | Yes | Visits the parts of the diagram in natural order. In each step the part is lit and raised, the rest of the diagram dims, and the caption is the part's label. The focus ends with the last step, so the final state is the whole diagram undimmed. On a pie, a slice is pulled out along the middle of its arc in place of being raised, held there for its step, and slides back as the next one comes out. Its legend entry stays lit and moves towards the pie, and the other entries dim with their slices. |
| `point` | Where should I look? | No | A standing highlight on what the block names with `only` or `path`, or else on what the type's data picks, which its module's `DiagramModuleBase.Point` gives: a journey's lowest-scored task as `fail`, a kanban board's busiest column, a mindmap's or a tree view's root, a chart's biggest entry, a treemap's biggest tiles, a Venn diagram's labelled overlaps or else its biggest sets, a packet's widest fields and a sankey diagram's biggest flows. On a pie, the biggest slice and its legend entry move out and back together, and nothing rings the slice. A type without data, such as a flowchart or a sequence diagram, has nothing to pick, so there the author names the target, as [point's targets](#points-targets) gives it. |
| `flow` | Which way does it move? | One | Shows the whole diagram and marches dashes along every edge for the whole cycle. On a Wardley map, along its longest chain of links, which its module's `DiagramModuleBase.FlowPath` gives. |

`auto` plays the one of `walk`, `build`, `point` and `flow` that fits the diagram's type, as [auto](#auto) gives it. `animation: true` is `animation: auto`.

```yaml
animation:
  preset: walk
  path: [Client, API, Cache, DB]
  stepDuration: 0.6s
```

| Option | Meaning | Default |
|---|---|---|
| `path` | A [route](#targets), such as `Client -> API -> DB`, or a list of names, such as `[Client, API]`. The preset runs only along the links between consecutive nodes of the route, and a hop with only a link the other way runs it as the reply. `point` lights the route. | The whole diagram |
| `only` | Targets the preset is limited to. `point` rings or lights them. | The whole diagram |
| `from` | The node natural order starts from. Not of `point`. | The diagram's roots |
| `reveal` | Whether `walk` shows each link and the node it reaches as its dot arrives. With `false` the whole diagram is on screen from the start and each step only travels its link, and on a sequence or ZenUML diagram a dot runs along each message in place of drawing it. It applies to `walk` on a type with links and on a sequence or ZenUML diagram, and reports `OptionNotApplicable` elsewhere. | `true` |
| `then` | On a mockup's `walk`, a state of its `states` that a step after the press crossfades to, as [docs/mockup.md](mockup.md#a-walk) gives. `OptionNotApplicable` on another preset or type. | No step |
| `pointer` | On a mockup's `walk`, whether a pointer moves to each control. `false` moves the focus with the Tab key and presses with Enter. `OptionNotApplicable` on another preset or type. | `true` |
| `pace` | On a mockup's `walk`, a factor above 0 on every time of the walk, as [docs/mockup.md](mockup.md#pace) times it. `OptionNotApplicable` on another preset or type. | `1` |
| `as` | The role of what `point` lights: `ok`, `fail`, `warn` or `info`. Only of `point`. A point lights no role on a pie's slice, so on a point that lights only slices it is an `OptionNotApplicable` problem. | The pick's role, else `info` |
| `stepDuration` | The time of one step. | `1s` |
| `loop` | Whether the cycle repeats, from the end of the intro. | `true` |
| `hold` | The time the final state stays before a loop repeats. | One step |
| `intro` | The end of the steps that play once, before the ones a loop repeats: the end of a step before the last, or `0s` for none. | The end of the leading steps that only `show` and have no label |

A preset's expansion keeps one step per position of the natural order. Each step's label is the default label of its
actions, given under [step labels](#step-labels). In steps, the presets are:

| Preset | Its steps | With `path` |
|---|---|---|
| `walk` | `show` of the source of the first edge in [walk order](#natural-order), then per edge in walk order a `travel` of it with a `show` of each of its ends not on screen yet and of the edge. Edges without an id are named `A-->B`, so parallel ones travel together. A group shows with its first member. A node no edge touches is visible from the start, and so is a group with such a member. With `reveal: false`, `travel` of each edge in walk order and nothing else. On a sequence or ZenUML diagram, `play` of each position's message with `show` of its notes and activations, or with `reveal: false` `travel` of each position's message. On a C4 dynamic diagram, `play` of each relation in source order. On a git graph, `play` of each position's commit. On a state diagram, a `run` of each transition in source order. On a gantt chart, a `sweep` per position, each to the start of the next position's tasks and the last to the plan's end. On a timeline and a journey, `show` of each position's elements | `show` of the route's first node, then per hop a `travel` of its edges with a `show` of the node it reaches, when it is not on screen yet, and of the edges. A reply hop runs backwards. With `reveal: false`, `travel` of the edges between each two nodes of the route. On a sequence, ZenUML or C4 dynamic diagram and a git graph, `play` of the links between each two nodes or participants, or `travel` of them on a sequence or ZenUML diagram with `reveal: false`. On a state diagram, a `run` of each transition of the route |
| `build` | `show` of each position's elements. On a mindmap, `show` of each level's nodes and `draw` of the edges into them | `show` of the route's first node, then of each next node with the edges to it. On a sequence diagram, `show` of the messages between each two participants of the route |
| `tour` | `focus` and `highlight` of each [part](#the-parts-of-a-tour) | `focus` and `highlight` of each node of the route, or on a sequence or ZenUML diagram of the messages between each two participants |
| `point` | No steps, and the highlights the type's data picks, or the ones `only` names | No steps, and a `path` highlight of the route |
| `flow` | One step, `flow` of every edge, or on a Wardley map of the edges of its longest chain of links | One step, `flow` of the route's edges |

On a graph, `walk` is the written steps of the request as it happens. This flowchart:

```yaml
---
animation: walk
---
flowchart LR
  Client[Browser] e1@-->|POST /login| API[API gateway]
  API e2@-->|check password| Auth[Auth service]
  Auth e3@-->|SELECT user| DB[(Users DB)]
  DB e4@-.->|user row| Auth
  Auth e5@-.->|token| API
  API e6@-.->|200 OK| Client
```

expands as these steps do:

```yaml
animation:
  steps:
    - show: [Client]
    - travel: e1
      show: [API, e1]
    - travel: e2
      show: [Auth, e2]
    - travel: e3
      show: [DB, e3]
    - travel: e4
      show: [e4]
    - travel: e5
      show: [e5]
    - travel: e6
      show: [e6]
```

The first step only shows and has no label, so it is the [intro](#steps), and a loop starts each pass with the Browser
on screen and the rest hidden. Each later step's caption is its link's label.

`only` leaves out the elements it does not name, and each step it leaves empty. A preset that is left no step, by the
type or by `path`, `only` or `from`, is an `OptionNotApplicable` [problem](#problems) at the preset, and the block
animates nothing. `from` applies to `build` and `tour` on a graph, and to `walk` on a git graph, and only without
`path`. `auto` takes the options as the preset it plays does.

#### Point's targets

`point` answers "where should I look?". On a type with data it picks its target itself. On a flowchart, a sequence
diagram and the other types without data, the author names the target with `only` or `path`, and `as` gives its role:

```yaml
animation:
  preset: point
  only: [Orders DB]
  as: fail
```

```yaml
animation:
  preset: point
  path: Balancer -> API 1 -> Orders DB
  as: warn
```

| Option | What `point` does with it |
|---|---|
| `only` | Each target that names a node, a subgraph or a participant is ringed and breathes, as the [highlight](#highlights) `node` draws it. Each that names a link, or is a route, is lit with a sheen, as the highlight `path` draws it. A target that names both kinds, such as a class, takes both |
| `path` | The route's links are lit with a sheen running along them, as the highlight `path` draws it. A list of names lights a route per hop it links |
| `as` | The role of each, `ok`, `fail`, `warn` or `info`. On a type with data it replaces the role of the pick, such as a journey's `fail`. A point lights no role on a pie's slice, so `as` on a point that lights only slices is an `OptionNotApplicable` problem |

`only` and `path` replace the pick on a type with data, and a block may give both. The highlights are the ones of
[highlights](#highlights), so they loop over `AnimationReader.HighlightLoop` without a hold, and the one step of the
animation takes its caption from them: the ringed nodes' labels, or "from → to" of the route. `from` does not apply,
because a point has no order. `as` applies only to `point`, and to an `auto` that plays it.

`point` without `only` or `path` on a type with nothing to pick is an `OptionNotApplicable` problem that says to name a
target, and the block animates nothing.

#### The parts of a tour

Each step of a `tour` is a `focus` and a `highlight` of the same part:

```yaml
animation:
  steps:
    - focus: Balancer
      highlight: Balancer
    - focus: [API 1, API 2]
      highlight: [API 1, API 2]
```

| Type | A part |
|---|---|
| A graph type, a mindmap, a tree view, a sankey | The nodes of one position of the natural order |
| Sequence, ZenUML | One message, lit with its two participants |
| Kanban | One column with its cards |
| A chart, a treemap, a Venn diagram, a packet | One entry: a bar, a slice, a curve, a point, a tile, a set or a field |
| Gantt, timeline, journey | One task or period |
| The other types | One position of the natural order |

A focus lights the ends of a message and the edges between two lit nodes, as [attention actions](#attention-actions)
give it, and on a mindmap or a tree view it keeps the subtree of a lit node lit. A position without a node, such as a
Cynefin diagram's transition, is a part as a whole, and one of only edges between the nodes of other parts, which
`from` can leave, is no part. With `path`, the parts are the nodes of the route in order, or on a
sequence or ZenUML diagram the messages between each two participants. `from` and `only` apply as they do to `build`.

The frame at the end of each step but the last shows its part lit and the rest at `FocusLowering.Dimmed`. The last
step's focus ends `FocusLowering.Fade` before the step's end, or at its half when the step is shorter than two fades,
so the dim has faded out by the end of the last step. The frame there, which is the final state a loop holds, is the
whole diagram at full opacity, with the last part still raised.

### Auto

`auto` plays exactly one of `walk`, `build`, `point` and `flow`, picked by the diagram's type, so an author animates a
diagram with one word and gets the story that fits it. Anything `auto` plays can also be asked for by name:
`stm animate --expand` prints the same tracks and marks for `auto` as for the preset it picks.

| Type | `auto` picks |
|---|---|
| Flowchart, block, use case, agentflow, architecture, C4, swimlane | `walk` |
| Sequence, ZenUML, C4 dynamic | `walk` |
| State | `walk` |
| Gantt, git graph | `walk` |
| Timeline | `walk` |
| Class, ER, requirement, the tables of a SQL file | `build` |
| Mindmap, tree view | `build` |
| Ishikawa, Cynefin, railroad, event modeling | `build` |
| Pie, XY, radar, quadrant, treemap, Venn, packet, kanban, journey | `point` |
| Sankey | `flow` of every flow |
| Wardley map | `flow` along the longest chain of links |
| OpenAPI, AsyncAPI, JSON Schema, Avro, GraphQL, Protobuf, XML Schema, WSDL, data documents | `tour` of the levels: the top level, then a `drill` into each of its rows that opens a level |

`auto` picks `tour` only on a type drawn one level at a time, such as an OpenAPI spec, whose levels have no other order. When the preset it picks has nothing to play on the diagram, `auto` plays `build`: a
flowchart without edges builds, and so does an XY chart without bars. The problems of the preset it did not play, such
as a `from` that `walk` does not take, are not reported. With `path`, `auto` runs its preset along that route.

A diagram module names its auto through `DiagramModuleBase.Auto`, which answers with one of the presets' names and
nothing else. What `point` rings comes from `DiagramModuleBase.Point`, apart from the auto, so `point` on a mindmap rings the root
while `auto` builds it. The route `flow` runs along comes from `DiagramModuleBase.FlowPath`.

A Wardley map's longest chain starts at a root, a node no edge enters, or at the first node no pass from the roots
reaches. A depth-first pass from each start leaves out each edge back to a node the pass is still in, so the chain
visits each node once. Of the longest chains, the one with the earliest start and then the earliest declared edges is
taken. A map without links flows nothing, so its `auto` builds.

### Natural order

A preset's order comes from the document model, not the layout. So the expansion is the same under the dagre port and
the layered engine, and `stm animate --expand` needs no layout.

| Type | Natural order |
|---|---|
| Flowchart, state, architecture, C4, class, ER, requirement, block, use case, agentflow | Breadth first from the roots, a root being a node no edge enters, in declaration order. Nodes a breadth-first pass does not reach start a pass from the first of them in declaration order, after the positions of the passes before it. An edge comes in the step after its source. A subgraph, composite state, composite block, system boundary, flow, architecture group or C4 boundary comes with its first child. A pass follows a composite state to each of its regions and to its own start state, so a composite comes with the transition that enters it and its start state after it. |
| Sequence, ZenUML | Participants are visible from the start and are no step. Each message is a step, in the order the messages happen, with the notes and activations that come with it: those after it in the source and before the next message, and those before every message with the first. A ZenUML diagram's messages are its calls, creations and returns, a call's implicit return after its block, and its activations are the occurrences its calls and creations start. |
| Git graph | Each commit is a position, in the order it lands, with the arrows into it and the branches it is the first commit of. With `from`, the commits before it and their branches are visible from the start, and so is a branch without commits. |
| Gantt | Tasks by start, those that start together in one position, then in the db's order. Sections come with their first task. |
| Timeline, journey | Periods or tasks in the order they are drawn, one per position. Sections come with their first period or task. |
| XY, pie, radar, quadrant chart | Entries in source order, one per position: an XY chart's bars and line plots in the order of the plots, a pie's slices, a radar's curves and a quadrant chart's points. Titles, axes, legends and quadrants are no target, so they are visible from the start, except a pie's legend entries, which follow their slices. |
| Kanban | Cards column by column, one per position. A column comes with its first card, or alone when it has none. |
| Mindmap, tree view | The root, or the node `from` names, then each level below it, a node with the edge into it. `build` shows a level's nodes and draws a mindmap's edges into them from their parents, as `expand` grows a level. A tree view's rows have no edges and fade in. |
| Treemap | Tiles in source order, one per position. A section comes with its first tile. |
| Venn | Each `set` and `union` statement in source order, one per position. An overlap venn.js adds for a union of three sets or more comes with that union. |
| Packet | Fields in source order, one per position. |
| Sankey | As a graph's: breadth first from the nodes no flow enters, a flow in the step after its source. |
| Ishikawa | The effect, or the cause `from` names, then each of its causes in source order, each in one position with every cause below it. |
| Cynefin | The domains are visible from the start. The items of each domain in one position, in the order the source first gives the domains, then each transition in a position of its own. |
| Wardley map, swimlane | As a flowchart's, breadth first from the nodes no link enters. A Wardley map's `evolve` comes in the step after its component. A lane comes with its first node. |
| Railroad | Each rule in source order, in one position with its boxes. |
| Event modeling | Each frame in source order, the order the diagram places them from the left. A frame comes with the relations into it, and a lane with its first frame. |

A preset counts one step per position in this order, so elements at the same position run together. `walk` is the
exception on graphs: it takes the edges in the order the source declares them, because an author writes a request
path in the order it happens, and breadth first would run a request and its response in one step. An edge waits until
its source is on screen, because a flowchart with subgraphs declares each subgraph's edges before the edges between
them. So walk order is: the first edge in source order whose source is on screen, else the first whose source no edge
enters, else the first left. An edge puts its ends on screen, and each end the groups it is a member of. When each edge in
source order leaves a node already on screen, walk order is source order. `only` takes its edges first, and the order is
of the edges it keeps. A `path` keeps its own order.

A diagram module gives its natural order through `DiagramModuleBase.NaturalOrder`, as `AnimationOrder.Graph`,
`AnimationOrder.Messages` and `AnimationOrder.Landing` build it, so a type adds its order without a change to the expansion.

### Steps

Steps give the order without times. Each step is a time slot, and its actions run together.

```yaml
animation:
  stepDuration: 0.8s
  steps:
    - show: [Client]
    - show: [API, e1]
      travel: e1
      label: POST /login
    - highlight: Cache
      travel: e2
    - flow: [e3]
```

| Action | What it does |
|---|---|
| `show` | Fades the targets in. Targets that no `show` names are visible from the start. A pie's slice also slides in from outside along the middle of its arc. |
| `hide` | Fades the targets out. A pie's slice also slides out along the middle of its arc. |
| `highlight` | Pulses the targets' outline, and keeps the outline raised until the next step begins. A pie's slice pulses out along the middle of its arc in place of the outline, and stays out until the next step begins. |
| `travel` | Runs a dot along the target edges, with the edge highlighted from the step's begin until the next step begins. |
| `flow` | Marches dashes along the target edges from this step to the end of the cycle. |
| `mark` | Gives each target a role, `ok`, `fail`, `warn` or `info`, until a `clear` or another `mark`. A node or participant gets a ring and the role's glyph, an edge or a message the role's colour. A pie's slice takes no role and draws no ring: it is pulled out along the middle of its arc for the step. |
| `badge` | Pins a short text above the target nodes or participants until a `clear` or another `badge`. |
| `count` | Rolls a number below the target nodes or participants to a new value, through the values between. |
| `fill` | Fills or drains a meter of slots below the target nodes or participants, one slot at a time. |
| `clear` | Removes the targets' mark, badge, count and meter. |
| `hang`, `fail`, `cut`, `restore`, `cascade`, `retry`, `scale`, `recover`, `ghost` | The [failure actions](#failure-actions): a node waits, fails, scales out or comes back, a link breaks or is restored, a failure spreads, attempts are retried, and a target fades as planned or missing. |
| `focus` | Dims every element the focus does not light until the step ends. `close: true` also moves the view in, and `focus: all` lifts every focus. |
| `callout` | Puts a short text clear of the diagram, with a leader line to a node, an edge or a message, until the step ends. |
| `group` | Draws a labelled outline around nodes or participants the diagram does not group, until the step ends. |
| `because` | Draws a curved line from one node or participant to another that no link joins, with its reason beside the bend, until the step ends. |
| `ping` | Runs a request along the target links in the first half of the step and its reply back in the second. |
| `stream` | Runs a continuous flow of tokens along the target links for the step, or for the whole animation. |
| `draw` | Draws the target links from their source, their arrowheads landing on arrival. They are hidden until then. |
| `erase` | Takes the target links back to their source and hides them. |
| `run`, `try` | On a state diagram, the [state diagram](#state-diagrams) actions: the machine follows a route of transitions, or refuses one. |
| `play` | Draws the target links one after another, each from its sender to its receiver, as [sequence actions](#sequence-actions) says, or lands a git graph's commits, as [git graphs](#git-graphs) says. |
| `note` | Brackets a span of sequence messages or gantt tasks beside the diagram, or of timeline periods or journey tasks under it, or of a git graph's commits under or beside it, with what it costs or means, until the step ends. |
| `sweep` | Moves a gantt chart's playhead to a date, a task's end or `end`. Each task grows behind it, as [gantt charts, timelines and journeys](#gantt-charts-timelines-and-journeys) says. |
| `move` | Slides kanban cards to the bottom of another column, as [kanban boards, mindmaps and tree views](#kanban-boards-mindmaps-and-tree-views) says. |
| `expand` | Grows a mindmap's or a tree view's node's subtree out of it, level by level. It is hidden until then. |
| `set` | Grows or shrinks an XY chart's bars from their baseline to a value, which shows beside the bar's end, as [XY, pie, radar and quadrant charts](#xy-pie-radar-and-quadrant-charts) says. |
| `trace` | Lights every link on a way from one node to another, `trace: Source -> Target`, as [treemaps, Venn diagrams, packets and sankeys](#treemaps-venn-diagrams-packets-and-sankeys) says. |

`travel`, `ping` and `stream` also take a map, which [message actions](#message-actions) gives.

A step may name `duration` to take more or less than `stepDuration`, and `label` to give its caption.

Each action takes the [targets](#targets) a track takes, so a step can name what the diagram shows without ids:

```yaml
animation:
  steps:
    - travel: Client -> Balancer -> API "GET /orders"
    - travel: API -> Cache |miss|
    - travel: Orders DB -> API -> Balancer -> Client
```

A `travel` of a route runs its hops one after another, each an equal share of the step, and keeps each hop it has
taken highlighted until the step ends. The route's `"text"` runs along it as a token with that text. The other actions take every hop of a route at once. A reply hop runs its dot
and its highlight from the link's end to its start, and a `flow` of one marches its dashes backwards.

A `travel` dot is visible only while it moves, and a highlight lasts until the next step begins. So the frame at a
step's end shows the step's highlights and no dot, which is the still a viewer sees when stepping.

The actions expand to tracks as follows, and the [fixtures](#contract) hold the expansions of `show` and `travel`:

| Action | Track per target |
|---|---|
| `show` | `opacity` from 0 at the step's begin to 1 at the middle of the step, with `ease-out`. On a pie's slice, also `translate` from `AnimationReader.ShowSlide` out along the middle of its arc to 0 over the same time |
| `hide` | `opacity` from 1 at the step's begin to 0 at the middle of the step, with `ease-out`. On a pie's slice, also `translate` from where it is to `AnimationReader.ShowSlide` out over the same time |
| `travel` | `travel` from the step's begin for the whole step, `linear`, with a dot of radius 4 and a highlight of width 4 and opacity 0.6, both in the path's stroke colour, until the step's end |
| `highlight` | On a node, group or participant, `scale` from 1 at the step's begin to 1.12 at a quarter of the step, with `ease-out`, and 1.06 at its middle, with `ease-in-out`, held until the next step begins and back to 1 a quarter of that step later. On a pie's slice, `translate` in place of the `scale`, out along the middle of its arc: from 0 to `AnimationReader.PulsePull`, 15 units, at a quarter of the step and `AnimationReader.HighlightPull`, 10 units, at its middle, held and back in the same way. On an edge or a message, a `travel` without a dot. |
| `flow` | `dash` of pattern `[9, 5]` from offset 0 at the step's begin to the end of the last step, `linear`, at mermaid's fast speed of 45 units a second rounded to whole patterns |
| `mark` | `role` of the role, or `none` for `clear`, at the step's begin. On a pie's slice no `role`, and `translate` from 0 at the step's begin to `AnimationReader.HighlightPull` out at its middle, with `ease-out`, held until the next step begins and back to 0 a quarter of that step later. `clear` adds nothing on a slice |
| `badge` | `badge` of the text and its `as` at the step's begin |
| `count` | `count` of `from`, else the target's last count, else 0, at the step's begin, and of `to` at the middle of the step, with `ease-out`. The unit is the action's, else the last count's |
| `fill` | `meter` of the target's last filled slots, or 0 when the slots change, at the step's begin, and of the new value at the middle of the step, with `ease-out` |
| `clear` | `none` at the step's begin on each `role`, `badge`, `count` and `meter` track the target has |
| `focus` | `focus` of `on`, or `close` with `close: true`, at the step's begin, and `none` at the next step's begin. `focus: all` writes `none` at the step's begin on each `focus` track that does not end in `none` |
| `callout` | `callout` of the text and its `as` at the step's begin, and `none` at the next step's begin |
| `group` | One track of all the nodes, a list target: `group` of the label and its `as` at the step's begin, and `none` at the next step's begin |
| `because` | One track of the route `cause -> effect` with the ends' ids: `because` of the reason and its `as` at the step's begin, and `none` at the next step's begin |
| `travel` as a map, `ping` | `travel` as a plain `travel` gives it, with its `token`, `becomes` and `ends`, as [message actions](#message-actions) says |
| `stream` | `travel` from the step's begin for the whole step, or from 0 for the cycle with `always`, with `stream` of its rate |
| `draw`, `erase` | `travel` from the step's begin for the whole step, a route's hops one after another, with `draw: true` or `erase: true` |
| `play` | Per link, in the order written, `travel` with `draw: true` over its equal share of the step. Per git commit, as [git graphs](#git-graphs) says |
| `note` | One track of the span's messages, a list target: `note` of the text and its `as` at the step's begin, and `none` at the next step's begin |
| `sweep` | One track of `nodes` for every sweep: `sweep` of where the playhead stands at the step's begin, the plan's start before the first, and of the new date at the step's end, `linear` |
| `move` | `move` of the column the card stands in at the step's begin, and of the new column at the middle of the step, `ease-in-out`. A card already in the column adds nothing |
| `expand` | Per level of the subtree, in its equal share of the step: on each node `opacity` from 0 at the share's begin to 1 at its middle, `ease-out`, and on each edge into it a `travel` with `draw: true` over the first half of the share |
| `set` | Per bar, `value` of the value the bar shows at the step's begin, its data before the first `set`, and of the new value at the middle of the step, with `ease-out`. A track whose first step begins after 0 starts with the first value at 0 |
| `trace` | `highlight` of each link on the way, and `focus` of each, in the scope's order |

The failure actions expand as [failure actions](#failure-actions) says, and `run` and `try` as
[state diagrams](#state-diagrams) says.

A step's tracks follow its actions in source order, and each action's tracks follow its targets. The `opacity`,
`scale`, `dash`, `role`, `badge`, `count`, `meter`, `focus`, `callout`, `cut`, `ghost` and `replicas` of one target are
one track, at the place of its first action, with its keys in time order, and a state track whose first step begins
after 0 starts with `none` at 0. A `show` of a visible target, a
`hide` of a hidden one and a second `flow` add nothing. A `highlight` of the target of the next step's `highlight` is
held through both, and a `highlight` of an edge the step also travels adds nothing. Each step ends with a mark with its
label and the ends of its first `travel`, at the sum of the durations of the steps up to it: a route's first and last
names, or a reply's ends in the order it runs. The expansion writes `hold` when the block gives `hold` or
`stepDuration`, `loop: false` when the block says it, and drops the preset options.

The expansion writes resolved targets, so it names exactly the elements the basic form named. A name given by its label
is written as the element's id, and a route as one track per hop, each the id of its one link, or `A-->B` with the ends'
ids and the hop's `|text|`. A reply's track keeps the backward hop, such as `B-->A`, which resolves to the same reply.

The leading steps whose actions are all `show` and that have no `label` are the intro, as Mermaider's loop has one: a
loop plays them once and repeats only the steps after them. A step with a label is part of the story a viewer steps
through, so it repeats. When every step is such a step, as in `build`, there is no intro and a loop repeats the whole
cycle. The expansion writes `intro` with the end of the last of them, or the block's own `intro`, so an author writes
`intro: 0s` to repeat every step. A block with its own marks has no intro unless it gives one, because its marks
replace the steps.

### State actions

A step shows how things stand, not only how they move:

```yaml
animation:
  steps:
    - label: The API slows down
      count: { at: API, from: 38, to: 1200, unit: ms, as: warn }
      fill: { at: Queue, value: 6/8 }
    - label: It stops answering
      mark: { API: fail, Client -> API: fail }
      badge: { at: API, text: timeout, as: fail }
    - label: It recovers
      clear: [API, Client -> API]
      mark: { API: ok }
```

| Action | Form |
|---|---|
| `mark` | A map of targets to a role or `clear`, such as `{ API: fail, e1: ok }` |
| `badge` | `{ at, text, as }`, or a list of them. `as` is optional |
| `count` | `{ at, from, to, unit, as }`, or a list of them. Only `at` and `to` are required |
| `fill` | `{ at, value }`, or a list of them. `value` is `6/8`, filled slots and slots from 1 to 64, or `6`, of the meter's slots or of 8 |
| `clear` | Targets, as `show` takes them |

A step's key `state`, such as `state: Dialog`, is a mockup's action, which
[docs/mockup.md](mockup.md#animation) designs. It names one of the mockup's `states` and crossfades the screen to it.
It is not one of the state actions `mark`, `badge`, `count` and `fill`, which set how a target stands, and another
type's step that names it is `PropertyNotApplicable`.

A step's key `drill`, such as `drill: '/plans/{id}/steps > POST'`, is the action of a tree drawn one level at a time,
such as an OpenAPI spec, which [docs/openapi.md](openapi.md#animation) gives, an AsyncAPI document, a JSON Schema, an
[Avro](avro.md) or a [GraphQL](graphql.md) schema, a [`.proto` file](protobuf.md), an [XML Schema](xsd.md), a [WSDL](xsd.md#wsdl) or a data document, which [docs/data-documents.md](data-documents.md#animation) gives. `LevelModule` plays it for each. It names a level by its trail, as
`RenderOptions.Focus` does, and moves to it as `state` moves a mockup to a state: the animation starts at the top level,
a step without `drill` keeps the level before it, and `drill: ''` names the top level. Each level a step names is a
layer of the id `level:` and its trail, such as `level:/plans/{id}/steps > POST`. The step fades its level in over
`StateFade`, 0.3 s, or the step when it is shorter, while it slides `AnimationReader.DrillSlide`, 32 units, from the
right into place, and fades the level before out to the left. A level no deeper than the one before comes in from the
left. The slide is `opacity` and `translate` tracks on the two layers, which both players already play, so
`docs/animation/manifest.schema.json` does not change for it. It was named `focus` in ipjohnson/SplashTheMusical#1054,
and is `drill` because `focus` is an [attention action](#attention-actions). A trail that names no level is
`UnknownTarget` with where the trail stops, such as `'/plans > PUT' names no level of the openapi: /plans has no row
'PUT'.`, a `drill` that is not a text is `InvalidValue`, and another type's step that names `drill` is
`PropertyNotApplicable`.

The actions `type` and `press` are a mockup's too, and another type's step that names one is `PropertyNotApplicable`.
`type: { at: Display name, text: Alex Morgan }` types in a field or a textarea, and `press: Save changes` presses a
button, a link, a checkbox, a radio or a select. A step of them takes the sum of the times a person takes, as
[docs/mockup.md](mockup.md#pace) gives them, and not `stepDuration`. They expand to the tracks `text` and `caret` of the
control, the `opacity` of its focus ring's layer `<id>~ring-0`, the `translate` and `opacity` of the layer `pointer`,
and a pressed button's `scale`.

A state holds from just after its step's begin, so the frame at the end of the step before shows the state before it.
The roles are drawn as follows:

- `ok` has a check, `fail` a cross, `warn` an exclamation mark and `info` an i, white or black on a disc of the role's
  colour at the top right corner of a ring 4 units outside the node's box.
- On an edge or a message, the role draws its line again in the role's colour, dashed as the line is.
- A badge is a pill above the node, a meter a row of slots under it, and a count a pill under the meter or the node. In the enhanced layout of a
  user journey all three stand at one side of a task's face, away from its quote. In that of a git graph a badge with a text in its way stands
  under its commit's texts, and in an upright one the badge and the count stand after them. A
  badge or a count with `as` is the role's colour with its text, and without it the theme's background with its text in
  a border of the line colour.
- A count rolls through at most 10 values between two numbers, each from an equal share of the span, with the decimals
  of the more precise number and the unit after it, spaced when it starts with a letter.
- A meter fills or drains one slot at a time. Its first three quarters fill in `info`'s colour and its last quarter in
  `warn`'s.
- The text and the glyph are white, or moved towards black until they are readable on the role's colour.

The roles' colours come from the theme and the look, as `AnimationRoles` gives them. `ok`, `fail` and `info` take the
outline of the look's `done`, `blocked` and `active` classes in STM's looks and the colour scheme looks, and Mermaider's
green, red and blue otherwise, brighter on a dark background. `warn` is Mermaider's orange. Each is moved towards black
or white until it has a contrast of 3 to 1 with the theme's `background`, and its text and glyph have 4.5 to 1 on it.
`AnimationStateTests` holds the contrast in every look of `Mermaid.CoreLooks` and `ColorSchemeLook.BuiltIn`, and in each
of mermaid's themes.

### Message actions

A message in a real system has more to say than a dot:

```yaml
animation:
  tokens:
    order: "order #42"
  steps:
    - label: Orders stream into the topic
      stream: { route: Producers -> Topic, rate: steady }
    - label: One order fans out
      travel: { from: Topic, to: [Billing, Shipping], token: order, each: true }
    - label: Billing rejects it
      travel: { route: Billing -> Dead letters, token: order, becomes: rejected, as: fail }
    - label: Billing asks the bank
      ping: { route: Billing -> Bank, request: charge, reply: declined }
    - label: A retry is lost
      travel: { route: Topic -> Billing, ends: lost, speed: fast }
    - label: Shipping gets a link of its own
      draw: Shipping -> Dead letters
```

| Key | Of | Meaning |
|---|---|---|
| `route` | `travel`, `ping`, `stream` | The links, as a target or a list of targets |
| `from`, `to` | `travel`, `ping`, `stream` | Each a name or a list of names, in place of `route`: the links from each `from` to each `to` |
| `token` | `travel` | The name of a token of the block's `tokens`, or the token's text. Without it a route's `"text"` is the token |
| `becomes` | `travel` | The text the token becomes halfway along. A token of the block keeps it for the later steps |
| `as` | `travel`, `ping` | The role of the token, or of what it becomes |
| `each` | `travel` | Whether the targets run one after another, each an equal share of the time, rather than together |
| `ends` | `travel` | `arrives`, the default, `lost` or `stall` |
| `speed` | `travel`, `ping` | `slow` takes twice a step, `fast` half of one. A step without its own `duration` lasts as long as its slowest message |
| `request`, `reply` | `ping` | The texts of the request's and the reply's tokens |
| `rate` | `stream` | `trickle`, `steady`, the default, or `busy`: a token every 48, 24 or 12 units |
| `always` | `stream` | Whether the stream runs for the whole animation rather than for its step |

`tokens` is a key of the block: a map of names to a text or `{ text, as }`. A YAML comment starts at ` #`, so a text
with one is quoted.

Each expands to `travel` tracks, whose span takes these members besides `dot` and `highlight`:

| Member | Values | What the outputs draw |
|---|---|---|
| `token` | A text, or `{ text, as }` | In place of the dot, a pill with the text in the role's colours, or the theme's as a badge has them, or a dot in the role's colour when it has no text |
| `becomes` | The same | A second token, which takes the first one's place halfway through the span |
| `ends` | `arrives`, `lost` or `stall` | A lost token reaches the middle of the path at the travel's pace, then falls 10 units and fades by three quarters of the span. A stalled one stops at seven tenths and stays until its highlight ends. The highlight stops with it |
| `stream` | `trickle`, `steady` or `busy` | 4 units long dashes, 4 wide, in the link's colour, running along the path at 60 units a second for the span |
| `draw`, `erase` | `true` | The link drawn from its start during the span, and its arrowhead and label shown at its end. An erase hides the link at its begin and takes the drawing back to its start |

A route's hops run one after another and stay lit until the step ends, as a plain `travel`'s do. The token becomes what
it becomes halfway along the route: the hops before the middle carry the token, those after it what it became, and the
middle hop of an odd number of hops both. Only the last hop is lost or stalls. A `ping` is two travels, the request in
the first half and the reply, the links back last hop first, in the second. A `draw` or `erase` of a route draws its hops
one after another.

A travel with any of these members is lowered after the layout by `AnimationMessages`, as `AnimationStates` lowers the
states, so both players draw it with the properties they have. Each drawing is an overlay of the link, a layer of an id
such as `e1~token-0`, `e1~trail-0`, `e1~stream-0` or `e1~draw-0`, named in the manifest as its link:

- A token is drawn at the start of the path it runs along, a reply's at the path's end, and a `translate` track moves it
  through keys at most 6 units apart along the path, linear between them, at most 64 per travel. An `opacity` track
  shows it from a millisecond after the span's begin and hides it at its end.
- The highlight, a trail, the drawing and the stream are the link's path again, a reply's backwards, which a `dash`
  track runs. The trail and the drawing take a pattern of a dash and a gap each a unit longer than the path, and
  move its offset from the gap to the dash, so the dash grows from the start with the token. The stream moves the
  offset of its short dashes.
- A drawing or an erasing adds an `opacity` track to the link itself: a drawn link shows from its span's end, and an
  erased one hides a millisecond after its begin. The link's path, arrowhead and label are one layer, so the arrowhead
  lands as the drawing arrives.

A flowchart draws the drawing, the trail and the stream after the edge's path, and a root's tokens in a `g.stm-tokens`
after its nodes and states, so no node covers them. A sequence diagram draws them after each message, and its tokens
after the participants' states. The still attribute output draws none of them, as it draws no travel dot. A travel
without these members draws its dot and highlight as before.

### Sequence actions

A sequence diagram tells its story message by message. A step can group messages and point at them:

```yaml
animation:
  steps:
    - label: The first request misses the cache
      play: msg:1..msg:3
      mark: { "msg:3": warn }
    - label: The database answers, and the cache keeps a copy
      play: msg:4..msg:7
      note: { span: msg:4..msg:5, text: 38 ms, as: warn }
```

| Action | Form | What the viewer sees |
|---|---|---|
| `play` | Targets, such as `msg:1..msg:3`, `[msg:1, msg:4]` or `Browser -> API` | Each link drawn from its sender to its receiver in an equal share of the step, in the order written, a range's in message order. Each is hidden until its share begins, as a `draw` hides it |
| `note` | `{ span, text, as }`, or a list of them. `span` names messages, such as `msg:4..msg:5`, and `as` is optional | A bracket right of the diagram from the top of the span's first message to the bottom of its last, with the text on a pill beside it, until the next step begins |

`play` draws each link with the `draw` of [message actions](#message-actions), so a played link is hidden before its
share, and its arrowhead lands as the drawing arrives. A `play` of a route's reply hop draws the reply from its own
sender. A `mark` of a link the same step plays takes its role from the middle of the link's share, so the role's line
does not show before the drawing reaches it and does show at the step's end.

`mark`, `callout`, `travel` and the other actions take a message as [targets](#targets) say: `msg:3`, a range
`msg:1..msg:3`, `Browser -> API`, or `Browser -> API |GET /orders|`. A sequence diagram's notes are targets too, as
`note:<n>` in source order or by their text, and so are the activations it draws, as `activation:<n>` in the order they
start. A note and an activation take `opacity`, `translate`, `scale`, `fill`, `stroke`, `stroke-width` and `callout`,
so `show` reveals them and `highlight` pulses them, but not `role`, `ghost` or the overlays drawn on a node. A focus
leaves them at their own opacity, as it leaves the parts no target names.

In the [enhanced layout](enhanced-diagrams.md#the-sequence-diagrams-layout) of a sequence diagram, what stands apart from
a message's line and text is a follower `<msg>~texts`: its time, its note, its wait, and an activation after it that never
ends. A participant and a note have such a follower for the marks of their notes. A follower takes the `opacity` tracks of
its element and no `translate`, because `SequenceModule.FollowerNudge` is 0 by 0. mermaid.js's layout has none. An XY
chart has [the same followers](#xy-pie-radar-and-quadrant-charts) for the texts of its bars and its lines.

A note's bracket is a `StateOverlay` of kind `Note`, as a group is, by an id such as `msg:4~note-0`, which
`AttentionDrawing` places right of the diagram's box and of the state overlays' margin. It moves right past the callouts
and notes already placed that show at the same time and that it would overlap. Its bracket and pill take the role's
colour with `as`, and the theme's background and border colour without it, as a callout does. Its name in the manifest
is its text.

A ZenUML diagram takes the same forms, on the sequence `ZenUmlAnimation` gives: its participants by name, its messages
in the order they happen as `msg:<n>`, a call's implicit return after the call's block, and the occurrences its calls and
creations start as `activation:<n>`. ZenUML has no notes. Its anonymous starter is named `_STARTER_` and has no label.
`ZenUmlRenderer` puts each participant, lifeline, occurrence and message in its layer and group, each message's state
line and drawings after it, and the participants' states and the tokens after the comments, so no fragment covers them.

### Failure actions

A request-flow diagram can tell what goes wrong and how the system copes:

```yaml
animation:
  steps:
    - label: API 1 stops answering
      hang: API 1
    - label: The balancer gives up on it
      fail: { API 1: timeout }
    - label: The disk fills
      cascade: { route: DB -> API 2 -> Balancer, reason: disk full }
    - label: The client retries
      retry: { route: Client -> Balancer, times: 3, backoff: true, succeeds: true }
    - label: Traffic moves to API 3
      scale: { API 3: 2 }
      ghost: [Cache]
    - label: Everything recovers
      recover: [API 1, API 2, DB, Balancer]
      ghost: { Cache: clear }
```

| Action | Form | What the viewer sees |
|---|---|---|
| `hang` | Nodes or participants, as `show` takes targets | The node takes `warn`'s ring, and a count below it rolls the wait in milliseconds through three quarters of the step. A pie's slice takes no ring: it is pulled out for the step as a `mark` pulls it, with its count |
| `fail` | Nodes or participants, or a map of them to reasons, such as `{ API: timeout }` | The node takes `fail`'s ring and cross, and the reason as a `fail` badge, or `timeout` after a `hang`. The `hang`'s wait clears. Its links in are cut, or its links out when nothing leads into it. A pie's slice takes no ring or cross: it is pulled out for the step as a `mark` pulls it, with its badge |
| `cut`, `restore` | Edges or messages | The link fades to 0.35 with a cross in a disc at its middle, and comes back |
| `cascade` | A route, `{ route, reason }`, or a list of them | The route's first node fails with the reason as its badge. Then a dot runs each hop in turn, along the link or against it, and the link and the node it reaches take `fail` as it arrives |
| `retry` | A route, `{ route, times, backoff, succeeds }`, or a list of them. `times` is 1 to 10 and 3 by default | Numbered attempts: a badge `1/3`, `2/3` on the route's first node and a dot along the route each. Each lost attempt turns the route's links `fail` until the next one starts. With `backoff` each wait is twice the one before. The last attempt arrives `ok` with `succeeds`, and `fail` without it. The badge and the links' colours return to what they were at the step's end |
| `scale` | A map of nodes to a number of replicas from 1 to 99, such as `{ API: 3 }` | Up to 3 copies of the node's box stack out behind it, up and right, one by one, with a `×3` tag on its bottom left corner. `1` folds them back |
| `recover` | Nodes or participants | The node's mark and badge clear, the wait of its `hang`, the links its `fail` cut and the links a `cascade` marked on its way to it come back, and a flowchart node pulses back to its size by the middle of the step |
| `ghost` | Targets, or a map of them to `true` or `clear` | The node fades to 0.4 with a dashed outline, or the link fades with gaps over it, until `clear` |

`recover` undoes exactly what `hang`, `fail` and `cascade` did to its nodes, so recovering every node a failure reached
leaves the frame at the step's end equal to the frame before the failure. `AnimationFailureTests` holds that. A
`cascade` is undone link by link: each node's `recover` clears the hop that reached it, and the cause's clears its own
mark and badge. A `cut` of its own stays until its `restore`.

They expand to tracks per element, each named by its source id or `A-->B`:

| Action | Tracks |
|---|---|
| `hang` | `role` of `warn` at the step's begin, and `count` from `{ value: 0, unit: ms, as: warn }` at the begin to the waited milliseconds at three quarters of the step, `linear`. On a pie's slice, the `translate` of a `mark` in place of the `role` |
| `fail` | `role` of `fail` and `badge` of the reason at the step's begin, `count` of `none` after a `hang`, and a `cut` of each link. On a pie's slice, the `translate` of a `mark` in place of the `role` |
| `cut` | `opacity` from the link's last value at the step's begin to 0.35 at its middle, `ease-out`, and `cut` of `true` at the begin |
| `restore` | `opacity` back to 1, or to 0.4 on a ghost, and `cut` of `none` |
| `cascade` | The cause's `role` and `badge`, then per hop, each an equal share of the step with a last share left for the still: a `travel` with a dot, and `role` of `fail` on the hop's links and its last node at the hop's end |
| `retry` | Per attempt a `badge` of `k/n` and a `travel` per hop. After it, `role` of `fail` on the links, or the last one's result, and `none` when the next attempt starts. Attempts take a unit each, waits a unit or a doubling one, and one more unit holds the result |
| `scale` | `replicas` from the last number at the step's begin to the new one at its middle, `ease-out` |
| `recover` | `none` on the node's `role` and `badge`, the `hang`'s `count` and the `cascade`'s link roles, a `restore` of its `fail`'s cuts, and `scale` from 1 at the begin to 1.12 at a quarter of the step and back to 1 at its middle on a flowchart node the step does not highlight |
| `ghost` | `opacity` to 0.4, or back with `clear`, as `cut` does, and `ghost` of `true` or `none` |

`cut`, `ghost` and `replicas` are state properties as `role` is: `AnimationStates` lowers each to overlays, `API~cut-0`,
`API~ghost-0`, `API~replica-1` to `API~replica-3` and `API~replicas-0` for each number's tag, and the opacity tracks
that step them. Between two numbers of replicas the stack grows or shrinks one replica at a time, as a meter fills.
`StateDrawing.WriteBehind` writes a flowchart root's replicas in a `g.stm-replicas` before its nodes, and the replicas
take the theme's `mainBkg` and `nodeBorder`. `scale` applies to flowchart nodes only, because a sequence diagram's
participants have no layer behind them.

### Attention actions

A step points the viewer at what matters:

```yaml
animation:
  steps:
    - label: The pool runs out
      focus: [API, Orders DB]
      callout: { at: Orders DB, text: pool exhausted after 30 s, as: fail }
    - label: Billing and the ledger belong together
      group: { nodes: [Billing, Ledger], label: Payments }
      because: { route: Cron -> Orders DB, text: table locks }
    - focus: { at: [Billing, Ledger], close: true }
    - focus: all
```

| Action | Form |
|---|---|
| `focus` | Targets, as `show` takes them, `{ at, close }` with `close` true or false, or `all` |
| `callout` | `{ at, text, as }`, or a list of them. `at` is a node, a subgraph, an edge, a participant or a message, and `as` is optional |
| `group` | `{ nodes, label, as }`, or a list of them. `nodes` are targets of nodes, subgraphs or participants. `label` and `as` are optional |
| `because` | `{ route, text, as }`, or a list of them. `route` is two nodes or participants, `cause -> effect`, which no link has to join. `text` and `as` are optional |

Each holds from just after its step's begin until the next step begins, as a state does, so the frame at a step's end
shows the step's callouts and focus and the frame at the step before shows none of them. They are drawn as follows:

- A focus lights its elements, the ends of the edges and messages among them, and the edges and messages between two
  of them. Every other element of the scope, and the state overlays drawn on it, fades to an opacity of 0.25,
  `FocusLowering.Dimmed`, over 250 ms, and back when the focus ends. Notes, activations, titles and the other parts no
  target names keep their opacity.
- A close focus moves the view in on the boxes of the lit elements and of the callouts, groups and reasons that show
  while it holds, with a padding of 24 units, at most 3 times, kept inside the diagram, eased over 400 ms. The view
  goes back to the whole diagram when the focus ends or is no longer close. In the enhanced layout of a sequence diagram
  a participant beside a lit message counts with its card and not with its whole column. In a diagram with
  [a frame](enhanced-diagrams.md#the-frame-of-the-other-types) around it, the view moves the picture in its own box, and
  the title, the notes and the sources stand still.
- A callout is its text in lines of at most 160 units, broken between words, on a box clear of the diagram's box,
  joined to its element by a leader line with a dot at its element. It takes the first side of right, left, above and
  below whose leader crosses no other node or participant box, else the side whose leader crosses fewest, and moves
  along that side past the callouts already placed that show at the same time. A node's leader starts at its box, a
  participant's at its top box, and an edge's or a message's at its label or the middle of its line. In the enhanced layout
  of a user journey a task's callout stands under the diagram. When a row or a note stands under the task, the leader turns
  right under the task's own row, to a callout at the right.
- A group is a dashed outline 10 units outside the boxes of its members, a participant's being its column from its top
  box to its bottom box, with its label on a pill across its top left corner. Around the columns of a user journey's tasks in
  the enhanced layout it is 4 units outside.
- A reason is a dashed quadratic curve from the edge of the cause's box towards the effect's, with an arrowhead at the
  effect and the reason on a pill beside the bend. It bends away from the diagram's centre first, then towards it,
  each time further, and takes the first bend whose curve and reason cover no other node.
- With `as`, a callout's box, a group's outline and a reason's line take the role's colour and its text the role's text
  colour. Without it they take the theme's background and the border colour, as a badge does.

A callout, a group and a reason are overlays as the states' are: `AnimationStates` lowers each value a track shows to
a `StateOverlay` of kind `Callout`, `Group` or `Because` and an `opacity` track that steps it, by an id such as
`Orders~callout-0`, `Billing~group-0` or `Cron~because-0`. `AttentionDrawing` places them from the layout and the
measurer, through `DiagramModuleBase.Place`, and writes them after the module's drawing, in the module's coordinates.
The root's size and view box grow to hold them, and so does the picture's box in a frame. `FocusLowering` multiplies the
dim into each dimmed element's own `opacity`, one track per element, so both players and `FrameAt` read one opacity. The
manifest's `view` and the stylesheet output's view group carry the view.

### State diagrams

A state diagram animates as a machine running:

```yaml
animation:
  steps:
    - label: A fetch that times out
      run: "[*] -> Idle -> Loading -> Error"
    - label: Retry, and this time it loads
      run: Error -> Idle -> Loading -> Ready
    - label: Ready cannot go straight to Error
      try: { route: Ready -> Error, reason: no transition }
```

| Action | Form | What the viewer sees |
|---|---|---|
| `run` | A route of transitions | A ring marks the current state. Each transition's event, its label, travels its edge as a token, or a dot when it has none, and the ring moves to the state it reaches |
| `try` | A route of one transition, `{ route, reason }`, or a list of them | A refused transition. When the machine has it, its event travels in `fail`'s colour and stops short, with the reason as a `fail` callout on the transition. When it has none, the reason runs from state to state as a `because` in `fail`'s colour. The ring stays where it was |

A route names states by id or label, as [targets](#targets) says. `A -> B` names the transition, `|fetch|` its event,
and `[*]` the start or end state: as a route's first name, the start state with a transition to the next name, and as a
later name, the end state with a transition from the name before. YAML reads a value that starts with `[` as a list,
so a route that starts with `[*]` is quoted, and YAML's error for an unquoted one says so. A composite state is a
group: a route enters it through a transition to it, `Idle -> Active`, goes on to a child through the composite's start
state, `Active -> Working`, and leaves it through its end state, `Working -> [*] -> Done`, the hop from the end state
taking the composite's transition to `Done`. A composite takes no ring, so the ring shows on no state between entering
it and reaching its child.

A `run` through a transition the machine does not have is an `UnknownTarget` problem that names the transitions the
state has, such as `Ready has no transition to Error. Ready has transitions from Loading`, and so is a hop the machine
has only the other way. `run` and `try` on another type are `PropertyNotApplicable`.

They expand to tracks as the other actions do:

| Action | Tracks |
|---|---|
| `run` | `role` of `info` on the route's first state at the step's begin, and `none` on the state the ring was on. Per hop, a `travel` of the transition with its event as the `token`, highlighted until the step ends, and at its end `none` on the state it left and `info` on the state it reaches. A step without its own `duration` lasts a `stepDuration` per hop and half of one more, `AnimationReader.RunRest`, in which the ring rests on the last state, so the step's still shows it |
| `try` | `role` as `run` gives it to the transition's first state. A transition the machine has: a `travel` for the step with a `token` of its event `as: fail` and `ends: stall`, and with `reason` a `callout` of `{ text, as: fail }` on it until the next step begins. One it lacks: a `because` track on `from -> to` of `{ text, as: fail }` until the next step begins |

The ring is `info`'s, so it draws as a `mark` of `info` does, and a `mark` or `clear` of the state changes the same
`role` track. Each `run` and `try` moves the ring from where the last one left it.

### Block, use case and agentflow diagrams

These graphs animate as a flowchart does, with its actions, presets and highlights, and `auto` walks each link in
source order. mermaid gives their links no ids, except a use case relationship's or an agentflow edge's
`id@`, so a route names a link by its ends.

```yaml
animation:
  steps:
    - travel: Release brief -> Drafting Agent -> Review Agent
    - travel: check -> Accurate? -> Publish
      label: Reviewed and published
    - fail: lookup
```

| Type | Elements | `A -> B` names | `\|text\|` matches |
|---|---|---|---|
| Block | Each block the layout draws, by its id or label. A composite block is a group of the blocks in it | An edge | The edge's label |
| Use case | Actors, use cases and JSON tables, by id or label. A system boundary is a group of its members | A relationship from an actor or a use case to another | The association's label, or `include` or `extend` |
| Agentflow | Nodes and connectors, by id or label. A flow is a group of what it holds, and a collapsed flow a node | An edge, an edge to a node a collapsed flow hides running to the flow | The edge's label |

A use case diagram's notes and an agentflow node a collapsed flow hides are no element. Each module gives its scope:
`BlockAnimation`, `UsecaseAnimation` and `AgentflowAnimation` read the elements from the db or the layout data the
layout reads, so an element's id is the one the renderer draws it with. A block edge's element id is the db's, such as
`1-A-B`, which the drawing's edge id carries after the svg's id.

### Architecture and C4 diagrams

An architecture diagram animates as a flowchart does, with every preset, action and highlight. Its services and
junctions are nodes, named by their id, and a service also by its title. Its groups are subgraphs, named by their id
or title. `A -> B` names the edge between two nodes whichever sides it leaves and enters, and `|text|` matches the
edge's title. An edge runs from its left-hand node to its right-hand one, as mermaid.js draws its path, so
`server -> gateway` on `gateway:R --> L:server` is the reply and travels back from `server`. A junction has no label,
so its id is its label in a caption.

A C4 diagram's persons, systems, containers and components are nodes, and its boundaries and deployment nodes are
subgraphs, each named by its alias or its label. A relation runs from its first argument to its second, `Rel_Back` too,
and is named by its ends, as `customer -> banking`, with its label as its `|text|`. A C4 dynamic diagram tells its story
by the numbers it draws before each label, so a relation is also named by its number, and `1..3` names a range:

```yaml
animation:
  steps:
    - label: The controller checks the user
      play: 1..2
      mark: { "2": warn }
    - play: 3
      callout: { at: "3", text: one row }
```

A number names a relation only on a C4 dynamic diagram, and an alias that is the same number names its element
instead. A number or a range past the last relation is an `UnknownTarget` problem that says how many there are.

`ArchitectureAnimation` and `C4Animation` give the scopes, the paint and path of each target and its place.
`ArchitectureRenderer` and `C4Renderer` put each edge, relation, service, junction, shape, group and boundary in its
layer and, in the stylesheet output, in a group of its class. An animated edge or relation's line carries
`data-edge`, which the stylesheet's paint rules reach. A service's ring, badge, count and meter sit on its icon. A C4
relation's id is `rel:<n>` in the db's order, the order a dynamic diagram numbers them, and an architecture edge's is
cytoscape's `lhs-rhs`. A service's icon is a nested `svg`, whose `viewBox` `LayerRecording` maps into the root's
coordinates. A browser scales a group about the centre of its shapes and text, and the manifest about the centre of
its shapes, so an animated service also draws an unpainted rect over its icon and title, and both scale it about the
rect's centre.

The browser check holds the architecture cases on a diagram without a group. Chromium draws a group it animates at a
sub-pixel offset of its own, and a group's frame puts an architecture diagram's view box on a half pixel, which widens
a faded edge by a pixel. It leaves out `tour`, whose scaled titles Chromium draws a little softer than `FrameAt`. It
holds one C4 case, `c4/context-steps`, whose motion crosses no label: the attribute output places a C4 label, which
has `dominant-baseline="middle"` and a `tspan` with `alignment-baseline="mathematical"`, up to a pixel from where
Chromium draws it, and draws a relation's italic technology upright, as flutter_svg does. `AnimationArchitectureC4Tests`
holds the other forms.

### Git graphs

A git graph tells its story commit by commit. Its commits land in the order the db numbers them, each after the arrows
into it have drawn, and `auto` and `walk` land each one in its own step:

```yaml
animation:
  steps:
    - label: The API lands on main
      play: commit:1..commit:2
    - label: The feature takes two days
      play: ui..fix
      note: { span: ui..fix, text: 2 days }
    - label: The release merges it
      play: release
      badge: { at: release, text: v1.0, as: ok }
```

A commit is a node, named by its `id:`, by its `msg:`, which mermaid.js does not draw, and as `commit:<n>` from 1 in
the order the commits land. A commit without an `id:` is drawn with an id STM makes from its number, which names it
too. `<first>..<last>` names the commits from one to another in that order, each end an id, a message or
`commit:<n>`. A branch is a group of its commits, named by its name. An arrow is an edge from the parent to the child,
named by its ends, such as `api -> release`, and a merge has one from each parent. A range that runs backwards or past
the last commit, and a `commit:<n>` past it, is an `UnknownTarget` problem that says how many commits there are.

| Action | On a commit |
|---|---|
| `play` | The arrows into the commit draw from their parents over the first half of its share of the step, and the commit fades in over the second half. A commit without arrows fades in over the first half. The commit and its arrows are hidden until then, and a commit that shows already lands no more |
| `note` | A bracket over the span's commits, below the diagram on a graph that runs left to right and right of it on `TB` and `BT`, with the text on a pill beside it, until the next step begins |

`play` also draws an arrow it names, as on any graph. `GitAnimation` gives the scope, and the paint, path and place of
each element: a commit's bullet in the fill and stroke of its `commitN` class, an arrow's path in its `arrowN` stroke
and the `arrow` class's width, and a branch label's background. Its natural order is `AnimationOrder.Landing`'s.

`GitRenderer` puts each branch, arrow and commit in its layer and, in the stylesheet output, in a group of its class.
An animated diagram draws each commit's bullet, label and tags together in `g.commit-bullets`, the label and tags in a
`g.label` that a paint does not reach, so a commit fades and scales as one, where a still one draws every bullet before
every label. An animated arrow's path carries `data-edge`. A branch's line is an effect of its layer, so a painter of
the attribute output redraws the label's background, as the stylesheet's paint rules do.

In the [enhanced layout](enhanced-diagrams.md#the-git-graphs-layout) a commit is its sign with its label, its date, its tags
and its notes, and a branch is its name with its sentence and its notes. `GitEnhancedRenderer` draws what a paint does not
reach in a `g.label` there too. What a commit or a branch has elsewhere is its follower, `<id>~texts`: the break before a
commit, the line from a branch's name to its first commit, and a branch's names in later rows. A follower takes the `opacity`
tracks and no `translate`, because `GitModule.FollowerNudge` is 0 by 0.

An arrow that goes on in another row has a path with a part in each. `TravelsOverRows` of the module says so, and
`AnimationMessages` then gives a draw and a trail an overlay for each part, `<id>~draw-0` and `<id>~draw-1`. They play one
after the other, each for the share of its length, and the dot jumps from the end of the one to the start of the next.

### Highlights

A diagram can make its point without a story. `highlights` lists standing highlights, which hold for the whole
animation and move without end. A block with highlights and no steps loops them.

```yaml
animation:
  highlights:
    - flow: Client -> Balancer -> API 1 -> DB
    - node: API 2
      as: fail
    - path: Client -> Balancer -> API 1
      as: ok
```

| Highlight | Target | What the viewer sees |
|---|---|---|
| `node` | Nodes, subgraphs or participants | A ring in the role's colour, else `info`'s, the look's colour of `active`, and the node breathing to a scale of 1.05 and back each cycle. A subgraph takes no ring. A participant takes no breath, because its boxes are one layer of the manifest, which scales about one centre where the stylesheet scales each box about its own. A pie's slice takes no ring and pulls out, as below, and its legend entry moves with it |
| `path` | A [route](#targets) or links | The links lit in the role's colour, else `info`'s, and a sheen running along the route each cycle, its hops one after another |
| `flow` | A route or links | Dashes marching along the links in the direction of travel, backwards on a reply hop, and the role's colour on the links when it has `as` |

`as` is optional and takes `ok`, `fail`, `warn` or `info`. `biggest` and `lowest` pick the target from the diagram's
data and highlight it as `node` does, or a link as `path` does, written alone, `- lowest`, or with a role,
`- { lowest: true, as: fail }`. A journey has data: `lowest` picks its lowest-scored tasks and `biggest` its highest.
So do the charts, as [XY, pie, radar and quadrant charts](#xy-pie-radar-and-quadrant-charts) says. A treemap's tiles,
a Venn diagram's sets, a packet's fields and a sankey diagram's flows have data too, as
[treemaps, Venn diagrams, packets and sankeys](#treemaps-venn-diagrams-packets-and-sankeys) says. A type without data,
such as a flowchart or a sequence diagram, draws neither, and each is a `PropertyNotApplicable` problem there. An element with a
direction to pull out along, a pie's slice or a quadrant chart's point, breathes by moving `AnimationReader.HighlightPull`, 10 units, out along it
and back each cycle, a `translate` track in place of the `scale`. A pie's slice has `ScopeElement.PullOnly`, so a
highlight lights no role on it and draws no ring and no glyph, because a ring around a big slice's box would cross the
rest of the chart. `as` on a highlight that lights only slices is a `PropertyNotApplicable` problem. The slice's legend
entry moves towards the pie and back in time with it, as [XY, pie, radar and quadrant charts](#xy-pie-radar-and-quadrant-charts)
says.

Each highlight moves in whole cycles over the loop, from the intro's end to the end of the last step, so the loop
restarts on the value it ends on. A breath or a sheen takes about `AnimationReader.HighlightCycle`, 2 s, rounded so the
loop holds a whole number of them, and a flow's dashes move a whole number of patterns, at the `flow` action's speed
rounded. Before the intro's end the highlight holds still. Without steps the loop is the block's `duration`, else
`AnimationReader.HighlightLoop`, 4 s, and `hold` is 0 unless the block gives one, so the loop has no pause. With steps,
a loop holds the final state for `hold` as before, and the highlight rests there. A block of tracks without steps takes
its `duration` as the loop, and a track that runs past it makes the cycle longer than the highlights' whole cycles.

The highlights expand to tracks after the steps' tracks, as the steps do, and `stm animate --expand` writes them:

| Highlight | Tracks per target |
|---|---|
| `node` | `role` of the role, else `info`, from 0 on each node or participant, and on each node or subgraph `scale` of 1 at the intro's end, 1.05 at the middle of each cycle and 1 at its end, each with `ease-in-out` |
| `path` | `role` of the role, else `info`, from 0 on each hop, and per cycle and hop a `travel` without a dot over the hop's equal share of the cycle, highlighted until the cycle ends |
| `flow` | `dash` of pattern `[9, 5]` from offset 0 at the intro's end to the end of the last step, `linear`, and `role` of the role from 0 when it has `as` |

A step leaves a highlight alone: a highlight's `role`, `scale` or `dash` track replaces each step track of the same
property whose elements it names, as a block's own track replaces an expanded one. A story's `travel` keeps running
beside a `path`'s sheen, because a travel without a dot, which only lights its path, overlaps no other travel. A block's
own track replaces a highlight's in the same way. When two highlights name one target and property, the first keeps
it.

The highlights are ordinary tracks, so both outputs and `FrameAt` play them. A ring or a lit link that never changes
is drawn in the still, and in the attribute output's `static:<n>` layer. Under reduced motion the stylesheet output
shows the final state, where each breath is at rest and the dashes stand, and the manifest's host does the same. The
step action `highlight` stays a pulse within one step.

### Endings

One diagram often has several stories: the request that succeeds, the one that times out, the one that finds the
database slow. The steps under `steps:` are the beginning every ending shares, and each ending names its outcome and
holds the steps after it:

```yaml
animation:
  steps:
    - label: A request reaches API 1
      travel: Client -> Balancer -> API 1 "GET /orders"
  endings:
    - name: Happy path
      as: ok
      steps:
        - travel: API 1 -> Orders DB "query"
        - travel: Orders DB -> API 1 -> Balancer -> Client "200 OK"
    - name: API 1 times out
      as: fail
      steps:
        - label: API 1 hangs
          highlight: API 1
        - mark: { API 1: fail }
          badge: { at: API 1, text: timeout, as: fail }
```

| Key | Meaning |
|---|---|
| `name` | What the ending shows. A host offers it as a choice, and a screen reader hears it before the ending's steps. Each ending has its own |
| `as` | The ending's role, `ok`, `fail`, `warn` or `info`. Optional |
| `steps` | The steps after the shared ones |
| `tracks` | Tracks only this ending plays, after the block's own |
| `marks` | Marks that replace the marks of the ending's steps, as the block's `marks` replace those of the shared steps |

Each ending is a whole animation of its own, shared beginning included: the block read with its `steps` followed by the
ending's. So its state goes on from the shared steps: a `count` rolls from the count the shared steps left, and a
`show` of an element the shared steps showed adds nothing. The block's own tracks play in every ending. An ending's
steps are the block's marks, or else the shared steps' marks, followed by its own marks, or else its steps' marks. Its
`Begin` is the end of the shared part, the latest of those first marks. The intro is only ever among the shared steps,
so every ending has the same, and an ending with no step after it has none.

`DiagramAnimation.Endings` holds the endings in source order, and the block's own `Duration`, `Intro`, `Tracks` and
`Steps` are the first ending's. A block has a preset or endings, not both. An ending without a name, with the name of an
ending before it, or without steps, tracks or marks is an `InvalidValue` problem, which drops it. The steps of an ending in
a block with marks are an `InvalidValue` problem, which drops them, and the ending when it has no tracks or marks: the
ending's steps begin where the shared steps end, but the block's marks, which replace the shared steps' marks, can end
later, so the ending's steps would play before them, even when the ending's own marks come after. A problem in the shared
steps or the block's tracks is reported once, not once per ending. The endings are held to
`ResourceLimits.MaxAnimationTracks` and `MaxAnimationKeyframes` together, as each ending's tracks and marks are read.

The stylesheet output plays the first ending, or the one `AnimationOptions.Ending` names. A name the block has no ending
of plays the first, with a warning in `RenderOptions.Diagnostics`. `stm render --ending <name>` refuses such a name. The
`metadata` element and the manifest list every ending with its role and its `begin`, so a host offers the choice, and
the manifest carries the manifest of each other ending, so a Flutter host switches without a second render.

`stm animate --expand` writes the block's marks, or the shared steps' marks, as the block's `marks`, and each ending
with its name and role, all its tracks and its own marks, so the expansion keeps every ending's tracks and steps.

### Step labels

A step's label is its `label` when it has one, and otherwise the `"text"` at the end of the first route its actions
name. Otherwise it is the default label of its first action:

| Action | Default label |
|---|---|
| `travel` on an edge | The edge's label, or "from → to" with the two nodes' labels when the edge has none, the route's first and last names for a route |
| `travel` on a sequence message | The message's text |
| `ping`, `stream`, `draw`, `erase`, `play` | As `travel` |
| `note` | Its text |
| `sweep` | The names of the tasks it reaches, in order of their starts, or else the date it moves to |
| `move` | "cards → column" with the labels of the cards and of the column |
| `expand` | As `show` |
| `trace` | "from → to" with the labels of its two nodes |
| `show`, `highlight`, `mark`, `badge`, `count`, `fill`, `focus`, `hang`, `fail`, `cut`, `restore`, `scale`, `recover`, `ghost`, `set` | The first target's label, as `travel` gives it for an edge or a message |
| `callout`, `because` | Its text, or for a `because` without one "cause → effect" with the two labels |
| `group` | Its label, or the first node's label |
| `cascade`, `retry` | "from → to" with the labels of the route's first and last nodes |
| `run` | The event of a run of one transition, or else "from → to" with the labels of the route's first and last states, `[*]` for a start or end state |
| `try` | Its reason, or "from → to" with the labels of its two states |
| `hide`, `flow`, `clear`, `focus: all` | "Step n" |
| `drill` | The title of the level it moves to, such as "POST /plans/{id}/steps", before a route's text or another action's label |

The first target is the first one of the first action that names an element the action applies to.

An animation without steps of its own, a block of highlights alone, a `point` or a `flow`, has one step, and its label
says what it shows:

| The block | Its step's label |
|---|---|
| `point`, or the highlights `node`, `biggest` and `lowest` | The labels of the elements it picks or `only` names, in order, joined with a comma, such as "Dogs". A link without a label gives "from → to" with its two nodes' labels. A `point` along a `path` is labelled as a highlight `path` is |
| A highlight `path` or `flow`, or the preset `flow` along a route | "from → to" with the labels of the route's first and last nodes, or of the first link's start and the last link's end |
| The preset `flow` of every link | The front matter's `title`, or "Step 1" when it has none |
| Several highlights | The label of the first that lights something |

The block's own `marks` keep their labels. The highlights of a block with steps leave the steps' labels alone. A host
shows the label of an animation of one step alone, without "Step 1 of 1", and offers no Previous and Next.

## Advanced syntax

Tracks give exact control.

```yaml
animation:
  duration: 6s
  tracks:
    - target: A
      opacity:
        - { at: 0s, value: 0 }
        - { at: 0.5s, value: 1, ease: ease-out }
    - id: request
      target: e1
      travel: { begin: A.end + 0.2s, dur: 1.2s, ease: linear, dot: { r: 5, fill: "#d33" } }
    - target: class:hot
      stroke:
        - { at: request.end, value: "#d33" }
        - { at: request.end + 1s, value: inherit }
  marks:
    - { at: A.end, label: Client ready }
    - { at: request.end, label: Token issued }
```

### Properties

| Property | Values | CSS | Flutter |
|---|---|---|---|
| `opacity` | 0 to 1 | `opacity` | `Opacity` on the element's layer |
| `translate` | `[x, y]` in diagram units | `translate` | `Transform.translate` on the layer |
| `scale` | A factor, about the element's centre | `scale` with `transform-box: fill-box` and `transform-origin` | `Transform.scale` on the layer |
| `fill`, `stroke` | A colour as a site config's theme variable takes it, or `inherit` | `fill`, `stroke` | The element's shapes redrawn by the painter |
| `stroke-width` | Diagram units | `stroke-width` | The painter |
| `dash` | `{ pattern: [9, 5], offset: 0 }` | `stroke-dasharray`, `stroke-dashoffset` | The painter dashes the edge path |
| `travel` | A span with `dot` or `highlight`, or with the [message](#message-actions) members `token`, `becomes`, `ends`, `stream`, `draw` or `erase` | `offset-path` and `offset-distance` on the dot, `stroke-dashoffset` on the highlight. A span with a message member is lowered to overlays of `opacity`, `translate` and `dash` | `PathMetric.getTangentForOffset`, or the overlays' layers |
| `role` | `ok`, `fail`, `warn`, `info` or `none` | `opacity` of each role's overlay | `Opacity` on each role's layer |
| `badge` | A text, `{ text, as }` or `none` | `opacity` of each badge's overlay | `Opacity` on each badge's layer |
| `count` | A number, `{ value, unit, as }` or `none` | `opacity` of each value's overlay | `Opacity` on each value's layer |
| `meter` | `6/8` or `none` | `opacity` of the meter's and each slot's overlay | `Opacity` on their layers |
| `focus` | `on`, `close` or `none` | `opacity` of each element it dims, and the view group's `translate` and `scale` | `Opacity` on their layers, and the manifest's `view` on the whole stack |
| `callout` | A text, `{ text, as }` or `none` | `opacity` of each callout's overlay | `Opacity` on each callout's layer |
| `group` | A label, `{ label, as }` or `none`, on a target of the nodes it outlines | `opacity` of each group's overlay | `Opacity` on each group's layer |
| `because` | A text, `{ text, as }` or `none`, on a target `cause -> effect` | `opacity` of each reason's overlay | `Opacity` on each reason's layer |
| `cut` | `true`, or `false` or `none` | `opacity` of the cut's overlay on an edge or a message | `Opacity` on its layer |
| `ghost` | `true`, or `false` or `none` | `opacity` of the ghost's overlay | `Opacity` on its layer |
| `replicas` | A whole number from 1 to 99, or `none` for 1, on a flowchart node | `opacity` of each replica's and each tag's overlay | `Opacity` on their layers |
| `note` | A text, `{ text, as }` or `none`, on a target of the messages, tasks or periods it brackets | `opacity` of each note's overlay | `Opacity` on each note's layer |
| `sweep` | A date in the chart's `dateFormat` or ISO 8601, a task, whose end it names, `start` or `end`, on a gantt chart's tasks | Lowered after the layout to `opacity`, `translate` and `dash` of overlays and the tasks' `opacity` | The same, on their layers |
| `move` | A column's id or label, on a kanban board's cards | Lowered after the layout to the cards' `translate` and the `opacity` of overlays | The same, on their layers |
| `value` | A number, on an XY chart's bars | Lowered after the layout to `opacity` and `dash` of overlays and the bars' `opacity` | The same, on their layers |
| `text` | A text, `""` for the placeholder, or `none`, on a mockup's input, textarea, select, checkbox or radio | `opacity` of each text's overlay, which the mockup draws in the control | `Opacity` on each text's layer |
| `caret` | A whole number of characters, or `none`, on a mockup's input or textarea | `opacity` of the caret's overlay after each number of characters | `Opacity` on each caret's layer |

A property is added only when both players can draw it, and `FrameAt` with it.

A track's `target` is one target or a list of them, such as `[Billing, Ledger]`, which names the elements of each.
A `because` track's target is two nodes or participants, `Cron -> Orders DB`, which no link has to join.

`role`, `badge`, `count`, `meter`, `focus`, `callout`, `group`, `because`, `cut`, `ghost`, `replicas`, `note`, `text` and `caret` hold each key's value from just after its time until the next key, and before the
first key the first key's value. Between two counts a count rolls through the values between, and between two meters of
the same slots a meter fills or drains, as [state actions](#state-actions) says. A text cannot be interpolated, so
`AnimationStates` lowers each state track before a render: every state an element takes is an overlay the renderer
draws after the element, such as `API~badge-0` or `API~count-3`, and an `opacity` track steps the overlay from 0 to 1,
or back, in the millisecond after each change. Both outputs and `FrameAt` read the lowered tracks, so they hold no
property of their own for a state. A flowchart writes a root's overlays in a `g.stm-states` after its nodes, and each
role line after its edge's path. A sequence diagram writes each role line after its message, and the overlays of the
participants' top boxes after the bottom ones. The root's size and view box grow by `StateDrawing.Margin`, so a badge
above the top node is inside them. A mockup draws each `text` overlay, such as `name~text-3`, and each `caret` overlay,
such as `name~caret-4`, in its control after the control's own drawing, which leaves its own text out. They grow
nothing.

### Times

`at`, `begin` and `dur` take seconds, `0.5s`, or milliseconds, `500ms`. `at` and `begin` also take a reference to a
track's `begin` or `end`, plus or minus a time, as SMIL's `begin` does. A track without an `id` is referenced by its
target, such as `A.end`, when it is the only track on that target. STM resolves every reference to an absolute time and
refuses a cycle.

`ease` is `linear`, `ease`, `ease-in`, `ease-out`, `ease-in-out` or `cubic-bezier(x1, y1, x2, y2)`. Both players
have each of these.

### Marks

A mark ends a step at its `at`, which takes the same times and references as a track. The first step runs from 0 to the
first mark, and each later step from the mark before it. The time after the last mark is a last step, labelled
"Step n", when a track still runs in it. `label` is the step's caption, and `from` and `to` name its edge's ends for a
host's caption.

A document of tracks without marks has one step, the whole cycle, so it can be played and paused but not stepped.
The cycle lasts `duration`, or longer when a track or a mark ends after it.

`intro` takes a duration, and is the end of a step before the last. Another value is an `InvalidValue` problem, which
drops it, so a loop repeats every step.

### Targets

An author or an agent names targets from the diagram as it reads it, without adding ids. mermaid gives ids only to
flowchart edges (`A e1@--> B`), so a route is how a target names a sequence message or an edge without an id.

| Target | Meaning |
|---|---|
| A plain name, such as `A`, `e1` or `Orders DB` | The element with that id, else the one node, subgraph, edge, participant or message whose label or text it is |
| `class:<name>` | Every element with that class, by `classDef` and `class` or by `:::` |
| `nodes`, `edges` | Every node, or every edge |
| `msg:<n>` | The `n`th message of a sequence or ZenUML diagram, from 1. `#3` is not taken, because `- #3` is a YAML comment |
| `msg:<first>..msg:<last>` | The messages from the first to the last, in order |
| `note:<n>`, `activation:<n>` | The `n`th note of a sequence diagram in source order, or the `n`th activation it draws in the order they start, from 1. A note is also named by its text |
| `commit:<n>`, `<first>..<last>` | On a git graph, the `n`th commit in the order the commits land, from 1, or the commits from the first to the last in that order, each end an id, a message or `commit:<n>` |
| `task:<n>`, `period:<n>`, `section:<n>` | The `n`th task of a gantt chart or a journey, period of a timeline, or section of one of the three, from 1. `task:2..task:4` names a range, as `msg:` does |
| `<n>`, `<first>..<last>` | On a C4 dynamic diagram, the relation with the number it draws, or the relations from the first to the last, in order. A YAML key or value that is only a number is quoted where it must stay text, such as `mark: { "2": warn }` |
| `A -> B` | The links from A to B: a flowchart's edges or a sequence diagram's messages. `-->` is taken too, so `A-->B` names the same |
| `A -> B -> C` | The links of each hop, in order |
| `B -> A`, where only A has a link to B | The same links, as the reply: a `travel` runs them from B back to A |
| `A -> B \|text\|`, or `A ->\|text\| B` | The links from A to B whose label or message text is `text` |
| `A -> B "GET /orders"` | The route, and the text a step that travels it takes as its label |
| `level:<trail>` | On a diagram drawn one level at a time, such as an OpenAPI spec, the layer of the level the trail names, such as `level:/plans > GET`, and `level:` for the top level, as a step's `drill` writes its tracks |

Each name of a route is a node, subgraph or participant, by its id or else its label. A hop takes the links from its
first name to its second, and only when there are none the links back, so `B -> A` where both directions have a link
names the link from B. A route names each link once, in the direction of the first hop that names it. A track takes
every target, so `target: B -> A` with `travel` runs backwards too, and `AnimationTrack.Reversed` lists the elements a
travel runs backwards. The `"text"` is the step's caption and the travelling token's text.

These are problems, of code `UnknownTarget`, and each says what the diagram has:

| Cause | Message, such as |
|---|---|
| A name that names nothing | `'Biling' names no node of the flowchart: write the id or the label of one of its nodes, Client, API and DB`, with the suggestion `Billing` |
| A label several elements share | `'Server' is the label of a and b: write one of these instead` |
| A hop without a link either way | `API has no edge to Billing. API has edges to Cache and DB, and from Balancer` |
| A hop whose links have another text | `API has no edge to Cache with the text 'hot'. Its edges with Cache have 'miss' and 'hit'` |
| A route with an empty name, two texts on a hop, or a text without its opening quote | What to write instead |

A mark's `from` and `to` and a preset's `from` take a name too, and the steps and the manifest keep the node's id.

### Other graph types

Class, ER and requirement diagrams animate as a flowchart does, because `FlowchartRenderer` draws them. Every preset,
action and highlight plays on them in both outputs. mermaid gives their links no ids, so a link is named by its ends:

| Type | Nodes and groups | `A -> B` names | `\|text\|` matches |
|---|---|---|---|
| Class | Each class by its name, each lollipop's interface by its label, and each namespace | A relation, in the direction it is written: `Animal <\|-- Duck` is `Animal -> Duck` | The relation's label |
| ER | Each entity by its name, and each subgraph | A relationship, from the entity written first | Its role |
| Requirement | Each requirement and element by its name | A relationship, from its source to its target | Its type, such as `satisfies` |

A class's member, an entity's attribute and a requirement's fields are no target. A class diagram's notes are no
target either, so they and their links are visible from the start, as a sequence diagram's notes are. An ER entity is
drawn by the id `ErDB` gives it, such as `entity-CUSTOMER-0`, so its layer and its `stm-anim-N` class carry that id,
while a step's `from` and `to` keep its name. `AnimationScope.Of` builds each type's targets, and `AnimationOrder.Graph`
keys the natural order by source id.

The [numbered marks](enhanced-diagrams.md#the-marks-on-the-parts-of-a-picture) that notes put on a class diagram are a
follower `<part>~marks` of each class, namespace and relation with one, and so are those of a kanban board, a mindmap, a tree
view, an Ishikawa diagram, an event model and a ZenUML diagram of each element an animation can name. The marks of a class's
members are in the follower of the class. It takes the `opacity` tracks of its part and no `translate` or `scale`, so the number can be read while the
part moves. A mark keeps off the overlays of the part's role, badge, count, meter, cut and replicas, and a callout's line
keeps off the mark. The mark of Mermaid's own note is always shown, as the note is, and so
is the mark of a ZenUML group, block or divider and of a card whose id an earlier card has.

In the [enhanced layout](enhanced-diagrams.md#the-er-diagrams-layout) of an ER diagram `ErAnimation` gives the places, the
colours and the lines. An entity plays as its card with every row, a relationship as its line with its signs and its label, and
a subgraph as its area with its title. A `fill` paints a card's head and a `stroke` its outline. The area of a `@group` is no
target, because a comment adds nothing that a step could name, so it is visible from the start. The tables of a
[SQL file](sql.md#config-and-animation) play the same way.

### Gantt charts, timelines and journeys

Diagrams of time play along their time. They have no links, so a target is a name or a number:

| Type | Nodes and groups | Drawn as one element |
|---|---|---|
| Gantt | Each task by its id, its name or `task:<n>` in the db's order, and each section by its name or `section:<n>` | A task's bar and its name, in two layers. A section's title. In the [enhanced layout](enhanced-diagrams.md#the-gantt-charts-layout) the name is a follower of the task, with its other texts, its plan and the lines to it |
| Timeline | Each period by its text or `period:<n>` in the order they are drawn, and each section by its text or `section:<n>` | A period's node, its events and their lines. A section's node |
| Journey | Each task by its text or `task:<n>` in source order, and each section by its name or `section:<n>` | A task's line, face, card, people and label. A section's header. In the [enhanced layout](enhanced-diagrams.md#the-user-journeys-layout) a task is its face, its other parts and the curve to it are a follower, and a section is its bands |

`show: "2020"` brings a timeline's period with its events. YAML reads a bare `2020` as a number, which names the period
too. A journey's `mark` rings the task's face, in the enhanced layout with the number of a score that stands out, and `lowest` and `biggest` pick its tasks by score.

`sweep` moves a gantt chart's playhead:

```yaml
animation:
  steps:
    - label: Design starts the release
      sweep: 2024-01-06
    - label: The UI is built early
      sweep: 2024-01-16
      badge: { at: Build UI, text: early, as: ok }
    - label: Launch
      sweep: end
      note: { span: task:1..task:2, text: two weeks }
```

A sweep's value is a date in the chart's `dateFormat` or in ISO 8601, `2024-01-06` or `2024-01-06T12:00`, a task, whose
end it names, or `end`. The playhead starts at the plan's first start and moves linearly over its step. A task is
hidden until the playhead passes its start. Then its name shows and its bar grows behind the playhead from its start,
and once the playhead has passed its end the bar and the name show whole. A milestone and a vertical marker show whole
once reached. A task the playhead never reaches stays hidden. A step's default label names the tasks the sweep reaches,
in order of their starts, or else the date it moves to.

The model keeps a sweep as one `sweep` track of dates, which `stm animate --expand` writes with ISO dates. After the
layout, `AnimationSweeps` lowers it, as `AnimationMessages` lowers a travel, to what both players draw:

- the playhead, a line down the chart in `info`'s colour, an overlay such as `des1~playhead-0` of the first task, which
  a `translate` track moves along the axis;
- per task, a growth, the bar's middle again as a line as thick as the bar in the bar's fill, such as `des1~grow-0`,
  whose `dash` track draws it from the bar's start as the playhead passes, and a copy of its name, such as
  `des1~name-0`, each with an `opacity` track that shows it from when the playhead reaches the task until it passes its
  end;
- the task's own `opacity`, 0 until the playhead has passed its end, so its bar and its name show whole then.

Each key falls where the playhead passes a task's start or end, linear between, so the dash grows at the playhead's
pace. `GanttModule` gives the time scale and the bars through `DiagramModuleBase.Sweep`, and `GanttRenderer` and
`GanttEnhancedRenderer` draw each growth after its bar, each copy after its name, and the playhead after the bars. In the
enhanced layout a copy holds the task's other texts too, and its plan and the lines to it have copies of their own.

A gantt chart's followers are `<task>~texts` and `<section>~texts`. They take the `opacity` tracks of their task or
section, as [a pie's legend entries](#xy-pie-radar-and-quadrant-charts) do, and no `translate`, because
`GanttModule.FollowerNudge` is 0 by 0. mermaid.js's layout has none. A user journey's followers in the enhanced layout are
`<task>~texts`, which hold the curve from the task before too, and `JourneyModule.FollowerNudge` is 0 by 0 as well.

A note brackets a gantt chart's rows right of it, as a sequence diagram's messages, and a timeline's periods or a
journey's tasks under the diagram, from the left of the span to its right, with its text on a pill below the middle,
as `AttentionDrawing.PlaceNoteBelow` places it. A timeline drawn top down brackets its periods right of it.
In the enhanced layout of a journey the bracket is as wide as the columns of its tasks and not as their quotes.
`GanttAnimation`, `TimelineAnimation` and `JourneyAnimation` build each type's targets and natural order.

### Kanban boards, mindmaps and tree views

A board tells how work moves, and a tree how it branches:

| Type | Nodes and groups | Drawn as one element |
|---|---|---|
| Kanban | Each card as a node and each column as a group, by its id or its label. A card or a column whose id an earlier one has is no target | A card's group. A column's rect and title |
| Mindmap | Each node by its id or its label, drawn by its number in the db's order. Each edge from a parent to its child, `parent -> child` | As a flowchart draws them, because `FlowchartRenderer` draws a mindmap |
| Tree view | Each node by its path, such as `src/lib/util.ts`, or its name, and the db's root by `/`. A path an earlier node has takes ` (2)` and on | A node's row with the line into it. The line down to a node's last child is that child's |

`move` slides cards to the bottom of another column:

```yaml
animation:
  steps:
    - label: Review picks up the login fix
      move: { cards: [Fix login], to: Review }
```

`cards` are targets and `to` names a column by its id or label. A list of such maps moves several groups in one step.
The cards slide by the middle of the step, in the order written. The cards below each card's old place close up by its
height, and a column whose cards no longer fit grows to hold them. The source column keeps its height. Each column shows
the count of its cards on a pill at the right of its title from the start, and a count changes at the middle of the
slide. A `move` to a column that names nothing is an `UnknownTarget` problem that lists the columns, and a `move` on
another type is `PropertyNotApplicable`.

The model keeps a move as a `move` track per card, of the column it stands in. After the layout, `AnimationMoves` lowers
the tracks, as `AnimationSweeps` lowers a sweep, along the `BoardGeometry` `KanbanModule` gives through
`DiagramModuleBase.Board`:

- a `translate` track on each card whose place changes, from its place to its new one over each move;
- per column and height it grows to, a copy of its rect at that height, such as `review~grow-0`, drawn over its rect and
  under its title, which an `opacity` track fades in as the card arrives. The rect's fill and stroke are the same
  colour, so the copy covers the rect without a seam. The root's view box grows by `AnimationMessages.Below` when a
  column grows past it;
- per column and count, a pill with the count, such as `todo~count-1`, shown by an `opacity` track while the count
  holds.

The still draws none of them. `expand` grows a node's subtree out of it level by level:

```yaml
animation:
  steps:
    - expand: Origins
    - expand: Research
      focus: Research
```

Each level takes an equal share of the step. A mindmap's edges into the level are drawn from their parents in the first
half of its share, as `draw` draws them, and its nodes fade in by its middle. The subtree is hidden until then. A node a
later step expands shows with its level, and its own subtree waits for that step. `focus` on a tree's node lights its
subtree with it, in the step form and in a track. `expand` on another type is `PropertyNotApplicable`.
`KanbanAnimation`, `MindmapAnimation` and `TreeViewAnimation` build each type's targets, and `AnimationScope.Branches`
holds a tree's children.

### XY, pie, radar and quadrant charts

A chart's elements have no ids, so a target names one by its label, or by number where the label repeats:

| Type | Nodes | Drawn as one element | `biggest`, and `lowest` |
|---|---|---|---|
| XY chart | Each bar by its category or `bar:<n>`, counted through the bar plots in source order, and each line plot by its title or `line:<n>` | A bar and its data label, in two layers. A line plot's path and its point labels. In the [enhanced layout](enhanced-diagrams.md#the-xy-charts-layout), a bar or a line with the dots of its callouts, and the other texts as a follower | The bars of the largest value, and of the smallest |
| Pie | Each slice it draws by its label or `slice:<n>`, in the order of the sections | A slice's arc and its percentage, in two layers. Its legend entry is an element of its own, `slice:<n>~legend`, that plays the slice's tracks | The slices of the largest value, and of the smallest |
| Radar | Each curve it draws by its name, its label or `curve:<n>` in source order | A curve | The curves that enclose the most area, and the least |
| Quadrant | Each point by its text or `point:<n>` in source order | A point's circle and its text | The points nearest the top right corner, and the bottom left |

In the [enhanced layout](enhanced-diagrams.md#the-xy-charts-layout) of an XY chart, the number and the text of a callout, a
line's name and the texts of its points are a follower, `bar:<n>~texts` or `line:<n>~texts`. It takes the `opacity` tracks
of its bar or its line and no other, so the texts fade with the value and stand still. mermaid.js's layout draws no such
follower. Targets, events and axes are always shown.

A category that two bar plots share names two bars, which is an `UnknownTarget` problem that names both, so a target
names one of them by number. A slice of under 1% of the sum, which mermaid.js does not draw, and a curve without a
value for every axis are no element. A radar ranks its curves by the sum of the products of the radii on neighbouring
axes, which is the curve's area over the sine of the angle between two axes, rounded to 9 places so curves of the same
area tie.

Every animation on a pie shows its slice by moving it along the middle of its arc, `ScopeElement.Pull`, and a slice,
which has `ScopeElement.PullOnly`, takes no ring:

| Preset or action | What a pie draws |
|---|---|
| `build`, `show`, `hide` | The slice slides in from `AnimationReader.ShowSlide`, 40 units, out as it fades in, or out to it as it fades out. Its legend entry fades with it |
| `tour` | Each step pulls its slice out, past 10 units to 15 and back to 10, holds it there for the step, and slides it back as the next one comes out. The rest of the chart and the other legend entries dim, and the slice's entry stays lit and moves towards the pie |
| `point`, `auto`, the highlights `node`, `biggest` and `lowest` | The slice moves 10 units out and back each cycle, and its legend entry moves towards the pie and back with it. Nothing rings it, and `as` is a problem, as [highlights](#highlights) says |
| `highlight` | As a step of `tour`: out to 15 units and back to 10, held until the next step begins |
| `mark` | The slice is pulled 10 units out by the middle of the step and held until the next step begins, with its legend entry moved towards the pie. It takes no role, so it draws no ring, glyph or colour. The role a mark must give is still read, and is no problem on a slice |
| `hang`, `fail` | As `mark`, with no ring. A `hang`'s count and a `fail`'s badge are drawn above and below the slice as on a node |
| `walk`, `flow` | Nothing: the pie has no links, so each is an `OptionNotApplicable` warning |

No action draws a ring on a pie: `AnimationReader` writes no `role` track on a slice.

A legend entry is a target of no step. `PieAnimation.Scope` makes it a `ScopeFollower` of its slice in
`AnimationScope.Followers`, because a track names every layer of its id and the entry moves along another direction
than its slice. After the layout, `AnimationFollowers.Lower` gives it a copy of each of its slice's `opacity` tracks,
with the focus's dims merged in, and of each `translate` track with its values turned into a move of
`AnimationFollowers.Nudge`, 4 units, times the slice's distance over 10 units, at most 4 units, towards the pie.
`PieLayout.LegendNudge` gives the direction: left of a legend on the right or in the centre, right of one on the left,
down from one on top and up from one below. `PieRenderer` draws each entry of a drawn slice in a group of the entry's
classes and a layer of its id, after the title, so the stylesheet output animates the group and the attribute output
cuts it as a layer of its own, which the manifest's `names` give the slice's label. A legend entry of a section
mermaid.js draws no slice of stays still.

A highlight moves a quadrant chart's point towards the top right corner and
back in the same way, because the stylesheet would scale the point's text about the text's own centre and the layered
output about the circle's. A point's circle and its text are two parts of its layer, so a `highlight` step's pulse
scales the circle about its own centre in both outputs.

`set` grows or shrinks an XY chart's bar from its baseline:

```yaml
animation:
  steps:
    - label: The plan for Q3
      focus: Q3
    - label: Q3 came in at 45
      set: { bar: Q3, value: 45 }
      mark: { Q3: fail }
```

It takes a map of `bar` and `value`, or a list of them, and moves each bar it names from the value it shows, its own
before the first `set`, to the value over the first half of the step. A `bar` that names no bar, such as a line plot,
is a `PropertyNotApplicable` problem, and so is a `set` or a `value` track on another type. `build` grows each
position's bars from 0 to their own values in the same way, and shows the line plots.

The model keeps a set as a `value` track of numbers. After the layout, `AnimationBars` lowers it, as `AnimationSweeps`
lowers a sweep, to what both players draw:

- per bar, a growth, a line from the bar's baseline to the plot's far edge as thick as the bar in the bar's fill, such
  as `bar:3~grow-0`, whose `dash` track draws as much of it as the value reaches, with each key's ease. In the enhanced
  layout a bar also has a growth to the other side of zero when a value is there, and a pale bar has a second one inside
  the first, which is then its outline;
- per value the bar holds still at other than its own, a pill with the number beyond the end the value reaches, above a
  bar that stands and right of one that lies, such as `bar:3~value-0`, shown while the bar holds that value. In the
  enhanced layout the pill of a value under zero is on the other side, and a pill stays in the plot;
- the bar's own `opacity`, 1 while it holds its own value and 0 otherwise, and the growth's the other way, so a chart
  that ends on its data ends with the bar the still chart draws. When another action changes the bar's opacity too, as a
  focus on another bar does, the two are multiplied, and the growth and the pill dim with the bar.

`XyChartModule` gives each bar's baseline, far edge and scale through `DiagramModuleBase.Bars`. `XyChartRenderer` and
`XyChartEnhancedRenderer` draw each growth after its bar and the pills after the plots. `XyChartAnimation`, `PieAnimation`, `RadarAnimation` and
`QuadrantAnimation` build each type's targets, and `AnimationOrder.Entries` their natural order.

### Treemaps, Venn diagrams, packets and sankeys

These charts have no ids, so a target is a name, a number where a name repeats, or a sankey's route. Each plays every
preset, action and highlight a node or a link takes, and `point` highlights what the data picks:

| Type | Nodes and groups | `biggest` and `lowest` | Drawn as one element |
|---|---|---|---|
| Treemap | Each tile, a node without children, by its name or `tile:<n>`, and each section by its name or `section:<n>`, numbered in source order. A section is a group of what it holds | The tiles of the largest and smallest value | A tile's or a section's group |
| Venn | Each set by its id, its label or `set:<n>`, and each overlap venn.js draws by its sets joined with `&` in sorted order, such as `Desirable&Feasible`, its label or `overlap:<n>`, numbered in drawing order. Both are nodes | The sets of the largest and smallest size | An area's outline and label, and its text nodes in a layer of the same id |
| Packet | Each field, a block statement, by its label or `field:<n>` in source order | The widest and narrowest fields | A field's rect, label and bit numbers. A field that runs onto the next row is a piece on each row, each a layer of the same id |
| Sankey | Each node by its text. A flow is a link, named by its ends, `Coal -> Electricity`, with its value as its `\|text\|` | The flows of the largest and smallest value | A node's rect and its label, in two layers, and a flow's path |

A Venn overlap's own fill is transparent, so a focus that dimmed the sets around it would leave it paler. A `focus` that
lights an overlap lights its region too: a `StateOverlayKind.Region` overlay, such as `Desirable&Feasible~region`, fills
the overlap's outline once in each of its sets' fills at the set's `fill-opacity`, and fades in over
`FocusLowering.Fade` as the focus lights the overlap and out as it ends. `AnimationScope.Regions` lists the elements
that have one, and `FocusLowering.Light` lowers it after the dim.

`trace` lights the ways between two nodes of a graph:

```yaml
animation:
  steps:
    - label: Where the gas goes
      trace: Gas -> Industry
```

Its value is a route of two nodes. A link is on a way when the first node reaches its start and its end reaches the
second node, each along links in their direction, so `trace` takes every link of every way at once, which a route of
`travel` cannot name. It expands to a `highlight` of each such link and a `focus` on them, which lights their ends and
dims the rest until the step ends. Two nodes without a way between them are an `UnknownTarget` problem, and a type
without links, such as a treemap, a `PropertyNotApplicable` problem.

A module gives what a chart's `point` rings as a `PointPick` of its `Lit` elements, and the reader writes a `node`
highlight of each node and a `path` highlight of each link. A treemap's, a Venn diagram's and a packet's `auto` is
`point`, and a sankey diagram's is `flow` of every flow. `TreemapAnimation`, `VennAnimation`, `PacketAnimation` and
`SankeyAnimation` build each type's targets, natural order, paint and places. A sankey flow's travel and highlight take
its stroke, or its source's colour under a gradient: the stylesheet output takes the gradient's first stop as the
flow's stroke, and `LayerRecording` records a `url(#id)` stroke as the first stop's `stop-color` of that
`linearGradient`, so the manifest and `FrameAt` draw the same. A packet piece in a layer also draws an unpainted rect
over itself and its bit numbers, so a browser and the manifest scale it about one centre.

A treemap with `%% @view bars` takes the same targets and plays the same animations. A tile or a section is its bar with its
name, its value and its share, and [the treemap's bars](enhanced-diagrams.md#the-treemaps-bars) says where a mark and a badge
stand. With an `animation` block every value keeps its own bar, so each can be named.

The browser check holds the treemap, Venn and packet cases. It leaves out sankey diagrams: the stylesheet output blends
the flows over the labels with `mix-blend-mode: multiply`, which the attribute output has no form of, so the labels
under a moving trail differ, as `SankeyRenderer` says. `AnimationChartPartsTests` holds the sankey forms.

### Ishikawa diagrams, Cynefin diagrams, Wardley maps and swimlanes

These types get the basics: a natural order, their targets named by text and by `A -> B` where they have links, every
step action and the highlights, in both outputs.

```yaml
animation:
  steps:
    - show: Blurry Photo
    - expand: Equipment
      mark: { Lens: warn }
    - highlight: Equipment/Lens/Dirty lens
      callout: { at: Dirty lens, text: clean it }
```

| Type | Nodes and groups | `A -> B` names | Drawn as one element |
|---|---|---|---|
| Ishikawa | The effect by its text, and each cause by its text or its path, the texts of the causes above it and its own joined by `/`, such as `Equipment/Lens`. A path an earlier node has takes ` (2)` and on | Nothing: the diagram has no links | The head. A cause of the effect's line and labelled box. A cause below it, its bone and text |
| Cynefin | Each domain by its name, such as `complex`, or its label, `Complex`. Each item the diagram draws by its text or as `<domain>/<text>`, and confusion's `+N more` badge as `confusion/more` | A transition, from the domain written first, with its label as its `\|text\|` | A domain's label and its descriptions, in two groups. An item's badge. A transition's arrow and label |
| Wardley map | Each anchor and component by its name | A link, from its first name to its second, with its label as its `\|text\|`. `evolve:<name>`, or `<name> evolves`, names a component's `evolve` arrow, an edge from the component to itself | A node's group. A link's line, and its label in a second group. An `evolve`'s arrow |
| Swimlane | A node as a flowchart's, and each lane, a subgraph, as a group | An edge, as a flowchart's | As a flowchart draws them, because a swimlane is a flowchart with the `swimlane` layout |

An Ishikawa cause's causes are its branches, so `expand` grows them out of it level by level and a `focus` on it lights
them. A Cynefin domain's quadrant, the boundaries and the confusion ellipse are no target, nor are confusion's items
past its third, which the diagram does not draw. A Wardley map's pipeline box and the links in it, its notes, its
annotations and its accelerators are no target, so they are visible from the start. A Cynefin transition and a Wardley
link have no id, so a route names them by their ends, as `complex -> complicated`.

`IshikawaAnimation`, `CynefinAnimation` and `WardleyAnimation` give the scopes, the order, the paint and path of each
link and the place of each element. `IshikawaRenderer`, `CynefinRenderer` and `WardleyRenderer` put each element in its
layer and, in the stylesheet output, in a group of its class, and a link's line carries `data-edge`. A domain's label
and descriptions, and a Wardley node's label beside its circle, are text a group's box takes in the browser and not in
the manifest. So when a track scales an element, each of its groups ends with an unpainted rect four pixels round the
whole element, `AnimationStylesheet.WriteExtent`, which gives both players the same centre. The render context's
`Scaled` names the elements a scale track names, so a still or an unscaled element draws no such rect.

The browser check leaves out a standing `node` highlight on these types. While its group breathes, Chromium draws
the scaled text a pixel off, and draws a Cynefin domain's descriptions italic where the attribute output draws them
upright. It holds a swimlane's travel along `Browse -> Pay -> Pick` and a focus on a lane. A travel along the edge from
`Pay` to `Invoice` of `swimlanes/docs-swimlanes-001`, which runs down the lanes' right border, fails it: from the start
of the animation, Chromium draws the lanes' top border and the arrowheads a pixel from where `FrameAt` draws them.
`AnimationIshikawaCynefinWardleyTests` holds those forms in both outputs. The check counts a Wardley component's circle
as no travel dot.

### Railroad and event modeling diagrams

These types get the basics too: a natural order, their targets named by text and by `A -> B` where they have links,
every step action and the highlights, in both outputs.

```yaml
animation:
  steps:
    - show: number
      mark: { number/sign: warn }
    - expand: digit
      callout: { at: "9", text: the last digit }
```

| Type | Nodes and groups | `A -> B` names | Drawn as one element |
|---|---|---|---|
| Railroad | Each rule by its name, as a node. Each terminal, nonterminal and special box by its text, or as `<rule>/<text>`, such as `number/digit`. An id an earlier rule or box has takes ` (2)` and on | Nothing: a rule's lines join no two targets | A box. The rest of a rule: its name, markers and lines |
| Event modeling | Each frame by its name, such as `"01"`, or its entity's name, such as `AddItem`. Each lane, as a group, by its label, such as `Events` or `"Stream: Cart"`, with ` (2)` and on after a label an earlier lane has | A relation, from its source frame to its target frame | A frame's box. A lane's rect and label. A relation's line |

A rule's boxes are its branches, so `expand` grows them out of the rule and a `focus` on the rule keeps them lit. A
rule's lines are no target, and a box has no lines of its own. An exception `a - b` draws a terminal `-`, named
`<rule>/-`, and a PEG lookahead a special box such as `? !"x" ?`. A frame name of digits is quoted in YAML where a
number would lose its zeros. A frame's lane is a group, so a `focus` on a lane lights only the lane. A relation has no
id, so a route names it by its ends, as `01 -> 02`. An event modeling diagram's data, notes and given-when-then blocks
are no target.

`RailroadAnimation` and `EventModelingAnimation` give the scopes, the order, a relation's paint and path and the place
of each element. `EventModelingRenderer` puts each lane, box and relation in its layer and, in the stylesheet output, in
a group of its class, and a relation's path carries `data-edge`. `RailroadRenderer` puts each box in its layer. A rule's
boxes sit inside its drawing, so the rule's layer is cut round them: each run of lines between boxes, and then the
name, markers and joining lines, is a span of the rule's layer in a group of its class. When a track scales a rule,
each of those groups ends with `AnimationStylesheet.WriteExtent` of the whole rule, moved into the group's own
coordinates, so the browser and the manifest scale every part about the rule's centre.

### Mixing the two

A document may have a preset or steps and tracks together. STM expands the basic form first and applies the tracks
after it. A track replaces what the basic form gave on the same target and property: an expanded track goes when a
track of the same property names every element it names. The steps are the basic form's, unless the document has
marks, which replace them. A document has a preset or steps, not both. The basic form includes the
[highlights](#highlights), whose tracks follow the steps' and replace them as a block's own track does.

## The resolved model

Every form resolves to one model, which the players read and which the parsed document holds as `DiagramAnimation`:

```csharp
public sealed record DiagramAnimation                       // MermaidDocument.Animation, null without a block
{
	public TimeSpan Duration { get; }
	public bool Loop { get; }                                 // true unless loop: false
	public TimeSpan Hold { get; }                             // hold, or stepDuration, or 1s
	public TimeSpan Intro { get; }                            // the end of a step before the last, or 0
	public IReadOnlyList<AnimationTrack> Tracks { get; }      // absolute times, known targets
	public IReadOnlyList<AnimationStep> Steps { get; }        // in time order, without gaps; none when the block plays nothing
	public IReadOnlyList<AnimationProblem> Problems { get; }
	public IReadOnlyList<AnimationEnding> Endings { get; }    // none without endings; the block's own are the first's
}

public sealed record AnimationStep(TimeSpan Begin, TimeSpan End, string Label, string? From, string? To);

public sealed record AnimationEnding
{
	public string Name { get; }
	public AnimationRole? Role { get; }                       // as
	public TimeSpan Begin { get; }                            // the end of the shared steps
	public DiagramAnimation Animation { get; }                // the ending played whole, without endings or problems
}
```

`From` and `To` are the source ids of the ends of the step's first `travel`, or of a mark's `from` and `to`.

`stm animate --expand <file>` prints the source with its basic form replaced by the tracks and marks it expands to, in
the same YAML, as `Mermaid.ExpandAnimation` gives it. It replaces the lines of the `animation:` entry and keeps every
other line. Times are written to the tick, so the expansion parses to the same tracks and steps. `stm animate --resolve
<file>` prints the resolved model as JSON: `duration`, `loop`, and `hold` and `intro` in seconds, the `steps` as the manifest writes
them, and the `tracks`, each with its `id`, `target`, the ids of the `elements` it names, `property`, `begin` and `end`,
and its `keys`, as the manifest writes them, or its `travel` span. A block with endings also has `endings`, each with
its `name`, `as`, `begin`, `duration`, `intro`, `steps` and `tracks`. The expansion is a pure function of the document, so
two runs on one source print the same text. Both print the block's problems to stderr as `--check` does.

## Problems

STM checks the block when it parses the document, because every target is an id, a label, a class, a message number or
a route through them.
So an author or an agent sees each problem on `Parse`, before anything is drawn, and the same text gives the same
problems under every layout engine and output.

```csharp
public readonly record struct AnimationProblem(
	AnimationProblemCode Code,
	DiagnosticSeverity Severity,
	string Message,
	int Line, int Column, int Length,     // the span in the frontmatter
	string? Path,                         // the place in the block, such as "tracks[2].travel.begin"
	string? Suggestion);                  // "e2", when one id is close to the unknown one
```

| Code | Severity | Cause | What is dropped |
|---|---|---|---|
| `UnknownTarget` | Error | A target names nothing | The track, or the action |
| `UnknownReference` | Error | `at` or `begin` names no track | The track or the mark |
| `ReferenceCycle` | Error | References that depend on each other | Every track in the cycle |
| `PropertyNotApplicable` | Error | A property the target cannot take, such as `travel` on a node | The property |
| `InvalidValue` | Error | A value outside the property's grammar, such as a colour `SchemeColor.Parse` refuses | The keyframe |
| `OptionNotApplicable` | Warning | A preset option that does not apply to the type or the preset, such as `path` on a packet diagram, `reveal` on a gantt chart or `as` on `walk`, or `point` without a target on a type with nothing to pick. Also a travel's dot, a token, a `stream` or dashes in a flowchart with `%% @view matrix`, which highlight the edge's cell instead. It is reported once, and not for what `auto` picks | The option, or the preset. For a matrix, the first such action or track |
| `OptionNotApplicable` | Warning | A preset with nothing to play on the diagram, such as `flow` on a pie chart. The message says why and names the presets that do play there, which STM finds by trying each on the diagram: `flow has nothing to play on this pie chart, which has no links: write build, tour or point`. When the preset plays without `path`, `only` and `from`, the message names the ones the block gives instead: `'only' leaves walk nothing to play on this flowchart: change it, or remove it`. `auto` never reports it, because it plays `build` then | The preset, so the block has no step and no track |
| `OverlappingTracks` | Warning | Two tracks on one target and property that overlap in time. A travel without a dot, a token, a stream or a link change only lights its path and overlaps nothing | The earlier track, from the overlap on |
| `LimitExceeded` | Error | Past `ResourceLimits.MaxAnimationTracks`, `MaxAnimationKeyframes`, which counts marks too, or `MaxAnimationDuration` | The whole block, so the diagram is still |

These rules keep the problems few:

- A problem drops only the part it is in, and the rest plays.
- A reference to a part a problem dropped is not reported again.
- There are two severities. Error means something was dropped. Warning means STM chose for the author.
- What the design means to happen is never a problem. A track that replaces what a preset gave is the mixing rule,
  not an overlap, and an element no track names stays visible.
- A suggestion is given only when one id is close, as a compiler suggests a name.
- Each code's message says what to write instead, and the JSON Schema of the block,
  [`animation.schema.json`](animation/animation.schema.json), finds the same shapes in an editor.

`RenderOptions.Animation` and `MermaidOptions.Animation` take an `AnimationOptions`, modelled on `StrictStyling`:

| Option | Default | Meaning |
|---|---|---|
| `Enabled` | `true` | `false` draws the final state and writes no animation. |
| `Autoplay` | `true` | The animation plays on load: the stylesheet output plays its cycle once with no host, and the `metadata` element and the manifest say `"autoplay": true`, so a host's player plays and loops it. `false` starts paused at the final state. |
| `OnProblem` | `Drop` | `Drop` draws what is valid and adds each problem to `RenderOptions.Diagnostics` with its code. `Refuse` throws `MermaidParseException` on the first Error, for a pipeline that should fix the source before it ships. |
| `Ending` | `null` | The name of the [ending](#endings) the render plays. `null` plays the first, and so does a name the block has no ending of, with a warning in `RenderOptions.Diagnostics`. |

`stm animate --check <file>` prints each problem as a compiler does, `<file>:<line>:<column>: <severity> <code>:
<message>`, with `(did you mean 'e2'?)` after a suggestion, and exits with 1 on an Error. `--json` prints a JSON array
of the fields of `AnimationProblem` for an agent: `code`, the code's name, `codeName`, such as `STM-A001`, `severity`,
`message`, `line`, `column`, `length`, `path` and `suggestion`.

No value from the block reaches a stylesheet as text. The CSS writer builds every rule from the typed model, as
`CssDeclaration` requires, and colours pass `SchemeColor.Parse`.

## Playing, pausing and stepping

A host with controls plays, pauses, seeks and steps the same way in both outputs:

- The diagram plays from 0 as soon as it is shown when `autoplay` is true, which is `AnimationOptions.Autoplay`'s
  default, so a diagram in a chat moves without a click. With `autoplay` false it starts paused at its final state, so
  a reader who never presses Play sees the whole diagram. A host that wants the first frame instead seeks to 0.
- Play plays on from where Pause left it, or from 0 at the final state.
- At the end of the cycle, a `loop` diagram holds the final state for `hold`, seeks to `intro` without a fade and plays
  on, so the intro plays once per Play. A diagram without `loop` stops at its final state.
- Pause stops where the cycle is. Next and previous seek to the end of the next or the previous step, and pause.
- With reduced motion, Play and next and previous jump from step end to step end with no motion between, holding each
  step for its duration while playing. A loop holds the last step for `hold` and jumps to the end of the first step
  after the intro.

`FrameAtStep(n)` is `FrameAt(Steps[n].End)`, the still a viewer sees at step `n`. It serves reduced motion, and a host
that exports or prints a flow as a series of stills.

## The stylesheet output

STM writes one scoped `@keyframes` rule per animated element and property, and the element gets the animation through
a class of its own, as `FlowchartStyles.ElementRules` keys `stm-style-N`. CSS cannot chain one animation's start to
another's end, so each element's start is folded into its keyframes. Every animation has the cycle's length, and its
keyframe percentages place its changes in the cycle. A `travel` dot is a `circle` with `offset-path` set to the edge's
path and `offset-distance` animated from 0% to 100%.

`AnimationStylesheet` builds it:

- Each element a track names gets the classes `stm-anim stm-anim-N`, numbered in document order. The renderer puts
  them on a `g` around each part it draws: a node, a subgraph, an edge's path and its label, a message's text and
  line, and a participant's drawing at the top and the bottom. A participant's lifeline gets `stm-anim-N-fade`, which
  only its opacity animates, so a `scale` does not stretch it. Each state overlay gets the next classes after the
  scope's elements, its followers, such as a pie's legend entries and the texts of a gantt task, a message, an XY chart's value or a journey's task, and its layers, such as a mockup's pointer, on a `g` around it, and the `metadata` names it as the manifest does.
- `opacity`, `translate` and `scale` animate that group. `translate` and `scale` are CSS's own properties, with
  `transform-box: fill-box` and `transform-origin: 50% 50%`, so they compose with the `transform` attribute of what is
  inside and scale it about its centre. `fill`, `stroke`, `stroke-width` and `dash` animate the shapes inside: a node's
  and a participant's outline, a subgraph's rectangle, and an edge's or a message's line. A keyframe of `inherit` is the
  element's own paint as the theme gives it, because CSS's `inherit` would take the parent's.
- A `travel` writes, after the path and in its group, a highlight, a copy of the path with `pathLength="1"` whose
  `stroke-dashoffset` goes from 1 to 0 with the dot, and the dot. Each shows from a millisecond after its begin, so the
  frame at the step before ends without it. The dot hides at its end, and the highlight a millisecond after its
  `until`, or not at all when that is past the cycle. Both show and hide by `visibility`, not `opacity`. Chromium gives an
  element with an `opacity` animation a layer of its own, snapped to whole pixels, which moves what the layer covers
  by part of a pixel.
- A keyframe's percentage is the millionth under its time, so a seek to a step's end shows that step's values. A
  browser's progress at the seek can fall a hair short of the exact share: Chromium takes 4.8 s of 6 s as
  0.7999999999999999, under a key at 80%. 0% and 100% stay.

A close focus wraps the module's drawing and the overlays beside it in a `g` with the classes
`stm-anim stm-anim-view`, after the `metadata` element, whose one animation moves `translate` and `scale` with
`transform-box: view-box` and `transform-origin: 0 0`, so a point `p` is drawn at `translate + scale · p` in the root's
view box. Its keyframes are the manifest's `view` keys. In a diagram with a frame, the `g` is inside the group that
`FramedPicture` moves and clips, so its keyframes are in the picture's coordinates, as every other place of the animation
is, and the manifest's are in the root's.

With `Autoplay`, the default, every animation is written with `animation-play-state: running`, a delay of 0 and
`animation-fill-mode: both`, so the browser plays the cycle once on load and stays at the final state. Without it, each
is written paused with a delay of minus the cycle's length, so the browser draws the final state. Each runs one
iteration either way. CSS cannot wait `hold` between iterations or start one at `intro`, so the stylesheet output does
not loop by itself: a host loops it as the next paragraphs say. ipjohnson/SplashTheMusical#509 decides whether a
player without script ships.

The SVG carries its steps in a `metadata` element with the class `stm-animation`, holding the manifest's `version`,
`duration`, `autoplay`, `loop`, `hold`, `intro`, `steps` and `names` as JSON. A browser host reads it and drives the
animations through the Web Animations API: `svg.getAnimations({ subtree: true })`, `pause()`, `play()` and
`currentTime`. It loops by seeking to `intro` after `hold` when the last animation finishes.

```html
<svg id="login" ...>
  <metadata class="stm-animation">{"version":1,"duration":1.6,"autoplay":true,"loop":true,"hold":0.8,"intro":0.8,"steps":[{"begin":0,"end":0.8,"label":"Client","from":null,"to":null},{"begin":0.8,"end":1.6,"label":"POST /login","from":"Client","to":"API"}],"names":{"Client":"Client","API":"Auth API","e1":"POST /login"}}</metadata>
  ...
</svg>
```

- The element is a child of the root `svg`, and there is one, only in the stylesheet output of a document with an
  animation and `AnimationOptions.Enabled`. Its text is the JSON, escaped as XML text, so `textContent` returns it.
  `metadata.schema.json` is its schema, and each member equals the manifest's of the same name.
- Of a block with endings, it also holds `ending`, the index of the ending the SVG plays, and `endings`, each with its
  `name`, `as` and `begin`, as the manifest has them without their manifests. A host that offers another ending renders
  the diagram again with `AnimationOptions.Ending`.
- The host drives each animation of `svg.getAnimations({ subtree: true })` whose `animationName` starts with
  `<svg id>-stm-anim-`, the names of the scoped `@keyframes` rules. mermaid's own `dash` and step animations are not
  among them.
- Each of them is one cycle long. The frame at time `t` of the cycle is `currentTime = t * 1000 + delay`, where `delay`
  is the animation's `effect.getTiming().delay`. Without `Autoplay`, and with reduced motion, the delay is minus the
  cycle's length, so the `currentTime` of 0 the browser starts with is the final state.
- When `autoplay` is true the host plays from 0 as it attaches. Pause is `pause()` on each, Play is `play()` on each and
  then the frame at 0, and next and previous are the frame at the step's `end`, paused. Play comes before the seek
  because `play()` moves a `currentTime` before 0 to 0, which a negative delay makes the final state. When the last one
  finishes and `loop` is true, the host waits `hold` seconds, plays each and seeks it to `intro`.

```js
const svg = host.querySelector("svg");
const meta = JSON.parse(svg.querySelector(":scope > metadata.stm-animation").textContent);
const animations = svg.getAnimations({ subtree: true })
  .filter(a => a.animationName?.startsWith(`${svg.id}-stm-anim-`));
const seek = t => animations.forEach(a => {
  a.pause();
  a.currentTime = t * 1000 + a.effect.getTiming().delay;
});
seek(meta.steps[2].end);
```

A `prefers-reduced-motion: reduce` rule hides every `travel` dot and keeps the animations paused with a delay of minus
the cycle: those of each `stm-anim` group, dot and highlight, and those of the shapes a paint track animates inside a
group, with `!important`, so the browser draws the final state with or without `Autoplay`, and a host's seeks
still land on each step's end.

An `@media print` rule, after it, does the same with a delay of minus the last step's end, so a printed page shows how
the story ends, `FrameAtStep` of the last step, and not whichever frame was playing. CSS no longer sets the play state of an
animation a host has paused or played through the Web Animations API, so such a host picks its own print frame.

A screen reader hears the story once, in order. The root's `desc`, which mermaid.js writes from `accDescr`, gets a line
per step after the author's text, `1. ` and the step's label, and a step whose label is blank has none. The root's
`aria-describedby` names it, also when the document has no `accDescr`. Of a block with endings, a line `Ending: ` and
the played ending's name comes before the first of its own steps. Each travel's dot and highlight carries
`aria-hidden="true"`, so the accessibility tree has neither. The attribute output, and an animation that is not
`Enabled`, keep the author's `desc` alone, because they draw no story.

`CssDeclaration.Animated` makes `offset-path`, `offset-distance`, `transform-box`, `transform-origin`, `translate`,
`scale` and the `animation-*` properties, each held to a grammar of its own, and only the animation writer calls it.
Neither a theme nor the source can give one of them, and the sanitizer keeps an `animation-name` only when it starts
with the SVG's id. `SvgValues` gets the element `metadata`, which the sanitizer keeps with its text alone, and the
attribute `pathLength`.

## The attribute output and the Flutter player

### What STM writes

A host calls `Mermaid.Render` for every diagram, with no option that says whether it animates, and reads the result:

```csharp
RenderedSvg rendered = mermaid.Render(source, new RenderOptions { Output = SvgOutput.Attributes });
if (rendered.IsAnimated)
{
    Play(rendered.Animation.Base, rendered.Animation.Layers, rendered.Animation.Manifest);
}
else
{
    Draw(rendered.Svg);
}
```

`RenderedSvg.Svg` is the SVG of the output the options name, the string `RenderSvg` gives, which in the stylesheet
output plays the animation with CSS. `RenderedSvg` is a struct, so a diagram that does not animate allocates what
`RenderSvg` does, which `AnimatedSvgTests` holds. When the diagram animates, `RenderedSvg.Animation` is an
`AnimatedSvg`, which holds three things as separate strings, so a host can cache the SVGs and send the manifest alone.

- `Base`, an SVG with the elements no track touches that the still draws before the first animated element.
- `Layers`, the rest of the still in its own order, each with the base's `viewBox` and size: a run of one animated
  element's elements, by the element's id, or a run of elements no track touches, by the id `static:<n>`.
- `Manifest`, a JSON document.

The root of the base and of each layer has a `width` and `height` equal to its `viewBox`'s width and height, as every
root of the attribute output has, so a player that paints in `viewBox` units over them draws at scale 1.

`AnimatedSvg.WriteBundle` writes all three as one JSON document, the manifest with each layer's SVG inlined under
`svgText`, for a host that gets one document over the wire.

The base and the layers drawn on top of each other in manifest order are the final state, the same as the still
attribute output: each element of the still is in exactly one of them, with the same bytes and the same groups around
it, and they draw in the still's order. A diagram with [state actions](#state-actions) is the exception: its base and
layers draw every state an action gives, each a layer of its overlay's id whose `opacity` track the player applies, and
the still attribute output draws only the states that show at the end of the cycle, so a host without the player draws
the final state.

- The renderer of each type marks the elements of each animated element with `SvgWriter.BeginLayer` and `EndLayer`,
  and `LayerRecording` records where they are in the still attribute output. `LayeredDocument` walks the still's
  elements in order and cuts it where the owner changes: an element inside a mark belongs to the marked element, a
  group with a mark inside it is cut through, and any other element is untouched. The untouched elements before the
  first animated one are the base, and each later run of untouched elements is a `static:<n>` layer, `n` counting from
  0. An empty `g` or `defs` draws nothing, so it stays with the run before it. A flowchart marks each node, subgraph,
  edge path with its markers and edge label, and a sequence diagram each participant's groups and each message's text,
  line and arrowhead.
- An animated element whose elements are apart in the still has a layer per run, each with the element's id. A
  flowchart edge's path and its label are in different groups, so an edge has two layers. A player applies an id's
  tracks to each layer with that id.
- The base and the layers are cut from the attribute output of the options, or `SvgOutput.Attributes` when they name
  the stylesheet output, without `LookOptions.CompactOutput`, as `RenderSvg` writes it without compact output. When
  that is `RenderedSvg.Svg`, which needs the attribute output, no compact output and no [state](#state-actions) or
  [message actions](#message-actions), one render gives both. Otherwise the layers take a second render, which reports
  nothing to `RenderOptions.Diagnostics` but the warning that [mermaid.js's edge animations](#what-mermaidjs-has-today)
  were left out. A flowchart whose source has no edge animation and no animation block is rendered once, as
  `FlowchartEdgeAnimations.MayAnimate` reads the source without a layout.
- A diagram without an animation block and without mermaid.js's edge animations, with `AnimationOptions.Enabled` off,
  or whose animation was dropped or lasts no time does not animate: `RenderedSvg.Animation` is `null`.
- `RenderedSvg.Svg`, and the base, the layers and the manifest together, are each held to
  `ResourceLimits.MaxOutputLength`, and both renders to one deadline and the token as `RenderSvg` is.
- `stm render --animated -o <folder>` writes `base.svg`, the layers and `manifest.json`, and `--bundle` the bundle.
- Of a block with endings, `Render` plays the ending `AnimationOptions.Ending` names, or the first, and renders each
  other ending as an `AnimatedSvg` of its own, in a render that reports nothing to `RenderOptions.Diagnostics`. `AnimatedSvg.Endings` lists every ending with its name, role,
  `Begin` and the `AnimatedSvg` that plays it, and every render of the list has the same list. `stm render --animated`
  writes each other ending's files to the folder `ending-<n>`, `n` counting the endings from 0.

### The manifest

```json
{
  "version": 1,
  "svg": "base.svg",
  "viewBox": [0, 0, 420, 120],
  "fontFamily": "Liberation Sans",
  "duration": 1.6,
  "autoplay": true,
  "loop": true,
  "hold": 0.8,
  "intro": 0.8,
  "steps": [
    { "begin": 0, "end": 0.8, "label": "Client", "from": null, "to": null },
    { "begin": 0.8, "end": 1.6, "label": "POST /login", "from": "Client", "to": "API" }
  ],
  "names": { "Client": "Client", "API": "Auth API", "e1": "POST /login" },
  "layers": [
    { "id": "e1", "index": 0, "svg": "layer-0.svg", "path": "M164,34.5L200,34.5", "stroke": "#333333", "strokeWidth": 2 },
    { "id": "e1", "index": 1, "svg": "layer-1.svg" },
    { "id": "Client", "index": 2, "svg": "layer-2.svg" },
    { "id": "API", "index": 3, "svg": "layer-3.svg" }
  ],
  "tracks": [
    { "layer": "Client", "property": "opacity",
      "keys": [ { "t": 0, "v": 0 }, { "t": 0.4, "v": 1, "ease": [0, 0, 0.58, 1] } ] },
    { "layer": "API", "property": "opacity",
      "keys": [ { "t": 0.8, "v": 0 }, { "t": 1.2, "v": 1, "ease": [0, 0, 0.58, 1] } ] },
    { "layer": "e1", "property": "opacity",
      "keys": [ { "t": 0.8, "v": 0 }, { "t": 1.2, "v": 1, "ease": [0, 0, 0.58, 1] } ] },
    { "layer": "e1", "property": "travel", "begin": 0.8, "dur": 0.8, "ease": [0, 0, 1, 1],
      "dot": { "r": 4, "fill": "#333333" }, "highlight": { "width": 4, "opacity": 0.6, "until": 1.6 } }
  ]
}
```

- Times are seconds from the start of the cycle, already resolved. `duration` is the end of the last step, without
  `hold`.
- `autoplay` is `AnimationOptions.Autoplay` of the render: whether the player plays when it shows the diagram. `loop`,
  `hold` and `intro` are `DiagramAnimation`'s: a looping player holds the final state for `hold`, seeks to `intro`
  without a fade and plays on. `intro` is 0 or the end of a step before the last.
- `steps` is `DiagramAnimation.Steps`. `names` gives the label of each id a step's `from` or `to` names and of each
  animated layer's id, a pie's legend entry the label of its slice, so a host can write a caption such as "Step 2 of 6: Client → Auth API · POST /login". A
  state overlay's id has the label of the element it is drawn on, a mockup's focus ring `<id>~ring-0` its control's
  label, and its `pointer` the name `Pointer`. A `static:<n>` id has no name.
- `svg` names the base SVG, `base.svg`, and a layer's `svg` its file, `layer-<index>.svg`. In the bundle
  `AnimatedSvg.WriteBundle` writes, `svgText` holds each SVG's text in their place.
- `fontFamily` is `SvgOutput.FontFamily` of the render, `Liberation Sans` by default: the one family every `text` of
  the base and the layers names, which STM measured the labels with. A host draws the labels in it, or in a font with
  its metrics, without reading an SVG.
- A layer's `index` is its position in `layers`, from 0. It is unique in the manifest, so a host addresses one layer by
  it in both forms. A layer's `id` names its element and is not unique, because an element whose elements are apart in
  the still has a layer per run.
- Layers follow the order of their elements in the still SVG, so the base and the layers stacked in manifest order
  draw the still. An edge's path with its markers is one layer and its label another, both with the edge's id. A
  sequence message's layer, whose id is `msg:<n>`, holds its text, its line and its arrowhead. A `static:<n>` layer
  holds elements no track touches, and no track names it.
- A track's `layer` names every layer with that id, and a player applies the track to each of them.
- `ease` is always the four numbers of a cubic Bézier, so the player has one easing function. A track's first key has
  no `ease`, and each later key has the ease of the change from the key before it. Before the first key the value is
  the first key's, and after the last the last key's.
- An element that `flow`, `travel`, `dash`, `fill`, `stroke` or `stroke-width` animates carries the data the painter
  needs on the one of its layers that holds the shape: its path in diagram coordinates, its resolved paint, and `dash`
  when the path is dashed. The shape is the element's first line or path for an edge or a message, and its first shape
  for any other element, with the transforms of its groups applied. A line has no `fill`. The painter redraws that
  layer, and the element's other layers keep their SVG.
- An element that `scale` animates carries its `center`, the centre of the box of its shapes in diagram coordinates,
  which the scale is about, on the same layer, or on its first layer when it has no path.
- When a layer has several tracks of one property, its value at `t` is that of the track whose keys span `t`, else of
  the last one that ended before `t`, else of the first one. `inherit` is the layer's resolved paint.
- A `travel` dot is drawn while `begin < t < begin + dur`, and its highlight while `begin < t <= until`. So the frame
  at a step's end shows the step's highlight and not the next step's.
- A `travel` with `reverse: true` runs a reply: its dot goes from the path's end to its start, and its highlight is
  drawn from the path's end up to the dot. A forward travel has no `reverse`.
- The step at time `t` is the first step whose `end` is at least `t`.
- `view`, present only when a close focus moves the view, is `{ "keys": [ { "t": 0, "v": [x, y, scale] }, ... ] }`:
  the player draws a point `p` of the diagram at `(x, y) + scale · p` in the `viewBox`, moving the base and every layer
  alike. In a diagram with a frame it also has a `box`, the picture's `[x, y, width, height]` in the `viewBox`: the player
  cuts what it moves off at the edge of that box, and leaves each layer with `"fixed": true`, which holds the frame, where
  it is. The keys read as a track's, the first at 0 without an `ease`, and each number is interpolated on its own.
- Colours are `#rrggbb` or `#rrggbbaa`.
- `ending` and `endings`, present only for a block with [endings](#endings): `ending` is the index of the ending the
  manifest's steps and tracks play, and `endings` lists every ending in source order with its `name`, its `as` or
  `null`, and its `begin`, the end of the shared steps. Each other ending that animates has its `manifest`: a whole
  manifest in the same form, whose files are in the folder `ending-<n>`, such as `ending-1/base.svg`, and whose own
  `endings` have no `manifest`. A player switches endings by playing that manifest.
- `version` changes only when a reader of an earlier version would read the manifest wrongly. A new member comes with
  a change of the schema, and a reader ignores a member it does not know.

### The Dart player

The player is STM's. It is part of the Flutter viewer, the pub package `splash_the_musical_viewer` under
`viewers/flutter`, which [viewers.md](viewers.md) describes. The owner chose on 2026-12-21 that the viewer and its
player live in STM and that AgentDriver uses them. Its timing is the player's timing of `src/SplashTheMusical.Viewer`,
which the web viewer shares. It draws the diagram and nothing else. The buttons and the caption are the host's, in the
host's own look.

The host drives it through `StmDiagramController`, which it passes in or reads from the widget:

| Member | Meaning |
|---|---|
| `play()`, `pause()`, `toggle()` | Play on from where it paused, or from 0 at the end of the cycle, and stop |
| `seek(t)` | Show the frame at `t` seconds, paused |
| `nextStep()`, `previousStep()`, `goToStep(n)` | Seek to the end of the next, the previous or the `n`th step |
| `currentStep` | A listenable index into `steps`, for the caption and the buttons |
| `isPlaying` | A listenable flag, for the Play and Pause button |
| `time` | A listenable time of the cycle in seconds |
| `canGoNext`, `canGoPrevious` | Whether a step ends after or before the time |
| `steps`, `names`, `duration`, `isAnimated` | The manifest's, for the caption |

The kernel's `PlayerTiming` keeps the time, so the player plays from 0 when it shows the diagram when the manifest's
`autoplay` is true, and otherwise starts paused at the final state. It loops as the manifest's `loop`, `hold` and
`intro` say, as [playing, pausing and stepping](#playing-pausing-and-stepping) sets out.

- The render isolate gives the widget the `AnimatedSvg` with the still. The widget decodes the base and each layer to a
  picture once, and a `CustomPainter` draws them in manifest order under the camera's one `Transform`.
- At each frame the controller asks `AnimatedSvg.StateAt(t)` for the state of every layer at the time the kernel gives:
  its opacity, its transform in the root's coordinates, its shape's paint when a track changes it, and the running
  travels' highlights and dots, with the view's transform. These are the values `FrameAt(t)` writes into the still,
  from the same C#, so the player has no track or easing code of its own.
- A layer with an opacity below 1 is drawn in a layer of that alpha, and one with a transform under it. A `static:<n>`
  layer does not move. The view moves every layer but the `AnimatedLayer.Fixed` ones, clipped to `AnimationView.Box`.
- `AnimatedLayer.Shape` cuts the layer that holds an element's shape into what comes before the shape, the shape, its
  markers and the rest, each an SVG of its own. While a paint, dash or travel track runs, the painter draws the parts
  before the shape, then the shape from its outline with `path_parsing` and the state's paint, dashed with
  `PathMetric.extractPath`, then the markers, the highlights and dots, and the rest.
- With `MediaQuery.disableAnimations` set, the controller steps with no motion, as [playing, pausing and
  stepping](#playing-pausing-and-stepping) says.
- A shape with a gradient paint loses the gradient while a paint or dash track redraws it, because the state gives a
  colour.
- The player plays the ending the render plays. It does not offer `ChooseEnding` yet.

AgentDriver builds its Flutter and React control bars against the controller. Its spike read the geometry from the
attribute SVG's `data-id`, `data-from` and `data-to`. The manifest replaces that.

## Contract

STM's viewers and AgentDriver's control bars build against these files, before STM implements them:

| File | What it fixes |
|---|---|
| [`docs/animation/animation.schema.json`](animation/animation.schema.json) | The frontmatter `animation:` value, for an editor and an agent |
| [`docs/animation/manifest.schema.json`](animation/manifest.schema.json) | The manifest of `AnimatedSvg`, and the bundle `AnimatedSvg.WriteBundle` writes |
| [`docs/animation/metadata.schema.json`](animation/metadata.schema.json) | The JSON of the `metadata` element of the stylesheet output |
| `tests/SplashTheMusical.Tests/Fixtures/Animation/request-flow.*` | A request-flow flowchart written with `steps:` and labels: its source, its manifest and its steps |
| `tests/SplashTheMusical.Tests/Fixtures/Animation/request-sequence.*` | The same flow as a sequence diagram, with steps that `travel` each message in turn |

A change to one of these files, or to the rules of this document they follow, is a change of the contract the viewers
depend on. Its pull request says so, and says why.

The fixtures were written by hand from the rules of this document: the expansions under [steps](#steps), the
[manifest](#the-manifest) and the [stylesheet output](#the-stylesheet-output). Their view boxes, paths, strokes and
dash patterns are STM's still attribute output of the source when they were written. The flowchart sets
`layout: dagre`, so changes to the layered engine do not move it. The steps that build the model and the outputs
generate the steps and the manifests and compare them with the fixtures as JSON values, in which key order and
whitespace do not count and array order does. A step that generates other values changes the fixture in the same pull
request and says why. The `metadata` element of a fixture's stylesheet output holds the members of its manifest that
`metadata.schema.json` names.

Every YAML example of this document validates against `animation.schema.json`, the manifest example against
`manifest.schema.json`, and the `metadata` example against `metadata.schema.json`.

## Testing

`FrameAt(t)` writes the attribute SVG of the diagram at time `t` of the cycle, still, with each track's value at `t`.
It is the reference both players are held to. It is the still attribute output with each layer that is not at rest at
`t` changed in place: its elements wrapped in a `g` with its opacity and its translate and scale, and with
`display="none"` beside an opacity of 0, as the attribute output writes a group of opacity 0, its redrawn shape's
start tag given its paint, stroke width and dash, and a running travel's highlight, dashed to end at the dot as the
stylesheet output's `stroke-dashoffset` draws it, and the dot drawn after that shape. When the view is not at rest,
the root's `viewBox` is moved to the part of the diagram the view's transform maps onto it. In a diagram with a frame the
root stays, and what is in the picture's group is moved by a `g` of its own.

- **Browser:** `tools/oracle/same-picture-animation.mjs`, which `mise run same-picture-animation` and CI's `l4` job run,
  loads the stylesheet output of each diagram `AnimationSvgsTests` writes in Chromium, pauses every animation of
  `svg.getAnimations({ subtree: true })`, seeks STM's to each eighth of the cycle and each quarter of each step, writes
  each animation's values to inline style with `commitStyles()` and cancels it, and compares each raster with
  `FrameAt(t)`'s at 0.99, as `same-picture.mjs` compares the two outputs. It also seeks to
  each step's end of the `metadata` element, and holds each to `FrameAtStep(n)`, with and without reduced motion. It
  draws the diagram once more with the media type `print` and no seek, and holds it to `FrameAtStep` of the last step. A
  difference in one edge dilutes in the whole raster, so a frame also fails when the windows where either raster
  differs from its own frame at the cycle's end score under 0.96, and when the travel dots Chromium shows and those of
  the still differ in number or by more than a pixel. It has no exceptions file.
- **Flutter:** `test/stm_player_test.dart` of `splash_the_musical_viewer` holds its player to the same stills. The
  painter at the state of `t` draws what flutter_svg draws of `FrameAt(t)` within 0.4% of the pixels, at each step's
  end and at points inside each step, for the two fixtures and a flowing edge. Next and previous land exactly on each step's end, and with
  `disableAnimations` set the time moves only from step end to step end.
- **In a frame:** `FramedAnimationTests` plays a flowchart, a class diagram, a pie and a timeline with each preset, with and
  without the words of a frame, and holds the picture of each step, the last frame and the stylesheet to be the same, and
  the frame to stand still. The browser check draws the `framed/` cases in the look `stm`.
- **STM:** unit tests hold the expansion of each preset on each type, its steps and their labels, the resolution of
  relative times and marks, and each problem code. `AnimationBasicTests` holds the presets, the actions, the labels,
  the mixing and the fixtures' steps and tracks, and `StmAnimateTests` the command. `FrameAt` of the cycle's end is the still attribute output, byte
  for byte, when no highlight lasts to the cycle's end, every track ends at the still's value, no action draws a
  state, a callout, a group or a reason, and no focus holds at the end. `AnimationStateTests` holds the state actions: their rolls and steps, each step's frame, the manifest, the
  stylesheet output, the still and the roles' contrast. `AnimationAttentionTests` holds the attention actions: their
  expansion, labels and problems, the dims and the view, each step's frame, the manifest and the stylesheet output on
  a flowchart and a sequence diagram, and the browser check draws `flowchart/attention`, `flowchart/attention-tracks`
  and `sequence/attention`. `AnimationMessageTests` holds the message actions: their expansion on a flowchart and a
  sequence diagram, its round trip, their problems, their overlays and tracks, each step's frame, the manifest and the
  stylesheet output. `AnimationEndingTests` holds the endings: each ending's steps, tracks and state, the shared
  marks, the intro, the problems and the limits, the expansion, the ending the stylesheet output plays, its `metadata`
  and its `desc`, and the manifest with each other ending's. `AnimationStateMachineTests` holds the state diagram:
  the ring and the events of `run`, both forms of `try`, `[*]` and composite states in a route, `auto`, `build` of a
  composite, the problems, the round trip of the expansion and both outputs, and the browser check draws `state/run-try`,
  `state/auto`, `state/composite-build` and `state/composite-run`. `AnimationSequenceTests` holds the sequence actions:
  `play` and its marks, `note` and its bracket in both outputs and each step's frame, the message ranges, the notes and
  activations as targets and in the natural order, and ZenUML's messages and outputs, and the browser check draws
  `sequence/play-note`, `zenuml/play` and `zenuml/auto`. `SequenceEnhancedAnimationTests` holds the effects of a sequence
  diagram in the enhanced layout to the lines of their own messages and to the cards, and the browser check draws the
  `enhanced/sequence-` cases in the look `stm`. `AnimationArchitectureC4Tests` holds architecture and C4
  diagrams: their edges by either end, `auto` and `build`, the problems, a C4 dynamic diagram's numbered relations and
  ranges, both outputs, a still diagram's markup and a service's centre in the manifest, and the browser check draws
  `architecture/auto`, `build`, `walk`, `steps` and `highlights`, and `c4/context-steps`. `AnimationGitTests`
  holds git graphs: commits that land with the arrows into them, `build`, `play` of a range by number, id or message,
  `from`, a commit that shows already, the problems, a note below or right of the graph, both outputs and a still
  graph's markup, and the browser check draws `git/auto`, `build`, `tour` and `steps`.
  `GitEnhancedAnimationTests` holds their enhanced layout, whose `enhanced/git-` cases the browser check draws in the look
  `stm`. `AnimatedSvgTests`
  holds the fixtures' manifests, the rules of `manifest.schema.json` on every preset of both types and on tracks of
  each property, the base and the layers stacked in manifest order against the still's elements in order, byte for
  byte, `FrameAt` at sampled times and `FrameAtStep` at each step,
  the limits, the deadline, the token and the allocations of `Render`, and that `Render` of a still diagram allocates
  no more than `RenderSvg`. `StmRenderAnimatedTests` holds `stm render`, `--animated` and `--bundle`.
  `AnimationGraphTypesTests` holds the class, ER and requirement diagrams: their targets, natural order and auto, each
  preset and highlights in both outputs on a corpus case of each, and the `FrameAt` stills of a build, a walk and
  highlights. `ErEnhancedAnimationTests` holds the effects of an ER diagram and of a SQL file in the enhanced layout to the
  lines of their own relationships and to the cards, and the browser check draws the `enhanced/er-` cases in the look `stm`.
  `AnimationBlockUsecaseAgentflowTests` holds the block, use case and agentflow diagrams: their routes and
  `|text|`, their natural order and auto, and both outputs and the frames of a corpus case of each.
  `AnimationTimeTypesTests` holds the gantt chart, the timeline and the journey: their names and numbers,
  natural order and auto, `sweep` and its expansion, problems and frames, `note` beside and under the diagram, `mark`
  on a journey's face, `lowest` and `biggest`, and both outputs on a corpus case of each.
  `GanttEnhancedAnimationTests` holds the effects of a gantt chart in the enhanced layout to the bars of their own tasks.
  `JourneyEnhancedAnimationTests` holds those of a user journey to the faces, the bands and the quotes.
  The browser check draws the `enhanced/gantt-` and `enhanced/journey-` cases in the look `stm`, and `gantt/auto`, `gantt/sweep`, `timeline/auto`, `timeline/note`, `journey/auto` and `journey/steps`.
  `AnimationBoardTreeTests` holds the kanban board, the mindmap and the tree view: their names, natural order and auto,
  `move` and its slides, counts and grown columns, `expand` level by level, `focus` on a subtree, the problems, and both
  outputs on a corpus case of each, and the browser check draws `kanban/auto`, `kanban/move`, `mindmap/auto`,
  `mindmap/expand`, `treeview/auto` and `treeview/expand`.
  `AnimationChartPartsTests` holds the treemap, the Venn, packet and sankey diagrams: their names, numbers and routes,
  natural order and auto, `biggest` and `lowest`, the region a focus lights on a Venn overlap, a packet field over two
  rows, `trace` and its problems, and both outputs, and the browser check draws `treemap/steps`, `treemap/auto`,
  `venn/focus`, `venn/build` and `packet/steps`.
  `TreemapBarsAnimationTests` holds the effects of a treemap with `%% @view bars` to the bars, and the browser check draws the
  `enhanced/treemap-` cases in the look `stm`.
  `FlowchartMatrixAnimationTests` holds a flowchart with `%% @view matrix`: what plays on its names and its cells, the highlight
  that stands for a dot and its warning, and the steps of mermaid.js's own `step`. The browser check draws the
  `enhanced/matrix-` cases in the look `stm`.
  `AnimationIshikawaCynefinWardleyTests` holds the Ishikawa diagram, the Cynefin diagram, the Wardley map and the
  swimlane: their names, natural order and auto, `expand` and `focus` on a cause, confusion's undrawn items, the
  extents of a scaled element, and both outputs on a corpus case of each, and the browser check draws
  `ishikawa/auto`, `ishikawa/steps`, `cynefin/auto`, `cynefin/steps`, `cynefin/highlights`,
  `wardley/auto`, `wardley/build`, `wardley/steps`, `swimlane/auto` and `swimlane/steps`.
  `AnimationRailroadEventModelingTests` holds the railroad and event modeling diagrams: their names, natural order,
  auto and `walk`, `expand` and `focus` on a rule, the extents of a scaled rule, and both outputs on two corpus cases
  of each, and the browser check draws `railroad/auto`, `railroad/steps`, `eventmodeling/auto` and
  `eventmodeling/steps`.
  `AnimationPresetNamesTests` holds the presets' names: `walk` on each type whose story in order is not a graph's,
  `point` on each type with something to pick, and the names that are no preset. `AnimationAutoTests` holds the table of
  [auto](#auto): the expansion of `auto` equals that of the preset it picks on a case of every type that animates, and
  that of `build` where that preset has nothing to play. `AnimationPointTests` holds `point` with named targets: `only`
  and `path` on a flowchart in the role of `as`, the problem without a target, and a pie's pick with and without them.
  `AnimationChartsTests` holds what each preset and action draws on a pie: the slices' moves in the model and their
  legend entries' tracks in the manifest and the stylesheet, for each legend position.
  `XyChartEnhancedAnimationTests` holds the effects of an XY chart in the enhanced layout to its own bars, lines and
  callouts, and the browser check draws the `enhanced/xychart-` cases in the look `stm`.
  `AnimationTourTests` holds `tour`: its focus and highlight of each part on a flowchart, an ER diagram, a pie, a
  kanban board and a sequence diagram, with `path` and `only`, what is lit at each step's end, the stills, and the
  whole diagram at full opacity at the last step's end.
  `AnimationSkillTests` parses each `mermaid` example of the agent skill and fails on a diagnostic or a problem, and
  fails when the skill has no table row for a preset or an action the reader takes.

## Rejected

| Option | Why not |
|---|---|
| Lottie | It plays in Flutter and in browsers, but text would become glyph outlines and it needs a second renderer of every diagram. |
| Every frame rendered by STM | Too slow for motion at 60 frames a second. `FrameAtStep` still serves a host that wants a still per step. |
| STM-only keys in `@{ }` | Only flowcharts have `@{ }`, and mermaid.js would have to ignore them. |
| SMIL in the stylesheet output | `flutter_svg` draws it no more than CSS, and the Web Animations API seeks CSS animations. mermaid's own step dots stay SMIL for parity. |
| Problems only as `RenderOptions.Diagnostics` messages | A host or an agent would match message text, and would see them only after a render. |
| Reduced motion as the final state alone | It removes the walk-through, which is the reason to animate a request flow. |
| The control bar in the player | Each host draws its controls in its own look. |

## Reversible decisions

Each of these changes only an expansion or a host's default, so reversing it changes no syntax an author wrote.

| Question | Decision | Why | To reverse it |
|---|---|---|---|
| Whether `build` shows a sequence diagram's participants at the start or each with its first message | At the start, as no step | A step of only participants carries no message, and the lifelines frame what follows | Change the sequence expansion and its tests |
| Whether a graph's natural order follows the source's edge order or breadth first | Breadth first for `build` and `tour`, source edge order for `walk`, an edge waiting until its source is on screen | A reveal reads best in waves from the roots, and a request path is written in the order it happens. A flowchart with subgraphs declares each subgraph's edges first, and a walk in plain source order showed a hop with no link to what was on screen, as ipjohnson/SplashTheMusical#1042 records | Change the graph expansions, `Connected` in the basic expansion and their tests |
| Whether `RenderedSvg.Animation` holds separate strings or one JSON document | Separate strings in `AnimatedSvg`, with `WriteBundle` for one document | A host can cache the SVGs, and the one-document form costs a method | Change the return type before the API ships, or add the other form beside it after |
| Whether a diagram plays on load | It plays, unless the host sets `AnimationOptions.Autoplay = false` | AgentDriver wants its diagrams moving in a chat, and a host that wants a still start has the option | Change the default of `AnimationOptions.Autoplay` and its tests. The metadata, the manifest and the controller follow it |
| Whether a diagram repeats unless the source says otherwise | It loops, holding the final state for `hold` and returning to the end of the intro without a fade | A moving diagram that stops after one cycle leaves a reader who looked late with a still | Change the reader's default of `loop`, the expansion's `loop: false` and their tests |
| Which steps a loop repeats | The steps after the leading steps that only `show` and have no label, as Mermaider's loop does | Replaying a reveal before every repeat hides the flow the loop is for, and a labelled step is part of that flow | Change `Intro` in the basic expansion and its tests. The block's own `intro` overrides it either way |
| Who repeats the stylesheet output | The host's player. Without one the browser plays the cycle once | CSS cannot wait `hold` between iterations or start one at `intro` with one animation per element and property, which the hosts seek | Write a second animation per element and property for the repeats, and teach the controller and `same-picture-animation.mjs` to seek both |
| Whether a diagram without autoplay shows its final state or its first frame before Play | Its final state | A reader who never presses Play sees the whole diagram, as in mermaid.js, and a host that wants the first frame seeks to 0 | Change the paused delay in the CSS writer and the controller's start |
| How `highlight` raises a node's outline | A `scale` pulse, held until the next step begins | `stroke-width` has no `inherit`, and the expansion does not know the stroke width the render gives, so it could not end on it | Change the `highlight` expansion and its tests |
| What `flow` draws before its step | The dashes, still, from the start of the cycle | Before its first keyframe a track holds that keyframe's value, and the expansion does not know the edge's own dash | Change the `flow` expansion and its tests |
| What `tour` lights on a sequence diagram | Each message, with its two participants | Its natural order is the messages, participants are no step, and a focus on a message lights its ends | Change `TourParts` in the basic expansion and its tests |
| Whether a `tour` ends dimmed | No: the last step's focus fades out by the step's end, so the final state is the whole diagram | A loop holds the final state, and a reader who looks then should see the whole diagram | Drop `EndsWithStep` from the `tour` expansion and change its tests |
| How `mark` colours a node | A ring around its box and a glyph, not its fill and outline | A ring and a glyph are an overlay both players draw alike, and a node's own paint would have to keep its label readable on every role's tint | Change `StateDrawing` and its tests |
| What `clear` removes | The mark, the badge, the count and the meter, and the count's next roll starts from 0 | One word to reset a node is easier to write than one per state | Change the `clear` expansion and its tests |
| How `hang` shows the wait | `warn`'s ring and a count of milliseconds rolling through three quarters of the step | A count is a state both players already draw, and ending it before the step's end puts the wait in the step's still | Change the `hang` expansion and its tests |
| How a lost `retry` attempt shows | Its dot runs the whole route and the links turn `fail` until the next attempt | A travel has no end short of its path, and stopping a dot partway would add a member to the manifest every player must read | Add a travel's end to the model, the manifest and the players, and change the `retry` expansion |
| What `recover` of one node in a `cascade` clears | The hop that reached that node, besides the node's own states | Each node is recovered in its own words, and recovering every node of the cascade undoes it all | Change `Recover` in the basic expansion and its tests |
| Whether `recover` pulses a participant | No, only a flowchart node | A participant's `scale` grows its layer about one centre in `FrameAt` and each box about its own in CSS, so the two outputs would differ | Scale each participant box about its own centre in `FrameAt`, and drop the node check in `Recover` |
| How many replicas `scale` stacks | Up to 3 behind the node, with the number on its tag | More copies leave the diagram's margin and add little | Change `AnimationStates.MaxStacked` and `StateDrawing.Margin` |
| How long a `focus`, `callout`, `group` or `because` lasts | Until the next step begins, and `focus: all` lifts a focus a track holds longer | Mermaider's README gives each "for the rest of its step", and a still at each step's end shows them | Change the attention expansions and their tests |
| What a focus lights besides its elements | The ends of the edges and messages it names, and the edges and messages between two of its elements | `focus: [API, DB]` reads as the two and their link, and a focused link without its ends floats | Change `FocusLowering.Changes` and its tests |
| How a focus dims | `opacity` of 0.25, multiplied into the element's own opacity, one track per element | Both players already draw `opacity`, and one track per element keeps the manifest's rule of one value per property | Change `FocusLowering` and its tests |
| How a close focus moves the view | A `view` member of the manifest and a group around the stylesheet output's drawing, not `translate` and `scale` on each layer | The base and the `static:<n>` layers do not move, and parts no target names, such as notes, must zoom with the rest | Lower it to tracks on every layer, which needs the base and the static layers to take tracks |
| Where a callout goes | Clear of the diagram's box, on the first side of right, left, above and below whose leader crosses no node | A callout over the diagram would cover what it explains | Change `AttentionDrawing.PlaceCallout` and its tests |
| How the manifest carries another ending | A whole manifest of its own per ending, with its own base and layers, not one set of layers with a track list per ending | Each ending lowers its states to overlays and places its callouts by its own tracks, so one set of layers would draw an ending other than its stylesheet output and `FrameAt` | Lower the union of the endings' tracks once and give each ending its tracks over the shared layers, in `Render` and the manifest's writer |
| What `auto` plays on a sequence or ZenUML diagram | `walk`, a `play` of each message with its notes and activations, not a `travel` of each | A sequence diagram's story is its messages arriving, and a dot along a line already drawn tells less | Change `WalkKind` in the basic expansion and its tests |
| Which preset `auto` picks on each type | `walk` on a type whose story happens in order, `build` on a structure, `point` on a chart and `flow` on a sankey diagram and a Wardley map, as [auto](#auto) gives it | One word gives the story that fits the type, and a name the author could write gives the same expansion | Change `Auto` of the type's module and the row of `AnimationAutoTests` |
| What `auto` plays when its preset has nothing to play | `build` | Every element a type animates has a natural order, so `build` shows something where the picked preset shows nothing | Change `ExpandPreset` in the basic expansion and `AutoBuildsWhenThePresetOfItsTypeHasNothingToPlay` |
| What `auto` plays on a class, ER or requirement diagram | `build`, not `flow` along the longest path | Dashes along an inheritance arrow or a relationship tell of no movement, and the diagram's story is what it is made of | Change `Auto` of `ClassModule`, `ErModule` and `RequirementModule` and their rows of `AnimationAutoTests` |
| What `auto` plays on a mindmap or a tree view | `build`, with `point` still ringing the root | A tree's story is its branches, and a ring on the root shows one node of it | Change `Auto` of `MindmapModule` and `TreeViewModule` and their rows of `AnimationAutoTests` |
| What `flow` runs along on a Wardley map | Its longest chain of links, not every link | A map's links run in every direction, and one chain reads as a value chain | Remove `FlowPath` of `WardleyModule`, and change its test |
| Where a note's bracket goes | Right of the diagram, past its state margin, not beside the span's messages | A bracket beside the messages would cross the lifelines and notes right of them | Change `AttentionDrawing.PlaceNote` and its tests |
| How long a note lasts | Until the next step begins, as a callout does | A note explains the step it is written in | Change the `note` expansion and its tests |
| When a mark of a played link shows | From the middle of the link's share of the step | A mark from the step's begin colours a line not drawn yet, and one from the share's end misses the step's still when the link is the last | Change the `landed` times in `Generate` and their tests |
| Whether a focus dims notes and activations | No, as it does not dim the parts no target names | A note about a lit message would fade with the rest | Dim every scope element in `FocusLowering.Dim` |
| How `run` marks the current state | `info`'s ring, as a `mark` of `info` draws it | A ring is an overlay both players draw already, and a role of its own would add a value to `role` that every player and the schema must read | Add a role without a glyph to `AnimationRole`, `StateDrawing` and the schema, and change the `run` expansion |
| How `try` draws a transition the machine lacks | A `because` from state to state in `fail`'s colour, with the reason | A token needs a path to run along, and no edge is drawn between the two states | Give the `because` overlay a travel along its curve, and change the `try` expansion |
| How long a `run` takes | A `stepDuration` per transition and half of one to rest | The ring lands on the last state before the step's end, so the step's still shows it, and a ring that moves every third of a second is hard to follow | Change `AnimationReader.RunRest` and the speed `ReadMachine` gives a run |
| How a sweep grows a task | A growth overlay, a line as thick as the bar drawn by a `dash` track, with the bar hidden until it is whole | `scale` grows about the centre and neither player clips, and a dash is a property both already draw | Change `AnimationSweeps` and its tests |
| What a journey's `auto` plays | `point`: no steps, and `lowest` as `fail` | Mermaider's bare `animate` highlights the lowest-scored task as a failure, and a journey's tasks have no order a story needs | Change `Auto` or `Point` of `JourneyModule` and its tests |
| Where a timeline's and a journey's notes go | Under the diagram | Their periods and tasks run across it, so a bracket right of it would span nothing | Change `AttentionDrawing.PlaceNoteBelow` and `AnimationScope.NotesBelow` |
| How a kanban column grows | A copy of its rect at the new height fades in as the card arrives, and the source column keeps its height | Neither player animates a rect's height, and `scale` grows about the centre | Change `AnimationMoves` and its tests |
| Where a kanban column's count is | A pill at the right of its title, shown from the start of a block that moves cards | mermaid.js draws no count, so a count that appears only when it changes would read as a badge | Change `KanbanAnimation.Board` and `AnimationMoves` |
| What `expand` draws a level with | A mindmap's edges drawn from their parents and the nodes faded in, a tree view's rows faded in | A node's place comes from the layout, which the expansion does not know, so a node cannot slide out of its parent | Lower `expand` after the layout to `translate` tracks, as `move` is |
| Which steps an ending's intro may cover | Only the shared steps | Every ending then has the same intro, which the expansion writes once | Compute the intro per ending, and give an ending an `intro` of its own |

## Rollout

Each step says what a person sees when it is done.

| Step | When it is done | Size |
|---|---|---|
| mermaid.js parity | A flowchart with `animate`, `animation`, a `classDef` animation or `step` plays in a browser as in mermaid.js, and the oracle's facts record the animation so a difference fails. | m |
| The model | STM parses the `animation:` block into `DiagramAnimation` with its steps, labels and problems, `stm animate --expand`, `--resolve` and `--check` print it, and `AnimationOptions` drops or refuses. | m |
| The stylesheet output | Every preset, step and track plays in a browser on a flowchart and a sequence diagram, starts paused at the final state, and carries its steps in `metadata`. | m |
| `FrameAt` and the layered output | A host gets the base SVG, the layers and the manifest with its steps, and `FrameAt(t)` and `FrameAtStep(n)` give the stills. | m |
| The Dart player, in STM's Flutter viewer | `StmDiagram` plays the manifest of a flowchart and a sequence diagram through the controller, and AgentDriver uses it. | m |
| Host controls | A host pauses, resumes, steps forward and back, and shows each step's caption, in the browser, with and without reduced motion. AgentDriver does the same in Flutter through the viewer's controller. | s |
| The checks | CI fails when the browser draws a sampled time or a step other than `FrameAt(t)` or `FrameAtStep(n)`. The Flutter viewer's tests hold its player the same way. | s |
| Play on load and loop | A diagram moves as soon as it is shown, holds its final state for a rest and plays again from the end of its intro, in the site's controller and in the Flutter viewer's player from the manifest. | s |
| Other types | Each type STM draws gets its natural order, its targets and its step labels. | s each |
