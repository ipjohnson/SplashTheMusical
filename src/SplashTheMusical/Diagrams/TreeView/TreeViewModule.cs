using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The tree view of <c>packages/mermaid/src/diagrams/treeView</c>: the detector <c>/^\s*treeView-beta/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TreeViewParser"/> and the writer of <see cref="TreeViewWriter"/>. It
/// does not draw yet, so its layout and its renderer throw <see cref="NotSupportedException"/>.
/// </summary>
public sealed class TreeViewModule : DiagramModule<TreeViewDocument, TreeViewLayout>
{
	public override string DiagramType => "treeView";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treeView-beta", StringComparison.Ordinal);

	public override TreeViewDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TreeViewParser.Parse(source, context);
	}

	public override void Write(TreeViewDocument document, StringBuilder output) => TreeViewWriter.Write(document, output);

	public override TreeViewLayout Layout(TreeViewDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

	public override void Render(TreeViewDocument document, TreeViewLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
}

/// <summary>The layout of a tree view. It has no parts yet.</summary>
public sealed class TreeViewLayout() : DiagramLayout(0, 0);
