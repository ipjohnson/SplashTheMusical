using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// The gantt chart of <c>packages/mermaid/src/diagrams/gantt</c>: the detector <c>/^\s*gantt/</c> of
/// <c>ganttDetector.ts</c>, the parser of <see cref="GanttParser"/>, the writer of <see cref="GanttWriter"/> and the
/// dates of <see cref="GanttDb"/>, the layout of <see cref="GanttLayoutStep"/> and the renderer of <see cref="GanttRenderer"/>.
/// In a look that enhances the type, <see cref="GanttEnhancedLayoutStep"/> and <see cref="GanttEnhancedRenderer"/> draw it.
/// </summary>
public sealed class GanttModule : DiagramModule<GanttDocument, GanttLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static GanttModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => GanttAnimation.Scope((GanttDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => GanttAnimation.Order((GanttDocument)document, scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	/// <remarks>A task has its bar's fill and border, as its classes give them in the theme. A section has neither.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		((GanttLayout)layout).Enhanced is { } enhanced ? GanttAnimation.Target(enhanced, element)
			: Bar((GanttLayout)layout, element) is { } bar ? new(GanttAnimation.Fill(bar.Task, context.Config), GanttAnimation.Stroke(bar.Task, context.Config), null)
			: default;

	/// <remarks>A task is its bar, with its texts in the enhanced layout, and a section its title.</remarks>
	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element)
	{
		var gantt = (GanttLayout)layout;
		if (gantt.Enhanced is { } enhanced)
		{
			return GanttAnimation.Place(enhanced, element);
		}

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

	internal override SweepGeometry Sweep(DiagramLayout layout, DiagramRenderContext context)
	{
		var gantt = (GanttLayout)layout;
		if (gantt.Enhanced is { } enhanced)
		{
			return GanttAnimation.Sweep(enhanced);
		}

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

	/// <remarks>The texts of the enhanced layout fade with their task and move nowhere. mermaid.js's layout has no followers.</remarks>
	internal override (double X, double Y)? FollowerNudge(DiagramLayout layout) => ((GanttLayout)layout).Enhanced is null ? null : (0, 0);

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

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => GanttStyles.Rules(config);

	public override string DiagramType => "gantt";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("gantt", StringComparison.Ordinal);

	protected override GanttDocument? AsDocument(MermaidDocument document) => document as GanttDocument;

	protected override GanttLayout? AsLayout(DiagramLayout layout) => layout as GanttLayout;

	public override GanttDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return GanttParser.Parse(source, context);
	}

	public override void Write(GanttDocument document, StringBuilder output) => GanttWriter.Write(document, output);

	internal override bool DrawsFrame(DiagramRenderContext context) => context.Look.Enhances(DiagramType);

	/// <summary>
	/// Lays the chart out as <see cref="GanttLayoutStep"/> or <see cref="GanttEnhancedLayoutStep"/> does, with its dates resolved against
	/// <see cref="DiagramRenderContext.Now"/>. It refuses a chart whose dates the db cannot resolve, which
	/// <c>ganttRenderer.js</c>'s call of <c>getTasks</c> throws on: a start that is no date, a one-item task with no task
	/// before it, data of more than three items, and an end that the excludes move on for more than 10,000 days.
	/// </summary>
	public override GanttLayout Layout(GanttDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return DrawsFrame(context) ? GanttEnhancedLayoutStep.Run(document, context) : GanttLayoutStep.Run(document, context);
	}

	public override void Render(GanttDocument document, GanttLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			GanttEnhancedRenderer.Render(enhanced, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, new GanttPlayers(context.Animation, context.States, context.Messages, context.Scaled));
			return;
		}

		GanttRenderer.Render(layout, svg, context.Animation, context.States, context.Messages);
	}
}
