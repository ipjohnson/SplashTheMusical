namespace SplashTheMusical.Conformance;

public class ElkStageComparerTests
{
	// A over B and C, with B left of C. C is in a cluster K. The edge A to C turns twice.
	private static readonly string[] Lines =
	[
		"layout\t1",
		"node\troot",
		"option\tnode\troot\t\telk.direction\tDOWN",
		"node\tA\troot\t40\t20",
		"node\tB\troot\t40\t20",
		"node\tK\troot",
		"node\tC\tK\t40\t20",
		"edge\tAB\troot\tA\tB",
		"edge\tAC\troot\tA\tC",
		"result",
		"place\troot\t\t0\t0\t200\t100",
		"place\tA\troot\t10\t10\t40\t20",
		"place\tB\troot\t10\t70\t40\t20",
		"place\tK\troot\t80\t60\t60\t40",
		"place\tC\tK\t10\t10\t40\t20",
		"route\tAB\troot\troot\t",
		"section\tAB\tAB_s0\t30,30\t30,70\t30,50\tA\tB",
		"route\tAC\troot\troot\t",
		"section\tAC\tAC_s0\t40,30\t110,70\t40,50 75,50 110,50\tA\tC",
	];

	internal static readonly Lazy<List<(string Case, string Type, IReadOnlyList<ElkStageCase> Calls)>> Corpus =
		new(() => [.. ElkStageComparer.Cases(CorpusCheck.CorpusRoot)]);

	/// <summary>The spikes, then the engine's stages: the entries of the stage files of <c>mise run stages</c>.</summary>
	internal static readonly ElkStageEntry[] Entries = [.. ElkStageSpikes.Entries, .. ElkEngineEntries.Entries];

	internal static readonly Lazy<List<ElkStageOutcome>> Outcomes = new(() => ElkStageComparer.Run(Corpus.Value, Entries));

	private static ElkStageCase Case() => new("", "test/case", ElkRecords.Parse(Lines, "test")[0]);

