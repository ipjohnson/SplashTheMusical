namespace SplashTheMusical.Conformance;

/// <summary>The targets of the rollout steps of <c>docs/layered-layout/design.md</c> on the engine's entries.</summary>
public class ElkEngineEntriesTests
{
	private static readonly string[] FiveTypes = ["flowchart", "state", "class", "er", "requirement"];

	/// <summary>The types whose S5 boxes and canvas are held to a share and whose differences left are listed.</summary>
	private static readonly string[] PlacementTypes = ["er", "requirement", "agentflow", "usecase"];

	private const string PlacementFile = "Fixtures/elk-placement.txt";

	/// <summary>
	/// The cases of <see cref="PlacementTypes"/> whose S5 boxes and canvas differ from ELK's, the lines of
	/// <see cref="PlacementFile"/> without a leading <c>#</c> and without a space. A line with a space names the issue
	/// of the cases below it.
	/// </summary>
	private static readonly Lazy<HashSet<string>> PlacementDifferences = new(() =>
		[.. File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", PlacementFile))
			.Where(l => l.Length > 0 && l[0] != '#' && !l.Contains(' ', StringComparison.Ordinal))]);

	private static List<ElkStageOutcome> Scored(string stage) => Scored(ElkEngineEntries.Entries.First(e => e.Stage == stage));

	private static List<ElkStageOutcome> Scored(ElkStageEntry entry) =>
		[.. ElkStageComparerTests.Outcomes.Value.Where(o => o.Entry == entry && o.Passed is not null)];

	private static double Share(IReadOnlyCollection<ElkStageOutcome> outcomes) =>
		outcomes.Count == 0 ? 0 : (double)outcomes.Count(o => o.Passed == true) / outcomes.Count;

	private static string Failures(IEnumerable<ElkStageOutcome> outcomes) =>
		string.Join('\n', outcomes.Where(o => o.Passed == false).Select(o => o.Case));

	[VerifyTest]
	public void CycleBreakingReachesStepFoursTarget()
	{
		var scored = Scored("S1");
		Share(scored).Should().BeGreaterThanOrEqualTo(0.98, $"{Share(scored):P1} of {scored.Count}\n{Failures(scored)}");
	}

