using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Conformance;

public class ElkDifferentialTests
{
	/// <summary>The random graphs of a run of <c>mise run elk-diff</c>. Without it <see cref="RunsWhenAsked"/> does nothing.</summary>
	public const string GraphsVariable = "STM_ELK_DIFF_GRAPHS";

	/// <summary>The seed of a run, 1 when it is not set.</summary>
	public const string SeedVariable = "STM_ELK_DIFF_SEED";

	/// <summary>The share of a run's graphs that get containers, from 0 to 1, 0.5 when it is not set.</summary>
	public const string NestedVariable = "STM_ELK_DIFF_NESTED";

	/// <summary>What a run compares with ELK, as <see cref="ElkDiffTarget.Parse"/> reads it, <c>dagre</c> when it is not set.</summary>
	public const string EngineVariable = "STM_ELK_DIFF_ENGINE";

	/// <summary>A comma-separated list of the measures a find may fail, every one of the target's when it is not set.</summary>
	public const string MeasuresVariable = "STM_ELK_DIFF_MEASURES";

	/// <summary>The most graphs the shrinking of one find lays out, 400 when it is not set.</summary>
	public const string TestsVariable = "STM_ELK_DIFF_TESTS";

	/// <summary>The folder a run writes its report and finds to, <c>.artifacts/elk-diff</c> when it is not set.</summary>
	public const string FolderVariable = "STM_ELK_DIFF_DIR";

	/// <summary>
	/// The SHA-256 of the text of graphs 0 to 499 of seeds 1 and 7, as <see cref="ElkDifferential.Generate"/> made them
	/// before it made nested graphs.
	/// </summary>
	private const string FlatSeed1 = "49FC978342DC22DEF9019A0CA04484CB1D1A3AC7FFC579AA7D9AFFB4BD5B0333";

	private const string FlatSeed7 = "A3463CB62FC2A9E2A7CC3306EC15D0BFC7334613D35E315B86B2CDFA1E1C11E8";

	private static readonly ElkDiffTarget Dagre = ElkDiffTarget.Dagre;

	private static bool ProbeInstalled => Directory.Exists(Path.Combine(CorpusCheck.RepositoryRoot, "tools", "oracle", "node_modules"));

