using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The gantt chart of <c>packages/mermaid/src/diagrams/gantt</c>: the detector <c>/^\s*gantt/</c> of
/// <c>ganttDetector.ts</c>, the parser of <see cref="GanttParser"/>, the writer of <see cref="GanttWriter"/> and the
/// dates of <see cref="GanttDb"/>. The layout and the renderer draw nothing yet.
/// </summary>
public sealed class GanttModule : DiagramModule<GanttDocument, GanttLayout>
{
	public override string DiagramType => "gantt";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gantt", StringComparison.Ordinal);

	public override GanttDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GanttParser.Parse(source, context);
	}

	public override void Write(GanttDocument document, StringBuilder output) => GanttWriter.Write(document, output);

	/// <summary>
	/// Refuses a chart whose dates the db cannot resolve, which <c>ganttRenderer.js</c>'s call of <c>getTasks</c> throws
	/// on: a start that is no date, a one-item task with no task before it, data of more than three items, and an end
	/// that the excludes move on for more than 10,000 days. None of them depends on the day the chart is drawn on, so
	/// the dates are resolved against the epoch.
	/// </summary>
	public override GanttLayout Layout(GanttDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		_ = GanttDb.ResolveOrRefuse(document, 0);
		return new();
	}

	public override void Render(GanttDocument document, GanttLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a gantt chart. It has no parts yet.</summary>
public sealed class GanttLayout() : DiagramLayout(0, 0);
