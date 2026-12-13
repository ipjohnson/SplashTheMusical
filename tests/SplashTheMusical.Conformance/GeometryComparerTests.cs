namespace SplashTheMusical.Conformance;

public class GeometryComparerTests
{
	private static string Fixtures => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "L3");

	[VerifyTest]
	public void BoxesWithinTheTolerancesOnAMovedCanvasPass()
	{
		var result = Compare("pass");

		result.Outcome.Should().Be(Outcome.Pass);
		result.Differences.Should().BeEmpty($"{string.Join('\n', result.Differences)}");
	}

	[VerifyTest]
	public void ACanvasMoreThanFivePercentWiderFails() =>
		LineAssert.Equal(Lines(Compare("canvas")), "L3 - canvas\t0\t0\t400\t300", "L3 + canvas\t0\t0\t440\t300");

	[VerifyTest]
	public void ABoxThatLeavesItsRankFails() =>
		LineAssert.Equal(
			Lines(Compare("order")),
			"L3 + order\ty\tclass\tA\t<\tclass\tB",
			"L3 - order\ty\tclass\tA\t=\tclass\tB",
			"L3 - order\ty\tclass\tB\t=\tnamespace\tN",
			"L3 + order\ty\tclass\tB\t>\tnamespace\tN"
		);

	[VerifyTest]
	public void ABoxThatCoversTooLittleOfItsCounterpartFails() =>
		LineAssert.Equal(Lines(Compare("overlap")), "L3 - box\tclass\tC\t110\t180\t100\t80", "L3 + box\tclass\tC\t95\t180\t130\t80");

	[VerifyTest]
	public void AnOverlapMermaidJsDoesNotHaveFails() =>
		LineAssert.Equal(Lines(Compare("new-overlap")), "L3 + overlap\tlabel-node\tlabel relation-label 'A --> C' / node class 'A'");

	[VerifyTest]
	public void AnOverlapMermaidJsAlsoHasPasses()
	{
		var overlapping = Read("new-overlap");

		var result = Comparer.Compare("class/fixture", overlapping, overlapping)[Level.L3];

		result.Outcome.Should().Be(Outcome.Pass);
	}

	[VerifyTest]
	public void ALooserTypeToleranceLetsTheWiderCanvasPass()
	{
		var result = Comparer.Compare("class/fixture", Read("oracle"), Read("canvas"), new Tolerance(0.1, 0.8, 0.9, Reason: "wider"))[Level.L3];

		result.Outcome.Should().Be(Outcome.Pass);
	}

	[VerifyTest]
	public void ATopologyToleranceJudgesNeitherTheCanvasNorTheOverlapOfEachBox()
	{
		var topology = new Tolerance(0.05, 0.8, 0.9, Reason: "force-directed", Topology: true);

		Comparer.Compare("class/fixture", Read("oracle"), Read("canvas"), topology)[Level.L3].Outcome.Should().Be(Outcome.Pass);
		Comparer.Compare("class/fixture", Read("oracle"), Read("overlap"), topology)[Level.L3].Outcome.Should().Be(Outcome.Pass);
	}

	[VerifyTest]
	public void ATopologyToleranceStillJudgesTheOrderAndTheOverlaps()
	{
		var topology = new Tolerance(0.05, 0.8, 0.9, Reason: "force-directed", Topology: true);

		LineAssert.Equal(
			Lines(Comparer.Compare("class/fixture", Read("oracle"), Read("order"), topology)[Level.L3]),
			"L3 + order\ty\tclass\tA\t<\tclass\tB",
			"L3 - order\ty\tclass\tA\t=\tclass\tB",
			"L3 - order\ty\tclass\tB\t=\tnamespace\tN",
			"L3 + order\ty\tclass\tB\t>\tnamespace\tN"
		);
		LineAssert.Equal(
			Lines(Comparer.Compare("class/fixture", Read("oracle"), Read("new-overlap"), topology)[Level.L3]),
			"L3 + overlap\tlabel-node\tlabel relation-label 'A --> C' / node class 'A'");
	}

	[VerifyTest]
	public void AProviderWithoutACanvasFailsOnTheCanvasAlone()
	{
		var result = Comparer.Compare("class/fixture", Read("oracle"), CaseFacts.Refused("no"))[Level.L3];

		LineAssert.Equal(Lines(result), "L3 - canvas\t0\t0\t400\t300");
	}

	private static LevelResult Compare(string fixture) => Comparer.Compare("class/fixture", Read("oracle"), Read(fixture))[Level.L3];

	private static CaseFacts Read(string fixture)
	{
		var (boxes, canvas) = OracleFiles.ReadBoxes(Path.Combine(Fixtures, fixture + ".boxes.txt"));
		return new CaseFacts(true, null, [], boxes, canvas);
	}

	private static IEnumerable<string> Lines(LevelResult result) => result.Differences.Select(d => d.ToString());
}
