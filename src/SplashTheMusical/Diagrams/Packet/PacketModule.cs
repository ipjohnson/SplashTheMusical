using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The packet diagram of <c>packages/mermaid/src/diagrams/packet</c>: the detector <c>/^\s*packet(-beta)?/</c> of
/// <c>detector.ts</c>, the parser of <see cref="PacketParser"/> and the writer of <see cref="PacketWriter"/>, the
/// layout of <see cref="PacketLayoutStep"/> and the renderer of <see cref="PacketRenderer"/>, which port
/// <c>renderer.ts</c>, and the styles of <see cref="PacketStyles"/>.
/// </summary>
public sealed class PacketModule : DiagramModule<PacketDocument, PacketLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static PacketModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => PacketAnimation.Scope((PacketDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => PacketAnimation.Order(scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The widest fields.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		PointPick.Of(scope.Biggest);

	/// <remarks>A field's fill and stroke come from the <c>.packetBlock</c> rule, so it has none of its own.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => PacketAnimation.Place((PacketLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => PacketStyles.Rules(config);

	public override string DiagramType => "packet";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("packet", StringComparison.Ordinal);

	public override PacketDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return PacketParser.Parse(source, context);
	}

	public override void Write(PacketDocument document, StringBuilder output) => PacketWriter.Write(document, output);

	public override PacketLayout Layout(PacketDocument document, DiagramRenderContext context)
	{
		var layout = PacketLayoutStep.Run(document, context);
		layout.Document = document;
		return layout;
	}

	public override void Render(PacketDocument document, PacketLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		PacketRenderer.Render(layout, svg, context.Animation, context.States);
	}
}
