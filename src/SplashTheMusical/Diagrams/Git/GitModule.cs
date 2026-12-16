using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The git graph of <c>packages/mermaid/src/diagrams/git</c>: the detector <c>/^\s*gitGraph/</c> of
/// <c>gitGraphDetector.ts</c>, the parser of <see cref="GitParser"/> and the writer of <see cref="GitWriter"/>, the
/// layout of <see cref="GitLayoutStep"/> and the renderer of <see cref="GitRenderer"/>, which port
/// <c>gitGraphRenderer.ts</c>, and the styles of <see cref="GitStyles"/>. It animates on the elements
/// <see cref="GitAnimation"/> names, and its commits land in order, the arrows into each drawing first.
/// </summary>
public sealed class GitModule : DiagramModule<GitDocument, GitLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static GitModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => GitAnimation.Scope((GitDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Landing(scope, from);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "walk";

	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		GitAnimation.Target((GitLayout)layout, context.Config, element);

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => GitAnimation.Place((GitLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => GitStyles.Rules(config);

	public override string DiagramType => "gitGraph";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gitGraph", StringComparison.Ordinal);

	public override GitDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GitParser.Parse(source, context);
	}

	public override void Write(GitDocument document, StringBuilder output) => GitWriter.Write(document, output);

	public override GitLayout Layout(GitDocument document, DiagramRenderContext context) => GitLayoutStep.Run(document, context);

	public override void Render(GitDocument document, GitLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var arrowWidth = context.States is null ? 0 : GitAnimation.ArrowWidth(context.Config);
		GitRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States, context.Messages, arrowWidth);
	}
}
