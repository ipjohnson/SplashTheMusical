using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The user journey of <c>packages/mermaid/src/diagrams/user-journey</c>: the detector <c>/^\s*journey/</c> of
/// <c>journeyDetector.ts</c>, the parser of <see cref="JourneyParser"/>, the writer of <see cref="JourneyWriter"/>, the
/// layout of <see cref="JourneyLayoutStep"/> and the renderer of <see cref="JourneyRenderer"/>.
/// </summary>
public sealed class JourneyModule : DiagramModule<JourneyDocument, JourneyLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static JourneyModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => JourneyAnimation.Scope((JourneyDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => JourneyAnimation.Order((JourneyDocument)document, scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The lowest-scored tasks as a failure.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		scope.Lowest.Count > 0 ? PointPick.Lowest : null;

	/// <remarks>A task has its card's fill. A section has none of its own here.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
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

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element)
	{
		var journey = (JourneyLayout)layout;
		return JourneyAnimation.Place(journey, journey.Sections, element);
	}

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => JourneyStyles.Rules(config);

	public override string DiagramType => "journey";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("journey", StringComparison.Ordinal);

	public override JourneyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return JourneyParser.Parse(source, context);
	}

	public override void Write(JourneyDocument document, StringBuilder output) => JourneyWriter.Write(document, output);

	public override JourneyLayout Layout(JourneyDocument document, DiagramRenderContext context) => JourneyLayoutStep.Run(document, context);

	public override void Render(JourneyDocument document, JourneyLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		JourneyRenderer.Render(layout, svg, layout.Sections, context.Animation, context.States);
	}
}
