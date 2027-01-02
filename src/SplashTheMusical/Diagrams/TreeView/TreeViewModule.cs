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
public sealed class TreeViewModule : DiagramModule<TreeViewDocument, TreeViewLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static TreeViewModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => TreeViewAnimation.Scope((TreeViewDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Tree(scope, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <remarks>The root.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		AnimationOrder.TreePoint(scope);

	/// <remarks>A row and its lines take their paint from the stylesheet's rules, so none has one of its own here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => TreeViewAnimation.Place((TreeViewLayout)layout, element);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document) => TreeViewMarks.Notes((TreeViewDocument)document);

	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note) => TreeViewMarks.Place((TreeViewLayout)layout, note);

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context) => TreeViewMarks.Surroundings((TreeViewLayout)layout);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => TreeViewStyles.Rules(config);

	public override string DiagramType => "treeView";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treeView-beta", StringComparison.Ordinal);

	protected override TreeViewDocument? AsDocument(MermaidDocument document) => document as TreeViewDocument;

	protected override TreeViewLayout? AsLayout(DiagramLayout layout) => layout as TreeViewLayout;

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
