# Looks

A look decides how STM draws every diagram: its colours, line weights, corners, spacing and the styles of a few class
names. With no look named, STM draws mermaid.js's own look. Every `Mermaid` also knows ten looks of STM's own: three
looks each in a light and a dark palette, and four that draw shadows, glows and sheens:

```csharp
var mermaid = new Mermaid(new MermaidOptions { Look = "calm" });

// Or per render, such as when the app switches to dark mode.
string svg = mermaid.RenderSvg(source, new RenderOptions { Look = "calm-dark" });
```

`stm render --look calm` does the same on the command line. The SVG has no background of its own, so paint the look's
`StmLook.Background` behind it, such as `StmLook.CalmDark.Background`.

## What every look gives

- Calm colours, and text at a contrast of at least 4.5 to 1 with what it is drawn on, as WCAG AA asks of body text.
- A clear order of weight: nodes are strongest, groups are lighter frames, edges are a muted line colour.
- An opaque box behind each edge label, so no edge line crosses a label's text, and edge labels moved off the labels
  and nodes they would cover.
- The classes `idle`, `active`, `done` and `blocked`, which a diagram puts on a node with `class`, each in its own
  colour and told apart by more than hue: `idle` is grey with a thin outline, `active` has a heavy outline, `done` a
  solid tint and `blocked` a dashed outline. A `classDef` of the same name in the diagram wins.
- No `filter`, so the [attribute output](./attribute-output) of each look draws in flutter_svg as the default output
  draws in a browser, shadows and sheens included.

## The six light and dark looks

Each drawing on this page is one release pipeline, drawn in your browser by the web viewer `<stm-diagram>` in that look
on the look's `StmLook.Background`. Its nodes carry the classes `done`, `active`, `idle` and `blocked`.

### calm and calm-dark

White nodes with slate outlines on a cool grey, 1.5 px lines, 6 px corners and roomy spacing.

<LookDiagram look="calm" />

<LookDiagram look="calm-dark" />

### paper and paper-dark

Ink outlines on warm cream, 1 px lines, nearly square corners, dashed groups and tight spacing.

<LookDiagram look="paper" />

<LookDiagram look="paper-dark" />

### soft and soft-dark

Lavender nodes, 2.5 px outlines, 12 px corners and the widest spacing.

<LookDiagram look="soft" />

<LookDiagram look="soft-dark" />

## The looks with effects

`lift`, `studio`, `midnight` and `neon` draw a soft shadow under each node, participant box and note, and a glow under a
node of the class `active`. `studio`, `midnight` and `neon` also lay a gradient sheen over each fill. Each effect is
copies of an outline, with no filter, so the SVG is larger: a flowchart of 14.5 KB in `calm` is 25 KB in `lift` and
33 KB in `neon`.

### lift

White cards on pale grey that float on a soft slate shadow, with 10 px corners.

<LookDiagram look="lift" />

### studio

Indigo tinted cards with a white sheen at the top and an indigo shadow, with 12 px corners.

<LookDiagram look="studio" />

### midnight

Deep navy cards on near black, with a heavy shadow and a faint top light.

<LookDiagram look="midnight" />

### neon

Violet outlines and cyan lines on black, with a violet glow under each node and a violet to cyan sheen.

<LookDiagram look="neon" />

## A look from a design

A `LookDesign` describes a look as STM's own are described: a name, a `LookPalette`, a `LookShape`, a `Dark` flag, and
a `LookShadow` and a `LookSheen`, which may be `null`. `ToLook` makes the look, and the host writes no theme variable and
no CSS. Each of STM's looks gives its design, as a starting point:

```csharp
using SplashTheMusical.Looks;

var lift = StmLook.Lift.Design;
var acme = (lift with
{
	Name = "acme",
	Palette = lift.Palette with { Node = new LookPaint("#fff7ed", "#fdba74"), Line = "#9a3412" },
	Shadow = new LookShadow(0, 4, 10, "#7c2d12", 0.18) { ActiveColor = "#f97316" },
	Sheen = new LookSheen(0.7, 0),
}).ToLook();

var mermaid = new Mermaid(new MermaidOptions { Look = "acme" }, looks: [acme]);

// Or pass the look on the render, to an instance that was never given it.
string svg = Mermaid.Default.RenderSvg(source, new RenderOptions { DiagramLook = acme });
```

`DiagramLook` takes a look object where `Look` takes a name, and setting both throws `ArgumentException`. A `Mermaid`
keeps a look it was passed for its next renders, and compares a look from a design by its design, so calling `ToLook`
on an equal design per render costs what naming the look does.

A colour STM does not read or that is not opaque, and an opacity or length out of range, throw `ArgumentException`.

## Which to choose

For an app such as AgentDriver, choose `calm`. Its nodes are white or slate, so the four state colours are the only
strong colours in a diagram and stand out at a glance. Its slate palette sits beside an app's own grey and blue chrome
without competing with it, in light and in dark. `paper` suits documents more than an app, and `soft`'s heavy
outlines and wide spacing take more room than an app's panels give.

## A look of your own

