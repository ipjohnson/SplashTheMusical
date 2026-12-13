using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The packet parser rents its text, tokens and values from the array pool, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class PacketAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one.
	private const string Source = "packet-beta\n  title TCP  header\n  accTitle: a title\n  accDescr {\n    one\n    two\n  }\n  0-15 : \"Source Port\"\n  16: 'Flag\\n&amp;'\n  +15: \"Length\"\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("packet", 0, ResourceLimits.Default, []);
		PacketDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = PacketParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((PacketDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static PacketDocument Model()
	{
		var document = new PacketDocument
		{
			DiagramTitle = Copy("TCP header"),
			AccessibilityTitle = Copy("a title"),
			AccessibilityDescription = Copy("one\ntwo"),
		};
		ReadOnlySpan<PacketBlock> blocks =
		[
			new PacketBlock { Start = 0, End = 15, Label = Copy("Source Port") },
			new PacketBlock { Start = 16, Label = Copy("Flag\n&amp;") },
			new PacketBlock { Bits = 15, Label = Copy("Length") },
		];
		document.Blocks.AddRange(blocks);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
