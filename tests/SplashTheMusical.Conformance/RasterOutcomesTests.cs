namespace SplashTheMusical.Conformance;

public class RasterOutcomesTests
{
	[VerifyTest]
	public void TheCommittedFileHasOneOutcomePerCorpusCase()
	{
		var problems = new List<string>();

		var outcomes = RasterOutcomes.Read(RasterOutcomes.Folder, problems);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var outcomeProblems = RasterOutcomes.Problems(outcomes, CorpusCheck.Cases(CorpusCheck.CorpusRoot));
		outcomeProblems.Should().BeEmpty($"{string.Join('\n', outcomeProblems)}");
	}

	[VerifyTest]
	public void EachOutcomeIsReadAndABadLineIsReported()
	{
		var problems = new List<string>();

		var outcomes = RasterOutcomes.Parse(
			["# L4 outcomes", "pie/a\tpass", "pie/b\tfail", "pie/c\tn/a", "mindmap/a\treport", "pie/d\tgood", "pie/e", "pie/a\tfail"],
			problems
		);

		outcomes["pie/a"].Should().Be(Outcome.Pass);
		outcomes["pie/b"].Should().Be(Outcome.Fail);
		outcomes["pie/c"].Should().Be(Outcome.NotApplicable);
		outcomes["mindmap/a"].Should().Be(Outcome.ReportOnly);
		LineAssert.Equal(
			problems,
			"line 6: pie/d\tgood is not a case, a tab and pass, fail, n/a or report",
			"line 7: pie/e is not a case, a tab and pass, fail, n/a or report",
			"line 8: pie/a is listed twice"
		);
	}

	[VerifyTest]
	public void EachTypeFileIsReadAndACaseOfAnotherTypeIsReported()
	{
		var folder = Directory.CreateTempSubdirectory("stm-l4-").FullName;
		try
		{
			File.WriteAllText(Path.Combine(folder, "pie.txt"), "# L4 outcomes of pie\npie/a\tpass\nmindmap/b\tfail\n");
			File.WriteAllText(Path.Combine(folder, "mindmap.txt"), "# L4 outcomes of mindmap\nmindmap/a\treport\n");
			var problems = new List<string>();

			var outcomes = RasterOutcomes.Read(folder, problems);

			LineAssert.Equal(outcomes.Keys.Order(StringComparer.Ordinal), "mindmap/a", "pie/a");
			LineAssert.Equal(problems, "pie.txt: mindmap/b is not a pie case");
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[VerifyTest]
	public void ACaseWithoutAnOutcomeAndAnOutcomeWithoutACaseAreReported()
	{
		var outcomes = new Dictionary<string, Outcome> { ["pie/a"] = Outcome.Pass, ["pie/gone"] = Outcome.Fail };

		LineAssert.Equal(
			RasterOutcomes.Problems(outcomes, ["pie/a", Path.Combine("pie", "b")]),
			"pie/b: no L4 outcome",
			"pie/gone: has an L4 outcome and no case"
		);
	}
}
