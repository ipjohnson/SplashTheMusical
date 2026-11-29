using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The ZenUML diagram of <c>packages/mermaid-zenuml</c>, which mermaid.js registers as an external diagram: the
/// detector <c>/^\s*zenuml/</c> of <c>detector.ts</c>, the parser of <see cref="ZenUmlParser"/> and the writer of
/// <see cref="ZenUmlWriter"/>. The layout and the renderer draw nothing yet.
/// </summary>
public sealed class ZenUmlModule : DiagramModule<ZenUmlDocument, ZenUmlLayout>
{
	public override string DiagramType => "zenuml";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("zenuml", StringComparison.Ordinal);

	public override ZenUmlDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return ZenUmlParser.Parse(source, context);
	}

	public override void Write(ZenUmlDocument document, StringBuilder output) => ZenUmlWriter.Write(document, output);

	public override ZenUmlLayout Layout(ZenUmlDocument document, DiagramRenderContext context) => new();

	public override void Render(ZenUmlDocument document, ZenUmlLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a ZenUML diagram. It has no parts yet.</summary>
public sealed class ZenUmlLayout() : DiagramLayout(0, 0);
