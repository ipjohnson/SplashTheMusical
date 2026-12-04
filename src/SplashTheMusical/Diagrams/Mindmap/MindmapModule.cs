using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// The mindmap of <c>packages/mermaid/src/diagrams/mindmap</c>: the detector <c>/^\s*mindmap/</c> of
/// <c>detector.ts</c>, the parser of <see cref="MindmapParser"/> and the writer of <see cref="MindmapWriter"/>.
/// <see cref="MindmapLayoutStep"/> lays it out with the port of cytoscape-cose-bilkent, or the layout the config
/// names, and <see cref="Flowchart.FlowchartRenderer"/> draws it.
/// </summary>
public sealed class MindmapModule : DiagramModule<MindmapDocument, MindmapLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => MindmapStyles.Rules(config);

	public override string DiagramType => "mindmap";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("mindmap", StringComparison.Ordinal);

	public override MindmapDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return MindmapParser.Parse(source, context);
	}

	public override void Write(MindmapDocument document, StringBuilder output) => MindmapWriter.Write(document, output);

	public override MindmapLayout Layout(MindmapDocument document, DiagramRenderContext context) => MindmapLayoutStep.Run(document, context);

	public override void Render(MindmapDocument document, MindmapLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Root is { } root)
		{
			Flowchart.FlowchartRenderer.Render(root, null, layout.Style, svg, context.SvgId, context.Checkpoint, styles: context.Styles);
		}
	}
}
