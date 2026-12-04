using AwesomeAssertions;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The sankey layout and renderer: d3-sankey's boxes, the labels' places and texts, the node and link colours, the
/// viewBox and the SVG in both outputs.
/// </summary>
public class SankeyRenderTests
{
	[Test]
	public void LabelsSitBesideTheirNodesByTheHalfOfTheChart()
	{
		// corpus/sankey/docs-sankey-003: the oracle's node boxes, and a viewBox that the label of Losses opens upward.
		var layout = Layout("sankey\n\nBio-conversion,Losses,26.862\nBio-conversion,Solid,280.322\nBio-conversion,Gas,81.144\n");
		layout.Nodes.Select(n => n.Id).Should().Equal("Bio-conversion", "Losses", "Solid", "Gas");
		Near(Box(layout.Nodes[0]), 0, 35.261, 10, 346);
		Near(Box(layout.Nodes[1]), 590, 0, 10, 23.934);
		layout.Labels.Select(l => l.Text).Should().Equal("Bio-conversion 388.33", "Losses 26.86", "Solid 280.32", "Gas 81.14");
		Verify(() => !layout.Labels[0].AnchorEnd && layout.Labels[0].X == 16);
		Verify(() => layout.Labels[1].AnchorEnd && layout.Labels[1].X == 584);
		Verify(() => layout.LabelDy == "0em");
		var viewBox = layout.ViewBox!.Value;
		Verify(() => viewBox.X == 0 && viewBox.Width == 600);
		Verify(() => Math.Abs(viewBox.Y - -1.033) < 0.001 && Math.Abs(viewBox.Height - 401.033) < 0.001, $"{viewBox}");
		Near(layout.Links[1].Box, 10, 175.817, 580, 8.261);
	}

	[Test]
	public void OutlinedLabelsSitBeforeTheLayerOfTheLargestNode()
	{
		// corpus/sankey/e2e-sankey-nightly-check-outlined-labels: every node has the value 10, so the first, a, is the
		// largest, and every label is after its node.
		var layout = Layout("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n  b,c,10\n");
		Verify(() => layout.Outlined);
		layout.Labels.Select(l => l.AnchorEnd).Should().Equal(false, false, false);
		Verify(() => Math.Abs(layout.ViewBox!.Value.Width - 632.469) < 0.001, $"{layout.ViewBox}");

		// b and c both have 30, and b comes first, so a's label is before it.
		var centred = Layout("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n  b,c,30\n");
		centred.Labels.Select(l => l.AnchorEnd).Should().Equal(true, false, false);
	}

	[Test]
	public void WithoutValuesALabelIsTheIdMovedDown()
	{
		var layout = Layout("---\nconfig:\n  sankey:\n    showValues: false\n---\nsankey\n  a,b,10\n");
		layout.Labels.Select(l => l.Text).Should().Equal("a", "b");
		Verify(() => layout.LabelDy == "0.35em");
	}

	[Test]
	public void ValuesAreRoundedToHundredthsBetweenThePrefixAndSuffix()
	{
		var layout = Layout("---\nconfig:\n  sankey:\n    prefix: $\n    suffix: B\n---\nsankey\n  a,b,1.239\n");
		layout.Labels.Select(l => l.Text).Should().Equal("a $1.24B", "b $1.24B");
	}

	[Test]
	public void NodesWithoutAConfiguredColourTakeTheNextColourOfTheScheme()
	{
		// corpus/sankey/e2e-sankey-nightly-check-fallback-colors-for-unspecified-nodes: a is red, and b and c take
		// schemeTableau10's first two colours, because a never reaches the scale.
		var layout = Layout("---\nconfig:\n  sankey:\n    nodeColors:\n      a: '#ff0000'\n---\nsankey\n  a,b,10\n  b,c,20\n");
		layout.Nodes.Select(n => n.Fill).Should().Equal("#ff0000", "#4e79a7", "#f28e2c");
		Verify(() => layout.Links[0].StartColor == "#ff0000" && layout.Links[0].EndColor == "#4e79a7");
		Verify(() => layout.Links[0].Stroke == "url(#mermaid-linearGradient-4)");
		layout.Nodes.Select(n => n.ElementId).Should().Equal("mermaid-node-1", "mermaid-node-2", "mermaid-node-3");
	}

