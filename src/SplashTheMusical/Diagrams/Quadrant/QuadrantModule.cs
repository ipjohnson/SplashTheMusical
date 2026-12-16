using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// The quadrant chart of <c>packages/mermaid/src/diagrams/quadrant-chart</c>: the detector <c>/^\s*quadrantChart/</c>
/// of <c>quadrantDetector.ts</c>, the parser of <see cref="QuadrantParser"/>, the writer of
/// <see cref="QuadrantWriter"/>, the layout of <see cref="QuadrantLayoutStep"/> and the renderer of
/// <see cref="QuadrantRenderer"/>. A quadrant chart has no styles of its own.
/// </summary>
public sealed class QuadrantModule : DiagramModule<QuadrantDocument, QuadrantLayout>, IStrictStylingModule, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static QuadrantModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => QuadrantAnimation.Scope((QuadrantDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Entries(scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The points nearest the top right, ringed and moved towards it and back.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		scope.Biggest.Count > 0 ? PointPick.Biggest : null;

	/// <remarks>A point has its circle's fill and stroke.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var quadrant = (QuadrantLayout)layout;
		for (var i = 0; i < quadrant.Points.Count; i++)
		{
			if (QuadrantAnimation.DrawnId(quadrant, i) == element.Id)
			{
				return new(quadrant.Points[i].Fill, quadrant.Points[i].Stroke, null);
			}
		}

		return default;
	}

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => QuadrantAnimation.Place((QuadrantLayout)layout, element);

	MermaidDocument IStrictStylingModule.Strip(MermaidDocument document, StrictStyler styler) => QuadrantStrict.Strip((QuadrantDocument)document, styler);

	public override string DiagramType => "quadrantChart";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("quadrantChart", StringComparison.Ordinal);

	public override QuadrantDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return QuadrantParser.Parse(source, context);
	}

	public override void Write(QuadrantDocument document, StringBuilder output) => QuadrantWriter.Write(document, output);

	public override QuadrantLayout Layout(QuadrantDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return QuadrantLayoutStep.Run(document, context.Config);
	}

	public override void Render(QuadrantDocument document, QuadrantLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		QuadrantRenderer.Render(layout, svg, context.Animation, context.States);
	}
}
