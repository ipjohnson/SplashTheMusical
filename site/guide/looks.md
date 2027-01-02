# Looks

A look decides how STM draws every diagram: its colours, line weights, corners, spacing and the styles of a few class
names. With no look named, STM draws in the look `stm`, which has mermaid.js's colours and, outside gantt charts, sequence
diagrams, ER diagrams, XY charts, user journeys and git graphs, its shapes.
[The look `mermaid`](#the-default-and-mermaid-js-s-drawing) draws what mermaid.js draws. Every `Mermaid` also knows ten
looks with a design of their own: three looks each in a light and a dark palette, and four that draw shadows, glows and
sheens:

::: code-group

```csharp [C#]
var mermaid = new Mermaid(new MermaidOptions { Look = "calm" });

// Or per render, such as when the app switches to dark mode.
string svg = mermaid.RenderSvg(source, new RenderOptions { Look = "calm-dark" });
```

```ts [TypeScript]
import { MermaidOptions, RenderOptions, createMermaid, renderSvg } from 'splash-the-musical';

const options = new MermaidOptions();
options.look = 'calm';
const mermaid = createMermaid({ options });

// Or per render, such as when the app switches to dark mode.
const dark = new RenderOptions();
dark.look = 'calm-dark';
const svg = renderSvg(source, dark, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(options: MermaidOptions()..look = 'calm');

  // Or per render, such as when the app switches to dark mode.
  final svg = renderSvg(source, options: RenderOptions()..look = 'calm-dark', mermaid: mermaid);
  print(svg);
}
```

:::

`stm render --look calm` does the same on the command line. The SVG has no background of its own, so paint the look's
`StmLook.Background` behind it, such as `StmLook.CalmDark.Background`, which TypeScript and Dart spell
`StmLook.calmDark.background`.

## The default and mermaid.js's drawing

| Look | What it draws |
|---|---|
| `stm` | The default: mermaid.js's config, themes and styles, and STM's enhanced layout in the diagram types that have one, which are the gantt chart, the sequence diagram, the ER diagram, the XY chart, the user journey and the git graph. It draws a treemap as bars and a flowchart as a matrix when the source asks for them, and every other type as `mermaid` does |
| `mermaid` | What mermaid.js draws, in every type |

Every look of STM's own draws a gantt chart in the enhanced layout too. Each task's name stands in a column at the left,
and its bar on an axis of days under months. A line runs from a task to the one that starts after it, and a critical task
has a sign besides its colour. Comments above a task add what Mermaid has no syntax for, such as who does it and how far
it is. mermaid.js ignores them, so the source draws in every Mermaid host:

<<< @/.vitepress/theme/diagrams/shop-plan.mmd{mermaid}

<LookDiagram look="calm" diagram="plan" />

A sequence diagram is drawn in the enhanced layout too. Each participant is a card, and each text stands over its own line
or beside it. A wide text widens only the columns it stands over. Comments name the phases, give the time of a message, and
say that one failed or is a second try:

<<< @/.vitepress/theme/diagrams/room-booking.mmd{mermaid}

<LookDiagram look="calm" diagram="booking" />

So is an ER diagram. Each table is a card with a sign for each key, and a relationship ends at the row of its foreign key when
the names show which column it is. Comments say what a table holds and how many rows it has, give the values of a column, mark
the columns that need care and put tables in a group:

<<< @/.vitepress/theme/diagrams/library-tables.mmd{mermaid}

<LookDiagram look="calm" diagram="tables" />

The tables of a [SQL file](./schema-documents#sql) are drawn the same way. An ER diagram whose config has
[`look: handDrawn`](#light-and-heavy-handdrawn-drawing) keeps mermaid.js's layout.

An XY chart is drawn in the enhanced layout too. Its axes have round steps, and the bars of several series stand side by
side. Each line has its name at its end. Comments draw a target, name what happened at a category, and call out a value:

<<< @/.vitepress/theme/diagrams/library-loans.mmd{mermaid}

<LookDiagram look="calm" diagram="loans" />

A user journey is drawn in the enhanced layout as well. The scores are one curve over the sections, with a face at each, and
the best and the worst stand out. Comments add what the person said and what would help:

<<< @/.vitepress/theme/diagrams/library-visit.mmd{mermaid}

<LookDiagram look="calm" diagram="library" />

A git graph is drawn in the enhanced layout too. A branch is a lane with its name at its start, and the lane is free again
once the branch is merged. No label is turned, and none touches a line. Comments say what a branch is for and when a commit
was made, and add a note. When every commit has a date, the lanes stand to scale and a long wait is a break:

<<< @/.vitepress/theme/diagrams/shop-release.mmd{mermaid}

<LookDiagram look="calm" diagram="release" />

A treemap is drawn as mermaid.js draws it, until its source asks for bars with `%% @view bars`. Then each group has a bar for
its sum with the bars of its parts under it, the largest first, and each bar has its value and its share of the whole. Use it
when a reader compares sizes:

<<< @/.vitepress/theme/diagrams/disk-space.mmd{mermaid}

<LookDiagram look="calm" diagram="disk" />

A flowchart keeps mermaid.js's layout too, until its source asks for a matrix with `%% @view matrix`. Then each node is a row
and a column, and a filled cell is an edge from the row to the column. What uses the others comes first, so a cell on the far
side of the diagonal closes a cycle and stands out. A subgraph is a band, and each row and column ends in its count. Use it
when a graph of up to 60 nodes has too many edges to follow. An animated flowchart
[plays its steps on the matrix](/guide/animation#a-flowchart-as-a-matrix) too:

<<< @/.vitepress/theme/diagrams/project-references.mmd{mermaid}

<LookDiagram look="calm" diagram="projects" />

### A title, notes and a source on any type

Every other type keeps mermaid.js's layout, and takes the comments of the whole diagram too. `@title`, `@subtitle`, `@note`,
`@source` and `@leftout` above the keyword stand around the picture:

<<< @/.vitepress/theme/diagrams/library-shares.mmd{mermaid}

<LookDiagram look="calm" diagram="shares" />

In a flowchart, a swimlane diagram, a class diagram, a state diagram and a requirement diagram, a `@note` above a statement is
about the part that the statement draws. A number stands at the part, and the same number stands under the picture with the
text:

```mermaid
flowchart TD
  %% @note The machine reads the label.
  drop([Book drop]) --> sorted{Damaged?}
  %% @note Three people work here.
  subgraph back[Back room]
    sorted -->|yes| repair[Repair desk]
  end
```

A note inside a collapsed group is in the picture once the group opens. A member of a class can have a note too:

```mermaid
classDiagram
  %% @note A loaf is never changed after it is baked.
  class Loaf {
    %% @note In grams.
    +int weight
  }
  %% @note One order in nine has more than ten.
  Order *-- Loaf : holds
```

`@title` takes the place of a title that the diagram has in Mermaid's own syntax. A diagram that plays an
[animation](/guide/animation#a-title-and-notes-around-it) plays it between them.

[The enhanced layouts](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/enhanced-diagrams.md#each-types-words)
list the words of each type.

`MermaidOptions.Look = "mermaid"` and `stm render --look mermaid` ask for mermaid.js's drawing. So does an author, for
one diagram, with a comment that mermaid.js ignores:

```mermaid
%% @look mermaid
gantt
  dateFormat YYYY-MM-DD
  Orders :orders, 2027-01-11, 9d
  Card payments :after orders, 20d
```

`@look` takes the name of any look the host has, and it wins over the look the host names. A name the host does not have
is a warning, and the diagram is drawn in the host's look. A host whose diagrams all keep its own look sets `LockLook`:

::: code-group

```csharp [C#]
var mermaid = new Mermaid(new MermaidOptions { Look = "calm", LockLook = true });
```

```ts [TypeScript]
import { MermaidOptions, createMermaid } from 'splash-the-musical';

const options = new MermaidOptions();
options.look = 'calm';
options.lockLook = true;
const mermaid = createMermaid({ options });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(
    options: MermaidOptions()
      ..look = 'calm'
      ..lockLook = true,
  );
  print(renderSvg('pie\n  "a" : 1', mermaid: mermaid));
}
```

:::

## What every look of STM's own design gives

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
no CSS. Each of STM's looks gives its design, as a starting point. C# changes a copy with `with`, and TypeScript and
Dart change the `copy()` of the design and of its palette:

::: code-group

```csharp [C#]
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

```ts [TypeScript]
import { LookShadow, LookSheen, MermaidOptions, RenderOptions, StmLook, createMermaid, lookPaint, renderSvg } from 'splash-the-musical';

const design = StmLook.lift.design.copy();
design.name = 'acme';
design.palette = design.palette.copy();
design.palette.node = lookPaint('#fff7ed', '#fdba74');
design.palette.line = '#9a3412';
design.shadow = new LookShadow(0, 4, 10, '#7c2d12', 0.18);
design.shadow.activeColor = '#f97316';
design.sheen = new LookSheen(0.7, 0);
const acme = design.toLook();

const options = new MermaidOptions();
options.look = 'acme';
const mermaid = createMermaid({ options, looks: [acme] });

// Or pass the look on the render, to an instance that was never given it.
const once = new RenderOptions();
once.diagramLook = acme;
const svg = renderSvg(source, once);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final lift = StmLook.lift.design;
  final acme = (lift.copy()
        ..name = 'acme'
        ..palette = (lift.palette.copy()
          ..node = lookPaint('#fff7ed', '#fdba74')
          ..line = '#9a3412')
        ..shadow = (LookShadow(0, 4, 10, '#7c2d12', 0.18)..activeColor = '#f97316')
        ..sheen = LookSheen(0.7, 0))
      .toLook();

  final mermaid = createMermaid(options: MermaidOptions()..look = 'acme', looks: [acme]);
  print(renderSvg(source, mermaid: mermaid));

  // Or pass the look on the render, to an instance that was never given it.
  final svg = renderSvg(source, options: RenderOptions()..diagramLook = acme);
  print(svg);
}
```

:::

`DiagramLook` takes a look object where `Look` takes a name, and setting both throws `ArgumentException`, which Dart
throws as an `ArgumentError`. A `Mermaid` keeps a look it was passed for its next renders, and compares a look from a
design by its design, so calling `ToLook` on an equal design per render costs what naming the look does.

A colour STM does not read or that is not opaque, and an opacity or length out of range, throw `ArgumentException`.

## Which to choose

For an app such as AgentDriver, choose `calm`. Its nodes are white or slate, so the four state colours are the only
strong colours in a diagram and stand out at a glance. Its slate palette sits beside an app's own grey and blue chrome
without competing with it, in light and in dark. `paper` suits documents more than an app, and `soft`'s heavy
outlines and wide spacing take more room than an app's panels give.

## A look of your own

A host implements `IDiagramLook`, gives its looks to `Mermaid`, and names one in `MermaidOptions.Look` or
`RenderOptions.Look`. Or it passes the object in `DiagramLook`, where the cache compares it by reference. A look gives
config defaults, themes, styles for class names and options. In C# each but the name has a default. In TypeScript and
Dart the interface has no defaults, so a look gives all five, and `null`, an empty list or a new `LookOptions` where it
has nothing to say.

::: code-group

```csharp [C#]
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

```ts [TypeScript]
import { LookClass, LookOptions, MermaidOptions, createMermaid, mermaidValue, type IDiagramLook } from 'splash-the-musical';

class CalmLook implements IDiagramLook {
	readonly name = 'my-calm';

	// Under the site config, the front matter and the directives, which override it unless lockedKeys locks a key.
	readonly configDefaults = mermaidValue({ theme: 'neutral', fontFamily: 'Liberation Sans' });

	readonly themes = null;

	readonly classes = [new LookClass('done', ['fill:#2e7d32', 'stroke:#1b5e20'])];

	// Opaque boxes behind edge labels, no edge label on another label or a node, and a smaller SVG.
	readonly options = calmOptions();
}

function calmOptions(): LookOptions {
	const options = new LookOptions();
	options.opaqueEdgeLabels = true;
	options.separateEdgeLabels = true;
	options.compactOutput = true;
	return options;
}

const options = new MermaidOptions();
options.look = 'my-calm';
const mermaid = createMermaid({ options, looks: [new CalmLook()] });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final class CalmLook implements IDiagramLook {
  @override
  String get name => 'my-calm';

  // Under the site config, the front matter and the directives, which override it unless lockedKeys locks a key.
  @override
  final MermaidValue? configDefaults = mermaidValue({'theme': 'neutral', 'fontFamily': 'Liberation Sans'});

  @override
  IThemeProvider? get themes => null;

  @override
  final List<LookClass> classes = [
    LookClass('done', ['fill:#2e7d32', 'stroke:#1b5e20']),
  ];

  // Opaque boxes behind edge labels, no edge label on another label or a node, and a smaller SVG.
  @override
  final LookOptions options = LookOptions()
    ..opaqueEdgeLabels = true
    ..separateEdgeLabels = true
    ..compactOutput = true;
}

void main() {
  final mermaid = createMermaid(options: MermaidOptions()..look = 'my-calm', looks: [CalmLook()]);
  print(renderSvg(source, mermaid: mermaid));
}
```

:::

A `classDef done` in a diagram wins over the look's class `done`. A look of the same name as one of STM's own replaces
it. In C# with dependency injection, every `IDiagramLook` the container holds is given to the `Mermaid` it registers.
`LookOptions` can hold a `Shadow` and a `Sheen` too.
[docs/looks-and-svg-writers.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/looks-and-svg-writers.md)
is the design.

## Compact output

`LookOptions.CompactOutput` writes a smaller SVG that draws the same picture, in either output. It writes only the
markers, filters and gradients the diagram names, coordinates to 2 decimals, each class name once and no empty groups.
The large benchmark flowchart is 21% smaller in the stylesheet output and 30% smaller in the attribute output. STM's own
looks turn it on, and the looks `stm` and `mermaid` leave it off. A look that changes nothing else draws mermaid.js's
diagrams smaller:

::: code-group

```csharp [C#]
using SplashTheMusical.Looks;

var compact = new Mermaid(new MermaidOptions { Look = "compact" }, looks: [new CompactLook()]);

sealed class CompactLook : IDiagramLook
{
	public string Name => "compact";

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { CompactOutput = true };
}
```

```ts [TypeScript]
import { LookOptions, MermaidOptions, createMermaid, type IDiagramLook } from 'splash-the-musical';

class CompactLook implements IDiagramLook {
	readonly name = 'compact';
	readonly configDefaults = null;
	readonly themes = null;
	readonly classes = [];
	readonly options = new LookOptions();

	constructor() {
		this.options.compactOutput = true;
	}
}

const options = new MermaidOptions();
options.look = 'compact';
const compact = createMermaid({ options, looks: [new CompactLook()] });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final class CompactLook implements IDiagramLook {
  @override
  String get name => 'compact';

  @override
  MermaidValue? get configDefaults => null;

  @override
  IThemeProvider? get themes => null;

  @override
  List<LookClass> get classes => const [];

  @override
  final LookOptions options = LookOptions()..compactOutput = true;
}

void main() {
  final compact = createMermaid(options: MermaidOptions()..look = 'compact', looks: [CompactLook()]);
  print(renderSvg(source, mermaid: compact));
}
```

:::

## Light and heavy handDrawn drawing

A diagram in the `handDrawn` look has two drawings. The default is light: sketchy outlines in the look's colours,
written in about the characters and the time of the classic look.

- Each outline is one stroke.
- A fill whose hatch lines cover its shape, as a node's and a group's do, is one filled shape. A fill with wider gaps,
  such as a venn diagram's, keeps its lines, each one straight segment.
- An edge is the classic look's line, so its arrowheads and markers sit square on their nodes.
- A node has its classic size, so the diagram lays out as the classic look does.
- Each number has at most 2 decimals.

The heavy drawing is mermaid.js's: each roughjs stroke as mermaid.js draws it, so it matches mermaid.js exactly. That
costs size and time. The large benchmark class diagram is 444,808 characters in it and 24,110 in the light drawing,
and takes about 40 times as long to draw. The light drawing is STM's own, so it is not held to mermaid.js. Both
outputs draw either the same.

Ask for the heavy drawing in the diagram's config, a site config or a directive with `handDrawn: heavy`:

```yaml
---
config:
  look: handDrawn
  handDrawn: heavy
---
flowchart LR
  A --> B
```

A look of your own picks one with `LookOptions.HandDrawnDetail`, `HandDrawnDetail.Light` or `HandDrawnDetail.Heavy`,
which the config's key wins over:

::: code-group

```csharp [C#]
using SplashTheMusical.Looks;

var heavy = new Mermaid(new MermaidOptions { Look = "heavy-sketch" }, looks: [new HeavySketchLook()]);

sealed class HeavySketchLook : IDiagramLook
{
	public string Name => "heavy-sketch";

	public MermaidValue? ConfigDefaults => null;

	public LookOptions Options { get; } = new() { HandDrawnDetail = HandDrawnDetail.Heavy };
}
```

```ts [TypeScript]
import { HandDrawnDetail, LookOptions, MermaidOptions, createMermaid, type IDiagramLook } from 'splash-the-musical';

class HeavySketchLook implements IDiagramLook {
	readonly name = 'heavy-sketch';
	readonly configDefaults = null;
	readonly themes = null;
	readonly classes = [];
	readonly options = new LookOptions();

	constructor() {
		this.options.handDrawnDetail = HandDrawnDetail.Heavy;
	}
}

const options = new MermaidOptions();
options.look = 'heavy-sketch';
const heavy = createMermaid({ options, looks: [new HeavySketchLook()] });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final class HeavySketchLook implements IDiagramLook {
  @override
  String get name => 'heavy-sketch';

  @override
  MermaidValue? get configDefaults => null;

  @override
  IThemeProvider? get themes => null;

  @override
  List<LookClass> get classes => const [];

  @override
  final LookOptions options = LookOptions()..handDrawnDetail = HandDrawnDetail.Heavy;
}

void main() {
  final heavy = createMermaid(options: MermaidOptions()..look = 'heavy-sketch', looks: [HeavySketchLook()]);
  print(renderSvg(source, mermaid: heavy));
}
```

:::

## Colour schemes

`ColorSchemeLook` draws every diagram type in colours derived from a background and a foreground colour, and
optionally an accent, a line and a muted colour. Label text has a contrast of at least 4.5 to 1 on its fill, and the
classes `idle`, `active`, `done` and `blocked` get colours of the scheme. Give two colours:

::: code-group

```csharp [C#]
using SplashTheMusical.Looks;

var brand = new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b"));
var branded = new Mermaid(new MermaidOptions { Look = "brand" }, looks: [brand]);
```

```ts [TypeScript]
import { ColorScheme, ColorSchemeLook, MermaidOptions, createMermaid } from 'splash-the-musical';

const brand = new ColorSchemeLook('brand', new ColorScheme('#fdfcf8', '#2b2b2b'));
const options = new MermaidOptions();
options.look = 'brand';
const branded = createMermaid({ options, looks: [brand] });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final brand = ColorSchemeLook('brand', ColorScheme('#fdfcf8', '#2b2b2b'));
  final branded = createMermaid(options: MermaidOptions()..look = 'brand', looks: [brand]);
  print(renderSvg(source, mermaid: branded));
}
```

:::

Or name one of the 15 built-in schemes, the palettes of Mermaider, which every `Mermaid` knows: `scheme-zinc-light`,
`scheme-zinc-dark`, `scheme-tokyo-night`, `scheme-tokyo-night-storm`, `scheme-tokyo-night-light`,
`scheme-catppuccin-mocha`, `scheme-catppuccin-latte`, `scheme-nord`, `scheme-nord-light`, `scheme-dracula`,
`scheme-github-light`, `scheme-github-dark`, `scheme-solarized-light`, `scheme-solarized-dark` and `scheme-one-dark`.

::: code-group

```csharp [C#]
var nord = new Mermaid(new MermaidOptions { Look = "scheme-nord" });
string dark = nord.RenderSvg(source);
string light = nord.RenderSvg(source, new RenderOptions { Look = "scheme-nord-light" });
```

```ts [TypeScript]
import { MermaidOptions, RenderOptions, createMermaid, renderSvg } from 'splash-the-musical';

const options = new MermaidOptions();
options.look = 'scheme-nord';
const nord = createMermaid({ options });
const dark = renderSvg(source, undefined, nord);
const lightOptions = new RenderOptions();
lightOptions.look = 'scheme-nord-light';
const light = renderSvg(source, lightOptions, nord);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final nord = createMermaid(options: MermaidOptions()..look = 'scheme-nord');
  final dark = renderSvg(source, mermaid: nord);
  final light = renderSvg(source, options: RenderOptions()..look = 'scheme-nord-light', mermaid: nord);
  print([dark, light]);
}
```

:::

STM draws no background, so paint the scheme's `ColorScheme.Background` behind the SVG. `ColorSchemeLook.BuiltIn`
gives the colours of each built-in scheme. A colour the scheme refuses, such as one that is not opaque, throws
`ArgumentException`, or Dart's `ArgumentError`, when the look is made. The scheme is a theme, so it works in both SVG outputs, and a site config or
a diagram that names another `theme` draws in that theme.
