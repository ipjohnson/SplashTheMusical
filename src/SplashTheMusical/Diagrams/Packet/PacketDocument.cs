namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// A packet diagram: <c>packet</c> or <c>packet-beta</c>, then blocks, a title and accessibility statements, as
/// <c>packages/parser/src/language/packet/packet.langium</c> reads them.
/// </summary>
public sealed class PacketDocument : MermaidDocument
{
	public override string DiagramType => "packet";

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. An empty title draws no title, as
	/// when there is none.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>
	/// The blocks in source order. <c>packet/parser.ts</c> refuses a block that does not start at the bit after the
	/// last block's end, a range that ends before it starts and a width of 0.
	/// </summary>
	public List<PacketBlock> Blocks { get; init; } = [];
}

/// <summary>
/// A block statement: <c>start: "label"</c> and <c>start-end: "label"</c> set <see cref="Start"/>, and
/// <c>+bits: "label"</c> sets <see cref="Bits"/> alone. The numbers are JavaScript numbers, as <c>parseInt</c> reads the
/// grammar's <c>INT</c>, so a long one is the nearest double.
/// </summary>
public sealed class PacketBlock
{
	/// <summary>The first bit, or <c>null</c> for <c>+bits</c>, which starts after the last block's end.</summary>
	public double? Start { get; set; }

	/// <summary>The last bit of <c>start-end</c>, or <c>null</c>, when the block ends where it starts or has <see cref="Bits"/>.</summary>
	public double? End { get; set; }

	/// <summary>The width of <c>+bits</c>, or <c>null</c> when the block has a <see cref="Start"/>.</summary>
	public double? Bits { get; set; }

	/// <summary>The text between the quotes, with its escapes read.</summary>
	public required string Label { get; set; }
}
