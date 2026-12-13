namespace SplashTheMusical.Conformance;

/// <summary>
/// The treemap layout against mermaid.js: a case that fails L2 is in <c>corpus/ledger/treemap.txt</c> at L2 as
/// <c>by-design</c> or under an issue other than #13, which only says the type is unsupported. When
/// <c>STM_DIFF_FILE</c> is set, the count of cases that pass L1, L2 and L3, and the differences and both sides' boxes
/// of every case are written to it.
/// </summary>
public class TreemapLayoutTests
{
	[VerifyTest]
	public void TreemapCasesPassL2OrTheLedgerSaysWhy()
	{
		var problems = new List<string>();
		var ledger = Ledger.Parse("treemap", "treemap.txt", File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "ledger", "treemap.txt")), problems);
		var explained = ledger.Entries
			.Where(e => e.Level == Level.L2 && (e.Category == LedgerCategory.ByDesign || (e.Issue is not null && e.Issue != "#13")))
			.Select(e => e.Case)
			.ToHashSet(StringComparer.Ordinal);
		var provider = new StmFactsProvider();
		var all = new List<string>();
		var cases = 0;
		var passing = new int[3];
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "treemap"))
		{
			cases++;
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			var caseName = name["treemap/".Length..];
			Level[] levels = [Level.L1, Level.L2, Level.L3];
			for (var i = 0; i < levels.Length; i++)
			{
				var result = comparison[levels[i]];
				all.AddRange(result.Differences.Select(d => caseName + ": " + levels[i] + " " + d));
				if (result.Outcome != Outcome.Fail)
				{
					passing[i]++;
				}
				else if (levels[i] == Level.L2 && !explained.Contains(caseName))
				{
					problems.Add(caseName + " fails L2 and the ledger gives no reason: " + string.Join(" | ", result.Differences.Take(3)));
				}
			}

			var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			var facts = provider.Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
			all.AddRange(oracle.Boxes.Order(StringComparer.Ordinal).Select(b => caseName + ": mermaid " + b));
			all.AddRange(facts.Boxes.Order(StringComparer.Ordinal).Select(b => caseName + ": stm     " + b));
			all.Add(caseName + ": mermaid " + oracle.Canvas + " | stm " + facts.Canvas);
		}

		var diffFile = Environment.GetEnvironmentVariable("STM_DIFF_FILE");
		if (!string.IsNullOrEmpty(diffFile))
		{
			File.WriteAllLines(diffFile, [$"{passing[0]} of {cases} pass L1, {passing[1]} pass L2, {passing[2]} pass L3", .. all]);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThanOrEqualTo(50);
	}
}