	[Test]
	public void RunsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(GraphsVariable) is not { Length: > 0 } graphs)
		{
			return;
		}

		var seed = Environment.GetEnvironmentVariable(SeedVariable) is { Length: > 0 } s ? long.Parse(s, CultureInfo.InvariantCulture) : 1;
		var nested = Environment.GetEnvironmentVariable(NestedVariable) is { Length: > 0 } n ? double.Parse(n, CultureInfo.InvariantCulture) : 0.5;
		var target = ElkDiffTarget.Parse(Environment.GetEnvironmentVariable(EngineVariable) is { Length: > 0 } e ? e : "dagre");
		var measures = Environment.GetEnvironmentVariable(MeasuresVariable) is { Length: > 0 } m
			? m.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
			: [.. target.Measures];
		var maxTests = Environment.GetEnvironmentVariable(TestsVariable) is { Length: > 0 } t ? int.Parse(t, CultureInfo.InvariantCulture) : 400;
		var folder = Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } f ? f : Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "elk-diff");

		using var probe = new ElkProbeProcess(CorpusCheck.RepositoryRoot, TimeSpan.FromSeconds(30));
		var run = ElkDifferential.Run(int.Parse(graphs, CultureInfo.InvariantCulture), seed, nested, text => probe.Layout(text, out _), target, measures, maxTests);
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		ElkDifferentialReport.Write(folder, run, target);
		foreach (var group in run.Finds.GroupBy(x => x.Measure + "\n" + x.Smallest.Text(), StringComparer.Ordinal))
		{
			var find = group.First();
			Console.WriteLine($"{find.Measure}, graph {string.Join(", ", group.Select(x => x.Index))}: {find.Failure}");
			Console.Write(find.Smallest.Text());
			Console.WriteLine();
		}

		Console.WriteLine($"{run.Compared} of {run.Graphs} graphs compared with seed {seed}, {run.NestedCompared} of them nested, {run.Finds.Count} finds, {run.Finds.Count(x => x.Original.Nested)} on nested graphs, {run.Finds.Count(x => x.Smallest.Nested)} still nested when shrunk. Wrote {Path.Combine(folder, ElkDifferentialReport.ReportFile)}");
		Verify(() => run.Compared > 0);
	}

	[Test]
	public void AGraphIsTheSameForTheSameSeedAndIndex()
	{
		var first = ElkDifferential.Generate(7, 3).Text();
		var nested = ElkDifferential.Generate(7, 3, 1).Text();

		Verify(() => ElkDifferential.Generate(7, 3).Text() == first);
		Verify(() => ElkDifferential.Generate(7, 3, 1).Text() == nested);
		Verify(() => Enumerable.Range(0, 20).Select(i => ElkDifferential.Generate(7, i).Text()).Distinct().Count() > 15);
		Verify(() => Enumerable.Range(0, 20).Select(i => ElkDifferential.Generate(7, i, 1).Text()).Distinct().Count() > 15);
	}

	[Test]
	public void AGraphThatStaysFlatIsTheOneTheSeedGaveBeforeNestedGraphs()
	{
		Verify(() => Hash(1, 0) == FlatSeed1);
		Verify(() => Hash(7, 0) == FlatSeed7);
		foreach (var share in new[] { 0.25, 0.5, 0.9 })
		{
			var changed = Enumerable.Range(0, 500)
				.Select(i => (Flat: ElkDifferential.Generate(1, i), Graph: ElkDifferential.Generate(1, i, share)))
				.Where(p => !p.Graph.Nested && p.Graph.Text() != p.Flat.Text())
				.ToList();
			Verify(() => changed.Count == 0);
		}

		static string Hash(long seed, double nested) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
			string.Concat(Enumerable.Range(0, 500).Select(i => ElkDifferential.Generate(seed, i, nested).Text())))));
	}

	[Test]
	public void TheNestedShareIsTheOneAsked()
	{
		int Nested(double share) => Enumerable.Range(0, 1000).Count(i => ElkDifferential.Generate(3, i, share).Nested);

		Verify(() => Nested(0) == 0);
		Verify(() => Nested(1) == 1000);
		Verify(() => Nested(0.5) is > 450 and < 550);
		Verify(() => Nested(0.2) is > 160 and < 240);
	}

	[Test]
	public void NestedGraphsHaveContainersCrossBorderEdgesAndEdgesThatEndOnAContainer()
	{
		var graphs = Enumerable.Range(0, 400).Select(i => ElkDifferential.Generate(1, i, 1)).ToList();
		var texts = graphs.Select(g => g.Text()).ToList();
		bool IsContainer(ProbeGraph g, string id) => g.Containers.Any(c => c.Id == id);

		Verify(() => graphs.All(g => g.Containers.All(c => g.Nodes.Any(n => g.Holds(c.Id, n.Id)))));
		Verify(() => graphs.All(g => g.Edges.All(e => !g.Holds(e.Source, e.Target) && !g.Holds(e.Target, e.Source))));
		Verify(() => graphs.Count(g => g.Edges.Any(e => !IsContainer(g, e.Source) && !IsContainer(g, e.Target) && g.ParentOf(e.Source) != g.ParentOf(e.Target))) > 100);
		Verify(() => graphs.Count(g => g.Edges.Any(e => g.Edges.Count > 0 && !IsContainer(g, e.Source) && g.ParentOf(e.Source) == g.ParentOf(e.Target) && g.ParentOf(e.Source) != ProbeGraph.Root)) > 50);
		Verify(() => graphs.Count(g => g.Edges.Any(e => IsContainer(g, e.Source) || IsContainer(g, e.Target))) > 100);
		Verify(() => graphs.Count(g => g.Containers.Any(c => c.Parent != ProbeGraph.Root && g.ParentOf(c.Parent) != ProbeGraph.Root)) > 20);
		Verify(() => texts.Count(t => t.Contains("\telk.hierarchyHandling\tSEPARATE_CHILDREN\n", StringComparison.Ordinal)) > 40);
		Verify(() => texts.Count(t => t.Contains("\telk.hierarchyHandling\tINCLUDE_CHILDREN\n", StringComparison.Ordinal)) > 100);
		Verify(() => texts.Count(t => t.Contains("\tnodeSize.minimum\t", StringComparison.Ordinal)) > 300);
		Verify(() => graphs.Count(g => g.Containers.Any(c => !c.Titled)) > 20);
		foreach (var text in texts)
		{
			var input = Input(text);
			var graph = new ElkInputGraph(input);
			Verify(graph.Clusters.Count > 0, text);
			LayeredGraph.Build(ElkLayeredInput.From(input));
		}
	}

	[Test]
	public void EveryGraphIsOneTheProbeAccepts()
	{
		if (!ProbeInstalled)
		{
			return;
		}

		using var probe = new ElkProbeProcess(CorpusCheck.RepositoryRoot, TimeSpan.FromSeconds(30));
		var refused = new List<string>();
		foreach (var (index, share) in Enumerable.Range(0, 300).Select(i => (i, 1.0)).Concat(Enumerable.Range(0, 100).Select(i => (i, 0.0))))
		{
			var text = ElkDifferential.Generate(5, index, share).Text();
			if (probe.Layout(text, out var error) is null)
			{
				refused.Add($"graph {index} at {share}: {error}\n{text}");
			}
		}

		Verify(!refused.Any(), $"{string.Join('\n', refused)}");
	}

	[Test]
	public void ANestedGraphsTextHasTheOptionsMermaidGivesASubgraph()
	{
		var graph = new ProbeGraph(
			"RIGHT",
			[new ProbeNode("top2", 152, 45, "g2"), new ProbeNode("top1", 152, 45, "g1"), new ProbeNode("outside", 152, 45)],
			[new ProbeEdge("e0", "outside", "g1", 0, 0), new ProbeEdge("e1", "outside", "top2", 0, 0)],
			[new ProbeContainer("g2", ProbeGraph.Root, 66.171875, "DOWN", true), new ProbeContainer("g1", ProbeGraph.Root, 66.171875, "DOWN", true)]);

		var lines = graph.Text().Split('\n');
		var input = new ElkInputGraph(Input(graph.Text()));

		Verify(lines.Contains("node\tg2\troot"), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("option\tnode\tg2\t\tnodeSize.minimum\t(74.171875, 0)"), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("option\tnode\tg2\t\telk.padding\t[top=24,left=24,bottom=24,right=24]"), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("option\tnode\tg2\t\telk.hierarchyHandling\tINCLUDE_CHILDREN"), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("option\tnode\tg1\t\telk.hierarchyHandling\tSEPARATE_CHILDREN"), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("option\tnode\ttop2\t\telk.hierarchyHandling\tINCLUDE_CHILDREN"), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("option\tnode\toutside\t\telk.hierarchyHandling\tINCLUDE_CHILDREN"), $"{string.Join('\n', lines)}");
		Verify(!lines.Any(l => l.StartsWith("option\tnode\ttop1\t", StringComparison.Ordinal)), $"{string.Join('\n', lines)}");
		Verify(lines.Contains("label\tnode\tg1\t0\tg1\t66.171875\t19"), $"{string.Join('\n', lines)}");
		Verify(() => string.Join(' ', input.Clusters) == "g2 g1");
		Verify(() => string.Join(' ', input.Leaves) == "top2 top1 outside");
		Verify(() => input.Edges[0].TargetCluster == "g1");
	}

	[Test]
	public void AGraphsTextIsAGraphTheRecordsRead()
	{
		var graph = new ProbeGraph(
			"RIGHT",
			[new ProbeNode("a", 60, 45), new ProbeNode("b", 80, 54)],
			[new ProbeEdge("e0", "a", "b", 30, 24), new ProbeEdge("e1", "b", "b", 0, 0)]);

		var input = new ElkInputGraph(Input(graph.Text()));

		Verify(() => input.Direction == "RIGHT");
		Verify(() => string.Join(' ', input.Leaves) == "a b");
		Verify(() => input.Edges.Count == 2);
		Verify(() => input.Edges[0].LabelWidth == 30);
		Verify(() => input.Edges[1].LabelWidth == 0);
	}

	[Test]
	public void WithNodesDropsTheEdgesOfARemovedNode()
	{
		var graph = new ProbeGraph(
			"DOWN",
			[new ProbeNode("a", 60, 45), new ProbeNode("b", 60, 45), new ProbeNode("c", 60, 45)],
			[new ProbeEdge("e0", "a", "b", 0, 0), new ProbeEdge("e1", "b", "c", 0, 0)]);

		var smaller = graph.WithNodes([graph.Nodes[0], graph.Nodes[1]]);

		Verify(() => smaller.Nodes.Count == 2);
		Verify(() => smaller.Edges.Count == 1);
		Verify(() => smaller.Edges[0].Id == "e0");
	}

	[Test]
	public void WithNodesDropsAContainerItLeavesEmptyAndItsEdges()
	{
		var graph = Nested();

		var smaller = graph.WithNodes([graph.Nodes[0], graph.Nodes[2]]);

		Verify(() => string.Join(' ', smaller.Containers.Select(c => c.Id)) == "g0");
		Verify(() => string.Join(' ', smaller.Edges.Select(e => e.Id)) == "e0 e2");
	}

	[Test]
	public void WithContainersMovesTheChildrenOfARemovedContainerToItsParent()
	{
		var graph = Nested();

		var smaller = graph.WithContainers([graph.Containers[1]]);

		Verify(() => smaller.Containers.Count == 1);
		Verify(() => smaller.Containers[0].Parent == ProbeGraph.Root);
		Verify(() => smaller.ParentOf("a") == ProbeGraph.Root);
		Verify(() => smaller.ParentOf("b") == "g1");
		Verify(() => string.Join(' ', smaller.Edges.Select(e => e.Id)) == "e0 e1");
	}

	[Test]
	public void ARunShrinksEachDifferenceToTheSmallestGraphThatStillDiffers()
	{
		var run = ElkDifferential.Run(40, 1, 0, BendsIntoAJoin, Dagre, [.. ElkDiffTarget.ComparerMeasures], 400);

		Verify(() => run.Compared == 40);
		Verify(() => run.NestedCompared == 0);
		Verify(() => run.Finds.Count > 0);
		foreach (var find in run.Finds)
		{
			Verify(() => find.Measure == "bends");
			Verify(() => find.Smallest.Edges.Count == 2);
			Verify(() => find.Smallest.Edges[0].Target == find.Smallest.Edges[1].Target);
			Verify(() => find.Smallest.Nodes.Count <= 3);
			Verify(() => find.Smallest.Edges.All(e => e.LabelWidth == 0));
			Verify(() => find.Smallest.Direction == "DOWN");
			Verify(() => find.Tests > 0);
		}
	}

	[Test]
	public void AShrunkGraphKeepsAContainerTheDifferenceNeeds()
	{
		var run = ElkDifferential.Run(30, 1, 1, WiderWhenNested, Dagre, ["boxes"], 400);

		Verify(() => run.NestedCompared == 30);
		Verify(() => run.Finds.Count > 20);
		foreach (var find in run.Finds)
		{
			Verify(find.Smallest.Containers.Count == 1 && find.Smallest.Nodes.Count == 1 && find.Smallest.Edges.Count == 0, find.Smallest.Text());
			Verify(find.Smallest.Containers[0].Direction is null, find.Smallest.Text());
		}
	}

	[Test]
	public void AFlatGraphTheNestedDifferenceNeedsAContainerForIsNoFind()
	{
		var run = ElkDifferential.Run(30, 1, 0, WiderWhenNested, Dagre, ["boxes"], 400);

		Verify(() => run.Compared == 30);
		Verify(() => run.Finds.Count == 0);
	}

	[Test]
	public void AGraphTheFakeElkAgreesOnIsNoFind()
	{
		var run = ElkDifferential.Run(20, 1, 0, Agreeing, Dagre, [.. ElkDiffTarget.ComparerMeasures], 400);

		Verify(() => run.Compared == 20);
		Verify(() => run.Finds.Count == 0);
	}

	[Test]
	public void AGraphElkRefusesIsCountedAndNotCompared()
	{
		var run = ElkDifferential.Run(5, 1, 0.5, _ => null, Dagre, [.. ElkDiffTarget.ComparerMeasures], 400);

		Verify(() => run.Refused == 5);
		Verify(() => run.Compared == 0);
	}

	[Test]
	public void AMeasureOutsideTheRunsIsNoFind()
	{
		var run = ElkDifferential.Run(40, 1, 0, BendsIntoAJoin, Dagre, ["layers", "order"], 400);

		Verify(() => run.Finds.Count == 0);
	}

	[Test]
	public void AnEngineThatThrowsIsAnErrorFind()
	{
		var target = ElkDiffTarget.Comparer("thrower", _ => throw new InvalidOperationException("no layout"));

		var run = ElkDifferential.Run(3, 1, 0, Agreeing, target, [ElkDifferential.Error], 50);

		Verify(() => run.Finds.Count == 3);
		Verify(() => run.Finds.All(f => f.Measure == ElkDifferential.Error && f.Failure == "InvalidOperationException: no layout"));
		Verify(() => run.Finds.All(f => f.Smallest.Nodes.Count == 1 && f.Smallest.Edges.Count == 0));
	}

	[Test]
	public void TheCommandLineNamesTheDagrePortTheLayeredEngineOrOneStage()
	{
		Verify(() => ElkDiffTarget.Parse("dagre").Measures.SequenceEqual(["layers", "order", "boxes", "bends", ElkDifferential.Error]));
		Verify(() => ElkDiffTarget.Parse("layered").Measures.SequenceEqual([.. ElkDiffTarget.Stages, ElkDifferential.Error]));
		Verify(() => ElkDiffTarget.Parse("S5").Measures.SequenceEqual(["S5", ElkDifferential.Error]));
		Verify(() => ElkDiffTarget.Parse("S5").Name == "layered engine's S5");
		Throws<ArgumentException>(() => ElkDiffTarget.Parse("S9"));
		Throws<ArgumentException>(() => ElkDiffTarget.Parse("elk"));
	}

	[Test]
	public void AStageTargetNamesAFindByTheFirstStageThatFails()
	{
		var record = Agreeing(ElkDifferential.Generate(1, 0).Text())!;
		ElkDiffTarget Target(params ElkStageEntry[] entries) => ElkDiffTarget.StageEntries("fake", entries);
		ElkStageEntry Entry(string stage, bool? passed) => new(stage, "fake " + stage, _ => passed);

		var later = Target(Entry("S3", false), Entry("S2", false), Entry("S1", null)).Difference(record, ["S1", "S2", "S3"]);
		var outside = Target(Entry("S3", false), Entry("S2", false)).Difference(record, ["S3"]);
		var passing = Target(Entry("S2", true), Entry("S3", null)).Difference(record, ["S2", "S3"]);
		var thrown = Target(new ElkStageEntry("S4", "thrower", _ => throw new InvalidOperationException("no ports"))).Difference(record, ["S4"]);

		Verify(() => later?.Measure == "S2");
		Verify(() => later?.Failure == "Layering, fake S2, fails Same layers");
		Verify(() => outside?.Measure == "S3");
		Verify(() => passing == null);
		Verify(() => thrown?.Measure == "S4");
		Verify(() => thrown?.Failure == "Ports, thrower, throws InvalidOperationException: no ports");
	}

	[Test]
	public void TheLayeredEngineIsComparedOnNestedGraphs()
	{
		if (!ProbeInstalled)
		{
			return;
		}

		using var probe = new ElkProbeProcess(CorpusCheck.RepositoryRoot, TimeSpan.FromSeconds(30));
		var target = ElkDiffTarget.Layered();

		var run = ElkDifferential.Run(10, 2, 1, text => probe.Layout(text, out _), target, target.Measures, 60);

		Verify(() => run.Compared == 10);
		Verify(() => run.NestedCompared == 10);
		Verify(() => run.Finds.All(f => target.Measures.Contains(f.Measure)));
	}

	[Test]
	public void TheReportListsEachDistinctSmallestGraphOnce()
	{
		var smallest = new ProbeGraph("DOWN", [new ProbeNode("n0", 60, 45)], []);
		var original = new ProbeGraph("DOWN", [new ProbeNode("n0", 60, 45), new ProbeNode("n1", 60, 45)], []);
		var nested = new ProbeGraph("DOWN", [new ProbeNode("n0", 60, 45, "g0")], [], [new ProbeContainer("g0", ProbeGraph.Root, 30, null, true)]);
		var run = new ElkDifferentialRun(9, 0.5, 10, 9, 4, 1, [
			new ElkFind(2, "boxes", "the canvas is 1 x 1, ELK's is 2 x 2", original, smallest, 5),
			new ElkFind(4, "boxes", "the canvas is 1 x 1, ELK's is 2 x 2", original, smallest, 6),
			new ElkFind(5, "boxes", "the canvas is 3 x 3, ELK's is 2 x 2", nested, nested, 7),
		]);

		var text = ElkDifferentialReport.Render(run, Dagre);
		var lines = text.Split('\n');

		Verify(lines.Contains("Seed 9, nested share 0.5: 10 random graphs, 9 laid out by ELK and 1 refused by elkjs. The dagre port differs from ELK on 3 of them, which shrink to 2 distinct graphs."), text);
		Verify(lines.Contains("Of the compared graphs 4 have a container. The dagre port differs on 1 of those, and 1 finds shrink to a graph that still has one."), text);
		Verify(lines.Contains("## boxes"), text);
		Verify(lines.Contains("the canvas is 1 x 1, ELK's is 2 x 2. From graph 2, 4, shrunk from 2 nodes, 0 edges and 0 containers to 1 nodes, 0 edges and 0 containers in 5 tests, `finds/boxes/2.txt`:"), text);
		Verify(() => text.IndexOf("graph 5", StringComparison.Ordinal) < text.IndexOf("graph 2, 4", StringComparison.Ordinal));
		Verify(() => lines.Count(l => l == "node\tn0\troot\t60\t45") == 1);
		Verify(() => ElkDifferentialReport.FindText(run, run.Finds[0]).StartsWith("# elk-diff seed 9 nested 0.5 graph 2: boxes: ", StringComparison.Ordinal));
	}

	[Test]
	public void TheProbeLaysOutARecordedGraphAsELKDid()
	{
		if (!ProbeInstalled)
		{
			return;
		}

		var path = Path.Combine(CorpusCheck.CorpusRoot, "flowchart", "docs-flowchart-007.elk.txt");
		var recorded = ElkRecords.Read(path)[0];
		using var probe = new ElkProbeProcess(CorpusCheck.RepositoryRoot, TimeSpan.FromSeconds(30));

		var record = probe.Layout(File.ReadAllText(path), out var error);
		var refused = probe.Layout("node\troot\nedge\te\troot\ta\tb\n", out var refusal);

		Verify(() => error == null);
		Verify(record is not null);
		Verify(() => record!.Output.Places.SequenceEqual(recorded.Output.Places));
		Verify(() => record!.Output.Routes.Count == recorded.Output.Routes.Count);
		Verify(() => refused == null);
		Verify(() => refusal != null);
	}

	/// <summary>g0 in the root holds a and g1, which holds b. c is in the root, with an edge from a and edges to and from the containers.</summary>
	private static ProbeGraph Nested() => new(
		"DOWN",
		[new ProbeNode("a", 60, 45, "g0"), new ProbeNode("b", 60, 45, "g1"), new ProbeNode("c", 60, 45)],
		[new ProbeEdge("e0", "a", "c", 0, 0), new ProbeEdge("e1", "c", "g1", 0, 0), new ProbeEdge("e2", "g0", "c", 0, 0)],
		[new ProbeContainer("g0", ProbeGraph.Root, 30, "RIGHT", true), new ProbeContainer("g1", "g0", 30, null, true)]);

	/// <summary>
	/// A fake ELK that lays a graph out as the dagre port does, except that each edge into a node with two incoming edges
	/// gets one more bend.
	/// </summary>
	private static ElkRecord? BendsIntoAJoin(string text) => Fake(text, 1, 0);

	/// <summary>A fake ELK that lays a graph out as the dagre port does.</summary>
	private static ElkRecord? Agreeing(string text) => Fake(text, 0, 0);

	/// <summary>A fake ELK that lays a graph out as the dagre port does, on a canvas 50 wider when the graph has a container.</summary>
	private static ElkRecord? WiderWhenNested(string text) => Fake(text, 0, 50);

	/// <summary>The input of a graph's text, as the records read it.</summary>
	private static ElkInput Input(string text) => ElkRecords.Parse(["layout\t1", .. text.Split('\n'), "result"], "fake")[0].Input;

	/// <summary>
	/// A record of the graph's text with the dagre port's layout as ELK's result. Each edge into a node with two or more
	/// incoming edges is drawn as a staircase with <paramref name="extra"/> more bends than dagre's route, and a graph
	/// with a container gets a canvas <paramref name="wider"/> wider.
	/// </summary>
	private static ElkRecord Fake(string text, int extra, double wider)
	{
		var input = Input(text);
		var graph = new ElkInputGraph(input);
		var layout = ElkDiffTarget.DagreLayout(graph);
		var incoming = graph.Edges.GroupBy(e => e.Target, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
		var width = layout.Width + (graph.Clusters.Count > 0 ? wider : 0);
		var places = new List<ElkPlace> { new("root", null, 0, 0, width, layout.Height) };
		places.AddRange(graph.Nodes.Where(n => layout.Boxes.ContainsKey(n.Id)).Select(n => new ElkPlace(n.Id, "root", layout.Boxes[n.Id].X, layout.Boxes[n.Id].Y, layout.Boxes[n.Id].Width, layout.Boxes[n.Id].Height)));
		var routes = graph.Edges
			.Where(e => layout.Edges.ContainsKey(e.Id))
			.Select(e => Route(e.Id, layout.Edges[e.Id], incoming[e.Target] >= 2 ? extra : 0))
			.ToList();
		return new ElkRecord(1, input, new ElkOutput(places, [], [], routes));
	}

	private static ElkRoute Route(string id, IReadOnlyList<(double X, double Y)> points, int extra)
	{
		var drawn = points;
		if (extra > 0)
		{
			var bends = ElkLayoutComparer.Bends(points) + extra;
			var staircase = new List<(double X, double Y)>();
			for (var i = 0; i < bends + 2; i++)
			{
				staircase.Add(((i + 1) / 2 * 10, i / 2 * 10));
			}

			drawn = staircase;
		}

		var section = drawn.Count < 2
			? new ElkSection(id + "_s0", null, null, [], [], [], [], [])
			: new ElkSection(id + "_s0", drawn[0], drawn[^1], [.. drawn.Skip(1).Take(drawn.Count - 2)], [], [], [], []);
		return new ElkRoute(id, "root", "root", [], [section]);
	}
}
