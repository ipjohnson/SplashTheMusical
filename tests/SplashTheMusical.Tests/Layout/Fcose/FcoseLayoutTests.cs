using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Fcose;

namespace SplashTheMusical.Tests.Layout.Fcose;

/// <summary>
/// The port of cytoscape-fcose's layout against Fixtures/Fcose/layouts.txt, which tools/oracle/fcose-fixture.mjs writes
/// from fcose's own runs through cytoscape on the graphs and constraints mermaid's architecture renderer builds for
/// every accepted architecture case of the corpus and for generated sources, each run as mermaid makes it: the first
/// from cytoscape's start and the second on the first's layoutstop.
/// </summary>
public class FcoseLayoutTests
{
	private const double Tolerance = 0.01;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Fcose", "layouts.txt"));

	[VerifyTest]
	public void TheFixtureIsFromCytoscapeFcose220WithMermaid1230()
	{
		Lines[1].Should().Be("# mermaid 12.3.0");
		Lines[2].Should().Be("# cytoscape 3.35.0, cytoscape-fcose 2.2.0, cose-base 2.2.0, layout-base 2.0.1");
	}

	[VerifyTest]
	public void EveryRunGivesFcosesPositions()
	{
		var cases = Cases();
		var problems = new List<string>();
		foreach (var c in cases)
		{
			for (var r = 0; r < c.Runs.Count; r++)
			{
				problems.AddRange(Differences(c, r, LayOut(c, c.Runs[r].Start, c.Runs[r], LayoutCheck.None)));
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Any(c => c.Runs.Any(r => r.Error is not null)).Should().BeTrue();
		cases.Any(c => c.Randomize && c.Runs.All(r => r.Error is null)).Should().BeTrue();
		cases.Any(c => c.Constraints.Vertical.Count > 0).Should().BeTrue();
		cases.Any(c => c.Constraints.Horizontal.Count > 0).Should().BeTrue();
		cases.Any(c => c.Constraints.Relative.Any(r => r.Horizontal)).Should().BeTrue();
		cases.Any(c => c.Constraints.Relative.Any(r => !r.Horizontal)).Should().BeTrue();
		cases.Any(c => c.Nodes.Any(n => n.Parent is not null) && c.Runs.Count == 2).Should().BeTrue();
		cases.Any(c => c.Runs.Any(r => r.Calls > 0)).Should().BeTrue();
	}

	[VerifyTest]
	public void TheSecondRunStartsWhereTheFirstEnds()
	{
		var problems = new List<string>();
		var chained = 0;
		foreach (var c in Cases().Where(c => c.Runs.Count == 2 && c.Runs[0].Error is null))
		{
			var first = LayOut(c, c.Runs[0].Start, c.Runs[0], LayoutCheck.None);
			if (first.Positions is null)
			{
				problems.Add($"{c.Name}: the first run throws {first.Thrown!.Message}");
				continue;
			}

			// The fixture's second run starts from the first's positions.
			foreach (var (id, (x, y)) in c.Runs[0].At)
			{
				if (c.Runs[1].Start[id] != (x, y))
				{
					problems.Add($"{c.Name}: the second run starts {id} at {c.Runs[1].Start[id]}, not at {(x, y)}");
				}
			}

			var start = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
			for (var i = 0; i < c.Nodes.Count; i++)
			{
				start[c.Nodes[i].Id] = (first.Positions[i].X, first.Positions[i].Y);
			}

			problems.AddRange(Differences(c, 1, LayOut(c, start, c.Runs[1], LayoutCheck.None)));
			chained++;
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		chained.Should().BeGreaterThan(50);
	}

	[VerifyTest]
	public void MermaidsEdgeFunctionsGiveTheRecordedValues()
	{
		var problems = new List<string>();
		foreach (var c in Cases())
		{
			var parents = c.Nodes.ToDictionary(n => n.Id, n => n.Parent, StringComparer.Ordinal);
			foreach (var e in c.Edges.Where(e => e.Source != e.Target))
			{
				var (ideal, elasticity) = FcoseLayout.MermaidEdge(parents[e.Source], parents[e.Target], c.IconSize, c.IdealEdgeLengthMultiplier, c.EdgeElasticity);
				if (ideal != e.IdealLength || elasticity != e.Elasticity)
				{
					problems.Add($"{c.Name}: {e.Source} to {e.Target} is {e.IdealLength}, {e.Elasticity} in mermaid and {ideal}, {elasticity} in the port");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ACheckThatThrowsStopsTheLayout()
	{
		var c = Largest();
		var check = new LayoutCheck(() => throw new OperationCanceledException());
		Throws<OperationCanceledException>(() => LayOut(c, c.Runs[0].Start, c.Runs[0], check));
	}

	[VerifyTest]
	public void ACheckThatDoesNotThrowChangesNothing()
	{
		var c = Largest();
		var calls = 0;
		var problems = Differences(c, 0, LayOut(c, c.Runs[0].Start, c.Runs[0], new LayoutCheck(() => calls++)));
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		calls.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void AConstraintOnAGroupIsRefused()
	{
		var graph = new FcoseGraph([new FcoseNode("g", null, 80, 0, 0), new FcoseNode("a", "g", 80, 0, 0), new FcoseNode("b", null, 80, 0, 0)], []);
		var constraints = new FcoseConstraints { Horizontal = [["g", "b"]] };
		Throws<ArgumentException>(() => FcoseLayout.Run(graph, constraints, new FcoseLayoutOptions(), () => 0.5, 0, 0));
	}

	[VerifyTest]
	public void AConstraintOnNoNodeIsRefused()
	{
		var graph = new FcoseGraph([new FcoseNode("a", null, 80, 0, 0)], []);
		var constraints = new FcoseConstraints { Relative = [new FcoseRelativeConstraint(true, "a", "b", 10)] };
		Throws<ArgumentException>(() => FcoseLayout.Run(graph, constraints, new FcoseLayoutOptions(), () => 0.5, 0, 0));
	}

	[VerifyTest]
	public void AGraphWithoutNodesGivesNoPositions() =>
		FcoseLayout.Run(new FcoseGraph([], []), new FcoseConstraints(), new FcoseLayoutOptions(), () => 0.5, 0, 0).Should().BeEmpty();

	[VerifyTest]
	public void AMissingGapIsTheEdgeLengthAndTheHalfWidths()
	{
		// Without edges, fcose's DEFAULT_EDGE_LENGTH is 50, so a missing gap between two nodes 80 wide is 130.
		var graph = new FcoseGraph([new FcoseNode("a", null, 80, 0, 0), new FcoseNode("b", null, 80, 0, 0)], []);
		var missing = new FcoseConstraints { Relative = [new FcoseRelativeConstraint(true, "a", "b", double.NaN)] };
		var given = new FcoseConstraints { Relative = [new FcoseRelativeConstraint(true, "a", "b", 130)] };
		var options = new FcoseLayoutOptions();
		var withMissing = FcoseLayout.Run(graph, missing, options, () => 0.5, 0, 0);
		var withGiven = FcoseLayout.Run(graph, given, options, () => 0.5, 0, 0);
		withMissing.Select(center => (center.X, center.Y)).Should().Equal(withGiven.Select(center => (center.X, center.Y)));
		(withMissing[1].X - withMissing[0].X).Should().BeGreaterThanOrEqualTo(129);
	}

	private static Case Largest() => Cases().Where(c => c.Runs[0].Error is null && c.Constraints.Relative.Count > 0).MaxBy(c => c.Nodes.Count)!;

	private static (FcoseCenter[]? Positions, Exception? Thrown, int Calls) LayOut(Case c, Dictionary<string, (double X, double Y)> start, Run run, LayoutCheck check)
	{
		var nodes = c.Nodes.Select(n => new FcoseNode(n.Id, n.Parent, n.OuterWidth, start[n.Id].X, start[n.Id].Y, n.OuterHeight, n.Padding)).ToList();
		var seeded = FcoseSpectral.MermaidRandom(c.Seed)!;
		var calls = 0;
		var options = new FcoseLayoutOptions { Randomize = c.Randomize, NodeSeparation = c.NodeSeparation, NumIter = c.NumIter };
		try
		{
			var positions = FcoseLayout.Run(new FcoseGraph(nodes, c.Edges), c.Constraints, options, () =>
			{
				calls++;
				return seeded();
			}, run.CenterX, run.CenterY, check);
			return (positions, null, calls);
		}
		catch (FcoseException e)
		{
			return (null, e, calls);
		}
	}

	private static List<string> Differences(Case c, int r, (FcoseCenter[]? Positions, Exception? Thrown, int Calls) actual)
	{
		var run = c.Runs[r];
		var problems = new List<string>();
		var name = $"{c.Name} run {r + 1}";
		if (run.Error is not null || actual.Thrown is not null)
		{
			if (actual.Thrown?.Message != run.Error)
			{
				problems.Add($"{name}: fcose throws {run.Error ?? "nothing"}, the port {actual.Thrown?.Message ?? "nothing"}");
			}

			return problems;
		}

		if (actual.Calls != run.Calls)
		{
			problems.Add($"{name}: fcose calls Math.random {run.Calls} times, the port {actual.Calls}");
		}

		for (var i = 0; i < c.Nodes.Count; i++)
		{
			if (!run.At.TryGetValue(c.Nodes[i].Id, out var expected))
			{
				continue;
			}

			var center = actual.Positions![i];
			if (!Close(expected.X, center.X) || !Close(expected.Y, center.Y))
			{
				problems.Add($"{name}: {c.Nodes[i].Id} is at {expected.X}, {expected.Y} in fcose and at {center.X}, {center.Y} in the port");
			}
		}

		return problems;

		static bool Close(double expected, double actual) =>
			double.IsNaN(expected) ? double.IsNaN(actual) : Math.Abs(expected - actual) <= Tolerance;
	}

	private static List<Case> Cases()
	{
		var cases = new List<Case>();
		Case? current = null;
		Run? run = null;
		var vertical = new List<IReadOnlyList<string>>();
		var horizontal = new List<IReadOnlyList<string>>();
		var relative = new List<FcoseRelativeConstraint>();
		foreach (var line in Lines)
		{
			if (line.StartsWith('#'))
			{
				continue;
			}

			var fields = line.Split('\t');
			switch (fields[0])
			{
				case "graph":
					vertical = [];
					horizontal = [];
					relative = [];
					current = new Case(fields[1], Number(fields[2]), fields[3] == "true", Number(fields[4]), Number(fields[5]))
					{
						IconSize = Number(fields[6]),
						IdealEdgeLengthMultiplier = Number(fields[7]),
						EdgeElasticity = Number(fields[8]),
						Constraints = new FcoseConstraints { Vertical = vertical, Horizontal = horizontal, Relative = relative },
					};
					cases.Add(current);
					break;
				case "node":
					current!.Nodes.Add(new FcoseNode(fields[1], fields[2].Length == 0 ? null : fields[2], Number(fields[3]), 0, 0, Number(fields[4]), Number(fields[5])));
					break;
				case "edge":
					current!.Edges.Add(new FcoseEdge(fields[1], fields[2], Number(fields[3]), Number(fields[4])));
					break;
				case "vertical":
					vertical.Add(fields[1..]);
					break;
				case "horizontal":
					horizontal.Add(fields[1..]);
					break;
				case "relative":
					relative.Add(new FcoseRelativeConstraint(fields[1] == "left", fields[2], fields[3], Number(fields[4])));
					break;
				case "run":
					run = new Run(Number(fields[1]), Number(fields[2]));
					current!.Runs.Add(run);
					break;
				case "start":
					run!.Start[fields[1]] = (Number(fields[2]), Number(fields[3]));
					break;
				case "error":
					run!.Error = fields[1];
					break;
				case "result":
					run!.Calls = int.Parse(fields[1], CultureInfo.InvariantCulture);
					break;
				case "at":
					run!.At[fields[1]] = (Number(fields[2]), Number(fields[3]));
					break;
				default:
					throw new InvalidDataException($"Unknown line: {line}");
			}
		}

		return cases;
	}

	private static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

	private sealed class Case(string name, double seed, bool randomize, double nodeSeparation, double numIter)
	{
		public string Name { get; } = name;

		public double Seed { get; } = seed;

		public bool Randomize { get; } = randomize;

		public double NodeSeparation { get; } = nodeSeparation;

		public double NumIter { get; } = numIter;

		public double IconSize { get; init; }

		public double IdealEdgeLengthMultiplier { get; init; }

		public double EdgeElasticity { get; init; }

		public List<FcoseNode> Nodes { get; } = [];

		public List<FcoseEdge> Edges { get; } = [];

		public required FcoseConstraints Constraints { get; init; }

		public List<Run> Runs { get; } = [];
	}

	private sealed class Run(double centerX, double centerY)
	{
		public double CenterX { get; } = centerX;

		public double CenterY { get; } = centerY;

		public Dictionary<string, (double X, double Y)> Start { get; } = new(StringComparer.Ordinal);

		public string? Error { get; set; }

		public int Calls { get; set; }

		public Dictionary<string, (double X, double Y)> At { get; } = new(StringComparer.Ordinal);
	}
}
