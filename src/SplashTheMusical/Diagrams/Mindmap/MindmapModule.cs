using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// The mindmap of <c>packages/mermaid/src/diagrams/mindmap</c>: the detector <c>/^\s*mindmap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="MindmapParser"/> and the writer of <see cref="MindmapWriter"/>. The
/// layout and the renderer draw nothing yet.
/// </summary>
public sealed class MindmapModule : DiagramModule<MindmapDocument, MindmapLayout>
{
	public override string DiagramType => "mindmap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("mindmap", StringComparison.Ordinal);

	public override MindmapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return MindmapParser.Parse(source, context);
	}

	public override void Write(MindmapDocument document, StringBuilder output) => MindmapWriter.Write(document, output);

	public override MindmapLayout Layout(MindmapDocument document, DiagramRenderContext context) => new();

	public override void Render(MindmapDocument document, MindmapLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a mindmap. It has no parts yet.</summary>
public sealed class MindmapLayout() : DiagramLayout(0, 0);
