using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The timeline of <c>packages/mermaid/src/diagrams/timeline</c>: the detector <c>/^\s*timeline/</c> of
/// <c>detector.ts</c>, the parser of <see cref="TimelineParser"/> and the writer of <see cref="TimelineWriter"/>. It
/// does not draw yet, so its layout and its renderer throw <see cref="NotSupportedException"/>.
/// </summary>
public sealed class TimelineModule : DiagramModule<TimelineDocument, TimelineLayout>
{
	public override string DiagramType => "timeline";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("timeline", StringComparison.Ordinal);

	public override TimelineDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return TimelineParser.Parse(source, context);
	}

	public override void Write(TimelineDocument document, StringBuilder output) => TimelineWriter.Write(document, output);

	public override TimelineLayout Layout(TimelineDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

	public override void Render(TimelineDocument document, TimelineLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
}

/// <summary>The layout of a timeline. It has no parts yet.</summary>
public sealed class TimelineLayout() : DiagramLayout(0, 0);
