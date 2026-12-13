using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// <see cref="SeparateRuns"/>, the engine's layout of a graph with a container laid out on its own. The expected values
/// are ELK's in the corpus case named on each test, or in the layout of
/// <c>tests/SplashTheMusical.Conformance/Fixtures/elk-probes/separate.txt</c> named by number, which
/// <c>mise run elk-probe</c> prints.
/// </summary>
public class LayeredSeparateTests
{
	private const double Tolerance = 0.01;

	private static readonly LayeredGraphOptions Root = new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 40, PortsSurrounding: 12);

	/// <summary>A state's options as mermaid's glue gives them, with its title's size.</summary>
	private static LayeredGraphOptions State(double titleWidth, double titleHeight = 19, LayeredHierarchy hierarchy = LayeredHierarchy.SeparateChildren) =>
		new(LayeredDirection.Down, hierarchy, 24, NodeNode: 50, EdgeEdge: 20, EdgeNodeBetweenLayers: 30, Padding: new LayeredPadding(24, 24, 24, 24), PortsSurrounding: 12, MinimumSize: (titleWidth + 8, 0), Header: (titleWidth, titleHeight));

	private static LayeredNode Leaf(string id, double width, double height) => new(id, width, height, []);

	private static LayeredNode Group(string id, LayeredGraphOptions options, params LayeredNode[] children) => new(id, 0, 0, children, options);

	private static LayeredEdge Edge(string id, string source, string target, double labelWidth = 0) =>
		new(id, source, target, [new LayeredLabel(labelWidth, labelWidth > 0 ? 21 : 0, LabelPlacement.Center, true)]);

	private static LayeredLayout Run(LayeredNode root, params LayeredEdge[] edges) => LayeredEngine.Run(new LayeredInput(root, edges));

	private static bool Near(LayeredBox actual, double x, double y, double width, double height) =>
		Math.Abs(actual.X - x) < Tolerance && Math.Abs(actual.Y - y) < Tolerance && Math.Abs(actual.Width - width) < Tolerance && Math.Abs(actual.Height - height) < Tolerance;

	private static string Points(LayeredRoute route) => string.Join(' ', route.Points.Select(p => $"{Math.Round(p.X, 2)},{Math.Round(p.Y, 2)}"));

	/// <summary>
	/// usecase/parser-usecase-019: a container without edges of its own puts ResetPassword, which no edge enters, first,
	/// then Logout and Register, entered from User, and then Login, entered from User and Admin.
	/// </summary>
	[VerifyTest]
	public void OrdersTheChildrenOfAContainerWithoutEdgesByTheirEdgesFromOutside()
	{
		var system = Group(
			"Auth",
			State(100, hierarchy: LayeredHierarchy.IncludeChildren),
			Leaf("Login", 160, 58),
			Leaf("Logout", 160, 58),
			Leaf("Register", 160, 58),
			Leaf("ResetPassword", 160, 58));
		var layout = Run(
			new LayeredNode("root", 0, 0, [Leaf("User", 76, 121), Leaf("Admin", 76, 121), system], Root),
			Edge("edge0", "User", "Login"),
			Edge("edge1", "User", "Register"),
			Edge("edge2", "User", "Logout"),
			Edge("edge3", "Admin", "Login"));

		var across = new[] { "ResetPassword", "Logout", "Register", "Login" }.Select(id => layout.Nodes[id].X).ToList();
		across.Should().Equal(across.Order(), $"{string.Join(' ', across)}");
		layout.Nodes["User"].X.Should().BeLessThan(layout.Nodes["Admin"].X);
	}

	/// <summary>state/docs-stateDiagram-011: two composite states, each laid out first, side by side in the root's run.</summary>
	[VerifyTest]
	public void LaysOutEachSeparateContainerFirstAndThenAsANodeOfItsParent()
	{
		var first = Group("First", State(27.21875), Leaf("First_start", 14, 14), Leaf("second", 136, 37), Leaf("First_end", 14.013293266296387, 14));
		var named = Group("NamedComposite", State(119.84375), Leaf("NamedComposite_start", 14, 14), Leaf("namedSimple", 136, 37), Leaf("NamedComposite_end", 14.013293266296387, 14));
		var layout = Run(
			new LayeredNode("root", 0, 0, [Leaf("root_start", 14, 14), first, named], Root),
			Edge("edge0", "root_start", "First"),
			Edge("edge1", "First_start", "second"),
			Edge("edge2", "second", "First_end"),
			Edge("edge3", "root_start", "NamedComposite"),
			Edge("edge4", "NamedComposite_start", "namedSimple"),
			Edge("edge5", "namedSimple", "NamedComposite_end"));

		Near(layout.Nodes["root"], 0, 0, 432, 283).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["root_start"], 209, 12, 14, 14).Should().BeTrue($"{layout.Nodes["root_start"]}");
		Near(layout.Nodes["First"], 12, 86, 184, 185).Should().BeTrue($"{layout.Nodes["First"]}");
		Near(layout.Nodes["First_start"], 81.2, 48, 14, 14).Should().BeTrue($"{layout.Nodes["First_start"]}");
		Near(layout.Nodes["second"], 24, 86, 136, 37).Should().BeTrue($"{layout.Nodes["second"]}");
		Near(layout.Nodes["NamedComposite"], 236, 86, 184, 185).Should().BeTrue($"{layout.Nodes["NamedComposite"]}");
		layout.Edges["edge0"].Container.Should().Be("root");
		Points(layout.Edges["edge0"]).Should().Be("217,26 217,66 104,66 104,86");
		Points(layout.Edges["edge3"]).Should().Be("215,26 215,46 328,46 328,86");
		layout.Edges["edge1"].Container.Should().Be("First");
		Points(layout.Edges["edge1"]).Should().Be("92,62 92,86");
	}

	/// <summary>
	/// Layouts 1 and 2: three labelled edges between two nodes go in edge order at the root and in its reverse inside a
	/// separate container, which lacks the root's <c>considerModelOrder.strategy</c>. Layout 3 sets it on the container and
	/// gets edge order back.
	/// </summary>
	[VerifyTest]
	public void PutsParallelEdgesInReverseEdgeOrderInsideASeparateContainer()
	{
		LayeredNode[] Nodes() => [Leaf("s", 14, 14), Leaf("a", 136, 37), Leaf("b", 184, 170)];
		LayeredEdge[] edges = [Edge("e0", "s", "a"), Edge("e1", "a", "b", 79), Edge("e2", "b", "a", 134), Edge("e3", "b", "a", 118)];

		var flat = LayeredGraph.Build(new LayeredInput(new LayeredNode("root", 0, 0, Nodes(), Root), edges));
		CycleBreaking.Run(flat);
		Layering.Run(flat);
		Ordering.Run(flat);
		var geometry = Placement.Run(flat);
		Routing.Run(flat, geometry);
		Labels.Run(flat, geometry);
		var atRoot = flat.Edges.ToDictionary(e => e.Id, e => e.Route!.Labels[0].X);
		atRoot["e1"].Should().Be(12);
		atRoot["e2"].Should().Be(111);
		atRoot["e3"].Should().Be(265);

		var layout = Run(new LayeredNode("root", 0, 0, [Group("C", State(27.21875, 0), Nodes())], Root), edges);
		layout.Edges["e1"].Container.Should().Be("C");
		var inC = string.Join(' ', new[] { "e1", "e2", "e3" }.Select(e => Math.Round(layout.Edges[e].Labels[0].X, 2)));
		inC.Should().Be("316 162 24");
	}

	/// <summary>
	/// Layouts 7 to 9: three ends on a side of 60, 136 and 200 inside a container whose base value is 24 are spread
	/// (w − 21.6) / 4 apart, where the root's base of 40 gives (w − 20) / 4. ELK orders the three sinks t3 t1 t2, a tie no
	/// rule of the recordings gives, so the test compares the ends' places and not which edge takes each.
	/// </summary>
	[VerifyTest]
	public void SpreadsTheEndsOfASideByTheContainersPortInset()
	{
		foreach (var (width, offsets) in new[] { (60.0, "20.4 30 39.6"), (136.0, "39.4 68 96.6"), (200.0, "55.4 100 144.6") })
		{
			var layout = Run(
				new LayeredNode("root", 0, 0, [Group("C", State(27.21875, 0), Leaf("a", width, 37), Leaf("t1", 60, 40), Leaf("t2", 60, 40), Leaf("t3", 60, 40))], Root),
				Edge("e1", "a", "t1"),
				Edge("e2", "a", "t2"),
				Edge("e3", "a", "t3"));
			var a = layout.Nodes["a"];
			var starts = string.Join(' ', new[] { "e1", "e2", "e3" }.Select(e => Math.Round(layout.Edges[e].Points[0].X - a.X, 2)).Order());
			starts.Should().Be(offsets, $"{width}: {starts}");
		}

		Ports.Inset(Root).Should().Be(20);
		Ports.Inset(State(10)).Should().Be(21.6);
		Ports.Inset(State(10) with { PortsSurrounding = 0 }).Should().Be(0);
	}

	/// <summary>
	/// state/fuzz-0d9d473878ae5176: a composite state holds an empty divider and a region, two components packed in a
	/// row the base value apart, though the first is 0 wide.
	/// </summary>
	[VerifyTest]
	public void PacksAComponentWithoutWidthTheBaseValueBeforeTheNext()
	{
		var region = Group("region", State(0, 0) with { MinimumSize = null }, Leaf("text", 136, 37), Leaf("end", 14.013293266296387, 14));
		var layout = Run(new LayeredNode("root", 0, 0, [Group("First", State(27.21875), Leaf("divider", 0, 0), region)], Root), Edge("edge0", "text", "end"));

		Near(layout.Nodes["First"], 12, 12, 256, 195).Should().BeTrue($"{layout.Nodes["First"]}");
		Near(layout.Nodes["divider"], 24, 48, 0, 0).Should().BeTrue($"{layout.Nodes["divider"]}");
		Near(layout.Nodes["region"], 48, 48, 184, 123).Should().BeTrue($"{layout.Nodes["region"]}");
		Near(layout.Nodes["root"], 0, 0, 280, 219).Should().BeTrue($"{layout.Nodes["root"]}");
	}

	/// <summary>
	/// flowchart/e2e-flowchart-visual-check-3258-should-render-subgraphs-with-large-nodespacing-and-rankspacing: a
	/// separate subgraph laid out right packs its two nodes, and an including one beside it spaces them by its node
	/// spacing.
	/// </summary>
	[VerifyTest]
	public void LaysOutAContainerInItsOwnDirectionBesideOneThatIncludesItsChildren()
	{
		var options = new LayeredGraphOptions(LayeredDirection.Right, LayeredHierarchy.IncludeChildren, 24, NodeNode: 50, EdgeEdge: 20, EdgeNodeBetweenLayers: 30, Padding: new LayeredPadding(24, 24, 24, 24), PortsSurrounding: 12, MinimumSize: (17.34375, 0), Header: (9.34375, 19));
		var y = Group("Y", options, Leaf("B", 152, 45), Leaf("D", 152, 45));
		var x = Group("X", options with { Hierarchy = LayeredHierarchy.SeparateChildren }, Leaf("A", 152, 45), Leaf("C", 152, 45));
		var layout = Run(new LayeredNode("root", 0, 0, [y, x], Root with { Direction = LayeredDirection.Right }), new LayeredEdge("L_X_Y_0", "X", "Y", []));

		Near(layout.Nodes["root"], 0, 0, 464, 236).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["Y"], 252, 12, 200, 212).Should().BeTrue($"{layout.Nodes["Y"]}");
		Near(layout.Nodes["D"], 24, 143, 152, 45).Should().BeTrue($"{layout.Nodes["D"]}");
		Near(layout.Nodes["X"], 12, 25, 200, 186).Should().BeTrue($"{layout.Nodes["X"]}");
		Near(layout.Nodes["C"], 24, 117, 152, 45).Should().BeTrue($"{layout.Nodes["C"]}");
		Points(layout.Edges["L_X_Y_0"]).Should().Be("212,118 252,118");
	}

	/// <summary>
	/// state/e2e-state-diagram-nightly-check-default-theme: the edge to a note ends on the note's group in the root's run
	/// and goes on through the group's border to the note.
	/// </summary>
	[VerifyTest]
	public void TakesAnEdgeIntoAnIncludingContainerOnToTheNodeInside()
	{
		var note = Group("S----parent", State(0, 0, LayeredHierarchy.IncludeChildren) with { MinimumSize = null }, Leaf("note", 150, 78));
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S", State(27.21875), Leaf("a", 136, 40)), note], Root),
			Edge("e0", "S", "note"));

		var route = layout.Edges["e0"];
		var group = layout.Nodes["S----parent"];
		var inside = layout.Nodes["note"];
		route.Container.Should().Be("root");
		route.Points.Should().HaveCount(3);
		route.Points.All(p => p.X == route.Points[0].X).Should().BeTrue();
		route.Points[1].Y.Should().Be(group.Y);
		route.Points[2].Y.Should().Be(group.Y + inside.Y);
	}

	/// <summary>
	/// A graph <see cref="SeparateRuns"/> does not take, which the engine lays out with the flat stages, and a graph whose
	/// containers all include their children, which it does take. An edge from a container to its own child is laid out
	/// without a route, because the flat stages end both its ends on the child.
	/// </summary>
	[VerifyTest]
	public void LaysOutAGraphWhoseEdgeCrossesTheBorderOfASeparateContainer()
	{
		var graphs = new (string Why, LayeredInput Input, bool Routed)[]
		{
			("an edge into a separate container", new(new LayeredNode("root", 0, 0, [Leaf("x", 10, 10), Group("S", State(5), Leaf("a", 10, 10))], Root), [Edge("e", "x", "a")]), true),
			("an edge from a container to its child", new(new LayeredNode("root", 0, 0, [Group("S", State(5), Leaf("a", 10, 10))], Root), [Edge("e", "S", "a")]), false),
			("an edge in a graph whose containers all include their children", new(new LayeredNode("root", 0, 0, [Leaf("x", 10, 10), Group("S", State(5, 19, LayeredHierarchy.IncludeChildren), Leaf("a", 10, 10))], Root), [Edge("e", "x", "S")]), true),
		};

		foreach (var (why, input, routed) in graphs)
		{
			var layout = LayeredEngine.Run(input);

			layout.Edges.ContainsKey("e").Should().Be(routed, $"{why}");
			layout.Nodes.Count.Should().Be(input.Root.Children.Sum(c => 1 + c.Children.Count) + 1, $"{why}");
		}
	}

	/// <summary>
	/// agentflow/parser-agentflow-flow-self-reference-003: the edge from <c>m</c> to the flow <c>mid</c> that holds it
	/// leaves the boxes as they are without it, but for <c>m</c>, which sits at the bottom of its layer. It runs straight
	/// down from <c>m</c> to the border of <c>mid</c>, in the coordinates of <c>mid</c>.
	/// </summary>
	[VerifyTest]
	public void RunsAnEdgeToTheContainerThatHoldsItsSourceStraightToTheBorder()
	{
		LayeredGraphOptions Flow(double titleWidth) => State(titleWidth, 19, LayeredHierarchy.IncludeChildren);
		var leafFlow = Group("leafFlow", Flow(27.25), Leaf("c", 150, 51));
		var mid = Group("mid", Flow(22.5625), leafFlow, Leaf("m", 150, 51));
		var layout = Run(new LayeredNode("root", 0, 0, [Group("top", Flow(22.578125), mid)], Root), Edge("L_m_mid_0", "m", "mid"));

		Near(layout.Nodes["root"], 0, 0, 518, 291).Should().BeTrue();
		Near(layout.Nodes["top"], 12, 12, 494, 267).Should().BeTrue();
		Near(layout.Nodes["mid"], 24, 48, 446, 195).Should().BeTrue();
		Near(layout.Nodes["leafFlow"], 24, 48, 198, 123).Should().BeTrue();
		Near(layout.Nodes["c"], 24, 48, 150, 51).Should().BeTrue();
		Near(layout.Nodes["m"], 272, 120, 150, 51).Should().BeTrue();
		layout.Edges["L_m_mid_0"].Container.Should().Be("mid");
		Points(layout.Edges["L_m_mid_0"]).Should().Be("347,171 347,195");
		layout.Edges["L_m_mid_0"].Labels.Should().HaveCount(1);
	}

	/// <summary>
	/// flowchart/e2e-conf-and-directives-pr-check-no-config-use-default: the edges from <c>A</c> run straight on into the
	/// cluster to the centres of <c>B</c> and <c>C</c>, which sit at the top of their layer, and the cluster keeps its
	/// own 30 from the track of their jogs.
	/// </summary>
	[VerifyTest]
	public void RunsEdgesIntoAClusterToItsChildren()
	{
		var section = Group("section", State(44.359375, 19, LayeredHierarchy.IncludeChildren), Leaf("B", 186, 36), Leaf("C", 152, 45));
		var layout = Run(new LayeredNode("root", 0, 0, [section, Leaf("A", 150, 51)], Root), Edge("L_A_B_0", "A", "B"), Edge("L_A_C_0", "A", "C"));

		Near(layout.Nodes["A"], 163.5, 12, 150, 51).Should().BeTrue();
		Near(layout.Nodes["section"], 12, 113, 436, 117).Should().BeTrue();
		Near(layout.Nodes["B"], 24, 48, 186, 36).Should().BeTrue();
		Near(layout.Nodes["C"], 260, 48, 152, 45).Should().BeTrue();
		Near(layout.Nodes["root"], 0, 0, 460, 242).Should().BeTrue();
		// The point on the cluster's border lies on a straight run, as 129,103 of ELK's route does.
		Points(layout.Edges["L_A_B_0"]).Should().Be("216.83,63 216.83,83 129,83 129,113 129,161");
		Points(layout.Edges["L_A_C_0"]).Should().Be("260.17,63 260.17,83 348,83 348,113 348,161");
	}

	/// <summary>
	/// state/fuzz-0064da32fd6cb3d4: the empty divider and the region of a state's concurrent regions do not fit one row
	/// of the packing, so the region goes under the divider.
	/// </summary>
	[VerifyTest]
	public void StacksTheChildrenOfASeparateContainerThatDoNotFitOneRow()
	{
		var region = Group("region", State(0, 0), Leaf("%", 136, 37));
		var state = Group("P", State(9.34375), Leaf("divider", 0, 0), region);
		var layout = Run(new LayeredNode("root", 0, 0, [state], Root));

		Near(layout.Nodes["P"], 12, 12, 232, 181).Should().BeTrue();
		Near(layout.Nodes["divider"], 24, 48, 0, 0).Should().BeTrue();
		Near(layout.Nodes["region"], 24, 72, 184, 85).Should().BeTrue();
		Near(layout.Nodes["%"], 24, 24, 136, 37).Should().BeTrue();
	}

	/// <summary>An edge without labels, as the probe files give them.</summary>
	private static LayeredEdge Bare(string id, string source, string target) => new(id, source, target, []);

	/// <summary>A flowchart subgraph's options as mermaid's glue gives them, without a title.</summary>
	private static readonly LayeredGraphOptions Subgraph =
		new(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 24, NodeNode: 50, EdgeEdge: 20, EdgeNodeBetweenLayers: 30, Padding: new LayeredPadding(24, 24, 24, 24));

	/// <summary>
	/// <c>flowchart/mermaider-compat-flowchart-subgraph-edges-out</c>: the edge from <c>sub1</c> to <c>sub4</c> leaves
	/// <c>S1</c> through a port after its last layer, so it passes <c>sub2</c> inside <c>S1</c> as a dummy and makes
	/// <c>S1</c> 244 wide, not 200. The edge that ends on <c>S1</c> leaves it 12, half of <c>S1</c>'s base value, past
	/// where that edge does, and <c>S2</c> lines up with both.
	/// </summary>
	[VerifyTest]
	public void RunsAnEdgeOutOfAContainerThroughItsRunToAPort()
	{
		var titled = Subgraph with { MinimumSize = (25.125, 0), Header = (17.125, 19) };
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S2", titled, Leaf("sub4", 152, 45)), Group("S1", titled, Leaf("sub1", 152, 45), Leaf("sub2", 152, 45))], Root),
			Edge("L_sub1_sub2_0", "sub1", "sub2"),
			Edge("L_S1_S2_0", "S1", "S2"),
			Edge("L_sub1_sub4_0", "sub1", "sub4"));

		Near(layout.Nodes["root"], 0, 0, 312, 423).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["S1"], 12, 12, 244, 222).Should().BeTrue($"{layout.Nodes["S1"]}");
		Near(layout.Nodes["sub1"], 68, 48, 152, 45).Should().BeTrue($"{layout.Nodes["sub1"]}");
		Near(layout.Nodes["sub2"], 24, 153, 152, 45).Should().BeTrue($"{layout.Nodes["sub2"]}");
		Near(layout.Nodes["S2"], 100, 294, 200, 117).Should().BeTrue($"{layout.Nodes["S2"]}");
		Near(layout.Nodes["sub4"], 24, 48, 152, 45).Should().BeTrue($"{layout.Nodes["sub4"]}");
		layout.Edges["L_S1_S2_0"].Points[0].Should().Be(new LayeredPoint(212, 234));
		layout.Edges["L_sub1_sub4_0"].Points[^1].Should().Be(new LayeredPoint(200, 342));
	}

	/// <summary>
	/// Layout 5 of the probe file <c>crossing-ports.txt</c>: the edge from <c>y</c>, in <c>S1</c>'s last layer, leaves it at
	/// <c>y</c>'s centre, and the edge that ends on <c>S1</c> leaves it 12 past that. <c>S1</c> keeps 10 free below it,
	/// so <c>z</c> is 50 below it.
	/// </summary>
	[VerifyTest]
	public void PutsTheEndsOfAContainerSidePastItsFixedEnd()
	{
		var layout = Run(
			new LayeredNode("root", 0, 0, [Leaf("z", 152, 45), Group("S1", Subgraph, Leaf("x", 152, 45), Leaf("y", 152, 45))], Root),
			Bare("e0", "x", "y"),
			Bare("e1", "S1", "z"),
			Bare("e2", "y", "z"));

		Near(layout.Nodes["root"], 0, 0, 224, 301).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["S1"], 12, 12, 200, 162).Should().BeTrue($"{layout.Nodes["S1"]}");
		Near(layout.Nodes["z"], 37, 244, 152, 45).Should().BeTrue($"{layout.Nodes["z"]}");
		layout.Edges["e1"].Points[0].Should().Be(new LayeredPoint(124, 174));
		layout.Edges["e2"].Points[0].Should().Be(new LayeredPoint(112, 150));
	}

	/// <summary>A flowchart subgraph's options with mermaid's surrounding space for ports, as the probe file <c>free-ports.txt</c> gives them.</summary>
	private static readonly LayeredGraphOptions Ported = Subgraph with { PortsSurrounding = 12 };

	/// <summary>
	/// Layout 1 of the probe file <c>free-ports.txt</c>: the edge from <c>a</c> ends on <c>S1</c>, whose child <c>y</c> has
	/// an edge out of it, so it meets <c>S1</c> at <c>y</c>'s left, and <c>S1</c> keeps 12 free before that. <c>a</c>
	/// lines up with it.
	/// </summary>
	[VerifyTest]
	public void MeetsAContainerAtTheLeftOfItsChildrenWhenItsCrossingsLeaveOnTheOtherSide()
	{
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S1", Ported, Leaf("x", 120, 45), Leaf("y", 152, 45)), Leaf("a", 152, 45), Leaf("b", 152, 45)], Root),
			Bare("e0", "a", "S1"),
			Bare("e1", "x", "y"),
			Bare("e2", "y", "b"));

		Near(layout.Nodes["root"], 0, 0, 276, 366).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["S1"], 52, 97, 212, 162).Should().BeTrue($"{layout.Nodes["S1"]}");
		Near(layout.Nodes["y"], 36, 93, 152, 45).Should().BeTrue($"{layout.Nodes["y"]}");
		Near(layout.Nodes["a"], 12, 12, 152, 45).Should().BeTrue($"{layout.Nodes["a"]}");
		Points(layout.Edges["e0"]).Should().Be("88,57 88,97");
	}

	/// <summary>Layout 2 of <c>free-ports.txt</c>: two edges that end on <c>S1</c> meet it 12 apart, round <c>y</c>'s left.</summary>
	[VerifyTest]
	public void SpacesTheEdgesThatEndOnAContainerByHalfItsBaseValue()
	{
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S1", Ported, Leaf("x", 120, 45), Leaf("y", 152, 45)), Leaf("a", 152, 45), Leaf("c", 152, 45), Leaf("b", 152, 45)], Root),
			Bare("e0", "a", "S1"),
			Bare("e1", "x", "y"),
			Bare("e2", "y", "b"),
			Bare("e3", "c", "S1"));

		Near(layout.Nodes["root"], 0, 0, 372, 366).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["S1"], 142, 97, 218, 162).Should().BeTrue($"{layout.Nodes["S1"]}");
		Near(layout.Nodes["y"], 42, 93, 152, 45).Should().BeTrue($"{layout.Nodes["y"]}");
		layout.Edges["e0"].Points[^1].Should().Be(new LayeredPoint(178, 97));
		layout.Edges["e3"].Points[^1].Should().Be(new LayeredPoint(190, 97));
	}

	/// <summary>
	/// Layout 3 of <c>free-ports.txt</c>: with <c>z</c> beside <c>x</c>, the edge from <c>a</c> meets <c>S1</c> halfway
	/// between the lefts of <c>z</c> and <c>y</c>, the blocks next to the port from either side.
	/// </summary>
	[VerifyTest]
	public void MeetsAContainerBetweenTheBlocksNextToItsPort()
	{
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S1", Ported, Leaf("z", 40, 40), Leaf("x", 120, 45), Leaf("y", 152, 45)), Leaf("a", 152, 45), Leaf("b", 152, 45)], Root),
			Bare("e0", "a", "S1"),
			Bare("e1", "x", "y"),
			Bare("e2", "y", "b"));

		Near(layout.Nodes["root"], 0, 0, 313, 366).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["S1"], 27, 97, 274, 162).Should().BeTrue($"{layout.Nodes["S1"]}");
		Near(layout.Nodes["z"], 24, 26.5, 40, 40).Should().BeTrue($"{layout.Nodes["z"]}");
		Near(layout.Nodes["y"], 98, 93, 152, 45).Should().BeTrue($"{layout.Nodes["y"]}");
		Points(layout.Edges["e0"]).Should().Be("88,57 88,97");
	}

	/// <summary>
	/// Layout 4 of <c>free-ports.txt</c>, the shape of <c>agentflow/e2e-agentflow-visual-check-15-support-triage</c>: both
	/// edges from <c>s</c> leave <c>S1</c> straight down from their ends on <c>s</c>, 46.13 apart, so their jogs and the
	/// one from <c>t</c> share one track below <c>S1</c>, and <c>u</c>, <c>v</c> and <c>w</c> start 62 below it. The
	/// engine orders the bottom layer otherwise than ELK, so the test holds the rule and not ELK's boxes.
	/// </summary>
	[VerifyTest]
	public void RunsEachEdgeOutOfAContainerStraightToItsPort()
	{
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S1", Ported, Leaf("t", 152, 45), Leaf("s", 160, 160)), Leaf("u", 152, 45), Leaf("v", 152, 45), Leaf("w", 152, 45)], Root),
			Bare("e0", "t", "s"),
			Bare("e1", "s", "u"),
			Bare("e2", "s", "v"),
			Bare("e3", "t", "w"));

		var routes = string.Join(' ', layout.Edges.Select(e => $"{e.Key}: {Points(e.Value)}"));
		Near(layout.Nodes["root"], 0, 0, 560, 432).Should().BeTrue($"{layout.Nodes["root"]}");
		new[] { "u", "v", "w" }.All(n => Math.Abs(layout.Nodes[n].Y - 375) < Tolerance).Should().BeTrue(routes);
		foreach (var id in (string[])["e1", "e2"])
		{
			var points = layout.Edges[id].Points;
			(Math.Abs(points[0].Y - 301) < Tolerance && points.Where(p => p.Y < 355 - Tolerance).All(p => p.X == points[0].X)).Should().BeTrue(routes);
		}

		Math.Abs(layout.Edges["e2"].Points[0].X - layout.Edges["e1"].Points[0].X).Should().BeApproximately(46.13, Tolerance);
	}

	/// <summary>
	/// Layout 5 of <c>free-ports.txt</c>, as in <c>usecase/e2e-usecase-nightly-check-02-system-boundaries</c>: <c>S1</c>'s
	/// ports for the edges into <c>p</c> are 12 apart and <c>p</c>'s ends 6.8, so both edges jog past the ports, 30 from
	/// them, and <c>p</c> starts 60 past them.
	/// </summary>
	[VerifyTest]
	public void GivesTheJogsPastAContainersPortsATrack()
	{
		var ported = Ported with { Direction = LayeredDirection.Right, EdgeEdge = null };
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S1", ported, Leaf("p", 152, 42)), Leaf("a", 108, 121), Leaf("b", 80, 121)], Root with { Direction = LayeredDirection.Right }),
			Bare("e0", "a", "p"),
			Bare("e1", "b", "p"));

		var s1 = layout.Nodes["S1"];
		Near(s1, s1.X, 108, 260, 90).Should().BeTrue($"{s1}");
		Near(layout.Nodes["p"], 84, 24, 152, 42).Should().BeTrue($"{layout.Nodes["p"]}");
		(layout.Edges["e0"].Points[^2].X - s1.X).Should().BeApproximately(54, Tolerance);
		layout.Edges["e0"].Points[^1].Y.Should().BeApproximately(149.6, Tolerance);
		layout.Edges["e1"].Points[^1].Y.Should().BeApproximately(156.4, Tolerance);
	}

	/// <summary>
	/// Layout 6 of <c>free-ports.txt</c>, as in <c>usecase/docs-usecase-002</c>: <c>S1</c>'s ports are 12, half its base
	/// value, apart though its <c>edgeEdge</c> is 20, so both follow <c>p</c>'s ends 12.13 apart, the edges run straight
	/// through them, and <c>p</c> starts at <c>S1</c>'s padding.
	/// </summary>
	[VerifyTest]
	public void SpacesAContainersPortsByHalfItsBaseValue()
	{
		var ported = Ported with { Direction = LayeredDirection.Right };
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S1", ported, Leaf("p", 160, 58)), Leaf("a", 80, 121), Leaf("b", 76, 121)], Root with { Direction = LayeredDirection.Right }),
			Bare("e0", "a", "p"),
			Bare("e1", "b", "p"));

		Near(layout.Nodes["root"], 0, 0, 362, 306).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["S1"], 142, 100, 208, 106).Should().BeTrue($"{layout.Nodes["S1"]}");
		Near(layout.Nodes["p"], 24, 24, 160, 58).Should().BeTrue($"{layout.Nodes["p"]}");
		Points(layout.Edges["e0"]).Should().Be("92,72.5 112,72.5 112,146.93 142,146.93 166,146.93");
		Points(layout.Edges["e1"]).Should().Be("92,233.5 112,233.5 112,159.07 142,159.07 166,159.07");
	}

	/// <summary>
	/// <c>state/parser-state-parser-014</c>: the note's group is 198 wide under a header 325.34 wide, so it keeps 63.67 free
	/// on its left and on its right, from the canvas's edge and from <c>State2</c>.
	/// </summary>
	[VerifyTest]
	public void KeepsTheRoomAWideHeaderTakesBesideItsContainer()
	{
		var note = new LayeredGraphOptions(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, 24, NodeNode: 50, EdgeEdge: 20, EdgeNodeBetweenLayers: 30, Padding: new LayeredPadding(24, 24, 24, 24), PortsSurrounding: 12, Header: (325.34375, 19));
		var layout = Run(
			new LayeredNode("root", 0, 0, [Leaf("State1", 136, 37), Group("State1----parent", note, Leaf("State1----note-0", 150, 114)), Leaf("State2", 136, 37)], Root),
			Edge("e0", "State1", "State1----note-0"),
			Edge("edge1", "State1", "State2"));

		Near(layout.Nodes["root"], 0, 0, 525.34, 297).Should().BeTrue($"{layout.Nodes["root"]}");
		Near(layout.Nodes["State1----parent"], 75.67, 99, 198, 186).Should().BeTrue($"{layout.Nodes["State1----parent"]}");
		Near(layout.Nodes["State2"], 377.34, 99, 136, 37).Should().BeTrue($"{layout.Nodes["State2"]}");
	}

	[VerifyTest]
	public void GivesTheSameValuesWithNewBuffersAndWithAScratch()
	{
		Same(new LayeredInput(
			new LayeredNode("root", 0, 0, [Leaf("x", 30, 20), Group("S", State(12), Leaf("a", 40, 20), Leaf("b", 40, 20), Leaf("c", 20, 20)), Leaf("z", 50, 30)], Root),
			[Edge("e0", "x", "S"), Edge("e1", "a", "b", 30), Edge("e2", "b", "a"), Edge("e3", "S", "z"), Edge("e4", "S", "S")]));
		Same(new LayeredInput(
			new LayeredNode("root", 0, 0, [Leaf("w", 60, 40), Group("S1", Subgraph, Leaf("x", 152, 45), Group("T", Subgraph, Leaf("y", 152, 45))), Leaf("z", 152, 45)], Root),
			[Edge("e0", "w", "y"), Edge("e1", "x", "z", 30), Edge("e2", "S1", "z"), Edge("e3", "x", "y")]));
	}

	private static void Same(LayeredInput input)
	{
		var scratch = new DagreScratch();
		var expected = LayeredEngine.Run(input);
		foreach (var pass in new[] { 1, 2 })
		{
			var actual = LayeredEngine.Run(input, scratch);
			actual.Nodes.OrderBy(p => p.Key, StringComparer.Ordinal).ToList().Should().Equal(expected.Nodes.OrderBy(p => p.Key, StringComparer.Ordinal), $"pass {pass}");
			expected.Edges.All(p => Points(actual.Edges[p.Key]) == Points(p.Value)).Should().BeTrue($"pass {pass}");
		}
	}
}
