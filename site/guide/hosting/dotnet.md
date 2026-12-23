# Hosting in .NET

This page is C# only. It covers what .NET has and TypeScript and Dart do not: dependency injection, PNGs drawn with
`SplashTheMusical.Raster`, and the native AOT `stm` command.

STM ships as these NuGet packages. Each is AOT compatible:

| Package | What it holds |
|---|---|
| `SplashTheMusical` | The core: the parsers, the writers, the renderers and `AddSplashTheMusical` |
| `SplashTheMusical.Layout.Sugiyama` | The layout `sugiyama`, as [Layout engines](/guide/extending/layout-engine#the-layout-sugiyama) describes |
| `SplashTheMusical.IconPacks` | `BundledIcons`: Material Symbols, SVG Logos and Font Awesome, cut down from their sets |
| `SplashTheMusical.Raster` | `RasterImage.Png`, which draws the attribute output as a PNG with SkiaSharp |

```bash
dotnet add package SplashTheMusical --prerelease
```

## Dependency injection

`AddSplashTheMusical` registers `IMermaid` as a singleton in a service collection. A class then takes `IMermaid` in its
constructor and calls `RenderSvg` on it:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;

var services = new ServiceCollection();
services.AddSplashTheMusical();
services.ConfigureMermaid(options => options with { Look = "calm" });

using var provider = services.BuildServiceProvider();
string svg = provider.GetRequiredService<IMermaid>().RenderSvg("flowchart LR\n  a --> b");
```

`ConfigureMermaid` adds a step to the `MermaidOptions` the container gives `Mermaid`. The steps run in the order they
were added, from `MermaidOptions.Default`. A `MermaidOptions` the host registers itself replaces them.

### Extensions

The `Mermaid` that `AddSplashTheMusical` makes takes `ITextMeasurer`, `IIconProvider`, `IThemeProvider` and
`IMermaidStyleCache` from the container, and every `ILayoutEngine` and every `IDiagramLook`. Each of its registrations
is a `TryAdd`, so a host's own registration wins whether it comes before or after the call.
[Extending STM](/guide/extending/) describes each extension point:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Icons;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Layout.Sugiyama;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

var services = new ServiceCollection();
services.AddSingleton<ITextMeasurer>(FontFileTextMeasurer.FromBytes(
	"IBM Plex Sans",
	File.ReadAllBytes("IBMPlexSans-Regular.ttf"),
	File.ReadAllBytes("IBMPlexSans-Bold.ttf")));
services.AddSingleton<IIconProvider>(IconRegistry.Default.With(IconPack.FromIconifyJson(File.ReadAllText("brand.json"))));
services.AddSingleton<IThemeProvider>(MermaidThemes.Default);
services.AddSingleton<IMermaidStyleCache>(new MermaidStyleCache(capacity: 16));
services.AddSingleton<IDiagramLook>(new ColorSchemeLook("brand", new ColorScheme("#fdfcf8", "#2b2b2b")));
services.AddSingleton<IDiagramLook>(new ColorSchemeLook("brand-dark", new ColorScheme("#1c1917", "#f5f5f4")));
services.AddSplashTheMusical();
services.AddSugiyamaLayout();
services.AddBundledIcons();
services.ConfigureMermaid(options => options with
{
	Look = "brand",
	Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" },
});

using var provider = services.BuildServiceProvider();
var mermaid = provider.GetRequiredService<IMermaid>();
string light = mermaid.RenderSvg("flowchart LR\n  a --> b");
string dark = mermaid.RenderSvg("flowchart LR\n  a --> b", new RenderOptions { Look = "brand-dark" });
```

A layout engine of the host's own is one more `ILayoutEngine`, such as
`services.AddSingleton<ILayoutEngine>(new LineLayoutEngine())`, before or after `AddSplashTheMusical`.
`AddSugiyamaLayout` registers its engine with `TryAddEnumerable`, so calling it twice adds one engine.
`AddBundledIcons` of `SplashTheMusical.IconPacks` puts the bundle's packs over the `IIconProvider` registered before
it, or over `IconRegistry.Default` when there is none, so it comes after a host's own provider.

[`samples/SplashTheMusical.Sample`](https://github.com/ipjohnson/SplashTheMusical/tree/main/samples/SplashTheMusical.Sample)
is a host that registers STM this way, with its own style cache, the layout `sugiyama` and the bundled icons. CI
publishes it with native AOT and runs it.

## PNGs with SplashTheMusical.Raster

`RasterImage.Png` of the package `SplashTheMusical.Raster` draws an SVG of the
[attribute output](/guide/attribute-output) as the bytes of a PNG. It draws in-process with SkiaSharp and needs no
browser. The package ships no font, so the host gives the files of the font STM measured the labels in, Liberation
Sans unless the host gave another `ITextMeasurer`:

```bash
dotnet add package SplashTheMusical.Raster --prerelease
```

```csharp
using SplashTheMusical;
using SplashTheMusical.Raster;

string svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
byte[] png = RasterImage.Png(svg, new RasterOptions
{
	Scale = 2,
	Background = "transparent",
	Fonts = [File.ReadAllBytes("LiberationSans-Regular.ttf"), File.ReadAllBytes("LiberationSans-Bold.ttf")],
});
File.WriteAllBytes("diagram.png", png);
```

`Scale` is the pixels per unit of the viewBox, 2 by default. `Background` is any colour CSS reads, white by default.
Without `Fonts`, a text is drawn in the system's font of its `font-family`, which may be wider or narrower than the box
STM sized for it. `RasterImage.Png` throws `ArgumentException` for an SVG that is not well-formed or has no size, and
for a PNG over `RasterImage.MaxPixels`, 64 megapixels.
[The raster design](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/raster.md) says what it draws and
what it does not.

The npm `stm` writes PNGs too, with resvg rather than SkiaSharp, as [the `stm` command](/guide/cli#a-png) says.
TypeScript and Dart have no counterpart of the package.

## The native AOT stm

The `stm` command of `src/SplashTheMusical.Cli` is published with native AOT, so it starts at once and needs no .NET
runtime. It writes PNGs with `SplashTheMusical.Raster` and carries Liberation Sans for them.
[The `stm` command](/guide/cli) describes it, and the npm `stm`, which runs the same commands in node.

Every project of STM sets `IsAotCompatible`, and its trim and AOT warnings are errors. STM uses no reflection and no
runtime code generation, so a host published with native AOT stays AOT compatible when its own extensions are.
