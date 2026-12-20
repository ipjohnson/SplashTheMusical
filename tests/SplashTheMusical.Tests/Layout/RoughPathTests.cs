using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The port of roughjs 4.6.6's <c>path</c>, with path-data-parser 0.1.0, points-on-curve 0.2.0 and points-on-path 0.2.1,
/// against Fixtures/Rough/paths.txt, which tools/oracle/rough-fixture.mjs writes from roughjs's own generator: the d of
/// mermaid's shapes and paths of every command, under seeds, roughness, solid fills, no stroke and simplification.
/// </summary>
public class RoughPathTests
{
	private static readonly string[] Lines = RoughFixture.Lines("paths.txt");

	[VerifyTest]
	public void TheFixtureIsFromRoughjs466() =>
		Lines[0].Should().Be("# roughjs 4.6.6 path drawables. Refresh with: mise run rough-fixture");

	[VerifyTest]
	public void EveryPathGivesRoughjssDrawable()
	{
		var problems = RoughFixture.Problems(Lines);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryPathGivesRoughjssPoints()
	{
		var problems = new List<string>();
		foreach (var c in RoughFixture.Cases(Lines).Where(c => c.Error is null && !string.IsNullOrEmpty(c.D)))
		{
			var o = c.Options;
			var simplified = o.Simplification != 0 && o.Simplification < 1;
			var distance = simplified ? 4 - 4 * o.Simplification : (1 + o.Roughness) / 2;
			var sets = PointsOnPath.Run(RoughGenerator.CleanPath(c.D!), 1, distance, nodeMath: true);
			problems.AddRange(RoughFixture.PointDifferences(c.Name, c.Flat, sets));
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheFixtureHoldsEveryCommand()
	{
		var commands = RoughFixture.Cases(Lines)
			.Where(c => c.Error is null && c.D is not null)
			.SelectMany(c => c.D!)
			.Where(ch => "aAcChHlLmMqQsStTvVzZ".Contains(ch, StringComparison.Ordinal))
			.ToHashSet();

		VerifyEquivalent(commands, "aAcChHlLmMqQsStTvVzZ".ToHashSet());
	}

	[VerifyTest]
	public void TheFixtureHoldsEveryOutcome()
	{
		var cases = RoughFixture.Cases(Lines);

		cases.Where(c => c.Error != null).ToList().Should().NotBeEmpty();
		cases.Where(c => c.Sets.Any(s => s.Type == RoughOpSetType.FillPath) && c.Flat.Count > 1).ToList().Should().NotBeEmpty();
		cases.Where(c => c.Sets.Any(s => s.Type == RoughOpSetType.FillPath) && c.Flat.Count == 1).ToList().Should().NotBeEmpty();
		cases.Where(c => c.Options.Simplification is > 0 and < 1 && c.Sets.Count(s => s.Type == RoughOpSetType.Path) > 1).ToList().Should().NotBeEmpty();
	}

	[VerifyTest]
	public void AnEmptyPathDrawsNothing()
	{
		RoughGenerator.Path("", new RoughOptions { Seed = 1 }).Sets.Should().BeEmpty();
		RoughGenerator.Path(null, new RoughOptions { Seed = 1 }).Sets.Should().BeEmpty();
	}

	[VerifyTest]
	public void ANumberAfterACloseIsRefused() =>
		Throws<RoughPathException>(() => RoughGenerator.Path("M 0 0 L 10 10 Z 5 5", new RoughOptions { Seed = 1 }));

	[VerifyTest]
	public void ACurveThatNeverGetsFlatIsRefused() =>
		Throws<ArgumentException>(() => PointsOnPath.Run("M 0 0 C 1e308 1e308 -1e308 -1e308 1e308 0", 1, 0, nodeMath: true));

	[VerifyTest]
	public void ANegativeDistanceIsRefused() =>
		Throws<ArgumentOutOfRangeException>(() => RoughGenerator.Path("M 0 0 L 10 10", new RoughOptions { Seed = 1, Roughness = -2 }));

	[VerifyTest]
	public void TheParserReadsRelativeCommandsAsAbsolute()
	{
		var segments = PathData.Normalize(PathData.Absolutize(PathData.Parse("m 10 10 h 5 v 5 l -5 0 z m 1 1 2 2")), nodeMath: true);

		string[] expected = ["M 10 10", "L 15 10", "L 15 15", "L 10 15", "Z ", "M 11 11", "L 13 13"];
		segments.Select(s => $"{s.Key} {string.Join(' ', s.Data)}").ToList().Should().Equal(expected);
	}
}
