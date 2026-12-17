# SplashTheMusical.Raster

Draws a [SplashTheMusical](https://github.com/ipjohnson/SplashTheMusical) render, a Mermaid diagram or a mockup, as a
PNG. It draws in-process with [SkiaSharp](https://github.com/mono/SkiaSharp) and needs no browser.

The package is AOT compatible. It depends on `SplashTheMusical` of its own version and on SkiaSharp, with SkiaSharp's
native libraries for Windows, macOS and Linux.

## Use it

Render in the attribute output, `SvgOutput.Attributes`, which has no CSS, and give the SVG to `RasterImage.Png`:

```csharp
using SplashTheMusical;
using SplashTheMusical.Raster;

var svg = Mermaid.Default.RenderSvg("flowchart LR\n  a --> b", new RenderOptions { Output = SvgOutput.Attributes });
byte[] png = RasterImage.Png(svg, new RasterOptions
{
	Fonts = [File.ReadAllBytes("LiberationSans-Regular.ttf"), File.ReadAllBytes("LiberationSans-Bold.ttf")],
});
```

The PNG is the SVG's viewBox times `RasterOptions.Scale`, 2 by default, on `RasterOptions.Background`, white by default.

## The font

STM measures every label in Liberation Sans, so give its font files in `RasterOptions.Fonts` for text that fits its
boxes. Liberation Sans is under the SIL Open Font License, and this package is MIT, so the package ships no font. Without
fonts, text is drawn in the system's font of its family, or in SkiaSharp's default typeface.

[docs/raster.md](https://github.com/ipjohnson/SplashTheMusical/blob/main/docs/raster.md) lists what the package draws and
what it does not.

## License

MIT. SkiaSharp is MIT licensed by Microsoft, and its native libraries carry Skia's BSD licence and the notices of the
libraries Skia uses.
