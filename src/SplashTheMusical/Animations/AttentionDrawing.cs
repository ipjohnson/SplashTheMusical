using System.Globalization;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Animations;

/// <summary>
/// Where an element is drawn, in the root's coordinates: <see cref="Box"/>, all of it, which a group outlines and a
/// close focus moves the view in on, and <see cref="Anchor"/>, the part a callout's leader and a reason's line
/// meet, which is the whole box of a node, a participant's top box, or a point on an edge or a message.
/// <see cref="Foot"/> is a second part a leader must not cross, such as a participant's bottom box. <see cref="End"/> is
/// the part a close focus moves in on instead when what runs to the element is lit too, such as a participant's card
/// beside its message. <see cref="Beside"/> is what the element has next to its anchor, such as the text at a bar's end,
/// which a leader that runs over it starts after. With <see cref="Under"/>, the element is a column that runs down from its
/// anchor to its foot, as a journey's task runs from its face to its texts: a callout stands under the diagram, with its
/// leader from the foot, a note under the diagram is as wide as the feet, and a group's outline is close to its members.
/// <see cref="Turn"/> is the height under the element where the leader turns to a callout at the right instead, because
/// something else stands under the element.
/// </summary>
internal readonly struct AttentionPlace(
	ShapeBounds box,
	ShapeBounds anchor,
	ShapeBounds? foot = null,
	ShapeBounds? end = null,
	ShapeBounds? beside = null,
	bool under = false,
	double? turn = null)
{
	public bool Under { get; } = under;

	public double? Turn { get; } = turn;

	public ShapeBounds Box { get; } = box;

	public ShapeBounds Anchor { get; } = anchor;

	public ShapeBounds? Foot { get; } = foot;

	public ShapeBounds? End { get; } = end;

	public ShapeBounds? Beside { get; } = beside;
}

/// <summary>
/// The view's transform from a time on: a point <c>p</c> of the diagram is drawn at
/// <c>(<see cref="X"/>, <see cref="Y"/>) + <see cref="Scale"/> · p</c>, in the root's view box.
/// <see cref="Ease"/> is the ease of the change from the key before.
/// </summary>
internal readonly struct ViewKey(TimeSpan at, double x, double y, double scale, AnimationEase ease)
{
	public TimeSpan At { get; init; } = at;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Scale { get; } = scale;

	public AnimationEase Ease { get; init; } = ease;

	public bool AtRest => X == 0 && Y == 0 && Scale == 1;
}

/// <summary>
/// Places and draws what the attention actions draw beside the diagram, each in a layer of its overlay's id and, in the
/// stylesheet output, a group of its animated class: a callout's text in a box clear of the diagram with a leader to
/// its element, a group's dashed outline with its label, a reason's dashed curve with an arrowhead and its text beside
/// the bend, and a note's bracket beside its span of messages with its text. It also gives the view's transform for a close focus. Every place comes from the layout and the
/// measurer alone, so each output draws them alike.
/// </summary>
/// <param name="all">
/// Whether every overlay is drawn, for an output that plays the animation. Otherwise only those that show at the end of
/// the cycle are.
/// </param>
/// <param name="texts">The boxes of the texts that no target names and a leader keeps off where it can, such as a chart's labels.</param>
/// <param name="room">How far the overlays on the elements reach past the diagram's box.</param>
internal sealed class AttentionDrawing
{
	public const double FontSize = 12;
	private const double LineHeight = 15;
	private const double WrapWidth = 160;
	private const double PadX = 8;
	private const double PadY = 5;
	private const double Clearance = 20;
	private const double StackGap = 6;
	private const double GroupPadding = 10;
	private const double ColumnPadding = 4;
	private const double PillHeight = 18;
	private const double PillPadding = 7;
	private const double ArrowLength = 9;
	private const double BracketDepth = 6;
	private const double BracketGap = 6;
	private const double ViewPadding = 24;
	private const double MaxZoom = 3;
	private const double Edge = 2;

	/// <summary>How long the view takes to move, or less when the focus changes again sooner.</summary>
	public static readonly TimeSpan ViewMove = TimeSpan.FromMilliseconds(400);

	private readonly AnimationStates _states;
	private readonly AnimationRoles _roles;
	private readonly string _fontFamily;
	private readonly bool _all;
	private readonly Dictionary<string, IPlaced> _placed = new(StringComparer.Ordinal);