A host implements `IDiagramLook`, gives its looks to `Mermaid`, and names one in `MermaidOptions.Look` or
`RenderOptions.Look`. Or it passes the object in `DiagramLook`, where the cache compares it by reference. A look gives
config defaults, themes, styles for class names and options. Each but the name has a default.

```csharp
using SplashTheMusical;
using SplashTheMusical.Looks;

var mermaid = new Mermaid(new MermaidOptions { Look = "my-calm" }, looks: [new CalmLook()]);

sealed class CalmLook : IDiagramLook
{
	public string Name => "my-calm";

	// Under the site config, the front matter and the directives, which override it unless LockedKeys locks a key.
	public MermaidValue? ConfigDefaults { get; } = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["theme"] = MermaidValue.FromString("neutral"),
		["fontFamily"] = MermaidValue.FromString("Liberation Sans"),
	});

	public IReadOnlyList<LookClass> Classes { get; } = [new LookClass("done", ["fill:#2e7d32", "stroke:#1b5e20"])];

	// Opaque boxes behind edge labels, no edge label on another label or a node, and a smaller SVG.
	public LookOptions Options { get; } = new() { OpaqueEdgeLabels = true, SeparateEdgeLabels = true, CompactOutput = true };
}
```

A `classDef done` in a diagram wins over the look's class `done`. A look of the same name as one of STM's own replaces
it. With dependency injection, every `IDiagramLook` the container holds is given to the `Mermaid` it registers.
`LookOptions` can hold a `Shadow` and a `Sheen` too.
[docs/looks-and-svg-writers.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/looks-and-svg-writers.md)
is the design.

## Compact output

`LookOptions.CompactOutput` writes a smaller SVG that draws the same picture, in either output. It writes only the
markers, filters and gradients the diagram names, coordinates to 2 decimals, each class name once and no empty groups.
The large benchmark flowchart is 21% smaller in the stylesheet output and 30% smaller in the attribute output. STM's own
looks turn it on, and mermaid.js's look leaves it off. A look that changes nothing else draws mermaid.js's diagrams
smaller:

```csharp
using SplashTheMusical.Looks;

var compact = new Mermaid(new MermaidOptions { Look = "compact" }, looks: [new CompactLook()]);

sealed class CompactLook : IDiagramLook
{
	public string Name => "compact";

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { CompactOutput = true };
}
```

## Light handDrawn drawing

A diagram in the `handDrawn` look draws each roughjs stroke as mermaid.js does, so it matches mermaid.js exactly. That
costs size: the large benchmark class diagram is 438,744 characters, 20 times its classic look. With
`LookOptions.HandDrawnDetail` set to `HandDrawnDetail.Light`, the same diagram still has sketchy outlines and hatched
fills in the same colours, at the same angle and gap, but each outline is one stroke, each hatch line one straight
segment, and each number has at most 2 decimals. The large class diagram is then 12% of the characters, and its
render allocates fewer bytes and takes less time. A diagram whose text outweighs its shapes saves less. The light
drawing is STM's own, so it is not held to mermaid.js, and a node can be a little smaller. Both outputs draw it the
same. The default, `HandDrawnDetail.Exact`, is mermaid.js's drawing:

```csharp
using SplashTheMusical.Looks;

var light = new Mermaid(new MermaidOptions { Look = "light-sketch" }, looks: [new LightSketchLook()]);

sealed class LightSketchLook : IDiagramLook
{
	public string Name => "light-sketch";

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { HandDrawnDetail = HandDrawnDetail.Light };
}
```

## Colour schemes

`ColorSchemeLook` draws every diagram type in colours derived from a background and a foreground colour, and
optionally an accent, a line and a muted colour. Label text has a contrast of at least 4.5 to 1 on its fill, and the
classes `idle`, `active`, `done` and `blocked` get colours of the scheme. Give two colours:

```csharp
using SplashTheMusical.Looks;

var brand = new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b"));
var branded = new Mermaid(new MermaidOptions { Look = "brand" }, looks: [brand]);
```

Or name one of the 15 built-in schemes, the palettes of Mermaider, which every `Mermaid` knows: `scheme-zinc-light`,
`scheme-zinc-dark`, `scheme-tokyo-night`, `scheme-tokyo-night-storm`, `scheme-tokyo-night-light`,
`scheme-catppuccin-mocha`, `scheme-catppuccin-latte`, `scheme-nord`, `scheme-nord-light`, `scheme-dracula`,
`scheme-github-light`, `scheme-github-dark`, `scheme-solarized-light`, `scheme-solarized-dark` and `scheme-one-dark`.

```csharp
var nord = new Mermaid(new MermaidOptions { Look = "scheme-nord" });
string dark = nord.RenderSvg(source);
string light = nord.RenderSvg(source, new RenderOptions { Look = "scheme-nord-light" });
```

STM draws no background, so paint the scheme's `ColorScheme.Background` behind the SVG. `ColorSchemeLook.BuiltIn`
gives the colours of each built-in scheme. A colour the scheme refuses, such as one that is not opaque, throws
`ArgumentException` when the look is made. The scheme is a theme, so it works in both SVG outputs, and a site config or
a diagram that names another `theme` draws in that theme.
