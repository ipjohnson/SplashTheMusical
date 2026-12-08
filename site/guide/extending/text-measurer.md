# Text measurers

STM sizes every node, label and margin from the width of its text, as mermaid.js does in a browser. An
`ITextMeasurer` gives that width. The default, `TextMeasurer.Default`, adds up the advance widths and kerning of
Liberation Sans, the font mermaid.js's test browser draws in. Liberation Sans has the widths of Arial, so a viewer
that draws in either font draws each label in the box STM made for it.

A host that draws the SVG in another font gives STM a measurer for that font. Otherwise each label is wider or
narrower than its box.

## Measuring with your own font files

`FontFileTextMeasurer` reads a host's TrueType or OpenType files, one file per face. Name the same family in
`SvgOutput.FontFamily`, which the [attribute output](/guide/attribute-output) writes on every `text`, and in the
`fontFamily` config, which the [stylesheet output](/guide/stylesheet-output) writes in its rules:

```csharp
using SplashTheMusical;
using SplashTheMusical.Text;

var faces = new[] { "IBMPlexSans-Regular.ttf", "IBMPlexSans-Bold.ttf" }.Select(File.ReadAllBytes);
var measurer = FontFileTextMeasurer.FromBytes("IBM Plex Sans", faces);

var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
{
	["fontFamily"] = MermaidValue.FromString("IBM Plex Sans"),
});
var mermaid = new Mermaid(
	new MermaidOptions { SiteConfig = site, Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" } },
	textMeasurer: measurer);

string svg = mermaid.RenderSvg("flowchart LR\n  a[Order placed] --> b[Shipped]");
```

`FontFileTextMeasurer.FromStreams` reads streams instead, to the end, and does not close them. With dependency
injection, register the measurer as the `ITextMeasurer`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using SplashTheMusical;
using SplashTheMusical.Text;

var services = new ServiceCollection();
services.AddSingleton<ITextMeasurer>(FontFileTextMeasurer.FromBytes(
	"IBM Plex Sans",
	File.ReadAllBytes("IBMPlexSans-Regular.ttf"),
	File.ReadAllBytes("IBMPlexSans-Bold.ttf")));
services.AddSplashTheMusical();
services.ConfigureMermaid(options => options with { Output = SvgOutput.Attributes with { FontFamily = "IBM Plex Sans" } });

using var provider = services.BuildServiceProvider();
string svg = provider.GetRequiredService<IMermaid>().RenderSvg("flowchart LR\n  a --> b");
```

The measurer measures every text in its own family, whatever family the diagram's config names, because a host that
draws in one font draws every label in it. A `FontSpec` gets the face that CSS font matching picks from the faces'
weights and styles, so a bold label takes the bold file.

## A measurer of your own

A host implements `ITextMeasurer` when its widths come from somewhere else, such as a platform's text engine. `Measure`
gets one line of text, without line breaks, and the font as CSS describes it. It returns the width and the line box
above and below the baseline, in pixels. This one measures a monospaced font, whose every character is 0.6 em wide:

```csharp
using SplashTheMusical;
using SplashTheMusical.Text;

var mermaid = new Mermaid(
	new MermaidOptions { Output = SvgOutput.Attributes with { FontFamily = "JetBrains Mono" } },
	textMeasurer: new MonospaceMeasurer());
string svg = mermaid.RenderSvg("flowchart LR\n  a[Order placed by a customer] -->|paid| b[Shipped]");

sealed class MonospaceMeasurer : ITextMeasurer
{
	public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font) =>
		new(text.Length * font.Size * 0.6, font.Size * 0.8, font.Size * 0.2) { XHeight = font.Size * 0.5 };
}
```

`TextMetrics.XHeight` is the height of a lowercase x. The attribute output moves text centred with
`dominant-baseline: middle` down by half of it, and by a quarter of the font size when it is 0.

## What STM guarantees

- Every label a `Mermaid` draws is measured with the measurer it was given. STM splits a label at its line breaks and
  calls `Measure` with one line at a time.
- `FontFileTextMeasurer` adds the advances of `hmtx` with the pair kerning of the `GPOS` `kern` feature, or of the
  `kern` table when `GPOS` has none. Its ascent and descent are those Chromium reads: `OS/2`'s typo metrics when
  `USE_TYPO_METRICS` is set, and otherwise `hhea`'s. Built from the Liberation Sans files, it measures what
  `TextMeasurer.Default` measures.
- `FontFileTextMeasurer` keeps no reference to the files and is thread safe. The first call of each face builds a table
  of its printable ASCII, about 9 KB, and later calls allocate nothing.
- STM opens no file and downloads no font. The host reads the files.

## What it does not do

- `FontFileTextMeasurer` applies no ligature or other substitution, and measures a variable font at its default
  instance.
- A character the font does not map is as wide as `TextMeasurer.Default` makes it: no width for marks and format
  characters, one em for CJK and emoji, and the face's mean letter width for the rest.
- A file that is not a TrueType or OpenType font, or is truncated, throws `InvalidDataException`. Two files of the same
  weight and style throw `ArgumentException`.
- STM does not embed or name the font for the viewer beyond `font-family`. The viewer must have the font, such as
  bundled in an app under the family name.
- A measurer of your own must be thread safe and return finite, non-negative numbers.
