using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The order of <see cref="LayerSweepCrossingMinimizer"/> on every flat recorded ELK call that ELK Layered lays out,
/// third-party cases included, against the order <c>BKNodePlacer</c> logs. The driver of <see cref="ElkLayered"/> lays
/// the call out from its input up to P3, which gives ELK's layers, and every layer must then hold ELK's nodes in ELK's
/// order. The flat cases of #418, whose order changes with <c>randomSeed</c>, must also follow ELK at the seeds 2 to 9
/// of <c>Fixtures/elk-seeds</c>, which <c>mise run elk-seeds</c> writes with <c>elk-probe.mjs --option randomSeed=N</c>.
/// </summary>
/// <remarks>
/// The log names a dummy by its type and its index in its layer. Between P3 and <c>BKNodePlacer</c> only
/// <c>LabelDummySwitcher</c> moves nodes on a flat call: it swaps a label dummy with a long-edge dummy of the same edge.
/// So on a call whose log runs it, a dummy of either type matches a dummy of either type. The test reads no lines of
/// <c>Fixtures/rrk-exact.txt</c>, and fails on any call whose order differs.
/// </remarks>
public sealed class RrkOrderTests
{
	private const int MaxReported = 20;

	private static readonly int[] Seeds = [2, 3, 4, 5, 6, 7, 8, 9];

	[Test]
	public void EveryLayerOfEveryFlatCallIsInElksOrder()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var flat = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!IsFlat(call))
				continue;
			flat++;
			if (Difference(call, logs.GetValueOrDefault((name, record.Number))) is { } difference)
				problems.Add($"{name} layout {record.Number}: {difference}");
		}

		flat.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {flat} flat calls differ");
	}

	[Test]
	public void TheFlatCasesOf418FollowElkAtSeeds2To9()
	{
		var records = RrkCall.Records().ToLookup(r => r.Name);
		var problems = new List<string>();
		var calls = 0;
		HashSet<string>? cases = null;
		foreach (var seed in Seeds)
		{
			var logs = ElkLogs.Read(Path.Combine(SeedsFolder, $"{seed}.txt"));
			var named = logs.Select(l => l.Case).ToHashSet(StringComparer.Ordinal);
			cases ??= named;
			named.SetEquals(cases).Should().BeTrue($"seed {seed} holds other cases than seed {Seeds[0]}");
			foreach (var log in logs)
			{
				var record = records[log.Case].Single(r => r.Record.Number == log.Number).Record;
				var call = new RrkCall(record) { RandomSeed = seed };
				IsFlat(call).Should().BeTrue($"{log.Case} is not flat");
				calls++;
				if (Difference(call, log) is { } difference)
					problems.Add($"{log.Case} layout {log.Number} at seed {seed}: {difference}");
			}
		}

		calls.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {calls} calls differ");
	}

	private static string SeedsFolder => Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", "Fixtures", "elk-seeds");

	private static bool IsFlat(RrkCall call)
	{
		if (call.Input.Root.Children.Any(n => n.Children.Count > 0))
			return false;
		var graph = call.Fill();
		return graph.LayoutRuns() == 1 && graph.IsLayered(graph.Run(0));
	}

	/// <summary>Lays the call out up to P3 and returns the first layer that differs from the log's order, or null.</summary>
	private static string? Difference(RrkCall call, ElkLog? log)
	{
		var rootId = call.Input.Root.Id;
		var placement = log?.Tasks.Select(t => t.Placement).FirstOrDefault(p => p is not null && p.Graph == rootId && p.IsSplit);
		if (log is null || placement is null)
			return "the log has no layers of BKNodePlacer";
		var switched = log.Tasks.Any(t => t.Name == "Label dummy switching");
		string? difference = null;
		call.Drive(LayoutProcessor.LayerSweepCrossingMinimizer, (_, top) =>
		{
			var model = call.Scratch.Model;
			var lists = model.Lists;
			var layers = model.Layers(top);
			if (lists.Count(layers) != placement.Order.Count)
			{
				difference = $"{lists.Count(layers)} layers, not {placement.Order.Count}";
				return;
			}

			for (var l = 0; l < lists.Count(layers) && difference is null; l++)
			{
				var nodes = model.LayerNodes(lists.Get(layers, l));
				var own = Enumerable.Range(0, lists.Count(nodes)).Select(i => Name(call, lists.Get(nodes, i), switched)).ToList();
				var logged = placement.Order[l].Select(n => n.Id ?? Dummy(n.DummyType!, switched)).ToList();
				if (!own.SequenceEqual(logged))
					difference = $"layer {l} is [{string.Join(' ', own)}], not [{string.Join(' ', logged)}]";
			}
		});
		return difference;
	}

	private static string Name(RrkCall call, int node, bool switched)
	{
		var model = call.Scratch.Model;
		return model.TypeOf(node) switch
		{
			NodeType.Normal => call.Nodes[model.NodeOrigin(node)].Id,
			NodeType.LongEdge => Dummy("long_edge", switched),
			NodeType.Label => Dummy("label", switched),
			var other => $"({other})",
		};
	}

	private static string Dummy(string type, bool switched) =>
		switched && type is "long_edge" or "label" ? "(dummy)" : $"({type})";
}
