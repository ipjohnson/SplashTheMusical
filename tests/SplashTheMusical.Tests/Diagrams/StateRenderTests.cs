using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The state layout and renderer: the graphs <see cref="StateLayoutStep"/> hands the dagre port, the boxes of the
/// drawing and the SVG of the cluster and node shapes state adds to the shared dagre renderer.
/// </summary>
public class StateRenderTests
{
	private const string Composite = """
		stateDiagram-v2
		  [*] --> Idle
		  state Parent {
		    A --> B
		  }
		  Idle --> A
		""";

	[VerifyTest]
	public void ACompositeStateIsACompoundNodeThatHoldsItsStates()
	{
		// The transition into A crosses Parent's border, so dagre lays out the whole diagram in one graph.
		var graphs = Layout(Composite).DagreInputs;
		graphs.Should().HaveCount(1);
		var graph = graphs[0];
		var parents = graph.Nodes.ToDictionary(node => node.Id, node => node.Parent);

		parents["A"].Should().Be("Parent");
		parents["B"].Should().Be("Parent");
		parents["Parent"].Should().BeNull();
		parents["Idle"].Should().BeNull();
		var edges = graph.Edges.Select(edge => (edge.V, edge.W)).ToList();
		edges.Should().Contain(("A", "B"));
		edges.Should().Contain(("Idle", "A"));
	}

	[VerifyTest]
	public void ACompositeStateWithNoCrossingTransitionIsLaidOutOnItsOwnFirst()
	{
		// As in corpus/state/e2e-state-diagram-nightly-check-simplest-composite-state.dagre.txt.
		var inputs = Layout("stateDiagram\n  state Parent {\n  C\n  }\n").DagreInputs;

		inputs.Should().HaveCount(2);
		SequenceAssert.Equal(inputs[0].Nodes.Select(node => (node.Id, node.Parent)), ("C", "Parent"), ("Parent", null));
		Math.Abs((inputs[0].Options.RankSep ?? 0) - 75).Should().BeLessThanOrEqualTo(1e-9);
		inputs[1].Nodes.Should().HaveCount(1);
		inputs[1].Nodes[0].Id.Should().Be("Parent");
		inputs[1].Nodes[0].Width.Should().BeGreaterThan(inputs[0].Nodes[0].Width);
	}

	[VerifyTest]
	public void ACompositeStateInsideItselfIsAParseError()
	{
		// graphlib's setParent refuses the cycle in mermaid.js too. Crash fuzz source 41109 of seed 1.
		var layout = () => Layout("stateDiagram-v2\n    state P {\n        state P {\n            [*] --> f\n        }\n    }\n");

		Throws<MermaidParseException>(() => layout()).Message.Should().Contain("Setting P as parent of P would create a cycle");
	}

	[VerifyTest]
	public void ACompositeStateThatDeclaresItsOwnIdIsOneGroupOutsideElksGraph()
	{
		// corpus/state/fuzz-047c5ed6c9d2e9eb. The inner statement changes the group a, whose parent becomes a, so
		// addVertices never reaches it and ELK lays out an empty root. mermaid.js draws the group a alone.
		var document = (StateDocument)Mermaid.Default.Parse("stateDiagram state  a\n{state\ta[[choice]]}");
		var context = new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, NoIcons.Instance, new LayoutEngines([], new ColumnElkEngine()), ResourceLimits.Unlimited);
		var children = -1;
		var layout = StateLayoutStep.Run(document, context, graph =>
		{
			children = graph.Root.Children!.Count;
			return GraphDrawing.Engine(context)(graph);
		});

