using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// The Cynefin diagram of <c>packages/mermaid/src/diagrams/cynefin</c>: the detector <c>/^\s*cynefin-beta(?:[\s:]|$)/</c>
/// of <c>cynefinDetector.ts</c>, the parser of <see cref="CynefinParser"/> and the writer of <see cref="CynefinWriter"/>.
/// The layout and the renderer draw nothing yet.
/// </summary>
public sealed class CynefinModule : DiagramModule<CynefinDocument, CynefinLayout>
{
	public override string DiagramType => "cynefin";

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("cynefin-beta", StringComparison.Ordinal)
		&& (text.Length == "cynefin-beta".Length || text["cynefin-beta".Length] == ':' || Parsing.PreambleParser.IsSpace(text["cynefin-beta".Length]));

	public override CynefinDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return CynefinParser.Parse(source, context);
	}

	public override void Write(CynefinDocument document, StringBuilder output) => CynefinWriter.Write(document, output);

	public override CynefinLayout Layout(CynefinDocument document, DiagramRenderContext context) => new();

	public override void Render(CynefinDocument document, CynefinLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a Cynefin diagram. It has no parts yet.</summary>
public sealed class CynefinLayout() : DiagramLayout(0, 0);
