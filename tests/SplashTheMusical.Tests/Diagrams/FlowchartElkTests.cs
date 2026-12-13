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

	private static FlowNode Group(string id, string? parent = null, string? dir = null, string? algorithm = null) =>
		new() { Id = id, Label = id, ParentId = parent, IsGroup = true, IsSubgraph = true, Shape = "rect", Dir = dir, Padding = 8, ContainerAlgorithm = FlowchartElk.ContainerAlgorithmOf(algorithm) };

	private static FlowEdge Edge(string start, string end) => new() { Id = $"L_{start}_{end}_0", Start = start, End = end };

	private static string Ends(ElkGraph graph) => string.Join(", ", graph.Edges.Select(e => e.Source + ">" + e.Target + (e.LayoutReversed ? " reversed" : "")));

	private static string Options(ElkGraphNode node) =>
		string.Join(", ", (node.LayoutOptions ?? []).Where(o => o.Value is not null).Select(o => o.Key + "=" + o.Value));

	[VerifyTest]
	public void TheRootHasMermaidsLayeredOptionsInTheirOrderWithTheDiagramsDirection()
	{
		var graph = Build([Node("A")], [], "LR");

		var root = graph.Root;
		root.Id.Should().Be("root");
		root.Parent.Should().BeNull();
		Options(root).Should().Be("elk.hierarchyHandling=INCLUDE_CHILDREN, elk.algorithm=elk.layered, "
			+ "elk.layered.nodePlacement.strategy=BRANDES_KOEPF, elk.layered.nodePlacement.bk.fixedAlignment=BALANCED, "
			+ "elk.layered.mergeEdges=false, elk.direction=RIGHT, spacing.baseValue=40, "
			+ "elk.layered.crossingMinimization.forceNodeModelOrder=false, elk.layered.considerModelOrder.strategy=NODES_AND_EDGES, "
			+ "elk.layered.unnecessaryBendpoints=true, elk.layered.cycleBreaking.strategy=DEPTH_FIRST, "
			+ "elk.layered.layering.strategy=NETWORK_SIMPLEX, elk.layered.layering.coffmanGraham.layerBound=4, "
			+ "elk.layered.wrapping.multiEdge.improveCuts=true, elk.layered.wrapping.multiEdge.improveWrappedEdges=true, "
			+ "elk.layered.edgeRouting.selfLoopDistribution=EQUALLY, elk.layered.mergeHierarchyEdges=true, "
			+ "elk.spacing.portsSurrounding=[top=12,left=12,bottom=12,right=12]");
		NotNull(root.Children).Should().HaveCount(1);
		root.Children[0].Width.Should().BeGreaterThan(0);
		root.Children[0].Height.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void APresetAndTheConfigChooseTheStrategies()
	{
		var config = new MermaidConfig { Elk = new ElkConfig { Preset = "legacy", NodePlacementStrategy = "LINEAR_SEGMENTS" } };

		var options = Build([Node("A")], [], config: config).Root.LayoutOptions!;

		options["elk.layered.nodePlacement.strategy"].Should().Be("LINEAR_SEGMENTS");
		options["elk.layered.nodePlacement.bk.fixedAlignment"].Should().Be("NONE");
		options["elk.layered.cycleBreaking.strategy"].Should().Be("GREEDY");
	}

	[VerifyTest]
	public void AGroupHoldsItsChildrenAndGetsItsTitleAndContainerOptions()
	{
		var graph = Build([Group("G"), Node("A", "G"), Group("Empty")], []);

		var group = graph.Nodes["G"];
		group.Width.Should().NotHaveValue();
		group.Height.Should().NotHaveValue();
		group.Children!.Single().Id.Should().Be("A");
		group.Children![0].Parent.Should().Be("G");
		group.Labels.Single().Text.Should().Be("G");
		group.Labels[0].Width.Should().BeGreaterThan(0);
		group.LayoutOptions!["nodeSize.minimum"].Should().Be("(" + JsNumber.ToString(group.Labels[0].Width + 8) + ", 0)");
		group.LayoutOptions!["spacing.baseValue"].Should().Be("24");
		group.LayoutOptions["elk.padding"].Should().Be("[top=24,left=24,bottom=24,right=24]");
		group.LayoutOptions!.ContainsKey("elk.hierarchyHandling").Should().BeFalse();

		var empty = graph.Nodes["Empty"];
		empty.LayoutOptions.Should().BeNull();
		empty.Labels.Should().BeEmpty();
	}

	[VerifyTest]
	public void AGroupWithADirectionIsLaidOutOnItsOwnUntilAnEdgeCrossesItsBorder()
	{
		var alone = Build([Group("G", dir: "LR"), Node("A", "G"), Node("B", "G")], [Edge("A", "B")]).Nodes["G"];
		alone.LayoutOptions!["elk.direction"].Should().Be("RIGHT");
		alone.LayoutOptions["elk.hierarchyHandling"].Should().Be("SEPARATE_CHILDREN");

		var crossed = Build([Group("G", dir: "LR"), Node("A", "G"), Node("X")], [Edge("X", "A")]);
		var options = crossed.Nodes["G"].LayoutOptions!;
		options["elk.hierarchyHandling"].Should().Be("INCLUDE_CHILDREN");
		options.IndexOf("elk.hierarchyHandling").Should().Be(options.Count - 1);
		Options(crossed.Nodes["A"]).Should().Be("elk.hierarchyHandling=INCLUDE_CHILDREN");
		Options(crossed.Nodes["X"]).Should().Be("elk.hierarchyHandling=INCLUDE_CHILDREN");
	}

	[VerifyTest]
	public void AGroupWithAnAlgorithmOfItsOwnGetsTheContainerOptionsInMermaidsOrder()
	{
		var graph = Build([Group("G", algorithm: "elk.box"), Node("A", "G"), Node("B", "G")], [Edge("A", "B")]);

		var group = graph.Nodes["G"];
		var (width, height) = (group.Labels[0].Width, group.Labels[0].Height);
		Options(group).Should().Be("nodeSize.constraints=[MINIMUM_SIZE, NODE_LABELS], "
			+ "nodeSize.minimum=(" + JsNumber.ToString(width + 16) + ", " + JsNumber.ToString(height + 30) + "), "
			+ "spacing.baseValue=24, elk.layered.spacing.edgeNodeBetweenLayers=30, elk.spacing.edgeEdge=20, spacing.nodeNode=50, "
			+ "elk.padding=[top=" + JsNumber.ToString(height + 15) + ",left=15,bottom=15,right=15], "
			+ "nodeLabels.placement=[H_CENTER V_TOP, INSIDE], elk.layered.mergeEdges=false, elk.layered.nodePlacement.bk.fixedAlignment=BALANCED, "
			+ "elk.layered.nodePlacement.strategy=BRANDES_KOEPF, elk.layered.cycleBreaking.strategy=DEPTH_FIRST, "
			+ "elk.layered.nodePlacement.networkSimplex.nodeFlexibility=PORT_POSITION, "
			+ "elk.spacing.portsSurrounding=[top=12,left=12,bottom=12,right=12], elk.algorithm=elk.box, "
			+ "elk.hierarchyHandling=SEPARATE_CHILDREN, elk.aspectRatio=2.0, elk.contentAlignment=H_CENTER V_TOP, elk.expandNodes=true");
	}

	[VerifyTest]
	public void ARectpackingGroupGetsTheTighterOptions()
	{
		var group = Build([Group("G", algorithm: "elk.rectpacking"), Node("A", "G")], []).Nodes["G"];

		var options = group.LayoutOptions!;
		var height = group.Labels[0].Height;
		options["spacing.baseValue"].Should().Be("15");
		options["spacing.nodeNode"].Should().Be("15");
		options["elk.aspectRatio"].Should().Be("1.6");
		options["elk.rectpacking.widthApproximation.strategy"].Should().Be("SCANLINE");
		options["elk.padding"].Should().Be("[top=" + JsNumber.ToString(height + 10) + ",left=10,bottom=10,right=10]");
		options["nodeSize.minimum"].Should().EndWith(", " + JsNumber.ToString(height + 20) + ")");
	}

	[VerifyTest]
	public void AnAlgorithmElkDoesNotKnowIsIgnored()
	{
		var plain = Options(Build([Group("G"), Node("A", "G")], []).Nodes["G"]);

		Options(Build([Group("G", algorithm: "elk.sideways"), Node("A", "G")], []).Nodes["G"]).Should().Be(plain);
	}

	[VerifyTest]
	public void AnEdgeAcrossTheBorderTakesAGroupBackFromItsAlgorithm()
	{
		var graph = Build([Group("G", algorithm: "elk.box"), Node("A", "G"), Node("X")], [Edge("X", "A")]);

		var group = graph.Nodes["G"];
		Options(group).Should().Be("elk.layered.spacing.edgeNodeBetweenLayers=30, elk.spacing.edgeEdge=20, "
			+ "nodeLabels.placement=[H_CENTER V_TOP, INSIDE], elk.layered.mergeEdges=false, elk.layered.nodePlacement.bk.fixedAlignment=BALANCED, "
			+ "elk.layered.nodePlacement.strategy=BRANDES_KOEPF, elk.layered.cycleBreaking.strategy=DEPTH_FIRST, "
			+ "elk.layered.nodePlacement.networkSimplex.nodeFlexibility=PORT_POSITION, "
			+ "elk.spacing.portsSurrounding=[top=12,left=12,bottom=12,right=12], elk.hierarchyHandling=INCLUDE_CHILDREN, "
			+ "spacing.baseValue=24, spacing.nodeNode=50, nodeSize.constraints=[MINIMUM_SIZE, NODE_LABELS], "
			+ "nodeSize.minimum=(" + JsNumber.ToString(group.Labels[0].Width + 8) + ", 0)");
	}

	[VerifyTest]
	public void AnEdgeThatReentersAGroupIsReversed()
	{
		// A -> B inside G, then B -> X -> C with C inside G: the subgraph feedback edge of subgraphFeedbackEdges.ts.
		var graph = Build([Group("G"), Node("A", "G"), Node("B", "G"), Node("C", "G"), Node("X")], [Edge("A", "B"), Edge("B", "X"), Edge("X", "C")]);

		Ends(graph).Should().Be("A>B, B>X, C>X reversed");
	}

	[VerifyTest]
	public void OrientFeedbackEdgesFalseKeepsEveryEdgesDirection()
	{
		var config = new MermaidConfig { Elk = new ElkConfig { OrientFeedbackEdges = false } };

		var graph = Build([Group("G"), Node("A", "G"), Node("B", "G"), Node("C", "G"), Node("X")], [Edge("A", "B"), Edge("B", "X"), Edge("X", "C")], config: config);

		Ends(graph).Should().Be("A>B, B>X, X>C");
	}

	[VerifyTest]
	public void AnEdgeFromInsideAGroupGoesBeforeTheEdgeFromItsBorder()
	{
		FlowNode[] nodes = [Group("outer"), Node("da", "outer"), Node("a")];

		var leaving = Build(nodes, [Edge("outer", "a"), Edge("da", "a")]);
		var entering = Build(nodes, [Edge("a", "outer"), Edge("a", "da")]);
		var unrelated = Build(nodes, [Edge("a", "outer"), Edge("da", "outer")]);

		Ends(leaving).Should().Be("da>a, outer>a");
		Ends(entering).Should().Be("a>da, a>outer");
		Ends(unrelated).Should().Be("a>outer, da>outer");
	}

	[VerifyTest]
	public void KeepEntryNodeOnTopPinsTheEntryOfACycleToTheFirstLayer()
	{
		var config = new MermaidConfig { Elk = new ElkConfig { KeepEntryNodeOnTop = true } };
		FlowNode[] nodes = [Node("A"), Node("B"), Node("C")];
		FlowEdge[] edges = [Edge("A", "B"), Edge("B", "C"), Edge("C", "A")];

		var pinned = Build(nodes, edges, config: config);
		Options(pinned.Nodes["A"]).Should().Be("elk.layered.layering.layerConstraint=FIRST");
		pinned.Nodes["B"].LayoutOptions.Should().BeNull();
		pinned.Nodes["C"].LayoutOptions.Should().BeNull();

		var free = Build(nodes, edges);
		free.Nodes["A"].LayoutOptions.Should().BeNull();
	}

	[VerifyTest]
	public void AnAcyclicGraphNominatesNoEntry()
	{
		FlowchartElk.CyclicEntryNodes([Node("A"), Node("B")], [Edge("A", "B")]).Should().BeEmpty();
		string.Join(",", FlowchartElk.CyclicEntryNodes([Node("A"), Node("B"), Node("C")], [Edge("A", "B"), Edge("B", "C"), Edge("C", "B"), Edge("B", "A")])).Should().Be("A");
	}

	[VerifyTest]
	public void TerminalLabelsAreTailAndHeadLabelsPaddedPastTheirMarker()
	{
		var edge = new FlowEdge { Id = "e", Start = "A", End = "B", Label = "has", StartLabelRight = "1", EndLabelLeft = "*", ArrowTypeStart = "none", ArrowTypeEnd = "aggregation" };

		var labels = Build([Node("A"), Node("B")], [edge]).Edges.Single().Labels;

		labels.Should().HaveCount(3);
		labels[0].Text.Should().Be("has");
		labels[0].Width.Should().BeGreaterThan(0);
		labels[0].Terminal.Should().BeNull();
		string.Join(",", labels[0].LayoutOptions.Select(o => o.Key + "=" + o.Value)).Should().Be("edgeLabels.inline=true,edgeLabels.placement=CENTER");
		labels[1].Text.Should().Be("1");
		labels[1].Terminal.Should().Be("startRight");
		labels[1].LayoutOptions.Single().Value.Should().Be("TAIL");
		labels[2].Text.Should().Be("*");
		labels[2].Terminal.Should().Be("endLeft");
		labels[2].LayoutOptions.Single().Value.Should().Be("HEAD");

		var unmarked = Build([Node("A"), Node("B")], [new FlowEdge { Id = "e", Start = "A", End = "B", EndLabelLeft = "*", ArrowTypeEnd = "none" }]).Edges.Single().Labels;
		Math.Abs(labels[2].Width - unmarked[1].Width - 12).Should().BeLessThan(1e-9);
		Math.Abs(labels[2].Height - unmarked[1].Height - 12).Should().BeLessThan(1e-9);
	}

	[VerifyTest]
	public void AnEdgeWithoutALabelHasAnEmptyCentreLabel()
	{
		var label = Build([Node("A"), Node("B")], [Edge("A", "B")]).Edges.Single().Labels.Single();

		label.Text.Should().Be("");
		label.Width.Should().Be(0);
		label.Height.Should().Be(0);
	}

	[VerifyTest]
	public void OnlyTheLayeredAlgorithmGetsTerminalLabels()
	{
		FlowchartElk.Algorithm("elk").Should().Be("elk.layered");
		FlowchartElk.Algorithm(null).Should().Be("elk.layered");
		FlowchartElk.Algorithm("elk.mrtree").Should().Be("elk.mrtree");

		var config = new MermaidConfig { Layout = "elk.stress" };
		var edge = new FlowEdge { Id = "e", Start = "A", End = "B", EndLabelLeft = "*" };
		var graph = Build([Node("A"), Node("B")], [edge], config: config);
		graph.Root.LayoutOptions!["elk.algorithm"].Should().Be("elk.stress");
		graph.Edges.Single().Labels.Should().HaveCount(1);
	}

	[VerifyTest]
	public void ALabelsTextIsTheDbsSanitizedText()
	{
		FlowchartElk.LabelText("").Should().Be("");
		FlowchartElk.LabelText("plain > text").Should().Be("plain > text");
		FlowchartElk.LabelText("if n < 0").Should().Be("if n &lt; 0");
		FlowchartElk.LabelText("<**1**1").Should().Be("&lt;**1**1");
		FlowchartElk.LabelText("a<br/>b<br />c<BR\t/>d</br>e<br>f").Should().Be("a<br>b<br>c<br>d<br>e<br>f");
		FlowchartElk.LabelText("<b>bold</b>").Should().Be("<b>bold</b>");
		FlowchartElk.LabelText("test({ foo#colon; 'far' })").Should().Be("test({ fooﬂ°colon¶ß 'far' })");
		FlowchartElk.LabelText("#9829; and # alone;").Should().Be("ﬂ°°9829¶ß and # alone;");
	}

	[VerifyTest]
	public void AnEdgeLabelsLineBreaksAreLineFeeds()
	{
		FlowchartElk.EdgeLabelText("has<br />one<br/>two").Should().Be("has\none\ntwo");
		FlowchartElk.LineBreaksToLineFeeds("x < y<br>z").Should().Be("x < y\nz");
		FlowchartElk.LineBreaksToLineFeeds("<bra>").Should().Be("<bra>");

		var edge = new FlowEdge { Id = "e", Start = "A", End = "B", Label = "if n < 0<br/>then" };
		var label = Build([Node("A"), Node("B")], [edge]).Edges.Single().Labels[0];
		label.Text.Should().Be("if n &lt; 0\nthen");
		edge.Label.Should().Be("if n < 0<br/>then");
	}

	[VerifyTest]
	public void TheLabelFontSizeIsTheLastPixelSizeOfTheStyles()
	{
		FlowchartStyles.LabelFontSize([], []).Should().NotHaveValue();
		FlowchartStyles.LabelFontSize(["font-size:20px"], ["fill:#f9f", " font-size: 24px", "font-weight:bold"]).Should().Be(24);
		FlowchartStyles.LabelFontSize(["font-size:1.5em"], []).Should().NotHaveValue();
		FlowchartStyles.LabelFontSize(["font-size:0px"], []).Should().NotHaveValue();
	}

	[VerifyTest]
	public void TheInputLeavesTheLayoutDataUnmeasured()
	{
		var node = Node("A");
		var edge = new FlowEdge { Id = "e", Start = "A", End = "A", Label = "loop" };

		var graph = Build([node], [edge]);

		node.Width.Should().Be(0);
		edge.Width.Should().Be(0);
		graph.Nodes["A"].Width.Should().BeGreaterThan(0);
		graph.Edges.Single().Labels[0].Width.Should().BeGreaterThan(0);
	}
}
