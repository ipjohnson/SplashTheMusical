
namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>A swimlane of the db's state: its index, which orders the lanes from the top, and its label.</summary>
internal sealed class EventModelingLane(int index, string label)
{
	public int Index { get; } = index;

	public string Label { get; } = label;
}

/// <summary>A relation of the db's state, from the box of one frame to the box of another, by their indexes in <see cref="EventModelingDocument.Frames"/>.</summary>
internal readonly struct EventModelingRelation(int source, int target)
{
	public int Source { get; } = source;

	public int Target { get; } = target;
}

/// <summary>
/// The lanes and relations <c>getState</c> in the eventmodeling <c>db.ts</c> gives a document, without the boxes'
/// sizes and places. Each frame is a box in the lane its entity type and namespace pick. A frame with sources has a
/// relation from each frame it names that comes no later in the list, in the list's order. A time frame without
/// sources, other than the first frame, has a relation from the nearest frame before it in another lane.
/// </summary>
internal sealed class EventModelingState
{
	private EventModelingState(List<EventModelingLane> lanes, int[] boxLanes, List<EventModelingRelation> relations)
	{
		Lanes = lanes;
		BoxLanes = boxLanes;
		Relations = relations;
	}

	/// <summary>The lanes by index, as <c>sortedSwimlanesArray</c> orders them.</summary>
	public List<EventModelingLane> Lanes { get; }

	/// <summary>The index of each frame's lane, by the frame's index.</summary>
	public int[] BoxLanes { get; }

	/// <summary>The relations in the order <c>getState</c> adds them.</summary>
	public List<EventModelingRelation> Relations { get; }

	public static EventModelingState Of(EventModelingDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var frames = document.Frames;
		var lanes = new SortedDictionary<int, EventModelingLane>();
		var boxLanes = new int[frames.Count];
		var relations = new List<EventModelingRelation>();
		for (var i = 0; i < frames.Count; i++)
		{
			var frame = frames[i];
			var (index, label) = LaneOf(frame, lanes);
			lanes.TryAdd(index, new EventModelingLane(index, label));
			boxLanes[i] = index;
			if (frame.SourceFrames.Count > 0)
			{
				// The db filters the frames by the names the sources give, so a source comes in the frames' order, once.
				for (var source = 0; source <= i; source++)
				{
					if (frame.SourceFrames.Contains(frames[source].Name))
					{
						relations.Add(new EventModelingRelation(source, i));
					}
				}
			}
			else if (i > 0 && frame.Kind == EventModelingFrameKind.TimeFrame)
			{
				for (var source = i - 1; source >= 0; source--)
				{
					if (boxLanes[source] != index)
					{
						relations.Add(new EventModelingRelation(source, i));
						break;
					}
				}
			}
		}

		return new EventModelingState([.. lanes.Values], boxLanes, relations);
	}

	/// <summary>
	/// <c>calculateSwimlaneProps</c>: the lane of the frame's entity type, or a new lane of its range when the entity
	/// identifier has a namespace. The db never stores a lane's namespace, so its lookup of a lane by namespace finds
	/// none, and each namespaced frame takes the next index of its range.
	/// </summary>
	private static (int Index, string Label) LaneOf(EventModelingFrame frame, SortedDictionary<int, EventModelingLane> lanes)
	{
		var namespaceName = Namespace(frame.EntityIdentifier);
		var (start, label, prefix) = frame.EntityType switch
		{
			EventModelingEntityType.Ui or EventModelingEntityType.Pcr or EventModelingEntityType.Processor => (0, "UI/Automation", "UI/A: "),
			EventModelingEntityType.Rmo or EventModelingEntityType.ReadModel or EventModelingEntityType.Cmd or EventModelingEntityType.Command => (100, "Command/Read Model", "C/RM: "),
			_ => (200, "Events", "Stream: "),
		};
		if (namespaceName is null)
		{
			return (start, label);
		}

		var next = start;
		foreach (var index in lanes.Keys)
		{
			if (index > start && index < start + 100)
			{
				next = Math.Max(next, index);
			}
		}

		return (next + 1, prefix + namespaceName);
	}

	/// <summary><c>extractNamespace</c>: the first part of an identifier of exactly two parts, or <c>null</c>.</summary>
	private static string? Namespace(string identifier)
	{
		var dot = identifier.IndexOf('.', StringComparison.Ordinal);
		return dot >= 0 && identifier.IndexOf('.', dot + 1) < 0 ? identifier[..dot] : null;
	}
}
