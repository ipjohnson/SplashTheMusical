# Looks and colour schemes

A look decides how STM draws every diagram: config defaults such as the theme, the font and the spacing, themes of its
own, styles for class names a diagram uses without a `classDef`, and drawing options. An `IDiagramLook` is one look.
With none named, STM draws in `StmDefaultLook`, named `stm`. `MermaidJsLook`, named `mermaid`, draws what mermaid.js
draws.

Every `Mermaid` knows STM's ten looks, such as `calm`, and its 15 colour schemes, such as `scheme-nord`. A host gives
`Mermaid` looks of its own, and names one in `MermaidOptions.Look` or `RenderOptions.Look`, or passes the object in
`DiagramLook`. [Looks](/guide/looks) shows STM's looks and `LookDesign`, which makes a look like them from a palette
and a shape. This page is for a look a host writes itself and for colour schemes.

## A colour scheme

`ColorSchemeLook` derives every colour of every diagram type from a `ColorScheme`: a background and a foreground, and
optionally an accent, a line and a muted colour. Label text keeps a contrast of at least 4.5 to 1 on its fill, and the
classes `idle`, `active`, `done` and `blocked` get colours of the scheme:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Looks;

var brand = new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b") { Accent = "#c2410c" });
var mermaid = new Mermaid(new MermaidOptions { Look = "brand" }, looks: [brand]);
string svg = mermaid.RenderSvg("flowchart LR\n  a[Order] --> b[Ship]\n  class b active");

// The built-in schemes need no registration.
string nord = mermaid.RenderSvg("flowchart LR\n  a --> b", new RenderOptions { Look = "scheme-nord" });
```

```ts [TypeScript]
import { ColorScheme, ColorSchemeLook, MermaidOptions, RenderOptions, createMermaid, renderSvg } from 'splash-the-musical';

const scheme = new ColorScheme('#fdfcf8', '#2b2b2b');
scheme.accent = '#c2410c';
const options = new MermaidOptions();
options.look = 'brand';
const mermaid = createMermaid({ options, looks: [new ColorSchemeLook('brand', scheme)] });
const svg = renderSvg('flowchart LR\n  a[Order] --> b[Ship]\n  class b active', undefined, mermaid);

// The built-in schemes need no registration.
const nordOptions = new RenderOptions();
nordOptions.look = 'scheme-nord';
const nord = renderSvg('flowchart LR\n  a --> b', nordOptions, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final brand = ColorSchemeLook('brand', ColorScheme('#fdfcf8', '#2b2b2b')..accent = '#c2410c');
  final mermaid = createMermaid(options: MermaidOptions()..look = 'brand', looks: [brand]);
  print(renderSvg('flowchart LR\n  a[Order] --> b[Ship]\n  class b active', mermaid: mermaid));

  // The built-in schemes need no registration.
  print(renderSvg('flowchart LR\n  a --> b', options: RenderOptions()..look = 'scheme-nord', mermaid: mermaid));
}
```

:::

The 15 built-in schemes are the palettes of Mermaider: `scheme-zinc-light`, `scheme-zinc-dark`, `scheme-tokyo-night`,
`scheme-tokyo-night-storm`, `scheme-tokyo-night-light`, `scheme-catppuccin-mocha`, `scheme-catppuccin-latte`,
`scheme-nord`, `scheme-nord-light`, `scheme-dracula`, `scheme-github-light`, `scheme-github-dark`,
`scheme-solarized-light`, `scheme-solarized-dark` and `scheme-one-dark`. `ColorSchemeLook.BuiltIn` gives each with its
colours.

STM draws no background, so paint `ColorScheme.Background` behind the SVG. The scheme is a theme named as the look, so
it works in both outputs, and a site config or a diagram that names another `theme` draws in that theme.

## A look of your own

A host implements `IDiagramLook` for what a colour scheme does not reach: spacing, fonts, corners, class styles and
the options below. In C#, only `Name` and `ConfigDefaults` must be written, because `Themes`, `Classes` and `Options`
have defaults. TypeScript and Dart interfaces have no defaults, so a look there writes all five, with `null` themes,
an empty list of classes or `LookOptions.default_` where it sets none:

::: code-group

```csharp [C#]
using SplashTheMusical;
using SplashTheMusical.Looks;

var mermaid = new Mermaid(new MermaidOptions { Look = "roomy" }, looks: [new RoomyLook()]);
string svg = mermaid.RenderSvg("flowchart LR\n  a[Order] -->|paid| b[Ship]\n  class b done");

sealed class RoomyLook : IDiagramLook
{
	public string Name => "roomy";

	// Under the site config, the front matter and the directives, which override it unless LockedKeys locks a key.
	public MermaidValue? ConfigDefaults { get; } = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["theme"] = MermaidValue.FromString("neutral"),
		["fontFamily"] = MermaidValue.FromString("Liberation Sans, Arial, sans-serif"),
		["flowchart"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
		{
			["nodeSpacing"] = MermaidValue.FromNumber(80),
			["rankSpacing"] = MermaidValue.FromNumber(90),
		}),
	});

	public IReadOnlyList<LookClass> Classes { get; } = [new LookClass("done", ["fill:#dcfce7", "stroke:#166534"])];

	public LookOptions Options { get; } = new()
	{
		OpaqueEdgeLabels = true,
		SeparateEdgeLabels = true,
		CompactOutput = true,
		CornerRadius = 8,
		Shadow = new LookShadow(0, 2, 6, "#334155", 0.2),
	};
}
```

```ts [TypeScript]
import {
  LookClass,
  LookOptions,
  LookShadow,
  MermaidOptions,
  createMermaid,
  mermaidValue,
  renderSvg,
  type IDiagramLook,
} from 'splash-the-musical';

