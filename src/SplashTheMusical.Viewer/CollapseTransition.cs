namespace SplashTheMusical.Viewer;

/// <summary>
/// One node or group frame of a drawing that a viewer measured: its source id, whether it is an open group's frame, its
/// box in the diagram's units, and the point of its title that stays under the pointer, or <c>null</c> for the middle
/// of the box, where a node and a closed group have their label.
/// </summary>
public sealed record CollapsePart(string Id, bool IsGroup, ViewerRect Bounds, ViewerPoint? Title);

/// <summary>What a part does over a <see cref="CollapsePlan"/>.</summary>
public enum CollapseMotionKind
{
	/// <summary>The part is in both drawings, and moves and resizes from its old box to its new one.</summary>
	Move,

	/// <summary>The group that opened: its frame grows from the box of the node that stood for it.</summary>
	Grow,

	/// <summary>The part is in the new drawing alone, and fades in where it is.</summary>
	Appear,

	/// <summary>The part is in the old drawing alone, and fades out where it was, drawn over the new drawing.</summary>
	Leave,

	/// <summary>The group that closed: its old frame shrinks to the box of the node that stands for it, and fades out.</summary>
	Shrink,
}

/// <summary>
/// The motion of one part: from a box to a box, both in the new drawing's units, between two times in seconds from the
/// start of the transition.
/// </summary>
public sealed record CollapseMotion(string Id, CollapseMotionKind Kind, ViewerRect From, ViewerRect To, double Begin, double End);

/// <summary>
/// The motion from one drawing of a diagram to the next after a group opened or closed. <see cref="HeldFrom"/> is the
/// clicked part's title in the old drawing and <see cref="HeldTo"/> in the new one, so the camera
/// <see cref="Camera.Holding"/> gives keeps it under the pointer. <see cref="Opened"/> is the frame of the group that
/// opened, which <see cref="Camera.Reveal"/> brings into the viewer, or <c>null</c>.
/// </summary>
public sealed record CollapsePlan(IReadOnlyList<CollapseMotion> Motions, ViewerPoint HeldFrom, ViewerPoint HeldTo, ViewerRect? Opened);

/// <summary>Plans the motion of a click that opens or closes a group, within the budget of docs/viewers.md.</summary>
public static class CollapseTransition
{
	/// <summary>The seconds a transition lasts.</summary>
	public const double Duration = 0.3;

	/// <summary>The seconds after which what an opened group holds fades in, and its lines with it: the frame has grown some by then.</summary>
	public const double LateBegin = 0.09;

	/// <summary>The seconds by which what left with a closed group has faded out.</summary>
	public const double EarlyEnd = 0.15;

	/// <summary>The seconds after which the node of a closed group fades in, over its shrinking frame.</summary>
	public const double NodeBegin = 0.18;

	/// <summary>The units under which a part counts as not having moved.</summary>
	public const double Still = 0.5;

	/// <summary>
	/// The motions from the parts of the old drawing to those of the new one. <paramref name="anchor"/> is the id of the
	/// group that was clicked, or <c>null</c> when several changed at once, as with open all. Every old box is moved by
	/// the distance the anchor's title moved, so a part that kept its place beside the anchor has no motion. A part that
	/// moved less than <see cref="Still"/> has none either.
	/// </summary>
	public static CollapsePlan Plan(IReadOnlyList<CollapsePart> before, IReadOnlyList<CollapsePart> after, string? anchor)
	{
		var old = new Dictionary<string, CollapsePart>(StringComparer.Ordinal);
		for (var i = 0; i < before.Count; i++)
		{
			if (!old.ContainsKey(before[i].Id))
			{
				old[before[i].Id] = before[i];
			}
		}

		var next = new Dictionary<string, CollapsePart>(StringComparer.Ordinal);
		for (var i = 0; i < after.Count; i++)
		{
			if (!next.ContainsKey(after[i].Id))
			{
				next[after[i].Id] = after[i];
			}
		}

		CollapsePart? was = null;
		CollapsePart? now = null;
		if (anchor is not null && old.TryGetValue(anchor, out var a) && next.TryGetValue(anchor, out var b))
		{
			was = a;
			now = b;
		}

		var heldFrom = was is null ? new ViewerPoint(0, 0) : Held(was);
		var heldTo = now is null ? new ViewerPoint(0, 0) : Held(now);
		var dx = heldTo.X - heldFrom.X;
		var dy = heldTo.Y - heldFrom.Y;
		var opened = was is not null && now is not null && !was.IsGroup && now.IsGroup;
		var closed = was is not null && now is not null && was.IsGroup && !now.IsGroup;

		var motions = new List<CollapseMotion>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < after.Count; i++)
		{
			var part = after[i];
			if (!seen.Add(part.Id))
			{
				continue;
			}

			var same = old.TryGetValue(part.Id, out var earlier) && earlier.IsGroup == part.IsGroup;
			if (ReferenceEquals(part, now) && opened)
			{
				motions.Add(new CollapseMotion(part.Id, CollapseMotionKind.Grow, Shift(was!.Bounds, dx, dy), part.Bounds, 0, Duration));
			}
			else if (ReferenceEquals(part, now) && closed)
			{
				motions.Add(new CollapseMotion(part.Id, CollapseMotionKind.Appear, part.Bounds, part.Bounds, NodeBegin, Duration));
			}
			else if (same)
			{
				var from = Shift(earlier!.Bounds, dx, dy);
				if (Moved(from, part.Bounds))
				{
					motions.Add(new CollapseMotion(part.Id, CollapseMotionKind.Move, from, part.Bounds, 0, Duration));
				}
			}
			else
			{
				motions.Add(new CollapseMotion(part.Id, CollapseMotionKind.Appear, part.Bounds, part.Bounds, opened ? LateBegin : 0, Duration));
			}
		}

		seen.Clear();
		for (var i = 0; i < before.Count; i++)
		{
			var part = before[i];
			if (!seen.Add(part.Id) || (next.TryGetValue(part.Id, out var later) && later.IsGroup == part.IsGroup))
			{
				continue;
			}

			var from = Shift(part.Bounds, dx, dy);
			if (ReferenceEquals(part, was) && closed)
			{
				motions.Add(new CollapseMotion(part.Id, CollapseMotionKind.Shrink, from, now!.Bounds, 0, Duration));
			}
			else if (!(ReferenceEquals(part, was) && opened))
			{
				motions.Add(new CollapseMotion(part.Id, CollapseMotionKind.Leave, from, from, 0, closed ? EarlyEnd : Duration));
			}
		}

		return new CollapsePlan(motions, heldFrom, heldTo, opened ? now!.Bounds : null);
	}

	private static ViewerPoint Held(CollapsePart part) =>
		part.Title ?? new ViewerPoint(part.Bounds.X + Math.Max(part.Bounds.Width, 0) / 2, part.Bounds.Y + Math.Max(part.Bounds.Height, 0) / 2);

	private static ViewerRect Shift(ViewerRect box, double dx, double dy) => new(box.X + dx, box.Y + dy, box.Width, box.Height);

	private static bool Moved(ViewerRect from, ViewerRect to) =>
		Math.Abs(from.X - to.X) >= Still || Math.Abs(from.Y - to.Y) >= Still || Math.Abs(from.Width - to.Width) >= Still || Math.Abs(from.Height - to.Height) >= Still;
}