	[Test]
	public void LinkColourIsTheSourcesTheTargetsOrAColour()
	{
		static string? Stroke(string linkColor) =>
			Layout($"---\nconfig:\n  sankey:\n    linkColor: '{linkColor}'\n---\nsankey\n  a,b,10\n").Links[0].Stroke;

		Verify(() => Stroke("source") == "#4e79a7");
		Verify(() => Stroke("target") == "#f28e2c");
		Verify(() => Stroke("#636465") == "#636465");
		Verify(() => Stroke("url(https://example.com/x)") is null);
	}

	[Test]
	public void TheLinkPathIsSankeyLinkHorizontalsInFull()
	{
		var layout = Layout("sankey\n  a,b,1\n  a,c,2\n");
		Verify(() => layout.Links[0].Path == "M10,83.29698886339816C300,83.29698886339816,300,62.16666666666667,590,62.16666666666667", $"{layout.Links[0].Path}");
		Verify(() => Math.Abs(layout.Links[0].StrokeWidth - 124.333) < 0.001);
	}

	[Test]
	public void UseMaxWidthFalseGivesTheHeight()
	{
		Verify(() => Layout("sankey\n  a,b,1\n").Height is null);
		Verify(() => Layout("---\nconfig:\n  sankey:\n    useMaxWidth: false\n---\nsankey\n  a,b,1\n").Height == 400);
	}

	[Test]
	public void ACircularLinkIsRefused()
	{
		var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg("sankey\n  a,b,1\n  b,a,1\n"));
		Verify(() => thrown.Diagnostics[0].Message == "circular link");
	}

	[Test]
	public void TheSvgHasMermaidJsClassesAndStyles()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n"));
		Verify(() => svg.Contains("<g class=\"nodes\"><g class=\"node\" id=\"mermaid-node-1\" transform=\"translate(0,0)\" x=\"0\" y=\"0\"><rect height=\"400\" width=\"10\" fill=\"#4e79a7\"/></g>", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<g class=\"node-labels\" font-size=\"14\"><text class=\"sankey-label-bg\" x=\"16\" y=\"200\" dy=\"0em\" text-anchor=\"start\">a 10</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text class=\"sankey-label-fg\" x=\"606\" y=\"200\" dy=\"0em\" text-anchor=\"start\">b 10</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<g class=\"links\" fill=\"none\" stroke-opacity=\"0.5\"><g class=\"link\"><linearGradient id=\"mermaid-linearGradient-3\" gradientUnits=\"userSpaceOnUse\" x1=\"10\" x2=\"590\"><stop offset=\"0%\" stop-color=\"#4e79a7\"/><stop offset=\"100%\" stop-color=\"#f28e2c\"/></linearGradient><path d=\"M10,200C300,200,300,200,590,200\" stroke=\"url(#mermaid-linearGradient-3)\" stroke-width=\"400\"/></g></g>", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .sankey-label-bg{stroke:#ECECFF;stroke-width:4px;stroke-linejoin:round;paint-order:stroke;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .node rect{shape-rendering:crispEdges;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .link{fill:none;stroke-opacity:0.5;mix-blend-mode:multiply;}", StringComparison.Ordinal));
	}

	[Test]
	public void TheAttributeOutputWritesTheCascade()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n", new RenderOptions { Output = SvgOutput.Attributes }));
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text class=\"sankey-label-bg\" x=\"16\" text-anchor=\"start\" stroke=\"#ececff\" stroke-width=\"4\" stroke-linejoin=\"round\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<g class=\"link\" fill=\"none\" stroke-opacity=\"0.5\"><linearGradient", StringComparison.Ordinal));
	}

	[Test]
	public void AnUnsafeColourFallsBackToTheScheme()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  sankey:\n    nodeColors:\n      a: 'url(https://example.com/x)'\n---\nsankey\n  a,b,1\n"));
		Verify(() => !svg.Contains("example.com", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect height=\"400\" width=\"10\" fill=\"#4e79a7\"/>", StringComparison.Ordinal), $"{svg}");
	}

	private static SankeyBox Box(SankeyNodeDrawing node) => new(node.X0, node.Y0, node.X1 - node.X0, node.Y1 - node.Y0);

	private static void Near(SankeyBox box, double x, double y, double width, double height)
	{
		const double Tolerance = 0.001;
		Verify(() => Math.Abs(box.X - x) <= Tolerance && Math.Abs(box.Y - y) <= Tolerance, $"at {box.X}, {box.Y}");
		Verify(() => Math.Abs(box.Width - width) <= Tolerance && Math.Abs(box.Height - height) <= Tolerance, $"{box.Width} by {box.Height}");
	}

	private static SankeyLayout Layout(string source)
	{
		var document = (SankeyDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new SankeyModule().Layout(document, context);
	}
}
