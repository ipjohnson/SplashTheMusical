using AwesomeAssertions;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The agentflow layout and renderer: <see cref="AgentflowData"/>'s port of <c>getData</c>, the boxes of the layered
/// engine's drawing, and the SVG in both outputs with the flow containers, the kind classes and the agentflow markers.
/// </summary>
public class AgentflowRenderTests
{
	// corpus/agentflow/docs-agentflow-001.mmd.
	private const string Reviewer = """
		agentflow-beta TB
		  flow reviewer["Review Agent"]
		    changes["Gather changes"]@{ shape: input }
		    analyse["Analyse diff"]@{ shape: task }
		    lint["run_linter"]@{ shape: tool }
		    ok["Clean?"]@{ shape: decision }

		    changes --> analyse --> lint --> ok
		  end
		""";

	private const string Collapsed = """
		agentflow-beta LR
		  start["Start"]
		  flow outer["Outer"]
		    a["A"]
		    flow inner["Inner"]
		      b["B"]
		    end
		    a --> b
		  end
		  outer@{ view: collapsed }
		  start --> a
		  b -.- start
		  connector mail["Mail"]
		""";

	[Test]
	public void TheDrawingHasTheBoxesMermaidJsDraws()
	{
		// corpus/agentflow/docs-agentflow-001.boxes.txt.
		var layout = Layout(Reviewer);
		var boxes = FlowchartLayout.BoxesOf(layout.Root).ToDictionary(box => box.Kind + " " + box.Name);
		void Near(string name, double x, double y, double width, double height)
		{
			Verify(boxes.TryGetValue(name, out var box), $"no box {name} in {string.Join(", ", boxes.Keys)}");
			Verify(() => Math.Abs(box.X - x) <= 0.01 && Math.Abs(box.Y - y) <= 0.01, $"{name} at {box.X}, {box.Y}");
			Verify(() => Math.Abs(box.Width - width) <= 0.01 && Math.Abs(box.Height - height) <= 0.01, $"{name} is {box.Width} by {box.Height}");
		}

		Near("group reviewer", 12, 12, 234, 435);
		Near("node changes", 36, 60, 186, 36);
		Near("node analyse", 54, 120, 150, 51);
		Near("node lint", 47, 195, 164, 33);
		Near("node ok", 44, 252, 171, 171);
		var viewBox = layout.ViewBox!.Value;
		Verify(() => viewBox.X == 4 && viewBox.Y == 4 && viewBox.Width == 250 && viewBox.Height == 451);
	}

	[Test]
	public void ACollapsedFlowHidesWhatItHoldsAndTakesOverItsEdges()
	{
		var (nodes, edges) = Data(Collapsed);

		nodes.Select(n => n.Id).Should().Equal("outer", "start", "mail");
		var outer = nodes[0];
		Verify(() => outer.Shape == "collapsedGroup" && !outer.IsGroup && outer.ContainerType == "flow");

		// a --> b lies inside the collapsed flow and goes, and the edges that cross its border end on it.
		edges.Select(e => e.Start + " " + e.End).Should().Equal("start outer", "outer start");
		Verify(() => edges[1].Stroke == FlowchartStroke.Dotted && edges[1].ArrowTypeEnd == "none");
		Verify(() => edges[0].ArrowTypeEnd == "arrow_point");
	}

	[Test]
	public void ContainersTakeTheSlotsAfterTheKindsAndNodesTheClassOfTheirKind()
	{
		var (nodes, _) = Data("""
			agentflow-beta TB
			  flow outer["Outer"]
			    flow inner["Inner"]
			      t["T"]@{ shape: tool }
			    end
			    d["D"]@{ shape: decision }
			  end
			  i["I"]@{ shape: input }
			  r["R"]@{ shape: refdoc }
			  x["X"]@{ shape: action }
			  p["P"]
			  connector mail["Mail"]
			""");
		var byId = nodes.ToDictionary(n => n.Id);

		// redux-color's palette has 12 borders, so the 7 kinds leave 5 container slots, from 7 in depth-first order.
		Verify(() => byId["outer"].ColorIndex == 7 && byId["inner"].ColorIndex == 8);
		Verify(() => byId["t"].Classes == "default af-kind-tool");
		Verify(() => byId["d"].Classes == "default af-kind-decision");
		Verify(() => byId["i"].Classes == "default af-kind-input");
		Verify(() => byId["r"].Classes == "default af-kind-refdoc");
		Verify(() => byId["x"].Classes == "default af-kind-action");
		Verify(() => byId["p"].Classes == "default af-kind-task");
		Verify(() => byId["mail"].Classes == "default af-kind-connector");
		Verify(() => AgentflowData.ContainerSlot(5, 12) == 7 && AgentflowData.ContainerSlot(0, 0) == 7);
	}

