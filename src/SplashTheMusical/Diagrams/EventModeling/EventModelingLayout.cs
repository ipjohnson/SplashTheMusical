namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The layout of an event modeling diagram, as <c>getState</c> in the eventmodeling <c>db.ts</c> places it and
/// <c>draw</c> in <c>renderer.ts</c> draws it: the swimlanes, the frames' boxes and the relations, in a viewBox around
/// what is drawn and the config's padding.
/// </summary>
public sealed class EventModelingLayout : DiagramLayout
{
	internal EventModelingLayout(double width, double? height)
		: base(width, height)
	{
	}

	/// <summary>The lanes in <c>sortedSwimlanesArray</c>'s order, by index.</summary>
	internal IReadOnlyList<EventModelingLaneDrawing> Lanes { get; init; } = [];

	/// <summary>The width of every lane: the state's <c>maxR</c> and the swimlane padding.</summary>
	internal double LaneWidth { get; init; }

	/// <summary>The boxes, one per frame, in the frames' order.</summary>
	internal IReadOnlyList<EventModelingBoxDrawing> Boxes { get; init; } = [];

	/// <summary>The relations in the order <c>getState</c> adds them.</summary>
	internal IReadOnlyList<EventModelingRelationDrawing> Relations { get; init; } = [];

	/// <summary>The family of every text.</summary>
	internal string FontFamily { get; init; } = "";

	/// <summary>The id of the arrowhead's <c>marker</c>, <c>em-arrowhead-</c> and the SVG's id.</summary>
	internal string MarkerId { get; init; } = "";

	/// <summary>The arrowhead's <c>fill</c>, or <c>null</c> when the theme gives no paint the writer takes.</summary>
	internal string? ArrowheadFill { get; init; }

	/// <summary>The relations' <c>stroke</c>, or <c>null</c>.</summary>
	internal string? RelationStroke { get; init; }

	/// <summary>The lanes' <c>fill</c>, or <c>null</c>.</summary>
	internal string? LaneFill { get; init; }

	/// <summary>The lanes' <c>stroke</c>, or <c>null</c>.</summary>
	internal string? LaneStroke { get; init; }
}

/// <summary>A lane's <c>g.em-swimlane</c>: a <c>rect</c> from <see cref="Y"/>, <see cref="Height"/> high, and its bold label.</summary>
internal sealed class EventModelingLaneDrawing(int index, string label, double y, double height)
{
	public int Index { get; } = index;

	public string Label { get; } = label;

	public double Y { get; } = y;

	public double Height { get; } = height;
}

/// <summary>
/// A frame's <c>g.em-box</c>: a <c>rect</c> at <see cref="X"/> and <see cref="Y"/> with the entity type's colours, and
/// the lines of its HTML text as SVG text.
/// </summary>
internal sealed class EventModelingBoxDrawing(
	int index,
	string name,
	double x,
	double y,
	double width,
	double height,
	string? fill,
	string? stroke,
	IReadOnlyList<EventModelingTextLine> lines)
{
	/// <summary>The frame's index in <see cref="EventModelingDocument.Frames"/>.</summary>
	public int Index { get; } = index;

	/// <summary>The frame's name, its animation id.</summary>
	public string Name { get; } = name;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string? Fill { get; } = fill;

	public string? Stroke { get; } = stroke;

	public IReadOnlyList<EventModelingTextLine> Lines { get; } = lines;
}

/// <summary>
/// A line of a box's text: the bold name, centred on <see cref="X"/>, or a line of the data, starting at
/// <see cref="X"/>. <see cref="Y"/> is the alphabetic baseline.
/// </summary>
internal readonly struct EventModelingTextLine(string text, double x, double y, bool bold)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public bool Bold { get; } = bold;
}

/// <summary>A relation's <c>path.em-relation</c>, a line from the source box to the target box, by the frames' indexes.</summary>
internal readonly struct EventModelingRelationDrawing(int source, int target, double x1, double y1, double x2, double y2)
{
	public int Source { get; } = source;

	public int Target { get; } = target;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;
}
