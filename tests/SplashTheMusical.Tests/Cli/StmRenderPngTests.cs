using SkiaSharp;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Cli;
using SplashTheMusical.Mockups;
using SplashTheMusical.Raster;
using SplashTheMusical.Tests.Raster;

namespace SplashTheMusical.Tests.Cli;

/// <summary>
/// <c>stm render</c> writes a PNG of the attribute output in the Liberation Sans it embeds, or in the font files
/// <c>--font</c> names, so its bytes are the bytes <see cref="RasterImage.Png"/> draws with those files.
/// </summary>
public class StmRenderPngTests
{
	private const string Flowchart = "flowchart LR\n  A[Order placed] --> B{In stock?}\n  B -->|yes| C[Ship]\n";

	private const string Plans = "mockup\nbody:\n  - h1: Plans\n  - p: Every plan the team keeps.\n  - button.primary: New plan\n";

	[VerifyTest]
	public void AnOutputEndingInPngWritesThePngOfAMermaidFile()
	{
		var (code, stdout, stderr, png) = Render("order.mmd", Flowchart, "order.png");

		code.Should().Be(0);
		stdout.Should().BeEmpty();
		stderr.Should().BeEmpty();
		VerifyEquivalent(NotNull(png), Expected(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes }), 2));
	}

	[VerifyTest]
	public void AnOutputEndingInPngWritesThePngOfAMockupFile()
	{
		var (code, stdout, stderr, png) = Render("plans.mockup", Plans, "plans.PNG");

		code.Should().Be(0);
		stdout.Should().BeEmpty();
		stderr.Should().BeEmpty();
		VerifyEquivalent(NotNull(png), Expected(Mockup.Default.RenderSvg(Plans, new RenderOptions { Output = SvgOutput.Attributes }), 2));
	}

	[VerifyTest]
	public void ThePngOptionWritesAPngToAFileOfAnyNameAtTheScaleGiven()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		var (code, _, stderr, png) = Render("order.mmd", Flowchart, "order.out", "--png", "--scale", "1.5", "--attributes");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		VerifyEquivalent(NotNull(png), Expected(svg, 1.5));
		using var bitmap = NotNull(SKBitmap.Decode(png));
		var box = ViewBox(svg);
		(bitmap.Width, bitmap.Height).Should().Be(((int)Math.Round(box.Width * 1.5, MidpointRounding.AwayFromZero), (int)Math.Round(box.Height * 1.5, MidpointRounding.AwayFromZero)));
	}

	[VerifyTest]
	public void ThePngDrawsTheLookGiven()
	{
		var (_, _, _, mermaid) = Render("order.mmd", Flowchart, "order.png", "--scale", "1");
		var (code, _, stderr, neon) = Render("order.mmd", Flowchart, "order.png", "--scale", "1", "--look", "neon");

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		var svg = new Mermaid(new MermaidOptions { Look = "neon", Output = SvgOutput.Attributes }).RenderSvg(Flowchart);
		VerifyEquivalent(NotNull(neon), Expected(svg, 1));
		neon.AsSpan().SequenceEqual(NotNull(mermaid)).Should().BeFalse("the neon look draws other colours than the mermaid look");
	}

	[VerifyTest]
	public void TheFontOptionDrawsTheTextInTheFontFilesGiven()
	{
		var fonts = Path.Combine(Repository.Root(), "tools", "oracle", "fonts");
		var svg = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		var (code, _, stderr, bold) = Render("order.mmd", Flowchart, "order.png", "--font", Path.Combine(fonts, "LiberationSans-Bold.ttf"));
		var (_, _, _, both) = Render("order.mmd", Flowchart, "order.png",
			"--font", Path.Combine(fonts, "LiberationSans-Regular.ttf"), "--font", Path.Combine(fonts, "LiberationSans-Bold.ttf"));

		code.Should().Be(0);
		stderr.Should().BeEmpty();
		VerifyEquivalent(NotNull(bold), RasterImage.Png(svg, new RasterOptions { Scale = 2, Fonts = [RasterImageTests.LiberationSans()[1]] }));
		VerifyEquivalent(NotNull(both), Expected(svg, 2));
		bold.AsSpan().SequenceEqual(both).Should().BeFalse("the regular text is drawn in the bold face when it is the only font");
	}

	[VerifyTest]
	public void AFontFileThatIsMissingOrNotAFontIsRefusedAndNoFileIsWritten()
	{
		var missing = Path.Combine(Path.GetTempPath(), "stm-no-such-font.ttf");

		var (code, stdout, stderr, png) = Render("order.mmd", Flowchart, "order.png", "--font", missing);
		var (notFontCode, _, notFont, notFontPng) = Render("order.mmd", Flowchart, "order.png", "--font", Path.Combine(Repository.Root(), "README.md"));

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().Be($"stm: Could not find file '{missing}'.\n");
		png.Should().BeNull();
		notFontCode.Should().Be(1);
		notFont.Should().Be("stm: RasterOptions.Fonts[0] is not a font file SkiaSharp reads.\n");
		notFontPng.Should().BeNull();
	}

	[VerifyTest]
	public void APngOverTheMostPixelsIsRefusedAndNoFileIsWritten()
	{
		var (code, stdout, stderr, png) = Render("order.mmd", Flowchart, "order.png", "--scale", "500");

		code.Should().Be(1);
		stdout.Should().BeEmpty();
		stderr.Should().StartWith("stm: The PNG would be ");
		stderr.Should().EndWith(" Give a smaller scale.\n");
		png.Should().BeNull();
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseWritesNoPng()
	{
		var (code, _, stderr, png) = Render("bad.mmd", "flowchart LR\n  A -->\n", "bad.png");

		code.Should().Be(1);
		stderr.Should().NotBeEmpty();
		png.Should().BeNull();
	}

	[VerifyTest]
	[Row(new[] { "render", "--png" }, "stm: --png needs -o with the file it writes the PNG to\n")]
	[Row(new[] { "render", "--png", "-o", "-" }, "stm: --png needs -o with the file it writes the PNG to\n")]
	[Row(new[] { "render", "--png", "--png", "-o", "a.png" }, "stm: --png is given twice\n")]
	[Row(new[] { "render", "--scale", "2" }, "stm: --scale applies only to a PNG: give --png or an -o that ends in .png\n")]
	[Row(new[] { "render", "-o", "a.svg", "--scale", "2" }, "stm: --scale applies only to a PNG: give --png or an -o that ends in .png\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale" }, "stm: --scale needs a value\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "1", "--scale", "2" }, "stm: --scale is given twice\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "0" }, "stm: --scale needs a positive number, not '0'\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "-1" }, "stm: --scale needs a positive number, not '-1'\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "two" }, "stm: --scale needs a positive number, not 'two'\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "NaN" }, "stm: --scale needs a positive number, not 'NaN'\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "Infinity" }, "stm: --scale needs a positive number, not 'Infinity'\n")]
	[Row(new[] { "render", "-o", "a.png", "--scale", "1,5" }, "stm: --scale needs a positive number, not '1,5'\n")]
	[Row(new[] { "render", "--font", "a.ttf" }, "stm: --font applies only to a PNG: give --png or an -o that ends in .png\n")]
	[Row(new[] { "render", "-o", "a.svg", "--font", "a.ttf" }, "stm: --font applies only to a PNG: give --png or an -o that ends in .png\n")]
	[Row(new[] { "render", "-o", "a.png", "--font" }, "stm: --font needs a value\n")]
	[Row(new[] { "parse", "--font", "a.ttf" }, "stm: parse has no option --font\n")]
	[Row(new[] { "render", "--animated", "-o", "a.png" }, "stm: a PNG is one picture, so it is not written with --animated or --bundle\n")]
	[Row(new[] { "render", "--bundle", "--png", "-o", "a" }, "stm: a PNG is one picture, so it is not written with --animated or --bundle\n")]
	[Row(new[] { "parse", "--png" }, "stm: parse has no option --png\n")]
	[Row(new[] { "format", "--scale", "2" }, "stm: format has no option --scale\n")]
	public void AUsageErrorOfThePngOptionsPrintsTheUsage(string[] args, string message)
	{
		using var stdout = new StringWriter();
		using var stderr = new StringWriter();

		var code = StmCommand.Run(args, () => new StringReader("info"), stdout, stderr);

		code.Should().Be(2);
		stdout.ToString().Should().BeEmpty();
		stderr.ToString().Should().Be(message + StmCommand.Usage.ReplaceLineEndings("\n") + "\n");
	}

	[VerifyTest]
	public void TheUsageNamesThePngOptions()
	{
		StmCommand.Usage.Should().Contain("--png");
		StmCommand.Usage.Should().Contain("--scale n");
		StmCommand.Usage.Should().Contain("[--font file]...");
	}

	private static byte[] Expected(string svg, double scale) =>
		RasterImage.Png(svg, new RasterOptions { Scale = scale, Fonts = RasterImageTests.LiberationSans() });

	private static (double Width, double Height) ViewBox(string svg)
	{
		var start = svg.IndexOf("viewBox=\"", StringComparison.Ordinal) + "viewBox=\"".Length;
		var parts = svg[start..svg.IndexOf('"', start)].Split(' ');
		return (double.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture), double.Parse(parts[3], System.Globalization.CultureInfo.InvariantCulture));
	}

	/// <summary>Runs <c>stm render</c> on a file of <paramref name="source"/>, and reads the PNG it wrote, if any.</summary>
	private static (int Code, string Stdout, string Stderr, byte[]? Png) Render(string file, string source, string output, params string[] options)
	{
		var folder = Directory.CreateTempSubdirectory("stm-png-").FullName;
		try
		{
			var input = Path.Combine(folder, file);
			var png = Path.Combine(folder, output);
			File.WriteAllText(input, source);
			using var stdout = new StringWriter();
			using var stderr = new StringWriter();
			var code = StmCommand.Run(["render", input, "-o", png, .. options], () => new StringReader(""), stdout, stderr);
			return (code, stdout.ToString(), stderr.ToString(), File.Exists(png) ? File.ReadAllBytes(png) : null);
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}
}