	[Test]
	[Arguments(null, "roundedRect")]
	[Arguments("square", "roundedRect")]
	[Arguments("rect", "roundedRect")]
	[Arguments("tool", "subroutine")]
	[Arguments("lean_right", "lean-right")]
	[Arguments("decision", "diamond")]
	[Arguments("stadium", "roundedRect")]
	[Arguments("cylinder", "roundedRect")]
	[Arguments("cloud", "roundedRect")]
	public void NormaliseNodeShapesKeepsTheAgentflowVocabulary(string? type, string drawn) =>
		Verify(() => AgentflowData.DrawnShape(type) == drawn);

	[Test]
	public void TheSvgHasTheFlowContainersTheKindsAndTheAgentflowMarkers()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\ntitle: Review\n---\n" + Reviewer + "  reviewer --x outside\n"));

		svg.Should().Contain("class=\"cluster flow-cluster\" id=\"mermaid-reviewer\" data-look=\"neo\" data-color-id=\"color-7\"");
		svg.Should().Contain("rx=\"10\" ry=\"10\"");
		svg.Should().Contain("node default af-kind-decision");
		svg.Should().Contain("marker-end=\"url(#mermaid_agentflow-pointEnd-margin)\"");
		svg.Should().Contain("id=\"mermaid_agentflow-hierarchyEnd\"");
		svg.Should().Contain("class=\"agentflowTitleText\"");
	}

	[Test]
	public void ACollapsedFlowDrawsWithItsContainersCorners()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Collapsed));

		svg.Should().Contain("basic label-container flow-collapsed");
		svg.Should().Contain("collapsed-separator");
		svg.Should().NotContain("collapsed-group");
	}

	[Test]
	public void TheAttributeOutputDrawsWithoutAStylesheet()
	{
		var stm = new Mermaid();
		var options = new RenderOptions { Output = SvgOutput.Attributes };
		foreach (var source in new[] { Reviewer, Collapsed })
		{
			var svg = stm.RenderSvg(source, options);
			svg.Should().NotContain("<style");
			svg.Should().Contain("flow-");
		}
	}

	[Test]
	public void StrictStylingDropsTheStylingStatements()
	{
		const string Styled = """
			agentflow-beta TB
			  a["A"]:::hot --> b["B"]
			  classDef hot fill:#f00
			  style b fill:#0f0
			  linkStyle 0 stroke:#00f
			""";
		const string Plain = """
			agentflow-beta TB
			  a["A"] --> b["B"]
			""";
		var diagnostics = new List<MermaidDiagnostic>();
		var strict = new Mermaid().RenderSvg(Styled, new RenderOptions { StrictStyling = new StrictStyling(), Diagnostics = diagnostics });

		Verify(() => strict == new Mermaid().RenderSvg(Plain));
		diagnostics.Select(d => d.Message).Should().Equal(
			"Strict styling dropped classDef hot.",
			"Strict styling dropped class hot on a.",
			"Strict styling dropped style on b.",
			"Strict styling dropped linkStyle 0.");
	}

	private static (List<FlowNode> Nodes, List<FlowEdge> Edges) Data(string source)
	{
		var document = (AgentflowDocument)Mermaid.Default.Parse(source);
		return AgentflowData.Get(document, MermaidConfig.Resolve(null, document, document.DiagramType));
	}

	private static AgentflowLayout Layout(string source)
	{
		var document = (AgentflowDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new AgentflowModule().Layout(document, context);
	}
}
