using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The ZenUML diagram of <c>packages/mermaid-zenuml</c>, which mermaid.js registers as an external diagram: the
/// detector <c>/^\s*zenuml/</c> of <c>detector.ts</c>, the parser of <see cref="ZenUmlParser"/> and the writer of
/// <see cref="ZenUmlWriter"/>, the layout of <see cref="ZenUmlLayoutStep"/> and the renderer of
/// <see cref="ZenUmlRenderer"/>, which port @zenuml/core's <c>renderToSvg</c>.
/// </summary>
public sealed class ZenUmlModule : DiagramModule<ZenUmlDocument, ZenUmlLayout>, IDiagramStyles
{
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

	public override void Render(ZenUmlDocument document, ZenUmlLayout layout, SvgWriter svg, DiagramRenderContext context) =>
		ZenUmlRenderer.Render(layout, svg, context.Checkpoint);
}
