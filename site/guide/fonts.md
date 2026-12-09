# Labels in your own font

STM sizes every label box with the widths of Liberation Sans, the font mermaid.js's test browser draws in. A viewer that
draws the SVG in another font draws labels wider or narrower than their boxes. A host that draws in another font gives
STM a measurer for it, so the boxes fit that font.

## Measure with your font's files

`FontFileTextMeasurer` reads one font file per face, such as a regular and a bold one. Name the same family in
`SvgOutput.FontFamily`, which the [attribute output](/guide/attribute-output) writes as `font-family` on each `text`:

```csharp
using SplashTheMusical;
using SplashTheMusical.Text;

var faces = new[] { "IBMPlexSans-Regular.ttf", "IBMPlexSans-Bold.ttf" }.Select(File.ReadAllBytes);
var measurer = FontFileTextMeasurer.FromBytes("IBM Plex Sans", faces);
var mermaid = new Mermaid(
	new MermaidOptions { Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" } },
	textMeasurer: measurer);
```

`FontFileTextMeasurer.FromStreams` reads streams instead, such as a font embedded in an assembly:

```csharp continues
using var regular = typeof(Program).Assembly.GetManifestResourceStream("MyApp.Fonts.IBMPlexSans-Regular.ttf")!;
var embedded = FontFileTextMeasurer.FromStreams("IBM Plex Sans", regular);
```

The measurer measures every label in its own family, whatever family a diagram or a theme names, because a host that
draws in one font draws every label in it. STM opens no file and downloads nothing: the host reads the bytes. A file that is not a TrueType or OpenType font, or
is truncated or corrupted, throws `InvalidDataException`. A variable font is measured at its default instance.

The measurer reads `hmtx`, `cmap`, the `GPOS` `kern` feature or the `kern` table, and the line box of `hhea` or `OS/2`,
so TrueType and CFF fonts both work. Built from the Liberation Sans files, it measures what STM's default measurer
measures.

With dependency injection, register the measurer as the `ITextMeasurer` before or after `AddSplashTheMusical`:

```csharp continues
services.AddSingleton<ITextMeasurer>(measurer);
services.AddSplashTheMusical();
services.ConfigureMermaid(options => options with
{
	Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" },
});
```

## In the stylesheet output

The stylesheet output names the font of the diagram's config, `fontFamily`, in its stylesheet. Set it in the site
config so a browser draws every diagram in the font the measurer measured:

```csharp continues
var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["fontFamily"] = MermaidValue.FromString("IBM Plex Sans"),
});
var styled = new Mermaid(new MermaidOptions { SiteConfig = site }, textMeasurer: measurer);
```

A diagram can set its own `fontFamily` in its front matter. [Strict styling](/guide/strict-styling) drops it.

## Keep Liberation Sans

To keep STM's sizes, draw the SVG in Liberation Sans. The four faces in
[tools/oracle/fonts](https://github.com/ipjohnson/SplashTheMusical/tree/main/tools/oracle/fonts) are under the SIL
Open Font License 1.1, which lets an app bundle them with the license text. The
[attribute output](/guide/attribute-output#the-font) page says how.

## Your own measurer

`ITextMeasurer` has one method, `Measure`, which gives the `TextMetrics` of a run of text in a `FontSpec`: its family,
size, weight and style. A host that measures text another way, such as with its UI toolkit, implements it and passes it
as `textMeasurer`. It must give the same result for the same text and font every time, and be safe on any thread.
