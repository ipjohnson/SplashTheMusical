using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Wardley;

/// <summary>
/// The Wardley map of <c>packages/mermaid/src/diagrams/wardley</c>: the detector <c>/^\s*wardley-beta/i</c>, the parser
/// of <see cref="WardleyParser"/> and the writer of <see cref="WardleyWriter"/>. It does not draw yet, so its layout
/// and its renderer throw <see cref="NotSupportedException"/>.
/// </summary>
public sealed class WardleyModule : DiagramModule<WardleyDocument, WardleyLayout>
{
	public override string DiagramType => "wardley";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("wardley-beta", StringComparison.OrdinalIgnoreCase);

	public override WardleyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return WardleyParser.Parse(source, context);
	}

	public override void Write(WardleyDocument document, StringBuilder output) => WardleyWriter.Write(document, output);

	public override WardleyLayout Layout(WardleyDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

	public override void Render(WardleyDocument document, WardleyLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
}

/// <summary>The layout of a Wardley map. It has no parts yet.</summary>
public sealed class WardleyLayout() : DiagramLayout(0, 0);
