# Getting started

STM renders a Mermaid source to SVG through `IMermaid`. `Mermaid.Default` is a ready instance.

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

`RenderOptions` changes one call, such as the look it draws in:

```csharp
string calm = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = "calm" });
```

## Render through dependency injection

`AddSplashTheMusical` registers `IMermaid` in a service collection:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;

services.AddSplashTheMusical();
```

A class then takes `IMermaid` in its constructor and calls `RenderSvg` on it.

## Next

- [Parsing and diagnostics](/guide/parsing) reads a source into its document and reports why one does not parse.
- [Generating and writing documents](/guide/generating) builds or changes a document in C# and writes it as Mermaid.
- [The `stm` command](/guide/cli) renders, checks and formats `.mmd` files from a shell.
- [Limits for untrusted input](/guide/untrusted-input) sets the deadline and size limits and cancels a render.
- [Layout engines](/guide/layout-engines) picks `elk` or `dagre`, adds a host's own engine and the `sugiyama` package.
- [Strict styling](/guide/strict-styling) draws diagrams in the host's look whatever styling their authors wrote.
- [Performance](/guide/performance) shares the style cache and sizes the buffer pool.
- [Looks](/guide/looks) draws diagrams in STM's own looks and colour schemes.
- [SVG for viewers without CSS](/guide/attribute-output) writes SVG that flutter_svg and other viewers without CSS draw.
- [Labels in your own font](/guide/fonts) sizes labels for the font the SVG is drawn in.
- [Animated diagrams](/guide/animation) plays a diagram's steps.

## How close STM is to mermaid.js

The [parity report](/parity) gives the pass rate of each diagram type at each level. The [comparison](/compare/) shows
mermaid.js's drawing and STM's of every corpus case side by side.
