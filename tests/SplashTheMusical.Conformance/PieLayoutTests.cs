namespace SplashTheMusical.Conformance;

/// <summary>
/// The pie layout against mermaid.js: a case that fails L2 is in <c>corpus/ledger/pie.txt</c> at L2 as
/// <c>by-design</c> or under an issue other than #13, which only says the type is unsupported. When
/// <c>STM_DIFF_FILE</c> is set, the count of cases that pass L2 and L3, and the L2 and L3 differences and both sides'
/// boxes of every case are written to it.
/// </summary>
public class PieLayoutTests
{
	[VerifyTest]
	public void PieCasesPassL2OrTheLedgerSaysWhy()
	{
		var problems = new List<string>();
		var ledger = Ledger.Parse("pie", "pie.txt", File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "ledger", "pie.txt")), problems);
		var explained = ledger.Entries
			.Where(e => e.Level == Level.L2 && (e.Category == LedgerCategory.ByDesign || (e.Issue is not null && e.Issue != "#13")))
			.Select(e => e.Case)
			.ToHashSet(StringComparer.Ordinal);
		var provider = new StmFactsProvider();
		var all = new List<string>();
		var cases = 0;
		var passingL2 = 0;
		var passingL3 = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "pie"))
		{
			cases++;
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			var caseName = name["pie/".Length..];
			var l2 = comparison[Level.L2];
			all.AddRange(l2.Differences.Select(d => caseName + ": " + d));
			if (l2.Outcome == Outcome.Fail)
			{
				if (!explained.Contains(caseName))
				{
					problems.Add(caseName + " fails L2 and the ledger gives no reason: " + string.Join(" | ", l2.Differences.Take(3)));
				}
			}
			else
			{
				passingL2++;
			}

			var l3 = comparison[Level.L3];
			all.AddRange(l3.Differences.Select(d => caseName + ": " + d));
			if (l3.Outcome != Outcome.Fail)
			{
				passingL3++;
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
			File.WriteAllLines(diffFile, [$"{passingL2} of {cases} pass L2, {passingL3} pass L3", .. all]);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThanOrEqualTo(60);
	}
}
