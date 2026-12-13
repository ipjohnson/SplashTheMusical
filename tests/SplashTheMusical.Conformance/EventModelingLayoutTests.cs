namespace SplashTheMusical.Conformance;

/// <summary>
/// The event modeling layout against mermaid.js: a case that fails L1, L2 or L3 is in
/// <c>corpus/ledger/eventmodeling.txt</c> at that level as <c>by-design</c> or under an issue other than #13, which only
/// says the type is unsupported. When <c>STM_DIFF_FILE</c> is set, the count of cases that pass each level, and the
/// differences and both sides' boxes of every case are written to it.
/// </summary>
public class EventModelingLayoutTests
{
	private static readonly Level[] Levels = [Level.L1, Level.L2, Level.L3];

	[VerifyTest]
	public void EventModelingCasesMatchOrTheLedgerSaysWhy()
	{
		var problems = new List<string>();
		var ledger = Ledger.Parse("eventmodeling", "eventmodeling.txt", File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "ledger", "eventmodeling.txt")), problems);
		var explained = ledger.Entries
			.Where(e => e.Category == LedgerCategory.ByDesign || (e.Issue is not null && e.Issue != "#13"))
			.Select(e => (e.Case, e.Level))
			.ToHashSet();
		var provider = new StmFactsProvider();
		var all = new List<string>();
		var passing = new int[Levels.Length];
		var cases = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "eventmodeling"))
		{
			cases++;
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			var caseName = name["eventmodeling/".Length..];
			for (var i = 0; i < Levels.Length; i++)
			{
				var result = comparison[Levels[i]];
				all.AddRange(result.Differences.Select(d => $"{caseName}: {Levels[i]} {d}"));
				if (result.Outcome != Outcome.Fail)
				{
					passing[i]++;
				}
				else if (!explained.Contains((caseName, Levels[i])))
				{
					problems.Add($"{caseName} fails {Levels[i]} and the ledger gives no reason: {string.Join(" | ", result.Differences.Take(3))}");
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
			File.WriteAllLines(diffFile, [$"{cases} cases, {passing[0]} pass L1, {passing[1]} pass L2, {passing[2]} pass L3", .. all]);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThan(0);
	}
}
