using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// The kanban diagram of <c>packages/mermaid/src/diagrams/kanban</c>: the detector <c>/^\s*kanban/</c> of
/// <c>detector.ts</c>, the parser of <see cref="KanbanParser"/> and the writer of <see cref="KanbanWriter"/>. The
/// layout and the renderer draw nothing yet.
/// </summary>
public sealed class KanbanModule : DiagramModule<KanbanDocument, KanbanLayout>
{
	public override string DiagramType => "kanban";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("kanban", StringComparison.Ordinal);

	public override KanbanDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return KanbanParser.Parse(source, context);
	}

	public override void Write(KanbanDocument document, StringBuilder output) => KanbanWriter.Write(document, output);

	/// <summary>Fails where <c>getSection</c> fails, on a node after one indented less than the first node.</summary>
	public override KanbanLayout Layout(KanbanDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		_ = KanbanData.From(document);
		return new KanbanLayout();
	}

	public override void Render(KanbanDocument document, KanbanLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a kanban diagram. It has no parts yet.</summary>
public sealed class KanbanLayout() : DiagramLayout(0, 0);
