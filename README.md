<img src="artwork/01-poster-classic.png" alt="Splash The Musical: a mermaid holding C# above the New York skyline. An AgentDriver original." width="480" />

Parse, generate and render Mermaid diagrams in C#.

See [the artwork collection](artwork/README.md) for all six logo concepts and the selected NuGet icon.

## Labels in your own font

STM sizes every label box with the widths of Liberation Sans, the font mermaid.js's test browser draws in. A host that
draws the SVG in another font builds a measurer from that font's files, one file per face. It names the family in the
config's `fontFamily`, which the attribute output writes as `font-family` on the SVG and on each label:

```csharp
var faces = new[] { "IBMPlexSans-Regular.ttf", "IBMPlexSans-Bold.ttf" }.Select(File.ReadAllBytes);
var measurer = FontFileTextMeasurer.FromBytes("IBM Plex Sans", faces);
var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes, SiteConfig = MermaidValue.FromEntries(new() { ["fontFamily"] = MermaidValue.FromString("IBM Plex Sans") }) }, textMeasurer: measurer);
```

`FontFileTextMeasurer.FromStreams` reads streams instead. STM opens no file and downloads nothing. A file that is not a
TrueType or OpenType font, or is truncated or corrupted, throws `InvalidDataException`. A variable font is measured at
its default instance.