class RoomyLook implements IDiagramLook {
  readonly name = 'roomy';

  // Under the site config, the front matter and the directives, which override it unless lockedKeys locks a key.
  readonly configDefaults = mermaidValue({
    theme: 'neutral',
    fontFamily: 'Liberation Sans, Arial, sans-serif',
    flowchart: { nodeSpacing: 80, rankSpacing: 90 },
  });

  readonly themes = null;

  readonly classes = [new LookClass('done', ['fill:#dcfce7', 'stroke:#166534'])];

  readonly options = Object.assign(new LookOptions(), {
    opaqueEdgeLabels: true,
    separateEdgeLabels: true,
    compactOutput: true,
    cornerRadius: 8,
    shadow: new LookShadow(0, 2, 6, '#334155', 0.2),
  });
}

const options = new MermaidOptions();
options.look = 'roomy';
const mermaid = createMermaid({ options, looks: [new RoomyLook()] });
const svg = renderSvg('flowchart LR\n  a[Order] -->|paid| b[Ship]\n  class b done', undefined, mermaid);
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(options: MermaidOptions()..look = 'roomy', looks: [RoomyLook()]);
  print(renderSvg('flowchart LR\n  a[Order] -->|paid| b[Ship]\n  class b done', mermaid: mermaid));
}

class RoomyLook implements IDiagramLook {
  @override
  String get name => 'roomy';

  // Under the site config, the front matter and the directives, which override it unless lockedKeys locks a key.
  @override
  final MermaidValue? configDefaults = mermaidValue({
    'theme': 'neutral',
    'fontFamily': 'Liberation Sans, Arial, sans-serif',
    'flowchart': {'nodeSpacing': 80, 'rankSpacing': 90},
  });

  @override
  IThemeProvider? get themes => null;

  @override
  final List<LookClass> classes = [LookClass('done', ['fill:#dcfce7', 'stroke:#166534'])];

  @override
  final LookOptions options = LookOptions()
    ..opaqueEdgeLabels = true
    ..separateEdgeLabels = true
    ..compactOutput = true
    ..cornerRadius = 8
    ..shadow = LookShadow(0, 2, 6, '#334155', 0.2);
}
```

:::

In .NET, a host with dependency injection registers each look as an `IDiagramLook`, and the `Mermaid` that
`AddSplashTheMusical` registers knows every one, as [Hosting in .NET](/guide/hosting/dotnet#extensions) shows.

## What a look sets

| Member | What it sets |
|---|---|
| `ConfigDefaults` | Config between mermaid.js's defaults and the site config, as a mapping with keys such as `theme`, `themeVariables`, `fontFamily` and `flowchart.rankSpacing`. Its `secure` key is ignored |
| `Themes` | Themes a `theme` of the config can name. A theme of the look wins over the `Mermaid`'s [theme provider](./theme-provider) of the same name |
| `Classes` | Styles for a class a diagram puts on an element, such as `done`. A `classDef` of the same name in the diagram wins |
| `Options.OpaqueEdgeLabels` | An opaque box behind every edge label, so no line crosses its text |
| `Options.SeparateEdgeLabels` | An edge label the layout puts on another label or a node moves to the nearest free place by its edge |
| `Options.CompactOutput` | A smaller SVG of the same picture, as [Compact output](/guide/compact-output) describes |
| `Options.CornerRadius` | Rounded corners on the outlines mermaid.js draws square |
| `Options.LayeredSpacing` | A factor on the spacing of the `elk` engine |
| `Options.Shadow`, `Options.Sheen` | A soft shadow under each node and a gradient over its fill, drawn without a `filter` |
| `Options.HandDrawnDetail` | `Light`, the default, draws the `handDrawn` look with single sketchy strokes, flat fills and the classic look's edges and sizes, in about the classic look's characters. `Heavy` draws it as mermaid.js does. [Light and heavy handDrawn drawing](/guide/looks#light-and-heavy-handdrawn-drawing) describes both. The config's `handDrawn` wins over it |

## What STM guarantees

- A look of the same name as one of STM's own replaces it.
- `RenderOptions.DiagramLook` and `MermaidOptions.DiagramLook` take a look object where `Look` takes a name. Setting both
  on one options record throws `ArgumentException`.
- A `Mermaid` resolves a look it was passed on its first render and keeps it for the next, so a render in a passed look
  costs what a render in a named look does. It keeps the 64 looks used last.
- In C#, a member a later version of `IDiagramLook` adds has a default, so a host's look compiles unchanged.
- No look draws a `filter`, so the [attribute output](/guide/attribute-output) of every look draws in flutter_svg as
  the stylesheet output draws in a browser, shadows and sheens included.
- `ColorSchemeLook` keeps the contrast of label text on a node, cluster, note or class fill at 4.5 to 1 or more.

## What it does not do

- A look does not change the outline of a shape, the route of an edge or the shape of an arrowhead beyond what the
  config, the theme and the options control.
- The shadow and the sheen reach the nodes of flowchart, state, class, ER, requirement and block diagrams and a sequence
  diagram's participant boxes and notes. No edge, group, C4 element or other type's shape gets them.
- STM checks the contrast of its own looks and of `ColorSchemeLook`, not the colours a look of your own sets.
- A colour of a `ColorScheme`, `LookShadow` or `LookSheen` that STM cannot read or that is not opaque throws
  `ArgumentException` when the look is made.
