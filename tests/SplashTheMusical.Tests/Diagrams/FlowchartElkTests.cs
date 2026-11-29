using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The rules of <c>buildElkGraphFromLayoutData</c> that <see cref="FlowchartElk"/> ports, on graphs small enough to
/// read. ElkInputTests in the conformance project compares the whole graph with every recording.
/// </summary>
public class FlowchartElkTests
{
	private static ElkGraph Build(IEnumerable<FlowNode> nodes, IEnumerable<FlowEdge> edges, string direction = "TB", MermaidConfig? config = null)
	{
		config ??= new MermaidConfig();
		var measure = new FlowchartMeasure(config, "mermaid", FlowchartModule.FlowchartV2, TextMeasurer.Default);
		return new FlowchartElk(measure).Input([.. nodes], [.. edges], direction, config);
	}

	private static FlowNode Node(string id, string? parent = null) => new() { Id = id, Label = id, ParentId = parent };

	private static FlowNode Group(string id, string? parent = null, string? dir = null) =>
		new() { Id = id, Label = id, ParentId = parent, IsGroup = true, IsSubgraph = true, Shape = "rect", Dir = dir, Padding = 8 };

	private static FlowEdge Edge(string start, string end) => new() { Id = $"L_{start}_{end}_0", Start = start, End = end };

	private static string Ends(ElkGraph graph) => string.Join(", ", graph.Edges.Select(e => e.Source + ">" + e.Target + (e.LayoutReversed ? " reversed" : "")));

	private static string Options(ElkGraphNode node) =>
		string.Join(", ", (node.LayoutOptions ?? []).Where(o => o.Value is not null).Select(o => o.Key + "=" + o.Value));

	[Test]
	public void TheRootHasMermaidsLayeredOptionsInTheirOrderWithTheDiagramsDirection()
	{
		var graph = Build([Node("A")], [], "LR");

		var root = graph.Root;
		Verify(() => root.Id == "root" && root.Parent == null);
		Verify(() => Options(root) == "elk.hierarchyHandling=INCLUDE_CHILDREN, elk.algorithm=elk.layered, "
			+ "elk.layered.nodePlacement.strategy=BRANDES_KOEPF, elk.layered.nodePlacement.bk.fixedAlignment=BALANCED, "
			+ "elk.layered.mergeEdges=false, elk.direction=RIGHT, spacing.baseValue=40, "
			+ "elk.layered.crossingMinimization.forceNodeModelOrder=false, elk.layered.considerModelOrder.strategy=NODES_AND_EDGES, "
			+ "elk.layered.unnecessaryBendpoints=true, elk.layered.cycleBreaking.strategy=DEPTH_FIRST, "
			+ "elk.layered.layering.strategy=NETWORK_SIMPLEX, elk.layered.layering.coffmanGraham.layerBound=4, "
			+ "elk.layered.wrapping.multiEdge.improveCuts=true, elk.layered.wrapping.multiEdge.improveWrappedEdges=true, "
			+ "elk.layered.edgeRouting.selfLoopDistribution=EQUALLY, elk.layered.mergeHierarchyEdges=true, "
			+ "elk.spacing.portsSurrounding=[top=12,left=12,bottom=12,right=12]");
		Verify(() => root.Children!.Count == 1 && root.Children[0].Width > 0 && root.Children[0].Height > 0);
	}

	[Test]
	public void APresetAndTheConfigChooseTheStrategies()
	{
		var config = new MermaidConfig { Elk = new ElkConfig { Preset = "legacy", NodePlacementStrategy = "LINEAR_SEGMENTS" } };

		var options = Build([Node("A")], [], config: config).Root.LayoutOptions!;

		Verify(() => options["elk.layered.nodePlacement.strategy"] == "LINEAR_SEGMENTS");
		Verify(() => options["elk.layered.nodePlacement.bk.fixedAlignment"] == "NONE");
		Verify(() => options["elk.layered.cycleBreaking.strategy"] == "GREEDY");
	}

	[Test]
	public void AGroupHoldsItsChildrenAndGetsItsTitleAndContainerOptions()
	{
		var graph = Build([Group("G"), Node("A", "G"), Group("Empty")], []);

		var group = graph.Nodes["G"];
		Verify(() => group.Width == null && group.Height == null);
		Verify(() => group.Children!.Single().Id == "A" && group.Children![0].Parent == "G");
		Verify(() => group.Labels.Single().Text == "G" && group.Labels[0].Width > 0);
		Verify(() => group.LayoutOptions!["nodeSize.minimum"] == "(" + JsNumber.ToString(group.Labels[0].Width + 8) + ", 0)");
		Verify(() => group.LayoutOptions!["spacing.baseValue"] == "24" && group.LayoutOptions["elk.padding"] == "[top=24,left=24,bottom=24,right=24]");
		Verify(() => !group.LayoutOptions!.ContainsKey("elk.hierarchyHandling"));

		var empty = graph.Nodes["Empty"];
		Verify(() => empty.LayoutOptions == null && empty.Labels.Count == 0);
	}

