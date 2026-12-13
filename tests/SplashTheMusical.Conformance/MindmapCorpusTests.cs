namespace SplashTheMusical.Conformance;

/// <summary>
/// The mindmap layout and renderer against mermaid.js: a case that fails L2 or L3 is in <c>corpus/ledger/mindmap.txt</c>
/// at that level as <c>by-design</c> or under an issue other than #13, which only says the type is unsupported. When
/// <c>STM_DIFF_FILE</c> is set, the count of cases that pass L2 and L3, and the L2 and L3 differences and both sides'
/// boxes of every case are written to it.
/// </summary>
public class MindmapCorpusTests
{
	[VerifyTest]
	public void MindmapCasesPassL2AndL3OrTheLedgerSaysWhy()
	{
		var problems = new List<string>();
		var ledger = Ledger.Parse("mindmap", "mindmap.txt", File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "ledger", "mindmap.txt")), problems);
		var explained = ledger.Entries
			.Where(e => e.Category == LedgerCategory.ByDesign || (e.Issue is not null && e.Issue != "#13"))
			.Select(e => (e.Case, e.Level))
			.ToHashSet();
		var provider = new StmFactsProvider();
		var all = new List<string>();
		var cases = 0;
		var passing = new Dictionary<Level, int> { [Level.L2] = 0, [Level.L3] = 0 };
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "mindmap"))
		{
			cases++;
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			var caseName = name["mindmap/".Length..];
			foreach (var level in (Level[])[Level.L2, Level.L3])
			{
				var result = comparison[level];
				all.AddRange(result.Differences.Select(d => caseName + ": " + d));
				if (result.Outcome != Outcome.Fail)
				{
					passing[level]++;
				}
				else if (!explained.Contains((caseName, level)))
				{
					problems.Add($"{caseName} fails {level} and the ledger gives no reason: {string.Join(" | ", result.Differences.Take(3))}");
				}
			}

			var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			if (!oracle.Accepted)
			{
				continue;
			}

			var facts = provider.Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
			all.AddRange(oracle.Boxes.Order(StringComparer.Ordinal).Select(b => caseName + ": mermaid " + b));
			all.AddRange(facts.Boxes.Order(StringComparer.Ordinal).Select(b => caseName + ": stm     " + b));
			all.Add(caseName + ": mermaid " + oracle.Canvas + " | stm " + facts.Canvas);
		}

		var diffFile = Environment.GetEnvironmentVariable("STM_DIFF_FILE");
		if (!string.IsNullOrEmpty(diffFile))
		{
			File.WriteAllLines(diffFile, [$"{passing[Level.L2]} of {cases} pass L2, {passing[Level.L3]} pass L3", .. all]);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThan(0);
	}
}
