using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The self loop of an <see cref="LayeredHierarchy.IncludeChildren"/> container, which <see cref="SelfLoops"/> routes
/// round the container when an edge crosses its border. The expected values are ELK's in
/// <c>state/e2e-state-diagram-v2-pr-check-v2-a-compound-state-should-be-able-to-link-to-itself</c> or in the layout of
/// <c>tests/SplashTheMusical.Conformance/Fixtures/elk-probes/container-loop.txt</c> named by number, which
/// <c>mise run elk-probe</c> prints.
/// </summary>
public class LayeredContainerLoopTests
{
	private const double Tolerance = 0.01;

	private static readonly LayeredGraphOptions Root = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12);

	/// <summary>The options mermaid's glue gives the state <c>Active</c>, whose title is 38.125 by 19.</summary>
	private static LayeredGraphOptions Active(LayeredDirection direction = LayeredDirection.Down) =>
		new(direction, LayeredHierarchy.IncludeChildren, 24, NodeNode: 50, EdgeEdge: 20, EdgeNodeBetweenLayers: 30, Padding: new LayeredPadding(24, 24, 24, 24), PortsSurrounding: 12, MinimumSize: (46.125, 0), Header: (38.125, 19));

	private static LayeredNode Leaf(string id, double width = 136, double height = 37) => new(id, width, height, []);

	private static LayeredEdge Edge(string id, string source, string target, double labelWidth = 0, double labelHeight = 21) =>
		new(id, source, target, [new LayeredLabel(labelWidth, labelWidth > 0 ? labelHeight : 0, LabelPlacement.Center, true)]);

	/// <summary>Active holding Idle, beside Inactive and the leaves <paramref name="others"/>, with <paramref name="edges"/>.</summary>
	private static LayeredLayout Run(LayeredEdge[] edges, LayeredDirection direction = LayeredDirection.Down, params LayeredNode[] others) =>
		LayeredEngine.Run(new LayeredInput(
			new LayeredNode("root", 0, 0, [new LayeredNode("Active", 0, 0, [Leaf("Idle")], Active(direction)), Leaf("Inactive"), .. others], Root with { Direction = direction }),
			edges));

	private static void ShouldBeNear(LayeredBox actual, double x, double y, double width, double height) =>
		(Math.Abs(actual.X - x) < Tolerance && Math.Abs(actual.Y - y) < Tolerance && Math.Abs(actual.Width - width) < Tolerance && Math.Abs(actual.Height - height) < Tolerance)
			.Should().BeTrue($"{actual} is not {x}, {y}, {width}, {height}");

	private static string Points(LayeredRoute route) => string.Join(' ', route.Points.Select(p => $"{Math.Round(p.X, 2)},{Math.Round(p.Y, 2)}"));

	/// <summary>
	/// The corpus case, and layout 1: the loop leaves Active's bottom, passes its right, where the edge from Inactive
	/// enters, and enters its top beside that edge. Its label is centred on the right-hand segment and on Active.
	/// </summary>
	[VerifyTest]
	public void RoutesTheLoopOfAContainerAnEdgeEntersRoundItsSideAfter()
	{
		var layout = Run([Edge("edge0", "Inactive", "Idle", 28), Edge("edge1", "Active", "Active", 29.578125)]);

		ShouldBeNear(layout.Nodes["root"], 0, 0, 257.578125, 321);
		ShouldBeNear(layout.Nodes["Active"], 12, 180, 184, 109);
		ShouldBeNear(layout.Nodes["Inactive"], 36, 12, 136, 37);
		Points(layout.Edges["edge1"]).Should().Be("76,289 76,309 230.79,309 230.79,150 116,150 116,180");
		ShouldBeNear(layout.Edges["edge1"].Labels[0], 216, 224, 29.578125, 21);
	}

	/// <summary>Layout 5: when the edge leaves Active, the loop passes Active's left, and its end on the bottom follows the edge's.</summary>
	[VerifyTest]
	public void RoutesTheLoopOfAContainerEdgesOnlyLeaveRoundItsSideBefore()
	{
		var layout = Run([Edge("edge0", "Idle", "Inactive", 28), Edge("edge1", "Active", "Active", 29.578125)]);

		ShouldBeNear(layout.Nodes["root"], 0, 0, 257.578125, 321);
		ShouldBeNear(layout.Nodes["Active"], 61.578125, 32, 184, 109);
		ShouldBeNear(layout.Nodes["Inactive"], 85.578125, 272, 136, 37);
		Points(layout.Edges["edge1"]).Should().Be("165.58,141 165.58,171 26.79,171 26.79,12 125.58,12 125.58,32");
		ShouldBeNear(layout.Edges["edge1"].Labels[0], 12, 76, 29.578125, 21);
	}

	/// <summary>Layout 6: a second loop runs 20 beyond the first on every side, and its ends follow the first's.</summary>
	[VerifyTest]
	public void NestsTheLoopsThatRunRoundOneContainer()
	{
		var layout = Run([Edge("edge0", "Inactive", "Idle", 28), Edge("edge1", "Active", "Active"), Edge("edge3", "Active", "Active")]);

		ShouldBeNear(layout.Nodes["root"], 0, 0, 248, 361);
		ShouldBeNear(layout.Nodes["Active"], 12, 200, 184, 109);
		Points(layout.Edges["edge1"]).Should().Be("76,309 76,329 216,329 216,170 116,170 116,200");
		Points(layout.Edges["edge3"]).Should().Be("88,309 88,349 236,349 236,150 128,150 128,200");
	}

	/// <summary>Layout 13: the loop's end on the top follows the edge that ends on Active's border as well as the one that enters it.</summary>
	[VerifyTest]
	public void PutsTheLoopsEndAfterTheEdgesThatEndOnTheContainer()
	{
		var layout = Run([Edge("edge0", "Inactive", "Idle", 28), Edge("edge2", "Inactive", "Active"), Edge("edge1", "Active", "Active")]);

		ShouldBeNear(layout.Nodes["Active"], 12, 180, 184, 109);
		Points(layout.Edges["edge1"]).Should().Be("82,289 82,309 216,309 216,150 128,150 128,180");
	}

	/// <summary>Layout 11: laid out right, the loop leaves Active's right, passes its top and enters its left.</summary>
	[VerifyTest]
	public void RoutesTheLoopRoundTheContainerInAGraphLaidOutRight()
	{
		var layout = Run([Edge("edge0", "Idle", "Inactive", 28), Edge("edge1", "Active", "Active", 29.578125)], LayeredDirection.Right);

		Points(layout.Edges["edge1"]).Should().Be("216,131.5 246,131.5 246,22.5 12,22.5 12,116.25 32,116.25");
		ShouldBeNear(layout.Edges["edge1"].Labels[0], 109.2109375, 12, 29.578125, 21);
	}

	/// <summary>
	/// Layouts 3 and 4: without an edge across Active's border, the loop stays on Active's left with 2 bends, as a leaf's
	/// does, also when an edge ends on Active itself.
	/// </summary>
	[VerifyTest]
	public void KeepsTheLoopOfAContainerNoEdgeCrossesOnOneSide()
	{
		var alone = Run([Edge("edge1", "Active", "Active", 29.578125)]);
		var entered = Run([Edge("edge0", "Inactive", "Active", 28), Edge("edge1", "Active", "Active", 29.578125)]);

		Points(entered.Edges["edge1"]).Should().Be("65.58,190.33 45.58,190.33 45.58,218.67 65.58,218.67");
		ShouldBeNear(entered.Nodes["Active"], 65.578125, 150, 184, 109);
		alone.Edges["edge1"].Points.Should().HaveCount(4);
	}
}
