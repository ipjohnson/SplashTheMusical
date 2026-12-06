using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The event modeling diagram of <c>packages/mermaid/src/diagrams/eventmodeling</c>: the detector
/// <c>/^\s*eventmodeling/</c>, the parser of <see cref="EventModelingParser"/> and the writer of
/// <see cref="EventModelingWriter"/>. The layout refuses the diagrams whose data text mermaid.js's measuring refuses,
/// as <see cref="EventModelingText"/> says, and the layout and the renderer draw nothing yet.
/// </summary>
public sealed class EventModelingModule : DiagramModule<EventModelingDocument, EventModelingLayout>
{
	public override string DiagramType => "eventmodeling";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("eventmodeling", StringComparison.Ordinal);

	public override EventModelingDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return EventModelingParser.Parse(source, context);
	}

	public override void Write(EventModelingDocument document, StringBuilder output) => EventModelingWriter.Write(document, output);

	public override EventModelingLayout Layout(EventModelingDocument document, DiagramRenderContext context)
	{
		if (EventModelingText.Refuses(document))
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, EventModelingText.Refusal, 0, 0));
		}

		return new();
	}

	public override void Render(EventModelingDocument document, EventModelingLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of an event modeling diagram. It has no parts yet.</summary>
public sealed class EventModelingLayout() : DiagramLayout(0, 0);
