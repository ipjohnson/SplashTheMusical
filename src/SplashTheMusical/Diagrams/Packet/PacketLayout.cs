using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The layout of a packet diagram, as <c>draw</c> in <c>renderer.ts</c> places it: a row of blocks per word of
/// <c>PacketDB.getPacket</c>, then the title, in a viewBox as wide as a row of bits and as high as the rows and the
/// title.
/// </summary>
public sealed class PacketLayout : DiagramLayout
{
	private List<(double Start, double End)>? _fields;

	internal PacketLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The blocks of each word, one <c>g</c> per word.</summary>
	internal IReadOnlyList<IReadOnlyList<PacketBlockDrawing>> Words { get; init; } = [];

	/// <summary>The title's <c>text.packetTitle</c>, which mermaid.js writes when the diagram has no title too.</summary>
	internal PacketText Title { get; init; }

	/// <summary>The radius of the blocks' corners, from <see cref="Looks.LookOptions.CornerRadius"/>, or <c>null</c> for square corners.</summary>
	internal double? CornerRadius { get; init; }

	/// <summary>The font size of <c>.packetLabel</c> in pixels.</summary>
	internal double LabelFontSize { get; init; }

	/// <summary>The font size of <c>.packetByte</c> in pixels.</summary>
	internal double ByteFontSize { get; init; }

	/// <summary>The font size of <c>.packetTitle</c> in pixels.</summary>
	internal double TitleFontSize { get; init; }

	/// <summary>The document laid out, whose blocks are the fields an animation names.</summary>
	internal PacketDocument? Document { get; set; }

	/// <summary>The first and last bit of each field of <see cref="Document"/>, read when first asked for.</summary>
	internal IReadOnlyList<(double Start, double End)> Fields => _fields ??= Document is null ? [] : PacketAnimation.Fields(Document);
}

/// <summary>A <c>rect.packetBlock</c>, its <c>text.packetLabel</c> and the bit numbers above it.</summary>
internal sealed class PacketBlockDrawing(double start, double end, double x, double y, double width, double height, PacketText label,
	PacketText? leadingBit, PacketText? trailingBit)
{
	/// <summary>The first bit of the piece of the block on the row.</summary>
	public double Start { get; } = start;

	/// <summary>The last bit of the piece.</summary>
	public double End { get; } = end;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	/// <summary>The label's text as the SVG shows it.</summary>
	public PacketText Label { get; } = label;

	/// <summary>The <c>text.packetByte.start</c>, or <c>null</c> when <c>showBits</c> is off.</summary>
	public PacketText? LeadingBit { get; } = leadingBit;

	/// <summary>The <c>text.packetByte.end</c>, or <c>null</c> when <c>showBits</c> is off or the piece is one bit.</summary>
	public PacketText? TrailingBit { get; } = trailingBit;
}

/// <summary>A <c>text</c> at <see cref="X"/> and <see cref="Y"/>.</summary>
internal readonly struct PacketText(string text, double x, double y, string anchor, bool middle)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	/// <summary>The <c>text-anchor</c>: <c>start</c>, <c>middle</c> or <c>end</c>.</summary>
	public string Anchor { get; } = anchor;

	/// <summary>Whether the <c>dominant-baseline</c> is <c>middle</c> rather than <c>auto</c>.</summary>
	public bool Middle { get; } = middle;
}
