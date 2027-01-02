# Looks and SVG writers

The design for ipjohnson/SplashTheMusical#265. Its [decisions](#decisions) are made, each with what it costs to
reverse. The seven steps of its [rollout](#rollout) are built: the probe's check, the attribute output's styles, its
arrowheads, its text baselines in one font family, the same-picture run in CI's `l4` job with the weekly
`flutter-probe.yml` workflow, `IDiagramLook` with the mermaid.js look as the default, and the two look options.
ipjohnson/SplashTheMusical#266 then added STM's own looks, under [STM's own looks](#stms-own-looks). The look
`ColorSchemeLook` of [Colour schemes](#colour-schemes) followed, and the option [compact output](#compact-output),
which STM's own looks turn on.

AgentDriver draws STM's SVG with Flutter's `flutter_svg`, and wants its diagrams to look better than stock mermaid.js
(ipjohnson/SplashTheMusical#266). Today every diagram module draws mermaid.js's look, and `Mermaid.Render` always
writes mermaid.js's scoped stylesheet.

## What a host gets

- A host names a look for a `Mermaid` instance or for one render. The diagram's colours, stroke widths, corner radius,
  fonts, spacing and shadows follow the look. No diagram module is edited to add a look.
- A host chooses how the SVG is written. The stylesheet output is today's output, byte for byte. The attribute output
  holds no `style`, `marker` or `filter` element, no animation and no baseline attribute. `flutter_svg` draws it as
  Chromium draws the stylesheet output, shadows aside.
- With no choice made, a host gets the look `stm` in the stylesheet output. It draws as mermaid.js's look does, apart
  from the gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey, the git graph,
  a treemap with `%% @view bars` and a flowchart with `%% @view matrix`, the types of `LookOptions.EnhancedTypes` so far, which
  [enhanced-diagrams.md](enhanced-diagrams.md#the-default-and-the-way-back) describes. The corpus, the ledgers and the
  parity report name the look `mermaid`, so they do not change.
- A diagram type added later gets both outputs and every look without code of its own.

## Decision summary

| Question | Decision |
|---|---|
| Where the SVG writer seam goes | Inside `SvgWriter`, which every module already writes through |
| How the attribute output gets its styles | `SvgWriter` matches each element it writes against the typed `CssRule` list and writes the winning declarations as presentation attributes |
| How arrowheads are drawn without `marker` | `SvgWriter` keeps each `marker` it is handed and draws its shapes at the end of each path that names it |
| How text is placed without baseline attributes | `SvgWriter` folds `dominant-baseline`, `alignment-baseline` and `dy` into `y` |
| Where the look seam goes | In front of `MermaidConfig.Resolve` and `MermaidStylesheet.Build`, which every module already reads from |
| A scene type that modules hand over | None. The elements a module writes, with their classes, are the scene |
| Moving the modules one at a time | Not needed. No module changes for either seam |
| The font AgentDriver draws with | Liberation Sans, the font STM measures with, bundled in the app |
| Whether AgentDriver waits for the layered engine of ipjohnson/SplashTheMusical#25 | No. It moves to STM on the dagre layouts |

## What flutter_svg 2.3.0 draws

The probe of `tools/flutter-svg-probe` drew STM's SVG of three diagrams through `flutter_svg` 2.3.0, which uses
`vector_graphics_compiler` 1.3.3: a flowchart with `classDef`, `linkStyle`, a thick and a dotted edge, the state
diagram of ipjohnson/SplashTheMusical#269 and `corpus/sequence/docs-sequenceDiagram-001`. It loaded each with `vg.loadPicture(SvgStringLoader(...))` in a
`flutter test` and wrote the picture as a PNG. Each diagram was drawn twice: as STM writes it, and flattened. The
flattened SVG came from a script that loads STM's SVG in Chromium, reads the computed style of every shape and text,
writes it back as attributes, draws each marker as a `g` of its shapes at the path's end, and removes `style`,
`filter` and `marker`.

| What STM writes | What flutter_svg does | What is lost |
|---|---|---|
| `style` with the scoped stylesheet | Discards the element. Its parser has no entry for it and prints `unhandled element <style/>` | `classDef`, `style` and `linkStyle` colours, 2 px outlines, the stroke of every sequence message line, actor colours |
| `marker` and `marker-end` | Discards the element and ignores the attribute | Every arrowhead |
| `filter` with `feDropShadow` | Discards the element | Shadows |
| `dominant-baseline`, `alignment-baseline` | Ignores them and draws the text on its alphabetic baseline | Text with `central`, `middle` or `hanging` sits higher than Chromium draws it |
| `dy` in `em`, such as `dy="1em"` | Ignores it, on `text` and on `tspan`. A `dy` that is a plain number is applied | Sequence message text is one line too high |
| `text-anchor`, `tspan` with `x` and `y`, `transform`, `rx`, `stroke-dasharray`, `rgb()` | Drawn as Chromium draws them | Nothing |

The flattened flowchart and state diagram came out as Chromium draws STM's SVG, without the shadows. The flattened
sequence diagram had its colours, lines and arrowheads, with the text offsets of the table, because the script left the
baseline attributes and `dy` in place. A fourth SVG, of one line of text per attribute beside a rule at its `y`, gave
the two text rows of the table.

The probe did not run a Flutter app, and it drew text in Arial. It did not cover icons, images, gradients or the
`handDrawn` look.

## Where the seams go

`Mermaid.Render` does this for every diagram type:

1. `MermaidConfig.Resolve` layers mermaid's default config, the site config, the front matter and the directives, and
   computes the theme variables through `IThemeProvider`.
2. The module's `Layout` measures and places the diagram. It reads spacing, fonts and theme variables from the config.
3. `MermaidStylesheet.Build` makes the stylesheet from the theme variables, the module's `DiagramRules` and the
   diagram's `classDef` classes. The layout's `ElementRules` follow.
4. `SvgWriter.WriteStyle` writes it, and the module's `Render` writes the elements through the same `SvgWriter`.

Two rules of the repository make the seams cheap:

- A renderer writes SVG only through `SvgWriter`, which throws on an element or attribute outside its lists.
- A stylesheet is built only from typed `CssRule`s. `CssSelector.Parse` accepts a closed grammar, and
  `CssDeclaration` accepts only allowlisted properties and values.

So the writer already sees every element with its name, id, classes and attributes, and it already holds every rule as
data. It has what a browser uses to style the document. The look is everything that feeds steps 1 and 3.

ipjohnson/SplashTheMusical#265 proposed a scene that each module hands over, and moving the modules to it one at a
time. This design reaches the issue's four outcomes without it. `FlowchartRenderer`, `SequenceRenderer` and
`C4Renderer` stay as they are, and a scene would have to carry classes and a cascade anyway, because `classDef`
exists only as rules. The cost of this choice is under [What a look cannot do](#what-a-look-cannot-do).

## The SVG writer

### Choosing it

`MermaidOptions` and `RenderOptions` get an `Output` property. The names below are proposals, and the API review of
ipjohnson/SplashTheMusical#65 can change them.

```csharp
public sealed record SvgOutput
{
	/// Today's output: the scoped stylesheet, markers and filters.
	public static SvgOutput Stylesheet { get; }

	/// Presentation attributes only, for renderers without CSS, such as flutter_svg.
	public static SvgOutput Attributes { get; }

	/// The one family the attribute output writes as font-family. Default: Liberation Sans.
	public string FontFamily { get; init; }
}
```

`SvgWriter` is public and sealed, and a host's own module calls it too. It stays one class with the same methods. The
output is a mode `Mermaid.Render` gives it, so a host's module gets the attribute output without a change.

### Styles

In the attribute mode `WriteStyle` keeps the rules and writes nothing. The writer keeps, for each open element, its
name, id, classes and attributes, and for each parent the elements already written in it, which `+`, `~` and
`:nth-of-type()` need. A start tag is held until its first child, its text or its end, because attributes arrive after
`StartElement`.

When a start tag is complete, the writer finds the rules whose selector matches the element and applies them as CSS
does:

- A declaration with `!important` wins over one without. Then the higher specificity wins, then the later rule.
- A presentation attribute the module wrote ranks below every rule, so a rule's declaration replaces it.
- A declaration on a `g` is written on the `g`. The viewer inherits it, as it inherits a CSS property.
- The root rule, whose selector is the SVG's id alone, goes on the `svg` element.

Each winning declaration becomes one attribute:

| Declaration | Attribute |
|---|---|
| `fill`, `stroke` | The colour as hex. An alpha goes to `fill-opacity` or `stroke-opacity` |
| `stroke-width`, `font-size` | The number without `px` |
| `stroke-linecap`, `stroke-linejoin`, `opacity`, `fill-opacity`, `stroke-opacity`, `font-weight`, `font-style`, `text-anchor` | As written |
| `stroke-dasharray` | With `stroke-dashoffset` folded in, and each 0 written as 0.001 |
| `font-family` | `SvgOutput.FontFamily` |
| `filter`, `animation`, `background-color`, `color`, `text-align` and the other properties of HTML labels | Not written |

A `CssKeyframesRule` is not written. A rule that matches only HTML elements, such as `.edgeLabel p`, matches nothing,
because STM draws labels as SVG text.

flutter_svg reads a `stroke-opacity` only beside another stroke attribute, so an element that writes it alone, as
sankey's links group does, also writes the `stroke` it inherits. flutter_svg draws a dash array that starts with an
empty dash, such as ZenUML's `0,5,5,0`, solid, and stops dashing where a segment of the path starts on an empty
length. So the attribute output drops an empty dash beside an empty gap, and writes each other 0 as 0.001 taken from
the length beside it.

flutter_svg gives a `g`'s `opacity` of 0 to its children's fills alone, and draws their strokes and a child's own
`fill-opacity` or `stroke-opacity`. Chromium draws nothing of the group. So the attribute output writes
`display="none"` beside `opacity="0"` on a `g`, and on the `g` that stands for a nested `svg`, and `FrameAt` does the
same on a layer of opacity 0. flutter_svg then leaves out the group with every definition in it, such as a gradient
another element names. A fractional opacity on a `g` is drawn as Chromium draws it, in a layer.

Colours are written as hex because the theme variables hold forms such as `hsl(-120, 0%, 80%)`, which the probe did
not test in `flutter_svg`. STM already has the conversion in its port of khroma.

### Root size

The root's `width` and `height` are its `viewBox`'s width and height, written as the `viewBox` writes them, and a
missing `height` is added. A player that paints in `viewBox` units over the attribute output, its base or its layers
then lands on the lines without rewriting the root. The stylesheet output keeps mermaid.js's size, which the oracle holds
it to. There mermaid.js's sequence diagram writes a `height` 30 under its `viewBox`'s in the `neo` look and 40 more
under with a title, and its journey diagram a `height` 25 over (#882). The other types write a `width` equal to the
`viewBox`'s and no `height`. A root without a `viewBox` keeps its own size, with 300 for a missing `width` and 150 for a
missing `height`.

### Arrowheads

In the attribute mode the writer records each `marker` element and its children instead of writing them. The rules
match the recorded children as they match any element, so a marker's colours resolve the same way.

When a `path`, `line` or `polyline` has `marker-start` or `marker-end`, the writer writes a `g` after it with the
marker's shapes. The transform puts the marker's `refX`, `refY` point on the end of the path:

```text
translate(end) rotate(angle) scale(k) translate(-refX, -refY)
```

`k` is the smaller of `markerWidth / viewBox.width` and `markerHeight / viewBox.height`, times the stroke width unless
`markerUnits` is `userSpaceOnUse`. The angle follows `orient`: the direction of the path at its end for `auto`, turned
round at the start for `auto-start-reverse`, or the number given.

The end point and direction come from the element's own attributes. For a `path` the writer reads the `d` it was
given. STM's paths come from `PathWriter` and the renderers, so the reader handles the commands they write and throws
on any other, as the writer throws on an unknown element. No renderer writes `marker-mid` today, and the attribute
mode refuses it.

### Text

`flutter_svg` ignores both baseline attributes and a `dy` in `em`. In the attribute mode the writer moves `y`
instead, and writes none of the three:

- `dy` in `em` is the element's font size times the number. A `dy` on a `tspan` moves that line and the ones after it,
  as SVG says.
- `dominant-baseline: central` moves the baseline down by half of ascent minus descent. `ITextMeasurer` gives both in
  `TextMetrics`.
- `dominant-baseline: middle` moves it down by half the x-height, which `TextMetrics.XHeight` gives.
  [Decision 4](#decisions) covers it.

Step 4 built this as `TextPlacement`. Chromium, read with `getExtentOfChar` in
`tests/SplashTheMusical.Tests/Fixtures/Text`, rounds the ascent A and the descent D to whole pixels. It moves the
baseline down by A for `text-before-edge`, 0.8 A for `hanging`, (A - D) / 2 for `central`, A / 2 for `mathematical` and
half the x-height for `middle`, and up by D for `ideographic` and `text-after-edge`. It draws `text-top`, `text-bottom`
and an unknown value as `auto`. An element's `alignment-baseline` wins over the `dominant-baseline` it inherits, as on
C4's `tspan` with `mathematical` under a `text` with `middle`. A `tspan`'s own `y` or `dy` replaces its text's for the
first character, and a `y` on a `tspan` keeps the text's `dy`. Chromium paints a line on its baseline rounded to a
whole pixel, and for a `tspan`'s characters it rounds before it shifts, so the writer does the same there. That moved
61 sequence cases, whose participant labels sit at `y` values ending in .5, over the same-picture floor.

The probe of step 4 found one more difference: flutter_svg 2.3.0 moves a `tspan` inside a `tspan` by its transforms
twice, so C4's labels, a `tspan` per word inside a `tspan` per line, were drawn far from their shapes. The attribute
output writes such an inner `tspan` as its text, and throws on one that carries a style of its own.

The probe of ipjohnson/SplashTheMusical#939 found the cause of more differences of text. `vector_graphics_compiler`
moves an element with both `x` and `y` into the root's coordinates when its transforms, the root's `viewBox` among
them, only translate and scale, and then draws its text at its own font size, unscaled. It draws a `tspan` with
neither, which continues the line after a run, through the same transforms again. The writer keeps each element's
transform to the root as flutter_svg composes it. Under one that scales, a run with `x` and `y` gets `dy` in place of
`y`, as the unknown icon's "?" does, so flutter_svg draws it through the transforms. Under one that only translates, a
`tspan` that continues a line gets the opposite translation as its `transform`. SVG gives a `tspan` no transform, so
a browser draws it as before.

`vector_graphics` draws a text when the next `text` starts, or at the end of the picture, under the clip and the layer
in force then. So a clip did not clip text, and the text before a clipped group that held text was clipped away with
it. A text in a group with `opacity` was drawn at full opacity when the next text was outside the group, and a text
was drawn over the shapes that followed it up to the next text. The attribute output writes an empty `text`, which
draws nothing, where a text is still to be drawn and one of these comes next:

- the start tag of a `rect`, `circle`, `ellipse`, `line`, `polyline`, `polygon` or `path` that is drawn: one with a
  `fill` or a `stroke` other than `none`, outside `defs`, `clipPath`, `mask` and the gradients;
- the start tag of an element with `clip-path`, of a nested `svg`, or of a `g` that `vector_graphics` draws in a
  layer;
- the end tag of such an element, inside it.

A `g` is drawn in a layer when its `fill-opacity` times its `opacity`, or its `opacity` where it has no
`fill-opacity`, is above 0 and below 1. The attribute output writes no colour with an alpha and no `mix-blend-mode`,
the other two things that make a layer. A group of `opacity="0"` or `opacity="1"` and an empty group get no empty
`text`. A `text` with `clip-path` of its own gets an empty `tspan` with `x` before its end tag instead. A diagram with no shape after a text and no such group
gets nothing, and the stylesheet output does not change. `AnimatedSvg.FrameAt` wraps a layer that is not at rest in a
`g` with `opacity` after the still is written, so flutter_svg may still draw the last text of such a layer at full
opacity. The Flutter viewer draws each layer as a picture of its own and applies its opacity itself.

### Fonts

STM measures every label with `FontTableTextMeasurer`, whose tables are Liberation Sans. The oracle's Chromium draws
in Liberation Sans too, whatever family the theme names. A viewer that draws in another font draws labels wider or
narrower than the boxes STM sized for them.

AgentDriver bundles Liberation Sans, which is under the SIL Open Font License 1.1 in `tools/oracle/fonts/LICENSE`, and
registers it under the family `SvgOutput.FontFamily` names. A host that draws in another font builds an
`ITextMeasurer` for that font with `FontFileTextMeasurer.FromBytes` or `FromStreams`, from the bytes of one font file
per face, and names the same family in `SvgOutput.FontFamily`, which the attribute output writes on every `text`, as
the site's [Labels in your own font](../site/guide/fonts.md) shows. The measurer reads `hmtx`, `cmap`, the `GPOS` `kern` feature
or the `kern` table, and the line box of `hhea` or `OS/2`, so TrueType and CFF fonts both work. A variable font is
measured at its default instance. It reads the x-height of `OS/2` too, which it gives in `TextMetrics.XHeight`. Built from the
Liberation Sans files, it measures what `FontTableTextMeasurer` measures.

Flutter takes one family name. A CSS list such as `"trebuchet ms", verdana, arial, sans-serif`, which the sequence
renderer writes today, is not a Flutter family. The attribute mode therefore writes the one family on every `text`.

### Shadows

The attribute mode writes no `filter` element and no `filter` attribute, so mermaid.js's drop shadow is not drawn
there. A look draws a shadow another way, with `LookOptions.Shadow`, which copies each outline under the node and needs
no filter. [Options](#options) describes it and [decision 2](#decisions) records it.

### Tests

- **Allowlist.** `SvgValues` gets the lists of the attribute output: the elements and attributes `flutter_svg` 2.3.0
  draws. In the attribute mode `SvgWriter` throws outside them, as it throws outside `WriterElements` today. A test
  writes every accepted corpus case in the attribute mode.
- **Same picture.** `tools/oracle/raster.mjs` rasterizes the stylesheet output and the attribute output of every
  accepted corpus case in Chromium, with `filter: none` on the first, and scores them as L4 does. The floor is 0.99.
  CI's `l4` job runs it.
- **Unit tests** for selector matching, specificity, marker transforms and baseline folding, with expected values
  taken from Chromium's computed styles and `getPointAtLength`.
- **`flutter_svg` itself.** The probe is in `tools/flutter-svg-probe`. It gets a script that draws attribute outputs
  and fails when `flutter_svg` prints `unhandled element` for one. [Decision 5](#decisions) covers CI.
- `SvgSanitizer.SanitizeRendererOutput` returns both outputs unchanged, as `SvgDocuments` checks today.

## The look

mermaid's config already has a `look` key, with `classic`, `neo` and `handDrawn`, and a `theme` key. A look in this
design is the component that sets both, with everything else that decides how a diagram is drawn. It is named
`IDiagramLook` so it does not read as the config key.

### What a look supplies

| Part | What it controls | Where it goes |
|---|---|---|
| Config defaults | `theme`, `look`, `themeVariables`, `fontFamily`, and spacing such as `flowchart.nodeSpacing` and `flowchart.rankSpacing` | `MermaidConfig.Resolve`, between mermaid's default config and the site config |
| Theme | Colours, and the variables `radius`, `strokeWidth` and `dropShadow`, which the themes of `src/SplashTheMusical/Themes` already compute | `IThemeProvider`, under the name the config defaults give |
| Rules | The stylesheet of a diagram type | In place of, or after, `MermaidStylesheet.Build` and the module's `DiagramRules` |
| Classes | Styles for class names a diagram uses without a `classDef`, such as `idle`, `active`, `done` and `blocked` | With the diagram's own classes in `MermaidStylesheet.AddUserRules`. A `classDef` of the same name wins |
| Options | What a renderer or a layout does that no rule can express | `DiagramRenderContext.Look`, as typed values |

A diagram's `%% @look` annotation names the look it is drawn in, over the host's, unless the host sets
`MermaidOptions.LockLook` or `StrictStyling`. The front matter and directives of a diagram still override the look's
config defaults. A host that does not want
that sets `MermaidOptions.LockedKeys`, as it does today, or `StrictStyling`, which also drops the diagram's
`classDef`, `style`, `linkStyle` and the classes outside its `AllowedClasses`, and reports or refuses each item. A
host that lists the look's classes, such as `idle`, `active`, `done` and `blocked`, in `AllowedClasses` keeps them on
the elements, and they take the look's styles.

A module reads the config, the theme variables and the options. It never reads the look's name. A look that wants
wider spacing sets `flowchart.rankSpacing` in its config defaults, and `FlowchartModule` reads the value as it reads a
site config's.

### Options

Nine options are known now. Each is off in the mermaid.js look, so the corpus does not change. `EnhancedTypes` is a list
of diagram types, and [enhanced-diagrams.md](enhanced-diagrams.md#the-default-and-the-way-back) describes it. The two
label options follow, then the two ipjohnson/SplashTheMusical#266 added, then the shadow and the sheen.
[Compact output](#compact-output) and [the light handDrawn drawing](#light-handdrawn-drawing) have sections of their
own.

- **Opaque edge labels.** `FlowchartRenderer.WriteEdgeLabel` already draws a `rect` behind a label when
  `FlowchartStyle.EdgeLabelBackground` is set. ipjohnson/SplashTheMusical#268 turns it on where mermaid.js draws a
  background. The option makes the `rect` opaque in a look that asks for it.
- **Separate edge labels.** mermaid.js's dagre layout puts a self-loop's label on another edge's label, and STM's port
  does the same (ipjohnson/SplashTheMusical#269). The option moves a label that overlaps another after the layout.

Step 7 built them as `LookOptions.OpaqueEdgeLabels` and `LookOptions.SeparateEdgeLabels`, for flowchart, state,
class, ER, requirement and block.

- A drawing that STM's own engine lays out, as `layout: dread` and the default layout without an ELK engine are, has
  mermaid 13's tag behind each edge label in every look, in place of the box below: a `path.labelTag` with rounded
  corners, filled with the theme's `background` and bordered in the line's colour. The owner chose this for every look
  on 2026-12-26. The tag is opaque, so such a drawing writes its labels after its edges whatever the option says. A
  terminal label keeps the box below, and so does every label of a drawing another engine lays out.
- With `OpaqueEdgeLabels`, `EdgeLabelBackground.InLook` gives the render's `FlowchartStyle` one `path.labelBkg` behind
  every edge label and terminal label. Its colour is the type's label background, or else the theme's
  `edgeLabelBackground`, laid over the theme's `background` where it has an alpha. No stylesheet rule sets the
  opacity of a `path`, so the box is opaque in both outputs. A block diagram then draws its labels after all its
  edges, as the other types already do. A C4 relation's text is centred on the middle of the straight line between
  its ends, and its own line or curve can run through it, so `C4Renderer` draws a box of that colour behind each line
  of the text and writes the texts after every relation. A sequence message's text sits above its own line, which no
  message line crosses, so the option leaves it alone. The lifeline of an actor between a message's ends still passes
  behind its text.
- With `SeparateEdgeLabels`, `FlowchartLabelSeparation.Apply` runs after either engine places the labels and before
  the canvas is measured, so the canvas grows to hold a moved label. A label that overlaps a node or another label
  moves to the nearest free place where its edge's path crosses its box or passes at most 4 px from it, the gap
  mermaid.js leaves beside a self loop. Its remarks give the order the labels keep their places in, and the move
  across the edge when no such place is free. The same diagram gives the same SVG on every run.

ipjohnson/SplashTheMusical#266 added two more, which its looks needed and no config key or rule gives:

- **Corner radius.** `LookOptions.CornerRadius` rounds the outlines mermaid.js draws as square rects: a node's square
  rect and a group's frame in the six graph types, which `FlowchartRenderer` reads through
  `FlowchartStyle.CornerRadius`, and a sequence diagram's participant box and note, which `SequenceRenderer` reads
  through `SequenceLayout.CornerRadius`. A shape mermaid.js rounds itself keeps the theme's `radius`. A rule could set
  `rx` in a browser, but [What a look cannot do](#what-a-look-cannot-do) keeps outlines out of rules.
- **Layered spacing.** `LookOptions.LayeredSpacing` multiplies the spacings between nodes, layers and edges that
  mermaid.js's ELK input fixes, so a look's spacing reaches a graph the layered engine lays out. The dagre port reads
  `nodeSpacing` and `rankSpacing` from the config, which a look sets in its config defaults.

The looks `lift`, `studio`, `midnight` and `neon` added two effects. Both are `null` by default, and neither uses a
`filter`, so the attribute output draws them as the stylesheet output does and flutter_svg draws them.

- **Shadow.** `LookOptions.Shadow` is a `LookShadow`: an offset, a blur, a colour and an opacity, and the colour,
  opacity and blur of a glow under a node of the class `active`. `FlowchartEffects.WriteShadow` writes a
  `g.stm-shadow` per node, or a `g.stm-glow` centred on an active node, just before the node's `g`. Each holds 3 to 6
  copies of the node's outline, the elements of class `label-container` or `outer-path` or else the first filled
  element, each grown by a stroke of the shadow's colour with `stroke-linejoin: round` and drawn at opacity
  `1 - (1 - Opacity)^(1/layers)`. The copies overlap most under the shape, so the shadow fades towards its outer edge.
  The shadow is inside the node's layer mark, so it is a span of the node's layer in `RenderedSvg.Animation`,
  and inside the node's group of `stm-anim-N` classes in the stylesheet output, so it shows, fades and scales with the
  node. A shadow written after an earlier node would draw over that node where it reaches it. So where
  `FlowchartEffects.ShadowOverlapsANode` holds for a `g.root`, `FlowchartEffects.WriteShadows` instead writes every
  shadow of the root in one `g.stm-shadows` before its `g.nodes`, each still in its node's layer and in a group of its
  node's classes. The check widens what each earlier node draws by its stroke, by its label's text in a font up to
  twice as wide as the measured one, because the stylesheet output draws text in whatever font its CSS names, and for
  a nested root by its edges' markers and its own shadows. A mindmap's close nodes, and a label in a wider font such as
  a `fontFamily: courier` flowchart's, take it. A player scales every layer of an element about one `center`, so in
  that order `SvgWriter.BeginEffect` keeps the shadow out of the box the centre is taken from. The stylesheet output
  starts each animated node's shadow group with an unpainted `rect` around the node's box, grown by the shadow's offset
  on each side, so the group scales about the node's centre too. A paint track's selectors leave out `g.stm-shadow`
  and `g.stm-glow`, and the layer's painter shape is the node's outline, because `SvgWriter.BeginEffect` keeps the
  copies out of it.
  `SequenceRenderer` draws the same under each participant box, and at 60% of the opacity under each note, through
  `SequenceLayout.Shadow`.
- **Sheen.** `LookOptions.Sheen` is a `LookSheen`: a vertical gradient from a colour at one opacity at the top to a
  colour at another at the bottom. `FlowchartEffects.WriteSheen` writes a `g.stm-sheen` in each node after its outline
  and before its label, with copies of the outline filled with `url(#<svg id>-stm-sheen)`, a `linearGradient` written
  once per SVG. A sequence diagram's participant boxes and notes get one through `SequenceLayout.Sheen`. A type's rule
  such as `.node rect`, and the `neo` look's `[data-look="neo"].node rect`, would paint the copies with the node's
  fill, so `MermaidStylesheet.LookSheen`, `.node .stm-sheen * { fill: url(#…-stm-sheen) !important; stroke: none
  !important }`, follows the look's rules whenever the resolved look has a sheen. `ConfigSite.LookSheen` keys it in the
  style cache, so it is written for any look, a host's included.

`EdgeLabelBackground.InLook` copies both into `FlowchartStyle`, so `FlowchartRenderer` draws them in a flowchart, state,
class, ER, requirement and block diagram. The effects cost size, because each is a copy of an outline: the flowchart of
the look sheets is 14.5 KB in `calm`, 25 KB in `lift` and 33 KB in `neon` in the stylesheet output. `LookEffectsTests`
holds the groups, the gradient, the absence of a filter and the sheen's fill in both outputs, for STM's looks, a
look made from a `LookDesign` and a host's own `IDiagramLook`.

`TestLook` turns both label options on. `LookOptionsTests` holds the cases of `LookCases` the option reaches,
among them the state diagram of #269 and `corpus/state/mermaider-compat-state-multiple-self-loops` with each engine,
to no overlapping label boxes and to each moved label beside its own edge, and `LookSvgsTests` adds them to
`mise run same-picture-looks`. With `layout: dagre` the #269 diagram is `corpus/state/issue-269-self-transition-dagre`,
which the mermaid.js look draws as mermaid.js does, labels on each other included.

### Compact output

STM's SVG was 1.4 to 5.7 times the size of Mermaider's, because the mermaid.js look writes what mermaid.js writes:
every marker definition of the type whether an edge names it or not, numbers to 17 digits, and empty groups.
`LookOptions.CompactOutput` writes a smaller SVG that draws the same picture, in both outputs. It is off in
`MermaidJsLook` and in the look `stm`, so a host that names no look gets the bytes it got before, in both outputs. It is
on in each of [STM's own looks](#stms-own-looks).

`SvgWriter` does all of it, so no module reads the option and a module added later gets it. In the compact output the
writer writes the document to `CompactOutput.Held`, a buffer of the render's `RenderScratch`, and records the byte
range of each element it may leave out. When the root ends, `CompactOutput.Finish` reads every `url(#id)` and
`href="#id"` of the document, its stylesheet included, and copies the document to the render's output without the
ranges of what nothing names. This costs one more copy of the document. A render with the option off takes none of
these paths.

| Part | What the compact output writes | Why the picture is the same |
|---|---|---|
| Definitions | A `marker`, `filter`, `linearGradient`, `radialGradient`, `clipPath` or `mask` only where an attribute or a rule of the document names its id. In the stylesheet output the renderers write their markers and look definitions through the writer, not as the cached fragment, so each is an element the writer sees | A definition draws only where it is named. A rule that names an id, such as a look's `filter: url(#...-drop-shadow)`, is in the document the writer reads |
| Numbers | The numbers of `x`, `x1`, `y1`, `x2`, `y2`, `cx`, `cy`, `r`, `rx`, `ry`, `width`, `height`, `d`, `points`, `refX`, `refY`, `markerWidth`, `markerHeight`, `dx` and `stroke-width` to 2 decimals, the numbers of a roughjs path's `d`, of `viewBox`, `y` and `dy` and of the attribute output root's `width` and `height`, and the translations and angles of `transform` to 3, and the factors of `scale()`, `matrix()`, `skewX()` and `skewY()` to 6. A whole number is written as it was. Opacities, font sizes and the stylesheet are not rounded | A coordinate or a length moves by at most 0.005 user units, a twentieth of a device pixel at a scale of 10. A hachure fill of strokes 1.5 apart drawn from 2 decimals scores under 0.99, so a roughjs path keeps 3. Chromium paints a line of text on its baseline rounded to a whole pixel. The viewBox, which places and scales the whole picture, the transforms of a label and its groups, and the text's `y` and `dy` add up. At 2 decimals they moved the edge labels of `er/e2e-er-diagram-visual-check-an-er-diagram-with-multiple-relationships-between-the-same-two-entities-handdrawn-look`, whose baseline lay 0.002 units from a pixel's edge, by a pixel. With the viewBox alone at 3, the 2-decimal `y` of `treeView/mermaider-treeview-descriptions` moved its lines the same way. At 3 each moves by at most 0.0005. An angle moves by at most 0.0005 degrees. A factor multiplies what it holds, so 2 decimals would turn `scale(0.0234375)`, which the corpus holds, into 0.02. At 6 decimals the error is under 0.001 px for content up to 1,000 units |
| Class names | Each class name of an element once, one space apart. Flowchart edges repeat `edge-thickness-normal edge-pattern-solid` | A class is a set of names, so a selector matches the same elements |
| Empty groups | No `g` or `defs` without text or a drawn element inside, whose id nothing names. The `g` mermaid.js writes after the stylesheet, and `clusters`, `edgePaths` and `edgeLabels` groups of a diagram without them, are such | An element with nothing inside draws nothing. The only selectors that see an element that draws nothing are `+` and `~`, because `:nth-of-type()` counts its own name, and no rule of a core type uses them, as `CompactOutputTests.NoRuleOfACoreTypeSeesAnEmptyGroup` holds. The attribute output resolves its styles before it leaves an element out |
| Shared marker clips | In the attribute output, one `clipPath` per marker, which every end of the marker names | Each end draws the marker's shapes in its own transform, and the clip is a box of the marker's coordinates, which `clip-path` reads in the user space of the `g` that names it. No attribute output holds `display="none"`, and SVG keeps a `clipPath` available under one anyway |

The stylesheet is the same in the compact output. Matching every rule against the diagram to leave out the ones that
match nothing would cost more than it saves, and the stylesheet's bytes would no longer be the ones `MermaidStyles`
keeps for every render of the type and config. A look that wants a short stylesheet supplies short rules. The
flowchart's stylesheet is 23.4 KB under the default `redux-color` theme, for its colour slot rules, and 4.5 KB under
the smallest theme.

`docs/benchmarks` holds no sizes, so `dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- svg-sizes`
prints each benchmark case's characters in both outputs with the option off and on, beside Mermaider's SVG. On the
42 cases of the 14 types STM draws, at the commit that added the option:

| | Stylesheet | Compact | Attributes | Compact |
|---|---:|---:|---:|---:|
| flowchart-large | 55,195 | 43,433 (21.3% less) | 34,283 | 24,181 (29.5% less) |
| All 42 cases | 541,091 | 466,607 (13.8% less) | 269,199 | 240,320 (10.7% less) |

Each part's saving, counted with a script on each case's output without the option. Over all cases the parts add up
to 95% of the measured difference in the stylesheet output and 92% in the attribute output, so the counts are low
estimates:

| Part | Stylesheet, all cases | Attributes, all cases | flowchart-large, stylesheet | flowchart-large, attributes |
|---|---:|---:|---:|---:|
| Definitions | 49,044 | 0 | 3,383 | 0 |
| Numbers | 18,914 | 17,589 | 7,656 | 8,063 |
| Class names | 896 | 896 | 611 | 611 |
| Empty groups | 2,087 | 2,087 | 4 | 4 |
| Shared marker clips | 0 | 6,091 | 0 | 1,770 |

The attribute output already writes no marker definitions, which is why its definitions save nothing. Gantt, pie,
quadrant, info and ZenUML diagrams save under 5%, because they have neither markers nor long numbers.

The profile of the compact attribute output shows three more savings, which this step does not make. Each drops
something a host may read, so each would be an option of its own:

| Proposal | Saving on the 42 cases' compact attribute output |
|---|---:|
| No `class` attribute in the attribute output, whose styles are already resolved | 29,446 (12.3%) |
| `SvgOutput.FontFamily` once on the root, which every `text` inherits, rather than on every `text` | 14,580 (6.1%) |
| No `data-*` attribute in the attribute output | 11,262 (4.7%) |

#### Holding it to the same picture

`mise run same-picture-compact` writes both outputs of every corpus case without and with the option, in
`CompactLook` of `tests/SplashTheMusical.Tests/Looks/CompactLook.cs`, which is the mermaid.js look with the option on.
It runs `tools/oracle/same-picture.mjs` with `SAME_PICTURE_PAIR=compact` on each pair and fails on a case under 0.99,
with no exceptions. That pair draws both SVGs with their filters and with a rule of `animation: none`, so a shadow the
compact output lost would show. CI's `l4` job runs it. At the commit that added the option, all 3,180 accepted cases STM
draws scored 0.99 or more in both outputs, the lowest 0.9937, `flowchart/docs-flowchart-067`, a one-node diagram whose
values all moved by less than 0.005. `mise run flutter-probe-compact` draws the compact attribute output of the cases
of `tools/flutter-svg-probe/cases` through flutter_svg, and the weekly `flutter-probe.yml` does too. All 267 drew
in full.

STM's own looks turn the option on. `LookSvgsTests` writes each of their diagrams also in the same look with the option
off, to `plain-svg` and `plain-attribute-svg`, and `mise run same-picture-looks` and CI's `l4` job hold each output to
it at 0.99, with no exceptions. When the option was turned on, all 42 diagrams, `LookSpread` in each of the six looks,
scored 0.9998 or more in both outputs. They were 22.3% smaller in the stylesheet output, 810,173 characters to
629,185, and 15.8% in the attribute output, 583,372 to 491,260. The large benchmark flowchart in `calm` went from
36,884 to 25,347 characters in the stylesheet output and from 33,700 to 24,351 in the attribute output.

`CompactOutputTests` holds the rewritten values, the definitions and groups left out, the shared clips, the saving on
the large benchmark flowchart of at least 15% in each output, and the style cache below.

#### The style cache

`MermaidStyleKey` does not hold the look's options, except whether it has a sheen, which `ConfigSite.LookSheen` holds
because the sheen adds a rule. Two looks with the same config and themes, such as `MermaidJsLook` and `CompactLook`,
share one `MermaidStyles`. A compact render reads only the parts of it the option does not change:
the stylesheet, the rules compiled for the attribute output and the layout value. `SvgWriter.WritesFragments` is
false in the compact output, so the renderers write their markers and look definitions through the writer and never
read `MermaidStyles.Markers` or `LookDefinitions`. So a render with the option on never gets the bytes a render with it
off keeps, also through `RenderOptions.Styles`. The rules STM's own looks add through `ILookRules.TypeRules` are part of
the stylesheet and the compiled rules, which the option does not change. A look's themes are an object of each
`Mermaid`, which the key compares by reference, so an StmLook render never shares an entry with another look, though
it shares the cache. `CompactOutputTests.TheStyleCacheGivesARenderWithTheOptionNoBytesOfOneWithout` renders the
mermaid.js look and `CompactLook`, and `TheStyleCacheGivesAnStmLookNoBytesOfALookWithoutTheOption` renders `calm` and
`calm` with the option off. Each renders a flowchart, a sequence diagram and a C4 diagram, the three types whose
renderers keep markers in `MermaidStyles`, in both outputs through one shared cache, in both orders, and through the
other look's `RenderOptions.Styles`, and compares each with a render that has no cache.

### Light handDrawn drawing

The `handDrawn` look has two drawings, and `HandDrawnDetail` names them. The owner decided on 2026-12-27: "let's make
this configurable and default to light. With heavy being the exact", with the key `handDrawn: light | heavy`.

- **`HandDrawnDetail.Light`, the default,** is STM's own drawing, not mermaid.js's, in about the characters and the
  time of the classic look.
- **`HandDrawnDetail.Heavy`** is the port of roughjs 4.6.6 call for call, so STM's strokes land where mermaid.js's do.
  roughjs draws each side of an outline twice and each line of a hachure fill as two bowed curves, and writes every
  number in full. The large benchmark class diagram,
  `corpus/class/e2e-class-diagram-nightly-check-handdrawn-hd-should-render-nested-namespaces-with-dot-notation`, is
  444,808 characters in it, 20 times its classic look.

Two things pick one:

- **The config's `handDrawn`**, `light` or `heavy`, in a site config, the front matter or a directive. It is STM's own
  key, as `dread` is: `MermaidConfig.HandDrawnDetail` holds it, `ConfigMerge.SanitizeDirective` keeps its two names
  and nothing else, and mermaid.js drops it. The `stm` command reaches it through `--config` or the diagram's own
  config.
- **`LookOptions.HandDrawnDetail`** of a host's look, which the config's key wins over when it is set.

mermaid.js draws only the heavy drawing, so what compares STM with mermaid.js asks for it: `StmFactsProvider.OracleSite`
of the conformance project sets `handDrawn: heavy`, and with it the SVGs `mise run stm-svg` writes, which the L3
ledgers and `corpus/l4` are measured from. A unit test that holds the port to a roughjs fixture or to a number of
mermaid.js's asks for it too.

What `Light` draws:

- **One stroke.** `HandDrawn.Defaults` and `HandDrawn.NodeOverrides`, from which every roughjs call of a flowchart,
  state, class, ER, requirement, venn, use case and agentflow diagram takes its options, set roughjs's own
  `disableMultiStroke` and `disableMultiStrokeFill`. The port's code paths stay the ones that run, so an outline is one
  rough stroke, with the same random offsets for a given `handDrawnSeed`.
- **A covering fill as one shape.** mermaid.js fills a node with hachure lines 1.5 wide and 1.5 apart, and a group with
  lines 3 wide and 1.5 apart, so the lines cover the shape: they draw a flat colour with hundreds of strokes, which
  were 59% of the light class diagram. `RoughGenerator` draws a hachure fill whose lines are at least as wide as their
  gap as roughjs's `solid` fill, one filled path. A fill with a wider gap, such as the venn diagram's, keeps its lines,
  and a fill of `none` or `transparent` draws nothing.
- **A lane's tint as one line.** `FlowchartStyles` colours the fill of a swimlane's title and body through the stroke
  of its first path, so a filled path would lose the tint. Their options name the fill style
  `RoughOptions.StrokedHachure`, which roughjs reads as `hachure`, and `RoughRenderer.Band` draws the fill as one line
  along the rectangle, as wide as its other side. The style is a name and the line's width a number its move does not
  read, so no object of the heavy drawing grows.
- **The classic edge.** An edge keeps the classic look's path. roughjs draws each segment of an edge as a stroke of its
  own at a roughness of 0.3, which strays from the path by under a pixel, and a marker takes its angle from the first
  or last one. Where that stroke is short or has no length the marker is slanted, turned a quarter or not drawn, as
  `er/e2e-er-diagram-visual-check-a-not-so-simple-er-diagram-handdrawn-look` shows in the heavy drawing.
- **The classic size.** `ShapeElement.Bounds` gives an element drawn through roughjs the box of its own geometry
  rather than of its strokes, so a node is as large as in the classic look and its edges meet it where they do there.
  A group's frame holds only its strokes, so the canvas still grows by their reach.
- **Short path text.** `RoughElements.WritePaths` and `RoughSvg.DrawnPath` write each `d` through `RoughLightPath`
  rather than `opsToPath`: each number with at most 2 decimals and each command relative to the current point where
  that is shorter. It keeps the current point in rounded hundredths, so the rounding does not add up along a path. A
  curve of a hachure, cross-hatch, zigzag or dashed fill that stays lines is written as a straight line between the
  ends roughjs gives it, starting at whichever end is nearer the last one, and all of a fill's lines stay one `path`.
  A `dots` fill keeps its curves.
- **No `pattern`**, which flutter_svg does not draw. Both outputs write the same elements and the same `d` values.
- `RoughStrokeBudget` counts a light fill's strokes at `RoughLightPath.MinCharsPerStroke`, 8, rather than 19, so
  `ResourceLimits.MaxOutputLength` stops a light render where its output would pass the limit. The flag lives in the
  budget, and the budget holds its limit as an `int`, so neither it nor `RoughOptions` grows, and a heavy render
  allocates the bytes it did before the option.

The light drawing is not held to mermaid.js. L4 and the ledgers hold the heavy one, and `MermaidStyleKey` holds no look
option, so both share one style cache. A document whose config sets `handDrawn` has a key of its own, as any
config of a document's gives it.

Characters of the stylesheet output on 2026-12-27:

| Case | Heavy | Light | Classic |
|---|---:|---:|---:|
| class-large | 444,808 | 24,110 | 22,436 |
| requirement-small | 62,619 | 9,338 | 9,092 |
| `er/…-a-not-so-simple-er-diagram-handdrawn-look` | 220,292 | 28,301 | 21,681 |
| swimlanes-medium | 696,886 | 43,356 | 37,376 |
| venn-large | 71,803 | 10,384 | 5,148 |

The fastest render on one Apple M3 Pro under JIT, at a load average of 35 to 45, in milliseconds:

| Case | Heavy | Light | Classic |
|---|---:|---:|---:|
| class-large | 2.84 | 0.078 | 0.071 |
| requirement-small | 0.276 | 0.021 | 0.021 |
| state-medium | 0.110 | 0.018 | 0.011 |
| swimlanes-medium | 13.1 | 0.84 | 0.76 |
| venn-large | 0.448 | 0.169 | 0.109 |

What `Light` still pays over the classic look is a path shape, such as a state's rounded rect: `RoughGenerator.Path`
reads the shape's `d` back as text. A square group frame is drawn as `RoughGenerator.Rectangle`, and a path is
flattened by points-on-path only where a pattern fill, a solid fill of several subpaths or a simplified outline reads
its points.

`HandDrawnDetailTests` holds:

- the default to the light drawing, and the heavy drawing to the bytes, numbers to 2 decimals, an ER case drew before
  the option;
- class-large, venn-large and `er/e2e-er-diagram-visual-check-entities-with-keys-and-comments-handdrawn-look` to 15%
  of the heavy characters and to fewer bytes allocated;
- class-large and requirement-small to a third over the classic characters, to twice the classic look's bytes and to no
  fill drawn as lines, and the venn diagram to its lines;
- the edges of an ER, a class and a swimlane case to the classic paths, the ER case to the classic canvas, and a lane's
  fill to one wide line;
- both outputs to the same elements and `d` values;
- the config's key in the front matter, a directive and a site config.

`RoughLightFillTests` holds the generator's fills and `RoughLightPathTests` the path text.

### Choosing a look

```csharp
public interface IDiagramLook
{
	string Name { get; }
	// The parts of the table above.
}
```

`Mermaid` takes the looks it knows as a constructor argument, as it takes `IThemeProvider` and `ILayoutEngine`s.
`MermaidOptions.Look` and `RenderOptions.Look` name one. The default was the mermaid.js look until the look
`stm`, `StmDefaultLook`, took its place on Dec 31, 2026.

Step 6 built it in `src/SplashTheMusical/Looks`. `IDiagramLook` has `Name` and `ConfigDefaults`, and `Themes`,
`Classes` and `Options` with defaults, so a member added later, such as public rules, breaks no host. `MermaidJsLook`
is the mermaid.js look, named `mermaid`. `ResolvedLook` holds a look for one `Mermaid`: `ConfigMerge.UnderSite` puts
the config defaults under the site config, so `ConfigSite` and the style cache's key cover them, `LookThemes` puts the
look's themes over the instance's, and the look's classes go before the diagram's classes that do not share their
name. A core look implements the internal `ILookRules`, whose `TypeRules` follow the diagram type's own rules in the
stylesheet. `ResolvedLook` puts them in its `ConfigSite`, so the style cache's key tells two looks' rules apart. A look
that does not implement it draws mermaid.js's stylesheet alone, as `MermaidJsLook` and `StmDefaultLook` do. `DiagramRenderContext.Look` is the look's `LookOptions`, whose options are
under [Options](#options). `LookTests` holds the test look of `tests/SplashTheMusical.Tests/Looks/TestLook.cs` to its
theme, spacing, font family and class, and `mise run same-picture-looks`, which CI's `l4` job runs, holds its
attribute output to its stylesheet output.

A host can also pass the look object itself, so a look need not be given to the constructor or registered through
DI. `RenderOptions.DiagramLook` gives the look of one render, and `MermaidOptions.DiagramLook` the instance's default.
Each options record holds a name in `Look` or an object in `DiagramLook`, and `ArgumentException` is thrown when both
are set. A render's look, named or given, wins over the instance's. A given look that the instance knows, such as
`StmLook.Lift`, or one that draws alike, draws as its name does. `Mermaid` resolves any other given look on its first
render and keeps the `ResolvedLook` in a `ResolvedLookCache` of its own, so the next render reuses its themes and its
`ConfigSite` and the style cache finds the entries of the first. The cache compares an `StmLook` by its `LookDesign`
and a `ColorSchemeLook` by its name, colours and options, which are all each is made from, and any other look by
reference. A host that calls `ToLook` on an equal design for every render therefore hits one entry. The cache keeps
the 64 looks used last, as `MermaidStyleCache` bounds its keys, and its entries are results of pure functions of
immutable inputs, each published whole. The style key of a render in such a look has `HasCallConfig`, so the style
cache keeps a bounded number of them too. `PassedLookTests` holds a given look's SVG to the same look named, equal
designs to one entry, and renders from many threads to one thread's, and holds a render with a given look to
allocate no more than the same render with the look named.

`CssRule`, `CssSelector` and `CssDeclaration` are internal. A look in the core, such as the ones
ipjohnson/SplashTheMusical#266 adds, supplies rules. A look a host writes supplies config defaults, a theme, classes
and options, whose values go through the same checks as a site config and a `classDef`.
[Decision 3](#decisions) covers making the rule types public.

### Colour schemes

`ColorSchemeLook` brings over the colour scheme of Mermaider, which ipjohnson/mermaider's `src/Mermaider/Theming`
holds in `DiagramColors` and `Themes.BuiltIn`. A host gives a `ColorScheme` of a background and a foreground colour,
and optionally an accent, a line and a muted colour, or names one of Mermaider's 15 palettes, and every diagram type is
drawn in colours derived from them. The look adds no drawing code. It is a theme and four classes, which every module
reads as it reads any other.

- **The theme.** The look's config defaults set `theme` to the look's name, and its theme answers to that name.
  `ColorSchemeTheme` derives, in C#, the variables mermaid's `base` theme derives the others from, such as
  `primaryColor`, `background` and `lineColor`, and those `base` sets to colours of a light page, such as
  `noteBkgColor`, `attributeBackgroundColorOdd` and `gridColor`, or derives in a way that leaves text faint. It hands
  them to `base` as theme variables, and `base` derives the rest with `Khroma`. A theme variable of the config wins over
  the scheme's of the same name. Every colour is written as `#rrggbb`, so the attribute output writes them as they are.
- **Readable labels.** `SchemePalette` mixes the fills from the inputs: nodes are the muted colour 11% on the
  background, clusters 6%, notes the accent 8%. The label colour is the foreground, moved towards black or white until
  its contrast with every fill a label sits on is at least 4.5 to 1, and node outlines likewise, because class and ER
  diagrams draw some text in `nodeBorder`. `ColorSchemeLookTests` reads each pair of text and fill variable of the
  six diagram types, the requirement and the gantt diagram, and fails below 4.5 in any built-in scheme or in a scheme
  of two colours.
- **The four classes.** `StatusClasses` gives `idle`, `active`, `done` and `blocked` a tint of the background with an
  outline: `idle` the muted colour faded halfway to the background and dashed, `active` the accent with a 2 px outline,
  `done` green and `blocked` red, brightened on a dark background. They are the classes ipjohnson/SplashTheMusical#266
  asks of a look. STM's own looks colour them from their palettes in `StmLooks`. The test holds each pair of outlines
  at least 20 apart in CIE76 and their label text at 4.5 to 1.
- **The palettes.** `ColorSchemeLook.BuiltIn` holds Mermaider's 15 palettes, named `scheme-` and Mermaider's name,
  such as `scheme-zinc-light` and `scheme-nord`, so none reads as one of mermaid's themes. Each keeps Mermaider's
  `Bg`, `Fg`, `Accent` and `Muted`, and its `Line`, which Mermaider computes from the palette's `Default` colour. Every
  `Mermaid` knows them, and resolves one the first time a render names it. A host's look of the same name replaces it.
  As [decision 6](#decisions) chose, a light and a dark palette are two looks.
- **Checks.** A host's colour goes through the checks a theme variable of a site config meets: the stylesheet's value
  grammar of `CssDeclaration` and `Khroma`'s parser. The look also refuses a colour that is not opaque, because the
  contrast is computed on nothing behind it. `ColorSchemeLook`'s constructor throws `ArgumentException` on either.
- **The style cache.** The look's config defaults and its theme provider are part of `MermaidStyleKey`, through the
  `ConfigSite` its `ResolvedLook` makes, and its classes and options are applied per render. So two schemes and the
  mermaid.js look drawn from one `Mermaid` each get their own styles, which `ColorSchemeLookTests` checks in both
  outputs.

STM draws no background. The host paints `ColorScheme.Background` behind the SVG, as it paints a page behind
mermaid.js's `dark` theme.

Three parts of Mermaider's design system are left out:

- **Switching colours without rendering again.** Mermaider writes each colour as a CSS custom property and derives the
  others with `color-mix()`, so a page changes them in CSS. `CssDeclaration` refuses both, so the stylesheet output
  cannot hold them, and the attribute output, which `flutter_svg` reads, has no cascade to switch. A host renders again
  in the other scheme, and the style cache keeps both.
- **Gradients, and the style presets Quiet, Blueprint and Tonal with their elevation shadows.** Each changes how a shape
  is drawn, which a look does not do, as [What a look cannot do](#what-a-look-cannot-do) says. They need drawing code
  in each renderer, and shadows have no form in the attribute output ([decision 2](#decisions)).
- **Strict styling**, which drops a diagram's `classDef`, `style` and `linkStyle`. It is not about colours. It is
  already `StrictStyling` on `MermaidOptions` and `RenderOptions`, which a host sets beside a scheme.

### STM's own looks

ipjohnson/SplashTheMusical#266 asked for two or three candidate looks for a person to pick from. Every pick is cheap to
reverse, so it ships three, each as two looks as [decision 6](#decisions) says, and recommends one. `StmLook` in
`src/SplashTheMusical/Looks` holds them: `calm`, `paper` and `soft`, and `calm-dark`, `paper-dark` and `soft-dark`.
Later it gained `lift`, `studio`, `midnight` and `neon`, which add the [shadow and sheen](#options): `lift` a shadow
alone, the other three a sheen too, and `midnight` and `neon` are dark. `Mermaid.CoreLooks` lists them after
`MermaidJsLook`, so every `Mermaid` knows them, and a host's look of the same name replaces one.

Each is built only from what a look supplies, and each is made from a public `LookDesign`: a name, a `LookPalette`, a
`LookShape`, a `Dark` flag and the effects. `LookDesign.ToLook` makes the `StmLook`, and `StmLook.Design` gives it back,
so a host makes a look of its own the same way, without theme variables or CSS. `ToLook` checks each colour as a site
config's theme variable is checked, and opaque, and each shape value, and throws `ArgumentException`. `LookShadow` and
`LookSheen` check theirs when they are made. `StmLooks` holds the colours of each palette and the shapes of each
family: stroke width, group frame, corner radii and a spacing factor.

| Part | What the look sets |
|---|---|
| Config defaults | `theme`, its own; `look: classic`, whose sequence actors draw no shadow; `nodeSpacing` and `rankSpacing` of `flowchart`, `state` and `er`, `sequence.actorMargin` and `block.padding` |
| Theme | mermaid's `base` theme with its variables set from the palette, `darkMode` for a dark look, `useGradient` off and `dropShadow` none |
| Rules | A group's frame width and dash, a group's title colour, and the background colour in an ER relation's circle, which mermaid.js fills white |
| Classes | `idle`, `active`, `done` and `blocked`: fill, stroke, stroke width, and a dash for `blocked` |
| Options | Opaque edge labels, separate edge labels, `CornerRadius`, `LayeredSpacing` and `CompactOutput`, and the design's `Shadow` and `Sheen` |

The SVG has no background, as mermaid.js's has none, so `StmLook.Background` gives the colour a host paints behind it.
`StmLookTests` holds every text colour to a contrast of 4.5 to 1 with the fill it is drawn on, the four classes to
distinct fills and distinct stroke widths or dashes, each class apart from a plain node, and the looks to no `filter`
and no gradient but the sheen's. `lift`'s `active` keeps the plain node's white fill, and its outline and glow tell it
apart.
`StmLookSnapshotTests` holds the attribute output of each look over `LookSpread`, a corpus case of each type
AgentDriver draws and a flowchart of the four classes, to `tests/SplashTheMusical.Tests/Fixtures/Looks`.
`LookSvgsTests` adds the same diagrams to `mise run same-picture-looks`, and `mise run look-sheets` draws a sheet per
look beside mermaid.js, in Chromium and through flutter_svg.

### The tones

A diagram type of STM's own draws a role, an edge kind, a numbered mark and a chart's series in the
[tones](enhanced-diagrams.md#the-tones). `DiagramTones.Of` gives them for a render, in STM's looks, the colour schemes, a
host's look and the `mermaid` look with any of its themes. No look holds a list of them. They are derived:

| Part | Where its colour comes from |
|---|---|
| `plain` | The theme's node fill, node outline and text |
| `active`, `good`, `fail` | The look's colours of the classes `active`, `done` and `blocked`, or the defaults of the animation's roles in a look without them |
| `ask` | Amber, or violet or teal in a look where amber is within 30 degrees of the hue of one of the three above |
| `other` | Violet, teal or magenta, the first whose hue is 30 degrees from those above and from the node outline |
| `muted` | The text mixed halfway into the background |
| Numbered marks | The text's colour, with the number in the background's |
| Series | The colour of `active`, then up to nine others without a red |

Each is then moved towards black or white until an outline, a line and a series have a contrast of 3 to 1 and text has
4.5 to 1. `ToneDrawing` draws the signs, and the hatch of a wait. The hatch has the tone's outline colour, so text stands
beside it and not on it. `DiagramTonesTests` holds the contrasts, the hues of `fail` and `act`, and that the signs and
the dashes differ without their colours.

STM's looks take their gantt chart's bars from the tones too: `plain` for a task, `active`, `muted` for a done one and
`fail` for a critical one. The looks and the colour schemes take an XY chart's `plotColorPalette` from the series. A
value on a bar is readable on every series, which in a dark look is a dark colour, so those themes also have
`xyChart.dataLabelOutsideColor` for a value above its bar.

### What a look cannot do

A look does not change the outline of a shape, the route of an edge or the shape of an arrowhead, beyond what the
config, the theme variables and the options control. If a look of ipjohnson/SplashTheMusical#266 needs one of them, it
becomes a named option, and the renderer that draws it reads the option. The shadow and the sheen are such options.

A look draws no `filter`, so it has no blur, drop shadow or glow but the stacked copies of `LookShadow`, whose edge
fades in 3 to 6 steps rather than smoothly. It has no gradient but the vertical one of `LookSheen`, laid over a fill
and not in place of it. The shadow and the sheen reach the nodes of the six graph types and a sequence diagram's
participant boxes and notes, and no edge, group, C4 element or other type's shape.

### Layout engines

ipjohnson/SplashTheMusical#265 says layout stays swappable through `ILayoutEngine`, and it is. The flowchart, state,
class, ER and requirement modules lay out with a registered engine that answers to the resolved `layout`, through
`GraphLayoutChoice`, and STM draws its result with the look's shapes, markers, labels and styles.
[A host's engine](elk-layout.md#a-hosts-engine) in the ELK layout document records the decisions. A look reaches
the layout through spacing and `layout` in its config defaults and through options, so a look can name a host's engine
as its default, under the site config.

## Rollout

Each row is one pull request, in order.

| Step | Pull request | Done when |
|---:|---|---|
| 1 | The probe's script and the attribute lists in `SvgValues` | The script draws a corpus case's SVG through `flutter_svg` and fails on `unhandled element` |
| 2 | `SvgOutput`, and styles in the attribute mode | The same-picture score is 0.99 or more on the corpus cases without markers or baseline attributes |
| 3 | Arrowheads | The same on the cases with markers |
| 4 | Text baselines and the one font family | The same on every accepted corpus case. The probe prints no `unhandled element` for 20 cases of each type |
| 5 | The same-picture run in CI's `l4` job, and the README | CI fails when an attribute output scores under 0.99 |
| 6 | `IDiagramLook`, with the mermaid.js look as the default | `mise run stm-svg` writes the same bytes for every corpus case before and after |
| 7 | The two options, and `docs/adding-a-diagram-type.md` | A test look turns each option on, and the mermaid.js look's output is unchanged |

ipjohnson/SplashTheMusical#266 then added STM's own looks, after step 7. AgentDriver can move to the attribute output
after step 5, in the mermaid.js look.

## What is not proven

- The probe resolved styles with Chromium. `SvgWriter` now resolves them itself, and its cascade is compared with
  Chromium's computed styles on the cases of `tests/SplashTheMusical.Tests/Fixtures/Cascade`, not on every rule of the
  corpus. The same-picture run covers the corpus's rules.
- The direction at the end of a closed subpath is the bisector SVG gives. No fixture case checks it, because
  `getPointAtLength` does not show it, and the two marked corpus paths that end with `Z` have no length.
- Baseline folding is held to Chromium at a scale of 1. Chromium rounds the ascent and descent in device pixels, so at
  another scale its baselines move by up to half a device pixel, and flutter_svg draws a baseline up to 1 px lower.
- The probe drew three diagrams. Step 4 drew 20 accepted cases of each type STM draws, all 7 of `info`, which
  the files of `tools/flutter-svg-probe/cases` name.
- No run compared a Flutter app's picture with Chromium's pixel by pixel. The same-picture test compares the two
  outputs in Chromium, and the allowlist holds the attribute output to what `flutter_svg` draws.

## Decisions

Each was an open question of this design. Each can be reversed, at the cost its row gives, so none waits for a review.
The owner overrides one by saying so on ipjohnson/SplashTheMusical#265.

| # | Question | Decision | What it costs to reverse |
|---:|---|---|---|
| 1 | The names | `SvgOutput`, `IDiagramLook`, `MermaidOptions.Look`, `MermaidOptions.Output` and the same two on `RenderOptions` | A rename in one pull request and at AgentDriver's call sites. The packages can break their API until 1.0, ipjohnson/SplashTheMusical#65 |
| 2 | Shadows in the attribute output | No `filter`. `LookOptions.Shadow`, off by default, draws a shadow as offset copies of the outline grown by strokes, in both outputs | Removing the option is a break for a host that sets it. Drawing it with a `filter` would lose it in flutter_svg |
| 3 | Rules in a host's look | `CssRule`, `CssSelector` and `CssDeclaration` stay internal | Nothing. Making them public later adds API and breaks no host. The other order would break hosts |
| 4 | The x-height for `dominant-baseline: middle` | `TextMetrics` gets an `XHeight` property that defaults to 0, and the generated font tables give it. At 0 the writer takes half the font size | Nothing for a host's `ITextMeasurer`, which compiles unchanged. Removing the property later is a break |
| 5 | The probe in CI | A weekly workflow, as `upstream-canary.yml` is | A one-line change of the workflow's trigger |
| 6 | Looks for light and dark | Two looks, such as `calm` and `calm-dark`, as ipjohnson/SplashTheMusical#266 shipped them | A rename at a host's call sites, while the packages are before 1.0 |
| 7 | Whether AgentDriver waits for the layered engine | No. It moves to STM on the dagre port's layouts, with the separate edge labels option | Nothing. When the engine draws a type, a host that wants the old layout sets `layout: dagre` in its site config |
| 8 | Where compact output is made | In `SvgWriter`, one option `LookOptions.CompactOutput` for all of its parts, off in `MermaidJsLook` | Splitting it into an option per part adds properties and breaks no host. Moving it into the modules would repeat it in each |
| 9 | Which definitions compact output leaves out | A `marker`, `filter`, gradient, `clipPath` or `mask` whose id no `url(#id)` or `href="#id"` of the document names, the stylesheet included | Writing every definition again is a change to one method, `CompactOutput.Finish`, and gives back the 49,044 characters of the benchmark set's stylesheet outputs |
| 10 | How a compact render gets the definitions the renderers keep in `MermaidStyles` | It does not. The renderers write them through the writer, so no cached bytes need a second form and the style cache's key does not hold the look's options | Keeping a split, per-marker fragment for compact renders would save the writing of the markers per render, at the cost of a second cached form and a key or a field that tells them apart |
| 11 | The decimals of compact output | 2 for coordinates, lengths and angles, 6 for the factors of `scale()`, `matrix()`, `skewX()` and `skewY()`. Opacities, font sizes and the stylesheet are not rounded | Changing the numbers is two constants of `CompactOutput` and a run of `mise run same-picture-compact`. Rounding factors to 2 is not safe |
| 12 | Which empty elements compact output leaves out | A `g` or `defs` with no text and no drawn element inside, whose id nothing names. Not an empty `text` or `tspan`, whose `x`, `y` and `dx` a browser may still apply, nor an element in a marker or a filter | Keeping empty groups is one line of `CompactOutput.Open`, and gives back 2,087 characters on the benchmark set. A rule with `+` or `~` would make a dropped group visible to selectors, and `CompactOutputTests` fails when a core type adds one |
| 13 | Class names in compact output | Each once, in their order | One line of `CompactOutput.Value`, 896 characters on the benchmark set |
| 14 | Clips of the attribute output's arrowheads in compact output | One `clipPath` per marker, named by each of its ends | One condition in `SvgWriter.WriteMarkerShapes`, 6,091 characters on the benchmark set |
| 15 | Pruning the stylesheet per render | Not done, in either output | A look that wants a short stylesheet supplies short rules. Pruning later would give up the cached stylesheet bytes for each compact render |
| 16 | `class`, `data-*` and one `font-family` in the attribute output | Not changed by compact output, because a host may read them | Each is an option of its own later, which breaks no host: 12.3%, 4.7% and 6.1% of the benchmark set's compact attribute output |

The diagrams in AgentDriver's own documents are sequence diagrams, flowcharts, state diagrams, an ER diagram and a
class diagram. STM draws all five types.

0.1.0-alpha was published to nuget.org on 2026-12-01 (ipjohnson/SplashTheMusical#267). nuget.org refuses a version it
has, so the owner pushes the tag of each release.
