using SkiaSharp;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Raster;

/// <summary>
/// Draws an SVG that STM wrote in the attribute output, <see cref="SvgOutput.Attributes"/>, as a PNG. docs/raster.md lists
/// what it draws and what it does not.
/// </summary>
public static class RasterImage
{
	/// <summary>The most pixels a PNG may have, 64 megapixels, which take 256 MB while it is drawn.</summary>
	public const long MaxPixels = 1L << 26;

	/// <summary>
	/// The PNG of <paramref name="svg"/>: its viewBox, or its <c>width</c> and <c>height</c> when it has no viewBox, times
	/// <see cref="RasterOptions.Scale"/>, drawn on <see cref="RasterOptions.Background"/>.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The SVG is not well-formed, its root is not an SVG <c>svg</c>, it has no size, or the PNG would have more than
	/// <see cref="MaxPixels"/> pixels. Or the background is not a colour, or a font is not a font file.
	/// </exception>
	/// <exception cref="ArgumentOutOfRangeException">The scale is not a positive number.</exception>
	public static byte[] Png(string svg, RasterOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(svg);
		options ??= RasterOptions.Default;
		if (!(options.Scale > 0) || !double.IsFinite(options.Scale))
		{
			throw new ArgumentOutOfRangeException(nameof(options), options.Scale, "RasterOptions.Scale must be a positive number.");
		}

		var background = Background(options.Background);
		var document = SvgMarkup.Parse(svg, preserveWhitespace: true) ?? throw new ArgumentException("The SVG is not well-formed XML.", nameof(svg));
		var root = document.Root;
		if (root.LocalName != "svg" || root.NamespaceName != SvgValues.SvgNamespace)
		{
			throw new ArgumentException($"The root element is {root.LocalName}, not an svg of the SVG namespace.", nameof(svg));
		}

		var viewBox = SvgDrawer.ViewBox(root) ?? throw new ArgumentException("The SVG has neither a viewBox nor a width and a height.", nameof(svg));
		var width = Math.Max(1, (int)Math.Min(int.MaxValue, Math.Round(viewBox.Width * options.Scale, MidpointRounding.AwayFromZero)));
		var height = Math.Max(1, (int)Math.Min(int.MaxValue, Math.Round(viewBox.Height * options.Scale, MidpointRounding.AwayFromZero)));
		if ((long)width * height > MaxPixels)
		{
			throw new ArgumentException($"The PNG would be {width} by {height} pixels, more than {MaxPixels}. Give a smaller scale.", nameof(options));
		}

		using var fonts = RasterFonts.Load(options.Fonts);
		using var surface = SKSurface.Create(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul))
			?? throw new InvalidOperationException($"SkiaSharp could not make a surface of {width} by {height} pixels.");
		var canvas = surface.Canvas;
		canvas.Clear(background);
		canvas.Scale((float)(width / viewBox.Width), (float)(height / viewBox.Height));
		canvas.Translate((float)-viewBox.X, (float)-viewBox.Y);
		new SvgDrawer(root, viewBox, fonts).Draw(canvas);
		canvas.Flush();

		using var image = surface.Snapshot();
		using var data = image.Encode(SKEncodedImageFormat.Png, 100);
		return data.ToArray();
	}

	private static SKColor Background(string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		if (!Khroma.TryRgba(value.Trim(), out var r, out var g, out var b, out var a))
		{
			throw new ArgumentException($"RasterOptions.Background is {value}, which is not a colour.", nameof(value));
		}

		return new SKColor(ToByte(r), ToByte(g), ToByte(b), ToByte(a * 255));
	}

	internal static byte ToByte(double channel) => (byte)Math.Clamp(Math.Round(channel), 0, 255);
}