	[VerifyTest]
	[AllowNoChecks]
	public void WritesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(ElkStageComparer.WriteVariable) is not { Length: > 0 })
		{
			return;
		}

		var files = ElkStageComparer.Files(
			Corpus.Value,
			Outcomes.Value,
			Entries,
			CorpusCheck.PinnedMermaid(),
			ElkInputTests.Outcomes.Value,
			CorpusCheck.CorpusRoot);
		ElkStageComparer.Write(ElkStageComparer.Folder, files);
		Console.WriteLine($"wrote {files.Count} files to {ElkStageComparer.Folder}");
	}

	[VerifyTest]
	public void TheDesignsAppendixNamesEverySpike()
	{
		var design = File.ReadAllText(Path.Combine(CorpusCheck.RepositoryRoot, "docs", "layered-layout", "design.md"));
		var appendix = design[design.IndexOf("## Appendix: spikes", StringComparison.Ordinal)..]
			.Split('\n')
			.Where(l => l.StartsWith("| S", StringComparison.Ordinal) && l.Length > 3 && char.IsAsciiDigit(l[3]))
			.ToList();
		LineAssert.Equal(appendix, ElkStageSpikes.Entries.Select(e => $"| {e.Stage} | {e.Name} |"), "the design's appendix lists ElkStageSpikes.Entries in order");
	}

	[VerifyTest]
	public void EveryStageMeasureHasASpike()
	{
		var missing = ElkStageComparer.Measures
			.Where(m => m.Id != ElkStageComparer.WholeEngine && !ElkStageSpikes.Entries.Any(e => e.Stage == m.Id))
			.Select(m => m.Id)
			.ToList();
		var unknown = Entries.Where(e => !ElkStageComparer.Measures.Any(m => m.Id == e.Stage)).Select(e => e.Stage).ToList();
		missing.Should().BeEmpty($"{string.Join(' ', missing.Concat(unknown))}");
		unknown.Should().BeEmpty($"{string.Join(' ', missing.Concat(unknown))}");
	}

	[VerifyTest]
	public void ElksOwnResultPassesEveryMeasureThatApplies()
	{
		var failures = new List<string>();
		foreach (var (name, _, calls) in Corpus.Value)
		{
			foreach (var c in calls)
			{
				var ends = c.PortEdges.ToDictionary(p => p.Edge.Id, p => (c.Across(c.Elk.Edges[p.Edge.Id][0]), c.Across(c.Elk.Edges[p.Edge.Id][^1])), StringComparer.Ordinal);
				var results = new (string Stage, bool? Passed)[]
				{
					("S1", ElkStageComparer.CycleBreaking(c, c.ElkReversed.Where(p => p.Value).Select(p => p.Key).ToHashSet(StringComparer.Ordinal))),
					("S2", ElkStageComparer.Layering(c, c.Layers)),
					("S3", ElkStageComparer.Ordering(c, c.Layers)),
					("S4", ElkStageComparer.Ports(c, ends)),
					("S5", ElkStageComparer.Placement(c, c.Elk)),
					("S6", ElkStageComparer.Routing(c, c.Elk.Edges)),
					("S7", ElkStageComparer.SelfLoops(c, c.Elk.Edges)),
					("S8", ElkStageComparer.Labels(c, c.CentreLabels)),
					("S9", ElkStageComparer.Clusters(c, c.Elk.Boxes)),
					("S0", ElkStageComparer.Components(c, c.ElkComponents ?? [])),
					(ElkStageComparer.WholeEngine, ElkStageComparer.Whole(c, c.Elk)),
				};
				failures.AddRange(results.Where(r => r.Passed == false).Select(r => $"{name}: {r.Stage}"));
			}
		}

		Corpus.Value.Count.Should().BeGreaterThan(2000);
		failures.Should().BeEmpty($"{string.Join('\n', failures.Take(20))}");
	}

	[VerifyTest]
	public void CycleBreakingAppliesWhenAnEdgeIsReversed()
	{
		var c = Case();
		ElkStageComparer.CycleBreaking(c, new HashSet<string>()).Should().Be(null);
		ElkStageComparer.CycleBreaking(c, new HashSet<string> { "AB" }).Should().Be(false);
	}

	[VerifyTest]
	public void LayeringAndOrderingCompareWithElksLayers()
	{
		var c = Case();
		ElkStageComparer.Layering(c, [["A"], ["B", "C"]]).Should().Be(true);
		ElkStageComparer.Layering(c, [["A", "B"], ["C"]]).Should().Be(false);
		ElkStageComparer.Ordering(c, [["A"], ["B", "C"]]).Should().Be(true);
		ElkStageComparer.Ordering(c, [["A"], ["C", "B"]]).Should().Be(false);
	}

	[VerifyTest]
	public void PortsHoldEachEndToHalfAUnitAcross()
	{
		var c = Case();
		ElkStageComparer.Ports(c, new Dictionary<string, (double, double)> { ["AB"] = (30.4, 30), ["AC"] = (40, 110) }).Should().Be(true);
		ElkStageComparer.Ports(c, new Dictionary<string, (double, double)> { ["AB"] = (30.6, 30), ["AC"] = (40, 110) }).Should().Be(false);
		ElkStageComparer.Ports(c, new Dictionary<string, (double, double)> { ["AB"] = (30, 30) }).Should().Be(false);
	}

	[VerifyTest]
	public void RoutingAndSelfLoopsCountBends()
	{
		var c = Case();
		var straight = new Dictionary<string, IReadOnlyList<(double X, double Y)>>
		{
			["AB"] = [(30, 30), (30, 70)],
			["AC"] = [(40, 30), (110, 70)],
		};
		ElkStageComparer.Routing(c, c.Elk.Edges).Should().Be(true);
		ElkStageComparer.Routing(c, straight).Should().Be(false);
		ElkStageComparer.SelfLoops(c, c.Elk.Edges).Should().Be(null);
	}

	[VerifyTest]
	public void ClusterBoxesOverlapElksByTheComparersShare()
	{
		var c = Case();
		ElkStageComparer.Clusters(c, new Dictionary<string, LayoutBox> { ["K"] = new(82, 60, 60, 40) }).Should().Be(true);
		ElkStageComparer.Clusters(c, new Dictionary<string, LayoutBox> { ["K"] = new(100, 60, 60, 40) }).Should().Be(false);
		ElkStageComparer.Clusters(c, new Dictionary<string, LayoutBox>()).Should().Be(false);
	}

	[VerifyTest]
	public void LabelsAndComponentsApplyOnlyWhenTheGraphHasThem()
	{
		var c = Case();
		ElkStageComparer.Labels(c, new Dictionary<string, LayoutBox>()).Should().Be(null);
		ElkStageComparer.Components(c, []).Should().Be(null);
		ElkStageComparer.Placement(c, c.Elk).Should().Be(true);
	}
}
