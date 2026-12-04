using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The packet diagram of <c>packages/mermaid/src/diagrams/packet</c>: the detector <c>/^\s*packet(-beta)?/</c> of
/// <c>detector.ts</c>, the parser of <see cref="PacketParser"/> and the writer of <see cref="PacketWriter"/>, the
/// layout of <see cref="PacketLayoutStep"/> and the renderer of <see cref="PacketRenderer"/>, which port
/// <c>renderer.ts</c>, and the styles of <see cref="PacketStyles"/>.
/// </summary>
public sealed class PacketModule : DiagramModule<PacketDocument, PacketLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => PacketStyles.Rules(config);

	public override string DiagramType => "packet";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("packet", StringComparison.Ordinal);

	public override PacketDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return PacketParser.Parse(source, context);
	}

	public override void Write(PacketDocument document, StringBuilder output) => PacketWriter.Write(document, output);

	public override PacketLayout Layout(PacketDocument document, DiagramRenderContext context) => PacketLayoutStep.Run(document, context);

	public override void Render(PacketDocument document, PacketLayout layout, SvgWriter svg, DiagramRenderContext context) => PacketRenderer.Render(layout, svg);
}
