# Animated diagrams

The design for ipjohnson/SplashTheMusical#414. Nothing in it is built. Its [open questions](#open-questions) are not decided.

An agent or a person writes one Mermaid source with an `animation:` block. A browser plays it as SVG with CSS
animation. AgentDriver plays it in Flutter, where `flutter_svg` draws no CSS and no animation. mermaid.js draws the same
source as the finished, still diagram.

## What a host and an author get

- An author animates a diagram with one word, such as `animation: build`, and the diagram reveals itself in its
  natural order.
- An author who wants a sequence writes a list of steps, each a set of actions that run together, with no times.
- An author who wants exact control writes tracks: a target, a property, and keyframes or a span with times and
  easing.
- `stm animate --expand` prints the tracks any basic form becomes, so an author can start with a word and edit the
  result.
- The stylesheet output plays the animation with scoped CSS. A viewer who asks for reduced motion sees the final
  state.
- The attribute output gives a Flutter host a base SVG, one SVG per animated element and a JSON manifest, which a
  Dart player animates. A host without the player draws the final state.
- mermaid.js, GitHub and every other Mermaid renderer ignore the block and draw the final state.
- A diagram type gets animation without code of its own, beyond saying what its natural order is.

## Decision summary

| Question | Decision |
|---|---|
| Where the animation is written | A top-level `animation:` key of the frontmatter |
| How many syntaxes | Two, basic and advanced, which compile to one model |
| How basic relates to advanced | Basic expands to advanced exactly, and `stm animate --expand` prints the expansion |
| What the players read | Only the resolved advanced model, with absolute times and resolved targets |
| Which properties can be animated | Only those CSS and a Flutter `CustomPainter` both draw the same way |
| How the browser plays it | Scoped `@keyframes` in the stylesheet output |
| How Flutter plays it | Static SVG layers and a JSON manifest, played by a Dart player |
| What holds the two players to each other | `FrameAt(t)`, STM's still frame of the diagram at time `t` |
| What mermaid.js draws | The final state |

## What mermaid.js has today

mermaid.js 12.3.0, the oracle's pin, animates flowchart edges in three ways. They are the only animation syntax
Mermaid has. Nodes, sequence diagrams and the other types have none.

| Source | What mermaid.js draws |
|---|---|
| `e1@{ animate: true }`, `e1@{ animation: fast }` or `slow` | The class `edge-animation-fast` or `edge-animation-slow` on the edge path, which the stylesheet animates with `@keyframes dash` (`edges.js`, lines 901 to 963 at the tag) |
| A `classDef` with an `animation` declaration, as in `corpus/flowchart/docs-flowchart-089.mmd` | The declaration in the class's rule |
| `e1@{ step: 1 }`, with `flowchart.stepDuration` and `flowchart.stepNumbers` | A dot moved along the edge with SMIL's `animateMotion`, a highlight while it moves, an optional badge with the number, and a `prefers-reduced-motion` rule (`rendering-util/rendering-elements/edgeStepAnimation.ts`) |

STM parses and writes all three. `FlowchartParser.ApplyEdgeData` reads them into `FlowchartDocument`, and
`FlowchartWriter` writes them back. STM draws none of them:

- The edge path has no `edge-animation-*` class, so the `@keyframes dash` rules `MermaidStylesheet.Before` writes
  match nothing.
- `CssDeclaration` treats `animation` as a property only a theme sets, so the `classDef` loses it.
- No renderer reads `FlowchartEdge.Step`, and `SvgValues` has no `animateMotion` or `animateTransform`.

