using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The Ishikawa diagram of <c>packages/mermaid/src/diagrams/ishikawa</c>: the detector <c>/^\s*ishikawa(-beta)?\b/i</c>,
/// the parser of <see cref="IshikawaParser"/> and the writer of <see cref="IshikawaWriter"/>, the layout of
/// <see cref="IshikawaLayoutStep"/> and the renderer of <see cref="IshikawaRenderer"/>, which port
/// <c>ishikawaRenderer.ts</c>.
/// </summary>
public sealed class IshikawaModule : DiagramModule<IshikawaDocument, IshikawaLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static IshikawaModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => IshikawaAnimation.Scope((IshikawaDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => IshikawaAnimation.Order(scope, from);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <remarks>The head, the lines and the labels take their paint from the stylesheet's rules, so none has one of its own here.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => IshikawaAnimation.Place((IshikawaLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(MermaidConfig config) => IshikawaStyles.Rules(config);

	public override string DiagramType => "ishikawa";

	public override bool Detect(ReadOnlySpan<char> text) => IshikawaLexer.KeywordLength(text) > 0;

	public override IshikawaDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return IshikawaParser.Parse(source, context);
	}

	public override void Write(IshikawaDocument document, StringBuilder output) => IshikawaWriter.Write(document, output);

	public override IshikawaLayout Layout(IshikawaDocument document, DiagramRenderContext context) => IshikawaLayoutStep.Run(document, context);

	public override void Render(IshikawaDocument document, IshikawaLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		IshikawaRenderer.Render(layout, svg, context.Animation, context.States, context.Scaled);
	}
}
