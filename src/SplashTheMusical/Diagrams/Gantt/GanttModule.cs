using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The gantt chart of <c>packages/mermaid/src/diagrams/gantt</c>: the detector <c>/^\s*gantt/</c> of
/// <c>ganttDetector.ts</c>, the parser of <see cref="GanttParser"/>, the writer of <see cref="GanttWriter"/> and the
/// dates of <see cref="GanttDb"/>, the layout of <see cref="GanttLayoutStep"/> and the renderer of <see cref="GanttRenderer"/>.
/// </summary>
public sealed class GanttModule : DiagramModule<GanttDocument, GanttLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => GanttStyles.Rules(config);

	public override string DiagramType => "gantt";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gantt", StringComparison.Ordinal);

	public override GanttDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GanttParser.Parse(source, context);
	}

	public override void Write(GanttDocument document, StringBuilder output) => GanttWriter.Write(document, output);

	/// <summary>
	/// Lays the chart out as <see cref="GanttLayoutStep"/> does, with its dates resolved against
	/// <see cref="DiagramRenderContext.Now"/>. It refuses a chart whose dates the db cannot resolve, which
	/// <c>ganttRenderer.js</c>'s call of <c>getTasks</c> throws on: a start that is no date, a one-item task with no task
	/// before it, data of more than three items, and an end that the excludes move on for more than 10,000 days.
	/// </summary>
	public override GanttLayout Layout(GanttDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return GanttLayoutStep.Run(document, context);
	}

	public override void Render(GanttDocument document, GanttLayout layout, SvgWriter svg, DiagramRenderContext context) =>
		GanttRenderer.Render(layout, svg);
}