	[Test]
	public void AGroupWithADirectionIsLaidOutOnItsOwnUntilAnEdgeCrossesItsBorder()
	{
		var alone = Build([Group("G", dir: "LR"), Node("A", "G"), Node("B", "G")], [Edge("A", "B")]).Nodes["G"];
		Verify(() => alone.LayoutOptions!["elk.direction"] == "RIGHT" && alone.LayoutOptions["elk.hierarchyHandling"] == "SEPARATE_CHILDREN");

		var crossed = Build([Group("G", dir: "LR"), Node("A", "G"), Node("X")], [Edge("X", "A")]);
		var options = crossed.Nodes["G"].LayoutOptions!;
		Verify(() => options["elk.hierarchyHandling"] == "INCLUDE_CHILDREN");
		Verify(() => options.IndexOf("elk.hierarchyHandling") == options.Count - 1);
		Verify(() => Options(crossed.Nodes["A"]) == "elk.hierarchyHandling=INCLUDE_CHILDREN");
		Verify(() => Options(crossed.Nodes["X"]) == "elk.hierarchyHandling=INCLUDE_CHILDREN");
	}

	[Test]
	public void AnEdgeThatReentersAGroupIsReversed()
	{
		// A -> B inside G, then B -> X -> C with C inside G: the subgraph feedback edge of subgraphFeedbackEdges.ts.
		var graph = Build([Group("G"), Node("A", "G"), Node("B", "G"), Node("C", "G"), Node("X")], [Edge("A", "B"), Edge("B", "X"), Edge("X", "C")]);

		Verify(() => Ends(graph) == "A>B, B>X, C>X reversed");
	}

	[Test]
	public void OrientFeedbackEdgesFalseKeepsEveryEdgesDirection()
	{
		var config = new MermaidConfig { Elk = new ElkConfig { OrientFeedbackEdges = false } };

		var graph = Build([Group("G"), Node("A", "G"), Node("B", "G"), Node("C", "G"), Node("X")], [Edge("A", "B"), Edge("B", "X"), Edge("X", "C")], config: config);

		Verify(() => Ends(graph) == "A>B, B>X, X>C");
	}

	[Test]
	public void AnEdgeFromInsideAGroupGoesBeforeTheEdgeFromItsBorder()
	{
		FlowNode[] nodes = [Group("outer"), Node("da", "outer"), Node("a")];

		var leaving = Build(nodes, [Edge("outer", "a"), Edge("da", "a")]);
		var entering = Build(nodes, [Edge("a", "outer"), Edge("a", "da")]);
		var unrelated = Build(nodes, [Edge("a", "outer"), Edge("da", "outer")]);

		Verify(() => Ends(leaving) == "da>a, outer>a");
		Verify(() => Ends(entering) == "a>da, a>outer");
		Verify(() => Ends(unrelated) == "a>outer, da>outer");
	}

	[Test]
	public void KeepEntryNodeOnTopPinsTheEntryOfACycleToTheFirstLayer()
	{
		var config = new MermaidConfig { Elk = new ElkConfig { KeepEntryNodeOnTop = true } };
		FlowNode[] nodes = [Node("A"), Node("B"), Node("C")];
		FlowEdge[] edges = [Edge("A", "B"), Edge("B", "C"), Edge("C", "A")];

		var pinned = Build(nodes, edges, config: config);
		Verify(() => Options(pinned.Nodes["A"]) == "elk.layered.layering.layerConstraint=FIRST");
		Verify(() => pinned.Nodes["B"].LayoutOptions == null && pinned.Nodes["C"].LayoutOptions == null);

		var free = Build(nodes, edges);
		Verify(() => free.Nodes["A"].LayoutOptions == null);
	}

	[Test]
	public void AnAcyclicGraphNominatesNoEntry()
	{
		Verify(() => FlowchartElk.CyclicEntryNodes([Node("A"), Node("B")], [Edge("A", "B")]).Count == 0);
		Verify(() => string.Join(",", FlowchartElk.CyclicEntryNodes([Node("A"), Node("B"), Node("C")], [Edge("A", "B"), Edge("B", "C"), Edge("C", "B"), Edge("B", "A")])) == "A");
	}

