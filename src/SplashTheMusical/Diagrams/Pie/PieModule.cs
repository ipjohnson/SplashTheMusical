using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// The pie chart of <c>packages/mermaid/src/diagrams/pie</c>: the detector <c>/^\s*pie/</c> of <c>pieDetector.ts</c>,
/// the parser of <see cref="PieParser"/> and the writer of <see cref="PieWriter"/>, the layout of
/// <see cref="PieLayoutStep"/> and the renderer of <see cref="PieRenderer"/>, which port <c>pieRenderer.ts</c>.
/// </summary>
public sealed class PieModule : DiagramModule<PieDocument, PieLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static PieModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => PieAnimation.Scope((PieDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Entries(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The biggest slice, pulled out and back.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		scope.Biggest.Count > 0 ? PointPick.Biggest : null;

	/// <remarks>A slice has its palette colour.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var slices = ((PieLayout)layout).Slices;
		for (var i = 0; i < slices.Count; i++)
		{
			if (PieAnimation.SliceId(i) == element.Id)
			{
				return new(slices[i].Fill, null, null);
			}
		}

		return default;
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => PieAnimation.Place((PieLayout)layout, element);

	/// <remarks>A legend entry moves sideways towards the pie, or up or down to it from a legend above or below.</remarks>
	internal override (double X, double Y)? FollowerNudge(DiagramLayout layout) => ((PieLayout)layout).LegendNudge;

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => PieStyles.Rules(config);

	public override string DiagramType => "pie";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("pie", StringComparison.Ordinal);

	protected override PieDocument? AsDocument(MermaidDocument document) => document as PieDocument;

	protected override PieLayout? AsLayout(DiagramLayout layout) => layout as PieLayout;

	public override PieDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return PieParser.Parse(source, context);
	}

	public override void Write(PieDocument document, StringBuilder output) => PieWriter.Write(document, output);

	public override PieLayout Layout(PieDocument document, DiagramRenderContext context) => PieLayoutStep.Run(document, context);

	public override void Render(PieDocument document, PieLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		PieRenderer.Render(layout, svg, context.Animation, context.States);
	}
}
