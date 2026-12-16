using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The radar chart of <c>packages/mermaid/src/diagrams/radar</c>: the detector <c>/^\s*radar-beta/</c> of
/// <c>detector.ts</c>, the parser of <see cref="RadarParser"/> and the writer of <see cref="RadarWriter"/>, the layout
/// of <see cref="RadarLayoutStep"/> and the renderer of <see cref="RadarRenderer"/>, which port <c>renderer.ts</c>,
/// and the styles of <see cref="RadarStyles"/>.
/// </summary>
public sealed class RadarModule : DiagramModule<RadarDocument, RadarLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static RadarModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => RadarAnimation.Scope((RadarDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Entries(scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The widest curves, ringed and breathing.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		scope.Biggest.Count > 0 ? PointPick.Biggest : null;

	/// <remarks>A curve takes its paint from the stylesheet's <c>radarCurve-N</c> class, so it has none of its own here.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => RadarAnimation.Place((RadarLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => RadarStyles.Rules(config);

	public override string DiagramType => "radar";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("radar-beta", StringComparison.Ordinal);

	public override RadarDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return RadarParser.Parse(source, context);
	}

	public override void Write(RadarDocument document, StringBuilder output) => RadarWriter.Write(document, output);

	public override RadarLayout Layout(RadarDocument document, DiagramRenderContext context) => RadarLayoutStep.Run(document, context);

	public override void Render(RadarDocument document, RadarLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		RadarRenderer.Render(layout, svg, context.Animation, context.States);
	}
}
