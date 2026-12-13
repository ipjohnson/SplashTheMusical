namespace SplashTheMusical.Conformance;

/// <summary>
/// The ZenUML layout against mermaid.js: every case passes L2 or is in <c>corpus/ledger/zenuml.txt</c> at L2 under an
/// issue, and a case that fails L3 is in
/// <c>corpus/ledger/zenuml.txt</c> at L3 under an issue other than #13, which only says the type is unsupported. When
/// <c>STM_DIFF_FILE</c> is set, the count of cases that pass L3, the L2 and L3 differences of every case, and both
/// sides' boxes of each case that fails L3 are written to it.
/// </summary>
public class ZenUmlLayoutTests
{
	[VerifyTest]
	public void ZenUmlCasesPassL2AndListTheirL3Differences()
	{
		var problems = new List<string>();
		var ledger = Ledger.Parse("zenuml", "zenuml.txt", File.ReadAllLines(Path.Combine(CorpusCheck.CorpusRoot, "ledger", "zenuml.txt")), problems);
		var listed = ledger.Entries.Where(e => e.Level == Level.L3).ToDictionary(e => e.Case, e => e.Issue, StringComparer.Ordinal);
		var listedAtL2 = LedgerFolder.ListedBugs(Level.L2);
		var provider = new StmFactsProvider();
		var all = new List<string>();
		var cases = 0;
		var passing = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "zenuml"))
		{
			cases++;
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			var caseName = name["zenuml/".Length..];
			all.AddRange(comparison[Level.L2].Differences.Select(d => caseName + ": " + d));
			if (comparison[Level.L2].Outcome == Outcome.Fail && !listedAtL2.Lists(name))
			{
				problems.Add(caseName + " fails L2: " + string.Join(" | ", comparison[Level.L2].Differences.Take(3)));
			}

			var l3 = comparison[Level.L3];
			all.AddRange(l3.Differences.Select(d => caseName + ": " + d));
			if (l3.Outcome != Outcome.Fail)
			{
				passing++;
				continue;
			}

			var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			var facts = provider.Facts(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
			all.AddRange(oracle.Boxes.Order(StringComparer.Ordinal).Select(b => caseName + ": mermaid " + b));
			all.AddRange(facts.Boxes.Order(StringComparer.Ordinal).Select(b => caseName + ": stm     " + b));
			all.Add(caseName + ": mermaid " + oracle.Canvas + " | stm " + facts.Canvas);
			if (!listed.TryGetValue(caseName, out var issue) || issue is null || issue == "#13")
			{
				problems.Add(caseName + " fails L3 and the ledger names no issue for it: " + string.Join(" | ", l3.Differences.Take(3)));
			}
		}

		var diffFile = Environment.GetEnvironmentVariable("STM_DIFF_FILE");
		if (!string.IsNullOrEmpty(diffFile))
		{
			File.WriteAllLines(diffFile, [$"{passing} of {cases} pass L3", .. all]);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThanOrEqualTo(30);
	}
}
