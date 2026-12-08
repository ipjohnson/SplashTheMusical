<img src="artwork/01-poster-classic.png" alt="Splash The Musical: a mermaid holding C# above the New York skyline. An AgentDriver original." width="480" />

[![Main](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml/badge.svg)](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml)
[![NuGet](https://img.shields.io/nuget/vpre/SplashTheMusical)](https://www.nuget.org/packages/SplashTheMusical)

**Mermaid diagrams in .NET, drawn the way mermaid.js draws them, with no browser, no Node and no JavaScript.**

SplashTheMusical (STM) parses Mermaid text into a typed model, writes the model back as Mermaid text, and renders it to
SVG. It runs anywhere .NET 10 runs, including native AOT and WebAssembly.

- **Checked against mermaid.js, not against itself.** Every change is tested on 4,745 corpus cases whose expected
  results come from mermaid.js 12.3.0 running in Chromium. The [parity report](https://ipjohnson.github.io/SplashTheMusical/parity)
  and the [side-by-side comparison](https://ipjohnson.github.io/SplashTheMusical/compare/) are rebuilt from that corpus
  on every push to main.
- **Native AOT from the start.** No reflection, no regex and no runtime code generation. CI publishes the `stm` command
  and a sample host with native AOT on Linux, macOS and Windows, and fails when their results differ from the JIT run.
  A host that publishes with native AOT renders about 9% faster with `<OptimizationPreference>Speed</OptimizationPreference>`,
  for about 4% more binary.
- **One dependency.** The core package references only `Microsoft.Extensions.DependencyInjection.Abstractions`.
- **Safe for input you did not write.** Every call has a deadline and size limits. The SVG is written through an
  allowlist of elements, attributes and CSS values, so a source cannot inject script or `url(`. STM never fetches an
  image or a font.
- **Fast parsing.** CI fails when any parse is slower or allocates more than [Mermaider](https://github.com/ipjohnson/mermaider)
  0.17.0. On the large flowchart benchmark STM parses in 22 µs and 10 KB, against Mermaider's 59 µs and 56 KB.
- **Text in, text out.** Parse a diagram, change the model in C#, and write it back as Mermaid that mermaid.js reads
  the same way. Round trips are property-tested on 10,000 random documents per diagram type.

[Try it in your browser](https://ipjohnson.github.io/SplashTheMusical/playground), where STM and mermaid.js draw the
same source side by side.

## Install

```bash
dotnet add package SplashTheMusical --prerelease
```

## Render

```csharp
using SplashTheMusical;

string svg = Mermaid.Default.RenderSvg("""
	flowchart TD
	  A[Order placed] --> B{In stock?}
	  B -->|yes| C[Ship]
	  B -->|no| D[Back-order]
	""");
```

A host that uses dependency injection registers `IMermaid` with `services.AddSplashTheMusical()`.

## Parse and report errors

```csharp
if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
{
	foreach (var diagnostic in diagnostics)
	{
		Console.WriteLine(diagnostic); // 3:1: error: Parse error on line 3: ... Expecting an id, got 'EOF'
	}
}
```

STM accepts and refuses the same sources as mermaid.js, and its messages follow mermaid.js's.

## Generate

```csharp
using SplashTheMusical.Diagrams.Flowchart;

var chart = (FlowchartDocument)Mermaid.Default.Parse("flowchart LR\n  A[Order placed] --> B{In stock?}\n");
chart.Nodes.Add(new FlowchartNode("C") { Label = "Ship", Shape = "square" });
chart.Edges.Add(new FlowchartEdge("B", "C", "B-C") { Label = "yes" });

string text = Mermaid.Default.Write(chart);
string svg = Mermaid.Default.RenderSvg(chart);
```

## How close it is to mermaid.js

STM draws 34 diagram types. Each corpus case is compared at five levels: L0 accepts and refuses the same sources, L1
parses the same model, L2 draws the same elements, L3 places them in the same boxes within tolerance, and L4 compares
the rasters of the two SVGs. These are the rates on the cases mermaid.js or STM accepts.

| Type | Cases | L1 model | L2 elements | L3 geometry | L4 raster |
|---|---:|---:|---:|---:|---:|
| sequence | 425 | 98.1% | 99.3% | 93.2% | 99.5% |
| gantt | 84 | 100% | 100% | 100% | 100% |
| pie | 65 | 100% | 100% | 100% | 100% |
| xychart | 76 | 100% | 100% | 97.4% | 100% |
| quadrant chart | 51 | 100% | 100% | 100% | 100% |
| C4 | 63 | 100% | 100% | 92.1% | 100% |
| treemap | 51 | 100% | 100% | 100% | 100% |
| sankey | 29 | 100% | 100% | 100% | 100% |
| packet | 22 | 100% | 100% | 100% | 100% |
| user journey | 30 | 100% | 100% | 100% | 100% |
| timeline | 59 | 100% | 100% | 100% | 100% |
| radar | 24 | 100% | 100% | 100% | 100% |
| Ishikawa | 26 | 100% | 100% | 92.3% | 100% |
| Wardley map | 61 | 100% | 100% | 98.4% | 100% |
| Cynefin | 39 | 100% | 100% | 100% | 100% |
| event modeling | 47 | 100% | 100% | 100% | 100% |
| railroad | 123 | 100% | 100% | 100% | 100% |
| tree view | 87 | 100% | 100% | 94.3% | 94.3% |
| git | 226 | 100% | 100% | 83.6% | 93.4% |
| venn | 45 | 100% | 100% | 97.8% | 93.3% |
| agentflow | 195 | 100% | 100% | 92.8% | 92.8% |
| kanban | 47 | 100% | 100% | 100% | 87.2% |
| ZenUML | 35 | 85.7% | 88.6% | 85.7% | 85.7% |
| block | 129 | 96.9% | 96.9% | 96.9% | 88.4% |
| info | 14 | 57.1% | 57.1% | 57.1% | 57.1% |
| flowchart | 921 | 96.1% | 98.5% | 83.3% | 81.1% |
| state | 328 | 83.2% | 79.3% | 83.8% | 80.8% |
| use case | 113 | 100% | 100% | 74.3% | 81.4% |
| class | 481 | 91.7% | 96.9% | 85.0% | 75.7% |
| ER | 364 | 96.7% | 97.0% | 84.6% | 69.8% |
| requirement | 182 | 99.5% | 99.5% | 83.5% | 53.3% |
| swimlane | 70 | 90.0% | 94.3% | 35.7% | 52.9% |
| mindmap | 87 | 100% | 100% | 81.6% | report-only |
| architecture | 71 | 100% | 100% | 98.6% | report-only |

The layouts of the graph types still differ from mermaid.js's. mermaid.js lays out many of these cases with ELK. STM lays
them out with its own layered engine, which reproduces ELK's layouts under
[docs/layered-layout](docs/layered-layout/design.md), and with a port of dagre-d3-es for `layout: dagre`. A swimlane is
laid out with a port of mermaid.js's swimlane layout, which leaves out most of its edge router. Mindmap and architecture
are laid out with ports of cytoscape's force-directed layouts, so L4 reports their scores and does not judge them.

The [parity page of the documentation site](https://ipjohnson.github.io/SplashTheMusical/parity) shows each type's full
row, and `mise run parity` writes them to `.artifacts/parity`.

## The `stm` command

```text
stm render diagram.mmd -o diagram.svg --theme dark
stm parse diagram.mmd
stm format diagram.mmd
stm animate --check diagram.mmd
stm render --animated diagram.mmd -o diagram
```

`stm` is a native AOT build of `src/SplashTheMusical.Cli`. `stm format` writes the diagram back as Mermaid text.
`stm animate` reads the front matter's `animation:` block, which [docs/animation.md](docs/animation.md) designs:
`--expand` prints the tracks and marks a preset or steps become, `--resolve` the resolved steps and tracks as JSON, and
`--check` the block's problems. `stm render --animated` writes the layers and the manifest of an animated diagram to a
folder, and `--bundle` the bundle, as [Animation for viewers without CSS](#animation-for-viewers-without-css) shows.

The `SplashTheMusical` package carries an agent skill, `skills/splashthemusical-animate/SKILL.md`, which tells an agent
how to write an `animation:` block: which action tells which story, how to name targets without ids, the YAML traps,
and how to check the block.

## Limits for untrusted input

```csharp
// The default limits: a 5 second RenderDeadline, 5,000 elements, 20,000 nodes after layout and the others of ResourceLimits.Default.
string svg = Mermaid.Default.RenderSvg(source);

// A token stops the call while it parses, lays out or draws, with OperationCanceledException.
using var request = new CancellationTokenSource(TimeSpan.FromSeconds(30));
svg = Mermaid.Default.RenderSvg(source, cancellationToken: request.Token);

// A host's own limits for every call of one instance, here none at all for trusted input.
var trusted = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });

// Or for one call: a longer deadline and the default limits otherwise.
svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Default with { RenderDeadline = TimeSpan.FromSeconds(20) } });
```

A call that exceeds a limit throws `MermaidResourceLimitException`, which names the limit. `RenderDeadline` is checked
wherever the token is: once per parsed statement, front matter entry and directive, before each node and edge a layout
measures, every 1,024 iterations of the dagre port's loops over the graph, before each word a label wraps at, and before
each element a renderer draws. `RenderSvg` of a source gives the parse and the render one deadline.
`MaxNodesAfterLayout` counts the nodes of the dagre layouts with the dummy nodes of long edges, and is checked before
the ordering phase. For a host's layout engine it counts the nodes and groups, and is checked before the call. A crash fuzzer runs 8 million mutated sources per diagram type each night, and lists each distinct crash in one issue.

## SVG for viewers without CSS

mermaid.js styles its SVG with a `style` element, which viewers such as flutter_svg ignore. `SvgOutput.Attributes`
writes SVG that such a viewer draws as a browser draws the default output. Choose it for an instance, or for one render:

```csharp
var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes });

// Or keep the default and choose it per call.
string svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
```

`stm render --attributes` does the same on the command line. The default stays `SvgOutput.Stylesheet`, mermaid.js's
own output with its scoped stylesheet.

The attribute output resolves the stylesheet and writes the result as presentation attributes on each element. It
leaves out what flutter_svg 2.3.0 does not draw:

- No `style` element and no `style` attribute.
- No `marker` element and no `marker-start` or `marker-end`. Each arrowhead is drawn as a `g` of shapes at the end of
  its line.
- No `filter`, and so no drop shadows.
- No animation, so an animated edge is drawn still.
- No `dominant-baseline`, `alignment-baseline` or `dy` on text. Each line's `y` is moved to the baseline Chromium draws
  it on.
- No `font-style`, because flutter_svg draws italic upright (#322).
- No `mix-blend-mode` and no `shape-rendering`, so a sankey diagram's links are drawn over the labels they cross
  without blending, and its nodes' edges are antialiased (#434).

Every `text` names the one family of `SvgOutput.FontFamily`, Liberation Sans by default, because STM sized every label
for that font. Bundle the four Liberation Sans faces of [tools/oracle/fonts](tools/oracle/fonts) in your app under that
family name. They are under the SIL Open Font License 1.1, in [tools/oracle/fonts/LICENSE](tools/oracle/fonts/LICENSE),
which lets you bundle them with the license text. To draw in another font, give STM an `ITextMeasurer` for it instead,
as [Labels in your own font](#labels-in-your-own-font) shows.

CI rasterizes both outputs of every accepted corpus case in Chromium and fails a pull request when an attribute output
scores under 0.99 against its stylesheet output, shadows and animation aside. The cases that cannot reach it are listed
with their issue in `tools/oracle/same-picture-exceptions.txt`. A weekly workflow draws the attribute output of 627
corpus cases through flutter_svg 2.3.0 and fails when it discards an element.

### Animation for viewers without CSS

A flowchart or sequence diagram with an `animation:` block in its front matter, which
[docs/animation.md](docs/animation.md) designs, animates. `Render` takes every diagram, and its result says whether
it animates:

```csharp
var options = new RenderOptions { Output = SvgOutput.Attributes };
RenderedSvg rendered = Mermaid.Default.Render(source, options);

if (!rendered.IsAnimated)
{
    Draw(rendered.Svg);                     // what RenderSvg writes, and all a still diagram allocates
    return;
}

AnimatedSvg animated = rendered.Animation;
string background = animated.Base;          // the untouched elements the still draws first
foreach (AnimatedLayer layer in animated.Layers)
{
    Draw(layer.Id, layer.Svg);              // the rest of the still in its order, drawn over the base
}

string manifest = animated.Manifest;        // the steps, their labels and the tracks
string bundle = animated.WriteBundle();     // the manifest with every SVG's text inlined, as one JSON document
string still = animated.FrameAtStep(2);     // the still at the end of the third step
string frame = animated.FrameAt(TimeSpan.FromSeconds(1.5));
```

`rendered.Svg` is the SVG of the output the options name, the string `RenderSvg` gives. In the stylesheet output it
plays the animation with CSS in a browser. The base, the layers and the manifest are always in the attribute output
without `CompactOutput`. When the options name that output and the animation has no state or message actions, one
render gives the SVG and the layers. Otherwise the layers take a second render.

The manifest follows [docs/animation/manifest.schema.json](docs/animation/manifest.schema.json), and
[docs/animation.md](docs/animation.md#the-attribute-output-and-the-flutter-player) says how a player reads it. Each
layer is a run of one animated element's elements, with the element's id, or a run of untouched elements, with the id
`static:<n>`. An element whose elements are apart in the still, such as a flowchart edge's line and label, has a layer
per run, and a player applies the id's tracks to each. The base and the layers stacked in order are the still
attribute output, so a host without a player draws them as they are.
`FrameAt` and `FrameAtStep` give the still a player should draw at a time or a step, for a host's tests or for a series
of stills. `stm render --animated diagram.mmd -o folder` writes `base.svg`, the layers and `manifest.json`, and
`stm render --bundle diagram.mmd` writes the bundle.

## Looks

A look decides how every diagram is drawn: config defaults such as the theme, the font family and the spacing, themes
of its own, styles for class names a diagram uses without a `classDef`, and options. With none named, a diagram is
drawn in `MermaidJsLook`, mermaid.js's look, as it is without looks.

### STM's own looks

Every `Mermaid` knows ten looks of STM's own: three looks each in a light and a dark palette, and four that draw
shadows, glows and sheens. A host names one:

```csharp
var mermaid = new Mermaid(new MermaidOptions { Look = "calm", Output = SvgOutput.Attributes });

// Or per render, such as when the app switches to dark mode. Paint StmLook.CalmDark.Background behind the SVG.
string svg = mermaid.RenderSvg(source, new RenderOptions { Look = "calm-dark" });
```

`stm render --look calm` does the same on the command line. Each look has calm colours, text at a contrast of at least
4.5 to 1 with what it is drawn on, as WCAG AA asks of body text, opaque boxes behind edge labels so no edge crosses a
label's text, and edge labels moved off the labels and nodes they would cover. Each colours the classes `idle`,
`active`, `done` and `blocked`, which a diagram puts on a node with `class`, and tells them apart by more than hue:
`idle` is grey with a thin outline, `active` has a heavy outline, `done` a solid tint and `blocked` a dashed outline. A
`classDef` of the same name wins. No look draws a `filter`, so flutter_svg draws the attribute output of each as
Chromium draws the stylesheet output, shadows and sheens included. Each writes the compact output below, so its SVG is
smaller than mermaid.js would write for the same picture. The SVG has no background of its own: `StmLook.Background` is
the colour to paint behind it.

| Look | Light | Dark |
|---|---|---|
| `calm` and `calm-dark`: white nodes with slate outlines on cool grey, 1.5 px lines, 6 px corners, roomy spacing | ![calm](site/public/looks/calm.png) | ![calm-dark](site/public/looks/calm-dark.png) |
| `paper` and `paper-dark`: ink outlines on warm cream, 1 px lines, nearly square corners, dashed groups, tight spacing | ![paper](site/public/looks/paper.png) | ![paper-dark](site/public/looks/paper-dark.png) |
| `soft` and `soft-dark`: lavender nodes, 2.5 px outlines, 12 px corners, the widest spacing | ![soft](site/public/looks/soft.png) | ![soft-dark](site/public/looks/soft-dark.png) |

`lift`, `studio`, `midnight` and `neon` draw a soft shadow under each node, participant box and note, and a glow under a
node of the class `active`. `studio`, `midnight` and `neon` also lay a gradient sheen over each fill. The effects are
copies of each outline, so they cost SVG size: the flowchart of the pictures is 14.5 KB in `calm`, 25 KB in `lift` and
33 KB in `neon`, in the stylesheet output.

| Look | Picture |
|---|---|
| `lift`: white cards on pale grey, floating on a soft slate shadow, 10 px corners | ![lift](site/public/looks/lift.png) |
| `studio`: indigo tinted cards with a white sheen and an indigo shadow, 12 px corners | ![studio](site/public/looks/studio.png) |
| `midnight`: deep navy cards on near black, a heavy shadow and a faint top light | ![midnight](site/public/looks/midnight.png) |
| `neon`: violet outlines and cyan lines on black, a violet glow under each node and a violet to cyan sheen | ![neon](site/public/looks/neon.png) |

For an app such as AgentDriver, `calm` is the one to choose. Its nodes are white or slate, so the four state colours
are the only strong colours in a diagram and stand out at a glance. Its slate palette sits beside an app's own grey and
blue chrome without competing with it, in light and in dark. `paper` suits documents more than an app, and `soft`'s
heavy outlines and wide spacing take more room than an app's panels give.

### A look from a design

A `LookDesign` describes a look as STM's own are described: a name, a `LookPalette` of colours, a `LookShape` of stroke
widths, corners and spacing, a `Dark` flag, and a `LookShadow` and a `LookSheen`, which may be `null`. `ToLook` makes
the look, with a theme of its name over mermaid's `base` theme, the classes `idle`, `active`, `done` and `blocked`, and
the options STM's looks turn on. The host writes no theme variable and no CSS. Each look's `Design` is a starting point:

```csharp
var lift = StmLook.Lift.Design;
var acme = (lift with
{
	Name = "acme",
	Palette = lift.Palette with { Node = new LookPaint("#fff7ed", "#fdba74"), Line = "#9a3412" },
	Shadow = new LookShadow(0, 4, 10, "#7c2d12", 0.18) { ActiveColor = "#f97316" },
	Sheen = new LookSheen(0.7, 0),
}).ToLook();

var branded = new Mermaid(new MermaidOptions { Look = "acme", Output = SvgOutput.Attributes }, looks: [acme]);

// Or pass the look on the render, to an instance that was never given it.
string svg = Mermaid.Default.RenderSvg(source, new RenderOptions { DiagramLook = acme, Output = SvgOutput.Attributes });
```

`RenderOptions.DiagramLook` and `MermaidOptions.DiagramLook` take a look object where `Look` takes a name, and setting
both on one options record throws `ArgumentException`. A `Mermaid` resolves a look it does not know on its first render
and keeps it for the next, so a render in a given look allocates no more than one in a named look. It compares an
`StmLook` by its `Design`, so a host that calls `ToLook` on an equal design per render reuses the first. It keeps the
64 looks used last.

`ToLook`, `LookShadow` and `LookSheen` throw `ArgumentException` on a colour STM does not read or that is not opaque, and
on an opacity or length out of range. The text colours are the host's to choose: STM's own looks keep a contrast of 4.5
to 1, and nothing checks a host's.

### A look of your own

A host implements `IDiagramLook`, gives its looks to `Mermaid`, and names one in `MermaidOptions.Look` or
`RenderOptions.Look`, or passes the object in `DiagramLook`, where the cache compares it by reference. Its
`LookOptions` can hold a `Shadow` and a `Sheen` too.

```csharp
sealed class CalmLook : IDiagramLook
{
	public string Name => "my-calm";

	// Under the site config, the front matter and the directives, which override it unless LockedKeys locks a key.
	public MermaidValue? ConfigDefaults { get; } = /* theme, fontFamily, flowchart.rankSpacing, ... */;

	public IReadOnlyList<LookClass> Classes { get; } = [new LookClass("done", ["fill:#2e7d32", "stroke:#1b5e20"])];

	// Opaque boxes behind edge labels, no edge label on another label or a node, and a smaller SVG.
	public LookOptions Options { get; } = new() { OpaqueEdgeLabels = true, SeparateEdgeLabels = true, CompactOutput = true };
}

var mermaid = new Mermaid(new MermaidOptions { Look = "my-calm" }, looks: [new CalmLook()]);
```

A `classDef done` in a diagram wins over the look's class `done`. A look of the same name as one of STM's own replaces it. With dependency injection, every `IDiagramLook` the
container holds is given to the `Mermaid` it registers. [docs/looks-and-svg-writers.md](docs/looks-and-svg-writers.md)
is the design.

`LookOptions.CompactOutput` writes a smaller SVG that draws the same picture, in either output. It writes only the
markers, filters and gradients the diagram names, coordinates to 2 decimals, each class name once and no empty groups.
The large benchmark flowchart is 21% smaller in the stylesheet output and 30% smaller in the attribute output. STM's own
looks turn it on, and `MermaidJsLook` leaves it off. A look that changes nothing else draws mermaid.js's diagrams
smaller:

```csharp
sealed class CompactLook : IDiagramLook
{
	public string Name => "compact";

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { CompactOutput = true };
}

var mermaid = new Mermaid(new MermaidOptions { Look = "compact", Output = SvgOutput.Attributes }, looks: [new CompactLook()]);
```

### Colour schemes

`ColorSchemeLook` draws every diagram type in colours derived from a background and a foreground colour, and
optionally an accent, a line and a muted colour. Label text has a contrast of at least 4.5 to 1 on its fill, and the
classes `idle`, `active`, `done` and `blocked` get colours of the scheme. Give two colours:

```csharp
var brand = new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b"));
var mermaid = new Mermaid(new MermaidOptions { Look = "brand" }, looks: [brand]);
```

Or name one of the 15 built-in schemes, the palettes of Mermaider, which every `Mermaid` knows: `scheme-zinc-light`,
`scheme-zinc-dark`, `scheme-tokyo-night`, `scheme-tokyo-night-storm`, `scheme-tokyo-night-light`,
`scheme-catppuccin-mocha`, `scheme-catppuccin-latte`, `scheme-nord`, `scheme-nord-light`, `scheme-dracula`,
`scheme-github-light`, `scheme-github-dark`, `scheme-solarized-light`, `scheme-solarized-dark` and `scheme-one-dark`.

```csharp
var mermaid = new Mermaid(new MermaidOptions { Look = "scheme-nord" });
string dark = mermaid.RenderSvg(source);
string light = mermaid.RenderSvg(source, new RenderOptions { Look = "scheme-nord-light" });
```

STM draws no background, so paint the scheme's `ColorScheme.Background` behind the SVG. `ColorSchemeLook.BuiltIn`
gives the colours of each built-in scheme. A colour the scheme refuses, such as one
that is not opaque, throws `ArgumentException` when the look is made. The scheme is a theme, so it works in both SVG
outputs, and a site config or a diagram that names another `theme` draws in that theme.

## Layout engines

mermaid's `layout` key names the engine of a flowchart, state, class, ER or requirement diagram. STM has `elk`, its
layered engine and the default, and `dagre`. A host adds an engine by implementing `ILayoutEngine`: it gets a
`LayoutGraph` of measured nodes, groups and edges with their labels, and writes each node's and group's box, each
edge's route and each label's centre into it. STM draws the result with its own shapes, markers, labels and looks. An
engine named `dagre` or `elk` replaces STM's engine of that name.

```csharp
sealed class GridEngine : ILayoutEngine
{
	public string Name => "grid";

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		// Set node.X and node.Y, each group's box, each edge's Points and each label's X and Y.
	}
}

// A diagram picks it with `layout: grid` in its front matter or directive.
var mermaid = new Mermaid(layoutEngines: [new GridEngine()]);

// Or the site config makes it the default for every diagram, and LockedKeys stops a diagram choosing another.
var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString("grid") });
var gridOnly = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] }, layoutEngines: [new GridEngine()]);
```

With dependency injection, every `ILayoutEngine` the container holds is given to the `Mermaid` it registers. The
render's limits hold for an engine: its token is cancelled with the render's and at `RenderDeadline`, and a value that
is not finite throws `InvalidOperationException` with the engine's name. A host that registers no engine gets the same
SVG as before. [A host's engine](docs/layered-layout/design.md#a-hosts-engine) records the design.

The package `SplashTheMusical.Layout.Sugiyama` adds the layout `sugiyama`, Mermaider's `Sugiyama` engine, which
routes edges orthogonally. A host calls `services.AddSugiyamaLayout()` next to `AddSplashTheMusical()`, or passes
`new SugiyamaLayoutEngine()` to `Mermaid`. It does not reproduce dagre or ELK, so a diagram laid out with it does not
match mermaid.js. [Its README](src/SplashTheMusical.Layout.Sugiyama/README.md) shows a host that makes it the default
and says what of the graph it drops.

## Strict styling

A host that draws diagrams other people write can draw them all in its own look, whatever styling their authors wrote.
With `StrictStyling` set on `MermaidOptions` or `RenderOptions`, a render drops:

- `classDef`, `style` and `linkStyle` statements, a quadrant point's own styles, and C4's `UpdateElementStyle` and
  `UpdateRelStyle`.
- Each class a `:::`, `class` or `cssClass` gives an element, unless it is in `AllowedClasses`.
- The config keys `theme`, `themeVariables`, `themeCSS`, `look` and `fontFamily` of the front matter and the
  directives, at every depth.

The site config, the look and its classes still apply. A class on the allowlist keeps its place on the element and
takes the look's styles, because the diagram's `classDef` of the same name is dropped. A `linkStyle … interpolate` is
dropped with the rest of the `linkStyle`, and a flowchart edge keeps the curve of its own `@{ curve }`.

```csharp
var mermaid = new Mermaid(new MermaidOptions { Look = "calm" });

var diagnostics = new List<MermaidDiagnostic>();
string svg = mermaid.RenderSvg(source, new RenderOptions
{
	StrictStyling = new StrictStyling { AllowedClasses = ["idle", "active", "done", "blocked"] },
	Diagnostics = diagnostics,
});
foreach (var dropped in diagnostics)
{
	// Such as "warning: Strict styling dropped classDef hot." or "... dropped class hot on A."
	logger.LogInformation("{Diagnostic}", dropped);
}

// Or refuse a diagram that styles itself, with a MermaidParseException that names the first item.
var strict = new Mermaid(new MermaidOptions { StrictStyling = new StrictStyling { Mode = StrictStylingMode.Refuse } });
```

`StrictStylingMode.Strip`, the default, draws the diagram without those items and adds a warning per item to
`RenderOptions.Diagnostics`. `StrictStylingMode.Refuse` throws instead. A `click` keeps its `clickable` class. Strict
styling is about uniform output, not safety: the sanitizer checks the SVG either way.

`MermaidOptions.LockedKeys` is mermaid.js's `secure` list. A diagram cannot set a locked key, at any depth, and the
render says nothing about it. Strict styling drops its five config keys the same way, as if they were locked, but
reports or refuses each one, and it leaves the site config's `secure` list as it is. A host can use both: `LockedKeys`
for keys such as `securityLevel` or `maxTextSize`, and strict styling for the author's styling.

## Styles and the style cache

A render resolves the config and the theme of its diagram type, which costs more than drawing a small diagram. Each
`Mermaid` keeps the result in an `IMermaidStyleCache`, so only the first render of a type and config pays for it. The
default `MermaidStyleCache` keeps one entry per diagram type for the instance's own config, and the 64 most recently
used entries of diagrams that set config in front matter or a directive, or of calls that pass a `SiteConfig`.

```csharp
// One cache for several instances, or one that keeps nothing.
var shared = new MermaidStyleCache(capacity: 256);
var light = new Mermaid(styleCache: shared);
var uncached = new Mermaid(styleCache: MermaidStyleCache.None);

// Resolve a document's styles once and pass them to later renders, which then skip the cache.
var document = light.Parse(source);
MermaidStyles styles = light.ResolveStyles(document);
string svg = light.RenderSvg(document, new RenderOptions { Styles = styles });
```

A render uses passed-in styles when their `Key` equals the document's: the same diagram type, site config, themes and
config of the document's own. Otherwise it asks the cache. A host with dependency injection registers its own
`IMermaidStyleCache` before or after `AddSplashTheMusical`. [docs/render-performance.md](docs/render-performance.md)
records the design.

## Labels in your own font

STM sizes every label box with the widths of Liberation Sans, the font mermaid.js's test browser draws in. A host that
draws the SVG in another font builds a measurer from that font's files, one file per face. It names the family in
`SvgOutput.FontFamily`, which the attribute output writes as `font-family` on each `text`:

```csharp
var faces = new[] { "IBMPlexSans-Regular.ttf", "IBMPlexSans-Bold.ttf" }.Select(File.ReadAllBytes);
var measurer = FontFileTextMeasurer.FromBytes("IBM Plex Sans", faces);
var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" } }, textMeasurer: measurer);
```

`FontFileTextMeasurer.FromStreams` reads streams instead. STM opens no file and downloads nothing. A file that is not a
TrueType or OpenType font, or is truncated or corrupted, throws `InvalidDataException`. A variable font is measured at
its default instance.

## Keeping up with mermaid.js

A daily workflow checks npm for a new mermaid release. When one appears it reruns the oracle on the corpus and opens a
pull request with a report of what changed, down to the parsers whose grammar changed. A weekly run does the same for
the newest pre-release. [docs/upstream-updates.md](docs/upstream-updates.md) describes the process.

## More

- [Documentation site](https://ipjohnson.github.io/SplashTheMusical/), with the playground, the comparison and the
  parity report
- [The parity plan](docs/mermaid-parity-plan.md), STM's design
- [Adding a diagram type](docs/adding-a-diagram-type.md)
- [The artwork collection](artwork/README.md), with all six logo concepts and the selected NuGet icon

STM is MIT licensed. Code derived from other projects is listed in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