		children.Should().Be(0);
		var box = layout.Boxes().Single();
		(box.Kind + " " + box.Name).Should().Be("group a");
	}

	[VerifyTest]
	public void AnEdgeInsideACompositeStateInsideItselfIsAParseErrorWithElk()
	{
		// mermaid.js's findCommonAncestor climbs from f to P, whose parent is P, without end.
		var document = (StateDocument)Mermaid.Default.Parse("stateDiagram-v2\n    state P {\n        state P {\n            [*] --> f\n        }\n    }\n");
		var context = new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);

		Throws<MermaidParseException>(() => new StateModule().Layout(document, context)).Message.Should().Contain("Setting P as parent of P would create a cycle");
	}

	[VerifyTest]
	public void OnlyAnEdgeThatClimbsIntoAParentCycleSendsTheGraphToDagre()
	{
		List<FlowNode> nodes =
		[
			new() { Id = "a", IsGroup = true, ParentId = "b" },
			new() { Id = "b", IsGroup = true, ParentId = "a" },
			new() { Id = "c", ParentId = "a" },
			new() { Id = "d" },
			new() { Id = "e" },
		];

		GraphDrawing.EdgeClimbsParentCycle(nodes, []).Should().BeFalse();
		GraphDrawing.EdgeClimbsParentCycle(nodes, [new() { Id = "de", Start = "d", End = "e" }]).Should().BeFalse();
		GraphDrawing.EdgeClimbsParentCycle(nodes, [new() { Id = "dc", Start = "d", End = "c" }]).Should().BeTrue();
		GraphDrawing.EdgeClimbsParentCycle([new() { Id = "a", IsGroup = true }, new() { Id = "a", ParentId = "a" }], [new() { Id = "ab", Start = "a", End = "b" }]).Should().BeTrue();
	}

	[VerifyTest]
	public void AClimbFollowsEveryParentOfAnId()
	{
		List<FlowNode> nodes =
		[
			new() { Id = "p", IsGroup = true },
			new() { Id = "q", IsGroup = true, ParentId = "x" },
			new() { Id = "x", ParentId = "p" },
			new() { Id = "x", ParentId = "q" },
		];
		List<FlowNode> acyclic =
		[
			new() { Id = "p", IsGroup = true },
			new() { Id = "q", IsGroup = true },
			new() { Id = "x", ParentId = "p" },
			new() { Id = "x", ParentId = "q" },
		];

		GraphDrawing.EdgeClimbsParentCycle(nodes, [new() { Id = "xy", Start = "x", End = "y" }]).Should().BeTrue();
		GraphDrawing.EdgeClimbsParentCycle(acyclic, [new() { Id = "xy", Start = "x", End = "y" }]).Should().BeFalse();
	}

	[VerifyTest]
	[Row("stateDiagram-v2\nnote right of A : hello\n")]
	[Row("stateDiagram-v2\nnote right of A\nend note\n")]
	[Row("stateDiagram-v2\nnote right of A : hello\nA --> B\n")]
	public void ANoteOnAStateNotYetMetIsAParseError(string source)
	{
		// mermaid.js 12.3.0 refuses each of these, as in corpus/state/fuzz-2da412f910397035.
		var layout = () => Layout(source);

		Throws<MermaidParseException>(() => layout()).Message.Should().Contain("No such shape: undefined. Please check your syntax.");
	}

	[VerifyTest]
	[Row("stateDiagram-v2\nA\nnote right of A\nend note\n")]
	[Row("stateDiagram-v2\nA --> B\nnote right of A : hello\n")]
	public void ANoteOnAStateMetBeforeIsLaidOut(string source) =>
		Layout(source).DagreInputs.Count.Should().BeGreaterThan(0);

	[VerifyTest]
	public void ConcurrentRegionsAreCompoundNodesInsideTheirState()
	{
		// A region no transition leaves is laid out in a graph of its own, and is a leaf of its parent's graph.
		var inputs = Layout("stateDiagram-v2\n  [*] --> Active\n  state Active {\n    X --> Y\n    --\n    P --> Q\n  }\n").DagreInputs;
		var parents = new Dictionary<string, string?>(StringComparer.Ordinal);
		foreach (var node in inputs.SelectMany(input => input.Nodes))
		{
			if (node.Parent is not null || !parents.ContainsKey(node.Id))
			{
				parents[node.Id] = node.Parent;
			}
		}

		var regionOfX = parents["X"];
		var regionOfP = parents["P"];
		NotNull(regionOfX);
		regionOfX.Should().NotBe("Active");
		NotNull(regionOfP);
		regionOfP.Should().NotBe(regionOfX);
		parents[regionOfX!].Should().Be("Active");
		parents[regionOfP!].Should().Be("Active");
	}

	[VerifyTest]
	public void TheCompositeFrameHoldsItsStatesAndTheOthersAreOutside()
	{
		var boxes = Layout(Composite).Boxes().ToDictionary(box => box.Kind + " " + box.Name);
		var group = boxes["group Parent"];

		foreach (var name in new[] { "node A", "node B" })
		{
			var node = boxes[name];
			node.X.Should().BeGreaterThanOrEqualTo(group.X);
			node.Y.Should().BeGreaterThanOrEqualTo(group.Y);
			(node.X + node.Width).Should().BeLessThanOrEqualTo(group.X + group.Width);
			(node.Y + node.Height).Should().BeLessThanOrEqualTo(group.Y + group.Height);
		}

		var idle = boxes["node Idle"];
		(idle.Y + idle.Height <= group.Y || idle.Y >= group.Y + group.Height).Should().BeTrue();
	}

	[VerifyTest]
	public void TheSvgDrawsTheStateShapesAndPassesTheSanitizer()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			stateDiagram-v2
			  [*] --> Idle
			  Idle : waiting
			  Idle : for work
			  state Busy {
			    Run --> Done
			    --
			    Log --> Flush
			  }
			  Idle --> Busy : start
			  note right of Idle : a note
			  Busy --> [*]
			"""));

		svg.Should().Contain("aria-roledescription=\"stateDiagram\"");
		svg.Should().Contain("class=\"outer\"", $"a composite state is drawn as roundedWithTitle");
		svg.Should().Contain("class=\"inner\"");
		svg.Should().Contain("class=\"divider\"", $"a concurrent region is drawn as divider");
		svg.Should().Contain("fill=\"none\"", $"a note's group is drawn as noteGroup");
		svg.Should().Contain("marker-end=\"url(#mermaid_stateDiagram-barbEnd-margin)\"");

		// A state with two descriptions is a rectWithTitle whose title is the first description, so its id is not drawn.
		svg.Should().NotContain(">Idle<");
		foreach (var text in new[] { "waiting", "for work", "Busy", "start", "a note" })
		{
			svg.Should().Contain(">" + text + "<");
		}
	}

	[VerifyTest]
	[Row("neo", null, "#ffffff", "#000000", "#28253D")]
	[Row("classic", "default", "#ECECFF", "#333333", "#9370DB")]
	[Row("neo", "redux-dark", "#111113", "#cccccc", "#FFFFFF")]
	public void TheEndStateIsARingWithAFilledDot(string look, string? theme, string ring, string lineColor, string dot)
	{
		// The fills and strokes mermaid.js gives roughjs, as in corpus/state's oracle SVGs of these looks and themes.
		var themeLine = theme is null ? "" : $"  theme: {theme}\n";
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			$"---\nconfig:\n  look: {look}\n{themeLine}---\nstateDiagram-v2\n  [*] --> Running\n  state f <<fork>>\n  Running --> f\n  f --> [*]\n"));

		svg.Should().Contain($"<g class=\"outer-path\"><circle cx=\"0\" cy=\"0\" r=\"7\" fill=\"{ring}\" stroke=\"{lineColor}\" stroke-width=\"2\"/>"
				+ $"<circle cx=\"0\" cy=\"0\" r=\"2.5\" fill=\"{dot}\" stroke=\"{dot}\" stroke-width=\"2\"/></g>");
		svg.Should().Contain($"<path d=\"M-35,-5 L35,-5 L35,5 L-35,5 Z\" fill=\"{lineColor}\" stroke=\"{lineColor}\" stroke-width=\"1.3\"/>", $"the fork bar is filled with lineColor");
	}

	[VerifyTest]
	[Row("classic", "default", "5")]
	[Row("neo", "redux", "12")]
	[Row("neo", "neo", "3")]
	public void TheFramesTakeTheCornersOfTheStylesheet(string look, string theme, string cluster)
	{
		// The rx and ry rules of mermaid.js's state stylesheet, which win over the attributes of its shapes.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			$"---\nconfig:\n  look: {look}\n  theme: {theme}\n---\nstateDiagram-v2\n  state Busy {{\n    Run --> Done\n  }}\n  Idle : waiting\n  Idle : for work\n  [*] --> Idle\n  Idle --> Busy\n"));

		Tag(svg, "class=\"basic label-container\"").Should().Contain(" rx=\"5\" ry=\"5\" ");
		Tag(svg, "class=\"outer title-state\"").Should().Contain(" rx=\"5\" ry=\"5\" ");
		Tag(svg, "<rect class=\"outer\"").Should().Contain($" rx=\"{cluster}\" ry=\"{cluster}\" ");
		Tag(svg, "<rect class=\"inner\"").Should().NotContain(" rx=");
	}

	// insertLookDefs writes the gradient for every layout. The shared neo rules stroke the states and the end state's ring
	// with it, and the state template's neo rule strokes a composite state's frames with it.
	[VerifyTest]
	[Row("neo", "#0042eb", "#eb0042")]
	[Row("neo-dark", "#0042eb", "#eb0042")]
	public void TheNeoThemeWritesTheGradientTheNodesAreStrokedWith(string theme, string start, string stop)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			$"---\nconfig:\n  look: neo\n  theme: {theme}\n---\nstateDiagram-v2\n  [*] --> Idle\n  state Busy {{\n    Run --> Done\n  }}\n  Idle --> Busy\n  Busy --> [*]\n"));

		svg.Should().Contain("<linearGradient id=\"mermaid-gradient\" gradientUnits=\"objectBoundingBox\" x1=\"0%\" y1=\"0%\" x2=\"100%\" y2=\"0%\">"
			+ $"<stop offset=\"0%\" stop-color=\"{start}\" stop-opacity=\"1\"/><stop offset=\"100%\" stop-color=\"{stop}\" stop-opacity=\"1\"/></linearGradient>");
		svg.Should().Contain("#mermaid [data-look=\"neo\"].node rect,#mermaid [data-look=\"neo\"].cluster rect,#mermaid [data-look=\"neo\"].node polygon{stroke:url(#mermaid-gradient);");
		svg.Should().Contain("#mermaid [data-look=\"neo\"].statediagram-cluster rect{fill:");
		svg.Should().Contain(";stroke:url(#mermaid-gradient);stroke-width:");
	}

	[VerifyTest]
	public void AThemeWithoutUseGradientWritesNoGradientAndScopesItsShadow()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(
			"---\nconfig:\n  look: neo\n  theme: redux\n---\nstateDiagram-v2\n  state Busy {\n    Run --> Done\n  }\n"));

		svg.Should().NotContain("<linearGradient");
		svg.Should().NotContain("-gradient)");
		svg.Should().Contain("#mermaid [data-look=\"neo\"].statediagram-cluster rect.outer{filter:url(#mermaid-drop-shadow);}");
	}

	// The start tag that holds the text.
	private static string Tag(string svg, string text)
	{
		var at = svg.IndexOf(text, StringComparison.Ordinal);
		at.Should().BeGreaterThanOrEqualTo(0, $"no tag holds {text}");
		var start = svg.LastIndexOf('<', at);
		return svg[start..(svg.IndexOf('>', at) + 1)];
	}

	private static StateLayout Layout(string source)
	{
		var document = (StateDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(DagreSite.Config, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited) { RecordDagreInputs = true };
		return new StateModule().Layout(document, context);
	}
}
