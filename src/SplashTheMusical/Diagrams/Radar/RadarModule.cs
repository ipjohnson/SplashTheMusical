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
public sealed class RadarModule : DiagramModule<RadarDocument, RadarLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static RadarModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => RadarAnimation.Scope((RadarDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Entries(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The widest curves, ringed and breathing.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		scope.Biggest.Count > 0 ? PointPick.Biggest : null;

	/// <remarks>A curve takes its paint from the stylesheet's <c>radarCurve-N</c> class, so it has none of its own here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => RadarAnimation.Place((RadarLayout)layout, element);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => RadarStyles.Rules(config);

	public override string DiagramType => "radar";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("radar-beta", StringComparison.Ordinal);

	protected override RadarDocument? AsDocument(MermaidDocument document) => document as RadarDocument;

	protected override RadarLayout? AsLayout(DiagramLayout layout) => layout as RadarLayout;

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
