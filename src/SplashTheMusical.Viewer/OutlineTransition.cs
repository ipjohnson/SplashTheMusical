namespace SplashTheMusical.Viewer;

/// <summary>What an <see cref="OutlineBand"/> does.</summary>
public enum OutlineBandKind
{
	/// <summary>Rows of the old drawing alone, which fade out where they were.</summary>
	Leave,

	/// <summary>Rows of the new drawing alone, which fade in where they are.</summary>
	Appear,

	/// <summary>Rows both drawings show, or the pager, which move from their old place to their new one. They are the new drawing's.</summary>
	Move,
}

/// <summary>
/// The motion of one band of an outline's drawing over an <see cref="OutlinePlan"/>: from a box to a box of the same size,
/// in the diagram's units, and from one opacity to another, between two times in seconds from the start of the transition.
/// Before <see cref="Begin"/> the band is at its start, and after <see cref="End"/> at its end. A
/// <see cref="OutlineBandKind.Leave"/> band is the part of the old drawing in <see cref="From"/>, and any other the part of
/// the new drawing in <see cref="To"/>.
/// </summary>
public sealed record OutlineBand(OutlineBandKind Kind, ViewerRect From, ViewerRect To, double FromOpacity, double ToOpacity, double Begin, double End);

/// <summary>
/// The motion from one drawing of an outline to the next after a row opened or closed. A viewer draws the frame's ground,
/// then the new drawing clipped to each box of <see cref="Still"/>, then the <see cref="Bands"/> in their order, each
/// clipped to its box, and the frame's outline over them. The ground and the outline go from <see cref="FromHeight"/> to
/// <see cref="ToHeight"/> over <see cref="OutlineTransition.Duration"/>, and nothing is drawn outside them.
/// </summary>
/// <param name="Still">The boxes of the new drawing that do not move, from the top down: first the crumbs, the head and the rows above the change.</param>
/// <param name="Bands">The bands that move, in the order they are drawn: those that leave, those that appear, and over them those that move.</param>
/// <param name="FromHeight">The height of the old drawing.</param>
/// <param name="ToHeight">The height of the new drawing.</param>
public sealed record OutlinePlan(IReadOnlyList<ViewerRect> Still, IReadOnlyList<OutlineBand> Bands, double FromHeight, double ToHeight);

/// <summary>Plans the motion of a row that opens or closes in place, within the budget of docs/viewers.md.</summary>
public static class OutlineTransition
{
	/// <summary>The seconds a transition lasts.</summary>
	public const double Duration = 0.25;

	/// <summary>The seconds by which the rows that leave have faded out, before the rows under them arrive.</summary>
	public const double LeaveEnd = 0.15;

	/// <summary>The seconds after which the rows that appear start to fade in, while the rows under them are already moving.</summary>
	public const double EnterBegin = 0.05;

	/// <summary>The width of the frame's outline, which the boxes lie inside.</summary>
	public const double Outline = 1;

	/// <summary>The units under which a row counts as not having moved.</summary>
	public const double Unmoved = 0.01;

	/// <summary>
	/// The motion from the drawing of <paramref name="before"/> to that of <paramref name="after"/>, which differ in the rows
	/// open in place. A row is in both when both show its trail, and a <c>…</c> row when both cut its branch. Rows that
	/// follow each other in both drawings and go the same way are one band. The plan of two drawings with another top or
	/// another page, which <see cref="DrillTransition.Plan"/> plans, and of a level that is not an outline has no bands.
	/// </summary>
	public static OutlinePlan Plan(DiagramLevel before, DiagramLevel after)
	{
		var still = new List<ViewerRect>();
		var width = Math.Max(after.Width - (2 * Outline), 0);
		if (before.Outline is not { } old || after.Outline is not { } next || before.Focus != after.Focus || before.Page != after.Page)
		{
			var height = HeightOf(after);
			still.Add(new ViewerRect(Outline, Outline, width, Math.Max(height - (2 * Outline), 0)));
			return new OutlinePlan(still, [], HeightOf(before), height);
		}

		var leave = new List<OutlineBand>();
		var appear = new List<OutlineBand>();
		var move = new List<OutlineBand>();
		var runs = new Runs(width, old.Height, next.Height, still, move);
		var headBottom = next.Head.Y + next.Head.Height;
		runs.Add(0, 0, headBottom);

		// A row keeps its place among the rows both drawings show, so each search goes on from the row found last.
		var from = 0;
		for (var i = 0; i < next.Rows.Count; i++)
		{
			var row = next.Rows[i];
			var found = Find(old.Rows, from, row);
			if (found < 0)
			{
				runs.End();
				var box = Band(row.Box.Y, row.Box.Height, width, next.Height);
				Join(appear, new OutlineBand(OutlineBandKind.Appear, box, box, 0, 1, EnterBegin, Duration));
				continue;
			}

			Leave(leave, old, from, found, width);
			from = found + 1;
			runs.Add(old.Rows[found].Box.Y, row.Box.Y, row.Box.Height);
		}

		Leave(leave, old, from, old.Rows.Count, width);

		// What is under the last row is the pager, which both drawings of a page have or neither has.
		var oldBottom = BottomOf(old);
		var nextBottom = BottomOf(next);
		if (next.Height - nextBottom > Unmoved && old.Height - oldBottom > Unmoved)
		{
			runs.Add(oldBottom, nextBottom, next.Height - nextBottom);
		}

		runs.End();
		var bands = new List<OutlineBand>(leave.Count + appear.Count + move.Count);
		bands.AddRange(leave);
		bands.AddRange(appear);
		bands.AddRange(move);
		return new OutlinePlan(still, bands, old.Height, next.Height);
	}

