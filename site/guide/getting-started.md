# Getting started

STM renders a Mermaid source to SVG through `IMermaid`. `Mermaid.Default` is a ready instance.

## Install

```bash
dotnet add package SplashTheMusical --prerelease
```

## Render

```cs
using SplashTheMusical;

string svg = Mermaid.Default.RenderSvg("""
	flowchart TD
	  A[Order placed] --> B{In stock?}
	  B -->|yes| C[Ship]
	  B -->|no| D[Back-order]
	""");
```

`RenderOptions` changes one call, such as the look it draws in:

```cs
string calm = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "calm" });
```

## Render through dependency injection

`AddSplashTheMusical` registers `IMermaid` in a service collection:

```cs
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;

services.AddSplashTheMusical();
```

A class then takes `IMermaid` in its constructor and calls `RenderSvg` on it.

## Next

[Looks](/guide/looks) draws diagrams in STM's own looks and colour schemes.
[SVG for viewers without CSS](/guide/attribute-output) writes SVG that flutter_svg and other viewers without CSS draw.

## How close STM is to mermaid.js

The [parity report](/parity) gives the pass rate of each diagram type at each level. The [comparison](/compare/) shows
mermaid.js's drawing and STM's of every corpus case side by side.
