using AwesomeAssertions;
using SplashTheMusical.Diagrams.Packet;

namespace SplashTheMusical.Tests.Diagrams;

public class PacketWriterTests
{
	[Test]
	public void WritesOneStatementPerLine()
	{
		var document = new PacketDocument
		{
			DiagramTitle = "UDP",
			AccessibilityTitle = "a title",
			AccessibilityDescription = "one\ntwo",
			Blocks =
			[
				new PacketBlock { Start = 0, End = 15, Label = "Source Port" },
				new PacketBlock { Start = 16, Label = "Flag" },
				new PacketBlock { Bits = 15, Label = "Length" },
			],
		};

		Mermaid.Default.Write(document).Should().Be("""
			packet
			    title UDP
			    accTitle: a title
			    accDescr {
			one
			two
			    }
			    0-15: "Source Port"
			    16: "Flag"
			    +15: "Length"

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
	}

	[Test]
	public void WritesAnEmptyTitleAsTheKeyword()
	{
		var document = new PacketDocument { DiagramTitle = "" };

		Mermaid.Default.Write(document).Should().Be("packet\n    title\n");
		((PacketDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).DiagramTitle.Should().Be("");
	}

	[Test]
	[Arguments("a \"quoted\" \\ label")]
	[Arguments("two\nlines\r\nand\rmore")]
	[Arguments("style: #a; classDef x:#b;")]
	[Arguments("<br> #35; &amp; %% {}")]
	[Arguments("")]
	public void EscapesALabelSoItReadsBack(string label)
	{
		var text = Mermaid.Default.Write(new PacketBuilder().Block(0, label).Build());

		((PacketDocument)Mermaid.Default.Parse(text)).Blocks.Single().Label.Should().Be(label);
	}

	[Test]
	public void WritesLongNumbersInFullSoTheyReadBack()
	{
		var text = Mermaid.Default.Write(new PacketBuilder().Block(0, 1.5e25, "a").Bits(double.PositiveInfinity, "b").Build());

		text.Should().Be($"packet\n    0-15000000000000000000000000: \"a\"\n    +1{new string('0', 309)}: \"b\"\n");
		var blocks = ((PacketDocument)Mermaid.Default.Parse(text)).Blocks;
		blocks[0].End.Should().Be(1.5e25);
		double.IsPositiveInfinity(blocks[1].Bits!.Value).Should().BeTrue();
	}

	[Test]
	[Arguments(-1.0)]
	[Arguments(-0.0)]
	[Arguments(0.5)]
	[Arguments(double.NaN)]
	[Arguments(double.NegativeInfinity)]
	public void RefusesANumberIntDoesNotRead(double value) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketBuilder().Block(value, "a").Build()));

	[Test]
	public void RefusesABlockWithoutOneForm()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketDocument { Blocks = [new PacketBlock { Label = "a" }] }));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketDocument { Blocks = [new PacketBlock { Start = 0, Bits = 1, Label = "a" }] }));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketDocument { Blocks = [new PacketBlock { End = 1, Bits = 2, Label = "a" }] }));
	}

	[Test]
	public void RefusesBlocksMermaidRefuses()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketBuilder().Block(1, "a").Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketBuilder().Block(3, 2, "a").Build()));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketBuilder().Bits(0, "a").Build()));
	}

	[Test]
	[Arguments("two\nlines")]
	[Arguments("a %% comment")]
	[Arguments(" padded")]
	[Arguments("double  space")]
	[Arguments("ﬂ°placeholder¶ß")]
	public void RefusesATitleThatDoesNotReadBack(string title) =>
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketBuilder(title).Build()));

	[Test]
	public void RefusesAnAccessibilityTextThatDoesNotReadBack()
	{
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketDocument { AccessibilityTitle = "a\nb" }));
		Throws<ArgumentException>(() => Mermaid.Default.Write(new PacketDocument { AccessibilityDescription = "a\n}b" }));
	}

	[Test]
	public void TheBuilderBuildsTheCommonCase()
	{
		var document = new PacketBuilder("UDP").Bits(16, "Source Port").Block(16, 31, "Destination Port").Block(32, "Flag").Build();

		Mermaid.Default.Write(document).Should().Be("packet\n    title UDP\n    +16: \"Source Port\"\n    16-31: \"Destination Port\"\n    32: \"Flag\"\n");
	}
}