	[Test]
	public void TerminalLabelsAreTailAndHeadLabelsPaddedPastTheirMarker()
	{
		var edge = new FlowEdge { Id = "e", Start = "A", End = "B", Label = "has", StartLabelRight = "1", EndLabelLeft = "*", ArrowTypeStart = "none", ArrowTypeEnd = "aggregation" };

		var labels = Build([Node("A"), Node("B")], [edge]).Edges.Single().Labels;

		Verify(() => labels.Count == 3);
		Verify(() => labels[0].Text == "has" && labels[0].Width > 0 && labels[0].Terminal == null);
		Verify(() => string.Join(",", labels[0].LayoutOptions.Select(o => o.Key + "=" + o.Value)) == "edgeLabels.inline=true,edgeLabels.placement=CENTER");
		Verify(() => labels[1].Text == "1" && labels[1].Terminal == "startRight" && labels[1].LayoutOptions.Single().Value == "TAIL");
		Verify(() => labels[2].Text == "*" && labels[2].Terminal == "endLeft" && labels[2].LayoutOptions.Single().Value == "HEAD");

		var unmarked = Build([Node("A"), Node("B")], [new FlowEdge { Id = "e", Start = "A", End = "B", EndLabelLeft = "*", ArrowTypeEnd = "none" }]).Edges.Single().Labels;
		Verify(() => Math.Abs(labels[2].Width - unmarked[1].Width - 12) < 1e-9 && Math.Abs(labels[2].Height - unmarked[1].Height - 12) < 1e-9);
	}

	[Test]
	public void AnEdgeWithoutALabelHasAnEmptyCentreLabel()
	{
		var label = Build([Node("A"), Node("B")], [Edge("A", "B")]).Edges.Single().Labels.Single();

		Verify(() => label.Text == "" && label.Width == 0 && label.Height == 0);
	}

	[Test]
	public void OnlyTheLayeredAlgorithmGetsTerminalLabels()
	{
		Verify(() => FlowchartElk.Algorithm("elk") == "elk.layered");
		Verify(() => FlowchartElk.Algorithm(null) == "elk.layered");
		Verify(() => FlowchartElk.Algorithm("elk.mrtree") == "elk.mrtree");

		var config = new MermaidConfig { Layout = "elk.stress" };
		var edge = new FlowEdge { Id = "e", Start = "A", End = "B", EndLabelLeft = "*" };
		var graph = Build([Node("A"), Node("B")], [edge], config: config);
		Verify(() => graph.Root.LayoutOptions!["elk.algorithm"] == "elk.stress");
		Verify(() => graph.Edges.Single().Labels.Count == 1);
	}

	[Test]
	public void ALabelsTextIsTheDbsSanitizedText()
	{
		Verify(() => FlowchartElk.LabelText("") == "");
		Verify(() => FlowchartElk.LabelText("plain > text") == "plain > text");
		Verify(() => FlowchartElk.LabelText("if n < 0") == "if n &lt; 0");
		Verify(() => FlowchartElk.LabelText("<**1**1") == "&lt;**1**1");
		Verify(() => FlowchartElk.LabelText("a<br/>b<br />c<BR\t/>d</br>e<br>f") == "a<br>b<br>c<br>d<br>e<br>f");
		Verify(() => FlowchartElk.LabelText("<b>bold</b>") == "<b>bold</b>");
		Verify(() => FlowchartElk.LabelText("test({ foo#colon; 'far' })") == "test({ fooﬂ°colon¶ß 'far' })");
		Verify(() => FlowchartElk.LabelText("#9829; and # alone;") == "ﬂ°°9829¶ß and # alone;");
	}

	[Test]
	public void AnEdgeLabelsLineBreaksAreLineFeeds()
	{
		Verify(() => FlowchartElk.EdgeLabelText("has<br />one<br/>two") == "has\none\ntwo");
		Verify(() => FlowchartElk.LineBreaksToLineFeeds("x < y<br>z") == "x < y\nz");
		Verify(() => FlowchartElk.LineBreaksToLineFeeds("<bra>") == "<bra>");

		var edge = new FlowEdge { Id = "e", Start = "A", End = "B", Label = "if n < 0<br/>then" };
		var label = Build([Node("A"), Node("B")], [edge]).Edges.Single().Labels[0];
		Verify(() => label.Text == "if n &lt; 0\nthen");
		Verify(() => edge.Label == "if n < 0<br/>then");
	}

	[Test]
	public void TheLabelFontSizeIsTheLastPixelSizeOfTheStyles()
	{
		Verify(() => FlowchartStyles.LabelFontSize([], []) == null);
		Verify(() => FlowchartStyles.LabelFontSize(["font-size:20px"], ["fill:#f9f", " font-size: 24px", "font-weight:bold"]) == 24);
		Verify(() => FlowchartStyles.LabelFontSize(["font-size:1.5em"], []) == null);
		Verify(() => FlowchartStyles.LabelFontSize(["font-size:0px"], []) == null);
	}

	[Test]
	public void TheInputLeavesTheLayoutDataUnmeasured()
	{
		var node = Node("A");
		var edge = new FlowEdge { Id = "e", Start = "A", End = "A", Label = "loop" };

		var graph = Build([node], [edge]);

		Verify(() => node.Width == 0 && edge.Width == 0);
		Verify(() => graph.Nodes["A"].Width > 0 && graph.Edges.Single().Labels[0].Width > 0);
	}
}
