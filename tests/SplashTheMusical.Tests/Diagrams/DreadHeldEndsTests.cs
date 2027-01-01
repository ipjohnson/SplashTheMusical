using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The ends of edges that <see cref="LayoutPorts"/> holds at a place of their node, and the room it keeps beside one.</summary>
public class DreadHeldEndsTests
{
	private static LayoutGraph Lay(LayoutDirection direction, bool hold)
	{
		// The middle one of three nodes below another takes its edge in the 30 units beside it.
		var ports = new LayoutPorts(4, 3);
		ports.RoomAfter[2] = 30;
		ports.TargetAt[1] = 65;
		ports.SourceAt[1] = -40;
		var graph = new LayoutGraph { Direction = direction, NodeSpacing = 20, RankSpacing = 40 };
		for (var i = 0; i < 4; i++)
		{
			graph.Nodes.Add(new LayoutNode { Id = "n" + i, Width = 100, Height = 100, Declared = i });
		}

		for (var i = 0; i < 3; i++)
		{
			graph.Edges.Add(new LayoutEdge { Id = "e" + i, Source = 0, Target = i + 1, Declared = i });
		}

		DreadLayoutEngine.Instance.LayoutWith(graph, null, null, false, hold ? ports : null, CancellationToken.None);
		return graph;
	}

	[VerifyTest]
	[Row("TB")]
	[Row("BT")]
	[Row("LR")]
	[Row("RL")]
	public void AnEndStaysWhereTheGraphHoldsIt(string name)
	{
		var direction = name switch { "TB" => LayoutDirection.TopToBottom, "BT" => LayoutDirection.BottomToTop, "LR" => LayoutDirection.LeftToRight, _ => LayoutDirection.RightToLeft };
		var down = name is "TB" or "BT";
		var graph = Lay(direction, hold: true);
		var points = graph.Edges[1].Points;
		Across(points[0].X, points[0].Y).Should().Be(Across(graph.Nodes[0].X, graph.Nodes[0].Y) - 40);
		Across(points[^1].X, points[^1].Y).Should().Be(Across(graph.Nodes[2].X, graph.Nodes[2].Y) + 65);

		// The node after it keeps its distance from the room and not from the node.
		var nodes = graph.Nodes.Skip(1).Select(n => Across(n.X, n.Y)).ToList();
		var next = nodes.Where(n => n > nodes[1]).DefaultIfEmpty(double.PositiveInfinity).Min();
		(next - nodes[1]).Should().BeGreaterThanOrEqualTo(150);

		double Across(double x, double y) => down ? x : y;
	}

	[VerifyTest]
	public void WithoutItTheEngineChoosesTheEnd()
	{
		var graph = Lay(LayoutDirection.TopToBottom, hold: false);
		(Math.Abs(graph.Edges[1].Points[^1].X - graph.Nodes[2].X) <= 50).Should().BeTrue();
	}
}