	[VerifyTest]
	public void LayeringOfFlatGraphsReachesStepFoursTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.99, ["state"] = 0.98, ["class"] = 0.99, ["er"] = 0.98, ["requirement"] = 0.99 };
		var flat = Scored("S2").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void OrderingOfFlatGraphsReachesStepFivesTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.95, ["state"] = 0.95, ["class"] = 0.94, ["er"] = 0.90, ["requirement"] = 0.90 };
		var flat = Scored("S3").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void PlacementOfFlatGraphsReachesStepSixsTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.90, ["state"] = 0.80, ["class"] = 0.90, ["er"] = 0.85, ["requirement"] = 0.85 };
		var flat = Scored("S5").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	/// <summary>
	/// S5 on every flowchart and state recording, flat and nested, at the 98% the size-aware compaction and edge
	/// straightening of ipjohnson/SplashTheMusical#422 reached. The cases it misses are listed under that issue.
	/// </summary>
	[VerifyTest]
	public void PlacementOfFlowchartsAndStatesHoldsItsShare()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.98, ["state"] = 0.98 };
		foreach (var (type, target) in targets)
		{
			var part = Scored("S5").Where(o => o.Type == type).ToList();
			part.Any(o => o.Nested).Should().BeTrue();
			Share(part).Should().BeGreaterThanOrEqualTo(target, $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	/// <summary>
	/// S5 on every graph of ER, requirement, agentflow and usecase, flat and nested. Agentflow and usecase are held at the
	/// shares they reached, because their misses need placement rules the design does not have yet, as
	/// <see cref="PlacementFile"/> says. Usecase's is the share #428 reached with <c>elk.portAlignment.default</c>
	/// <c>CENTER</c>.
	/// </summary>
	[VerifyTest]
	public void PlacementOfErRequirementAgentflowAndUsecaseReachesItsShare()
	{
		var targets = new Dictionary<string, double> { ["er"] = 0.98, ["requirement"] = 0.98, ["agentflow"] = 0.994, ["usecase"] = 0.962 };
		var scored = Scored("S5");
		foreach (var type in PlacementTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			part.Count.Should().BeGreaterThan(0);
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void EveryPlacementDifferenceIsListed()
	{
		var listed = PlacementDifferences.Value;
		var failed = Scored("S5").Where(o => PlacementTypes.Contains(o.Type) && o.Passed == false).Select(o => o.Case).ToHashSet(StringComparer.Ordinal);
		var unlisted = failed.Where(c => !listed.Contains(c)).Order(StringComparer.Ordinal).ToList();
		var fixedCases = listed.Where(c => !failed.Contains(c)).Order(StringComparer.Ordinal).ToList();
		unlisted.Should().BeEmpty($"not in {PlacementFile}:\n{string.Join('\n', unlisted)}");
		fixedCases.Should().BeEmpty($"in {PlacementFile} but placed as ELK places them:\n{string.Join('\n', fixedCases)}");
	}

	[VerifyTest]
	public void PortsOfFlatGraphsReachStepSevensTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.95, ["state"] = 0.85, ["class"] = 0.95, ["er"] = 0.95, ["requirement"] = 0.95 };
		var flat = Scored("S4").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void RoutingOfFlatGraphsReachesStepSevensTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.95, ["state"] = 0.85, ["class"] = 0.95, ["er"] = 0.95, ["requirement"] = 0.95 };
		var flat = Scored("S6").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void SelfLoopsOfFlatGraphsReachStepEightsTarget()
	{
		var flat = Scored("S7").Where(o => !o.Nested).ToList();
		flat.Count.Should().BeGreaterThan(0);
		Share(flat).Should().BeGreaterThanOrEqualTo(1.0, $"{Share(flat):P1} of {flat.Count}\n{Failures(flat)}");
	}

	[VerifyTest]
	public void LabelsReachStepEightsTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.85, ["state"] = 0.85, ["class"] = 0.85, ["er"] = 0.90, ["requirement"] = 0.95 };
		var scored = Scored("S8");
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void NestedGraphsReachStepNinesTargets()
	{
		var targets = new (string Stage, string Type, double Share)[]
		{
			("S2", "flowchart", 0.85), ("S2", "state", 0.80), ("S2", "class", 0.90), ("S2", "er", 0.90),
			// Flowchart is held at the share step 9 reached: ELK breaks ties inside a cluster in an order no rule of the
			// recordings gives, as docs/layered-layout/design.md records under S9.
			("S3", "flowchart", 0.73), ("S3", "state", 0.85),
			("S9", "flowchart", 0.85), ("S9", "state", 0.80), ("S9", "class", 0.95), ("S9", "er", 1.0),
		};
		foreach (var (stage, type, share) in targets)
		{
			var part = Scored(stage).Where(o => o.Nested && o.Type == type).ToList();
			part.Count.Should().BeGreaterThan(0);
			Share(part).Should().BeGreaterThanOrEqualTo(share, $"{stage} {type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void GraphsWithASeparateContainerReachStepTensTargets()
	{
		var scored = Scored(ElkEngineEntries.Separate).Where(o => FiveTypes.Contains(o.Type)).ToList();
		scored.Count.Should().BeGreaterThan(0);
		Share(scored).Should().BeGreaterThanOrEqualTo(0.80, $"{Share(scored):P1} of {scored.Count}\n{Failures(scored)}");
		foreach (var type in (string[])["flowchart", "state"])
		{
			var part = Scored("S9").Where(o => o.Nested && o.Type == type).ToList();
			part.Count.Should().BeGreaterThan(0);
			Share(part).Should().BeGreaterThanOrEqualTo(0.90, $"S9 {type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[VerifyTest]
	public void TheAssembledEngineReachesStepElevensTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.85, ["state"] = 0.75, ["class"] = 0.90, ["er"] = 0.85, ["requirement"] = 0.90 };
		var scored = Scored(ElkEngineEntries.Assembled).Where(o => FiveTypes.Contains(o.Type)).ToList();
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			part.Count.Should().BeGreaterThan(0);
			Share(part).Should().BeGreaterThanOrEqualTo(targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}

		Share(scored).Should().BeGreaterThanOrEqualTo(0.85, $"{Share(scored):P1} of {scored.Count}");
	}

	/// <summary>The engine's score on every recording, as <c>mise run baseline</c> scores it.</summary>
	private static readonly Lazy<List<CaseScore>> Baseline = new(() => ElkBaseline.Run(CorpusCheck.CorpusRoot, (graph, _, _) => ElkBaseline.Engine(graph)));

	private static string DifferencesPath =>
		Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-layers-and-bends.txt");

	private static string OrderListPath => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-order.txt");

	/// <summary>
	/// The whole engine's layers and bends on every recording, as <c>mise run baseline</c> scores them: every case that
	/// differs from ELK's is a line of <c>Fixtures/elk-layers-and-bends.txt</c> under its issue, and every listed case
	/// differs. The shares this holds are those the step "S6 bends and S2 layers as ELK gives them" reached.
	/// </summary>
	[VerifyTest]
	public void EveryLayerAndBendDifferenceIsListed()
	{
		var scores = Baseline.Value;
		var differences = scores.Where(c => !c.Score.SameLayers).Select(c => $"layers\t{c.Case}")
			.Concat(scores.Where(c => !c.Score.SameBends).Select(c => $"bends\t{c.Case}"))
			.ToHashSet(StringComparer.Ordinal);
		var listed = File.ReadLines(DifferencesPath).Where(l => l.Contains('\t', StringComparison.Ordinal)).ToHashSet(StringComparer.Ordinal);
		var problems = differences.Where(d => !listed.Contains(d)).Select(d => $"{d} differs and elk-layers-and-bends.txt does not list it")
			.Concat(listed.Where(l => !differences.Contains(l)).Select(l => $"{l} is listed and no longer differs"))
			.Order(StringComparer.Ordinal)
			.ToList();
		var shares = string.Join('\n', scores.GroupBy(c => c.Type).OrderBy(g => g.Key, StringComparer.Ordinal).Select(g =>
			$"{g.Key}: layers {g.Count(c => c.Score.SameLayers)} of {g.Count()}, bends {g.Count(c => c.Score.SameBends)} of {g.Count()}"));
		problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{shares}");
	}

	/// <summary>
	/// The "Same order" of <c>mise run baseline</c> reaches 98% over every recording, and the share the ordering step
	/// reached for each type. Flowchart, ER and requirement stay under 98% because ELK's order in the cases
	/// <c>Fixtures/elk-order.txt</c> lists first changes with <c>randomSeed</c>.
	/// </summary>
	[VerifyTest]
	public void TheEngineGivesElksOrderInTheOrderingStepsShares()
	{
		var targets = new Dictionary<string, double>
		{
			["agentflow"] = 0.99,
			["class"] = 0.99,
			["er"] = 0.965,
			["flowchart"] = 0.97,
			["requirement"] = 0.965,
			["state"] = 0.99,
			["usecase"] = 0.99,
		};
		var all = Baseline.Value;
		var total = all.Count == 0 ? 0 : (double)all.Count(c => c.Score.SameOrder) / all.Count;
		var problems = new List<string>();
		if (total < 0.98)
		{
			problems.Add($"all: {total:P1} of {all.Count}, target 98.0%");
		}

		foreach (var (type, target) in targets)
		{
			var part = Baseline.Value.Where(c => c.Type == type).ToList();
			var share = part.Count == 0 ? 0 : (double)part.Count(c => c.Score.SameOrder) / part.Count;
			if (share < target)
			{
				problems.Add($"{type}: {share:P1} of {part.Count}, target {target:P1}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	/// <summary>Every case the engine orders differently from ELK is listed in <c>Fixtures/elk-order.txt</c>, and every listed case still differs.</summary>
	[VerifyTest]
	public void EveryOrderDifferenceIsListed()
	{
		var listed = new HashSet<string>(StringComparer.Ordinal);
		foreach (var line in File.ReadLines(OrderListPath))
		{
			if (line.Length > 0 && line[0] != '#' && !line.Contains(' ', StringComparison.Ordinal))
			{
				listed.Add(line);
			}
		}

		var unlisted = new List<string>();
		var stale = new List<string>();
		foreach (var score in Baseline.Value)
		{
			var wasListed = listed.Remove(score.Case);
			if (!score.Score.SameOrder && !wasListed)
			{
				unlisted.Add($"{score.Case}: {score.Score.OrderFailure}");
			}
			else if (score.Score.SameOrder && wasListed)
			{
				stale.Add($"{score.Case} is listed and gets ELK's order");
			}
		}

		stale.AddRange(listed.Select(name => $"{name} is not a case with an ELK recording"));
		var problems = unlisted.Concat(stale).ToList();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ComponentsReachStepThreesTarget()
	{
		var scored = Scored("S0");
		scored.Count.Should().BeGreaterThan(0);
		Share(scored).Should().BeGreaterThanOrEqualTo(0.98, $"{Share(scored):P1}\n{Failures(scored)}");
	}

	[VerifyTest]
	public void GraphsWithoutEdgesReachStepThreesTarget()
	{
		var scored = Scored(ElkStageComparer.WholeEngine);
		scored.Count.Should().BeGreaterThan(0);
		Share(scored).Should().BeGreaterThanOrEqualTo(0.95, $"{Share(scored):P1}\n{Failures(scored)}");
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			Share(part).Should().BeGreaterThanOrEqualTo(0.90, $"{type}: {Share(part):P1}\n{Failures(part)}");
		}
	}
}
