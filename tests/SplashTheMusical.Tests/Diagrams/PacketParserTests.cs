using AwesomeAssertions;
using SplashTheMusical.Diagrams.Packet;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("packet", ...)</c>, the parser of mermaid 12.3.0, and the
/// checks of <c>populate</c> in mermaid 12.3.0's <c>packet/parser.ts</c>.
/// </summary>
public class PacketParserTests
{
	[Test]
	[Arguments("packet")]
	[Arguments("packet-beta")]
	[Arguments("packet\n0: \"a\"\n")]
	[Arguments("packet 0: \"a\"")]
	[Arguments("packet\n+ 8 : \"a\"\n")]
	[Arguments("packet\n0 - 3 : 'a'\n")]
	[Arguments("packet-beta title x\n0: \"a\"\n")]
	[Arguments("packet\n  title  x   y %% c\n0: \"a\"\n")]
	[Arguments("\n\npacket\n0: \"a\"")]
	[Arguments("packet %% c\n0: \"a\"\n")]
	[Arguments("packet\r\n  0-7: \"a\"\r\n  +8: \"b\"\r\n  16: \"c\"\r\n")]
	[Arguments("packet\n%%{init: {\"theme\": \"dark\"}}%%\n0: \"a\"\n")]
	[Arguments("packet\n0-0: \"a\"\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Verify(Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("packet\n0-1:\"a\" 2: \"b\"\n")]
	[Arguments("packet\n01: \"a\"\n")]
	[Arguments("packet\n1.5: \"a\"\n")]
	[Arguments("packet\n10.: \"a\"\n")]
	[Arguments("packet\n-1: \"a\"\n")]
	[Arguments("packet\n0: a\n")]
	[Arguments("packet-betax\n")]
	[Arguments("packetx\n")]
	[Arguments("packet\n+8-9: \"a\"\n")]
	[Arguments("packet\n0:\n")]
	[Arguments("packet\n0 \"a\"\n")]
	[Arguments("packet\n0: \"a\"\ntitlex\n")]
	[Arguments("packet\n0:\"a\"\npacket\n")]
	[Arguments("packet\n0: \"a\\\nb\"\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("packet\n    0-16: \"test\"\n    18-20: \"error\"\n", "Packet block 18 - 20 is not contiguous. It should start from 17.")]
	[Arguments("packet\n    +16: \"test\"\n    18: \"error\"\n", "Packet block 18 - 18 is not contiguous. It should start from 16.")]
	[Arguments("packet\n    0-16: \"test\"\n    25-20: \"error\"\n", "Packet block 25 - 20 is invalid. End must be greater than start.")]
	[Arguments("packet\n    +0: \"test\"\n", "Packet block 0 is invalid. Cannot have a zero bit field.")]
	[Arguments("packet\n    1: \"test\"\n", "Packet block 1 - 1 is not contiguous. It should start from 0.")]
	[Arguments("packet\n99999999999999999999999: \"a\"\n", "Packet block 1e+23 - 1e+23 is not contiguous. It should start from 0.")]
	public void RefusesTheBlocksPopulateRefusesWithItsMessage(string source, string message)
	{
		Verify(!Mermaid.Default.TryParse(source, out _, out var diagnostics));
		Verify(() => diagnostics.Single().Message == message);
	}

	[Test]
	public void ReadsTheTitleAndTheThreeFormsOfABlock()
	{
		var document = Parse("packet-beta title  x   y  %% c\n0-15: \"a\"\n  16 : 'b\\nc\\q\\\"d'\n+8: \"e\"\n");

		Verify(() => document.DiagramTitle == "x y");
		document.Blocks.Select(b => (b.Start, b.End, b.Bits, b.Label)).Should().Equal(
			(0, 15, null, "a"),
			(16, null, null, "b\ncq\"d"),
			(null, null, 8, "e"));
	}

	[Test]
	public void KeepsTheLastTitleAndAnEmptyOne()
	{
		Verify(() => Parse("packet title a\n title b\n").DiagramTitle == "b");
		Verify(() => Parse("packet title a\ntitle\n").DiagramTitle == "");
		Verify(() => Parse("packet\n").DiagramTitle == null);
	}

	[Test]
	public void ReadsTheAccessibilityStatements()
	{
		var document = Parse("packet\n  accTitle: a  title\n  accDescr {\n    one\n\n    two   lines\n  }\n0: \"a\"\n");

		Verify(() => document.AccessibilityTitle == "a title");
		Verify(() => document.AccessibilityDescription == "one\ntwo lines");
	}

	[Test]
	public void KeepsALiteralLineBreakInALabelAndReadsTheSourcesEntityCodes()
	{
		var document = Parse("packet\n0: \"a\r\nb #35; &amp;\"\n");

		Verify(() => document.Blocks[0].Label == "a\nb #35; &amp;");
	}

	[Test]
	public void ReadsALongNumberAsTheNearestDouble()
	{
		var document = Parse("packet\n0-99999999999999999999999: \"a\"\n");

		Verify(() => document.Blocks[0].End == 1e23);
	}

	[Test]
	public void CutsTheBlocksIntoRowsAsPopulateDoes()
	{
		var document = Parse("packet\n0-9: \"a\"\n+30: \"b\"\n40-79: \"c\"\n");

		var words = PacketData.Words(document, 16);

		words.Select(w => string.Join(' ', w.Select(p => $"{p.Start}-{p.End}:{p.Label}"))).Should().Equal(
			"0-9:a 10-15:b",
			"16-31:b",
			"32-39:b 40-47:c",
			"48-63:c",
			"64-79:c");
	}

	[Test]
	public void StopsAddingWordsAtTheMaximumPacketSize()
	{
		var document = Parse("packet\n0-1000000: \"a\"\n+4: \"b\"\n");

		var words = PacketData.Words(document, 32);

		Verify(() => words.Count == PacketData.MaxPacketSize);
		Verify(() => words[^1].Single().End == (PacketData.MaxPacketSize * 32) - 1);
	}

	private static PacketDocument Parse(string source)
	{
		Verify(Mermaid.Default.TryParse(source, out var document, out var diagnostics), $"{string.Join('\n', diagnostics.Select(d => d.Message))}");
		return (PacketDocument)document!;
	}
}
