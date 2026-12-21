using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The timeline of <c>packages/mermaid/src/diagrams/timeline</c>: the detector <c>/^\s*timeline/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TimelineParser"/> and the writer of <see cref="TimelineWriter"/>, the
/// layout of <see cref="TimelineLayoutStep"/> and the renderer of <see cref="TimelineRenderer"/>, which port
/// <c>timelineRenderer.ts</c>, <c>timelineRendererVertical.ts</c> and <c>svgDraw.js</c>, and the styles of
/// <see cref="TimelineStyles"/>.
/// </summary>
public sealed class TimelineModule : DiagramModule<TimelineDocument, TimelineLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static TimelineModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => TimelineAnimation.Scope((TimelineDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => TimelineAnimation.Order((TimelineDocument)document, scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	/// <remarks>A period and a section take their paint from the stylesheet's section classes, so neither has one of its own here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => TimelineAnimation.Place((TimelineLayout)layout, element);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => TimelineStyles.Rules(config);

	public override string DiagramType => "timeline";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("timeline", StringComparison.Ordinal);

	protected override TimelineDocument? AsDocument(MermaidDocument document) => document as TimelineDocument;

	protected override TimelineLayout? AsLayout(DiagramLayout layout) => layout as TimelineLayout;

	public override TimelineDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TimelineParser.Parse(source, context);
	}

	public override void Write(TimelineDocument document, StringBuilder output) => TimelineWriter.Write(document, output);

	public override TimelineLayout Layout(TimelineDocument document, DiagramRenderContext context) => TimelineLayoutStep.Run(document, context);

	public override void Render(TimelineDocument document, TimelineLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		TimelineRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States);
	}
}
