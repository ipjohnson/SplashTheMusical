using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The user journey of <c>packages/mermaid/src/diagrams/user-journey</c>: the detector <c>/^\s*journey/</c> of
/// <c>journeyDetector.ts</c>, the parser of <see cref="JourneyParser"/> and the writer of <see cref="JourneyWriter"/>.
/// The layout and the renderer draw nothing yet.
/// </summary>
public sealed class JourneyModule : DiagramModule<JourneyDocument, JourneyLayout>
{
	public override string DiagramType => "journey";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("journey", StringComparison.Ordinal);

	public override JourneyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return JourneyParser.Parse(source, context);
	}

	public override void Write(JourneyDocument document, StringBuilder output) => JourneyWriter.Write(document, output);

	public override JourneyLayout Layout(JourneyDocument document, DiagramRenderContext context) => new();

	public override void Render(JourneyDocument document, JourneyLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a user journey. It has no parts yet.</summary>
public sealed class JourneyLayout() : DiagramLayout(0, 0);
