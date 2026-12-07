using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The event modeling diagram of <c>packages/mermaid/src/diagrams/eventmodeling</c>: the detector
/// <c>/^\s*eventmodeling/</c>, the parser of <see cref="EventModelingParser"/> and the writer of
/// <see cref="EventModelingWriter"/>, the layout of <see cref="EventModelingLayoutStep"/>, which ports the db's
/// <c>getState</c>, the renderer of <see cref="EventModelingRenderer"/> and the styles of
/// <see cref="EventModelingStyles"/>. The layout refuses the diagrams whose data text mermaid.js's measuring refuses,
/// as <see cref="EventModelingText"/> says.
/// </summary>
public sealed class EventModelingModule : DiagramModule<EventModelingDocument, EventModelingLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => EventModelingStyles.Rules(config);

	public override string DiagramType => "eventmodeling";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("eventmodeling", StringComparison.Ordinal);

	public override EventModelingDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return EventModelingParser.Parse(source, context);
	}

	public override void Write(EventModelingDocument document, StringBuilder output) => EventModelingWriter.Write(document, output);

	public override EventModelingLayout Layout(EventModelingDocument document, DiagramRenderContext context) => EventModelingLayoutStep.Run(document, context);

	public override void Render(EventModelingDocument document, EventModelingLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		EventModelingRenderer.Render(layout, svg, context.Checkpoint);
	}
}
