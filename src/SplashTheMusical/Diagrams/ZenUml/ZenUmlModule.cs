using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The ZenUML diagram of <c>packages/mermaid-zenuml</c>, which mermaid.js registers as an external diagram: the
/// detector <c>/^\s*zenuml/</c> of <c>detector.ts</c>, the parser of <see cref="ZenUmlParser"/> and the writer of
/// <see cref="ZenUmlWriter"/>, the layout of <see cref="ZenUmlLayoutStep"/> and the renderer of
/// <see cref="ZenUmlRenderer"/>, which port @zenuml/core's <c>renderToSvg</c>. Its animation is a sequence
/// diagram's, on the messages <see cref="ZenUmlAnimation"/> names.
/// </summary>
public sealed class ZenUmlModule : DiagramModule<ZenUmlDocument, ZenUmlLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static ZenUmlModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => ZenUmlAnimation.Scope((ZenUmlDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Messages(scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "walk";

	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		ZenUmlAnimation.Target((ZenUmlLayout)layout, element);

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => ZenUmlAnimation.Place((ZenUmlLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => ZenUmlStyles.Rules();

	public override string DiagramType => "zenuml";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("zenuml", StringComparison.Ordinal);

	public override ZenUmlDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ZenUmlParser.Parse(source, context);
	}

	public override void Write(ZenUmlDocument document, StringBuilder output) => ZenUmlWriter.Write(document, output);

	public override ZenUmlLayout Layout(ZenUmlDocument document, DiagramRenderContext context) => ZenUmlLayoutStep.Run(document, context);

	public override void Render(ZenUmlDocument document, ZenUmlLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		ZenUmlRenderer.Render(layout, svg, context.Checkpoint, context.Animation, context.States, context.Messages);
	}
}
