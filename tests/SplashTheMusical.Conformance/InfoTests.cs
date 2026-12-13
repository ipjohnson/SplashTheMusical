namespace SplashTheMusical.Conformance;

public class InfoTests
{
	[VerifyTest]
	public void EveryInfoCasePassesL0ToL2()
	{
		var corpus = CorpusCheck.CorpusRoot;
		var failures = new List<string>();
		var cases = CorpusCheck.Cases(corpus).Where(name => name.StartsWith("info", StringComparison.Ordinal) && name[4] is '/' or '\\').ToList();
		var levels = new[] { Level.L0, Level.L1, Level.L2 };
		var listed = levels.ToDictionary(l => l, l => LedgerFolder.ListedBugs(l));
		foreach (var name in cases)
		{
			var result = CorpusComparison.Run(corpus, name, new StmFactsProvider());
			foreach (var level in levels)
			{
				if (result[level].Outcome == Outcome.Fail && !listed[level].Lists(name))
				{
					failures.Add($"{name} {level}: {string.Join("; ", result[level].Differences)}");
				}
			}
		}

		failures.Should().BeEmpty($"{string.Join('\n', failures)}");
		cases.Count.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void TheVersionIsTheOnePinnedByTheOracle() =>
		CorpusCheck.PinnedMermaid().Should().Be(MermaidCompatibility.MermaidJsVersion);
}
