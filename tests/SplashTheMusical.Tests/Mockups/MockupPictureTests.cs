using System.Globalization;
using System.Text;
using SkiaSharp;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Mockups;
using SplashTheMusical.Raster;
using SplashTheMusical.Tests.Raster;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// Scores STM's raster of each page of <c>corpus/mockup</c>, as <see cref="RasterImage.Png"/> draws it at scale 1 in
/// Liberation Sans, against <c>&lt;page&gt;.chromium.png</c>, Chromium's picture of the page that tools/oracle/mockup.mjs
/// writes, with L4's structural similarity. <c>picture-scores.txt</c> holds each page's committed score, which
/// <c>mise run mockup-pictures</c> writes with <see cref="WritesTheScoresWhenAsked"/>, and <c>picture-exceptions.txt</c>
/// the pages under <see cref="Threshold"/> with their cause and issue. The tests read only committed files.
/// <para>
/// SkiaSharp draws glyphs with the platform's font engine, except on Linux, where it uses the FreeType its package links
/// in. A page's similarity on macOS differs from Linux's by up to 0.02. The scores are Linux's, which depend only on the
/// package's version, and only Linux compares a page's score with its committed one.
/// </para>
/// </summary>
public class MockupPictureTests
{
	/// <summary>The file <see cref="WritesTheScoresWhenAsked"/> writes the scores to, from the repository's root unless it is rooted.</summary>
	private const string ScoresVariable = "STM_MOCKUP_PICTURE_SCORES";

	/// <summary>The folder <see cref="WritesTheScoresWhenAsked"/> writes STM's raster of each page to, when it is set.</summary>
	private const string PicturesVariable = "STM_MOCKUP_PICTURES";

	/// <summary>The similarity a page reaches unless <c>picture-exceptions.txt</c> names it.</summary>
	internal const double Threshold = 0.95;

	/// <summary>How far a page's similarity may fall under its committed one, for the rasters of other processors.</summary>
	internal const double MeanMargin = 0.002;

	/// <summary>How far a page's worst region may fall under its committed one, for the rasters of other processors.</summary>
	internal const double WorstMargin = 0.02;

	private static string Corpus => Repository.Resolve("corpus/mockup");

	private static string ScoresFile => Path.Combine(Corpus, "picture-scores.txt");

	private static string ExceptionsFile => Path.Combine(Corpus, "picture-exceptions.txt");

	private static readonly RasterOptions Options = new() { Scale = 1, Fonts = RasterImageTests.LiberationSans() };

