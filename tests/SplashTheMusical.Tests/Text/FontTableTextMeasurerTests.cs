using SplashTheMusical.Text;
using SplashTheMusical.Upstream;

namespace SplashTheMusical.Tests.Text;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[NotInParallel]
public class FontTableTextMeasurerTests
{
	private const string MermaidFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	private static readonly FontSpec Regular = new(MermaidFamily, 16);

	private static double Sink;

	private static double Width(string text, FontSpec font) => TextMeasurer.Default.Measure(text, font).Width;

	[Test]
	public void MeasuresTheAdvancesOfTheHarnessFont() =>
		// Chromium measured 180.563 for this message text in the oracle's corpus/sequence/docs-sequenceDiagram-001.
		Math.Abs(Width("Hello John, how are you?", Regular) - 180.563).Should().BeLessThanOrEqualTo(0.05);

	[Test]
	public void AppliesKerning() =>
		Width("AV", Regular).Should().BeLessThan(Width("A", Regular) + Width("V", Regular));

	[Test]
	public void MeasuresEveryPrintableAsciiPairAsTheFaceGivesIt()
	{
		var problems = new List<string>();
		for (var index = 0; index < FontTables.FamilyCount * 4; index++)
		{
			var font = Regular with { Weight = (index & 1) == 1 ? 700 : 400, Style = (index & 2) == 2 ? FontStyle.Italic : FontStyle.Normal };
			var face = FontTables.Face(index);
			var scale = font.Size / face.UnitsPerEm;
			for (var left = ' '; left <= '~'; left++)
			{
				for (var right = ' '; right <= '~'; right++)
				{
					var expected = (face.Advance(left) + face.Advance(right) + face.Kerning(left, right)) * scale;
					var width = Width(string.Concat(left, right), font);
					if (width != expected)
					{
						problems.Add($"face {index} '{left}{right}': {width} against {expected}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[Test]
	public void KernsAcrossPrintableAsciiAndOtherCharacters()
	{
		var face = FontTables.Face(0);
		var scale = Regular.Size / face.UnitsPerEm;
		foreach (var text in (string[])["AÀV", "ÀV", "AÀ", "éAVé", "T́o"])
		{
			var units = 0L;
			var previous = '\0';
			foreach (var c in text)
			{
				var advance = face.Advance(c);
				if (advance < 0)
				{
					units += FontTableTextMeasurer.Fallback(c, face.UnitsPerEm, face.FallbackAdvance);
					previous = '\0';
					continue;
				}

				units += advance + (previous == '\0' ? 0 : face.Kerning(previous, c));
				previous = c;
			}

			Width(text, Regular).Equals(units * scale).Should().BeTrue(text);
		}
	}

	[Test]
	public void TakesTheBoldFaceOverWeight500()
	{
		var bold = Width("Hello", Regular with { Weight = 600 });
		var medium = Width("Hello", Regular with { Weight = 500 });

		bold.Should().BeGreaterThan(medium);
	}

	[Test]
	[Arguments(400, FontStyle.Normal, 0)]
	[Arguments(501, FontStyle.Normal, 1)]
	[Arguments(400, FontStyle.Italic, 2)]
	[Arguments(400, FontStyle.Oblique, 2)]
	[Arguments(900, FontStyle.Italic, 3)]
	public void TakesTheFaceOfTheWeightAndStyle(int weight, FontStyle style, int face)
	{
		var font = Regular with { Weight = weight, Style = style };

		FontTableTextMeasurer.FaceIndex(font).Should().Be(face);
	}

	[Test]
	public void ScalesWithTheSize()
	{
		var doubled = Width("Hello", Regular with { Size = 32 });

		Math.Abs(doubled - (2 * Width("Hello", Regular))).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	[Arguments("Liberation Sans")]
	[Arguments("'Arial'")]
	[Arguments("  helvetica , serif")]
	[Arguments("Unknown Font")]
	[Arguments("")]
	public void FallsBackByFamilyNameThenToSansSerif(string family)
	{
		var font = Regular with { Family = family };

		Math.Abs(Width("Hello", font) - Width("Hello", Regular)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	public void GivesTheLineBoxOfTheFont()
	{
		var metrics = TextMeasurer.Default.Measure("Hello", Regular);
		Math.Abs(metrics.Ascent - (1854.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(metrics.Descent - (434.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[Test]
	public void GivesWideCharactersOneEm() => Math.Abs(Width("漢字", Regular) - 32).Should().BeLessThanOrEqualTo(1e-9);

	[Test]
	public void GivesAnEmojiOneEm() => Math.Abs(Width("\U0001F600", Regular) - 16).Should().BeLessThanOrEqualTo(1e-9);

	[Test]
	public void GivesMarksAndFormatCharactersNoWidth() => Math.Abs(Width("é‍", Regular) - Width("e", Regular)).Should().BeLessThanOrEqualTo(1e-9);

	[Test]
	public void GivesOtherScriptsTheMeanLetterWidth() =>
		Math.Abs(Width("क", Regular) - (1003.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);

	[Test]
	public void MeasuringAStringAllocatesNothing()
	{
		var measurer = new FontTableTextMeasurer();
		var font = new FontSpec("\"Trebuchet MS\", Unknown, Arial", 14, 700, FontStyle.Italic);
		Allocations.ShouldAllocateExactly(0, () => Sink = measurer.Measure("AVATAR, Ünïcödé 漢字 \U0001F600 क", font).Width);
	}

	[Test]
	public void MeasuringInMoreFontsThanTheMeasurerKeepsAllocatesNothing()
	{
		var measurer = new FontTableTextMeasurer();
		var fonts = Enumerable.Range(0, 16).Select(i => new FontSpec($"Other{i}, sans-serif", 16)).ToArray();
		Allocations.ShouldAllocateExactly(0, () =>
		{
			foreach (var font in fonts)
			{
				Sink = measurer.Measure("x", font).Width;
			}
		});
	}

	[Test]
	public void TheTablesAreStaticData()
	{
		typeof(FontTableTextMeasurer).TypeInitializer.Should().BeNull();
		typeof(FontTables).TypeInitializer.Should().BeNull();
	}

	[Test]
	public void TheGeneratorRewritesTheCommittedTablesWithNoDiff()
	{
		var repository = Repository();
		var committed = File.ReadAllText(Path.Combine(repository, "src", "SplashTheMusical", "Text", "Generated", "FontTables.g.cs"));
		FontTableWriter.Write(repository, FontTableWriter.Families).Should().Be(committed);
	}

	private static string Repository()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return folder;
			}
		}

		throw new InvalidOperationException("The tests run outside the repository.");
	}
}
