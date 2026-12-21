using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// What an animation names on an event modeling diagram: each frame as a node, by its name, such as <c>01</c>, or its
/// entity's name, such as <c>AddItem</c>; each lane as a group, by its label, such as <c>Events</c>; and each relation
/// the diagram draws as an edge from its source frame to its target frame. A lane whose label an earlier lane has takes
/// <c> (2)</c> and on.
/// </summary>
internal static class EventModelingAnimation
{
	private static ScopeWords Words => new("frame", "relation", "frame, lane or relation");

	/// <summary>The id of the <paramref name="number"/>th relation the diagram draws, from 1.</summary>
	public static string RelationId(int number) => "relation-" + number.ToString(CultureInfo.InvariantCulture);

	/// <summary>The id of each lane, by the lanes' order from the top: its label, with <c> (2)</c> and on after a label an earlier lane has.</summary>
	public static List<string> LaneIds(List<EventModelingLane> lanes)
	{
		var taken = new HashSet<string>(StringComparer.Ordinal);
		var ids = new List<string>(lanes.Count);
		foreach (var lane in lanes)
		{
			ids.Add(LaneId(taken, lane.Label));
		}

		return ids;
	}

	/// <summary>The id of each lane drawing, as <see cref="LaneIds(List{EventModelingLane})"/> gives the lanes'.</summary>
	public static List<string> DrawingLaneIds(IReadOnlyList<EventModelingLaneDrawing> lanes)
	{
		var taken = new HashSet<string>(StringComparer.Ordinal);
		var ids = new List<string>(lanes.Count);
		foreach (var lane in lanes)
		{
			ids.Add(LaneId(taken, lane.Label));
		}

		return ids;
	}

	private static string LaneId(HashSet<string> taken, string label)
	{
		var id = label;
		for (var n = 2; !taken.Add(id); n++)
		{
			id = $"{label} ({n})";
		}

		return id;
	}

