using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The user journey of <c>packages/mermaid/src/diagrams/user-journey</c>: the detector <c>/^\s*journey/</c> of
/// <c>journeyDetector.ts</c>, the parser of <see cref="JourneyParser"/>, the writer of <see cref="JourneyWriter"/>, the
/// layout of <see cref="JourneyLayoutStep"/> and the renderer of <see cref="JourneyRenderer"/>. In a look that enhances
/// the type, <see cref="JourneyEnhancedLayoutStep"/> and <see cref="JourneyEnhancedRenderer"/> draw it.
/// </summary>
public sealed class JourneyModule : DiagramModule<JourneyDocument, JourneyLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static JourneyModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => JourneyAnimation.Scope((JourneyDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => JourneyAnimation.Order((JourneyDocument)document, scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The lowest-scored tasks as a failure.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		scope.Lowest.Count > 0 ? PointPick.Lowest : null;

	/// <remarks>
	/// A task has its card's fill. A section has none of its own here. In the enhanced layout a task has its face's fill and
	/// outline, and a section its band's.
	/// </remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		if (((JourneyLayout)layout).Enhanced is { } enhanced)
		{
			return JourneyAnimation.Target(enhanced, element);
		}

		var tasks = 0;
		foreach (var part in ((JourneyLayout)layout).Drawing.Parts)
		{
			if (part is JourneyTaskPart task && JourneyAnimation.TaskId(tasks++) == element.Id)
			{
				return new(task.Rect.Fill, null, null);
			}
		}

		return default;
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element)
	{
		var journey = (JourneyLayout)layout;
		return journey.Enhanced is { } enhanced ? JourneyAnimation.Place(enhanced, element) : JourneyAnimation.Place(journey, journey.Sections, element);
	}

	/// <remarks>What the enhanced layout draws beside a task's face fades with it and moves nowhere. mermaid.js's layout has no followers.</remarks>
	internal override (double X, double Y)? FollowerNudge(DiagramLayout layout) => ((JourneyLayout)layout).Enhanced is null ? null : (0, 0);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => JourneyStyles.Rules(config);

	public override string DiagramType => "journey";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("journey", StringComparison.Ordinal);

	protected override JourneyDocument? AsDocument(MermaidDocument document) => document as JourneyDocument;

	protected override JourneyLayout? AsLayout(DiagramLayout layout) => layout as JourneyLayout;

	public override JourneyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return JourneyParser.Parse(source, context);
	}

	public override void Write(JourneyDocument document, StringBuilder output) => JourneyWriter.Write(document, output);

	internal override bool DrawsFrame(DiagramRenderContext context) => context.Look.Enhances(DiagramType);

	public override JourneyLayout Layout(JourneyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return DrawsFrame(context) ? JourneyEnhancedLayoutStep.Run(document, context) : JourneyLayoutStep.Run(document, context);
	}

	public override void Render(JourneyDocument document, JourneyLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			JourneyEnhancedRenderer.Render(enhanced, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, new JourneyPlayers(document.Animation is not null, context.Animation, context.States, context.Scaled));
			return;
		}

		JourneyRenderer.Render(layout, svg, layout.Sections, context.Animation, context.States);
	}
}
