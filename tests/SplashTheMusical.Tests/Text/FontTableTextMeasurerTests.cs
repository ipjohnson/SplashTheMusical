using SplashTheMusical.Text;
using SplashTheMusical.Upstream;

namespace SplashTheMusical.Tests.Text;

// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class FontTableTextMeasurerTests
{
	private const string MermaidFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	private static readonly FontSpec Regular = new(MermaidFamily, 16);

	private static double Sink;

	private static double Width(string text, FontSpec font) => TextMeasurer.Default.Measure(text, font).Width;

	[VerifyTest]
	public void MeasuresTheAdvancesOfTheHarnessFont() =>
		// Chromium measured 180.563 for this message text in the oracle's corpus/sequence/docs-sequenceDiagram-001.
		Math.Abs(Width("Hello John, how are you?", Regular) - 180.563).Should().BeLessThanOrEqualTo(0.05);

	[VerifyTest]
	public void AppliesKerning() =>
		Width("AV", Regular).Should().BeLessThan(Width("A", Regular) + Width("V", Regular));

	[VerifyTest]
	public void MeasuresEveryPrintableAsciiPairAsTheFaceGivesIt()
	{
		var problems = new List<string>();
		for (var index = 0; index < FontTables.FamilyCount * 4; index++)
		{
			var font = Regular with
			{
				Family = index < 4 ? MermaidFamily : "monospace",
				Weight = (index & 1) == 1 ? 700 : 400,
				Style = (index & 2) == 2 ? FontStyle.Italic : FontStyle.Normal,
			};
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

	[VerifyTest]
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

	[VerifyTest]
	public void TakesTheBoldFaceOverWeight500()
	{
		var bold = Width("Hello", Regular with { Weight = 600 });
		var medium = Width("Hello", Regular with { Weight = 500 });

		bold.Should().BeGreaterThan(medium);
	}

	[VerifyTest]
	[Row(400, FontStyle.Normal, 0)]
	[Row(501, FontStyle.Normal, 1)]
	[Row(400, FontStyle.Italic, 2)]
	[Row(400, FontStyle.Oblique, 2)]
	[Row(900, FontStyle.Italic, 3)]
	public void TakesTheFaceOfTheWeightAndStyle(int weight, FontStyle style, int face)
	{
		var font = Regular with { Weight = weight, Style = style };

		FontTableTextMeasurer.FaceIndex(font).Should().Be(face);
	}

	[VerifyTest]
	public void ScalesWithTheSize()
	{
		var doubled = Width("Hello", Regular with { Size = 32 });

		Math.Abs(doubled - (2 * Width("Hello", Regular))).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	[Row("Liberation Sans")]
	[Row("'Arial'")]
	[Row("  helvetica , serif")]
	[Row("Unknown Font")]
	[Row("")]
	public void FallsBackByFamilyNameThenToSansSerif(string family)
	{
		var font = Regular with { Family = family };

		Math.Abs(Width("Hello", font) - Width("Hello", Regular)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	[Row("monospace", 400)]
	[Row("'Fira Code', monospace", 400)]
	[Row("Liberation Mono", 700)]
	[Row("cousine", 400)]
	public void MeasuresMonospaceWithLiberationMonosOneAdvance(string family, int weight)
	{
		// Every printable character of Liberation Mono advances 1229 of its 2048 units.
		const string Text = "iiiWWW mise run check";
		var font = new FontSpec(family, 10, weight);

		Math.Abs(Width(Text, font) - (Text.Length * 1229.0 / 2048 * 10)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void MeasuresCourierAsSansSerifAsTheOracleDrawsIt() =>
		Width("Hello", Regular with { Family = "courier" }).Should().Be(Width("Hello", Regular));

	[VerifyTest]
	public void GivesTheLineBoxOfTheFont()
	{
		var metrics = TextMeasurer.Default.Measure("Hello", Regular);
		Math.Abs(metrics.Ascent - (1854.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);
		Math.Abs(metrics.Descent - (434.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);
	}

	[VerifyTest]
	public void GivesWideCharactersOneEm() => Math.Abs(Width("漢字", Regular) - 32).Should().BeLessThanOrEqualTo(1e-9);

	[VerifyTest]
	public void GivesAnEmojiOneEm() => Math.Abs(Width("\U0001F600", Regular) - 16).Should().BeLessThanOrEqualTo(1e-9);

	[VerifyTest]
	public void GivesMarksAndFormatCharactersNoWidth() => Math.Abs(Width("é‍", Regular) - Width("e", Regular)).Should().BeLessThanOrEqualTo(1e-9);

	[VerifyTest]
	public void GivesOtherScriptsTheMeanLetterWidth() =>
		Math.Abs(Width("क", Regular) - (1003.0 / 2048 * 16)).Should().BeLessThanOrEqualTo(1e-9);

	[VerifyTest]
	public void MeasuringAStringAllocatesNothing()
	{
		var measurer = new FontTableTextMeasurer();
		var font = new FontSpec("\"Trebuchet MS\", Unknown, Arial", 14, 700, FontStyle.Italic);
		Allocations.ShouldAllocateExactly(0, () => Sink = measurer.Measure("AVATAR, Ünïcödé 漢字 \U0001F600 क", font).Width);
	}

	[VerifyTest]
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

	[VerifyTest]
	public void TheTablesAreStaticData()
	{
		typeof(FontTableTextMeasurer).TypeInitializer.Should().BeNull();
		typeof(FontTables).TypeInitializer.Should().BeNull();
	}

	[VerifyTest]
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
