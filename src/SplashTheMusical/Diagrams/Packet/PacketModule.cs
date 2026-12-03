using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The packet diagram of <c>packages/mermaid/src/diagrams/packet</c>: the detector <c>/^\s*packet(-beta)?/</c> of
/// <c>detector.ts</c>, the parser of <see cref="PacketParser"/> and the writer of <see cref="PacketWriter"/>. The
/// layout and the renderer draw nothing yet.
/// </summary>
public sealed class PacketModule : DiagramModule<PacketDocument, PacketLayout>
{
	public override string DiagramType => "packet";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("packet", StringComparison.Ordinal);

	public override PacketDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return PacketParser.Parse(source, context);
	}

	public override void Write(PacketDocument document, StringBuilder output) => PacketWriter.Write(document, output);

	public override PacketLayout Layout(PacketDocument document, DiagramRenderContext context) => new();

	public override void Render(PacketDocument document, PacketLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a packet diagram. It has no parts yet.</summary>
public sealed class PacketLayout() : DiagramLayout(0, 0);
