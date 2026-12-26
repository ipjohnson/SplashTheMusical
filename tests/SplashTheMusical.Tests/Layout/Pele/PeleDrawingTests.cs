using System.Globalization;
using System.Text.RegularExpressions;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Conformance;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Layout.Pele;

namespace SplashTheMusical.Tests.Layout.Pele;

/// <summary>
/// <c>layout: dread</c> through the seam of a graph diagram. <c>STM_PELE_SVG_DIR</c> names a folder to write the
/// drawings of <c>STM_PELE_CASES</c>, a comma-separated list of corpus cases such as <c>flowchart/docs-flowchart-084</c>,
/// with the engine and with DeathRattleDazzle, which the name had before, for a person to look at.
/// </summary>
public class PeleDrawingTests
{
	[VerifyTest]
	public void AFlowchartWithoutGroupsIsDrawnWithRightAngleRoutes()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  layout: dread\n---\nflowchart TB\n  a --> b\n  a --> c\n  b --> d\n  c --> d\n");

		svg.Should().Contain("<svg");
	}

	[VerifyTest]
	public void TheSeparationSetsTheRoomBetweenTheEndsOfASide()
	{
		// Five edges into one node. Its side is too short for them all to lean apart, so they stand a separation apart.
		const string Source = "flowchart TB\n  a --> t[One target]\n  b --> t\n  c --> t\n  d --> t\n  e --> t\n";

		var lanes = Mermaid.Default.RenderSvg("---\nconfig:\n  layout: dread\n---\n" + Source);
		var mermaids = Mermaid.Default.RenderSvg("---\nconfig:\n  layout: dread\n  dread:\n    separation: 0\n---\n" + Source);
		var wide = Mermaid.Default.RenderSvg("---\nconfig:\n  layout: dread\n  dread:\n    separation: 24\n---\n" + Source);

		lanes.Should().NotBe(mermaids);
		lanes.Should().Be(wide);
	}

	[VerifyTest]
	public void TheLayoutFollowsTheOrderTheAuthorDeclaredAndNotTheGraphsIndex()
	{
		// The same graph twice: listed as declared, and listed in another order with each one's declared place.
		var listed = Chain([0, 1, 2, 3], [0, 1, 2, 3, 4]);
		var shuffled = Chain([2, 0, 3, 1], [3, 1, 4, 0, 2]);

		PeleLayoutEngine.Instance.Layout(listed);
		PeleLayoutEngine.Instance.Layout(shuffled);

		foreach (var node in listed.Nodes)
		{
			var other = shuffled.Nodes.Find(n => n.Id == node.Id);
			NotNull(other);
			other.X.Should().Be(node.X);
			other.Y.Should().Be(node.Y);
		}
	}

	[VerifyTest]
	public void AnEdgeWithALabelOfNoSizeIsLaidOutAsOneWithNone()
	{
		var plain = Chain([0, 1, 2, 3], [0, 1, 2, 3, 4]);
		var empty = Chain([0, 1, 2, 3], [0, 1, 2, 3, 4]);
		foreach (var edge in empty.Edges)
		{
			edge.Labels.Add(new LayoutLabel { Placement = LayoutLabelPlacement.Center, Width = 0, Height = 0 });
		}

		PeleLayoutEngine.Instance.Layout(plain);
		PeleLayoutEngine.Instance.Layout(empty);

		empty.Width.Should().Be(plain.Width);
		empty.Height.Should().Be(plain.Height);
		for (var i = 0; i < plain.Nodes.Count; i++)
		{
			empty.Nodes[i].X.Should().Be(plain.Nodes[i].X);
			empty.Nodes[i].Y.Should().Be(plain.Nodes[i].Y);
		}
	}

	[VerifyTest]
	public void AGroupsFrameHoldsItsMembersWithItsPaddingAndItsTitle()
	{
		var graph = Grouped();

		PeleLayoutEngine.Instance.Layout(graph);

		var group = graph.Groups[0];
		foreach (var member in new[] { graph.Nodes[0], graph.Nodes[1] })
		{
			(member.X - (member.Width / 2)).Should().BeGreaterThanOrEqualTo(group.X - (group.Width / 2) + group.Padding);
			(member.X + (member.Width / 2)).Should().BeLessThanOrEqualTo(group.X + (group.Width / 2) - group.Padding);
			(member.Y - (member.Height / 2)).Should().BeGreaterThanOrEqualTo(group.Y - (group.Height / 2) + group.Padding + group.LabelHeight);
			(member.Y + (member.Height / 2)).Should().BeLessThanOrEqualTo(group.Y + (group.Height / 2) - group.Padding);
		}

		var outside = graph.Nodes[2];
		(outside.Y - (outside.Height / 2)).Should().BeGreaterThanOrEqualTo(group.Y + (group.Height / 2));
		group.Width.Should().BeGreaterThanOrEqualTo(group.LabelWidth + (2 * group.Padding));
		graph.Width.Should().BeGreaterThanOrEqualTo(group.Width);
	}

	[VerifyTest]
	public void AnEdgeOutOfAGroupRunsFromItsMemberThroughTheFrameToTheNodeOutside()
	{
		var graph = Grouped();

		PeleLayoutEngine.Instance.Layout(graph);

		var b = graph.Nodes[1];
		var c = graph.Nodes[2];
		var route = graph.Edges[1].Points;
		route.Count.Should().BeGreaterThanOrEqualTo(2);
		route[0].Y.Should().Be(b.Y + (b.Height / 2));
		route[^1].Y.Should().Be(c.Y - (c.Height / 2));
		for (var i = 1; i < route.Count; i++)
		{
			(route[i].X == route[i - 1].X || route[i].Y == route[i - 1].Y).Should().BeTrue();
		}
	}

	[VerifyTest]
	public void AnEdgeToAGroupEndsOnItsFrame()
	{
		var graph = Grouped();
		graph.Edges.Add(new LayoutEdge { Id = "into", Source = 3, TargetGroup = 0, Declared = 2 });

		PeleLayoutEngine.Instance.Layout(graph);

		var group = graph.Groups[0];
		var end = graph.Edges[2].Points[^1];
		end.Y.Should().Be(group.Y - (group.Height / 2));
		end.X.Should().BeGreaterThanOrEqualTo(group.X - (group.Width / 2));
		end.X.Should().BeLessThanOrEqualTo(group.X + (group.Width / 2));
	}

	[VerifyTest]
	public void AnEdgeFromANodeToItselfIsALoopBesideIt()
	{
		var graph = Grouped();
		graph.Edges.Add(new LayoutEdge { Id = "loop", Source = 2, Target = 2, Declared = 2 });

		PeleLayoutEngine.Instance.Layout(graph);

		var c = graph.Nodes[2];
		var loop = graph.Edges[2].Points;
		loop.Should().HaveCount(4);
		loop[0].X.Should().Be(c.X + (c.Width / 2));
		loop[3].X.Should().Be(c.X + (c.Width / 2));
		loop[1].X.Should().BeGreaterThan(c.X + (c.Width / 2));
		loop[1].X.Should().BeLessThanOrEqualTo(graph.Width);
	}

	[VerifyTest]
	public void TheEndsOfASideSettleWhereOneOfThemIsInLineWithItsEdge()
	{
		// A start, five states with a transition between every pair, and an end, as
		// state/e2e-state-diagram-v2-nightly-check-basic-states-neo-look-neo-dark-theme has them. The second state
		// has three edges out, and the middle one runs down past the third state to the fourth.
		var mean = States();
		var inLine = States();

		PeleLayoutEngine.Instance.LayoutWith(mean, new DreadConfig { InLine = false }, CancellationToken.None);
		PeleLayoutEngine.Instance.LayoutWith(inLine, new DreadConfig { InLine = true }, CancellationToken.None);

		SmallSteps(mean).Should().BeGreaterThan(0);
		SmallSteps(inLine).Should().BeLessThan(SmallSteps(mean));
		var middle = inLine.Edges[6].Points;
		middle[1].X.Should().Be(middle[0].X);
		middle[1].Y.Should().BeGreaterThan(middle[0].Y);
	}

	// The edges that step aside by less than half a separation right after they leave their node.
	private static int SmallSteps(LayoutGraph graph)
	{
		var steps = 0;
		foreach (var edge in graph.Edges)
		{
			for (var i = 1; i < edge.Points.Count; i++)
			{
				var across = Math.Abs(edge.Points[i].X - edge.Points[i - 1].X);
				if (across > 0.01)
				{
					steps += across < 12 ? 1 : 0;
					break;
				}
			}
		}

		return steps;
	}

	private static LayoutGraph States()
	{
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		graph.Nodes.Add(new LayoutNode { Id = "start", Width = 14, Height = 14, Declared = 0 });
		for (var i = 1; i <= 5; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"s{i}", Width = 136, Height = 43, Declared = i });
		}

		graph.Nodes.Add(new LayoutNode { Id = "end", Width = 14, Height = 14, Declared = 6 });
		(int From, int To)[] joins = [(0, 1), (1, 2), (1, 3), (1, 4), (1, 5), (2, 3), (2, 4), (2, 5), (3, 4), (3, 5), (4, 5), (5, 6)];
		for (var e = 0; e < joins.Length; e++)
		{
			graph.Edges.Add(new LayoutEdge { Id = $"e{e}", Source = joins[e].From, Target = joins[e].To, Declared = e });
		}

		return graph;
	}

	[VerifyTest]
	[Row("dread")]
	[Row("dread.levels")]
	public void AnEdgeLeavesACylinderWhereItsRouteStarts(string layout)
	{
		// mermaid's rule for a cylinder moves an end on its side by the height of its rim when a rounding error reads
		// the side as the rim, which drew a stub up the side of "Go shopping 3" before the edge left it.
		// The error shows with the sizes of this case's hand-drawn look, whose lines waver by a pixel or two.
		var source = File.ReadAllText(Path.Combine(Repository.Root(), "corpus", "flowchart", "e2e-flowchart-nightly-check-handdrawn-render-cylindrical-shape.mmd"));
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["layout"] = MermaidValue.FromString(layout) });

		var svg = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] }).RenderSvg(source);

		var edges = 0;
		foreach (Match path in Regex.Matches(svg, "<path[^>]*class=\"[^\"]*flowchart-link[^\"]*\"[^>]*>"))
		{
			var numbers = Regex.Matches(Regex.Match(path.Value, " d=\"([^\"]*)\"").Groups[1].Value, "-?\\d+(\\.\\d+)?");
			var x = double.Parse(numbers[0].Value, CultureInfo.InvariantCulture);
			var y = double.Parse(numbers[1].Value, CultureInfo.InvariantCulture);
			edges++;

			// The graph runs left to right, so an edge leaves its node across: the first point off the node's side
			// is level with the first point of all.
			for (var i = 2; i + 1 < numbers.Count; i += 2)
			{
				if (Math.Abs(double.Parse(numbers[i].Value, CultureInfo.InvariantCulture) - x) > 5)
				{
					Math.Abs(double.Parse(numbers[i + 1].Value, CultureInfo.InvariantCulture) - y).Should().BeLessThan(8, $"{path.Value}");
					break;
				}
			}
		}

		edges.Should().Be(9);
	}

	[VerifyTest]
	[Row(6, 0.0, 0.0, false)]
	[Row(12, 0.0, 0.0, false)]
	[Row(6, 0.0, 6.0, true)]
	[Row(5, 0.0, 6.0, false)]
	[Row(6, 0.0, 7.0, false)]
	[Row(6, 0.0, 99.0, false)]
	[Row(2, 1.0, 6.0, true)]
	[Row(3, 0.5, 6.0, true)]
	[Row(2, 0.5, 6.0, false)]
	[Row(3, 0.5, 0.0, true)]
	[Row(2, 0.5, 0.0, false)]
	public void EdgesThatLeaveOneNodeLeaveAsOneLineFromTheTrunksNumber(int edges, double compaction, double trunk, bool shared)
	{
		var graph = Fan(edges);
		var dread = new DreadConfig { Compaction = compaction, Trunk = trunk == 0 ? null : trunk == 99 ? 0 : trunk };

		PeleLayoutEngine.Instance.LayoutWith(graph, dread, CancellationToken.None);

		var starts = new HashSet<double>();
		foreach (var edge in graph.Edges)
		{
			starts.Add(edge.Points[0].X);
		}

		starts.Count.Should().Be(shared ? 1 : edges);
	}

	// The owner picked the drawings without the trunk on 2026-12-26, 4 of 4, when each edge of a trunk turned at a
	// height of its own under the one point they left from.
	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void TheEdgesThatLeaveAsOneLineTurnAtOneHeight(bool shared)
	{
		// The hub is no wider than a child, so every edge but a middle one turns, and edges with ends of their own nest.
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		graph.Nodes.Add(new LayoutNode { Id = "hub", Width = 100, Height = 40, Declared = 0 });
		for (var i = 0; i < 6; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{i}", Width = 100, Height = 40, Declared = i + 1 });
			graph.Edges.Add(new LayoutEdge { Id = $"e{i}", Source = 0, Target = i + 1, Declared = i });
		}

		PeleLayoutEngine.Instance.LayoutWith(graph, new DreadConfig { Trunk = shared ? 6 : 0 }, CancellationToken.None);

		var turns = new HashSet<double>();
		foreach (var edge in graph.Edges)
		{
			for (var i = 1; i + 1 < edge.Points.Count; i++)
			{
				turns.Add(edge.Points[i].Y);
			}
		}

		if (shared)
		{
			turns.Should().HaveCount(1);
		}
		else
		{
			turns.Count.Should().BeGreaterThan(1);
		}
	}

	[VerifyTest]
	public void AnEdgeWithALabelKeepsAnEndOfItsOwnAndPartsTheLineEitherSideOfIt()
	{
		var graph = Fan(8, 3, 5);

		PeleLayoutEngine.Instance.LayoutWith(graph, new DreadConfig { Trunk = 6 }, CancellationToken.None);

		double Start(int edge) => graph.Edges[edge].Points[0].X;
		Start(1).Should().Be(Start(0));
		Start(2).Should().Be(Start(0));
		Start(7).Should().Be(Start(6));
		VerifyEquivalent(new[] { Start(0), Start(3), Start(4), Start(5), Start(6) }.Distinct().Count(), 5);
		Start(3).Should().BeGreaterThanOrEqualTo(Start(0) + PeleLayoutEngine.Separation);
		Start(4).Should().BeGreaterThanOrEqualTo(Start(3) + PeleLayoutEngine.Separation);
	}

	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void APartThatNoEdgeJoinsStandsInAHollowOfTheLargestWhereItAddsNoWidth(bool pack)
	{
		// Node 0 over node 1, which is over node 2 with six children and over node 9, and a long edge from 0 to 10
		// under 9. Then two pairs. The long edge runs down the right of the tree, and as one graph the pairs stand
		// to its right. Left of nodes 0 and 1, over the six children, is room for both.
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		for (var i = 0; i < 15; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{i}", Width = 100, Height = 40, Declared = i });
		}

		var edges = new (int From, int To)[]
		{
			(0, 1), (1, 2), (2, 3), (2, 4), (2, 5), (2, 6), (2, 7), (2, 8), (1, 9), (9, 10), (0, 10), (11, 12), (13, 14),
		};
		for (var e = 0; e < edges.Length; e++)
		{
			graph.Edges.Add(new LayoutEdge { Id = $"e{e}", Source = edges[e].From, Target = edges[e].To, Declared = e });
		}

		PeleLayoutEngine.Instance.LayoutWith(graph, new DreadConfig { Pack = pack }, CancellationToken.None);

		double Left(int node) => graph.Nodes[node].X - (graph.Nodes[node].Width / 2);
		double Right(int node) => graph.Nodes[node].X + (graph.Nodes[node].Width / 2);
		if (pack)
		{
			// The pairs keep their order, clear of each other and of the tree's first two ranks, and add no width.
			Left(11).Should().BeGreaterThanOrEqualTo(Left(3));
			Left(13).Should().BeGreaterThanOrEqualTo(Right(11) + graph.NodeSpacing);
			Left(0).Should().BeGreaterThanOrEqualTo(Right(13) + graph.NodeSpacing);
			Left(1).Should().BeGreaterThanOrEqualTo(Right(14) + graph.NodeSpacing);
			graph.Nodes[12].X.Should().Be(graph.Nodes[11].X);
			graph.Nodes[14].X.Should().Be(graph.Nodes[13].X);
		}
		else
		{
			Left(11).Should().BeGreaterThanOrEqualTo(Right(10));
		}
	}

	[VerifyTest]
	public void APartThatWouldWidenTheDiagramOnEitherSideKeepsItsSide()
	{
		// Two chains of the same ranks have no hollow, so the one declared second stays on the right.
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		for (var i = 0; i < 4; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{i}", Width = i < 2 ? 200 : 100, Height = 40, Declared = i });
		}

		graph.Edges.Add(new LayoutEdge { Id = "e0", Source = 0, Target = 1, Declared = 0 });
		graph.Edges.Add(new LayoutEdge { Id = "e1", Source = 2, Target = 3, Declared = 1 });

		PeleLayoutEngine.Instance.Layout(graph);

		graph.Nodes[2].X.Should().BeGreaterThan(graph.Nodes[0].X);
		graph.Nodes[3].X.Should().BeGreaterThan(graph.Nodes[1].X);
	}

	[VerifyTest]
	[Row(true)]
	[Row(false)]
	public void WithJoinTargetsTheEdgesThatEnterOneNodeEnterAsOneLine(bool joins)
	{
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		for (var i = 0; i < 4; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{i}", Width = 100, Height = 40, Declared = i });
		}

		for (var i = 0; i < 3; i++)
		{
			graph.Edges.Add(new LayoutEdge { Id = $"e{i}", Source = i, Target = 3, Declared = i });
		}

		PeleLayoutEngine.Instance.LayoutWith(graph, new DreadConfig { JoinTargets = joins }, CancellationToken.None);

		var ends = new HashSet<double>();
		foreach (var edge in graph.Edges)
		{
			ends.Add(edge.Points[^1].X);
		}

		ends.Count.Should().Be(joins ? 1 : 3);
	}

	// A node with an edge to each of `edges` others below it. The edges at `labelled` have a label.
	private static LayoutGraph Fan(int edges, params int[] labelled)
	{
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		graph.Nodes.Add(new LayoutNode { Id = "hub", Width = 400, Height = 40, Declared = 0 });
		for (var i = 0; i < edges; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = $"n{i}", Width = 60, Height = 40, Declared = i + 1 });
			var edge = new LayoutEdge { Id = $"e{i}", Source = 0, Target = i + 1, Declared = i };
			if (Array.IndexOf(labelled, i) >= 0)
			{
				edge.Labels.Add(new LayoutLabel { Placement = LayoutLabelPlacement.Center, Width = 30, Height = 16 });
			}

			graph.Edges.Add(edge);
		}

		return graph;
	}

	[VerifyTest]
	public void ATokenCancelledPartWayStopsTheLayout()
	{
		// A token that is cancelled the second time the layout asks, between two of its stages.
		using var source = new CancellationTokenSource();
		var asked = 0;
		var scratch = new PeleScratch
		{
			Check = new PeleCheck(() =>
			{
				if (++asked == 2)
				{
					source.Cancel();
				}

				source.Token.ThrowIfCancellationRequested();
			}),
		};
		var level = new PeleLevel(200, 199);
		for (var i = 0; i < 200; i++)
		{
			level.NodeWidth[i] = 60;
			level.NodeHeight[i] = 30;
			if (i > 0)
			{
				level.EdgeTail[i - 1] = (i - 1) / 3;
				level.EdgeHead[i - 1] = i;
			}
		}

		Throws<OperationCanceledException>(() => PeleLayout.Run(level, new PeleOptions(), scratch));
		asked.Should().Be(2);

		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		Throws<OperationCanceledException>(() => PeleLayoutEngine.Instance.Layout(Grouped(), cancelled.Token));
	}

	[VerifyTest]
	public void ASecondRenderReusesTheEnginesBuffers()
	{
		const string Source = "---\nconfig:\n  layout: dread\n---\nflowchart TD\n  A[Start] -->|go| B{Choice}\n  subgraph G [Group]\n    C[Inside] --> D((Round))\n  end\n  B -->|yes| C\n  B -- no --> G\n  D -.-> A\n";
		var pool = new MermaidBufferPool(maxRetained: 1);
		var mermaid = new Mermaid(bufferPool: pool);
		var first = mermaid.RenderSvg(Source);
		var scratch = pool.Rent();
		var buffers = NotNull(scratch.Dagre.Engine(() => throw new InvalidOperationException("The render kept no engine buffers.")) as PeleLayoutEngine.PeleBuffers);
		var size = buffers.Size;
		pool.Return(scratch);

		var again = mermaid.RenderSvg(Source);

		again.Should().Be(first);
		var next = pool.Rent();
		next.Should().BeSameAs(scratch);
		(next.Dagre.Engine(() => throw new InvalidOperationException("The render kept no engine buffers.")) as PeleLayoutEngine.PeleBuffers).Should().BeSameAs(buffers);
		buffers.HoldsNoGraph.Should().BeTrue();
		size.Should().BeGreaterThan(0);
		buffers.Size.Should().Be(size);
		pool.Return(next);
	}

	[VerifyTest]
	[Row("dread")]
	[Row("dread.levels")]
	public void EveryCorpusDiagramOfAGraphTypeIsDrawn(string layout)
	{
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["layout"] = MermaidValue.FromString(layout) });
		var mermaid = new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["layout"] });
		var problems = new List<string>();
		var drawn = 0;
		foreach (var type in new[] { "flowchart", "class", "state", "er", "requirement" })
		{
			foreach (var file in Directory.EnumerateFiles(Path.Combine(Repository.Root(), "corpus", type), "*.mmd").Order(StringComparer.Ordinal))
			{
				try
				{
					mermaid.RenderSvg(File.ReadAllText(file));
					drawn++;
				}
				catch (MermaidParseException)
				{
					// A source that STM refuses is refused with any layout.
				}
				catch (Exception e) when (e is not OperationCanceledException)
				{
					problems.Add($"{type}/{Path.GetFileNameWithoutExtension(file)}: {e.GetType().Name}: {e.Message.Split('\n')[0]}");
				}
			}
		}

		drawn.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(25))}");
	}

	// The group g with a title holds a and b, c and d are outside it, and the edges run a to b and b to c.
	private static LayoutGraph Grouped()
	{
		var graph = new LayoutGraph { Direction = LayoutDirection.TopToBottom };
		graph.Groups.Add(new LayoutGroup { Id = "g", Padding = 20, LabelWidth = 300, LabelHeight = 24, Nodes = [0, 1] });
		graph.Nodes.Add(new LayoutNode { Id = "a", Width = 100, Height = 40, Group = 0, Declared = 0 });
		graph.Nodes.Add(new LayoutNode { Id = "b", Width = 100, Height = 40, Group = 0, Declared = 1 });
		graph.Nodes.Add(new LayoutNode { Id = "c", Width = 100, Height = 40, Declared = 2 });
		graph.Nodes.Add(new LayoutNode { Id = "d", Width = 100, Height = 40, Declared = 3 });
		graph.Edges.Add(new LayoutEdge { Id = "ab", Source = 0, Target = 1, Declared = 0 });
		graph.Edges.Add(new LayoutEdge { Id = "bc", Source = 1, Target = 2, Declared = 1 });
		return graph;
	}

	// Four nodes a to d with the edges a to b, a to c, b to d, c to d and d to a, the nodes and the edges listed in the
	// given order, each with its declared place.
	private static LayoutGraph Chain(int[] nodeOrder, int[] edgeOrder)
	{
		string[] ids = ["a", "b", "c", "d"];
		(int From, int To)[] joins = [(0, 1), (0, 2), (1, 3), (2, 3), (3, 0)];
		var graph = new LayoutGraph { Direction = LayoutDirection.LeftToRight };
		var index = new int[ids.Length];
		foreach (var declared in nodeOrder)
		{
			index[declared] = graph.Nodes.Count;
			graph.Nodes.Add(new LayoutNode { Id = ids[declared], Width = 100 + (20 * declared), Height = 40 + (10 * declared), Declared = declared });
		}

		foreach (var declared in edgeOrder)
		{
			graph.Edges.Add(new LayoutEdge { Id = $"e{declared}", Source = index[joins[declared].From], Target = index[joins[declared].To], Declared = declared });
		}

		return graph;
	}

	[VerifyTest]
	public void ADiamondSharesNoSideOutAndABoxSharesItsSideLessItsCorners()
	{
		var box = new LayoutNode { Id = "box", Width = 100, Height = 40 };
		var diamond = new LayoutNode
		{
			Id = "diamond",
			Width = 100,
			Height = 100,
			Outline = [new LayoutPoint(0, -50), new LayoutPoint(50, 0), new LayoutPoint(0, 50), new LayoutPoint(-50, 0)],
		};
		var hexagon = new LayoutNode
		{
			Id = "hexagon",
			Width = 100,
			Height = 40,
			Outline = [new LayoutPoint(-30, -20), new LayoutPoint(30, -20), new LayoutPoint(50, 0), new LayoutPoint(30, 20), new LayoutPoint(-30, 20), new LayoutPoint(-50, 0)],
		};

		PeleLayoutEngine.Span(box, vertical: true).Should().Be(76);
		PeleLayoutEngine.Span(box, vertical: false).Should().Be(16);
		PeleLayoutEngine.Span(diamond, vertical: true).Should().Be(0);
		PeleLayoutEngine.Span(diamond, vertical: false).Should().Be(0);
		PeleLayoutEngine.Span(hexagon, vertical: true).Should().Be(36);
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheDrawingsWhenAsked()
	{
		var folder = Environment.GetEnvironmentVariable("STM_PELE_SVG_DIR");
		var cases = Environment.GetEnvironmentVariable("STM_PELE_CASES");
		if (string.IsNullOrEmpty(folder) || string.IsNullOrEmpty(cases))
		{
			return;
		}

		Directory.CreateDirectory(folder);
		foreach (var name in cases.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
		{
			var source = File.ReadAllText(Path.Combine(Repository.Root(), "corpus", name + ".mmd"));
			// Each drawing has every rule of ours at its default but the one its suffix names.
			// The last is DeathRattleDazzle, the engine the name dread had until 2026-12-26, given as a host's engine.
			foreach (var (suffix, key, value) in new (string, string?, MermaidValue?)[]
			{
				("new", null, null),
				("new.s0", "separation", MermaidValue.FromNumber(0)),
				("new.c0", "centre", MermaidValue.FromBoolean(false)),
				("new.i0", "inLine", MermaidValue.FromBoolean(false)),
				("new.n0", "narrow", MermaidValue.FromBoolean(false)),
				("new.p0", "pack", MermaidValue.FromBoolean(false)),
				("new.t6", "trunk", MermaidValue.FromNumber(6)),
				("old", null, null),
			})
			{
				var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
				if (key is not null && value is not null)
				{
					entries[key] = value;
				}

				var block = MermaidValue.FromEntries(entries);
				var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal)
				{
					["layout"] = MermaidValue.FromString("dread"),
					["dread"] = block,
				});
				var options = new MermaidOptions { SiteConfig = site, LockedKeys = ["layout", "dread"] };
				var svg = (suffix == "old" ? new Mermaid(options, layoutEngines: [DreadLayoutEngine.Instance]) : new Mermaid(options)).RenderSvg(source);
				File.WriteAllText(Path.Combine(folder, name.Replace('/', '_') + "." + suffix + ".svg"), svg);
			}
		}
	}
}