The corpus does not catch this. L4 rasterizes one frame, and mermaid.js parks the step dots at `scale(0)` until they
move. The facts record no animation. Parity for these three is its own [rollout](#rollout) step.

This design reads mermaid's three as basic actions: `step: N` is a `travel` in step `N`, and `animate` or `animation`
is a `flow` for the whole cycle. The stylesheet output keeps drawing them as mermaid.js does.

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

A key under `config:` was not chosen, because mermaid.js validates the config and copies it into every diagram's
settings. A key in `@{ }` was not chosen, because only flowchart nodes and edges have `@{ }`.

## Basic syntax

### Presets

A preset is one word, or a map with `preset` and its options.

| Preset | What it does |
|---|---|
| `build` | Starts empty and shows each element in the diagram's natural order. |
| `trace` | Shows the whole diagram and runs a dot along each edge in natural order, with the edge highlighted while its dot moves. |
| `flow` | Shows the whole diagram and marches dashes along every edge for the whole cycle. |
| `pulse` | Shows the whole diagram and pulses each node's outline in natural order. |

```yaml
animation:
  preset: trace
  path: [Client, API, Cache, DB]
  stepDuration: 0.6s
  loop: true
```

| Option | Meaning | Default |
|---|---|---|
| `path` | A route through node ids. The preset runs only along the edges between consecutive nodes of the route. | The whole diagram |
| `only` | Targets the preset is limited to. | The whole diagram |
| `from` | The node natural order starts from. | The diagram's roots |
| `stepDuration` | The time of one step. | `1s` |
| `loop` | Whether the cycle repeats. | `true` |
| `hold` | The time the final state stays before the cycle repeats. | One step |

### Natural order

A preset's order comes from the document model, not the layout. So the expansion is the same under the dagre port and
the layered engine, and `stm animate --expand` needs no layout.

| Type | Natural order |
|---|---|
| Flowchart, state, class, ER, requirement, block | Breadth first from the roots, a root being a node no edge enters, in declaration order. Nodes a breadth-first pass does not reach start from the first of them in declaration order. An edge comes in the step after its source. A subgraph or composite state comes with its first child. |
| Sequence, ZenUML | Participants first, in one step. Then each message in source order, with its notes and activations. |
| Gantt | Tasks by start, then in source order. Sections come with their first task. |
| Pie, quadrant, XY chart | Entries in source order. Axes and titles come first, in one step. |

A preset counts one step per position in this order, so elements at the same position run together.

### Steps

Steps give the order without times. Each step is a time slot, and its actions run together.

```yaml
animation:
  stepDuration: 0.8s
  steps:
    - show: [Client]
    - show: [API, e1]
      travel: e1
    - highlight: Cache
      travel: e2
    - flow: [e3]
```

| Action | What it does |
|---|---|
| `show` | Fades the targets in. Targets that no `show` names are visible from the start. |
| `hide` | Fades the targets out. |
| `highlight` | Pulses the targets' outline. |
| `travel` | Runs a dot along the target edges, with the edge highlighted while the dot moves. |
| `flow` | Marches dashes along the target edges from this step to the end of the cycle. |

A step may name `duration` to take more or less than `stepDuration`.

## Advanced syntax

Tracks give exact control.

```yaml
animation:
  duration: 6s
  loop: true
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
```

### Properties

| Property | Values | CSS | Flutter |
|---|---|---|---|
| `opacity` | 0 to 1 | `opacity` | `Opacity` on the element's layer |
| `translate` | `[x, y]` in diagram units | `transform: translate()` | `Transform.translate` on the layer |
| `scale` | A factor, about the element's centre | `transform: scale()` with `transform-origin` | `Transform.scale` on the layer |
| `fill`, `stroke` | A colour as a site config's theme variable takes it, or `inherit` | `fill`, `stroke` | The element's shapes redrawn by the painter |
| `stroke-width` | Diagram units | `stroke-width` | The painter |
| `dash` | `{ pattern: [9, 5], offset: 0 }` | `stroke-dasharray`, `stroke-dashoffset` | The painter dashes the edge path |
| `travel` | A span with `dot` or `highlight` | `offset-path` and `offset-distance` on the dot, `stroke-dashoffset` on the highlight | `PathMetric.getTangentForOffset` |

A property is added only when both players can draw it, and `FrameAt` with it.

### Times

`at`, `begin` and `dur` take seconds, `0.5s`, or milliseconds, `500ms`. `at` and `begin` also take a reference to a
track's `begin` or `end`, plus or minus a time, as SMIL's `begin` does. A track without an `id` is referenced by its
target, such as `A.end`, when it is the only track on that target. STM resolves every reference to an absolute time and
refuses a cycle.

`ease` is `linear`, `ease`, `ease-in`, `ease-out`, `ease-in-out` or `cubic-bezier(x1, y1, x2, y2)`. Both players
have each of these.

### Targets

| Target | Meaning |
|---|---|
| A source id, such as `A` or `e1` | That node, edge, participant or entry |
| `class:<name>` | Every element with that class, by `classDef` and `class` or by `:::` |
| `nodes`, `edges` | Every node, or every edge |
| `msg:<n>` | The `n`th message of a sequence diagram, from 1 |
| `A-->B` | The edges from `A` to `B`, for edges that have no id |

### Mixing the two

A document may have a preset or steps and tracks together. STM expands the basic form first and applies the tracks
after it. A track replaces what the basic form gave on the same target and property.

## Expansion

`stm animate --expand <file>` prints the source with its basic form replaced by the tracks it expands to, in the same
YAML. `--resolve` prints the resolved model, with absolute times and the rendered element ids each target names,
which is what the players read.

The expansion is a pure function of the document. Two runs on one source print the same text.

## Checks and limits

Each of these is a diagnostic in `RenderOptions.Diagnostics` with the frontmatter line, and the diagram still draws:

- A target that names nothing.
- A property a target cannot take, such as `travel` on a node.
- A cycle of `begin` and `at` references.
- Two tracks on one target and property that overlap in time.
- A preset option that does not apply to the type, such as `path` on a pie chart.

`ResourceLimits` gets limits on the number of tracks, the keyframes of a track and the cycle's length. A source past
one draws its final state with a diagnostic.

No value from the block reaches a stylesheet as text. The CSS writer builds every rule from the typed model, as
`CssDeclaration` requires, and colours pass `SchemeColor.Parse`.

## The stylesheet output

STM writes one scoped `@keyframes` rule per animated element and property, and the element gets the animation through
a class of its own, as `FlowchartStyles.ElementRules` keys `stm-style-N`. CSS cannot chain one animation's start to
another's end, so each element's start is folded into its keyframes. Every animation has the cycle's length, and its
keyframe percentages place its changes in the cycle. A `travel` dot is a `circle` with `offset-path` set to the edge's
path and `offset-distance` animated from 0% to 100%.

A `prefers-reduced-motion: reduce` rule turns the animations off. An element's style outside the animation is its
final state, so that is what the viewer sees.

`CssDeclaration` gets `offset-path`, `offset-distance`, `transform-origin` and typed `animation-*` properties, made only
by the animation writer.

## The attribute output and the Flutter player

### What STM writes

`Mermaid.RenderAnimated` with `SvgOutput.Attributes` returns three things.

- A base SVG with every element the animation does not touch.
- One SVG per animated element, with the base's `viewBox` and size, holding only that element.
- A manifest in JSON.

The base and the layers drawn on top of each other in manifest order are the final state, the same as the still
attribute output.

### The manifest

```json
{
  "version": 1,
  "viewBox": [0, 0, 420, 120],
  "duration": 4.2,
  "loop": true,
  "hold": 0.8,
  "layers": [
    { "id": "Client", "svg": "layer-0.svg" },
    { "id": "API", "svg": "layer-1.svg" },
    { "id": "e1", "svg": "layer-2.svg", "path": "M164,34.5L200,34.5", "stroke": "#333333", "strokeWidth": 2 }
  ],
  "tracks": [
    { "layer": "Client", "property": "opacity",
      "keys": [ { "t": 0, "v": 0 }, { "t": 0.4, "v": 1, "ease": [0, 0, 0.58, 1] } ] },
    { "layer": "e1", "property": "travel", "begin": 0.8, "dur": 0.8, "ease": [0, 0, 1, 1],
      "dot": { "r": 4, "fill": "#333333" }, "highlight": { "width": 4, "opacity": 0.6 } }
  ]
}
```

- Times are seconds from the start of the cycle, already resolved.
- `ease` is always the four numbers of a cubic Bézier, so the player has one easing function.
- A layer that `flow`, `travel`, `dash`, `fill`, `stroke` or `stroke-width` animates carries the data the painter
  needs: its path in diagram coordinates and its resolved paint.
- Colours are `#rrggbb` or `#rrggbbaa`.

The SVGs can also be inlined as strings under `svgText`, for a host that gets one JSON document.

### The Dart player

The player is a widget that takes the manifest and the SVG strings.

- It draws a `Stack` of `SvgPicture` widgets, the base first and the layers in manifest order, each in a `FittedBox`
  of the `viewBox`.
- An `AnimationController` of the cycle's length drives each layer's `Opacity` and `Transform` from its tracks.
- A layer with a paint, dash or travel track is drawn by a `CustomPainter` instead of its `SvgPicture` while the track
  runs. The painter parses the layer's path with `path_parsing`, which `flutter_svg` already depends on. It dashes the
  path with its offset, and places the dot with `PathMetric.getTangentForOffset`.
- With `MediaQuery.disableAnimations` set, it draws the final state.

## Testing

`FrameAt(t)` writes the attribute SVG of the diagram at time `t` of the cycle, still, with each track's value at `t`.
It is the reference both players are held to.

- **Browser:** a script in `tools/oracle` loads the stylesheet output in Chromium, pauses every animation at sampled
  times through `document.getAnimations()`, and compares each raster with `FrameAt(t)`'s at 0.99, as
  `same-picture.mjs` compares the two outputs today.
- **Flutter:** the probe in `tools/flutter-svg-probe` plays the manifest with the player at the same times and
  compares each frame with `FrameAt(t)` drawn through `flutter_svg`.
- **STM:** unit tests hold the expansion of each preset on each type, the resolution of relative times, and each
  diagnostic. `FrameAt` of the cycle's end is the still attribute output, byte for byte.

## Rejected

| Option | Why not |
|---|---|
| Lottie | It plays in Flutter and in browsers, but text would become glyph outlines and it needs a second renderer of every diagram. |
| Every frame rendered by STM | Too slow for motion at 60 frames a second. `FrameAt` still serves a host that wants a still per step. |
| STM-only keys in `@{ }` | Only flowcharts have `@{ }`, and mermaid.js would have to ignore them. |
| SMIL in the stylesheet output | `flutter_svg` draws it no more than CSS, and CSS is what the request asked for. mermaid's own step dots stay SMIL for parity. |

## Open questions

1. Where the Dart player lives: in this repository beside `tools/flutter-svg-probe`, published as a package, or in
   AgentDriver.
2. Whether `build` shows a sequence diagram's participants at the start or each with its first message.
3. Whether the natural order of a graph should follow the source's edge order rather than breadth first.
4. Whether `RenderAnimated` returns the layers as separate strings or as one JSON document.

## Rollout

Each step says what a person sees when it is done.

| Step | When it is done | Size |
|---|---|---|
| mermaid.js parity | A flowchart with `animate`, `animation`, a `classDef` animation or `step` plays in a browser as in mermaid.js, and the oracle's facts record the animation so a difference fails. | m |
| The model | STM parses the `animation:` block, `stm animate --expand` and `--resolve` print it, and a bad block gives diagnostics with its line. | m |
| The stylesheet output | Every preset, step and track plays in a browser on a flowchart and a sequence diagram, and reduced motion shows the final state. | m |
| `FrameAt` and the layered output | A host gets the base SVG, the layers and the manifest, and `FrameAt(t)` gives the still at any time. | m |
| The Dart player | AgentDriver plays the manifest of a flowchart and a sequence diagram. | m |
| The checks | CI fails when the browser or the Flutter player draws a sampled frame other than `FrameAt(t)`. | s each |
| Other types | Each type STM draws gets its natural order and its targets. | s each |
