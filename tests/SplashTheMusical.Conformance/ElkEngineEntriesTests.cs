namespace SplashTheMusical.Conformance;

/// <summary>The targets of the rollout steps of <c>docs/layered-layout/design.md</c> on the engine's entries.</summary>
public class ElkEngineEntriesTests
{
	private static readonly string[] FiveTypes = ["flowchart", "state", "class", "er", "requirement"];

	private static List<ElkStageOutcome> Scored(string stage) => Scored(ElkEngineEntries.Entries.First(e => e.Stage == stage));

	private static List<ElkStageOutcome> Scored(ElkStageEntry entry) =>
		[.. ElkStageComparerTests.Outcomes.Value.Where(o => o.Entry == entry && o.Passed is not null)];

	private static double Share(IReadOnlyCollection<ElkStageOutcome> outcomes) =>
		outcomes.Count == 0 ? 0 : (double)outcomes.Count(o => o.Passed == true) / outcomes.Count;

	private static string Failures(IEnumerable<ElkStageOutcome> outcomes) =>
		string.Join('\n', outcomes.Where(o => o.Passed == false).Select(o => o.Case));

	[Test]
	public void CycleBreakingReachesStepFoursTarget()
	{
		var scored = Scored("S1");
		Verify(Share(scored) >= 0.98, $"{Share(scored):P1} of {scored.Count}\n{Failures(scored)}");
	}

	[Test]
	public void LayeringOfFlatGraphsReachesStepFoursTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.99, ["state"] = 0.98, ["class"] = 0.99, ["er"] = 0.98, ["requirement"] = 0.99 };
		var flat = Scored("S2").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void OrderingOfFlatGraphsReachesStepFivesTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.95, ["state"] = 0.95, ["class"] = 0.94, ["er"] = 0.90, ["requirement"] = 0.90 };
		var flat = Scored("S3").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void PlacementOfFlatGraphsReachesStepSixsTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.90, ["state"] = 0.80, ["class"] = 0.90, ["er"] = 0.85, ["requirement"] = 0.85 };
		var flat = Scored("S5").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void PortsOfFlatGraphsReachStepSevensTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.95, ["state"] = 0.85, ["class"] = 0.95, ["er"] = 0.95, ["requirement"] = 0.95 };
		var flat = Scored("S4").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void RoutingOfFlatGraphsReachesStepSevensTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.95, ["state"] = 0.85, ["class"] = 0.95, ["er"] = 0.95, ["requirement"] = 0.95 };
		var flat = Scored("S6").Where(o => !o.Nested).ToList();
		foreach (var type in FiveTypes)
		{
			var part = flat.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void SelfLoopsOfFlatGraphsReachStepEightsTarget()
	{
		var flat = Scored("S7").Where(o => !o.Nested).ToList();
		Verify(() => flat.Count > 0);
		Verify(Share(flat) >= 1.0, $"{Share(flat):P1} of {flat.Count}\n{Failures(flat)}");
	}

	[Test]
	public void LabelsReachStepEightsTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.85, ["state"] = 0.85, ["class"] = 0.85, ["er"] = 0.90, ["requirement"] = 0.95 };
		var scored = Scored("S8");
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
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
			Verify(() => part.Count > 0);
			Verify(Share(part) >= share, $"{stage} {type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void GraphsWithASeparateContainerReachStepTensTargets()
	{
		var scored = Scored(ElkEngineEntries.Separate).Where(o => FiveTypes.Contains(o.Type)).ToList();
		Verify(() => scored.Count > 0);
		Verify(Share(scored) >= 0.80, $"{Share(scored):P1} of {scored.Count}\n{Failures(scored)}");
		foreach (var type in (string[])["flowchart", "state"])
		{
			var part = Scored("S9").Where(o => o.Nested && o.Type == type).ToList();
			Verify(() => part.Count > 0);
			Verify(Share(part) >= 0.90, $"S9 {type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}
	}

	[Test]
	public void TheAssembledEngineReachesStepElevensTargets()
	{
		var targets = new Dictionary<string, double> { ["flowchart"] = 0.85, ["state"] = 0.75, ["class"] = 0.90, ["er"] = 0.85, ["requirement"] = 0.90 };
		var scored = Scored(ElkEngineEntries.Assembled).Where(o => FiveTypes.Contains(o.Type)).ToList();
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			Verify(() => part.Count > 0);
			Verify(Share(part) >= targets[type], $"{type}: {Share(part):P1} of {part.Count}\n{Failures(part)}");
		}

		Verify(Share(scored) >= 0.85, $"{Share(scored):P1} of {scored.Count}");
	}

	/// <summary>The engine's score on every recording, as <c>mise run baseline</c> scores it.</summary>
	private static readonly Lazy<List<CaseScore>> Baseline = new(() => ElkBaseline.Run(CorpusCheck.CorpusRoot, (graph, _, _) => ElkBaseline.Engine(graph)));

	private static string OrderListPath => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-order.txt");

	/// <summary>
	/// The "Same order" of <c>mise run baseline</c> reaches the share the ordering step reached for each type. Flowchart,
	/// ER and requirement stay under 99% because ELK's order in the cases <c>Fixtures/elk-order.txt</c> lists first
	/// changes with <c>randomSeed</c>.
	/// </summary>
	[Test]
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
		var problems = new List<string>();
		foreach (var (type, target) in targets)
		{
			var part = Baseline.Value.Where(c => c.Type == type).ToList();
			var share = part.Count == 0 ? 0 : (double)part.Count(c => c.Score.SameOrder) / part.Count;
			if (share < target)
			{
				problems.Add($"{type}: {share:P1} of {part.Count}, target {target:P1}");
			}
		}

		Verify(!problems.Any(), $"{string.Join('\n', problems)}");
	}

	/// <summary>Every case the engine orders differently from ELK is listed in <c>Fixtures/elk-order.txt</c>, and every listed case still differs.</summary>
	[Test]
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
		Verify(!unlisted.Any(), $"{string.Join('\n', unlisted)}");
		Verify(!stale.Any(), $"{string.Join('\n', stale)}");
	}

	[Test]
	public void ComponentsReachStepThreesTarget()
	{
		var scored = Scored("S0");
		Verify(() => scored.Count > 0);
		Verify(Share(scored) >= 0.98, $"{Share(scored):P1}\n{Failures(scored)}");
	}

	[Test]
	public void GraphsWithoutEdgesReachStepThreesTarget()
	{
		var scored = Scored(ElkStageComparer.WholeEngine);
		Verify(() => scored.Count > 0);
		Verify(Share(scored) >= 0.95, $"{Share(scored):P1}\n{Failures(scored)}");
		foreach (var type in FiveTypes)
		{
			var part = scored.Where(o => o.Type == type).ToList();
			Verify(Share(part) >= 0.90, $"{type}: {Share(part):P1}\n{Failures(part)}");
		}
	}
}
