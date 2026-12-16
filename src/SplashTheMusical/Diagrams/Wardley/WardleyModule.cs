using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// The Wardley map of <c>packages/mermaid/src/diagrams/wardley</c>: the detector <c>/^\s*wardley-beta/i</c>, the parser
/// of <see cref="WardleyParser"/> and the writer of <see cref="WardleyWriter"/>, and the layout of
/// <see cref="WardleyLayoutStep"/> and the renderer of <see cref="WardleyRenderer"/>, which port
/// <c>wardleyRenderer.ts</c>. A Wardley map has no styles of its own, because <c>draw</c> removes mermaid.js's
/// stylesheet and colours every shape with attributes.
/// </summary>
public sealed class WardleyModule : DiagramModule<WardleyDocument, WardleyLayout>, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static WardleyModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => WardleyAnimation.Scope((WardleyDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "flow";

	/// <remarks>The longest chain of links, from a node no link enters.</remarks>
	IReadOnlyList<string>? IAnimationOrder.FlowPath(MermaidDocument document, AnimationScope scope) =>
		AnimationOrder.LongestPath(scope) is { Count: >= 2 } path ? path : null;

	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		WardleyAnimation.Target((WardleyLayout)layout, element);

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => WardleyAnimation.Place((WardleyLayout)layout, element);

	public override string DiagramType => "wardley";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("wardley-beta", StringComparison.OrdinalIgnoreCase);

	public override WardleyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return WardleyParser.Parse(source, context);
	}

	public override void Write(WardleyDocument document, StringBuilder output) => WardleyWriter.Write(document, output);

	public override WardleyLayout Layout(WardleyDocument document, DiagramRenderContext context) => WardleyLayoutStep.Run(document, context);

	public override void Render(WardleyDocument document, WardleyLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		WardleyRenderer.Render(layout, svg, context.SvgId, context);
	}
}
