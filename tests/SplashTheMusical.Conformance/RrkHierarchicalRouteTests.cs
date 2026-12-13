using System.Globalization;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The new engine on every recorded nested ELK call without a separate run, laid out whole by the driver of
/// <see cref="ElkLayered"/> with <see cref="HierarchicalPortOrthogonalEdgeRouter"/> after P5, at ELK's order. The export
/// must equal the recording in every number, the measure "Same numbers", on at least 95% of the calls with ELK's order,
/// and every other such call is listed in <c>rrk-exact.txt</c> under the issue of its cause.
/// </summary>
/// <remarks>
/// P3 does not sweep into nested graphs yet, so a call has ELK's order where every graph holds the nodes ELK logs when
/// <see cref="BKNodePlacer"/> reads them, in ELK's order, a dummy by its type and its index in its layer. The calls
/// where P3's order is not yet ELK's are not scored: they wait for P3 to sweep into nested graphs (#725). ELK logs no
/// port list of a nested graph, so <see cref="RrkHeldPortOrder"/> holds each node's free ports at the order of the
/// recording after P3, which ELK's P3 sets.
/// </remarks>
public sealed class RrkHierarchicalRouteTests
{
	private const int MaxReported = 20;

	/// <summary>The share of the calls with ELK's order that must have ELK's numbers, the target of the rollout's row 23.</summary>
	private const double Target = 0.95;

	private const string ExactFile = "Fixtures/rrk-exact.txt";

	/// <summary>The issue line of <see cref="ExactFile"/> whose cases this test reads.</summary>
	private const string IssueLine = "bug #725, RrkHierarchicalRouteTests: ";

	/// <summary>The three nested calls of #590, with an edge into a note's container.</summary>
	private static readonly string[] NoteCalls =
	[
		"state/e2e-state-diagram-pr-check-should-render-a-state-with-a-note-together-with-another-state",
		"state/e2e-state-diagram-v2-nightly-check-elk-elk-notes-keep-their-layout",
		"state/e2e-state-diagram-v2-nightly-check-v2-should-render-a-state-with-a-note-together-with-another-state",
	];

