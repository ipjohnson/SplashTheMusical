using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The layout of a timeline, as <c>draw</c> in <c>timelineRenderer.ts</c> places it for <c>LR</c> and in
/// <c>timelineRendererVertical.ts</c> for <c>TD</c>: the nodes of the sections, periods and events, the lines between
/// them, the title and the axis, in the order mermaid.js appends them, in the viewBox <c>setupGraphViewbox</c> gives
/// their box.
/// </summary>
public sealed class TimelineLayout : DiagramLayout
{
	internal TimelineLayout(double width, double? height, SvgViewBox? viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The nodes and lines in the order the SVG draws them.</summary>
	internal IReadOnlyList<TimelinePart> Parts { get; init; } = [];

	/// <summary>Whether the arrowhead <c>marker</c> is written, which only the <c>LR</c> lines name.</summary>
	internal bool HasMarker { get; init; }

	/// <summary>The stops of the <c>linearGradient</c> the <c>neo</c> look strokes with, or <c>null</c> for none.</summary>
	internal (string Start, string Stop)? Gradient { get; init; }

	/// <summary>
	/// The flood colour and opacity of the drop shadow a redux theme's <c>neo</c> look filters nodes with, or
	/// <c>null</c> for none.
	/// </summary>
	internal (string Color, string Opacity)? DropShadow { get; init; }

	/// <summary>The title's <c>text</c>, or <c>null</c> when the diagram has none.</summary>
	internal TimelineTitle? Title { get; init; }

	/// <summary>The index of the part the title is drawn before, or the number of parts when it is drawn last.</summary>
	internal int TitleAt { get; init; }

	/// <summary>The nodes, in the order the SVG draws them.</summary>
	internal List<TimelineNode> Nodes
	{
		get
		{
			var nodes = new List<TimelineNode>();
			foreach (var part in Parts)
			{
				if (part is TimelineNode node)
				{
					nodes.Add(node);
				}
			}

			return nodes;
		}
	}
}

/// <summary>A part of the drawing.</summary>
internal abstract class TimelinePart
{
	/// <summary>
	/// The animation id of the period or section the part belongs to, <c>period:&lt;n&gt;</c> or <c>section:&lt;n&gt;</c>,
	/// or <c>null</c> for the axis. A period's events and lines belong to it.
	/// </summary>
	public string? Owner { get; set; }
}

/// <summary>What a node draws: a section, a period or an event.</summary>
internal enum TimelineNodeKind
{
	Section,
	Period,
	Event,
}

/// <summary>
/// <c>drawNode</c>'s <c>g.timeline-node</c> in its wrapper <c>g</c>: the background path, the line under it unless the
/// theme is a redux theme, and the wrapped text.
/// </summary>
internal sealed class TimelineNode : TimelinePart
{
	public required TimelineNodeKind Kind { get; init; }

	/// <summary>The text of the db, which names the node's box.</summary>
	public required string Label { get; init; }

	/// <summary>The class of the wrapper <c>g</c>: <c>taskWrapper</c>, <c>eventWrapper</c> or none for a section.</summary>
	public string? WrapperClass { get; init; }

	public required double X { get; set; }

	public required double Y { get; init; }

	/// <summary>The section of the node's classes: its colour's number modulo <c>THEME_COLOR_LIMIT</c>, less 1.</summary>
	public required string Section { get; init; }

	/// <summary>The number of the background path's id, counted over every node of the diagram.</summary>
	public required int Number { get; init; }

	public required double Width { get; init; }

	public required double Height { get; init; }

	/// <summary>Whether the background has square corners and no line under it, as a redux theme draws it.</summary>
	public bool Square { get; init; }

	/// <summary>Whether the node carries <c>data-look="neo"</c>.</summary>
	public bool Neo { get; init; }

	/// <summary>The translate of the text's <c>g</c> within the node.</summary>
	public required double TextX { get; init; }

	public required double TextY { get; init; }

	public required TimelineText Text { get; init; }
}

/// <summary>A <c>line</c> in a <c>g.lineWrapper</c>: a dashed line from a period or to an event, or the axis.</summary>
internal sealed class TimelineLine : TimelinePart
{
	public required double X1 { get; init; }

	public required double Y1 { get; set; }

	public required double X2 { get; init; }

	public required double Y2 { get; set; }

	public required double StrokeWidth { get; init; }

	/// <summary>Whether the line has <c>stroke-dasharray="5,5"</c>.</summary>
	public bool Dashed { get; init; }

	/// <summary>Whether the line ends in the arrowhead.</summary>
	public bool Arrow { get; init; }
}

/// <summary>The title's <c>text</c>, at <c>font-size: 4ex</c> in bold, written as the pixels it comes to.</summary>
internal sealed class TimelineTitle(string text, double x, double y, double fontSize, double left, double top, double right, double bottom)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double FontSize { get; } = fontSize;

	public double Left { get; } = left;

	public double Top { get; } = top;

	public double Right { get; } = right;

	public double Bottom { get; } = bottom;
}
