using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The gantt chart of <c>packages/mermaid/src/diagrams/gantt</c>: the detector <c>/^\s*gantt/</c> of
/// <c>ganttDetector.ts</c>, the parser of <see cref="GanttParser"/>, the writer of <see cref="GanttWriter"/> and the
/// dates of <see cref="GanttDb"/>, the layout of <see cref="GanttLayoutStep"/> and the renderer of <see cref="GanttRenderer"/>.
/// </summary>
public sealed class GanttModule : DiagramModule<GanttDocument, GanttLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer, ISweptRenderer
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static GanttModule Instance { get; } = new();

	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => GanttAnimation.Scope((GanttDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => GanttAnimation.Order((GanttDocument)document, scope);

	string IAnimationOrder.Auto(MermaidDocument document, AnimationScope scope) => "walk";

	/// <remarks>A task has its bar's fill and border, as its classes give them in the theme. A section has neither.</remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		Bar((GanttLayout)layout, element) is { } bar
			? new(GanttAnimation.Fill(bar.Task, context.Config), GanttAnimation.Stroke(bar.Task, context.Config), null)
			: default;

	/// <remarks>A task is its bar, and a section its title.</remarks>
	AttentionPlace? IAnimatedRenderer.Place(DiagramLayout layout, AnimationElement element)
	{
		var gantt = (GanttLayout)layout;
		if (Bar(gantt, element) is { } bar)
		{
			var box = new ShapeBounds(bar.X, bar.Y, bar.X + bar.Width, bar.Y + bar.Height);
			return new AttentionPlace(box, box);
		}

		if (GanttRenderer.SectionTitle(gantt, element.Id) is { } title)
		{
			var box = new ShapeBounds(title.Box.X, title.Box.Y, title.Box.X + title.Box.Width, title.Box.Y + title.Box.Height);
			return new AttentionPlace(box, box);
		}

		return null;
	}

	SweepGeometry ISweptRenderer.Sweep(DiagramLayout layout, DiagramRenderContext context)
	{
		var gantt = (GanttLayout)layout;
		var bars = new Dictionary<string, SweepBar>(StringComparer.Ordinal);
		foreach (var bar in gantt.Drawing.Bars)
		{
			if (bar.Task.Id is { } id && bar.Task.StartTime is { } start)
			{
				var end = bar.Task.RenderEndTime ?? bar.Task.EndTime ?? start;
				bars.TryAdd(id, new SweepBar(bar.X, bar.Y, bar.Width, bar.Height, start, end, !bar.Task.Milestone && !bar.Task.Vert, GanttAnimation.Fill(bar.Task, context.Config)));
			}
		}

		var time = gantt.Time;
		return time is null
			? new SweepGeometry(_ => 0, 0, 0, bars)
			: new SweepGeometry(time.X, time.Top, time.Bottom, bars);
	}

	private static GanttBar? Bar(GanttLayout layout, AnimationElement element)
	{
		if (element.Kind != AnimationElementKind.Node)
		{
			return null;
		}

		foreach (var bar in layout.Drawing.Bars)
		{
			if (bar.Task.Id == element.Id)
			{
				return bar;
			}
		}

		return null;
	}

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

	public override void Render(GanttDocument document, GanttLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		GanttRenderer.Render(layout, svg, context.Animation, context.States, context.Messages);
	}
}