	public AttentionDrawing(
		AnimationStates states,
		AnimationScope scope,
		Func<AnimationElement, AttentionPlace?> places,
		SvgViewBox diagram,
		AnimationRoles roles,
		ITextMeasurer measurer,
		string fontFamily,
		bool all,
		IReadOnlyList<ShapeBounds> texts,
		(double Top, double Right, double Bottom, double Left) room)
	{
		_states = states;
		_roles = roles;
		_fontFamily = fontFamily;
		_all = all;
		var (top, right, bottom, left) = room;
		var clear = new ShapeBounds(diagram.X - left, diagram.Y - top, diagram.X + diagram.Width + right, diagram.Y + diagram.Height + bottom);
		var cache = new Dictionary<AnimationElement, AttentionPlace?>();
		AttentionPlace? Place(AnimationElement element)
		{
			if (!cache.TryGetValue(element, out var place))
			{
				cache[element] = place = places(element);
			}

			return place;
		}

		var obstacles = new List<(AnimationElement Element, ShapeBounds Box)>();
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind is AnimationElementKind.Node or AnimationElementKind.Participant && Place(element.Element) is { } place)
			{
				obstacles.Add((element.Element, place.Anchor));
				if (place.Foot is { } foot)
				{
					obstacles.Add((element.Element, foot));
				}
			}
		}

		foreach (var text in texts)
		{
			obstacles.Add((new AnimationElement("", AnimationElementKind.Overlay), text));
		}

		var extent = new ShapeBounds(diagram.X, diagram.Y, diagram.X + diagram.Width, diagram.Y + diagram.Height);
		var duration = states.Lowered.Duration;
		var callouts = new List<(ShapeBounds Box, List<(TimeSpan From, TimeSpan To)> Shown)>();
		foreach (var overlay in states.Overlays)
		{
			IPlaced? placed = overlay.Kind switch
			{
				StateOverlayKind.Callout when Place(overlay.Owner) is { } place =>
					PlaceCallout(overlay, place, clear, obstacles, callouts, Shown(overlay, duration), measurer),
				StateOverlayKind.Group => PlaceGroup(overlay, Place, measurer),
				StateOverlayKind.Because when Place(overlay.Members[0]) is { } from && Place(overlay.Members[1]) is { } to =>
					PlaceBecause(overlay, from, to, clear, obstacles, measurer),
				StateOverlayKind.Note when scope.NotesBelow => PlaceNoteBelow(overlay, Place, clear, callouts, Shown(overlay, duration), measurer),
				StateOverlayKind.Note => PlaceNote(overlay, Place, clear, callouts, Shown(overlay, duration), measurer),
				_ => null,
			};
			if (placed is not null)
			{
				_placed[overlay.Id] = placed;
				extent = extent.Union(placed.Bounds());
			}
		}

		Margin = (
			Math.Max(top, Whole(diagram.Y - extent.MinY)),
			Math.Max(right, Whole(extent.MaxX - (diagram.X + diagram.Width))),
			Math.Max(bottom, Whole(extent.MaxY - (diagram.Y + diagram.Height))),
			Math.Max(left, Whole(diagram.X - extent.MinX)));
		var (marginTop, marginRight, marginBottom, marginLeft) = Margin;
		var root = new SvgViewBox(diagram.X - marginLeft, diagram.Y - marginTop, diagram.Width + marginLeft + marginRight, diagram.Height + marginTop + marginBottom);
		View = ViewKeys(states.Focus, root, Place, Beside, duration);
	}

	// The extents of the overlays placed beside the diagram that show at some time in the span, which a close focus keeps in view.
	private ShapeBounds Beside(TimeSpan from, TimeSpan to)
	{
		var box = ShapeBounds.None;
		foreach (var overlay in _states.Overlays)
		{
			if (_placed.TryGetValue(overlay.Id, out var placed) && Overlaps(Shown(overlay, _states.Lowered.Duration), [(from, to)]))
			{
				box = box.Union(placed.Bounds());
			}
		}

		return box;
	}

	/// <summary>How far the root's size and view box grow past the diagram's box, for the state overlays and for these.</summary>
	public (double Top, double Right, double Bottom, double Left) Margin { get; }

	/// <summary>The view's keys, the first at 0, or none when no close focus moves it.</summary>
	public IReadOnlyList<ViewKey> View { get; }

	/// <summary>The stylesheet output's animation, whose classes go on a group around each overlay, or <c>null</c>.</summary>
	public AnimationStylesheet? Sheet { get; set; }

	/// <summary>Whether anything is drawn beside the diagram or the view moves.</summary>
	public static bool Draws(AnimationStates states)
	{
		if (states.MovesView)
		{
			return true;
		}

		foreach (var overlay in states.Overlays)
		{
			if (!overlay.OnElement)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Writes every placed overlay, in the order of the overlays, in the root's coordinates.</summary>
	public void Write(SvgWriter svg)
	{
		foreach (var overlay in _states.Overlays)
		{
			if (!_placed.TryGetValue(overlay.Id, out var placed) || !(_all || overlay.ShownAtEnd))
			{
				continue;
			}

			svg.BeginLayer(overlay.Id);
			var classes = Sheet?.ClassOf(overlay.Id);
			AnimationStylesheet.StartGroup(svg, classes);
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, overlay.Kind switch
			{
				StateOverlayKind.Callout => "stm-attention stm-attention-callout",
				StateOverlayKind.Group => "stm-attention stm-attention-group",
				StateOverlayKind.Note => "stm-attention stm-attention-note",
				_ => "stm-attention stm-attention-because",
			});
			var paint = _roles.Of(overlay.Role);
			var line = overlay.Role is null ? _roles.Border : paint.Color;
			switch (placed)
			{
				case PlacedCallout callout:
					WriteCallout(svg, callout, paint, line);
					break;
				case PlacedGroup group:
					WriteGroup(svg, group, paint, line);
					break;
				case PlacedBecause because:
					WriteBecause(svg, because, paint, line);
					break;
				case PlacedNote note:
					WriteNote(svg, note, paint, line);
					break;
				case PlacedNoteBelow note:
					WriteNoteBelow(svg, note, paint, line);
					break;
			}

			svg.EndElement();
			AnimationStylesheet.EndGroup(svg, classes is not null);
			svg.EndLayer();
		}
	}

	private interface IPlaced
	{
		ShapeBounds Bounds();
	}

	private sealed class PlacedCallout(ShapeBounds extent, ShapeBounds box, IReadOnlyList<string> lines, ShapePoint start, ShapePoint end, double? turn) : IPlaced
	{
		public ShapeBounds Extent { get; } = extent;

		public ShapeBounds Box { get; } = box;

		public IReadOnlyList<string> Lines { get; } = lines;

		public ShapePoint Start { get; } = start;

		public ShapePoint End { get; } = end;

		public double? Turn { get; } = turn;

		public ShapeBounds Bounds() => Extent;
	}

	private sealed class PlacedGroup(ShapeBounds extent, ShapeBounds outline, ShapeBounds? label, string text) : IPlaced
	{
		public ShapeBounds Extent { get; } = extent;

		public ShapeBounds Outline { get; } = outline;

		public ShapeBounds? Label { get; } = label;

		public string Text { get; } = text;

		public ShapeBounds Bounds() => Extent;
	}

	private sealed class PlacedNote(ShapeBounds extent, double x, double top, double bottom, ShapeBounds label, string text) : IPlaced
	{
		public ShapeBounds Extent { get; } = extent;

		public double X { get; } = x;

		public double Top { get; } = top;

		public double Bottom { get; } = bottom;

		public ShapeBounds Label { get; } = label;

		public string Text { get; } = text;

		public ShapeBounds Bounds() => Extent;
	}

	private sealed class PlacedNoteBelow(ShapeBounds extent, double y, double left, double right, ShapeBounds label, string text) : IPlaced
	{
		public ShapeBounds Extent { get; } = extent;

		public double Y { get; } = y;

		public double Left { get; } = left;

		public double Right { get; } = right;

		public ShapeBounds Label { get; } = label;

		public string Text { get; } = text;

		public ShapeBounds Bounds() => Extent;
	}

	private sealed class PlacedBecause(ShapeBounds extent, ShapePoint from, ShapePoint control, ShapePoint to, ShapePoint wing1, ShapePoint wing2,
		ShapeBounds? label, string text) : IPlaced
	{
		public ShapeBounds Extent { get; } = extent;

		public ShapePoint From { get; } = from;

		public ShapePoint Control { get; } = control;

		public ShapePoint To { get; } = to;

		public ShapePoint Wing1 { get; } = wing1;

		public ShapePoint Wing2 { get; } = wing2;

		public ShapeBounds? Label { get; } = label;

		public string Text { get; } = text;

		public ShapeBounds Bounds() => Extent;
	}

	private enum Side
	{
		Right,
		Left,
		Above,
		Below,
	}

	/// <summary>
	/// A callout on the first side whose leader crosses no other node, right, left, above or below, or else on the side whose
	/// leader crosses fewest, moved along its side past the callouts already placed that show at the same time. A column's
	/// callout is under it, or at the right when <see cref="AttentionPlace.Turn"/> says so.
	/// </summary>
	private IPlaced PlaceCallout(
		StateOverlay overlay,
		AttentionPlace place,
		ShapeBounds clear,
		List<(AnimationElement Element, ShapeBounds Box)> obstacles,
		List<(ShapeBounds Box, List<(TimeSpan From, TimeSpan To)> Shown)> callouts,
		List<(TimeSpan From, TimeSpan To)> shown,
		ITextMeasurer measurer)
	{
		var lines = Wrap(overlay.Text, measurer);
		var widest = TextWidth(lines[0], measurer);
		for (var i = 1; i < lines.Count; i++)
		{
			var lineWidth = TextWidth(lines[i], measurer);
			if (lineWidth > widest)
			{
				widest = lineWidth;
			}
		}

		var width = widest + (2 * PadX);
		var height = (lines.Count * LineHeight) + (2 * PadY);
		var anchor = place.Anchor;
		if (place.Under)
		{
			var foot = new ShapePoint(CenterX(anchor), place.Box.MaxY);
			var beside = Stack(
				place.Turn is { } level ? Rect(clear.MaxX + Clearance, level - (height / 2), width, height) : Rect(foot.X - (width / 2), clear.MaxY + Clearance, width, height),
				place.Turn.HasValue ? Side.Right : Side.Below,
				shown,
				callouts);
			var tip = place.Turn.HasValue ? new ShapePoint(beside.MinX, CenterY(beside)) : new ShapePoint(CenterX(beside), beside.MinY);
			callouts.Add((beside, shown));
			return new PlacedCallout(Grow(beside.Add(foot.X, foot.Y), Edge), beside, lines, foot, tip, place.Turn);
		}

		(ShapeBounds Box, ShapePoint Start, ShapePoint End, int Crossings)? best = null;
		foreach (var side in (Side[])[Side.Right, Side.Left, Side.Above, Side.Below])
		{
			var box = side switch
			{
				Side.Right => Rect(clear.MaxX + Clearance, CenterY(anchor) - (height / 2), width, height),
				Side.Left => Rect(clear.MinX - Clearance - width, CenterY(anchor) - (height / 2), width, height),
				Side.Above => Rect(CenterX(anchor) - (width / 2), clear.MinY - Clearance - height, width, height),
				_ => Rect(CenterX(anchor) - (width / 2), clear.MaxY + Clearance, width, height),
			};
			box = Stack(box, side, shown, callouts);
			var from = Past(anchor, place.Beside, side);
			var (start, end) = side switch
			{
				Side.Right => (new ShapePoint(from.MaxX, CenterY(anchor)), new ShapePoint(box.MinX, CenterY(box))),
				Side.Left => (new ShapePoint(from.MinX, CenterY(anchor)), new ShapePoint(box.MaxX, CenterY(box))),
				Side.Above => (new ShapePoint(CenterX(anchor), from.MinY), new ShapePoint(CenterX(box), box.MaxY)),
				_ => (new ShapePoint(CenterX(anchor), from.MaxY), new ShapePoint(CenterX(box), box.MinY)),
			};
			var crossings = 0;
			foreach (var (element, obstacle) in obstacles)
			{
				if (element != overlay.Owner && Crosses(start, end, obstacle))
				{
					crossings++;
				}
			}

			if (best is null || crossings < best.Value.Crossings)
			{
				best = (box, start, end, crossings);
			}

			if (crossings == 0)
			{
				break;
			}
		}

		var (chosen, leaves, arrives, _) = best!.Value;
		callouts.Add((chosen, shown));
		var extent = chosen.Add(leaves.X, leaves.Y).Add(arrives.X, arrives.Y);
		return new PlacedCallout(Grow(extent, Edge), chosen, lines, leaves, arrives, null);
	}

	/// <summary>The anchor, with what stands beside it when a leader that leaves it on <paramref name="side"/> runs over that.</summary>
	private static ShapeBounds Past(ShapeBounds anchor, ShapeBounds? beside, Side side)
	{
		if (beside is not { } box)
		{
			return anchor;
		}

		var (x, y) = (CenterX(anchor), CenterY(anchor));
		var over = side is Side.Above or Side.Below ? box.MinX <= x && box.MaxX >= x : box.MinY <= y && box.MaxY >= y;
		return over ? anchor.Union(Grow(box, 2)) : anchor;
	}

	// Moves the box along its side until it overlaps no callout that shows at the same time.
	private static ShapeBounds Stack(ShapeBounds box, Side side, List<(TimeSpan From, TimeSpan To)> shown, List<(ShapeBounds Box, List<(TimeSpan From, TimeSpan To)> Shown)> callouts)
	{
		for (var pass = 0; pass <= callouts.Count; pass++)
		{
			var moved = false;
			foreach (var (other, times) in callouts)
			{
				if (!Overlaps(shown, times) || !Intersects(Grow(box, StackGap / 2), Grow(other, StackGap / 2)))
				{
					continue;
				}

				box = side is Side.Right or Side.Left
					? Rect(box.MinX, other.MaxY + StackGap, box.Width, box.Height)
					: Rect(other.MaxX + StackGap, box.MinY, box.Width, box.Height);
				moved = true;
			}

			if (!moved)
			{
				break;
			}
		}

		return box;
	}

	/// <summary>An outline around the boxes of the group's members, with its label on a pill across its top left.</summary>
	private IPlaced? PlaceGroup(StateOverlay overlay, Func<AnimationElement, AttentionPlace?> places, ITextMeasurer measurer)
	{
		var box = ShapeBounds.None;
		var padding = GroupPadding;
		foreach (var member in overlay.Members)
		{
			if (places(member) is { } place)
			{
				box = box.Union(place.Box);
				padding = place.Under ? ColumnPadding : padding;
			}
		}

		if (box.IsEmpty)
		{
			return null;
		}

		var outline = Grow(box, padding);
		ShapeBounds? label = null;
		var extent = outline;
		if (overlay.Text.Length > 0)
		{
			var width = TextWidth(overlay.Text, measurer) + (2 * PillPadding);
			label = Rect(outline.MinX + GroupPadding, outline.MinY - (PillHeight / 2), width, PillHeight);
			extent = extent.Union(label.Value);
		}

		return new PlacedGroup(Grow(extent, Edge), outline, label, overlay.Text);
	}

	/// <summary>
	/// A bracket under the diagram from the left of its span's boxes to their right, its ticks towards the diagram, with
	/// its text on a pill under its middle, moved down past the callouts and notes already placed that show at the same
	/// time and that it would overlap. A timeline's periods and a journey's tasks run across the diagram, so their notes
	/// go under it.
	/// </summary>
	private IPlaced? PlaceNoteBelow(
		StateOverlay overlay,
		Func<AnimationElement, AttentionPlace?> places,
		ShapeBounds clear,
		List<(ShapeBounds Box, List<(TimeSpan From, TimeSpan To)> Shown)> beside,
		List<(TimeSpan From, TimeSpan To)> shown,
		ITextMeasurer measurer)
	{
		var span = ShapeBounds.None;
		foreach (var member in overlay.Members)
		{
			if (places(member) is { } place)
			{
				span = span.Union(place.Under ? place.Foot ?? place.Box : place.Box);
			}
		}

		if (span.IsEmpty)
		{
			return null;
		}

		var pill = TextWidth(overlay.Text, measurer) + (2 * PillPadding);
		var middle = CenterX(span);
		var height = BracketDepth + BracketGap + PillHeight;
		var box = new ShapeBounds(Math.Min(span.MinX, middle - (pill / 2)), clear.MaxY + Clearance, Math.Max(span.MaxX, middle + (pill / 2)), clear.MaxY + Clearance + height);
		for (var pass = 0; pass <= beside.Count; pass++)
		{
			var moved = false;
			foreach (var (other, times) in beside)
			{
				if (Overlaps(shown, times) && Intersects(Grow(box, StackGap / 2), Grow(other, StackGap / 2)))
				{
					box = Rect(box.MinX, other.MaxY + StackGap, box.Width, box.Height);
					moved = true;
				}
			}

			if (!moved)
			{
				break;
			}
		}

		beside.Add((box, shown));
		var label = Rect(middle - (pill / 2), box.MinY + BracketDepth + BracketGap, pill, PillHeight);
		return new PlacedNoteBelow(Grow(box, Edge), box.MinY, span.MinX, span.MaxX, label, overlay.Text);
	}

	/// <summary>
	/// A bracket right of the diagram from the top of its span's boxes to their bottom, its ticks towards the diagram, with
	/// its text on a pill right of it, moved right past the callouts and notes already placed that show at the same time
	/// and that it would overlap.
	/// </summary>
	private IPlaced? PlaceNote(
		StateOverlay overlay,
		Func<AnimationElement, AttentionPlace?> places,
		ShapeBounds clear,
		List<(ShapeBounds Box, List<(TimeSpan From, TimeSpan To)> Shown)> beside,
		List<(TimeSpan From, TimeSpan To)> shown,
		ITextMeasurer measurer)
	{
		var span = ShapeBounds.None;
		foreach (var member in overlay.Members)
		{
			if (places(member) is { } place)
			{
				span = span.Union(place.Box);
			}
		}

		if (span.IsEmpty)
		{
			return null;
		}

		var width = BracketDepth + BracketGap + TextWidth(overlay.Text, measurer) + (2 * PillPadding);
		var middle = CenterY(span);
		var box = new ShapeBounds(clear.MaxX + Clearance, Math.Min(span.MinY, middle - (PillHeight / 2)), clear.MaxX + Clearance + width, Math.Max(span.MaxY, middle + (PillHeight / 2)));
		for (var pass = 0; pass <= beside.Count; pass++)
		{
			var moved = false;
			foreach (var (other, times) in beside)
			{
				if (Overlaps(shown, times) && Intersects(Grow(box, StackGap / 2), Grow(other, StackGap / 2)))
				{
					box = Rect(other.MaxX + StackGap, box.MinY, box.Width, box.Height);
					moved = true;
				}
			}

			if (!moved)
			{
				break;
			}
		}

		beside.Add((box, shown));
		var label = Rect(box.MinX + BracketDepth + BracketGap, middle - (PillHeight / 2), box.Width - BracketDepth - BracketGap, PillHeight);
		return new PlacedNote(Grow(box, Edge), box.MinX, span.MinY, span.MaxY, label, overlay.Text);
	}

	/// <summary>
	/// A quadratic curve from the edge of the cause's box to the edge of the effect's, the reason on a pill beside the
	/// bend and an arrowhead at the effect. It bends away from the diagram's centre first, then towards it, each time
	/// more, and takes the first bend whose curve and reason cover no other node, or else the one that covers fewest.
	/// </summary>
	private IPlaced? PlaceBecause(
		StateOverlay overlay,
		AttentionPlace cause,
		AttentionPlace effect,
		ShapeBounds diagram,
		List<(AnimationElement Element, ShapeBounds Box)> obstacles,
		ITextMeasurer measurer)
	{
		var a = cause.Anchor;
		var b = effect.Anchor;
		var (ax, ay) = (CenterX(a), CenterY(a));
		var (bx, by) = (CenterX(b), CenterY(b));
		var length = Math.Sqrt(((bx - ax) * (bx - ax)) + ((by - ay) * (by - ay)));
		if (!(length > 1))
		{
			return null;
		}

		var (ux, uy) = ((bx - ax) / length, (by - ay) / length);
		var (nx, ny) = (-uy, ux);
		var from = Exit(a, ax, ay, ux, uy);
		var to = Exit(b, bx, by, -ux, -uy);
		var chord = Math.Sqrt(((to.X - from.X) * (to.X - from.X)) + ((to.Y - from.Y) * (to.Y - from.Y)));
		var least = Math.Max(24, 0.3 * chord);
		var (mx, my) = ((from.X + to.X) / 2, (from.Y + to.Y) / 2);
		var labelWidth = overlay.Text.Length > 0 ? TextWidth(overlay.Text, measurer) + (2 * PillPadding) : 0;
		var outward = (((mx - CenterX(diagram)) * nx) + ((my - CenterY(diagram)) * ny)) >= 0 ? 1.0 : -1.0;
		PlacedBecause? best = null;
		var fewest = int.MaxValue;
		var bends = new List<(double Sign, double Bend)>(6);
		foreach (var f in (double[])[1.0, 1.8, 2.6])
		{
			bends.Add((outward, least * f));
			bends.Add((-outward, least * f));
		}

		foreach (var (sign, bend) in bends)
		{
			var control = (X: mx + (sign * 2 * bend * nx), Y: my + (sign * 2 * bend * ny));
			var (px, py) = (mx + (sign * bend * nx), my + (sign * bend * ny));
			ShapeBounds? label = null;
			if (labelWidth > 0)
			{
				var away = (Math.Abs(nx) * labelWidth / 2) + (Math.Abs(ny) * PillHeight / 2) + 4;
				var (lx, ly) = (px + (sign * away * nx), py + (sign * away * ny));
				label = Rect(lx - (labelWidth / 2), ly - (PillHeight / 2), labelWidth, PillHeight);
			}

			var hits = 0;
			foreach (var (element, box) in obstacles)
			{
				if (element == overlay.Members[0] || element == overlay.Members[1])
				{
					continue;
				}

				if (label is { } pill && Intersects(pill, box))
				{
					hits++;
				}

				for (var i = 1; i < 8; i++)
				{
					var t = i / 8.0;
					var x = ((1 - t) * (1 - t) * from.X) + (2 * (1 - t) * t * control.X) + (t * t * to.X);
					var y = ((1 - t) * (1 - t) * from.Y) + (2 * (1 - t) * t * control.Y) + (t * t * to.Y);
					if (x > box.MinX && x < box.MaxX && y > box.MinY && y < box.MaxY)
					{
						hits++;
						break;
					}
				}
			}

			if (hits < fewest)
			{
				var (tx, ty) = (to.X - control.X, to.Y - control.Y);
				var tangent = Math.Sqrt((tx * tx) + (ty * ty));
				(tx, ty) = tangent > 0 ? (tx / tangent, ty / tangent) : (ux, uy);
				var (baseX, baseY) = (to.X - (ArrowLength * tx), to.Y - (ArrowLength * ty));
				var wing1 = new ShapePoint(baseX - (ArrowLength / 2 * ty), baseY + (ArrowLength / 2 * tx));
				var wing2 = new ShapePoint(baseX + (ArrowLength / 2 * ty), baseY - (ArrowLength / 2 * tx));
				var extent = ShapeBounds.Of([new(from.X, from.Y), new(control.X, control.Y), new(to.X, to.Y), wing1, wing2]);
				if (label is { } shownLabel)
				{
					extent = extent.Union(shownLabel);
				}

				best = new PlacedBecause(Grow(extent, Edge), new ShapePoint(from.X, from.Y), new ShapePoint(control.X, control.Y), new ShapePoint(to.X, to.Y), wing1, wing2, label, overlay.Text);
				fewest = hits;
			}

			if (hits == 0)
			{
				break;
			}
		}

		return best;
	}

	private void WriteCallout(SvgWriter svg, PlacedCallout callout, RolePaint paint, string line)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, callout.Turn is { } turn
			? $"M{callout.Start.X},{callout.Start.Y}L{callout.Start.X},{turn}L{callout.End.X - Clearance},{turn}L{callout.End.X},{callout.End.Y}"
			: $"M{callout.Start.X},{callout.Start.Y}L{callout.End.X},{callout.End.Y}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 1.5);
		svg.EndElement();
		svg.StartElement("circle");
		svg.WriteAttribute(SvgName.Class, "stm-attention-anchor");
		svg.WriteAttribute("cx", callout.Start.X);
		svg.WriteAttribute("cy", callout.Start.Y);
		svg.WriteAttribute("r", 3);
		svg.WriteAttribute(SvgName.Fill, line);
		svg.EndElement();
		var box = callout.Box;
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, box.MinX);
		svg.WriteAttribute(SvgName.Y, box.MinY);
		svg.WriteAttribute(SvgName.Width, box.Width);
		svg.WriteAttribute(SvgName.Height, box.Height);
		svg.WriteAttribute("rx", 4);
		svg.WriteAttribute("ry", 4);
		svg.WriteAttribute(SvgName.Fill, paint.Color);
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 1);
		svg.EndElement();
		for (var i = 0; i < callout.Lines.Count; i++)
		{
			WriteText(svg, callout.Lines[i], CenterX(box), box.MinY + PadY + (LineHeight * (i + 0.5)), paint.On);
		}
	}

	private void WriteGroup(SvgWriter svg, PlacedGroup group, RolePaint paint, string line)
	{
		var outline = group.Outline;
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, outline.MinX);
		svg.WriteAttribute(SvgName.Y, outline.MinY);
		svg.WriteAttribute(SvgName.Width, outline.Width);
		svg.WriteAttribute(SvgName.Height, outline.Height);
		svg.WriteAttribute("rx", 8);
		svg.WriteAttribute("ry", 8);
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 2);
		svg.WriteAttribute("stroke-dasharray", "6 4");
		svg.EndElement();
		if (group.Label is { } label)
		{
			WritePill(svg, label, group.Text, paint, line);
		}
	}

	private void WriteBecause(SvgWriter svg, PlacedBecause because, RolePaint paint, string line)
	{
		var (from, control, to) = (because.From, because.Control, because.To);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{from.X},{from.Y}Q{control.X},{control.Y} {to.X},{to.Y}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 2);
		svg.WriteAttribute("stroke-dasharray", "6 4");
		svg.EndElement();
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{to.X},{to.Y}L{because.Wing1.X},{because.Wing1.Y}L{because.Wing2.X},{because.Wing2.Y}Z");
		svg.WriteAttribute(SvgName.Fill, line);
		svg.WriteAttribute(SvgName.Stroke, "none");
		svg.EndElement();
		if (because.Label is { } label)
		{
			WritePill(svg, label, because.Text, paint, line);
		}
	}

	private void WriteNoteBelow(SvgWriter svg, PlacedNoteBelow note, RolePaint paint, string line)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{note.Left},{note.Y}V{note.Y + BracketDepth}H{note.Right}V{note.Y}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 1.5);
		svg.EndElement();
		WritePill(svg, note.Label, note.Text, paint, line);
	}

	private void WriteNote(SvgWriter svg, PlacedNote note, RolePaint paint, string line)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{note.X},{note.Top}H{note.X + BracketDepth}V{note.Bottom}H{note.X}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 1.5);
		svg.EndElement();
		WritePill(svg, note.Label, note.Text, paint, line);
	}

	private void WritePill(SvgWriter svg, ShapeBounds pill, string text, RolePaint paint, string line)
	{
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, pill.MinX);
		svg.WriteAttribute(SvgName.Y, pill.MinY);
		svg.WriteAttribute(SvgName.Width, pill.Width);
		svg.WriteAttribute(SvgName.Height, pill.Height);
		svg.WriteAttribute("rx", PillHeight / 2);
		svg.WriteAttribute("ry", PillHeight / 2);
		svg.WriteAttribute(SvgName.Fill, paint.Color);
		svg.WriteAttribute(SvgName.Stroke, line);
		svg.WriteAttribute("stroke-width", 1);
		svg.EndElement();
		WriteText(svg, text, CenterX(pill), CenterY(pill), paint.On);
	}

	private void WriteText(SvgWriter svg, string text, double x, double y, string fill)
	{
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.X, x);
		svg.WriteAttribute(SvgName.Y, y);
		svg.WriteAttribute(SvgName.TextAnchor, "middle");
		svg.WriteAttribute("dominant-baseline", "central");
		svg.WriteAttribute(SvgName.FontSize, FontSize);
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.WriteText(text);
		svg.EndElement();
	}

	/// <summary>The text in lines of at most <see cref="WrapWidth"/>, broken between words. A longer word keeps a line of its own.</summary>
	private List<string> Wrap(string text, ITextMeasurer measurer)
	{
		var lines = new List<string>();
		var current = "";
		foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
		{
			var joined = current.Length == 0 ? word : current + " " + word;
			if (current.Length > 0 && TextWidth(joined, measurer) > WrapWidth)
			{
				lines.Add(current);
				current = word;
			}
			else
			{
				current = joined;
			}
		}

		lines.Add(current);
		return lines;
	}

	private double TextWidth(string text, ITextMeasurer measurer) => measurer.Measure(text, new FontSpec(_fontFamily, FontSize)).Width;

	/// <summary>
	/// The view's keys: at each change of the focus, the transform that fits the lit elements' boxes, and what is drawn
	/// beside the diagram while the focus holds, into the root's view box when the focus is close, else the whole
	/// diagram, eased over <see cref="ViewMove"/>.
	/// </summary>
	private static List<ViewKey> ViewKeys(
		IReadOnlyList<FocusChange> focus,
		SvgViewBox root,
		Func<AnimationElement, AttentionPlace?> places,
		Func<TimeSpan, TimeSpan, ShapeBounds> beside,
		TimeSpan duration)
	{
		var close = false;
		foreach (var change in focus)
		{
			close |= change.Close;
		}

		if (!close)
		{
			return [];
		}

		var keys = new List<ViewKey>();
		for (var i = 0; i < focus.Count; i++)
		{
			var until = i + 1 < focus.Count ? focus[i + 1].At : TimeSpan.MaxValue;
			var (x, y, scale) = focus[i].Close ? Fit(focus[i].Lit, beside(focus[i].At, until), root, places) : (0, 0, 1);
			if (i == 0)
			{
				keys.Add(new ViewKey(TimeSpan.Zero, x, y, scale, AnimationEase.Linear));
				continue;
			}

			var last = keys[^1];
			if (last.X == x && last.Y == y && last.Scale == scale)
			{
				continue;
			}

			var at = focus[i].At;
			var limit = i + 1 < focus.Count ? focus[i + 1].At : duration;
			var end = at + ViewMove < limit ? at + ViewMove : limit;
			if (end <= at)
			{
				continue;
			}

			if (last.At < at)
			{
				keys.Add(last with { At = at, Ease = AnimationEase.Linear });
			}

			keys.Add(new ViewKey(end, x, y, scale, AnimationEase.EaseInOut));
		}

		return keys.Exists(k => !k.AtRest) ? keys : [];
	}

	/// <summary>The transform that shows the elements' boxes with a padding as large as the root's view box allows, kept inside the diagram.</summary>
	private static (double X, double Y, double Scale) Fit(IReadOnlyList<AnimationElement> lit, ShapeBounds beside, SvgViewBox root, Func<AnimationElement, AttentionPlace?> places)
	{
		var placed = new List<AttentionPlace>(lit.Count);
		var ends = false;
		foreach (var element in lit)
		{
			if (places(element) is { } place)
			{
				placed.Add(place);
				ends |= place.End is null;
			}
		}

		var box = beside;
		foreach (var place in placed)
		{
			box = box.Union(ends ? place.End ?? place.Box : place.Box);
		}

		if (box.IsEmpty)
		{
			return (0, 0, 1);
		}

		box = Grow(box, ViewPadding);
		var scale = Math.Min(MaxZoom, Math.Min(root.Width / box.Width, root.Height / box.Height));
		if (!(scale > 1.0001))
		{
			return (0, 0, 1);
		}

		scale = Math.Round(scale, 4);
		var (width, height) = (root.Width / scale, root.Height / scale);
		var left = Math.Clamp(CenterX(box) - (width / 2), root.X, root.X + root.Width - width);
		var top = Math.Clamp(CenterY(box) - (height / 2), root.Y, root.Y + root.Height - height);
		return (Math.Round(root.X - (scale * left), 3), Math.Round(root.Y - (scale * top), 3), scale);
	}

	/// <summary>The times the overlay shows, each from just after its start until its end.</summary>
	private static List<(TimeSpan From, TimeSpan To)> Shown(StateOverlay overlay, TimeSpan duration)
	{
		var spans = new List<(TimeSpan, TimeSpan)>();
		TimeSpan? from = overlay.Initial ? TimeSpan.Zero : null;
		foreach (var (at, shown) in overlay.Changes)
		{
			if (shown)
			{
				from = at;
			}
			else if (from is { } start)
			{
				spans.Add((start, at));
				from = null;
			}
		}

		if (from is { } open)
		{
			spans.Add((open, TimeSpan.MaxValue));
		}

		return spans;
	}

	private static bool Overlaps(List<(TimeSpan From, TimeSpan To)> a, List<(TimeSpan From, TimeSpan To)> b) =>
		a.Exists(x => b.Exists(y => x.From < y.To && y.From < x.To));

	/// <summary>Where a ray from the box's centre along (ux, uy) leaves the box.</summary>
	private static (double X, double Y) Exit(ShapeBounds box, double cx, double cy, double ux, double uy)
	{
		var tx = Math.Abs(ux) > 1e-9 ? (box.Width / 2) / Math.Abs(ux) : double.PositiveInfinity;
		var ty = Math.Abs(uy) > 1e-9 ? (box.Height / 2) / Math.Abs(uy) : double.PositiveInfinity;
		var t = Math.Min(tx, ty);
		return double.IsFinite(t) ? (cx + (t * ux), cy + (t * uy)) : (cx, cy);
	}

	/// <summary>Whether the segment passes through the inside of the box, its edges left out.</summary>
	private static bool Crosses(ShapePoint a, ShapePoint b, ShapeBounds box)
	{
		var inner = Grow(box, -1);
		if (inner.IsEmpty)
		{
			return false;
		}

		// Liang–Barsky: clip the segment's parameter to each slab of the box.
		double low = 0, high = 1;
		var (dx, dy) = (b.X - a.X, b.Y - a.Y);
		return Clip(-dx, a.X - inner.MinX) && Clip(dx, inner.MaxX - a.X) && Clip(-dy, a.Y - inner.MinY) && Clip(dy, inner.MaxY - a.Y) && low < high;

		bool Clip(double p, double q)
		{
			if (p == 0)
			{
				return q >= 0;
			}

			var r = q / p;
			if (p < 0)
			{
				low = Math.Max(low, r);
			}
			else
			{
				high = Math.Min(high, r);
			}

			return low <= high;
		}
	}

	// A margin in whole units, so the root's size has no rounding noise, and none below a hundredth.
	private static double Whole(double margin) => margin < 0.01 ? 0 : Math.Ceiling(margin);

	private static bool Intersects(ShapeBounds a, ShapeBounds b) => a.MinX < b.MaxX && b.MinX < a.MaxX && a.MinY < b.MaxY && b.MinY < a.MaxY;

	private static ShapeBounds Rect(double x, double y, double width, double height) => new(x, y, x + width, y + height);

	private static ShapeBounds Grow(ShapeBounds box, double by) => new(box.MinX - by, box.MinY - by, box.MaxX + by, box.MaxY + by);

	private static double CenterX(ShapeBounds box) => (box.MinX + box.MaxX) / 2;

	private static double CenterY(ShapeBounds box) => (box.MinY + box.MaxY) / 2;

	/// <summary>
	/// The name of a group, a reason or a note in the manifest: the group's label or the note's text, or the members'
	/// labels, or "cause → effect".
	/// </summary>
	internal static string Name(AnimationScope scope, StateOverlay overlay)
	{
		if (overlay.Kind is StateOverlayKind.Group or StateOverlayKind.Note && overlay.Text.Length > 0)
		{
			return overlay.Text;
		}

		var labels = new string[overlay.Members.Count];
		for (var i = 0; i < labels.Length; i++)
		{
			var member = overlay.Members[i];
			labels[i] = member.Id;
			foreach (var element in scope.Elements)
			{
				if (element.Element == member)
				{
					labels[i] = element.Label;
					break;
				}
			}
		}

		return string.Join(overlay.Kind == StateOverlayKind.Group ? ", " : " → ", labels);
	}
}