	private static double HeightOf(DiagramLevel level) => level.Outline?.Height ?? level.Height;

	private static double BottomOf(DiagramOutline outline)
	{
		var last = outline.Rows.Count > 0 ? outline.Rows[outline.Rows.Count - 1].Box : outline.Head;
		return last.Y + last.Height;
	}

	private static int Find(IReadOnlyList<DiagramOutlineRow> rows, int from, DiagramOutlineRow row)
	{
		for (var i = from; i < rows.Count; i++)
		{
			if (rows[i].Trail == row.Trail && (rows[i].Mark == DiagramOutlineMark.More) == (row.Mark == DiagramOutlineMark.More))
			{
				return i;
			}
		}

		return -1;
	}

	private static void Leave(List<OutlineBand> leave, DiagramOutline old, int from, int to, double width)
	{
		for (var i = from; i < to; i++)
		{
			var box = Band(old.Rows[i].Box.Y, old.Rows[i].Box.Height, width, old.Height);
			Join(leave, new OutlineBand(OutlineBandKind.Leave, box, box, 1, 0, 0, LeaveEnd));
		}
	}

	// The box of a band inside the frame's outline.
	private static ViewerRect Band(double y, double height, double width, double frame)
	{
		var top = Math.Max(y, Outline);
		return new ViewerRect(Outline, top, width, Math.Max(Math.Min(y + height, frame - Outline) - top, 0));
	}

	// Adds a band that fades in place, as one with the band before it where they meet.
	private static void Join(List<OutlineBand> bands, OutlineBand band)
	{
		var last = bands.Count - 1;
		if (last >= 0 && Math.Abs(bands[last].To.Bottom - band.To.Y) < Unmoved)
		{
			var box = bands[last].To.Union(band.To);
			bands[last] = bands[last] with { From = box, To = box };
			return;
		}

		bands.Add(band);
	}

	/// <summary>
	/// Gathers what both drawings show, from the top down, into runs that keep their shape: each is a box of
	/// <paramref name="still"/> when it did not move, and a band of <paramref name="move"/> when it did.
	/// </summary>
	private sealed class Runs(double width, double fromFrame, double toFrame, List<ViewerRect> still, List<OutlineBand> move)
	{
		private bool _open;
		private double _from;
		private double _to;
		private double _height;

		public void Add(double from, double to, double height)
		{
			if (_open && Math.Abs(_from + _height - from) < Unmoved && Math.Abs(_to + _height - to) < Unmoved)
			{
				_height = to + height - _to;
				return;
			}

			End();
			_open = true;
			_from = from;
			_to = to;
			_height = height;
		}

		public void End()
		{
			if (!_open)
			{
				return;
			}

			_open = false;
			if (Math.Abs(_from - _to) < Unmoved)
			{
				still.Add(Band(_to, _height, width, toFrame));
				return;
			}

			// Both boxes keep off the outline at the foot of either frame, so the band keeps its size.
			var height = Math.Max(Math.Min(_height, Math.Min(fromFrame - Outline - _from, toFrame - Outline - _to)), 0);
			move.Add(new OutlineBand(OutlineBandKind.Move, new ViewerRect(Outline, _from, width, height), new ViewerRect(Outline, _to, width, height), 1, 1, 0, Duration));
		}
	}
}
