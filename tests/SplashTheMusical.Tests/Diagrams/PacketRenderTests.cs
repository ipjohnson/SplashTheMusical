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
	[Test]
	public void BlocksFillRowsOfBitsAndTheTitleGoesBelow()
	{
		// corpus/packet/docs-packet-002.
		var layout = Layout("packet\ntitle UDP Packet\n+16: \"Source Port\"\n+16: \"Destination Port\"\n32-47: \"Length\"\n48-63: \"Checksum\"\n64-95: \"Data (variable length)\"\n");
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 1026, 188));
		Verify(() => layout.Width == 1026 && layout.Height is null);
		Verify(() => layout.Words.Count == 3);
		var blocks = layout.Words.SelectMany(w => w).Select(b => $"{b.Start}-{b.End} {b.X},{b.Y} {b.Width}x{b.Height}").ToList();
		Verify(() => string.Join('\n', blocks) == "0-15 1,15 507x32\n16-31 513,15 507x32\n32-47 1,62 507x32\n48-63 513,62 507x32\n64-95 1,109 1019x32");
		Verify(() => layout.Title == new PacketText("UDP Packet", 513, 164.5, "middle", true));
		var first = layout.Words[0][0];
		Verify(() => first.Label == new PacketText("Source Port", 254.5, 31, "middle", true));
		Verify(() => first.LeadingBit == new PacketText("0", 1, 13, "start", false));
		Verify(() => first.TrailingBit == new PacketText("15", 508, 13, "end", false));
	}

	[Test]
	public void ABlockAcrossARowEndIsCutIntoPieces()
	{
		// corpus/packet/parser-packet-006.
		var layout = Layout("packet\n    0-10: \"test\"\n    11-90: \"multiple\"\n");
		var pieces = layout.Words.Select(w => string.Join(' ', w.Select(b => $"{b.Start}-{b.End}"))).ToList();
		Verify(() => string.Join('|', pieces) == "0-10 11-31|32-63|64-90");
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 1026, 156));
	}

	[Test]
	public void DescendingBitsMirrorEachRow()
	{
		// corpus/packet/docs-packet-003.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  packet:\n    showBits: true\n    bitOrder: descending\n    bitsPerRow: 16\n---\npacket\n0-7: \"DATA\"\n8-11: \"TYPE\"\n12: \"EN\"\n13-15: \"RESERVED\"\n"));
		Verify(() => svg.Contains("viewBox=\"0 0 514 62\"", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("<rect x=\"257\" y=\"15\" width=\"251\" height=\"32\" class=\"packetBlock\"/><text x=\"382.5\" y=\"31\" class=\"packetLabel\" dominant-baseline=\"middle\" text-anchor=\"middle\">DATA</text><text x=\"257\" y=\"13\" class=\"packetByte start\" dominant-baseline=\"auto\" text-anchor=\"start\">7</text><text x=\"508\" y=\"13\" class=\"packetByte end\" dominant-baseline=\"auto\" text-anchor=\"end\">0</text>", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect x=\"97\" y=\"15\" width=\"27\" height=\"32\" class=\"packetBlock\"/><text x=\"110.5\" y=\"31\" class=\"packetLabel\" dominant-baseline=\"middle\" text-anchor=\"middle\">EN</text><text x=\"110.5\" y=\"13\" class=\"packetByte start\" dominant-baseline=\"auto\" text-anchor=\"middle\">12</text><rect", StringComparison.Ordinal));
		Verify(() => svg.Contains("<text x=\"257\" y=\"38.5\" dominant-baseline=\"middle\" text-anchor=\"middle\" class=\"packetTitle\"></text></svg>", StringComparison.Ordinal));
	}

	[Test]
	public void WithoutShowBitsTheRowsMoveUpAndHaveNoBitNumbers()
	{
		var layout = Layout("---\nconfig:\n  packet:\n    showBits: false\n---\npacket\n0-15: \"a\"\n16-31: \"b\"\n");
		Verify(() => layout.Words[0].All(b => b.Y == 5 && b.LeadingBit is null && b.TrailingBit is null));
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 1026, 42));
	}

	[Test]
	public void TheFrontMatterTitleDrawsWhenNoTitleStatementDoes()
	{
		// corpus/packet/docs-packet-001 draws its front matter's title.
		var layout = Layout("---\ntitle: \"TCP Packet\"\n---\npacket\n0-31: \"a\"\n");
		Verify(() => layout.Title.Text == "TCP Packet");
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 1026, 94));

		var statement = Layout("---\ntitle: Front\n---\npacket\ntitle Statement\n0-31: \"a\"\n");
		Verify(() => statement.Title.Text == "Statement");
	}

	[Test]
	public void AnEmptyDiagramDrawsOnlyItsTitleText()
	{
		// corpus/packet/parser-packet-001.
		var layout = Layout("packet-beta\n");
		Verify(() => layout.Words.Count == 0);
		Verify(() => layout.ViewBox == new SvgViewBox(0, 0, 1026, 15));
		Verify(() => layout.Title.Text.Length == 0);
	}

	[Test]
	public void EntityCodesInLabelsAndTitleShowAsTheirCharacters()
	{
		var layout = Layout("packet\ntitle A #35; B\n0-7: \"x #amp; y\"\n");
		Verify(() => layout.Title.Text == "A # B");
		Verify(() => layout.Words[0][0].Label.Text == "x & y");
	}

	[Test]
	public void UseMaxWidthOffGivesTheHeight()
	{
		var layout = Layout("---\nconfig:\n  packet:\n    useMaxWidth: false\n---\npacket\n0-31: \"a\"\n");
		Verify(() => layout.Height == 62);
	}

	[Test]
	public void TheStylesheetHasThePacketRules()
	{
		// corpus/packet/docs-packet-004 sets themeVariables.packet in its front matter, which mermaid.js resolves to {}.
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("---\nconfig:\n  themeVariables:\n    packet:\n      startByteColor: red\n---\npacket\n0-15: \"a\"\n"));
		Verify(() => svg.Contains("#mermaid .packetByte{font-size:10px;}", StringComparison.Ordinal), $"{svg}");
		Verify(() => svg.Contains("#mermaid .packetByte.start{fill:black;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .packetLabel{fill:black;font-size:12px;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .packetTitle{fill:black;font-size:14px;}", StringComparison.Ordinal));
		Verify(() => svg.Contains("#mermaid .packetBlock{stroke:black;stroke-width:1;fill:#efefef;}", StringComparison.Ordinal));
	}

	[Test]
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
		Verify(() => Declarations(1) == "fill:red");
		Verify(() => Declarations(2) == "");
		Verify(() => Declarations(3) == "fill:black;font-size:13.5px");
		Verify(() => Declarations(5) == "stroke:black;stroke-width:2;fill:#efefef");
		Verify(() => PacketStyles.FontSize(config, "labelFontSize", 12) == 13.5);
		Verify(() => PacketStyles.FontSize(config, "byteFontSize", 99) == 10);
	}

	[Test]
	public void TheDarkThemeColoursTheBlocks()
	{
		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  theme: dark\n---\npacket\n0-15: \"a\"\n");
		Verify(() => svg.Contains("#mermaid .packetBlock{stroke:#e0dfdf;stroke-width:1;fill:#333;}", StringComparison.Ordinal), $"{svg}");
	}

	[Test]
	[Arguments("calm")]
	[Arguments("paper-dark")]
	[Arguments("scheme-zinc-light")]
	[Arguments("scheme-one-dark")]
	public void StmsLooksColourTheBlocks(string look)
	{
		var svg = Mermaid.Default.RenderSvg("packet\ntitle T\n0-15: \"a\"\n", new RenderOptions { Look = look });
		var start = svg.IndexOf("#mermaid .packetBlock{", StringComparison.Ordinal);
		Verify(() => start >= 0, $"{svg}");
		var rule = svg[start..svg.IndexOf('}', start)];
		Verify(() => !rule.Contains("#efefef", StringComparison.Ordinal) && !rule.Contains("black", StringComparison.Ordinal), rule);
	}

	[Test]
	public void TheAttributeOutputWritesTheCascadeOnEachElement()
	{
		var svg = Mermaid.Default.RenderSvg("packet\ntitle T\n0-15: \"a\"\n", new RenderOptions { Output = SvgOutput.Attributes });
		Verify(() => !svg.Contains("<style", StringComparison.Ordinal), $"{svg}");
		Verify(() => !svg.Contains("dominant-baseline", StringComparison.Ordinal));
		Verify(() => svg.Contains("<rect x=\"1\" y=\"15\" width=\"507\" height=\"32\" class=\"packetBlock\" fill=\"#efefef\" stroke=\"#000000\" stroke-width=\"1\"/>", StringComparison.Ordinal));
		Verify(() => svg.Contains("class=\"packetByte start\" text-anchor=\"start\" fill=\"#000000\" font-size=\"10\" y=\"13\"", StringComparison.Ordinal));
	}

	[Test]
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
		Verify(() => svg.Contains("<rect x=\"1\" y=\"15\" width=\"507\" height=\"32\" rx=\"4\" ry=\"4\" class=\"packetBlock\"/>", StringComparison.Ordinal), $"{svg}");
	}

	private static PacketLayout Layout(string source)
	{
		var document = (PacketDocument)Mermaid.Default.Parse(source);
		var config = MermaidConfig.Resolve(null, document, document.DiagramType);
		var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
		return new PacketModule().Layout(document, context);
	}
}
