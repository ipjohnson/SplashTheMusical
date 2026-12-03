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

	/// <summary>state/docs-stateDiagram-011: two composite states, each laid out first, side by side in the root's run.</summary>
	[Test]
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

		Verify(Near(layout.Nodes["root"], 0, 0, 432, 283), $"{layout.Nodes["root"]}");
		Verify(Near(layout.Nodes["root_start"], 209, 12, 14, 14), $"{layout.Nodes["root_start"]}");
		Verify(Near(layout.Nodes["First"], 12, 86, 184, 185), $"{layout.Nodes["First"]}");
		Verify(Near(layout.Nodes["First_start"], 81.2, 48, 14, 14), $"{layout.Nodes["First_start"]}");
		Verify(Near(layout.Nodes["second"], 24, 86, 136, 37), $"{layout.Nodes["second"]}");
		Verify(Near(layout.Nodes["NamedComposite"], 236, 86, 184, 185), $"{layout.Nodes["NamedComposite"]}");
		Verify(() => layout.Edges["edge0"].Container == "root");
		Verify(() => Points(layout.Edges["edge0"]) == "217,26 217,66 104,66 104,86");
		Verify(() => Points(layout.Edges["edge3"]) == "215,26 215,46 328,46 328,86");
		Verify(() => layout.Edges["edge1"].Container == "First");
		Verify(() => Points(layout.Edges["edge1"]) == "92,62 92,86");
	}

	/// <summary>
	/// Layouts 1 and 2: three labelled edges between two nodes go in edge order at the root and in its reverse inside a
	/// separate container, which lacks the root's <c>considerModelOrder.strategy</c>. Layout 3 sets it on the container and
	/// gets edge order back.
	/// </summary>
	[Test]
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
		Verify(() => atRoot["e1"] == 12 && atRoot["e2"] == 111 && atRoot["e3"] == 265);

		var layout = Run(new LayeredNode("root", 0, 0, [Group("C", State(27.21875, 0), Nodes())], Root), edges);
		Verify(() => layout.Edges["e1"].Container == "C");
		var inC = string.Join(' ', new[] { "e1", "e2", "e3" }.Select(e => Math.Round(layout.Edges[e].Labels[0].X, 2)));
		Verify(() => inC == "316 162 24");
	}

	/// <summary>
	/// Layouts 7 to 9: three ends on a side of 60, 136 and 200 inside a container whose base value is 24 are spread
	/// (w − 21.6) / 4 apart, where the root's base of 40 gives (w − 20) / 4. ELK orders the three sinks t3 t1 t2, a tie no
	/// rule of the recordings gives, so the test compares the ends' places and not which edge takes each.
	/// </summary>
	[Test]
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
			Verify(starts == offsets, $"{width}: {starts}");
		}

		Verify(() => Ports.Inset(Root) == 20);
		Verify(() => Ports.Inset(State(10)) == 21.6);
		Verify(() => Ports.Inset(State(10) with { PortsSurrounding = 0 }) == 0);
	}

	/// <summary>
	/// state/fuzz-0d9d473878ae5176: a composite state holds an empty divider and a region, two components packed in a
	/// row the base value apart, though the first is 0 wide.
	/// </summary>
	[Test]
	public void PacksAComponentWithoutWidthTheBaseValueBeforeTheNext()
	{
		var region = Group("region", State(0, 0) with { MinimumSize = null }, Leaf("text", 136, 37), Leaf("end", 14.013293266296387, 14));
		var layout = Run(new LayeredNode("root", 0, 0, [Group("First", State(27.21875), Leaf("divider", 0, 0), region)], Root), Edge("edge0", "text", "end"));

		Verify(Near(layout.Nodes["First"], 12, 12, 256, 195), $"{layout.Nodes["First"]}");
		Verify(Near(layout.Nodes["divider"], 24, 48, 0, 0), $"{layout.Nodes["divider"]}");
		Verify(Near(layout.Nodes["region"], 48, 48, 184, 123), $"{layout.Nodes["region"]}");
		Verify(Near(layout.Nodes["root"], 0, 0, 280, 219), $"{layout.Nodes["root"]}");
	}

	/// <summary>
	/// flowchart/e2e-flowchart-visual-check-3258-should-render-subgraphs-with-large-nodespacing-and-rankspacing: a
	/// separate subgraph laid out right packs its two nodes, and an including one beside it spaces them by its node
	/// spacing.
	/// </summary>
	[Test]
	public void LaysOutAContainerInItsOwnDirectionBesideOneThatIncludesItsChildren()
	{
		var options = new LayeredGraphOptions(LayeredDirection.Right, LayeredHierarchy.IncludeChildren, 24, NodeNode: 50, EdgeEdge: 20, EdgeNodeBetweenLayers: 30, Padding: new LayeredPadding(24, 24, 24, 24), PortsSurrounding: 12, MinimumSize: (17.34375, 0), Header: (9.34375, 19));
		var y = Group("Y", options, Leaf("B", 152, 45), Leaf("D", 152, 45));
		var x = Group("X", options with { Hierarchy = LayeredHierarchy.SeparateChildren }, Leaf("A", 152, 45), Leaf("C", 152, 45));
		var layout = Run(new LayeredNode("root", 0, 0, [y, x], Root with { Direction = LayeredDirection.Right }), new LayeredEdge("L_X_Y_0", "X", "Y", []));

		Verify(Near(layout.Nodes["root"], 0, 0, 464, 236), $"{layout.Nodes["root"]}");
		Verify(Near(layout.Nodes["Y"], 252, 12, 200, 212), $"{layout.Nodes["Y"]}");
		Verify(Near(layout.Nodes["D"], 24, 143, 152, 45), $"{layout.Nodes["D"]}");
		Verify(Near(layout.Nodes["X"], 12, 25, 200, 186), $"{layout.Nodes["X"]}");
		Verify(Near(layout.Nodes["C"], 24, 117, 152, 45), $"{layout.Nodes["C"]}");
		Verify(() => Points(layout.Edges["L_X_Y_0"]) == "212,118 252,118");
	}

	/// <summary>
	/// state/e2e-state-diagram-nightly-check-default-theme: the edge to a note ends on the note's group in the root's run
	/// and goes on through the group's border to the note.
	/// </summary>
	[Test]
	public void TakesAnEdgeIntoAnIncludingContainerOnToTheNodeInside()
	{
		var note = Group("S----parent", State(0, 0, LayeredHierarchy.IncludeChildren) with { MinimumSize = null }, Leaf("note", 150, 78));
		var layout = Run(
			new LayeredNode("root", 0, 0, [Group("S", State(27.21875), Leaf("a", 136, 40)), note], Root),
			Edge("e0", "S", "note"));

		var route = layout.Edges["e0"];
		var group = layout.Nodes["S----parent"];
		var inside = layout.Nodes["note"];
		Verify(() => route.Container == "root");
		Verify(() => route.Points.Count == 3 && route.Points.All(p => p.X == route.Points[0].X));
		Verify(() => route.Points[1].Y == group.Y && route.Points[2].Y == group.Y + inside.Y);
	}

	/// <summary>
	/// A graph <see cref="SeparateRuns"/> does not take, which the engine lays out with the flat stages, and a graph whose
	/// containers all include their children, which it does take. An edge from a container to its own child is laid out
	/// without a route, because the flat stages end both its ends on the child.
	/// </summary>
	[Test]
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

			Verify(layout.Edges.ContainsKey("e") == routed, $"{why}");
			Verify(layout.Nodes.Count == input.Root.Children.Sum(c => 1 + c.Children.Count) + 1, $"{why}");
		}
	}

	/// <summary>
	/// agentflow/parser-agentflow-flow-self-reference-003: the edge from <c>m</c> to the flow <c>mid</c> that holds it
	/// leaves the boxes as they are without it, but for <c>m</c>, which sits at the bottom of its layer. It runs straight
	/// down from <c>m</c> to the border of <c>mid</c>, in the coordinates of <c>mid</c>.
	/// </summary>
	[Test]
	public void RunsAnEdgeToTheContainerThatHoldsItsSourceStraightToTheBorder()
	{
		LayeredGraphOptions Flow(double titleWidth) => State(titleWidth, 19, LayeredHierarchy.IncludeChildren);
		var leafFlow = Group("leafFlow", Flow(27.25), Leaf("c", 150, 51));
		var mid = Group("mid", Flow(22.5625), leafFlow, Leaf("m", 150, 51));
		var layout = Run(new LayeredNode("root", 0, 0, [Group("top", Flow(22.578125), mid)], Root), Edge("L_m_mid_0", "m", "mid"));

		Verify(() => Near(layout.Nodes["root"], 0, 0, 518, 291));
		Verify(() => Near(layout.Nodes["top"], 12, 12, 494, 267));
		Verify(() => Near(layout.Nodes["mid"], 24, 48, 446, 195));
		Verify(() => Near(layout.Nodes["leafFlow"], 24, 48, 198, 123));
		Verify(() => Near(layout.Nodes["c"], 24, 48, 150, 51));
		Verify(() => Near(layout.Nodes["m"], 272, 120, 150, 51));
		Verify(() => layout.Edges["L_m_mid_0"].Container == "mid");
		Verify(() => Points(layout.Edges["L_m_mid_0"]) == "347,171 347,195");
		Verify(() => layout.Edges["L_m_mid_0"].Labels.Count == 1);
	}

	/// <summary>
	/// flowchart/e2e-conf-and-directives-pr-check-no-config-use-default: the edges from <c>A</c> run straight on into the
	/// cluster to the centres of <c>B</c> and <c>C</c>, which sit at the top of their layer, and the cluster keeps its
	/// own 30 from the track of their jogs.
	/// </summary>
	[Test]
	public void RunsEdgesIntoAClusterToItsChildren()
	{
		var section = Group("section", State(44.359375, 19, LayeredHierarchy.IncludeChildren), Leaf("B", 186, 36), Leaf("C", 152, 45));
		var layout = Run(new LayeredNode("root", 0, 0, [section, Leaf("A", 150, 51)], Root), Edge("L_A_B_0", "A", "B"), Edge("L_A_C_0", "A", "C"));

		Verify(() => Near(layout.Nodes["A"], 163.5, 12, 150, 51));
		Verify(() => Near(layout.Nodes["section"], 12, 113, 436, 117));
		Verify(() => Near(layout.Nodes["B"], 24, 48, 186, 36));
		Verify(() => Near(layout.Nodes["C"], 260, 48, 152, 45));
		Verify(() => Near(layout.Nodes["root"], 0, 0, 460, 242));
		// The point on the cluster's border lies on a straight run, as 129,103 of ELK's route does.
		Verify(() => Points(layout.Edges["L_A_B_0"]) == "216.83,63 216.83,83 129,83 129,113 129,161");
		Verify(() => Points(layout.Edges["L_A_C_0"]) == "260.17,63 260.17,83 348,83 348,113 348,161");
	}

	/// <summary>
	/// state/fuzz-0064da32fd6cb3d4: the empty divider and the region of a state's concurrent regions do not fit one row
	/// of the packing, so the region goes under the divider.
	/// </summary>
	[Test]
	public void StacksTheChildrenOfASeparateContainerThatDoNotFitOneRow()
	{
		var region = Group("region", State(0, 0), Leaf("%", 136, 37));
		var state = Group("P", State(9.34375), Leaf("divider", 0, 0), region);
		var layout = Run(new LayeredNode("root", 0, 0, [state], Root));

		Verify(() => Near(layout.Nodes["P"], 12, 12, 232, 181));
		Verify(() => Near(layout.Nodes["divider"], 24, 48, 0, 0));
		Verify(() => Near(layout.Nodes["region"], 24, 72, 184, 85));
		Verify(() => Near(layout.Nodes["%"], 24, 24, 136, 37));
	}

	[Test]
	public void GivesTheSameValuesWithNewBuffersAndWithAScratch()
	{
		var input = new LayeredInput(
			new LayeredNode("root", 0, 0, [Leaf("x", 30, 20), Group("S", State(12), Leaf("a", 40, 20), Leaf("b", 40, 20), Leaf("c", 20, 20)), Leaf("z", 50, 30)], Root),
			[Edge("e0", "x", "S"), Edge("e1", "a", "b", 30), Edge("e2", "b", "a"), Edge("e3", "S", "z"), Edge("e4", "S", "S")]);
		var scratch = new DagreScratch();
		var expected = LayeredEngine.Run(input);
		foreach (var pass in new[] { 1, 2 })
		{
			var actual = LayeredEngine.Run(input, scratch);
			Verify(actual.Nodes.OrderBy(p => p.Key, StringComparer.Ordinal).SequenceEqual(expected.Nodes.OrderBy(p => p.Key, StringComparer.Ordinal)), $"pass {pass}");
			Verify(expected.Edges.All(p => Points(actual.Edges[p.Key]) == Points(p.Value)), $"pass {pass}");
		}
	}
}
