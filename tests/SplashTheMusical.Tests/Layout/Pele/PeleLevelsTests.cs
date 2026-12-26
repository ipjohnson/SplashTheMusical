using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Layout.Pele;

/// <summary>
/// <c>layout: dread.levels.next</c>, which <see cref="PeleLayoutEngine.Levels"/> lays out with each level's order decided
/// on its own. These are the tests of <c>DreadLevelsTests</c>, which hold today's <c>dread.levels</c>, on the new engine.
/// </summary>
public class PeleLevelsTests
{
	private const double Eps = 0.01;

	/// <summary>Groups two deep, edges that cross one and two frames, labels, a node outside every group and a feedback edge.</summary>
	private const string Nested = """
		  user([Shopper]) --> web
		  admin([Operator]) --> console
		  subgraph edge[Edge]
		    subgraph fronts[Front ends]
		      web[Web]
		      console[Console]
		    end
		    gateway[Gateway]
		  end
		  web --> gateway
		  console --> gateway
		  subgraph shop[Shop]
		    orders[Orders] --> db[(Orders DB)]
		    cart[Cart]
		  end
		  gateway --> orders
		  gateway -->|add| cart
		  subgraph platform[Platform]
		    bus{{Bus}} --> mail[Mail]
		    logs[Logs]
		  end
		  orders -->|placed| bus
		  gateway --> logs
		  orders --> logs
		  logs --> admin
		""";

	private const string State = """
		stateDiagram-v2
		  [*] --> Idle
		  Idle --> Busy : start
		  state Busy {
		    [*] --> Working
		    Working --> Done
		  }
		  Busy --> [*]
		""";

	[VerifyTest]
	public void TheLayoutNameReachesTheEngineWithNoWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var levels = Mermaid.Default.RenderSvg(Flowchart("LR"), new RenderOptions { Diagnostics = diagnostics });
		var dread = Mermaid.Default.RenderSvg(Flowchart("LR").Replace("dread.levels.next", "dread.next", StringComparison.Ordinal));

