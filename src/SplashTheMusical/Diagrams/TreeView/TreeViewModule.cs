using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The tree view of <c>packages/mermaid/src/diagrams/treeView</c>: the detector <c>/^\s*treeView-beta/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TreeViewParser"/> and the writer of <see cref="TreeViewWriter"/>, the
/// layout of <see cref="TreeViewLayoutStep"/> and the renderer of <see cref="TreeViewRenderer"/>, which port
/// <c>renderer.ts</c>, and the styles of <see cref="TreeViewStyles"/>.
/// </summary>
public sealed class TreeViewModule : DiagramModule<TreeViewDocument, TreeViewLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static TreeViewModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => TreeViewAnimation.Scope((TreeViewDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Tree(scope, from);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <remarks>The root.</remarks>
	PointPick? IAnimationOrder.Point(MermaidDocument document, AnimationScope scope) =>
		AnimationOrder.TreePoint(scope);

	/// <remarks>A row and its lines take their paint from the stylesheet's rules, so none has one of its own here.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element) => TreeViewAnimation.Place((TreeViewLayout)layout, element);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => TreeViewStyles.Rules(config);

	public override string DiagramType => "treeView";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treeView-beta", StringComparison.Ordinal);

	public override TreeViewDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TreeViewParser.Parse(source, context);
	}

	public override void Write(TreeViewDocument document, StringBuilder output) => TreeViewWriter.Write(document, output);

	public override TreeViewLayout Layout(TreeViewDocument document, DiagramRenderContext context) => TreeViewLayoutStep.Run(document, context);

	public override void Render(TreeViewDocument document, TreeViewLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		TreeViewRenderer.Render(layout, svg, context.SvgId, context.Animation, context.States);
	}
}
