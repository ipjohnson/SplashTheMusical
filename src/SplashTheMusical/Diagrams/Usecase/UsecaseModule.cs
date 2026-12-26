using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The use case diagram of <c>packages/mermaid/src/diagrams/usecase</c>: the detector of <c>usecaseDetector.ts</c>,
/// <c>usecase-beta</c> followed by a space or the end, the parser of <see cref="UsecaseParser"/> and the writer of
/// <see cref="UsecaseWriter"/>. <see cref="UsecaseLayoutStep"/> lays it out with the engine
/// <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="FlowchartRenderer"/> draws it.
/// </summary>
public sealed class UsecaseModule : DiagramModule<UsecaseDocument, UsecaseLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static UsecaseModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => UsecaseAnimation.Scope((UsecaseDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	/// <remarks>An actor or a use case has the theme's <c>mainBkg</c> and <c>nodeBorder</c>, a boundary its boundary colours, and a relationship its path.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		UsecaseAnimation.Target((UsecaseLayout)layout, context.Config, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		FlowchartRenderer.PlaceOf(((UsecaseLayout)layout).Root, element, 0, 0);

	public override string DiagramType => "usecase";

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => UsecaseStyles.Rules(config);

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("usecase-beta", StringComparison.Ordinal)
		&& (text.Length == "usecase-beta".Length || char.IsWhiteSpace(text["usecase-beta".Length]));

	protected override UsecaseDocument? AsDocument(MermaidDocument document) => document as UsecaseDocument;

	protected override UsecaseLayout? AsLayout(DiagramLayout layout) => layout as UsecaseLayout;

	public override UsecaseDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return UsecaseParser.Parse(source, context);
	}

	public override void Write(UsecaseDocument document, StringBuilder output) => UsecaseWriter.Write(document, output);

	/// <summary><c>usecaseRenderer.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the <c>layout</c> config.</summary>
	public override UsecaseLayout Layout(UsecaseDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return UsecaseLayoutStep.Run(document, context);
	}

	public override void Render(UsecaseDocument document, UsecaseLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		FlowchartRenderer.Render(layout.Root, layout.Title, EdgeLabelBackground.InLook(layout.Style, context, layout.Root), svg, context.SvgId, context.Checkpoint, new FlowchartPictures(context), context.Styles, context.Animation, context.States, context.Messages);
	}
}
