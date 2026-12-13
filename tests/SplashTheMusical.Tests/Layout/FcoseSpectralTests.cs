using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Fcose;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The port of cytoscape-fcose's spectral layout against Fixtures/Fcose/spectral.txt, which tools/oracle/fcose-fixture.mjs
/// writes from fcose's own spectralLayout on the graphs mermaid's architecture renderer builds for every accepted
/// architecture case of the corpus and for generated sources, with mermaid's options and seed.
/// </summary>
public class FcoseSpectralTests
{
	private const double Tolerance = 0.01;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Fcose", "spectral.txt"));

	[VerifyTest]
	public void TheFixtureIsFromCytoscapeFcose220WithMermaid1230()
	{
		Lines[1].Should().Be("# mermaid 12.3.0");
		Lines[2].Should().Be("# cytoscape 3.35.0, cytoscape-fcose 2.2.0, cose-base 2.2.0, layout-base 2.0.1");
	}

	[VerifyTest]
	public void EveryGraphGivesFcosesSpectralPositions()
	{
		var cases = Cases();
		var problems = new List<string>();
		foreach (var c in cases)
		{
			problems.AddRange(Differences(c, LayOut(c, LayoutCheck.None)));
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Any(c => c.Error is not null).Should().BeTrue();
		cases.Any(c => c.Ids.Count > new FcoseSpectralOptions().SampleSize).Should().BeTrue();
		cases.Any(c => c.Ids.Count == 2).Should().BeTrue();
		cases.Any(c => c.Ids.Count == 1).Should().BeTrue();
	}

	[VerifyTest]
	public void ASecondRunOfTheSameGraphGivesTheSamePositions()
	{
		var c = Largest();
		LayOut(c, LayoutCheck.None);
		var problems = Differences(c, LayOut(c, LayoutCheck.None));
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ACheckThatThrowsStopsTheLayout()
	{
		var c = Largest();
		var check = new LayoutCheck(() => throw new OperationCanceledException());
		Throws<OperationCanceledException>(() => FcoseSpectral.Run(c.Graph(), FcoseSpectralOptions.Mermaid(c.NodeSeparation), FcoseSpectral.MermaidRandom(c.Seed)!, check));
	}

	[VerifyTest]
	public void ACheckThatDoesNotThrowChangesNothing()
	{
		var c = Largest();
		var calls = 0;
		var problems = Differences(c, LayOut(c, new LayoutCheck(() => calls++)));
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		calls.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void MermaidsSeedOfZeroLeavesMathRandomUnseeded() =>
		(FcoseSpectral.MermaidRandom(0) == null && FcoseSpectral.MermaidRandom(-0.0) == null).Should().BeTrue();

	[VerifyTest]
	public void MermaidsSeedIsTakenModulo2To32()
	{
		var wide = FcoseSpectral.MermaidRandom(4294967296.0 + 5.75)!;
		var five = FcoseSpectral.MermaidRandom(5)!;
		var negative = FcoseSpectral.MermaidRandom(-1)!;
		var top = FcoseSpectral.MermaidRandom(4294967295)!;
		wide().Should().Be(five());
		wide().Should().Be(five());
		negative().Should().Be(top());
		FcoseSpectral.MermaidRandom(double.NaN)!().Should().Be(FcoseSpectral.MermaidRandom(4294967296.0)!());
	}

	[VerifyTest]
	public void RandomSamplingPicksDistinctSamples()
	{
		var c = Largest();
		var draws = 0;
		var seeded = FcoseSpectral.MermaidRandom(c.Seed)!;
		var options = new FcoseSpectralOptions { NodeSeparation = c.NodeSeparation, GreedySampling = false };
		var result = FcoseSpectral.Run(c.Graph(), options, () =>
		{
			draws++;
			return seeded();
		});
		result.X.All(double.IsFinite).Should().BeTrue();
		result.Y.All(double.IsFinite).Should().BeTrue();
		draws.Should().BeGreaterThanOrEqualTo(options.SampleSize + 2 * c.Ids.Count);
	}

	[VerifyTest]
	public void ASeparationThatIsNotFiniteStopsAtTheLimit()
	{
		var c = Largest();
		var thrown = Throws<FcoseException>(() => FcoseSpectral.Run(c.Graph(), FcoseSpectralOptions.Mermaid(double.PositiveInfinity), FcoseSpectral.MermaidRandom(1)!));
		thrown.Message.Should().Contain("does not converge");
	}

	[VerifyTest]
	public void AGraphWithoutNodesIsRefused() =>
		Throws<ArgumentException>(() => FcoseSpectral.Run(new FcoseGraph([], []), new FcoseSpectralOptions(), () => 0.5));

	[VerifyTest]
	public void AParentAfterItsChildIsRefused() =>
		Throws<ArgumentException>(() => new FcoseGraph([new FcoseNode("a", "g", 80, 0, 0), new FcoseNode("g", null, 80, 0, 0)], []));

	[VerifyTest]
	public void AnEdgeToNoNodeIsRefused() =>
		Throws<ArgumentException>(() => new FcoseGraph([new FcoseNode("a", null, 80, 0, 0)], [new FcoseEdge("a", "b")]));

	[VerifyTest]
	public void TwoNodesWithOneIdAreRefused() =>
		Throws<ArgumentException>(() => new FcoseGraph([new FcoseNode("a", null, 80, 0, 0), new FcoseNode("a", null, 80, 0, 0)], []));

	private static Case Largest() => Cases().Where(c => c.Error is null).MaxBy(c => c.Ids.Count)!;

	private static (FcoseSpectralResult? Result, Exception? Thrown, int Calls) LayOut(Case c, LayoutCheck check)
	{
		var seeded = FcoseSpectral.MermaidRandom(c.Seed)!;
		var calls = 0;
		try
		{
			var result = FcoseSpectral.Run(c.Graph(), FcoseSpectralOptions.Mermaid(c.NodeSeparation), () =>
			{
				calls++;
				return seeded();
			}, check);
			return (result, null, calls);
		}
		catch (FcoseException e)
		{
			return (null, e, calls);
		}
	}

	private static List<string> Differences(Case c, (FcoseSpectralResult? Result, Exception? Thrown, int Calls) actual)
	{
		var problems = new List<string>();
		if (c.Error is not null || actual.Thrown is not null)
		{
			if (actual.Thrown?.Message != c.Error)
			{
				problems.Add($"{c.Name}: fcose throws {c.Error ?? "nothing"}, the port {actual.Thrown?.Message ?? "nothing"}");
			}

			return problems;
		}

		var result = actual.Result!;
		if (actual.Calls != c.Calls)
		{
			problems.Add($"{c.Name}: fcose calls Math.random {c.Calls} times, the port {actual.Calls}");
		}

		if (!result.Ids.SequenceEqual(c.Ids))
		{
			problems.Add($"{c.Name}: fcose's nodes are {string.Join(' ', c.Ids)}, the port's {string.Join(' ', result.Ids)}");
			return problems;
		}

		for (var i = 0; i < c.Ids.Count; i++)
		{
			if (!Close(c.X[i], result.X[i]) || !Close(c.Y[i], result.Y[i]))
			{
				problems.Add($"{c.Name}: {c.Ids[i]} is at {c.X[i]}, {c.Y[i]} in fcose and at {result.X[i]}, {result.Y[i]} in the port");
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
					current = new Case(fields[1], Number(fields[2]), Number(fields[3]));
					cases.Add(current);
					break;
				case "node":
					current!.Nodes.Add(new FcoseNode(fields[1], fields[2].Length == 0 ? null : fields[2], Number(fields[3]), Number(fields[4]), Number(fields[5])));
					break;
				case "edge":
					current!.Edges.Add(new FcoseEdge(fields[1], fields[2]));
					break;
				case "error":
					current!.Error = fields[1];
					break;
				case "result":
					current!.Calls = int.Parse(fields[1], CultureInfo.InvariantCulture);
					break;
				case "at":
					current!.Ids.Add(fields[1]);
					current.X.Add(Number(fields[2]));
					current.Y.Add(Number(fields[3]));
					break;
				default:
					throw new InvalidDataException($"Unknown line: {line}");
			}
		}

		return cases;
	}

	private static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);

	private sealed class Case(string name, double seed, double nodeSeparation)
	{
		public string Name { get; } = name;

		public double Seed { get; } = seed;

		public double NodeSeparation { get; } = nodeSeparation;

		public List<FcoseNode> Nodes { get; } = [];

		public List<FcoseEdge> Edges { get; } = [];

		public string? Error { get; set; }

		public int Calls { get; set; }

		public List<string> Ids { get; } = [];

		public List<double> X { get; } = [];

		public List<double> Y { get; } = [];

		public FcoseGraph Graph() => new(Nodes, Edges);
	}
}
