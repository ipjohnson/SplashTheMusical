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
	[VerifyTest]
	public void LabelsSitBesideTheirNodesByTheHalfOfTheChart()
	{
		// corpus/sankey/docs-sankey-003: the oracle's node boxes, and a viewBox that the label of Losses opens upward.
		var layout = Layout("sankey\n\nBio-conversion,Losses,26.862\nBio-conversion,Solid,280.322\nBio-conversion,Gas,81.144\n");
		layout.Nodes.Select(n => n.Id).Should().Equal(["Bio-conversion", "Losses", "Solid", "Gas"]);
		Near(Box(layout.Nodes[0]), 0, 35.261, 10, 346);
		Near(Box(layout.Nodes[1]), 590, 0, 10, 23.934);
		layout.Labels.Select(l => l.Text).Should().Equal(["Bio-conversion 388.33", "Losses 26.86", "Solid 280.32", "Gas 81.14"]);
		layout.Labels[0].AnchorEnd.Should().BeFalse();
		layout.Labels[0].X.Should().Be(16);
		layout.Labels[1].AnchorEnd.Should().BeTrue();
		layout.Labels[1].X.Should().Be(584);
		layout.LabelDy.Should().Be("0em");
		var viewBox = layout.ViewBox!.Value;
		viewBox.X.Should().Be(0);
		viewBox.Width.Should().Be(600);
		Math.Abs(viewBox.Y - -1.033).Should().BeLessThan(0.001, $"{viewBox}");
		Math.Abs(viewBox.Height - 401.033).Should().BeLessThan(0.001, $"{viewBox}");
		Near(layout.Links[1].Box, 10, 175.817, 580, 8.261);
	}

	[VerifyTest]
	public void OutlinedLabelsSitBeforeTheLayerOfTheLargestNode()
	{
		// corpus/sankey/e2e-sankey-nightly-check-outlined-labels: every node has the value 10, so the first, a, is the
		// largest, and every label is after its node.
		var layout = Layout("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n  b,c,10\n");
		layout.Outlined.Should().BeTrue();
		layout.Labels.Select(l => l.AnchorEnd).Should().Equal([false, false, false]);
		Math.Abs(layout.ViewBox!.Value.Width - 632.469).Should().BeLessThan(0.001, $"{layout.ViewBox}");

		// b and c both have 30, and b comes first, so a's label is before it.
		var centred = Layout("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n  b,c,30\n");
		centred.Labels.Select(l => l.AnchorEnd).Should().Equal([true, false, false]);
	}

	[VerifyTest]
	public void WithoutValuesALabelIsTheIdMovedDown()
	{
		var layout = Layout("---\nconfig:\n  sankey:\n    showValues: false\n---\nsankey\n  a,b,10\n");
		layout.Labels.Select(l => l.Text).Should().Equal(["a", "b"]);
		layout.LabelDy.Should().Be("0.35em");
	}

	[VerifyTest]
	public void ValuesAreRoundedToHundredthsBetweenThePrefixAndSuffix()
	{
		var layout = Layout("---\nconfig:\n  sankey:\n    prefix: $\n    suffix: B\n---\nsankey\n  a,b,1.239\n");
		layout.Labels.Select(l => l.Text).Should().Equal(["a $1.24B", "b $1.24B"]);
	}

	[VerifyTest]
	public void NodesWithoutAConfiguredColourTakeTheNextColourOfTheScheme()
	{
		// corpus/sankey/e2e-sankey-nightly-check-fallback-colors-for-unspecified-nodes: a is red, and b and c take
		// schemeTableau10's first two colours, because a never reaches the scale.
		var layout = Layout("---\nconfig:\n  sankey:\n    nodeColors:\n      a: '#ff0000'\n---\nsankey\n  a,b,10\n  b,c,20\n");
		layout.Nodes.Select(n => n.Fill).Should().Equal(["#ff0000", "#4e79a7", "#f28e2c"]);
		layout.Links[0].StartColor.Should().Be("#ff0000");
		layout.Links[0].EndColor.Should().Be("#4e79a7");
		layout.Links[0].Stroke.Should().Be("url(#mermaid-linearGradient-4)");
		layout.Nodes.Select(n => n.ElementId).Should().Equal(["mermaid-node-1", "mermaid-node-2", "mermaid-node-3"]);
	}

	[VerifyTest]
	public void LinkColourIsTheSourcesTheTargetsOrAColour()
	{
		static string? Stroke(string linkColor) =>
			Layout($"---\nconfig:\n  sankey:\n    linkColor: '{linkColor}'\n---\nsankey\n  a,b,10\n").Links[0].Stroke;

		Stroke("source").Should().Be("#4e79a7");
		Stroke("target").Should().Be("#f28e2c");
		Stroke("#636465").Should().Be("#636465");
		Stroke("url(https://example.com/x)").Should().BeNull();
	}

	[VerifyTest]
	public void TheLinkPathIsSankeyLinkHorizontalsInFull()
	{
		var layout = Layout("sankey\n  a,b,1\n  a,c,2\n");
		layout.Links[0].Path.Should().Be("M10,83.29698886339816C300,83.29698886339816,300,62.16666666666667,590,62.16666666666667", $"{layout.Links[0].Path}");
		Math.Abs(layout.Links[0].StrokeWidth - 124.333).Should().BeLessThan(0.001);
	}

	[VerifyTest]
	public void UseMaxWidthFalseGivesTheHeight()
	{
		Layout("sankey\n  a,b,1\n").Height.Should().NotHaveValue();
		Layout("---\nconfig:\n  sankey:\n    useMaxWidth: false\n---\nsankey\n  a,b,1\n").Height.Should().Be(400);
	}

	[VerifyTest]
	public void ACircularLinkIsRefused()
	{
		var thrown = Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg("sankey\n  a,b,1\n  b,a,1\n"));
		thrown.Diagnostics[0].Message.Should().Be("circular link");
	}

	[VerifyTest]
	public void TheSvgHasMermaidJsClassesAndStyles()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n"));
		svg.Should().Contain("<g class=\"nodes\"><g class=\"node\" id=\"mermaid-node-1\" transform=\"translate(0,0)\" x=\"0\" y=\"0\"><rect height=\"400\" width=\"10\" fill=\"#4e79a7\"/></g>", $"{svg}");
		svg.Should().Contain("<g class=\"node-labels\" font-size=\"14\"><text class=\"sankey-label-bg\" x=\"16\" y=\"200\" dy=\"0em\" text-anchor=\"start\">a 10</text>");
		svg.Should().Contain("<text class=\"sankey-label-fg\" x=\"606\" y=\"200\" dy=\"0em\" text-anchor=\"start\">b 10</text>");
		svg.Should().Contain("<g class=\"links\" fill=\"none\" stroke-opacity=\"0.5\"><g class=\"link\"><linearGradient id=\"mermaid-linearGradient-3\" gradientUnits=\"userSpaceOnUse\" x1=\"10\" x2=\"590\"><stop offset=\"0%\" stop-color=\"#4e79a7\"/><stop offset=\"100%\" stop-color=\"#f28e2c\"/></linearGradient><path d=\"M10,200C300,200,300,200,590,200\" stroke=\"url(#mermaid-linearGradient-3)\" stroke-width=\"400\"/></g></g>");
		svg.Should().Contain("#mermaid .sankey-label-bg{stroke:#ECECFF;stroke-width:4px;stroke-linejoin:round;paint-order:stroke;}");
		svg.Should().Contain("#mermaid .node rect{shape-rendering:crispEdges;}");
		svg.Should().Contain("#mermaid .link{fill:none;stroke-opacity:0.5;mix-blend-mode:multiply;}");
	}

	[VerifyTest]
	public void TheAttributeOutputWritesTheCascade()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  sankey:\n    labelStyle: outlined\n---\nsankey\n  a,b,10\n", new RenderOptions { Output = SvgOutput.Attributes }));
		svg.Should().NotContain("<style");
		svg.Should().Contain("<text class=\"sankey-label-bg\" x=\"16\" text-anchor=\"start\" stroke=\"#ececff\" stroke-width=\"4\" stroke-linejoin=\"round\"", $"{svg}");
		svg.Should().Contain("<g class=\"link\" fill=\"none\" stroke=\"none\" stroke-opacity=\"0.5\"><linearGradient");
	}

	[VerifyTest]
	public void AnUnsafeColourFallsBackToTheScheme()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  sankey:\n    nodeColors:\n      a: 'url(https://example.com/x)'\n---\nsankey\n  a,b,1\n"));
		svg.Should().NotContain("example.com");
		svg.Should().Contain("<rect height=\"400\" width=\"10\" fill=\"#4e79a7\"/>", $"{svg}");
	}

	private static SankeyBox Box(SankeyNodeDrawing node) => new(node.X0, node.Y0, node.X1 - node.X0, node.Y1 - node.Y0);

	private static void Near(SankeyBox box, double x, double y, double width, double height)
	{
		const double Tolerance = 0.001;
		Math.Abs(box.X - x).Should().BeLessThanOrEqualTo(Tolerance, $"at {box.X}, {box.Y}");
		Math.Abs(box.Y - y).Should().BeLessThanOrEqualTo(Tolerance, $"at {box.X}, {box.Y}");
		Math.Abs(box.Width - width).Should().BeLessThanOrEqualTo(Tolerance, $"{box.Width} by {box.Height}");
		Math.Abs(box.Height - height).Should().BeLessThanOrEqualTo(Tolerance, $"{box.Width} by {box.Height}");
	}

	private static SankeyLayout Layout(string source)
	{
		var document = (SankeyDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new SankeyModule().Layout(document, context);
	}
}
