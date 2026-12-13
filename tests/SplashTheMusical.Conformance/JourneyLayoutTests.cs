namespace SplashTheMusical.Conformance;

/// <summary>
/// The user journey layout against mermaid.js: every accepted case passes L2 and L3. When <c>STM_DIFF_FILE</c> is set,
/// the L2 and L3 differences and both sides' boxes and canvases of every case are written to it.
/// </summary>
public class JourneyLayoutTests
{
	[VerifyTest]
	public void JourneyCasesPassL2AndL3()
	{
		var provider = new StmFactsProvider();
		var problems = new List<string>();
		var all = new List<string>();
		var listed = LedgerFolder.ListedThirdParty();
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "user-journey" && !listed.Lists(n)))
		{
			var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, provider);
			var caseName = name["user-journey/".Length..];
			foreach (var level in new[] { Level.L2, Level.L3 })
			{
				var result = comparison[level];
				all.AddRange(result.Differences.Select(d => caseName + ": " + d));
				if (result.Outcome == Outcome.Fail)
				{
					problems.Add($"{caseName} fails {level}: {string.Join(" | ", result.Differences.Take(3))}");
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
			File.WriteAllLines(diffFile, all);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}
}
