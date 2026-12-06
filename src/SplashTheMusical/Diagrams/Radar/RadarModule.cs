using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The radar chart of <c>packages/mermaid/src/diagrams/radar</c>: the detector <c>/^\s*radar-beta/</c> of
/// <c>detector.ts</c>, the parser of <see cref="RadarParser"/> and the writer of <see cref="RadarWriter"/>. It does not
/// draw yet, so its layout and its renderer throw <see cref="NotSupportedException"/>.
/// </summary>
public sealed class RadarModule : DiagramModule<RadarDocument, RadarLayout>
{
	public override string DiagramType => "radar";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("radar-beta", StringComparison.Ordinal);

	public override RadarDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return RadarParser.Parse(source, context);
	}

	public override void Write(RadarDocument document, StringBuilder output) => RadarWriter.Write(document, output);

	public override RadarLayout Layout(RadarDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

	public override void Render(RadarDocument document, RadarLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
}

/// <summary>The layout of a radar chart. It has no parts yet.</summary>
public sealed class RadarLayout() : DiagramLayout(0, 0);
