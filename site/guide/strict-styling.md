# Strict styling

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

## Drop and report

```csharp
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

`StrictStylingMode.Strip`, the default, draws the diagram without those items and adds a warning per item to
`RenderOptions.Diagnostics`. The classes `idle`, `active`, `done` and `blocked` are the ones every one of
[STM's looks](/guide/looks) colours.

## Refuse

`StrictStylingMode.Refuse` throws a `MermaidParseException` that names the first item instead, such as
`error: Strict styling refuses classDef hot.`:

```csharp
var strict = new Mermaid(new MermaidOptions
{
	StrictStyling = new StrictStyling { Mode = StrictStylingMode.Refuse },
});
```

A `click` keeps its `clickable` class. Strict styling is about uniform output, not safety: the SVG is written through
the same allowlist either way, as [Limits for untrusted input](/guide/untrusted-input) says.

## Strict styling and locked keys

`MermaidOptions.LockedKeys` is mermaid.js's `secure` list. A diagram cannot set a locked key, at any depth, and the
render says nothing about it. Strict styling drops its five config keys the same way, as if they were locked, but
reports or refuses each one, and it leaves the site config's `secure` list as it is. A host can use both: `LockedKeys`
for keys such as `securityLevel` or `maxTextSize`, and strict styling for the author's styling.

`LockedKeys` replaces mermaid's own list, `secure`, `securityLevel`, `startOnLoad`, `maxTextSize`,
`suppressErrorRendering` and `maxEdges`, so a host that adds a key lists those too:

```csharp
var host = new Mermaid(new MermaidOptions
{
	Look = "calm",
	LockedKeys = ["secure", "securityLevel", "startOnLoad", "maxTextSize", "suppressErrorRendering", "maxEdges", "layout"],
	StrictStyling = new StrictStyling { AllowedClasses = ["idle", "active", "done", "blocked"] },
});
```
