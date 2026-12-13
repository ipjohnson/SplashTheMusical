namespace SplashTheMusical.Conformance;

/// <summary>
/// The ZenUML cases at L0 and L1, with each differing fact in the failure, so a change to the parser or to
/// <see cref="ZenUmlData"/> shows what it changed without a ledger rewrite. A case the ledger lists at a level under an
/// issue is left to <see cref="LedgerTests"/> at that level.
/// </summary>
public class ZenUmlFactsTests
{
	[VerifyTest]
	public void EveryZenUmlCaseHasTheOraclesFacts()
	{
		var problems = new List<string>();
		var provider = new StmFactsProvider();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "zenuml").ToList();
		cases.Count.Should().BeGreaterThanOrEqualTo(30);
		var listed = new Dictionary<Level, IReadOnlySet<string>> { [Level.L0] = LedgerFolder.ListedBugs(Level.L0), [Level.L1] = LedgerFolder.ListedBugs(Level.L1) };
		foreach (var name in cases)
		{
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			foreach (var level in comparison.Levels.Where(l => l.Level is Level.L0 or Level.L1 && l.Outcome == Outcome.Fail && !listed[l.Level].Lists(name)))
			{
				problems.AddRange(level.Differences.Select(d => $"{name} {d.Level} {(d.Missing ? "missing" : "extra")}: {d.Line}"));
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}
}
