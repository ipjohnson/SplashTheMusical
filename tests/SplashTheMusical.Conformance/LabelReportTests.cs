using System.Text.Json;

namespace SplashTheMusical.Conformance;

public class LabelReportTests
{
	private static CaseFacts Facts(params string[] facts) => new(true, null, ["type\ttest", .. facts], [], "canvas\t0\t0\t10\t10");

	[VerifyTest]
	public void AClassTextThatReadsDifferentlyPairsMermaidsTextWithStms()
	{
		var result = Comparer.Compare(
			"class/a",
			Facts("class\tLedger\tLedger", "attribute\tLedger\t<", "method\tLedger\t+run()"),
			Facts("class\tLedger\tLedger", "attribute\tLedger\t<<interface", "method\tLedger\t+run()")
		);

		VerifyEquivalent(LabelReport.Differences(result), new[] { new LabelDifference(Level.L1, "attribute Ledger", "<", "<<interface") });
	}

	[VerifyTest]
	public void ANodeThatDiffersOnlyInShapeHasNoLabelDifferenceAndAMissingEdgeLabelPairsWithNothing()
	{
		var result = Comparer.Compare(
			"flowchart/a",
			Facts("node\tA\tStart\trect", "node\tB\tEnd\trect", "edge\tA\tB\tnone\tarrow\tsolid\tgo", "direction\tTB"),
			Facts("node\tA\tStart\tround", "node\tB\tEnd\trect", "edge\tA\tB\tnone\tarrow\tsolid", "direction\tLR")
		);

		VerifyEquivalent(LabelReport.Differences(result), new[] { new LabelDifference(Level.L1, "edge A B", "go", "") });
	}

	[VerifyTest]
	public void AnUnlabelledGroupWhoseIdDiffersHasNoLabelDifference()
	{
		var result = Comparer.Compare(
			"state/a",
			Facts("group\tdivider-id-2\t\tA", "edge\t[*]start@divider-id-2\tA\tnone\tarrow\tsolid"),
			Facts("group\tdivider-id-3\t\tA", "edge\t[*]start@divider-id-3\tA\tnone\tarrow\tsolid")
		);

		LabelReport.Differences(result).Should().BeEmpty();
	}

	[VerifyTest]
	public void LabelLinesPairByTheLongestCommonPrefixAndAnUnpairedOneHasNull()
	{
		var result = Comparer.Compare(
			"pie/a",
			Facts("label\tDogs", "label\tCats", "label\tBirds"),
			Facts("label\tCats [3]", "label\tDogs [2]", "label\tBirds")
		);
		var unpaired = Comparer.Compare("pie/b", Facts("label\tDogs"), Facts());

		VerifyEquivalent(
			LabelReport.Differences(result),
			new[] { new LabelDifference(Level.L2, "label", "Cats", "Cats [3]"), new LabelDifference(Level.L2, "label", "Dogs", "Dogs [2]") }
		);
		VerifyEquivalent(LabelReport.Differences(unpaired), new[] { new LabelDifference(Level.L2, "label", "Dogs", null) });
	}

	[VerifyTest]
	public void AGeneratedCommitIdIsLeftOut()
	{
		var result = Comparer.Compare("git/a", Facts("label\tmain", "label\t0-1a2b3c4"), Facts("label\tmain", "label\t0-0000000"));

		LabelReport.Differences(result).Should().BeEmpty();
	}

	[VerifyTest]
	public void TheJsonListsOnlyCasesWithLabelDifferencesWithTheirLedgerEntries()
	{
		var results = new[]
		{
			Comparer.Compare("pie/same", Facts("label\tA"), Facts("label\tA")),
			Comparer.Compare("pie/unlisted", Facts("label\tA"), Facts("label\tB")),
			Comparer.Compare("class\\listed", Facts("attribute\tLedger\t<"), Facts("attribute\tLedger\t<<interface")),
		};
		var ledgers = new[]
		{
			new Ledger(
				"class",
				[new LedgerEntry("listed", Level.L1, LedgerCategory.Bug, "#349")],
				new Dictionary<LedgerGroup, IReadOnlyList<string>> { [new LedgerGroup(LedgerCategory.Bug, "#349")] = ["# A stereotype that is not", "# closed."] }
			),
		};

		using var json = JsonDocument.Parse(LabelReport.Json(results, ledgers));

		LineAssert.Equal(json.RootElement.EnumerateObject().Select(p => p.Name), "class/listed", "pie/unlisted");
		var listed = Single(json.RootElement.GetProperty("class/listed").EnumerateArray().ToList());
		listed.GetProperty("level").GetString().Should().Be("L1");
		listed.GetProperty("fact").GetString().Should().Be("attribute Ledger");
		listed.GetProperty("oracle").GetString().Should().Be("<");
		listed.GetProperty("stm").GetString().Should().Be("<<interface");
		listed.GetProperty("ledger").GetProperty("category").GetString().Should().Be("bug");
		listed.GetProperty("ledger").GetProperty("issue").GetString().Should().Be("#349");
		listed.GetProperty("ledger").GetProperty("comment").GetString().Should().Be("A stereotype that is not closed.");
		var unlisted = Single(json.RootElement.GetProperty("pie/unlisted").EnumerateArray().ToList());
		unlisted.GetProperty("ledger").ValueKind.Should().Be(JsonValueKind.Null);
	}
}