	[Test]
	public void EveryNestedCallWithElksOrderHasElksNumbersButTheListedOnes()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var differing = new HashSet<string>(StringComparer.Ordinal);
		var calls = 0;
		var scored = 0;
		var held = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!RrkNestedTests.IsNestedWithoutSeparateRuns(call))
				continue;
			calls++;
			var (ordered, hold) = DriveAtElksOrder(call, logs[(name, record.Number)]);
			if (!ordered)
				continue;
			scored++;
			held += hold.Changed > 0 ? 1 : 0;
			if (RrkImportTests.FirstDifference(call.Export(), call.Recorded) is { } difference)
			{
				differing.Add(name);
				problems.Add($"{name} layout {record.Number}: {difference}");
			}
		}

		var listed = ListedCases();
		var unlisted = problems.Where(p => !listed.Contains(p[..p.IndexOf(' ', StringComparison.Ordinal)])).ToList();
		unlisted.AddRange(listed.Except(differing).Order(StringComparer.Ordinal).Select(c => $"{c} is listed in {ExactFile} and has ELK's numbers: remove it"));

		scored.Should().BeGreaterThan(0);
		held.Should().BeGreaterThan(0, "a scored call has a node whose free ports P3 leaves off ELK's order");
		unlisted.Should().BeEmpty($"{string.Join('\n', unlisted.Take(MaxReported))}\n{problems.Count} of {scored} nested calls with ELK's order miss ELK's numbers, {calls - scored} of {calls} not scored");
		(scored - problems.Count).Should().BeGreaterThanOrEqualTo((int)Math.Ceiling(Target * scored), $"{problems.Count} of {scored} calls miss ELK's numbers");
	}

	/// <summary>
	/// The order <see cref="RrkHeldPortOrder"/> takes from the recording must be the engine's own on every nested call the
	/// engine lays out exactly without it, so that it holds the order ELK's P3 sets and not one of its own.
	/// </summary>
	[Test]
	public void TheHeldPortOrderIsTheEnginesOwnOnEveryNestedCallTheEngineLaysOutExactly()
	{
		var problems = new List<string>();
		var exact = 0;
		foreach (var (name, record) in RrkCall.Records())
		{
			var call = new RrkCall(record);
			if (!RrkNestedTests.IsNestedWithoutSeparateRuns(call))
				continue;
			call.Drive(null, (_, _) => { });
			if (RrkImportTests.FirstDifference(call.Export(), call.Recorded) is not null)
				continue;
			exact++;
			var again = new RrkCall(record);
			var hold = Hold(again);
			if (hold.Changed > 0)
				problems.Add($"{name} layout {record.Number}: the held order moves {string.Join("; ", hold.Changes)}");
		}

		exact.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(MaxReported))}\n{problems.Count} of {exact} exact nested calls");
	}

	[Test]
	public void TheThreeCallsOf590HaveElksCentreLabelBoxes()
	{
		var logs = ElkLogs.All().ToDictionary(l => (l.Case, l.Number));
		var problems = new List<string>();
		var labels = 0;
		foreach (var (name, record) in RrkCall.Records().Where(r => NoteCalls.Contains(r.Name)))
		{
			var call = new RrkCall(record);
			RrkNestedTests.IsNestedWithoutSeparateRuns(call).Should().BeTrue(name);
			var (ordered, _) = DriveAtElksOrder(call, logs[(name, record.Number)]);
			ordered.Should().BeTrue(name);
			var layout = call.Export();
			foreach (var (id, route) in call.Recorded.Edges)
			{
				for (var i = 0; i < route.Labels.Count; i++)
				{
					labels++;
					var own = layout.Edges[id].Labels[i];
					if (own != route.Labels[i])
						problems.Add($"{name}: label {i} of {id} is {own}, not {route.Labels[i]}");
				}
			}
		}

		labels.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	public void ANumberOffElksIsReported()
	{
		var name = NoteCalls[0];
		var (_, record) = RrkCall.Records().First(r => r.Name == name);
		var call = new RrkCall(record);
		var (id, route) = call.Recorded.Edges.First(e => e.Value.Labels.Count > 0);
		var labels = route.Labels.ToList();
		var own = labels[0];
		labels[0] = own with { Y = own.Y + 1 };
		var edges = call.Recorded.Edges.ToDictionary(e => e.Key, e => e.Key == id ? route with { Labels = labels } : e.Value);

		var (ordered, _) = DriveAtElksOrder(call, ElkLogs.All().First(l => l.Case == name && l.Number == record.Number));
		ordered.Should().BeTrue(name);
		RrkImportTests.FirstDifference(call.Export(), call.Recorded with { Edges = edges })
			.Should().Be(string.Create(CultureInfo.InvariantCulture,
				$"label 0 of {id}: ({own.X:R}, {own.Y:R}, {own.Width:R}, {own.Height:R}), not ({own.X:R}, {own.Y + 1:R}, {own.Width:R}, {own.Height:R})"));
	}

	/// <summary>
	/// Lays out the call whole with its free ports held at the recording's order after P3, and says whether every graph
	/// then holds ELK's nodes in ELK's order when <see cref="BKNodePlacer"/> reads them.
	/// </summary>
	private static (bool Ordered, RrkHeldPortOrder Hold) DriveAtElksOrder(RrkCall call, ElkLog log)
	{
		var model = call.Scratch.Model;
		var ordered = true;
		var hold = new RrkHeldPortOrder(call);
		call.Scratch.Layered.Observe((graph, processor) =>
		{
			if (processor == LayoutProcessor.LayerSweepCrossingMinimizer && model.ParentNode(graph) < 0)
			{
				hold.Hold(model);
				return;
			}

			if (processor != LayoutProcessor.BKNodePlacer)
				return;
			var container = model.ParentNode(graph) < 0 ? "root" : call.Nodes[model.GraphOrigin(graph)].Id;
			var placement = log.Tasks.Select(t => t.Placement).FirstOrDefault(p => p is not null && p.Graph == container);
			if (placement is null)
				return;
			var elk = placement.Order.SelectMany(l => l).Select(n => n.ToString());
			if (!RrkHierarchicalPortTests.Order(call, graph).SequenceEqual(elk))
				ordered = false;
		});
		try
		{
			call.Drive(null, (_, _) => { });
		}
		finally
		{
			call.Scratch.Layered.StopObserving();
		}

		return (ordered, hold);
	}

	/// <summary>Lays out the call whole with its free ports held at the recording's order after P3.</summary>
	private static RrkHeldPortOrder Hold(RrkCall call)
	{
		var model = call.Scratch.Model;
		var hold = new RrkHeldPortOrder(call);
		call.Scratch.Layered.Observe((graph, processor) =>
		{
			if (processor == LayoutProcessor.LayerSweepCrossingMinimizer && model.ParentNode(graph) < 0)
				hold.Hold(model);
		});
		try
		{
			call.Drive(null, (_, _) => { });
		}
		finally
		{
			call.Scratch.Layered.StopObserving();
		}

		return hold;
	}

	/// <summary>The cases of <see cref="ExactFile"/> under <see cref="IssueLine"/>: each line without a leading '#' and without a space.</summary>
	private static HashSet<string> ListedCases()
	{
		var cases = new HashSet<string>(StringComparer.Ordinal);
		var under = false;
		foreach (var line in File.ReadLines(Path.Combine(CorpusCheck.RepositoryRoot, "tests", "SplashTheMusical.Conformance", ExactFile)))
		{
			if (line.Length == 0 || line[0] == '#')
				continue;
			if (line.Contains(' ', StringComparison.Ordinal))
				under = line.StartsWith(IssueLine, StringComparison.Ordinal);
			else if (under)
				cases.Add(line);
		}

		return cases;
	}
}
