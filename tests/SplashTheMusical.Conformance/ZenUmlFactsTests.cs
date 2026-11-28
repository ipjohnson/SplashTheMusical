namespace SplashTheMusical.Conformance;

/// <summary>
/// The ZenUML cases at L0 and L1, with each differing fact in the failure, so a change to the parser or to
/// <see cref="ZenUmlData"/> shows what it changed without a ledger rewrite.
/// </summary>
public class ZenUmlFactsTests
{
	[Test]
	public void EveryZenUmlCaseHasTheOraclesFacts()
	{
		var problems = new List<string>();
		var provider = new StmFactsProvider();
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("zenuml/", StringComparison.Ordinal)).ToList();
		Verify(() => cases.Count >= 30);
		foreach (var name in cases)
		{
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			foreach (var level in comparison.Levels.Where(l => l.Level is Level.L0 or Level.L1 && l.Outcome == Outcome.Fail))
			{
				problems.AddRange(level.Differences.Select(d => $"{name} {d.Level} {(d.Missing ? "missing" : "extra")}: {d.Line}"));
			}
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}
}
