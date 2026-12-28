using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The config's <c>dread.joinTargets</c>.</summary>
public class DreadJoinsTests
{
	private const double Eps = 0.01;

	/// <summary>Three plain edges and one with a label enter t, whose side has room for an end each, and two edges enter u.</summary>
	private const string FanIn = """
		  t[a target with a name long enough for four ends]
		  a --> t
		  b --> t
		  c --> t
		  d -->|kept| t
		  t --> u
		  a --> u

		""";

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("RL")]
	[Row("BT")]
	public void TheEdgesIntoOneNodeShareTheirLastLine(string direction)
	{
		var graph = Lay(direction, true);

		var ends = Ends(graph, "t", labelled: false);
		ends.Should().HaveCount(1);
		var befores = new HashSet<LayoutPoint>();
		foreach (var edge in Into(graph, "t", labelled: false))
		{
			befores.Add(edge.Points[^2]);
		}

		befores.Should().HaveCount(1);
	}

	[VerifyTest]
	public void AnEdgeWithALabelKeepsItsOwnLine()
	{
		var graph = Lay("TB", true);

		var plain = Single(Ends(graph, "t", labelled: false));
		var labelled = Single(Ends(graph, "t", labelled: true));

		labelled.Should().NotBe(plain);
	}

	[VerifyTest]
	public void WithoutTheKeyEveryEdgeHasItsOwnPort()
	{
		var graph = Lay("TB", false);

		Ends(graph, "t", labelled: false).Should().HaveCount(3);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	public void AJoinedRouteIsSquare(string direction)
	{
		var joined = Lay(direction, true);
		var problems = new List<string>();

		foreach (var edge in joined.Edges)
		{
			var points = edge.Points;
			for (var i = 0; i + 1 < points.Count; i++)
			{
				if (Math.Abs(points[i].X - points[i + 1].X) > Eps && Math.Abs(points[i].Y - points[i + 1].Y) > Eps)
				{
					problems.Add($"{edge.Id} slants from {points[i]} to {points[i + 1]}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static List<LayoutEdge> Into(LayoutGraph graph, string id, bool labelled)
	{
		var target = graph.Nodes.FindIndex(node => node.Id == id);
		var edges = new List<LayoutEdge>();
		foreach (var edge in graph.Edges)
		{
			if (edge.Target == target && edge.Labels.Exists(label => label.Width > 0) == labelled)
			{
				edges.Add(edge);
			}
		}

		return edges;
	}

	/// <summary>The places where the edges into node <paramref name="id"/> end.</summary>
	private static HashSet<LayoutPoint> Ends(LayoutGraph graph, string id, bool labelled)
	{
		var ends = new HashSet<LayoutPoint>();
		foreach (var edge in Into(graph, id, labelled))
		{
			ends.Add(edge.Points[^1]);
		}

		return ends;
	}

	[VerifyTest]
	public void TheKeyReachesThePassThroughTheCore()
	{
		var plain = Mermaid.Default.RenderSvg(Source("LR", false));
		var joined = Mermaid.Default.RenderSvg(Source("LR", true));

		joined.Should().NotBe(plain);
	}

	private static string Source(string direction, bool join)
	{
		var block = join ? "  dread:\n    joinTargets: true\n" : "";
		return $"---\nconfig:\n  layout: dread\n{block}---\nflowchart {direction}\n{FanIn}";
	}

	/// <summary>Lays the diagram out with the engine, given the block as the core gives it the config's.</summary>
	private static LayoutGraph Lay(string direction, bool join)
	{
		var recorder = new Recorder(join ? new DreadConfig { JoinTargets = true } : null);
		new Mermaid(layoutEngines: [recorder]).RenderSvg(Source(direction, false), new RenderOptions { Limits = ResourceLimits.Unlimited });
		return Single(recorder.Graphs);
	}

	private sealed class Recorder(DreadConfig? dread) : ILayoutEngine
	{
		public List<LayoutGraph> Graphs { get; } = [];

		public string Name => GraphLayoutChoice.Dread;

		public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
		{
			Graphs.Add(graph);
			DreadLayoutEngine.Instance.LayoutWith(graph, dread, cancellationToken);
		}
	}
}