	/// <summary>The frames in source order, then the lanes from the top, each with its frames as members, then the relations.</summary>
	public static AnimationScope Scope(EventModelingDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var state = EventModelingState.Of(document);
		var frames = document.Frames;
		var elements = new List<ScopeElement>();
		foreach (var frame in frames)
		{
			elements.Add(new ScopeElement(new AnimationElement(frame.Name, AnimationElementKind.Node), frame.Name, frame.EntityIdentifier, null, null, []));
		}

		var laneIds = LaneIds(state.Lanes);
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		for (var i = 0; i < state.Lanes.Count; i++)
		{
			var lane = state.Lanes[i];
			var id = laneIds[i];
			elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Group), id, lane.Label, null, null, []));
			var members = new List<string>();
			for (var f = 0; f < frames.Count; f++)
			{
				if (state.BoxLanes[f] == lane.Index)
				{
					members.Add(frames[f].Name);
				}
			}

			children[id] = members;
		}

		for (var i = 0; i < state.Relations.Count; i++)
		{
			var relation = state.Relations[i];
			elements.Add(new ScopeElement(new AnimationElement(RelationId(i + 1), AnimationElementKind.Edge), null, "", frames[relation.Source].Name, frames[relation.Target].Name, []));
		}

		return AnimationScope.Graph("event modeling diagram", elements, children, Words);
	}

	/// <summary>
	/// Each frame a position, in source order, the order the diagram places them from the left. A frame comes with the
	/// relations into it, and a lane with its first frame.
	/// </summary>
	public static AnimationOrder Order(AnimationScope scope)
	{
		var edges = OfKind(scope, AnimationElementKind.Edge);
		var laneOf = new Dictionary<string, ScopeElement>(StringComparer.Ordinal);
		foreach (var lane in OfKind(scope, AnimationElementKind.Group))
		{
			foreach (var member in scope.Children.GetValueOrDefault(lane.Element.Id) ?? [])
			{
				laneOf[member] = lane;
			}
		}

		var shown = new HashSet<string>(StringComparer.Ordinal);
		var positions = new List<IReadOnlyList<ScopeElement>>();
		foreach (var frame in OfKind(scope, AnimationElementKind.Node))
		{
			var position = new List<ScopeElement> { frame };
			if (laneOf.TryGetValue(frame.Element.Id, out var lane) && shown.Add(lane.Element.Id))
			{
				position.Add(lane);
			}

			foreach (var edge in edges)
			{
				if (edge.To == frame.Element.Id)
				{
					position.Add(edge);
				}
			}

			positions.Add(position);
		}

		return new AnimationOrder(positions, edges);
	}

	private static List<ScopeElement> OfKind(AnimationScope scope, AnimationElementKind kind)
	{
		var found = new List<ScopeElement>();
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == kind)
			{
				found.Add(element);
			}
		}

		return found;
	}

	/// <summary>A relation's line with its stroke, a frame's box with its paint, and a lane's rect with its paint.</summary>
	public static AnimationTarget Target(EventModelingLayout layout, AnimationElement element)
	{
		switch (element.Kind)
		{
			case AnimationElementKind.Edge when Relation(layout, element.Id) is { } relation:
				return new(null, layout.RelationStroke, PathData(relation));
			case AnimationElementKind.Node when Box(layout, element.Id) is { } box:
				return new(box.Fill, box.Stroke, null);
			case AnimationElementKind.Group:
				return new(layout.LaneFill, layout.LaneStroke, null);
			default:
				return default;
		}
	}

	/// <summary>
	/// Where an element is drawn: a frame's box, a lane's rect, anchored at its label, and a relation's line, anchored at
	/// its middle.
	/// </summary>
	public static AttentionPlace? Place(EventModelingLayout layout, AnimationElement element)
	{
		switch (element.Kind)
		{
			case AnimationElementKind.Edge when Relation(layout, element.Id) is { } relation:
				var (x, y) = ((relation.X1 + relation.X2) / 2, (relation.Y1 + relation.Y2) / 2);
				var line = new ShapeBounds(Math.Min(relation.X1, relation.X2), Math.Min(relation.Y1, relation.Y2), Math.Max(relation.X1, relation.X2), Math.Max(relation.Y1, relation.Y2));
				return new AttentionPlace(line, new ShapeBounds(x, y, x, y));
			case AnimationElementKind.Node when Box(layout, element.Id) is { } box:
				var bounds = Bounds(box);
				return new AttentionPlace(bounds, bounds);
			case AnimationElementKind.Group:
				var ids = DrawingLaneIds(layout.Lanes);
				var index = ids.IndexOf(element.Id);
				if (index < 0)
				{
					return null;
				}

				var lane = layout.Lanes[index];
				return new AttentionPlace(new ShapeBounds(0, lane.Y, layout.LaneWidth, lane.Y + lane.Height), new ShapeBounds(0, lane.Y, layout.LaneWidth, lane.Y + LabelBand));
			default:
				return null;
		}
	}

	/// <summary>The path of a relation's line as a travel runs along it.</summary>
	public static string PathData(EventModelingRelationDrawing relation) =>
		$"M {N(relation.X1)} {N(relation.Y1)} L {N(relation.X2)} {N(relation.Y2)}";

	public static ShapeBounds Bounds(EventModelingBoxDrawing box) => new(box.X, box.Y, box.X + box.Width, box.Y + box.Height);

	/// <summary>The height of a lane's top band, where its label is drawn 30 below its top.</summary>
	private const double LabelBand = 40;

	private static EventModelingRelationDrawing? Relation(EventModelingLayout layout, string id)
	{
		for (var i = 0; i < layout.Relations.Count; i++)
		{
			if (RelationId(i + 1) == id)
			{
				return layout.Relations[i];
			}
		}

		return null;
	}

	private static EventModelingBoxDrawing? Box(EventModelingLayout layout, string name)
	{
		foreach (var box in layout.Boxes)
		{
			if (box.Name == name)
			{
				return box;
			}
		}

		return null;
	}

	private static string N(double value) => JsNumber.ToString(value);
}
