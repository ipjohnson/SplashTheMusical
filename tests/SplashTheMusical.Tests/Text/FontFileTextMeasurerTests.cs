using System.Diagnostics;
using System.Globalization;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Text;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class FontFileTextMeasurerTests
{
	private const string MermaidFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	private const string LibreFranklin = "Libre Franklin";

	/// <summary>Kerned pairs, accented letters, digits, punctuation, and characters outside the font of every script fallback.</summary>
	private static readonly string[] Texts =
	[
		"Hello John, how are you?",
		"AVATAR Wolf Type, T.Y. P.O. \"quoted\" 'single' L'Ty",
		"Ünïcödé ÀÉÎÕÜ çß ŁŚŻ ğış ő ű",
		"0123456789 +-*/=<>()[]{} @#$%^&_|~ ‰ € £ ¥",
		"漢字 \U0001F600 क é‍ \ud800 lone",
		"",
	];

	private static readonly Lazy<FontFileTextMeasurer> Liberation = new(() => FontFileTextMeasurer.FromBytes(
		"Liberation Sans",
		[.. new[] { "Regular", "Bold", "Italic", "BoldItalic" }.Select(face => File.ReadAllBytes(LiberationFile(face)))]));

	private static readonly Lazy<FontFileTextMeasurer> Franklin = new(() => FontFileTextMeasurer.FromBytes(
		LibreFranklin, File.ReadAllBytes(FranklinFile("Regular")), File.ReadAllBytes(FranklinFile("Bold"))));

	private static double Sink;

	[VerifyTest]
	[Row(400, FontStyle.Normal)]
	[Row(700, FontStyle.Normal)]
	[Row(400, FontStyle.Italic)]
	[Row(700, FontStyle.Italic)]
	[Row(600, FontStyle.Oblique)]
	public void LiberationSansGivesTheDefaultMeasurersMetrics(int weight, FontStyle style)
	{
		foreach (var text in Texts.Append(Printable()))
		{
			var font = new FontSpec(MermaidFamily, 16, weight, style);
			var expected = TextMeasurer.Default.Measure(text, font);
			var measured = Liberation.Value.Measure(text, font);

			Math.Abs(measured.Width - expected.Width).Should().BeLessThanOrEqualTo(1e-9, $"{text}: {measured} and {expected}");
			Math.Abs(measured.Ascent - expected.Ascent).Should().BeLessThanOrEqualTo(1e-9, $"{text}: {measured} and {expected}");
			Math.Abs(measured.Descent - expected.Descent).Should().BeLessThanOrEqualTo(1e-9, $"{text}: {measured} and {expected}");
			Math.Abs(measured.XHeight - expected.XHeight).Should().BeLessThanOrEqualTo(1e-9, $"{text}: {measured} and {expected}");
		}
	}

	[VerifyTest]
	public void MeasuresEveryPrintableAsciiPairAsTheFileGivesIt()
	{
		var face = OpenTypeFont.Read(File.ReadAllBytes(FranklinFile("Regular")));
		var font = new FontSpec(LibreFranklin, 16);
		var scale = font.Size / face.UnitsPerEm;
		var problems = new List<string>();
		for (var left = ' '; left <= '~'; left++)
		{
			for (var right = ' '; right <= '~'; right++)
			{
				var leftGlyph = face.Characters.Glyph(left);
				var rightGlyph = face.Characters.Glyph(right);
				var expected = (face.Advance(leftGlyph) + face.Advance(rightGlyph) + face.Kerning.Kerning(leftGlyph, rightGlyph)) * scale;
				var width = Franklin.Value.Measure(string.Concat(left, right), font).Width;
				if (width != expected)
				{
					problems.Add($"'{left}{right}': {width} against {expected}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void ReadsTheXHeightOfOs2() =>
		Math.Abs(Liberation.Value.Measure("x", new FontSpec(MermaidFamily, 16)).XHeight - (1082.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);

	[VerifyTest]
	public void AStreamGivesWhatItsBytesGive()
	{
		using var regular = File.OpenRead(FranklinFile("Regular"));
		using var bold = File.OpenRead(FranklinFile("Bold"));
		var measurer = FontFileTextMeasurer.FromStreams(LibreFranklin, regular, bold);

		foreach (var weight in new[] { 400, 700 })
		{
			var font = new FontSpec(LibreFranklin, 14, weight);
			measurer.Measure(Texts[1], font).Should().Be(Franklin.Value.Measure(Texts[1], font));
		}

		measurer.Family.Should().Be(LibreFranklin);
	}

	[VerifyTest]
	public void LibreFranklinIsMeasuredInItsOwnWidths()
	{
		var font = new FontSpec(LibreFranklin, 16);
		var franklin = Franklin.Value.Measure("Hello John, how are you?", font);
		var liberation = Liberation.Value.Measure("Hello John, how are you?", font);

		Math.Abs(franklin.Width - liberation.Width).Should().BeGreaterThan(1, $"{franklin} and {liberation}");
		franklin.Width.Should().Be(Franklin.Value.Measure("Hello John, how are you?", font with { Family = "Anything" }).Width);
	}

	[VerifyTest]
	public void AppliesTheGposKerningOfAFontWithoutAKernTable()
	{
		var font = new FontSpec(LibreFranklin, 16);
		var measurer = Franklin.Value;

		measurer.Measure("AV", font).Width.Should().BeLessThan(measurer.Measure("A", font).Width + measurer.Measure("V", font).Width);
		measurer.Measure("To", font).Width.Should().BeLessThan(measurer.Measure("T", font).Width + measurer.Measure("o", font).Width);
	}

	[VerifyTest]
	[Row(100, 0)]
	[Row(400, 0)]
	[Row(500, 0)]
	[Row(501, 1)]
	[Row(600, 1)]
	[Row(900, 1)]
	public void TakesTheFaceCssFontMatchingPicks(int weight, int face)
	{
		Franklin.Value.FaceIndex(weight, FontStyle.Normal).Should().Be(face);
		// The family has no italic, so an italic takes the upright face of its weight.
		Franklin.Value.FaceIndex(weight, FontStyle.Italic).Should().Be(face);
	}

	[VerifyTest]
	public void ALightWeightLooksDownBeforeUp()
	{
		var light = File.ReadAllBytes(FranklinFile("Regular"));
		var measurer = FontFileTextMeasurer.FromBytes(LibreFranklin, File.ReadAllBytes(FranklinFile("Bold")), light);

		measurer.FaceIndex(300, FontStyle.Normal).Should().Be(1);
		measurer.FaceIndex(450, FontStyle.Normal).Should().Be(1);
		measurer.FaceIndex(1000, FontStyle.Normal).Should().Be(0);
	}

	/// <summary>
	/// mermaid's defaults widen a short HTML label to <c>minNodeWidth</c> and wrap a long one at <c>wrappingWidth</c>,
	/// so in HTML only a word wider than that changes a node's width. An SVG label, which a viewer without
	/// <c>foreignObject</c> such as <c>flutter_svg</c> needs, is as tall as the font's line box, so every node changes.
	/// </summary>
	[VerifyTest]
	[Row(false, "ABCDEFG")]
	[Row(true, "A")]
	public void AFlowchartsNodeBoxesFitTheLabelsInTheHostsFont(bool html, string changed)
	{
		var source = (html ? "" : "%%{init: {\"htmlLabels\": false, \"flowchart\": {\"htmlLabels\": false}}}%%\n") + """
			flowchart TD
			  A[Internationalization] --> B[Read the font files of the host]
			  B --> C(Build one measurer per render)
			  C --> D{Does it fit?}
			  D -->|yes| E[Draw every label in that font]
			  D -->|no| F[Measure it again in Liberation Sans]
			  E --> G[Typography]
			""";
		var layout = Layout(source, Franklin.Value);
		var franklin = layout.Boxes().Where(box => box.Kind == "node").ToDictionary(box => box.Name);
		var liberation = Layout(source, TextMeasurer.Default).Boxes().Where(box => box.Kind == "node").ToDictionary(box => box.Name);

		franklin.Count.Should().Be(7);
		foreach (var name in changed.Select(c => c.ToString()))
		{
			var (a, b) = (franklin[name], liberation[name]);
			(Math.Abs(a.Width - b.Width) + Math.Abs(a.Height - b.Height)).Should().BeGreaterThan(0.5, $"{name}: {a} and {b}");
		}

		foreach (var node in layout.Root.Nodes.Where(node => node.Label is not null))
		{
			var label = node.Label!;
			var box = franklin[node.Id];
			label.Lines.Count.Should().BeGreaterThan(0, $"{node.Id}");
			foreach (var line in label.Lines)
			{
				var text = string.Concat(line.Select(run => run.Text)).Trim();
				var width = Franklin.Value.Measure(text, new FontSpec(LibreFranklin, layout.Style.FontSize)).Width;
				width.Should().BeLessThanOrEqualTo(label.Width + 0.01, $"{node.Id}: \"{text}\" is {width} in a label of {label.Width} and a box of {box.Width}");
				label.Width.Should().BeLessThanOrEqualTo(box.Width, $"{node.Id}: \"{text}\" is {width} in a label of {label.Width} and a box of {box.Width}");
			}

			label.Height.Should().BeLessThanOrEqualTo(box.Height, $"{node.Id}: a label {label.Height} high in a box of {box.Height}");
		}
	}

	/// <summary>The first sample of site/guide/fonts.md.</summary>
	[VerifyTest]
	public void TheFontsGuideExampleDrawsInTheHostsFamily()
	{
		var faces = new[] { "Regular", "Bold" }.Select(FranklinFile).Select(File.ReadAllBytes);
		var measurer = FontFileTextMeasurer.FromBytes("Libre Franklin", faces);
		var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes with { FontFamily = "Libre Franklin" } }, textMeasurer: measurer);

		const string source = "flowchart LR\n  A[Internationalization] -->|go| B[Typography]\n";
		var svg = SvgDocuments.Checked(mermaid.RenderSvg(source));
		var document = System.Xml.Linq.XDocument.Parse(svg);
		var texts = document.Descendants().Where(element => element.Name.LocalName == "text" && element.Nodes().Any()).ToList();
		var families = document.Descendants().Select(element => (string?)element.Attribute("font-family")).OfType<string>().Distinct().ToList();

		svg.Should().NotContain("<style", $"{svg}");
		texts.Should().HaveCount(3, $"{svg}");
		families.Should().Equal(["Libre Franklin"], $"{string.Join(", ", families)}");
		texts.All(text => (string?)text.Attribute("font-family") == "Libre Franklin").Should().BeTrue($"{svg}");

		var unmeasured = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes with { FontFamily = "Libre Franklin" } }).RenderSvg(source);
		svg.Should().NotBe(unmeasured);
	}

	[VerifyTest]
	public void MeasuringAStringAllocatesNothing()
	{
		var measurer = Franklin.Value;
		var font = new FontSpec("\"Trebuchet MS\", Unknown, Arial", 14, 700, FontStyle.Italic);
		Allocations.ShouldAllocateExactly(0, () => Sink = measurer.Measure("AVATAR, Ünïcödé 漢字 \U0001F600 क", font).Width);
	}

	[VerifyTest]
	public void RefusesAnEmptyFamilyNoFilesAndTwoFilesOfOneFace()
	{
		var regular = File.ReadAllBytes(FranklinFile("Regular"));

		Throws<ArgumentException>(() => FontFileTextMeasurer.FromBytes(" ", regular));
		Throws<ArgumentException>(() => FontFileTextMeasurer.FromBytes(LibreFranklin, Array.Empty<byte[]>()));
		var twice = Throws<ArgumentException>(() => FontFileTextMeasurer.FromBytes(LibreFranklin, regular, regular));
		twice.Message.Should().Contain("weight 400", $"{twice.Message}");
	}

	[VerifyTest]
	[Row(new byte[] { 0x74, 0x74, 0x63, 0x66, 0, 1, 0, 0 }, "font collection")]
	[Row(new byte[] { 0x77, 0x4F, 0x46, 0x32, 0, 1, 0, 0 }, "WOFF")]
	[Row(new byte[] { 0x3C, 0x73, 0x76, 0x67, 0x3E }, "not a TrueType or OpenType font")]
	[Row(new byte[] { 0, 1 }, "ends at byte 4")]
	public void SaysWhatAFileIsWhenItIsNotAFont(byte[] file, string problem)
	{
		var exception = Throws<InvalidDataException>(() => FontFileTextMeasurer.FromBytes(LibreFranklin, file));

		exception.Message.Should().StartWith("Font file 1 of Libre Franklin cannot be read: ", $"{exception.Message}");
		exception.Message.Should().Contain(problem, $"{exception.Message}");
	}

	[VerifyTest]
	public void ATruncationAtEachTableBoundaryThrowsInvalidData()
	{
		foreach (var path in new[] { LiberationFile("Regular"), FranklinFile("Regular") })
		{
			var file = File.ReadAllBytes(path);
			foreach (var cut in TableBoundaries(file).Where(cut => cut < file.Length))
			{
				ReadsOrRefuses(file.AsSpan(0, cut).ToArray(), $"{Path.GetFileName(path)} cut at {cut}");
			}
		}
	}

	[VerifyTest]
	public void ACorruptedFontReadsOrThrowsInvalidData()
	{
		var fonts = new[] { File.ReadAllBytes(LiberationFile("Regular")), File.ReadAllBytes(FranklinFile("Regular")) };
		var regions = fonts.Select(ReadRegions).ToArray();
		var mutation = Gen.Select(Gen.Int[0, int.MaxValue], Gen.Int[0, int.MaxValue], Gen.Int[0, 3], Gen.Int[0, 7], (region, at, kind, bit) => new Mutation(region, at, kind, bit));
		Gen.Select(Gen.Int[0, fonts.Length - 1], mutation.Array[1, 8], Gen.Int[0, 4])
			.Sample((font, mutations, truncate) =>
			{
				var file = (byte[])fonts[font].Clone();
				foreach (var (region, at, kind, bit) in mutations)
				{
					var (start, length) = regions[font][region % regions[font].Count];
					var offset = start + (at % length);
					file[offset] = kind switch
					{
						0 => (byte)(file[offset] ^ (1 << bit)),
						1 => 0,
						2 => 0xFF,
						_ => (byte)(file[offset] + 1),
					};
				}

				// One run in five is cut inside a table it reads too.
				if (truncate == 0)
				{
					var (start, length) = regions[font][mutations[0].Region % regions[font].Count];
					file = file.AsSpan(0, start + (mutations[0].At % length)).ToArray();
				}

				ReadsOrRefuses(file, string.Join(", ", mutations));
			}, iter: 3_000);
	}

	/// <summary>A change to one byte: at <c>At</c> modulo the length of region <c>Region</c>, a flip of <c>Bit</c>, a 0, a 255 or one more.</summary>
	private readonly record struct Mutation(int Region, int At, int Kind, int Bit);

	private static void ReadsOrRefuses(byte[] file, string description)
	{
		var clock = Stopwatch.StartNew();
		FontFileTextMeasurer measurer;
		try
		{
			measurer = FontFileTextMeasurer.FromBytes(LibreFranklin, file);
		}
		catch (InvalidDataException exception)
		{
			exception.Message.Length.Should().BeGreaterThan(0, $"{description}");
			return;
		}

		foreach (var text in Texts.Append(Printable()))
		{
			var metrics = measurer.Measure(text, new FontSpec(LibreFranklin, 16));
			double.IsFinite(metrics.Width).Should().BeTrue($"{description}: {text} is {metrics.Width}");
		}

		(clock.Elapsed < TimeSpan.FromSeconds(2)).Should().BeTrue($"{description} took {clock.Elapsed}");
	}

	/// <summary>The table directory and each table the reader reads, as start and length in the file.</summary>
	private static List<(int Start, int Length)> ReadRegions(byte[] file)
	{
		var count = (file[4] << 8) | file[5];
		var regions = new List<(int, int)> { (0, 12 + (16 * count)) };
		foreach (var (tag, offset, length) in Tables(file))
		{
			if (tag is "head" or "hhea" or "maxp" or "hmtx" or "cmap" or "OS/2" or "kern" or "GPOS" && length > 0)
			{
				regions.Add((offset, length));
			}
		}

		return regions;
	}

	private static IEnumerable<int> TableBoundaries(byte[] file)
	{
		var count = (file[4] << 8) | file[5];
		yield return 0;
		yield return 6;
		yield return 12 + (16 * count) - 1;
		foreach (var (_, offset, length) in Tables(file))
		{
			yield return offset;
			yield return offset + 1;
			yield return offset + length - 1;
		}
	}

	private static IEnumerable<(string Tag, int Offset, int Length)> Tables(byte[] file)
	{
		var count = (file[4] << 8) | file[5];
		for (var i = 0; i < count; i++)
		{
			var record = 12 + (16 * i);
			var tag = System.Text.Encoding.ASCII.GetString(file, record, 4);
			var offset = (int)System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(file.AsSpan(record + 8));
			var length = (int)System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(file.AsSpan(record + 12));
			yield return (tag, offset, length);
		}
	}

	private static string Printable() =>
		string.Create(95, 0, (span, _) =>
		{
			for (var i = 0; i < span.Length; i++)
			{
				span[i] = (char)(' ' + i);
			}
		});

	private static FlowchartLayout Layout(string source, ITextMeasurer measurer)
	{
		var document = (FlowchartDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", measurer, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new FlowchartModule().Layout(document, context);
	}

	private static string FranklinFile(string face) =>
		Path.Combine(AppContext.BaseDirectory, "Fixtures", "fonts", string.Create(CultureInfo.InvariantCulture, $"LibreFranklin-{face}.ttf"));

	private static string LiberationFile(string face)
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return Path.Combine(folder, "tools", "oracle", "fonts", $"LiberationSans-{face}.ttf");
			}
		}

		throw new InvalidOperationException("The tests run outside the repository.");
	}
}