		diagnostics.Should().BeEmpty();
		levels.Should().NotBe(dread);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("RL")]
	[Row("BT")]
	public void EveryRouteIsSquareAndEndsOnItsNodes(string direction)
	{
		var graph = Lay(Flowchart(direction));
		var problems = new List<string>();

		Square(graph, problems);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	public void NothingOverlapsAndEveryMemberIsInsideItsFrame(string direction)
	{
		var graph = Lay(Flowchart(direction));
		var problems = new List<string>();

		for (var a = 0; a < graph.Nodes.Count; a++)
		{
			var node = graph.Nodes[a];
			for (var b = a + 1; b < graph.Nodes.Count; b++)
			{
				if (Overlap(Box(node), Box(graph.Nodes[b])))
				{
					problems.Add($"{node.Id} overlaps {graph.Nodes[b].Id}");
				}
			}

			if (node.Group >= 0 && !Inside(Box(node), Box(graph.Groups[node.Group])))
			{
				problems.Add($"{node.Id} is outside {graph.Groups[node.Group].Id}");
			}
		}

		for (var a = 0; a < graph.Groups.Count; a++)
		{
			var group = graph.Groups[a];
			if (group.Group >= 0 && !Inside(Box(group), Box(graph.Groups[group.Group])))
			{
				problems.Add($"{group.Id} is outside {graph.Groups[group.Group].Id}");
			}

			for (var b = a + 1; b < graph.Groups.Count; b++)
			{
				if (graph.Groups[b].Group == group.Group && Overlap(Box(group), Box(graph.Groups[b])))
				{
					problems.Add($"{group.Id} overlaps {graph.Groups[b].Id}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("LR", "shop")]
	[Row("LR", "edge")]
	[Row("TB", "platform")]
	[Row("TB", "fronts")]
	public void ACollapsedGroupKeepsTheOrderOfItsLevel(string direction, string collapsed)
	{
		var open = Lay(Flowchart(direction));
		var closed = Lay(Flowchart(direction) + $"  {collapsed}@{{ view: collapsed }}\n", collapsed);
		var before = Boxes(open);
		var after = Boxes(closed);
		var problems = new List<string>();

		closed.Nodes.Exists(node => node.Id == collapsed).Should().BeTrue();
		closed.Groups.Exists(group => group.Id == collapsed).Should().BeFalse();
		var level = Level(open, collapsed);
		foreach (var a in level)
		{
			foreach (var b in level)
			{
				if (a == b || !after.ContainsKey(a) || !after.ContainsKey(b))
				{
					continue;
				}

				// The engine keeps the order of the ranks, and the order of the items of each rank. Two items of
				// different ranks may pass each other across the flow when a group between them changes size, which
				// today's dread.levels does not let them do on these cases, so across the flow only the pairs that
				// share a rank are held.
				var (one, other) = (before[a], before[b]);
				var across = direction is "LR" or "RL";
				var sameColumn = Math.Abs(one.X - other.X) < (one.Width + other.Width) / 2;
				var sameRow = Math.Abs(one.Y - other.Y) < (one.Height + other.Height) / 2;
				if ((across || sameRow) && one.X + (one.Width / 2) <= other.X - (other.Width / 2) && after[a].X >= after[b].X)
				{
					problems.Add($"{a} was left of {b}");
				}

				if ((!across || sameColumn) && one.Y + (one.Height / 2) <= other.Y - (other.Height / 2) && after[a].Y >= after[b].Y)
				{
					problems.Add($"{a} was above {b}");
				}
			}
		}

		level.Count.Should().BeGreaterThan(1);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheMarginIsRoomRoundAGroupAndTheStripRoomInsideItsFrame()
	{
		LayoutGraph With(DreadConfig? dread)
		{
			var graph = Lay(Flowchart("TB"));
			PeleLayoutEngine.Levels.LayoutWith(graph, dread, CancellationToken.None);
			return graph;
		}

		var usual = With(null);
		var apart = With(new DreadConfig { Levels = new DreadLevelsConfig { Margin = 60 } });
		var roomy = With(new DreadConfig { Levels = new DreadLevelsConfig { Strip = 50 } });
		var shop = usual.Groups.FindIndex(group => group.Id == "shop");

		apart.Groups[shop].Width.Should().Be(usual.Groups[shop].Width);
		apart.Height.Should().BeGreaterThan(usual.Height);
		roomy.Groups[shop].Width.Should().Be(usual.Groups[shop].Width + 100);
		roomy.Groups[shop].Height.Should().Be(usual.Groups[shop].Height + 100);
	}

	[VerifyTest]
	public void ARenderWithCollapseInPlayIsLaidOutByLevelsWithoutNamingTheLayout()
	{
		var levels = Flowchart("LR");
		var next = levels.Replace("dread.levels.next", "dread.next", StringComparison.Ordinal);
		const string Collapsed = "  shop@{ view: collapsed }\n";
		var none = new RenderOptions { CollapsedGroups = [] };
		var shop = new RenderOptions { CollapsedGroups = ["shop"] };

		// A host that gives the collapsed groups, even none, and a source that collapses one.
		Mermaid.Default.RenderSvg(next, none).Should().Be(Mermaid.Default.RenderSvg(levels, none));
		Mermaid.Default.RenderSvg(next, shop).Should().Be(Mermaid.Default.RenderSvg(levels, shop));
		Mermaid.Default.RenderSvg(next + Collapsed).Should().Be(Mermaid.Default.RenderSvg(levels + Collapsed));

		// With no collapse in play the order comes from the whole diagram.
		Mermaid.Default.RenderSvg(next).Should().NotBe(Mermaid.Default.RenderSvg(levels));
		Mermaid.Default.RenderSvg(next).Should().NotBe(Mermaid.Default.RenderSvg(next, none));
	}

	[VerifyTest]
	public void ACollapsedGroupsEdgesAreSquareToo()
	{
		var graph = Lay(Flowchart("LR") + "  shop@{ view: collapsed }\n  fronts@{ view: collapsed }\n", "shop", "fronts");
		var problems = new List<string>();

		Square(graph, problems);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheSameSourceGivesTheSameDrawing()
	{
		var one = Lay(Flowchart("LR"));
		var two = Lay(Flowchart("LR"));

		for (var v = 0; v < one.Nodes.Count; v++)
		{
			two.Nodes[v].X.Should().Be(one.Nodes[v].X);
			two.Nodes[v].Y.Should().Be(one.Nodes[v].Y);
		}

		for (var e = 0; e < one.Edges.Count; e++)
		{
			VerifyEquivalent(two.Edges[e].Points, one.Edges[e].Points);
		}
	}

	[VerifyTest]
	public void AStateDiagramIsLaidOutByLevels()
	{
		var graph = Lay("---\nconfig:\n  layout: dread.levels.next\n---\n" + State);
		var problems = new List<string>();

		Square(graph, problems);

		graph.Groups.Should().NotBeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ACancelledTokenStopsTheLayout()
	{
		using var source = new CancellationTokenSource();
		source.Cancel();

		Throws<OperationCanceledException>(() => Mermaid.Default.RenderSvg(Flowchart("LR"), new RenderOptions { Limits = ResourceLimits.Unlimited }, source.Token));
	}

	private static string Flowchart(string direction) => $"---\nconfig:\n  layout: dread.levels.next\n---\nflowchart {direction}\n{Nested}\n";

	/// <summary>Lays <paramref name="source"/> out, where the groups of the ids of <paramref name="collapsed"/> are drawn as one node each.</summary>
	private static LayoutGraph Lay(string source, params string[] collapsed)
	{
		var recorder = new Recorder();
		new Mermaid(layoutEngines: [recorder]).RenderSvg(source, new RenderOptions { Limits = ResourceLimits.Unlimited });
		var graph = Single(recorder.Graphs);
		foreach (var id in collapsed)
		{
			// The engine is given a collapsed group as a node, and is told nothing more about it.
			graph.Nodes.Exists(node => node.Id == id).Should().BeTrue();
		}

		return graph;
	}

	/// <summary>Every segment of every route is level or upright, and a route's two ends are on its nodes' boxes.</summary>
	private static void Square(LayoutGraph graph, List<string> problems)
	{
		foreach (var edge in graph.Edges)
		{
			if (edge.Points.Count < 2)
			{
				problems.Add($"{edge.Id} has {edge.Points.Count} points");
				continue;
			}

			for (var i = 0; i + 1 < edge.Points.Count; i++)
			{
				if (Math.Abs(edge.Points[i].X - edge.Points[i + 1].X) > Eps && Math.Abs(edge.Points[i].Y - edge.Points[i + 1].Y) > Eps)
				{
					problems.Add($"{edge.Id} slants from {edge.Points[i]} to {edge.Points[i + 1]}");
				}
			}

			if (edge.Source >= 0 && edge.Source != edge.Target && !On(edge.Points[0], Box(graph.Nodes[edge.Source])))
			{
				problems.Add($"{edge.Id} starts off {graph.Nodes[edge.Source].Id} at {edge.Points[0]}");
			}

			if (edge.Target >= 0 && edge.Source != edge.Target && !On(edge.Points[^1], Box(graph.Nodes[edge.Target])))
			{
				problems.Add($"{edge.Id} ends off {graph.Nodes[edge.Target].Id} at {edge.Points[^1]}");
			}
		}
	}

	/// <summary>The ids of the nodes and groups that share the level of group or node <paramref name="id"/>.</summary>
	private static List<string> Level(LayoutGraph graph, string id)
	{
		var group = graph.Groups.FindIndex(g => g.Id == id);
		var parent = graph.Groups[group].Group;
		var level = new List<string>();
		foreach (var node in graph.Nodes)
		{
			if (node.Group == parent)
			{
				level.Add(node.Id);
			}
		}

		foreach (var other in graph.Groups)
		{
			if (other.Group == parent)
			{
				level.Add(other.Id);
			}
		}

		return level;
	}

	private static Dictionary<string, (double X, double Y, double Width, double Height)> Boxes(LayoutGraph graph)
	{
		var boxes = new Dictionary<string, (double X, double Y, double Width, double Height)>(StringComparer.Ordinal);
		foreach (var node in graph.Nodes)
		{
			boxes[node.Id] = Box(node);
		}

		foreach (var group in graph.Groups)
		{
			boxes[group.Id] = Box(group);
		}

		return boxes;
	}

	private static (double X, double Y, double Width, double Height) Box(LayoutNode node) => (node.X, node.Y, node.Width, node.Height);

	private static (double X, double Y, double Width, double Height) Box(LayoutGroup group) => (group.X, group.Y, group.Width, group.Height);

	private static bool Overlap((double X, double Y, double Width, double Height) a, (double X, double Y, double Width, double Height) b) =>
		Math.Abs(a.X - b.X) < ((a.Width + b.Width) / 2) - Eps && Math.Abs(a.Y - b.Y) < ((a.Height + b.Height) / 2) - Eps;

	private static bool Inside((double X, double Y, double Width, double Height) a, (double X, double Y, double Width, double Height) b) =>
		Math.Abs(a.X - b.X) <= ((b.Width - a.Width) / 2) + Eps && Math.Abs(a.Y - b.Y) <= ((b.Height - a.Height) / 2) + Eps;

	private static bool On(LayoutPoint point, (double X, double Y, double Width, double Height) box) =>
		Math.Abs(point.X - box.X) <= (box.Width / 2) + 1 && Math.Abs(point.Y - box.Y) <= (box.Height / 2) + 1;

	private sealed class Recorder : ILayoutEngine
	{
		public List<LayoutGraph> Graphs { get; } = [];

		public string Name => GraphLayoutChoice.DreadLevelsNext;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Graphs.Add(graph);
			PeleLayoutEngine.Levels.Layout(graph, cancellationToken);
		}
	}
}
