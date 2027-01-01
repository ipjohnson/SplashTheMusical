# Strict styling

A host that draws diagrams other people write can draw them all in its own look, whatever styling their authors wrote.
With `StrictStyling` set on `MermaidOptions` or `RenderOptions`, a render drops:

- `classDef`, `style` and `linkStyle` statements, a quadrant point's own styles, and C4's `UpdateElementStyle` and
  `UpdateRelStyle`.
- Each class a `:::`, `class` or `cssClass` gives an element, unless it is in `AllowedClasses`.
- The config keys `theme`, `themeVariables`, `themeCSS`, `look` and `fontFamily` of the front matter and the
  directives, at every depth.
- The annotation `%% @look`, which names a [look](/guide/looks). `MermaidOptions.LockLook` stops it alone.

The site config, the host's look and its classes still apply. A class on the allowlist keeps its place on the element and
takes the look's styles, because the diagram's `classDef` of the same name is dropped. A `linkStyle … interpolate` is
dropped with the rest of the `linkStyle`, and a flowchart edge keeps the curve of its own `@{ curve }`.

## Drop and report

::: code-group

```csharp [C#]
using SplashTheMusical;

var mermaid = new Mermaid(new MermaidOptions { Look = "calm" });

var diagnostics = new List<MermaidDiagnostic>();
string svg = mermaid.RenderSvg(source, new RenderOptions
{
	StrictStyling = new StrictStyling { AllowedClasses = ["idle", "active", "done", "blocked"] },
	Diagnostics = diagnostics,
});

foreach (var dropped in diagnostics)
{
	// Such as "warning: Strict styling dropped classDef hot." or "warning: Strict styling dropped class hot on A."
	Console.WriteLine(dropped);
}
```

```ts [TypeScript]
import { MermaidDiagnostic, MermaidOptions, RenderOptions, StrictStyling, createMermaid, renderSvg } from 'splash-the-musical';

const mermaidOptions = new MermaidOptions();
mermaidOptions.look = 'calm';
const mermaid = createMermaid({ options: mermaidOptions });

const strictStyling = new StrictStyling();
strictStyling.allowedClasses = ['idle', 'active', 'done', 'blocked'];
const diagnostics: MermaidDiagnostic[] = [];
const options = new RenderOptions();
options.strictStyling = strictStyling;
options.diagnostics = diagnostics;
const svg = renderSvg(source, options, mermaid);

for (const dropped of diagnostics) {
	// Such as "warning: Strict styling dropped classDef hot." or "warning: Strict styling dropped class hot on A."
	console.log(dropped.toString());
}
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

void main() {
  final mermaid = createMermaid(options: MermaidOptions()..look = 'calm');

  final diagnostics = <MermaidDiagnostic>[];
  final svg = renderSvg(
    source,
    options: RenderOptions()
      ..strictStyling = (StrictStyling()..allowedClasses = ['idle', 'active', 'done', 'blocked'])
      ..diagnostics = diagnostics,
    mermaid: mermaid,
  );

  for (final dropped in diagnostics) {
    // Such as "warning: Strict styling dropped classDef hot." or "warning: Strict styling dropped class hot on A."
    print(dropped);
  }
  print(svg.length);
}
```

:::

`StrictStylingMode.Strip`, the default, draws the diagram without those items and adds a warning per item to
`RenderOptions.Diagnostics`. The classes `idle`, `active`, `done` and `blocked` are the ones every one of
[STM's looks](/guide/looks) colours.

## Refuse

`StrictStylingMode.Refuse` throws a `MermaidParseException` that names the first item instead, such as
`error: Strict styling refuses classDef hot.`:

::: code-group

```csharp [C#]
var strict = new Mermaid(new MermaidOptions
{
	StrictStyling = new StrictStyling { Mode = StrictStylingMode.Refuse },
});
```

```ts [TypeScript]
import { MermaidOptions, StrictStyling, StrictStylingMode, createMermaid } from 'splash-the-musical';

const refuse = new StrictStyling();
refuse.mode = StrictStylingMode.Refuse;
const options = new MermaidOptions();
options.strictStyling = refuse;
const strict = createMermaid({ options });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final strict = createMermaid(
  options: MermaidOptions()..strictStyling = (StrictStyling()..mode = StrictStylingMode.Refuse),
);
```

:::

A `click` keeps its `clickable` class. Strict styling is about uniform output, not safety: the SVG is written through
the same allowlist either way, as [Limits for untrusted input](/guide/untrusted-input) says.

## Strict styling and locked keys

`MermaidOptions.LockedKeys` is mermaid.js's `secure` list. A diagram cannot set a locked key, at any depth, and the
render says nothing about it. Strict styling drops its five config keys the same way, as if they were locked, but
reports or refuses each one, and it leaves the site config's `secure` list as it is. A host can use both: `LockedKeys`
for keys such as `securityLevel` or `maxTextSize`, and strict styling for the author's styling.

`LockedKeys` replaces mermaid's own list, `secure`, `securityLevel`, `startOnLoad`, `maxTextSize`,
`suppressErrorRendering` and `maxEdges`, so a host that adds a key lists those too:

::: code-group

```csharp [C#]
var host = new Mermaid(new MermaidOptions
{
	Look = "calm",
	LockedKeys = ["secure", "securityLevel", "startOnLoad", "maxTextSize", "suppressErrorRendering", "maxEdges", "layout"],
	StrictStyling = new StrictStyling { AllowedClasses = ["idle", "active", "done", "blocked"] },
});
```

```ts [TypeScript]
import { MermaidOptions, StrictStyling, createMermaid } from 'splash-the-musical';

const strictStyling = new StrictStyling();
strictStyling.allowedClasses = ['idle', 'active', 'done', 'blocked'];
const options = new MermaidOptions();
options.look = 'calm';
options.lockedKeys = ['secure', 'securityLevel', 'startOnLoad', 'maxTextSize', 'suppressErrorRendering', 'maxEdges', 'layout'];
options.strictStyling = strictStyling;
const host = createMermaid({ options });
```

```dart [Dart]
import 'package:splash_the_musical/splash_the_musical.dart';

final host = createMermaid(
  options: MermaidOptions()
    ..look = 'calm'
    ..lockedKeys = ['secure', 'securityLevel', 'startOnLoad', 'maxTextSize', 'suppressErrorRendering', 'maxEdges', 'layout']
    ..strictStyling = (StrictStyling()..allowedClasses = ['idle', 'active', 'done', 'blocked']),
);
```

:::
