using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The treemap of <c>packages/mermaid/src/diagrams/treemap</c>: the detector <c>/^\s*treemap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TreemapParser"/> and the writer of <see cref="TreemapWriter"/>. The
/// layout and the renderer draw nothing yet.
/// </summary>
public sealed class TreemapModule : DiagramModule<TreemapDocument, TreemapLayout>
{
	public override string DiagramType => "treemap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("treemap", StringComparison.Ordinal);

	public override TreemapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TreemapParser.Parse(source, context);
	}

	public override void Write(TreemapDocument document, StringBuilder output) => TreemapWriter.Write(document, output);

	public override TreemapLayout Layout(TreemapDocument document, DiagramRenderContext context) => new();

	public override void Render(TreemapDocument document, TreemapLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a treemap. It has no parts yet.</summary>
public sealed class TreemapLayout() : DiagramLayout(0, 0);
