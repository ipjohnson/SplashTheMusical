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
internal sealed record EventModelingLaneDrawing(int Index, string Label, double Y, double Height);

/// <summary>
/// A frame's <c>g.em-box</c>: a <c>rect</c> at <see cref="X"/> and <see cref="Y"/> with the entity type's colours, and
/// the lines of its HTML text as SVG text.
/// </summary>
/// <param name="Index">The frame's index in <see cref="EventModelingDocument.Frames"/>.</param>
/// <param name="Name">The frame's name, its animation id.</param>
internal sealed record EventModelingBoxDrawing(
	int Index,
	string Name,
	double X,
	double Y,
	double Width,
	double Height,
	string? Fill,
	string? Stroke,
	IReadOnlyList<EventModelingTextLine> Lines);

/// <summary>
/// A line of a box's text: the bold name, centred on <see cref="X"/>, or a line of the data, starting at
/// <see cref="X"/>. <see cref="Y"/> is the alphabetic baseline.
/// </summary>
internal readonly record struct EventModelingTextLine(string Text, double X, double Y, bool Bold);

/// <summary>A relation's <c>path.em-relation</c>, a line from the source box to the target box, by the frames' indexes.</summary>
internal readonly record struct EventModelingRelationDrawing(int Source, int Target, double X1, double Y1, double X2, double Y2);
