![Splash The Musical: a mermaid holding C# above the New York skyline. An AgentDriver original.](https://raw.githubusercontent.com/ipjohnson/SplashTheMusical/main/artwork/01-poster-classic-480.png)

[![Main](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml/badge.svg)](https://github.com/ipjohnson/SplashTheMusical/actions/workflows/main.yml)
[![NuGet](https://img.shields.io/nuget/vpre/SplashTheMusical)](https://www.nuget.org/packages/SplashTheMusical)

**Mermaid diagrams in .NET, drawn the way mermaid.js draws them, with no browser, no Node and no JavaScript.**

SplashTheMusical (STM) parses Mermaid text into a typed model, writes the model back as Mermaid text, and renders it to
SVG. It runs anywhere .NET 10 runs, including native AOT and WebAssembly.

- **Checked against mermaid.js, not against itself.** Every change is tested on a corpus of cases whose expected results
  come from the pinned mermaid.js running in Chromium.
- **Native AOT from the start.** No reflection, no regex and no runtime code generation. CI publishes the `stm` command
  and a sample host with native AOT on Linux, macOS and Windows, and fails when their results differ from the JIT run.
- **One dependency.** The core package references only `Microsoft.Extensions.DependencyInjection.Abstractions`.
- **Safe for input you did not write.** Every call has a deadline and size limits. The SVG is written through an
  allowlist of elements, attributes and CSS values. STM never fetches an image or a font.
- **Text in, text out.** Parse a diagram, change the model in C#, and write it back as Mermaid that mermaid.js reads
  the same way.

[Try it in your browser](https://ipjohnson.github.io/SplashTheMusical/playground), where STM and mermaid.js draw the
same source side by side.

## Install

```bash
dotnet add package SplashTheMusical --prerelease
```

## Packages

| Package | What it holds | Licence |
|---|---|---|
| `SplashTheMusical` | The core: parsers, writers, config, themes and renderers. It references `SplashTheMusical.Layout`, so a host gets it by installing the core. | MIT |
| `SplashTheMusical.Layout` | The graph layout engines, such as the dagre port and STM's own engine DeathRattleDazzle, the layout `dread`, which [docs/death-rattle-dazzle-layout.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/death-rattle-dazzle-layout.md) describes, and `IElkLayoutEngine`, through which STM lays out `elk`. | MIT |
| `SplashTheMusical.Layout.Sugiyama` | The layout `sugiyama`, which a host registers itself. | MIT |
| `SplashTheMusical.Raster` | `RasterImage.Png`, which draws a render of the attribute output as a PNG with SkiaSharp, with no browser. [docs/raster.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/raster.md) describes it. | MIT |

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

## Write a PNG

The package `SplashTheMusical.Raster` draws a render of the attribute output as a PNG, with no browser.
[docs/raster.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/raster.md) describes it. The `stm` command writes one when `-o` ends in `.png`, with the text in
the Liberation Sans it carries:

```bash
dotnet publish src/SplashTheMusical.Cli
.artifacts/publish/SplashTheMusical.Cli/release/stm render plans.mockup -o plans.png --scale 2
```

## Render an animated diagram

A flowchart or sequence diagram with an `animation:` block in its front matter animates. `RenderSvg` plays it with CSS
in a browser. For a player without CSS, one call to `Render` gives the SVG and, when the diagram animates, its layers
and the manifest of its steps:

```csharp
RenderedSvg rendered = Mermaid.Default.Render(source, new RenderOptions { Output = SvgOutput.Attributes });
if (rendered.IsAnimated)
{
	string manifest = rendered.Animation.Manifest;
	IReadOnlyList<AnimatedLayer> layers = rendered.Animation.Layers;
}
```

## Documentation

The [documentation site](https://ipjohnson.github.io/SplashTheMusical/) has the guide:

- [Getting started](https://ipjohnson.github.io/SplashTheMusical/guide/getting-started)
- [Parsing and diagnostics](https://ipjohnson.github.io/SplashTheMusical/guide/parsing)
- [Generating and writing documents](https://ipjohnson.github.io/SplashTheMusical/guide/generating)
- [The `stm` command](https://ipjohnson.github.io/SplashTheMusical/guide/cli)
- [Limits for untrusted input](https://ipjohnson.github.io/SplashTheMusical/guide/untrusted-input)
- [Layout engines](https://ipjohnson.github.io/SplashTheMusical/guide/layout-engines), with `elk`, `dread`, `dagre`, a
  host's own engine and the `sugiyama` package
- [Strict styling](https://ipjohnson.github.io/SplashTheMusical/guide/strict-styling)
- [Performance](https://ipjohnson.github.io/SplashTheMusical/guide/performance): the style cache and `MermaidBufferPool`
- [Looks](https://ipjohnson.github.io/SplashTheMusical/guide/looks) and colour schemes
- [SVG for viewers without CSS](https://ipjohnson.github.io/SplashTheMusical/guide/attribute-output), such as flutter_svg
- [Labels in your own font](https://ipjohnson.github.io/SplashTheMusical/guide/fonts)
- [Animated diagrams](https://ipjohnson.github.io/SplashTheMusical/guide/animation)

## How close it is to mermaid.js

Each corpus case is compared at five levels: L0 accepts and refuses the same sources, L1 parses the same model, L2
draws the same elements, L3 places them in the same boxes within tolerance, and L4 compares the rasters of the two
SVGs. The [parity report](https://ipjohnson.github.io/SplashTheMusical/parity) gives each diagram type's rates, and the
[comparison](https://ipjohnson.github.io/SplashTheMusical/compare/) shows mermaid.js's drawing and STM's of every case
side by side. Both are rebuilt from the corpus on every push to main.

## More

- [The parity plan](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/mermaid-parity-plan.md), STM's design
- [Adding a diagram type](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/adding-a-diagram-type.md)
- [Moving to another mermaid version](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/upstream-updates.md)
- [The artwork collection](https://github.com/ipjohnson/SplashTheMusical/blob/main/artwork/README.md), with all six logo concepts and the selected NuGet icon

STM is MIT licensed. Code derived from other projects is listed in
[THIRD-PARTY-NOTICES.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/THIRD-PARTY-NOTICES.md).
