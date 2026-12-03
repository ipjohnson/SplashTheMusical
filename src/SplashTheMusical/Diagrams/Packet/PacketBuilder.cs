namespace SplashTheMusical.Diagrams.Packet;

/// <summary>A short fluent way to build a <see cref="PacketDocument"/>: a title and the blocks, in order.</summary>
/// <example>
/// <code>
/// var document = new PacketBuilder("UDP Packet")
///     .Bits(16, "Source Port")
///     .Bits(16, "Destination Port")
///     .Block(32, 47, "Length")
///     .Block(48, "Flag")
///     .Build();
/// </code>
/// </example>
public sealed class PacketBuilder
{
	private readonly PacketDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public PacketBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds the block <c>start-end: "label"</c>.</summary>
	public PacketBuilder Block(double start, double end, string label) => Add(new PacketBlock { Start = start, End = end, Label = label });

	/// <summary>Adds the one-bit block <c>bit: "label"</c>.</summary>
	public PacketBuilder Block(double bit, string label) => Add(new PacketBlock { Start = bit, Label = label });

	/// <summary>Adds the block <c>+bits: "label"</c>, which starts after the last block.</summary>
	public PacketBuilder Bits(double bits, string label) => Add(new PacketBlock { Bits = bits, Label = label });

	public PacketDocument Build() => _document;

	private PacketBuilder Add(PacketBlock block)
	{
		ArgumentNullException.ThrowIfNull(block.Label, "label");
		_document.Blocks.Add(block);
		return this;
	}
}