	[VerifyTest]
	public void NoPictureScoresWorseThanItsCommittedScore()
	{
		var committed = Scores(File.ReadAllLines(ScoresFile));
		var problems = new List<string>();
		var pages = Pages();
		foreach (var (page, document, state) in pages)
		{
			if (!File.Exists(Path.Combine(Corpus, page + ".chromium.png")))
			{
				problems.Add($"{page}: no {page}.chromium.png. Run mise run mockup-oracle.");
			}
			else if (!committed.TryGetValue(page, out var score))
			{
				problems.Add($"{page}: no line in picture-scores.txt. Run mise run mockup-pictures.");
			}
			else if (OperatingSystem.IsLinux() && Worse(page, score, Score(page, document, state)) is { } worse)
			{
				problems.Add(worse);
			}
		}

		foreach (var page in committed.Keys)
		{
			if (!pages.Exists(p => p.Page == page))
			{
				problems.Add($"{page}: picture-scores.txt has a line for a page the corpus does not have. Run mise run mockup-pictures.");
			}
		}

		pages.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EachPageUnderTheThresholdIsAnException()
	{
		var committed = Scores(File.ReadAllLines(ScoresFile));
		var problems = new List<string>();
		var exceptions = Exceptions(File.ReadAllLines(ExceptionsFile), problems);
		foreach (var (page, score) in committed)
		{
			var listed = exceptions.Contains(page);
			if (score.Mean < Threshold && !listed)
			{
				problems.Add($"{page}: scores {Format(score.Mean)}, under {Threshold}, and picture-exceptions.txt does not name it");
			}
			else if (score.Mean >= Threshold && listed)
			{
				problems.Add($"{page}: scores {Format(score.Mean)}, at least {Threshold}, so remove it from picture-exceptions.txt");
			}
		}

		foreach (var page in exceptions)
		{
			if (!committed.ContainsKey(page))
			{
				problems.Add($"{page}: picture-exceptions.txt names a page picture-scores.txt does not have");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryChromiumPictureIsOfACasesPage()
	{
		var pages = new HashSet<string>(StringComparer.Ordinal);
		foreach (var (page, _, _) in Pages())
		{
			pages.Add(page);
		}

		var strays = new List<string>();
		foreach (var file in Directory.EnumerateFiles(Corpus, "*.chromium.png"))
		{
			var page = Path.GetFileName(file)[..^".chromium.png".Length];
			if (!pages.Contains(page))
			{
				strays.Add(page);
			}
		}

		strays.Should().BeEmpty($"{string.Join('\n', strays)}");
	}

	[VerifyTest]
	public void AWorseScoreFailsAndABetterOneDoesNot()
	{
		var committed = new PictureSimilarity(0.9600, 0.7000, 0, 0);

		Worse("a", committed, committed).Should().BeNull();
		Worse("a", committed, committed with { Mean = 0.9900, Worst = 0.9000 }).Should().BeNull();
		Worse("a", committed, committed with { Mean = 0.9600 - MeanMargin }).Should().BeNull();
		Worse("a", committed, committed with { Mean = 0.9500 }).Should().Be("a: similarity 0.9500, under its committed 0.9600 by more than 0.002");
		Worse("a", committed, committed with { Worst = 0.6000 }).Should().Be("a: worst region 0.6000 at 0, 0, under its committed 0.7000 by more than 0.02");
	}

	[VerifyTest]
	public void APageWithoutItsBordersScoresWorseThanItsCommittedScore()
	{
		const string page = "preset-plans";
		var document = (MockupDocument)Mockup.Default.Parse(File.ReadAllText(Path.Combine(Corpus, page + ".mockup"), Encoding.UTF8));
		var svg = Mockup.Default.RenderSvg(document, new RenderOptions { Output = SvgOutput.Attributes });
		var unbordered = svg.Replace(" stroke=\"", " data-stroke=\"", StringComparison.Ordinal);
		var score = Similarity(page, document, svg);

		svg.Should().NotBe(unbordered);
		Worse(page, score, Similarity(page, document, svg)).Should().BeNull();
		Worse(page, score, Similarity(page, document, unbordered)).Should().StartWith($"{page}: ");
	}

	[VerifyTest]
	public void IdenticalPicturesScoreOneAndAChangedBlockIsTheWorst()
	{
		using var white = Filled(70, 40, SKColors.White);
		using var marked = Filled(70, 40, SKColors.White);
		for (var row = 36; row < 40; row++)
		{
			for (var column = 40; column < 48; column++)
			{
				marked.SetPixel(column, row, SKColors.Black);
			}
		}

		PictureSimilarity.Of(white, white).Should().Be(new PictureSimilarity(1, 1, 0, 0));
		var changed = PictureSimilarity.Of(white, marked);
		changed.Mean.Should().BeLessThan(1);
		(changed.RegionX, changed.RegionY).Should().Be((32, 32));
	}

	[VerifyTest]
	public void APictureSmallerThanTheReferenceIsComparedWithWhite()
	{
		using var white = Filled(40, 40, SKColors.White);
		using var smaller = Filled(20, 40, SKColors.White);
		using var black = Filled(20, 40, SKColors.Black);

		PictureSimilarity.Of(white, smaller).Mean.Should().Be(1);
		PictureSimilarity.Of(white, black).Mean.Should().BeLessThan(0.6);
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheScoresWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(ScoresVariable) is not { Length: > 0 } file)
		{
			return;
		}

		if (!OperatingSystem.IsLinux())
		{
			throw new PlatformNotSupportedException("The picture scores are Linux's. mise run mockup-pictures runs this in a Linux container off Linux.");
		}

		var pictures = Environment.GetEnvironmentVariable(PicturesVariable) is { Length: > 0 } folder
			? Path.GetFullPath(folder, Repository.Root())
			: null;
		if (pictures is not null)
		{
			if (Directory.Exists(pictures))
			{
				Directory.Delete(pictures, recursive: true);
			}

			Directory.CreateDirectory(pictures);
		}

		var lines = new List<string> { "# The picture score of each page of corpus/mockup on Linux: page, similarity, worst region. Refresh with: mise run mockup-pictures" };
		foreach (var (page, document, state) in Pages())
		{
			var svg = Svg(document, state);
			if (pictures is not null)
			{
				File.WriteAllBytes(Path.Combine(pictures, page + ".png"), RasterImage.Png(svg, Options));
			}

			var score = Similarity(page, document, svg);
			lines.Add($"{page}\t{Format(score.Mean)}\t{Format(score.Worst)}");
		}

		File.WriteAllText(Path.GetFullPath(file, Repository.Root()), string.Join('\n', lines) + "\n");
	}

	/// <summary>What a page's score falls short of its committed one in, or <c>null</c> when it is within the margins.</summary>
	internal static string? Worse(string page, PictureSimilarity committed, PictureSimilarity score)
	{
		if (Math.Round(score.Mean, 4) < committed.Mean - MeanMargin - 1e-9)
		{
			return $"{page}: similarity {Format(score.Mean)}, under its committed {Format(committed.Mean)} by more than {MeanMargin.ToString(CultureInfo.InvariantCulture)}";
		}

		if (Math.Round(score.Worst, 4) < committed.Worst - WorstMargin - 1e-9)
		{
			return $"{page}: worst region {Format(score.Worst)} at {score.RegionX}, {score.RegionY}, under its committed {Format(committed.Worst)} by more than {WorstMargin.ToString(CultureInfo.InvariantCulture)}";
		}

		return null;
	}

	private static string Format(double score) => score.ToString("0.0000", CultureInfo.InvariantCulture);

	/// <summary>The pages of the corpus: a case, or <c>case@state</c> for each state of a case that has states.</summary>
	private static List<(string Page, MockupDocument Document, MockupState? State)> Pages()
	{
		var files = Directory.GetFiles(Corpus, "*.mockup");
		Array.Sort(files, StringComparer.Ordinal);
		var pages = new List<(string, MockupDocument, MockupState?)>();
		foreach (var file in files)
		{
			var name = Path.GetFileNameWithoutExtension(file);
			var document = (MockupDocument)Mockup.Default.Parse(File.ReadAllText(file, Encoding.UTF8));
			if (document.States.Count == 0)
			{
				pages.Add((name, document, null));
			}

			foreach (var state in document.States)
			{
				pages.Add(($"{name}@{state.Slug}", document, state));
			}
		}

		return pages;
	}

	private static string Svg(MockupDocument document, MockupState? state) =>
		Mockup.Default.RenderSvg(document, new RenderOptions { Output = SvgOutput.Attributes, State = state?.Name });

	private static PictureSimilarity Score(string page, MockupDocument document, MockupState? state) =>
		Similarity(page, document, Svg(document, state));

	/// <summary>
	/// The similarity of STM's raster of a page's SVG to Chromium's picture, from the canvas down. Chromium's page has no
	/// title, so the band a title takes above the canvas is left out.
	/// </summary>
	private static PictureSimilarity Similarity(string page, MockupDocument document, string svg)
	{
		using var chromium = NotNull(SKBitmap.Decode(Path.Combine(Corpus, page + ".chromium.png")));
		using var drawn = NotNull(SKBitmap.Decode(RasterImage.Png(svg, Options)));
		var top = string.IsNullOrWhiteSpace(document.Title) ? 0 : (int)MockupLayoutStep.TitleHeight;
		return PictureSimilarity.Of(chromium, drawn, top);
	}

	private static Dictionary<string, PictureSimilarity> Scores(string[] lines)
	{
		var scores = new Dictionary<string, PictureSimilarity>(StringComparer.Ordinal);
		foreach (var line in lines)
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			var fields = line.Split('\t');
			scores.Add(fields[0], new PictureSimilarity(
				double.Parse(fields[1], CultureInfo.InvariantCulture), double.Parse(fields[2], CultureInfo.InvariantCulture), 0, 0));
		}

		return scores;
	}

	/// <summary>The pages <c>picture-exceptions.txt</c> names, each on a line with a cause and an issue.</summary>
	private static HashSet<string> Exceptions(string[] lines, List<string> problems)
	{
		var pages = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < lines.Length; i++)
		{
			var line = lines[i];
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			var fields = line.Split('\t');
			if (fields.Length != 3 || fields[1].Length == 0 || !fields[2].StartsWith('#') || !int.TryParse(fields[2].AsSpan(1), out _))
			{
				problems.Add($"picture-exceptions.txt:{i + 1}: '{line}' is not a page, a tab, a cause, a tab and an issue as #<number>");
			}
			else if (!pages.Add(fields[0]))
			{
				problems.Add($"picture-exceptions.txt:{i + 1}: {fields[0]} is listed twice");
			}
		}

		return pages;
	}

	private static SKBitmap Filled(int width, int height, SKColor color)
	{
		var bitmap = new SKBitmap(width, height);
		bitmap.Erase(color);
		return bitmap;
	}
}
