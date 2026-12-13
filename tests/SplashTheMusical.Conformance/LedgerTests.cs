namespace SplashTheMusical.Conformance;

public class LedgerTests
{
	private static readonly CaseFacts Oracle = new(true, null, ["label\tA", "node\tA\tA\trect", "type\tpie"], ["box\tnode\tA\t0\t0\t10\t10"], "canvas\t0\t0\t10\t10");

	[VerifyTest]
	public void StmDiffersOnlyWhereTheCommittedLedgersListIt()
	{
		var results = StmCorpusResults.All;
		ResultsFile.WriteIfRequested(results);
		LabelReport.WriteIfRequested(results);
		if (Environment.GetEnvironmentVariable(LedgerFolder.WriteVariable) is { Length: > 0 } issue)
		{
			LedgerFolder.Write(LedgerFolder.Root, results, issue);
		}

		var ledgerProblems = LedgerFolder.Problems(LedgerFolder.Root, results);
		ledgerProblems.Should().BeEmpty($"{string.Join('\n', ledgerProblems)}");
	}

	[VerifyTest]
	public Task AnUnlistedDifferenceFails() =>
		WithFolder(async folder =>
		{
			LedgerFolder.Write(folder, [Passes("pie/a"), Fails("pie/b")], "#13");

			LineAssert.Equal(
				LedgerFolder.Problems(folder, [Fails("pie/a"), Fails("pie/b")]),
				"pie/a L0: differs from mermaid.js and pie.txt does not list it",
				"pie/a L1: differs from mermaid.js and pie.txt does not list it",
				"pie/a L2: differs from mermaid.js and pie.txt does not list it",
				"pie/a L3: differs from mermaid.js and pie.txt does not list it"
			);
		});

	[VerifyTest]
	public Task AListedDifferenceThatNoLongerOccursFails() =>
		WithFolder(async folder =>
		{
			LedgerFolder.Write(folder, [Passes("pie/a"), Fails("pie/b")], "#13");

			LineAssert.Equal(
				LedgerFolder.Problems(folder, [Passes("pie/a"), Passes("pie/b")]),
				"pie/b L0: pie.txt lists it and it no longer differs",
				"pie/b L1: pie.txt lists it and it no longer differs",
				"pie/b L2: pie.txt lists it and it no longer differs",
				"pie/b L3: pie.txt lists it and it no longer differs"
			);
		});

	[VerifyTest]
	public Task ARewriteWritesOnlyTheLedgerOfEachType() =>
		WithFolder(async folder =>
		{
			LedgerFolder.Write(folder, [Fails("pie/a"), Fails("mindmap/a")], "#13");
			var worse = new[] { Fails("pie/a"), Fails("pie/b") };

			LedgerFolder.Write(folder, worse, "#13");

			LineAssert.Equal(Directory.EnumerateFiles(folder).Select(f => Path.GetFileName(f)).Order(StringComparer.Ordinal), "pie.txt");
			var ledgerProblems = LedgerFolder.Problems(folder, worse);
			ledgerProblems.Should().BeEmpty($"{string.Join('\n', ledgerProblems)}");
		});

	[VerifyTest]
	public Task ARewriteKeepsTheCategoryOfAListedDifference() =>
		WithFolder(async folder =>
		{
			File.WriteAllText(Path.Combine(folder, "pie.txt"), "out-of-scope\na\tL0\nby-design\na\tL1\nbug owner/repo#7\na\tL2\n");

			LedgerFolder.Write(folder, [Fails("pie/a"), Fails("pie/b")], "#13");

			LineAssert.Equal(
				File.ReadAllLines(Path.Combine(folder, "pie.txt")),
				"# The parity ledger of pie. corpus/ledger/README.md describes it.",
				"bug #13",
				"a\tL3",
				"b\tL0",
				"b\tL1",
				"b\tL2",
				"b\tL3",
				"bug owner/repo#7",
				"a\tL2",
				"by-design",
				"a\tL1",
				"out-of-scope",
				"a\tL0"
			);
		});

	[VerifyTest]
	public Task ARewriteKeepsTheCommentsOfACategoryThatStillHasEntries() =>
		WithFolder(async folder =>
		{
			File.WriteAllText(
				Path.Combine(folder, "pie.txt"),
				"# The parity ledger of pie. corpus/ledger/README.md describes it.\nbug #7\n# Why a fails.\na\tL0\n# Also a.\na\tL1\nby-design\n# Gone with b.\nb\tL0\n"
			);
			var results = new[] { Fails("pie/a"), Passes("pie/b") };

			LedgerFolder.Write(folder, results, "#13");

			LineAssert.Equal(
				File.ReadAllLines(Path.Combine(folder, "pie.txt")),
				"# The parity ledger of pie. corpus/ledger/README.md describes it.",
				"bug #13",
				"a\tL2",
				"a\tL3",
				"bug #7",
				"# Why a fails.",
				"# Also a.",
				"a\tL0",
				"a\tL1"
			);
			var ledgerProblems = LedgerFolder.Problems(folder, results);
			ledgerProblems.Should().BeEmpty($"{string.Join('\n', ledgerProblems)}");
		});

	[VerifyTest]
	public void AMalformedLedgerIsReported()
	{
		var problems = new List<string>();
		var lines = new[] { "a\tL0", "bug", "bug 13", "bug #13", "a\tL4", "a\tL1", "a\tL1", "wontfix" };

		var ledger = Ledger.Parse("pie", "pie.txt", lines, problems);

		ledger.Entries.Count().Should().Be(1);
		ledger.Entries[0].Should().Be(new LedgerEntry("a", Level.L1, LedgerCategory.Bug, "#13"));
		LineAssert.Equal(
			problems,
			"pie.txt:1: a is not under a category",
			"pie.txt:2: bug is not by-design, out-of-scope or bug with an issue such as #13",
			"pie.txt:3: bug 13 is not by-design, out-of-scope or bug with an issue such as #13",
			"pie.txt:5: L4 is not L0, L1, L2 or L3",
			"pie.txt:7: a L1 is listed twice",
			"pie.txt:8: wontfix is not by-design, out-of-scope or bug with an issue such as #13"
		);
	}

	private static CaseComparison Passes(string name) => Comparer.Compare(name, Oracle, Oracle);

	private static CaseComparison Fails(string name) => Comparer.Compare(name, Oracle, CaseFacts.Refused("no"));

	private static async Task WithFolder(Func<string, Task> test)
	{
		var folder = Directory.CreateTempSubdirectory("stm-ledger-").FullName;
		try
		{
			await test(folder);
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}
}
