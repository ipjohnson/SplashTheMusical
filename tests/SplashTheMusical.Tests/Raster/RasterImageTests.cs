using SkiaSharp;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Mockups;
using SplashTheMusical.Raster;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Raster;

/// <summary>The PNGs <see cref="RasterImage.Png"/> draws of STM's attribute output, read back pixel by pixel.</summary>
public class RasterImageTests
{
	private const string Flowchart = "flowchart LR\n  a[Start] --> b{Choice}\n  b -->|yes| c[Done]\n  b -.->|no| d((Again))\n  subgraph g [Group]\n    c\n  end\n";

	private const string Sequence = "sequenceDiagram\n  Alice->>John: Hello John, how are you?\n  John-->>Alice: Great!\n  Note over Alice,John: A note\n";

	private static readonly RasterOptions WithFonts = new() { Fonts = LiberationSans() };

	public static IEnumerable<(string Name, string Svg)> Renders() =>
	[
		("flowchart", Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes })),
		("sequence", Mermaid.Default.RenderSvg(Sequence, new RenderOptions { Output = SvgOutput.Attributes })),
		("mockup", Mockup.Default.RenderSvg(File.ReadAllText(Path.Combine(Repository.Root(), "corpus", "mockup", "preset-plans.mockup")),
			new RenderOptions { Output = SvgOutput.Attributes })),
	];

	[VerifyTest]
	[RowSource(nameof(Renders))]
	public void ARenderIsAPngOfItsViewBoxTimesTheScaleThatIsNotBlank(string name, string svg)
	{
		var box = ViewBoxOf(svg);

		using var bitmap = Decode(RasterImage.Png(svg, WithFonts));

		(bitmap.Width, bitmap.Height).Should().Be(((int)Math.Round(box.Width * 2), (int)Math.Round(box.Height * 2)), name);
		var inked = Inked(bitmap);
		inked.Should().BeGreaterThan(bitmap.Width * bitmap.Height / 100, $"{name} has {inked} pixels that are not white");
	}

	[VerifyTest]
	public void TheScaleSizesThePng()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });
		var box = ViewBoxOf(svg);

		using var one = Decode(RasterImage.Png(svg, WithFonts with { Scale = 1 }));
		using var three = Decode(RasterImage.Png(svg, WithFonts with { Scale = 3 }));

		(one.Width, one.Height).Should().Be(((int)Math.Round(box.Width), (int)Math.Round(box.Height)));
		(three.Width, three.Height).Should().Be(((int)Math.Round(box.Width * 3), (int)Math.Round(box.Height * 3)));
	}

	[VerifyTest]
	public void WithoutFontsTextIsStillLaidOut()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		using var bitmap = Decode(RasterImage.Png(svg));

		Inked(bitmap).Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void AnSvgWithoutAViewBoxTakesItsWidthAndHeight()
	{
		using var bitmap = Draw("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"30\" height=\"20\"><rect width=\"10\" height=\"10\" fill=\"#ff0000\"/></svg>");

		(bitmap.Width, bitmap.Height).Should().Be((30, 20));
		bitmap.GetPixel(5, 5).Should().Be(new SKColor(255, 0, 0));
		bitmap.GetPixel(20, 15).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void TheViewBoxOriginIsTheTopLeftPixel()
	{
		using var bitmap = Draw(Svg("<rect x=\"-10\" y=\"-10\" width=\"5\" height=\"5\" fill=\"#0000ff\"/>", viewBox: "-10 -10 20 20"));

		bitmap.GetPixel(2, 2).Should().Be(new SKColor(0, 0, 255));
		bitmap.GetPixel(7, 7).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void TheBackgroundCanBeTransparent()
	{
		var png = RasterImage.Png(Svg("<rect width=\"5\" height=\"5\" fill=\"#ff0000\"/>"), new RasterOptions { Scale = 1, Background = "transparent" });

		using var bitmap = Decode(png);

		bitmap.GetPixel(15, 15).Alpha.Should().Be((byte)0);
		bitmap.GetPixel(2, 2).Should().Be(new SKColor(255, 0, 0));
	}

	[VerifyTest]
	public void ShapesAreFilledAndStroked()
	{
		using var bitmap = Draw(Svg("""
			<rect x="1" y="1" width="8" height="8" fill="#ff0000"/>
			<circle cx="15" cy="5" r="4" fill="rgb(0, 128, 0)"/>
			<ellipse cx="5" cy="15" rx="4" ry="3" fill="blue"/>
			<polygon points="11,11 19,11 19,19 11,19" fill="#000000" fill-opacity="0.5"/>
			<line x1="0" y1="10.5" x2="20" y2="10.5" stroke="#ff00ff" stroke-width="1"/>
			"""));

		bitmap.GetPixel(4, 4).Should().Be(new SKColor(255, 0, 0));
		bitmap.GetPixel(15, 5).Should().Be(new SKColor(0, 128, 0));
		bitmap.GetPixel(5, 15).Should().Be(new SKColor(0, 0, 255));
		bitmap.GetPixel(15, 15).Red.Should().BeInRange((byte)126, (byte)129);
		bitmap.GetPixel(4, 10).Should().Be(new SKColor(255, 0, 255));
	}

	[VerifyTest]
	public void APathTakesItsFillRule()
	{
		const string Ring = "M1,1 H19 V19 H1 Z M6,6 H14 V14 H6 Z";

		using var nonzero = Draw(Svg($"<path d=\"{Ring}\" fill=\"#000000\"/>"));
		using var evenodd = Draw(Svg($"<path d=\"{Ring}\" fill=\"#000000\" fill-rule=\"evenodd\"/>"));

		nonzero.GetPixel(10, 10).Should().Be(SKColors.Black);
		evenodd.GetPixel(10, 10).Should().Be(SKColors.White);
		evenodd.GetPixel(3, 3).Should().Be(SKColors.Black);
	}

	[VerifyTest]
	public void PresentationAttributesInheritAndATransformMoves()
	{
		using var bitmap = Draw(Svg("<g fill=\"#00ff00\" transform=\"translate(10, 10)\"><rect width=\"5\" height=\"5\"/></g>"));

		bitmap.GetPixel(12, 12).Should().Be(new SKColor(0, 255, 0));
		bitmap.GetPixel(2, 2).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void TransformsComposeRightToLeft()
	{
		using var bitmap = Draw(Svg("<rect width=\"4\" height=\"2\" fill=\"#000000\" transform=\"translate(10, 10) rotate(90) scale(2)\"/>"));

		bitmap.GetPixel(8, 14).Should().Be(SKColors.Black);
		bitmap.GetPixel(14, 11).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void HiddenElementsAreNotDrawn()
	{
		using var bitmap = Draw(Svg("""
			<rect width="10" height="10" fill="#ff0000" display="none"/>
			<g visibility="hidden"><rect x="10" width="10" height="10" fill="#ff0000"/></g>
			<rect y="10" width="10" height="10" fill="#ff0000" opacity="0"/>
			<g fill="none"><rect x="10" y="10" width="10" height="10"/></g>
			"""));

		Inked(bitmap).Should().Be(0);
	}

	[VerifyTest]
	public void GroupOpacityIsAppliedOnce()
	{
		using var bitmap = Draw(Svg("<g opacity=\"0.5\"><rect width=\"10\" height=\"10\" fill=\"#000000\"/><rect width=\"10\" height=\"10\" fill=\"#000000\"/></g>"));

		bitmap.GetPixel(5, 5).Red.Should().BeInRange((byte)126, (byte)129);
	}

	[VerifyTest]
	public void AnElementWithOpacityDoesNotMoveTheNextOne()
	{
		using var bitmap = Draw(Svg("""
			<rect width="5" height="5" fill="#000000" opacity="0.5" transform="translate(10, 10)"/>
			<rect width="5" height="5" fill="#ff0000"/>
			"""));

		bitmap.GetPixel(2, 2).Should().Be(new SKColor(255, 0, 0));
		bitmap.GetPixel(12, 12).Red.Should().BeInRange((byte)126, (byte)129);
	}

	[VerifyTest]
	public void AClipPathCutsItsElement()
	{
		using var bitmap = Draw(Svg("""
			<defs><clipPath id="c"><rect width="10" height="20"/></clipPath></defs>
			<rect width="20" height="20" fill="#000000" clip-path="url(#c)"/>
			"""));

		bitmap.GetPixel(5, 5).Should().Be(SKColors.Black);
		bitmap.GetPixel(15, 5).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void AClipPathThatIsNotThereClipsNothing()
	{
		using var bitmap = Draw(Svg("<rect width=\"20\" height=\"20\" fill=\"#000000\" clip-path=\"url(#missing)\"/>"));

		bitmap.GetPixel(15, 15).Should().Be(SKColors.Black);
	}

	[VerifyTest]
	[Row("objectBoundingBox", "0%", "100%")]
	[Row("userSpaceOnUse", "0", "20")]
	public void ALinearGradientRunsBetweenItsStops(string units, string x1, string x2)
	{
		using var bitmap = Draw(Svg($"""
			<defs><linearGradient id="g" gradientUnits="{units}" x1="{x1}" y1="0" x2="{x2}" y2="0">
			<stop offset="0%" stop-color="#ff0000"/><stop offset="100%" stop-color="#0000ff" stop-opacity="1"/></linearGradient></defs>
			<rect width="20" height="20" fill="url(#g)"/>
			"""));

		var left = bitmap.GetPixel(0, 10);
		var right = bitmap.GetPixel(19, 10);
		left.Red.Should().BeGreaterThan((byte)230);
		right.Blue.Should().BeGreaterThan((byte)230);
	}

	[VerifyTest]
	public void APaintThatNamesNoGradientTakesItsFallback()
	{
		using var bitmap = Draw(Svg("<rect width=\"10\" height=\"10\" fill=\"url(#missing) #ff0000\"/><rect x=\"10\" width=\"10\" height=\"10\" fill=\"url(#missing)\"/>"));

		bitmap.GetPixel(5, 5).Should().Be(new SKColor(255, 0, 0));
		bitmap.GetPixel(15, 5).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void ADashedStrokeHasGaps()
	{
		using var bitmap = Draw(Svg("<line x1=\"0\" y1=\"10\" x2=\"20\" y2=\"10\" stroke=\"#000000\" stroke-width=\"2\" stroke-dasharray=\"4,4\"/>"));

		bitmap.GetPixel(2, 10).Should().Be(SKColors.Black);
		bitmap.GetPixel(6, 10).Should().Be(SKColors.White);
	}

	[VerifyTest]
	[Row("start", 28.3)]
	[Row("middle", 20.0)]
	[Row("end", 11.7)]
	public void TextIsDrawnWhereItsAnchorPutsIt(string anchor, double centre)
	{
		// "MM" is 16.66 wide at 10px in Liberation Sans.
		using var bitmap = Draw(Svg($"<text x=\"20\" y=\"15\" font-size=\"10\" text-anchor=\"{anchor}\" font-family=\"Liberation Sans\">MM</text>", width: 40));

		var (left, right) = InkedColumns(bitmap);
		((left + right + 1) / 2.0).Should().BeInRange(centre - 1.5, centre + 1.5);
	}

	[VerifyTest]
	public void ATspanWithXStartsAChunkAndATspanWithoutContinuesTheLine()
	{
		using var together = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">MM<tspan>MM</tspan></text>", width: 40));
		using var four = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">MMMM</text>", width: 40));
		using var apart = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">MM<tspan x=\"30\">M</tspan></text>", width: 40));
		using var alone = Draw(Svg("<text x=\"30\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">M</text>", width: 40));

		InkedColumns(together).Should().Be(InkedColumns(four));
		InkedColumns(apart).Right.Should().Be(InkedColumns(alone).Right);
		apart.GetPixel(25, 10).Should().Be(SKColors.White);
	}

	[VerifyTest]
	public void TextWhiteSpaceCollapses()
	{
		using var spaced = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">  M\n\t   M  </text>", width: 40));
		using var single = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">M M</text>", width: 40));

		InkedColumns(spaced).Should().Be(InkedColumns(single));
	}

	[VerifyTest]
	public void TextInAGivenFontIsKernedAsStmMeasuresIt()
	{
		const string Pairs = "AVAVAVAV";
		using var face = SKTypeface.FromData(SKData.CreateCopy(LiberationSans()[0]));
		using var font = new SKFont(face, 10);
		var unkerned = font.MeasureText(Pairs);
		var kerned = TextMeasurer.Default.Measure(Pairs, new FontSpec("Liberation Sans", 10)).Width;

		using var bitmap = Draw(Svg($"<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">{Pairs}</text>", width: 80));

		kerned.Should().BeLessThan(unkerned - 2);
		InkedColumns(bitmap).Right.Should().BeInRange((int)(2 + kerned) - 2, (int)(2 + kerned) + 1);
	}

	[VerifyTest]
	public void AnUnderlineIsDrawnUnderTheText()
	{
		using var plain = Draw(Svg("<text x=\"2\" y=\"12\" font-size=\"10\" font-family=\"Liberation Sans\">ab</text>"));
		using var underlined = Draw(Svg("<text x=\"2\" y=\"12\" font-size=\"10\" font-family=\"Liberation Sans\" text-decoration=\"underline\">ab</text>"));

		Inked(underlined).Should().BeGreaterThan(Inked(plain));
	}

	[VerifyTest]
	public void BoldTextIsHeavier()
	{
		using var normal = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\">MM</text>"));
		using var bold = Draw(Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\" font-weight=\"bold\">MM</text>"));
		using var emboldened = Decode(RasterImage.Png(
			Svg("<text x=\"2\" y=\"15\" font-size=\"10\" font-family=\"Liberation Sans\" font-weight=\"bold\">MM</text>"),
			new RasterOptions { Scale = 1, Fonts = [LiberationSans()[0]] }));

		Inked(bold).Should().BeGreaterThan(Inked(normal));
		Inked(emboldened).Should().BeGreaterThan(Inked(normal));
	}

	[VerifyTest]
	public void AnInvalidValueIsIgnored()
	{
		using var bitmap = Draw(Svg("<rect x=\"NaN\" width=\"10\" height=\"10\" fill=\"#000000\" transform=\"wobble(3)\" stroke-width=\"-1\"/>"));

		bitmap.GetPixel(5, 5).Should().Be(SKColors.Black);
	}

	[VerifyTest]
	[Row("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\">", "not well-formed")]
	[Row("<html xmlns=\"http://www.w3.org/1999/xhtml\"/>", "not an svg")]
	[Row("<svg viewBox=\"0 0 10 10\"/>", "not an svg")]
	[Row("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100%\"/>", "neither a viewBox nor a width and a height")]
	[Row("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 0 10\"/>", "neither a viewBox nor a width and a height")]
	[Row("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 100000 100000\"/>", "more than 67108864")]
	public void AnSvgItCannotDrawIsRefused(string svg, string reason)
	{
		var refused = Throws<ArgumentException>(() => RasterImage.Png(svg));

		refused.Message.Should().Contain(reason);
	}

	[VerifyTest]
	[Row(0.0)]
	[Row(-1.0)]
	[Row(double.NaN)]
	[Row(double.PositiveInfinity)]
	public void AScaleThatIsNotPositiveIsRefused(double scale)
	{
		Throws<ArgumentOutOfRangeException>(() => RasterImage.Png(Svg(""), new RasterOptions { Scale = scale }));
	}

	[VerifyTest]
	public void ABackgroundThatIsNotAColourIsRefused()
	{
		var refused = Throws<ArgumentException>(() => RasterImage.Png(Svg(""), new RasterOptions { Background = "plaid" }));

		refused.Message.Should().Contain("plaid");
	}

	[VerifyTest]
	public void AFontThatIsNotAFontFileIsRefused()
	{
		var refused = Throws<ArgumentException>(() => RasterImage.Png(Svg(""), new RasterOptions { Fonts = [LiberationSans()[0], [1, 2, 3]] }));

		refused.Message.Should().Contain("Fonts[1]");
	}

	private static string Svg(string body, string viewBox = "0 0 20 20", int width = 20) =>
		$"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"{(width == 20 ? viewBox : $"0 0 {width} 20")}\">{body}</svg>";

	private static SKBitmap Draw(string svg) => Decode(RasterImage.Png(svg, WithFonts with { Scale = 1 }));

	private static SKBitmap Decode(byte[] png)
	{
		png.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }).Should().BeTrue("the bytes start with PNG's signature");
		return NotNull(SKBitmap.Decode(png));
	}

	private static (double Width, double Height) ViewBoxOf(string svg)
	{
		var start = svg.IndexOf("viewBox=\"", StringComparison.Ordinal) + 9;
		var parts = svg[start..svg.IndexOf('"', start)].Split(' ');
		return (double.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture), double.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture));
	}

	private static int Inked(SKBitmap bitmap)
	{
		var count = 0;
		for (var y = 0; y < bitmap.Height; y++)
		{
			for (var x = 0; x < bitmap.Width; x++)
			{
				if (bitmap.GetPixel(x, y) != SKColors.White)
				{
					count++;
				}
			}
		}

		return count;
	}

	/// <summary>The first and last columns with a pixel darker than mid grey.</summary>
	private static (int Left, int Right) InkedColumns(SKBitmap bitmap)
	{
		var left = -1;
		var right = -1;
		for (var x = 0; x < bitmap.Width; x++)
		{
			for (var y = 0; y < bitmap.Height; y++)
			{
				if (bitmap.GetPixel(x, y).Red < 128)
				{
					left = left < 0 ? x : left;
					right = x;
					break;
				}
			}
		}

		return (left, right);
	}

	internal static byte[][] LiberationSans()
	{
		var fonts = Path.Combine(Repository.Root(), "tools", "oracle", "fonts");
		return [File.ReadAllBytes(Path.Combine(fonts, "LiberationSans-Regular.ttf")), File.ReadAllBytes(Path.Combine(fonts, "LiberationSans-Bold.ttf"))];
	}
}
