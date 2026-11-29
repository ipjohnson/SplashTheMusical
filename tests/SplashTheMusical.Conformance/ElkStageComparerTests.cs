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

	/// <summary>The spikes, then the engine's stages: the entries of <c>stages.md</c>.</summary>
	internal static readonly ElkStageEntry[] Entries = [.. ElkStageSpikes.Entries, .. ElkEngineEntries.Entries];

	internal static readonly Lazy<List<ElkStageOutcome>> Outcomes = new(() => ElkStageComparer.Run(Corpus.Value, Entries));

	private static ElkStageCase Case() => new("", "test/case", ElkRecords.Parse(Lines, "test")[0]);

	[Test]
	public void TheCommittedStagesFileIsTheComparersScore()
	{
		var rules = ElkStageSpikes.Rules(Corpus.Value.SelectMany(c => c.Calls));
		var stages = ElkStageComparer.Render(
			Outcomes.Value,
			Entries,
			rules,
			CorpusCheck.PinnedMermaid(),
			ElkInputTests.Outcomes.Value,
			ElkInputComparer.HandDrawnCount(CorpusCheck.CorpusRoot));
		if (Environment.GetEnvironmentVariable(ElkStageComparer.WriteVariable) is { Length: > 0 })
		{
			File.WriteAllText(ElkStageComparer.FilePath, stages);
		}

		var committed = File.Exists(ElkStageComparer.FilePath) ? File.ReadAllText(ElkStageComparer.FilePath) : "";
		LineAssert.Equal(committed.Split('\n'), stages.Split('\n'), "mise run stages rewrites docs/layered-layout/stages.md");
	}

	[Test]
	public void TheSpikeSharesAreTheDesignsAppendix()
	{
		var design = File.ReadAllText(Path.Combine(CorpusCheck.RepositoryRoot, "docs", "layered-layout", "design.md"));
		var appendix = design[design.IndexOf("## Appendix: spike shares by type", StringComparison.Ordinal)..]
			.Split('\n')
			.Where(l => l.StartsWith("| S", StringComparison.Ordinal) && l.Length > 3 && char.IsAsciiDigit(l[3]))
			.ToList();
		var problems = new List<string>();
		foreach (var entry in ElkStageSpikes.Entries)
		{
			var scored = Outcomes.Value.Where(o => o.Entry == entry && o.Passed is not null).ToList();
			var cells = ElkStageComparer.Types.Select(t => ElkStageComparer.Cell([.. scored.Where(o => o.Type == t)])).Append(ElkStageComparer.Cell(scored));
			var row = $"| {entry.Stage} {entry.Name} | {string.Join(" | ", cells)} |";
			if (!appendix.Contains(row))
			{
				problems.Add(row);
			}
		}

		Verify(() => appendix.Count == ElkStageSpikes.Entries.Length);
		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}

	[Test]
	public void EveryStageMeasureHasASpike()
	{
		var missing = ElkStageComparer.Measures
			.Where(m => m.Id != ElkStageComparer.WholeEngine && !ElkStageSpikes.Entries.Any(e => e.Stage == m.Id))
			.Select(m => m.Id)
			.ToList();
		var unknown = Entries.Where(e => !ElkStageComparer.Measures.Any(m => m.Id == e.Stage)).Select(e => e.Stage).ToList();
		Verify(!missing.Any() && !unknown.Any(), $"{string.Join(' ', missing.Concat(unknown))}");
	}

	[Test]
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

		Verify(() => Corpus.Value.Count > 2000);
		Verify(!failures.Any(), $"{string.Join('\n', failures.Take(20))}");
	}

	[Test]
	public void CycleBreakingAppliesWhenAnEdgeIsReversed()
	{
		var c = Case();
		Verify(() => ElkStageComparer.CycleBreaking(c, new HashSet<string>()) == null);
		Verify(() => ElkStageComparer.CycleBreaking(c, new HashSet<string> { "AB" }) == false);
	}

	[Test]
	public void LayeringAndOrderingCompareWithElksLayers()
	{
		var c = Case();
		Verify(() => ElkStageComparer.Layering(c, [["A"], ["B", "C"]]) == true);
		Verify(() => ElkStageComparer.Layering(c, [["A", "B"], ["C"]]) == false);
		Verify(() => ElkStageComparer.Ordering(c, [["A"], ["B", "C"]]) == true);
		Verify(() => ElkStageComparer.Ordering(c, [["A"], ["C", "B"]]) == false);
	}

	[Test]
	public void PortsHoldEachEndToHalfAUnitAcross()
	{
		var c = Case();
		Verify(() => ElkStageComparer.Ports(c, new Dictionary<string, (double, double)> { ["AB"] = (30.4, 30), ["AC"] = (40, 110) }) == true);
		Verify(() => ElkStageComparer.Ports(c, new Dictionary<string, (double, double)> { ["AB"] = (30.6, 30), ["AC"] = (40, 110) }) == false);
		Verify(() => ElkStageComparer.Ports(c, new Dictionary<string, (double, double)> { ["AB"] = (30, 30) }) == false);
	}

	[Test]
	public void RoutingAndSelfLoopsCountBends()
	{
		var c = Case();
		var straight = new Dictionary<string, IReadOnlyList<(double X, double Y)>>
		{
			["AB"] = [(30, 30), (30, 70)],
			["AC"] = [(40, 30), (110, 70)],
		};
		Verify(() => ElkStageComparer.Routing(c, c.Elk.Edges) == true);
		Verify(() => ElkStageComparer.Routing(c, straight) == false);
		Verify(() => ElkStageComparer.SelfLoops(c, c.Elk.Edges) == null);
	}

	[Test]
	public void ClusterBoxesOverlapElksByTheComparersShare()
	{
		var c = Case();
		Verify(() => ElkStageComparer.Clusters(c, new Dictionary<string, LayoutBox> { ["K"] = new(82, 60, 60, 40) }) == true);
		Verify(() => ElkStageComparer.Clusters(c, new Dictionary<string, LayoutBox> { ["K"] = new(100, 60, 60, 40) }) == false);
		Verify(() => ElkStageComparer.Clusters(c, new Dictionary<string, LayoutBox>()) == false);
	}

	[Test]
	public void LabelsAndComponentsApplyOnlyWhenTheGraphHasThem()
	{
		var c = Case();
		Verify(() => ElkStageComparer.Labels(c, new Dictionary<string, LayoutBox>()) == null);
		Verify(() => ElkStageComparer.Components(c, []) == null);
		Verify(() => ElkStageComparer.Placement(c, c.Elk) == true);
	}
}
