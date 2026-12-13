using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Mindmap;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The mindmap's layout and renderer: mermaid.js's ids, classes and shapes, the sections, the layout the config names,
/// and both SVG outputs.
/// </summary>
public class MindmapRenderTests
{
	private const string Shapes = """
		mindmap
		  root((Root))
		    Default
		      Grandchild
		    [Square]
		    (Rounded)
		    {{Hexagon}}
		    )Cloud(
		    ))Bang((
		""";

	[VerifyTest]
	public void DrawsMermaidsElements()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Shapes));

		svg.Should().Contain("aria-roledescription=\"mindmap\"");
		svg.Should().Contain("id=\"mermaid_mindmap-pointEnd\" class=\"marker mindmap\"");
		svg.Should().Contain("class=\"node mindmap-node section-root section--1\" id=\"mermaid-node_0\"");
		svg.Should().Contain("class=\"basic label-container\"/>");
		svg.Should().Contain("class=\"node-bkg node-0\" id=\"mermaid-node_1\"");
		svg.Should().Contain("class=\"node-line-\"");
		svg.Should().Contain("id=\"mermaid-node_2\"");
		svg.Should().Contain("id=\"mermaid-edge_0_1\" class=\" edge-thickness-normal edge-pattern-solid edge section-edge-0 edge-depth-1\"");
		svg.Should().Contain("id=\"mermaid-edge_1_2\" class=\" edge-thickness-normal edge-pattern-solid edge section-edge-0 edge-depth-3\"");
		svg.Should().Contain("class=\"node mindmap-node section-5\" id=\"mermaid-node_7\"");
		svg.Should().NotContain("marker-end", "a mindmap's edges have no arrowheads");
		svg.Should().Contain(">Grandchild</tspan>");
		svg.Should().Contain("stroke-width:17");
	}

	[VerifyTest]
	public void EachChildOfTheRootStartsASection()
	{
		var layout = Layout(Shapes);

		var classes = layout.Root!.Nodes.Select(n => n.Classes).ToList();
		classes[0].Should().Be("node mindmap-node section-root section--1");
		classes[1].Should().Be("node mindmap-node section-0");
		classes[2].Should().Be("node mindmap-node section-0", "a grandchild takes its branch's section");
		classes[3].Should().Be("node mindmap-node section-1");
		classes[7].Should().Be("node mindmap-node section-5");
	}

	[VerifyTest]
	public void ColorByDepthGivesEachLevelASection()
	{
		var layout = Layout("---\nconfig:\n  mindmap:\n    colorBy: depth\n---\n" + Shapes);

		var classes = layout.Root!.Nodes.Select(n => n.Classes).ToList();
		classes[1].Should().Be("node mindmap-node section-0");
		classes[2].Should().Be("node mindmap-node section-1");
		classes[3].Should().Be("node mindmap-node section-0");
	}

	[VerifyTest]
	public void TheNodesDoNotOverlapAndTheEdgesStartAtTheirParents()
	{
		var layout = Layout(Shapes);

		var nodes = layout.Root!.Nodes;
		nodes.Should().HaveCount(8);
		for (var i = 0; i < nodes.Count; i++)
		{
			for (var j = i + 1; j < nodes.Count; j++)
			{
				var a = nodes[i].Geometry!.Bounds.Offset(new(nodes[i].X, nodes[i].Y));
				var b = nodes[j].Geometry!.Bounds.Offset(new(nodes[j].X, nodes[j].Y));
				(a.MaxX <= b.MinX || b.MaxX <= a.MinX || a.MaxY <= b.MinY || b.MaxY <= a.MinY).Should().BeTrue();
			}
		}

		layout.Root.Edges.Should().HaveCount(7);
		layout.ViewBox.Should().NotBeNull();
		layout.Height.Should().NotHaveValue("useMaxWidth leaves the height to the browser");
	}

	[VerifyTest]
	public void AReduxThemeDrawsTheDefaultNodeRounded()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: redux\n---\nmindmap\n  root\n    Child\n");

		svg.Should().NotContain("node-bkg");
		svg.Should().Contain("rx=\"12\" ry=\"12\" class=\"basic label-container\"", "roundedRect takes the theme's radius");
	}

	[VerifyTest]
	public void WritesTheAttributeOutput()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Shapes, new RenderOptions { Output = SvgOutput.Attributes }));

		svg.Should().NotContain("<style");
		svg.Should().NotContain("<marker");
		svg.Should().Contain(">Hexagon</tspan>");
		var edge = svg.IndexOf("id=\"mermaid-edge_0_1\"", StringComparison.Ordinal);
		var end = svg.IndexOf("/>", edge, StringComparison.Ordinal);
		svg[edge..end].Should().Contain("stroke-width=\"11\"").And.Contain("stroke=\"");
	}

	[VerifyTest]
	public void ADeepEdgeKeepsTheEdgeWidthWhereTheDepthsWidthIsNegative()
	{
		const string Deep = "mindmap\n  a\n    b\n      c\n        d\n          e\n            f\n";

		var styles = Mermaid.Default.RenderSvg(Deep);
		var attributes = Mermaid.Default.RenderSvg(Deep, new RenderOptions { Output = SvgOutput.Attributes });

		styles.Should().NotContain("stroke-width:-");
		var edge = attributes.IndexOf("edge-depth-9", StringComparison.Ordinal);
		attributes[edge..attributes.IndexOf("/>", edge, StringComparison.Ordinal)].Should().Contain("stroke-width=\"3\"");
	}

	[VerifyTest]
	public void TheLayoutTheConfigNamesLaysItOut()
	{
		var engine = new GridLayoutEngine("grid");
		var stm = new Mermaid(layoutEngines: [engine]);

		var svg = SvgDocuments.Checked(stm.RenderSvg("---\nconfig:\n  layout: grid\n---\n" + Shapes));

		engine.Graphs.Should().ContainSingle();
		engine.Graphs[0].Nodes.Should().HaveCount(8);
		svg.Should().Contain("id=\"mermaid-node_7\"");
	}

	[VerifyTest]
	[Row("dagre")]
	[Row("elk")]
	public void DagreAndElkLayItOutWithoutAWarning(string layout)
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($"---\nconfig:\n  layout: {layout}\n---\n" + Shapes, new RenderOptions { Diagnostics = diagnostics }));

		diagnostics.Should().BeEmpty();
		svg.Should().Contain("id=\"mermaid-edge_0_7\"");
	}

	[VerifyTest]
	public void ALayoutSTMDoesNotHaveFallsBackToCoseBilkentWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var tidy = Mermaid.Default.RenderSvg("---\nconfig:\n  layout: tidy-tree\n---\n" + Shapes, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().ContainSingle().Which.Message.Should().Be("STM has no layout tidy-tree, so the mindmap is laid out with cose-bilkent.");
		tidy.Should().Be(Mermaid.Default.RenderSvg(Shapes));
	}

	[VerifyTest]
	public void MermaidsDefaultLayoutElkIsNotAMindmapsLayout()
	{
		var stm = new Mermaid(new MermaidOptions { SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["theme"] = MermaidValue.FromString("forest") }) });
		var context = Context(stm, stm.Parse(Shapes));

		context.Config.Layout.Should().Be("elk");
		MindmapLayoutStep.LayoutName(context).Should().Be("cose-bilkent");
	}

	[VerifyTest]
	public void AnSvgLabelStartsAtItsLeft()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  htmlLabels: false\n---\nmindmap\n  root[Square]\n");

		svg.Should().Contain("text-anchor=\"start\"");
	}

	[VerifyTest]
	public void AMindmapWithoutNodesDrawsNothing()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("mindmap\n"));

		svg.Should().NotContain("<marker");
		svg.Should().NotContain("class=\"node");
	}

	private static MindmapLayout Layout(string source)
	{
		var document = (MindmapDocument)Mermaid.Default.Parse(source);
		return new MindmapModule().Layout(document, Context(Mermaid.Default, document));
	}

	private static DiagramRenderContext Context(Mermaid stm, MermaidDocument document) =>
		new(stm.ResolveStyles(document), "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
}
