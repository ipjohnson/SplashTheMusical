using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The packet layout and renderer: the rows of blocks, the bit numbers in each <c>bitOrder</c>, the title, the viewBox,
/// the styles and both SVG outputs. The expected values are mermaid.js 12.3.0's SVG of the corpus cases named.
/// </summary>
public class PacketRenderTests
{
	[VerifyTest]
	public void BlocksFillRowsOfBitsAndTheTitleGoesBelow()
	{
		// corpus/packet/docs-packet-002.
		var layout = Layout("packet\ntitle UDP Packet\n+16: \"Source Port\"\n+16: \"Destination Port\"\n32-47: \"Length\"\n48-63: \"Checksum\"\n64-95: \"Data (variable length)\"\n");
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 1026, 188));
		layout.Width.Should().Be(1026);
		layout.Height.Should().NotHaveValue();
		layout.Words.Should().HaveCount(3);
		var blocks = layout.Words.SelectMany(w => w).Select(b => $"{b.Start}-{b.End} {b.X},{b.Y} {b.Width}x{b.Height}").ToList();
		string.Join('\n', blocks).Should().Be("0-15 1,15 507x32\n16-31 513,15 507x32\n32-47 1,62 507x32\n48-63 513,62 507x32\n64-95 1,109 1019x32");
		Values(layout.Title).Should().Be(("UDP Packet", 513, 164.5, "middle", true));
		var first = layout.Words[0][0];
		Values(first.Label).Should().Be(("Source Port", 254.5, 31, "middle", true));
		Values(NotNull(first.LeadingBit)).Should().Be(("0", 1, 13, "start", false));
		Values(NotNull(first.TrailingBit)).Should().Be(("15", 508, 13, "end", false));
	}

	[VerifyTest]
	public void ABlockAcrossARowEndIsCutIntoPieces()
	{
		// corpus/packet/parser-packet-006.
		var layout = Layout("packet\n    0-10: \"test\"\n    11-90: \"multiple\"\n");
		var pieces = layout.Words.Select(w => string.Join(' ', w.Select(b => $"{b.Start}-{b.End}"))).ToList();
		string.Join('|', pieces).Should().Be("0-10 11-31|32-63|64-90");
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 1026, 156));
	}

	[VerifyTest]
	public void DescendingBitsMirrorEachRow()
	{
		// corpus/packet/docs-packet-003.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  packet:\n    showBits: true\n    bitOrder: descending\n    bitsPerRow: 16\n---\npacket\n0-7: \"DATA\"\n8-11: \"TYPE\"\n12: \"EN\"\n13-15: \"RESERVED\"\n"));
		svg.Should().Contain("viewBox=\"0 0 514 62\"", $"{svg}");
		svg.Should().Contain("<rect x=\"257\" y=\"15\" width=\"251\" height=\"32\" class=\"packetBlock\"/><text x=\"382.5\" y=\"31\" class=\"packetLabel\" dominant-baseline=\"middle\" text-anchor=\"middle\">DATA</text><text x=\"257\" y=\"13\" class=\"packetByte start\" dominant-baseline=\"auto\" text-anchor=\"start\">7</text><text x=\"508\" y=\"13\" class=\"packetByte end\" dominant-baseline=\"auto\" text-anchor=\"end\">0</text>");
		svg.Should().Contain("<rect x=\"97\" y=\"15\" width=\"27\" height=\"32\" class=\"packetBlock\"/><text x=\"110.5\" y=\"31\" class=\"packetLabel\" dominant-baseline=\"middle\" text-anchor=\"middle\">EN</text><text x=\"110.5\" y=\"13\" class=\"packetByte start\" dominant-baseline=\"auto\" text-anchor=\"middle\">12</text><rect");
		svg.Should().Contain("<text x=\"257\" y=\"38.5\" dominant-baseline=\"middle\" text-anchor=\"middle\" class=\"packetTitle\"></text></svg>");
	}

	[VerifyTest]
	public void WithoutShowBitsTheRowsMoveUpAndHaveNoBitNumbers()
	{
		var layout = Layout("---\nconfig:\n  packet:\n    showBits: false\n---\npacket\n0-15: \"a\"\n16-31: \"b\"\n");
		layout.Words[0].All(b => b.Y == 5 && b.LeadingBit is null && b.TrailingBit is null).Should().BeTrue();
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 1026, 42));
	}

	[VerifyTest]
	public void TheFrontMatterTitleDrawsWhenNoTitleStatementDoes()
	{
		// corpus/packet/docs-packet-001 draws its front matter's title.
		var layout = Layout("---\ntitle: \"TCP Packet\"\n---\npacket\n0-31: \"a\"\n");
		layout.Title.Text.Should().Be("TCP Packet");
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 1026, 94));

		var statement = Layout("---\ntitle: Front\n---\npacket\ntitle Statement\n0-31: \"a\"\n");
		statement.Title.Text.Should().Be("Statement");
	}

	[VerifyTest]
	public void AnEmptyDiagramDrawsOnlyItsTitleText()
	{
		// corpus/packet/parser-packet-001.
		var layout = Layout("packet-beta\n");
		layout.Words.Should().BeEmpty();
		layout.ViewBox.Should().Be(new SvgViewBox(0, 0, 1026, 15));
		layout.Title.Text.Length.Should().Be(0);
	}

	[VerifyTest]
	public void EntityCodesInLabelsAndTitleShowAsTheirCharacters()
	{
		var layout = Layout("packet\ntitle A #35; B\n0-7: \"x #amp; y\"\n");
		layout.Title.Text.Should().Be("A # B");
		layout.Words[0][0].Label.Text.Should().Be("x & y");
	}

	[VerifyTest]
	public void UseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  packet:\n    useMaxWidth: false\n---\npacket\n0-31: \"a\"\n");
		layout.Height.Should().Be(62);
	}

	[VerifyTest]
	public void TheStylesheetHasThePacketRules()
	{
		// corpus/packet/docs-packet-004 sets themeVariables.packet in its front matter, which mermaid.js resolves to {}.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  themeVariables:\n    packet:\n      startByteColor: red\n---\npacket\n0-15: \"a\"\n"));
		svg.Should().Contain("#mermaid .packetByte{font-size:10px;}", $"{svg}");
		svg.Should().Contain("#mermaid .packetByte.start{fill:black;}");
		svg.Should().Contain("#mermaid .packetLabel{fill:black;font-size:12px;}");
		svg.Should().Contain("#mermaid .packetTitle{fill:black;font-size:14px;}");
		svg.Should().Contain("#mermaid .packetBlock{stroke:black;stroke-width:1;fill:#efefef;}");
	}

	[VerifyTest]
	public void AThemesPacketOptionsGoOverTheDefaultsAndAValueOutsideTheGrammarIsLeftOut()
	{
		var packet = new OrderedDictionary<string, MermaidValue>
		{
			["startByteColor"] = MermaidValue.FromString("red"),
			["endByteColor"] = MermaidValue.FromString("url(https://example.com/x)"),
			["blockStrokeWidth"] = MermaidValue.FromNumber(2),
			["labelFontSize"] = MermaidValue.FromString("13.5px"),
		};
		var variables = new OrderedDictionary<string, MermaidValue> { ["packet"] = MermaidValue.FromEntries(packet) };
		var config = new MermaidConfig { ThemeVariables = MermaidValue.FromEntries(variables) };
		var rules = PacketStyles.Rules(config).Cast<CssStyleRule>().ToList();
		string Declarations(int i) => string.Join(';', rules[i].Declarations.Select(d => d.Property + ":" + d.Value));
		Declarations(1).Should().Be("fill:red");
		Declarations(2).Should().Be("");
		Declarations(3).Should().Be("fill:black;font-size:13.5px");
		Declarations(5).Should().Be("stroke:black;stroke-width:2;fill:#efefef");
		PacketStyles.FontSize(config, "labelFontSize", 12).Should().Be(13.5);
		PacketStyles.FontSize(config, "byteFontSize", 99).Should().Be(10);
	}

	[VerifyTest]
	public void TheDarkThemeColoursTheBlocks()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\npacket\n0-15: \"a\"\n");
		svg.Should().Contain("#mermaid .packetBlock{stroke:#e0dfdf;stroke-width:1;fill:#333;}", $"{svg}");
	}

	[VerifyTest]
	[Row("calm")]
	[Row("paper-dark")]
	[Row("scheme-zinc-light")]
	[Row("scheme-one-dark")]
	public void StmsLooksColourTheBlocks(string look)
	{
		var svg = Mermaid.Default.RenderSvg("packet\ntitle T\n0-15: \"a\"\n", new RenderOptions { Look = look });
		var start = svg.IndexOf("#mermaid .packetBlock{", StringComparison.Ordinal);
		start.Should().BeGreaterThanOrEqualTo(0, $"{svg}");
		var rule = svg[start..svg.IndexOf('}', start)];
		rule.Should().NotContain("#efefef", rule);
		rule.Should().NotContain("black", rule);
	}

	[VerifyTest]
	public void TheAttributeOutputWritesTheCascadeOnEachElement()
	{
		var svg = Mermaid.Default.RenderSvg("packet\ntitle T\n0-15: \"a\"\n", new RenderOptions { Output = SvgOutput.Attributes });
		svg.Should().NotContain("<style", $"{svg}");
		svg.Should().NotContain("dominant-baseline");
		svg.Should().Contain("<rect x=\"1\" y=\"15\" width=\"507\" height=\"32\" class=\"packetBlock\" fill=\"#efefef\" stroke=\"#000000\" stroke-width=\"1\"/>");
		svg.Should().Contain("class=\"packetByte start\" text-anchor=\"start\" fill=\"#000000\" font-size=\"10\" y=\"13\"");
	}

	[VerifyTest]
	public void ALookCornerRadiusRoundsTheBlocks()
	{
		var document = (PacketDocument)Mermaid.Default.Parse("packet\n0-15: \"a\"\n");
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited) { Look = new LookOptions { CornerRadius = 4 } };
		var layout = new PacketModule().Layout(document, context);
		var svg = SvgDocuments.Write(writer =>
		{
			writer.StartElement("svg");
			new PacketModule().Render(document, layout, writer, context);
			writer.EndElement();
		});
		svg.Should().Contain("<rect x=\"1\" y=\"15\" width=\"507\" height=\"32\" rx=\"4\" ry=\"4\" class=\"packetBlock\"/>", $"{svg}");
	}

	private static (string Text, double X, double Y, string Anchor, bool Middle) Values(PacketText text) =>
		(text.Text, text.X, text.Y, text.Anchor, text.Middle);

	private static PacketLayout Layout(string source)
	{
		var document = (PacketDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new PacketModule().Layout(document, context);
	}
}
