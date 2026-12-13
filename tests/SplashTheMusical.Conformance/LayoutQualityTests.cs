namespace SplashTheMusical.Conformance;

public class LayoutQualityTests
{
	[VerifyTest]
	[AllowNoChecks]
	public void WritesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(LayoutQuality.WriteVariable) is not { Length: > 0 })
		{
			return;
		}

		var cases = LayoutQuality.Run(CorpusCheck.CorpusRoot, ElkBaseline.Engine);
		Directory.CreateDirectory(Path.GetDirectoryName(LayoutQuality.FilePath)!);
		File.WriteAllText(LayoutQuality.FilePath, LayoutQuality.Render(cases, CorpusCheck.PinnedMermaid()));
		Console.WriteLine($"wrote {LayoutQuality.FilePath}");
		if (Environment.GetEnvironmentVariable(NestedOrderSpikes.WriteVariable) is { Length: > 0 })
		{
			File.WriteAllText(NestedOrderSpikes.FilePath, NestedOrderSpikes.Render(CorpusCheck.CorpusRoot, cases));
			Console.WriteLine($"wrote {NestedOrderSpikes.FilePath}");
		}
	}

	[VerifyTest]
	public void TwoSegmentsThatCrossInsideBothCount()
	{
		var point = LayoutQuality.Cross((0, 0), (10, 10), (0, 10), (10, 0));

		NotNull(point);
		point.Value.X.Should().BeApproximately(5, 1e-9);
		point.Value.Y.Should().BeApproximately(5, 1e-9);
	}

	[VerifyTest]
	public void ATouchingEndOrASharedTrunkDoesNotCount()
	{
		LayoutQuality.Cross((0, 5), (10, 5), (5, 5.3), (5, 20)).Should().BeNull();
		LayoutQuality.Cross((0, 5), (10, 5), (2, 5), (8, 5)).Should().BeNull();
		LayoutQuality.Cross((0, 0), (0, 10), (1, 0), (1, 10)).Should().BeNull();
	}

	[VerifyTest]
	public void TwoEdgesCountOnceHoweverOftenTheyCross()
	{
		var layout = new CandidateLayout(
			100,
			100,
			new Dictionary<string, LayoutBox>(),
			new Dictionary<string, IReadOnlyList<(double X, double Y)>>
			{
				["a"] = [(0, 50), (100, 50)],
				["b"] = [(20, 0), (20, 100), (40, 100), (40, 0)],
				["c"] = [(60, 0), (60, 50)],
			});

		var crossings = LayoutQuality.Crossings(layout);

		crossings.Select(c => (c.A, c.B)).Should().Equal([("a", "b")]);
	}

	[VerifyTest]
	public void ACrossingIsOfTheRunOfTheInnermostClusterThatHoldsIt()
	{
		var input = new ElkInput(
			[
				new ElkNodeInput("root", null, null, null, null, null),
				new ElkNodeInput("out", "root", 10, 10, null, null),
				new ElkNodeInput("x", "root", 10, 10, null, null),
				new ElkNodeInput("y", "root", 10, 10, null, null),
				new ElkNodeInput("box", "root", null, null, null, null),
				new ElkNodeInput("a", "box", 10, 10, null, null),
				new ElkNodeInput("b", "box", 10, 10, null, null),
				new ElkNodeInput("c", "box", 10, 10, null, null),
				new ElkNodeInput("d", "box", 10, 10, null, null),
			],
			[],
			[
				new ElkEdgeInput("ab", "root", ["a"], ["b"]),
				new ElkEdgeInput("cd", "root", ["c"], ["d"]),
				new ElkEdgeInput("od", "root", ["out"], ["d"]),
				new ElkEdgeInput("ob", "root", ["out"], ["box"]),
				new ElkEdgeInput("xy", "root", ["x"], ["y"]),
			],
			[],
			[]);
		var graph = new ElkInputGraph(input);
		var layout = new CandidateLayout(200, 200, new Dictionary<string, LayoutBox> { ["box"] = new(50, 50, 100, 100) }, new Dictionary<string, IReadOnlyList<(double X, double Y)>>());
		var edges = graph.Edges.ToDictionary(e => e.Id, StringComparer.Ordinal);

		LayoutQuality.Kind(graph, layout, edges["ab"], edges["cd"], (100, 100)).Should().Be(CrossingKind.ContainerChildren);
		LayoutQuality.Kind(graph, layout, edges["ab"], edges["od"], (100, 100)).Should().Be(CrossingKind.Border);
		LayoutQuality.Kind(graph, layout, edges["od"], edges["ob"], (10, 10)).Should().Be(CrossingKind.OneContainer);
		LayoutQuality.Kind(graph, layout, edges["od"], edges["xy"], (10, 10)).Should().Be(CrossingKind.ContainersInRun);
	}

	[VerifyTest]
	public void TheSpikesWithoutAPortOrderLayOutAsTheEngine()
	{
		foreach (var graph in Graphs("flowchart/mermaider-spec-flowchart-nested-subgraphs", "flowchart/ms-azure-samples-durable-task-extension-for-agent-framework-1"))
		{
			Text(NestedOrderSpikes.Candidate(graph, null)).Should().Be(Text(ElkBaseline.Engine(graph)));
		}
	}

	[VerifyTest]
	public void PortsInTheOrderOfTheirOutsideEndsCrossLess()
	{
		var graph = Single(Graphs("flowchart/ms-azure-samples-durable-task-extension-for-agent-framework-1"));
		var today = LayoutQuality.Crossings(ElkBaseline.Engine(graph)).Count;

		var ranked = LayoutQuality.Crossings(NestedOrderSpikes.Iterate(graph, passes: 1, keepFewest: false, keep: true, countPorts: true)).Count;

		ranked.Should().BeLessThan(today);
	}

	private static List<ElkInputGraph> Graphs(params string[] cases) =>
		[.. cases.SelectMany(c => ElkRecords.ReadLayered(Path.Combine(CorpusCheck.CorpusRoot, c + ".elk.txt"))).Select(r => new ElkInputGraph(r.Input))];

	private static string Text(CandidateLayout layout) => string.Join(
		'\n',
		layout.Boxes.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key} {p.Value}")
			.Concat(layout.Edges.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key} {string.Join(' ', p.Value)}")));
}
