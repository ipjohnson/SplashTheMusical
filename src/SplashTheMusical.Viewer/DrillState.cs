namespace SplashTheMusical.Viewer;

/// <summary>What a <see cref="DrillMove"/> does.</summary>
public enum DrillMoveKind
{
	/// <summary>Down to the level a row opens.</summary>
	Down,

	/// <summary>Up to the level of a crumb, as a click on the crumb, Back and Escape do.</summary>
	Up,

	/// <summary>To the next page of the level's rows.</summary>
	NextPage,

	/// <summary>To the previous page of the level's rows.</summary>
	PreviousPage,

	/// <summary>To another filter of the level's switch, on its first page.</summary>
	Switch,

	/// <summary>Opens a row of a data document's outline in place. The level, its page and its filter stay.</summary>
	OpenRow,

	/// <summary>Closes a row of a data document's outline that is open in place. The level, its page and its filter stay.</summary>
	CloseRow,
}

/// <summary>
/// A move of a <see cref="DrillState"/>: the level, page and filter a viewer draws next, with
/// <see cref="ViewerRequest.Focus"/>, <see cref="ViewerRequest.LevelPage"/> and <see cref="ViewerRequest.LevelFilter"/>,
/// and the depth of that level. <see cref="Filter"/> is <c>null</c> for the filter the level shows first. A host that
/// builds a move itself, as to a trail it was given, puts <see cref="DrillState.OpenRows"/> in <see cref="OpenRows"/>.
/// </summary>
public sealed record DrillMove(DrillMoveKind Kind, string Focus, int Page, string? Filter, int Depth)
{
	/// <summary>
	/// The list of open rows to draw with, as <see cref="ViewerRequest.OpenRows"/>. <c>null</c> for a move of a level that is
	/// not drawn as an outline, which keeps the request's list.
	/// </summary>
	public IReadOnlyList<string>? OpenRows { get; init; }

	/// <summary>
	/// The trail of the row that <see cref="DrillMoveKind.OpenRow"/> opens or <see cref="DrillMoveKind.CloseRow"/> closes,
	/// which <see cref="DrillState.RowAt"/> finds in the new drawing. <c>null</c> for every other move.
	/// </summary>
	public string? Row { get; init; }

	/// <summary>The request with the move's focus, page, filter and open rows on it.</summary>
	public ViewerRequest Request(ViewerRequest request) =>
		request with { Focus = Focus, LevelPage = Page, LevelFilter = Filter, OpenRows = OpenRows ?? request.OpenRows };
}

/// <summary>
/// What a level showed when the trail went down from it: its focus, its page and the name of its filter, or
/// <c>null</c> for the filter it shows first. A move up shows the level so again.
/// </summary>
public sealed record DrillStop(string Focus, int Page, string? Filter)
{
	/// <summary>
	/// The list of open rows the level was drawn with. <c>null</c> for a level that was not drawn, or not as an outline.
	/// </summary>
	public IReadOnlyList<string>? OpenRows { get; init; }
}

/// <summary>
/// The level a viewer shows of a diagram drawn one level at a time, and the moves a click, a key and the pager make from
/// it, as docs/viewers.md's "Drill through levels" and "Open rows in place" set out. It is a value. A move gives the
/// level to draw next, and <see cref="Arrive"/> gives the state of the drawing the viewer then made.
/// </summary>
public sealed class DrillState
{
	private readonly DrillStop[] _stops;

	// The row that the move to this state closed, and the list of open rows before it, which opening the row again draws
	// with. An appended row would take its rows after the others, and so give another drawing where rows are scarce.
	private string? _closed;
	private IReadOnlyList<string>? _beforeClose;

	/// <param name="level">The level drawn, as <see cref="ViewerDrawing.Level"/> gives it.</param>
	/// <param name="stops">
	/// What each level above it showed, from the top. A stop whose focus is not its crumb's, and each after it, is
	/// replaced by the crumb's own page with the filter the level shows first, as is a stop not given.
	/// </param>
	public DrillState(DiagramLevel level, IReadOnlyList<DrillStop> stops)
	{
		Level = level;
		var depth = level.Crumbs.Count > 0 ? level.Crumbs.Count - 1 : 0;
		_stops = new DrillStop[depth];
		var matching = true;
		for (var d = 0; d < depth; d++)
		{
			var crumb = level.Crumbs[d];
			matching = matching && d < stops.Count && stops[d].Focus == crumb.Focus;
			_stops[d] = matching ? stops[d] : new DrillStop(crumb.Focus, crumb.Page, null);
		}
	}

	/// <summary>The state of a level drawn first, with no moves before it.</summary>
	public static DrillState From(DiagramLevel level) => new(level, []);

	/// <summary>The level drawn.</summary>
	public DiagramLevel Level { get; }

	/// <summary>What each level above the one drawn showed, from the top, one per crumb above it.</summary>
	public IReadOnlyList<DrillStop> Stops => _stops;

	/// <summary>The number of levels above the one drawn.</summary>
	public int Depth => _stops.Length;

	/// <summary>The name of the filter drawn, or <c>null</c> for a level with no switch.</summary>
	public string? Filter => Level.Filter >= 0 && Level.Filter < Level.Filters.Count ? Level.Filters[Level.Filter].Name : null;

	/// <summary>
	/// The ordered list of open rows of the outline drawn, as <see cref="DiagramOutline.OpenRows"/> gives it, the rows that
	/// opened without a list included. <c>null</c> for a level that is not drawn as an outline.
	/// </summary>
	public IReadOnlyList<string>? OpenRows => Level.Outline?.OpenRows;

	/// <summary>
	/// The box a viewer fits the camera to with <see cref="Camera.Fit"/> when it first shows the level, and holds it to with
	/// <see cref="Camera.Clamp"/>: the frame at its most height. A drawing of an outline is as tall as its rows, so a camera
	/// fitted to the frame keeps the size of the text when a row opens or closes.
	/// </summary>
	public ViewerRect Frame => new(0, 0, Level.Width, Level.Height);

	/// <summary>Whether there is a level above, which Back and Escape go up to.</summary>
	public bool CanGoUp => _stops.Length > 0;

	public bool HasPreviousPage => Level.Page > 0;

	public bool HasNextPage => Level.Page < Level.Pages - 1;

	/// <summary>Whether the row at <paramref name="row"/> of <see cref="DiagramLevel.Rows"/> opens a level.</summary>
	public bool Opens(int row) => row >= 0 && row < Level.Rows.Count && Level.Rows[row].Focus is not null;

	/// <summary>
	/// The move of a click on the part with the id <paramref name="id"/>, as the hit index finds it: a row opens its level,
	/// or opens or closes in place as the mark of an outline's row says, a crumb goes up to its level, a segment of the
	/// switch shows its filter and a pager arrow turns the page. <c>null</c> for any other id, and for a part that moves
	/// nothing, such as a leaf, the last crumb, the filter drawn or an arrow at the end of the pages.
	/// </summary>
	public DrillMove? Click(string id)
	{
		var prefix = Level.SvgId + "-";
		if (!id.StartsWith(prefix, StringComparison.Ordinal))
		{
			return null;
		}

		var rest = id.Substring(prefix.Length);
		if (rest == "page-next")
		{
			return NextPage();
		}

		if (rest == "page-previous")
		{
			return PreviousPage();
		}

		var row = Index(rest, "row-");
		if (row >= 0)
		{
			return Open(row) ?? Close(row);
		}

		var crumb = Index(rest, "crumb-");
		if (crumb >= 0)
		{
			return ToCrumb(crumb);
		}

		var filter = Index(rest, "filter-");
		if (filter >= 0)
		{
			return ShowFilter(filter);
		}

		return null;
	}

	/// <summary>
	/// Down to the level the row at <paramref name="row"/> of <see cref="DiagramLevel.Rows"/> opens, on its first page. A
	/// row whose focus is a crumb's above the level drawn, as a cycle of references gives, goes up to it as
	/// <see cref="ToCrumb"/> does. A row of an outline whose mark is <see cref="DiagramOutlineMark.Open"/> opens in place
	/// instead, and a <c>…</c> row goes down to the branch it cuts. <c>null</c> for a row that opens none and for a row
	/// that is open in place.
	/// </summary>
	public DrillMove? Open(int row)
	{
		if (!Opens(row))
		{
			return null;
		}

		var shown = Level.Outline?.Rows[row];
		if (shown is not null && shown.Mark == DiagramOutlineMark.Open)
		{
			return OpenRow(shown.Trail);
		}

		if (shown is not null && shown.Mark == DiagramOutlineMark.Close)
		{
			return null;
		}

		var focus = Level.Rows[row].Focus!;
		for (var d = _stops.Length - 1; d >= 0; d--)
		{
			if (Level.Crumbs[d].Focus == focus)
			{
				return ToCrumb(d);
			}
		}

		return new DrillMove(DrillMoveKind.Down, focus, 0, null, shown is null ? Depth + 1 : DepthOf(shown)) { OpenRows = OpenRows };
	}

	/// <summary>
	/// Closes the row at <paramref name="row"/> of <see cref="DiagramLevel.Rows"/>, which is open in place. The rows open
	/// inside it stay in the list, so they are open again when it opens. <c>null</c> for any other row.
	/// </summary>
	public DrillMove? Close(int row)
	{
		if (Level.Outline is not { } outline || row < 0 || row >= outline.Rows.Count || outline.Rows[row].Mark != DiagramOutlineMark.Close)
		{
			return null;
		}

		var trail = outline.Rows[row].Trail;
		var open = new List<string>(outline.OpenRows.Count);
		for (var i = 0; i < outline.OpenRows.Count; i++)
		{
			if (outline.OpenRows[i] != trail)
			{
				open.Add(outline.OpenRows[i]);
			}
		}

		return InPlace(DrillMoveKind.CloseRow, trail, open);
	}

	/// <summary>
	/// Opens the row with the trail <paramref name="trail"/> in place, as a click on its mark <c>+</c> does. The row that
	/// was closed last opens again even when its mark is not <c>+</c>, because the list from before gives its rows back.
	/// <c>null</c> for a trail that no row shown has and for a row that cannot open in place or is open.
	/// </summary>
	public DrillMove? OpenInPlace(string trail)
	{
		var row = RowAt(trail);
		return row >= 0 && (trail == _closed || Level.Outline!.Rows[row].Mark == DiagramOutlineMark.Open) ? OpenRow(trail) : null;
	}

	/// <summary>
	/// Closes the row with the trail <paramref name="trail"/>, as a click on its mark <c>–</c> does. <c>null</c> for a trail
	/// that no row shown has and for a row that is not open in place.
	/// </summary>
	public DrillMove? CloseInPlace(string trail) => Close(RowAt(trail));

	/// <summary>
	/// The index in <see cref="DiagramLevel.Rows"/> of the outline's row with the trail <paramref name="trail"/>, the first of
	/// two with one key, or -1. A <c>…</c> row, which has the trail of the branch it cuts, is not it.
	/// </summary>
	public int RowAt(string trail)
	{
		if (Level.Outline is { } outline)
		{
			for (var i = 0; i < outline.Rows.Count; i++)
			{
				if (outline.Rows[i].Trail == trail && outline.Rows[i].Mark != DiagramOutlineMark.More)
				{
					return i;
				}
			}
		}

		return -1;
	}

	/// <summary>Up one level, as Back and Escape go. <c>null</c> at the top level.</summary>
	public DrillMove? Up() => CanGoUp ? ToCrumb(Depth - 1) : null;

	/// <summary>
	/// Up to the level at <paramref name="depth"/>, as a click on its crumb goes, with the page and filter it showed when
	/// the trail went down from it. In an outline the rows that were open then are open again, in their order, before
	/// those opened since. <c>null</c> for the level drawn and for a depth outside the crumbs.
	/// </summary>
	public DrillMove? ToCrumb(int depth)
	{
		if (depth < 0 || depth >= _stops.Length)
		{
			return null;
		}

		var stop = _stops[depth];
		return new DrillMove(DrillMoveKind.Up, stop.Focus, stop.Page, stop.Filter, depth) { OpenRows = Restored(stop.OpenRows) };
	}

	/// <summary>The next page, with the same filter. <c>null</c> on the last page.</summary>
	public DrillMove? NextPage() => HasNextPage ? new DrillMove(DrillMoveKind.NextPage, Level.Focus, Level.Page + 1, Filter, Depth) { OpenRows = OpenRows } : null;

	/// <summary>The previous page, with the same filter. <c>null</c> on the first page.</summary>
	public DrillMove? PreviousPage() => HasPreviousPage ? new DrillMove(DrillMoveKind.PreviousPage, Level.Focus, Level.Page - 1, Filter, Depth) { OpenRows = OpenRows } : null;

	/// <summary>The filter at <paramref name="filter"/> of <see cref="DiagramLevel.Filters"/>, on its first page. <c>null</c> for the filter drawn and for an index outside the switch.</summary>
	public DrillMove? ShowFilter(int filter) =>
		filter >= 0 && filter < Level.Filters.Count && filter != Level.Filter
			? new DrillMove(DrillMoveKind.Switch, Level.Focus, 0, Level.Filters[filter].Name, Depth) { OpenRows = OpenRows }
			: null;

	/// <summary>
	/// The state of <paramref name="level"/>, which a viewer drew for <paramref name="move"/>. A move down keeps what this
	/// level showed, so a move back up shows it again. A level the move did not reach, as when a focus named no level and
	/// the top level was drawn, keeps only the stops above it that it shares. The open rows are those of the drawing.
	/// </summary>
	public DrillState Arrive(DrillMove move, DiagramLevel level)
	{
		var stops = new List<DrillStop>(_stops.Length + 1);
		for (var i = 0; i < _stops.Length; i++)
		{
			stops.Add(_stops[i]);
		}

		if (move.Kind == DrillMoveKind.Down)
		{
			stops.Add(new DrillStop(Level.Focus, Level.Page, Filter) { OpenRows = OpenRows });
		}

		var arrived = new DrillState(level, stops);
		if (move.Kind == DrillMoveKind.CloseRow)
		{
			arrived._closed = move.Row;
			arrived._beforeClose = OpenRows;
		}

		return arrived;
	}

	private DrillMove OpenRow(string trail)
	{
		if (trail == _closed && _beforeClose is not null)
		{
			return InPlace(DrillMoveKind.OpenRow, trail, _beforeClose);
		}

		var open = new List<string>(OpenRows!);
		open.Add(trail);
		return InPlace(DrillMoveKind.OpenRow, trail, open);
	}

	private DrillMove InPlace(DrillMoveKind kind, string trail, IReadOnlyList<string> open) =>
		new(kind, Level.Focus, Level.Page, Filter, Depth) { OpenRows = open, Row = trail };

	// The open rows a level above was left with, then each opened since.
	private IReadOnlyList<string>? Restored(IReadOnlyList<string>? left)
	{
		if (left is null || OpenRows is not { } now)
		{
			return OpenRows;
		}

		var open = new List<string>(left);
		var kept = new HashSet<string>(left, StringComparer.Ordinal);
		for (var i = 0; i < now.Count; i++)
		{
			if (kept.Add(now[i]))
			{
				open.Add(now[i]);
			}
		}

		return open;
	}

	// The depth of the level that a click on an outline's row makes the top, when no crumb is that level. A row at indent
	// i is of the level i below the top, and one that refers to a level on its way down refers to an open row above it.
	private int DepthOf(DiagramOutlineRow row)
	{
		if (row.Mark == DiagramOutlineMark.More)
		{
			return Depth + row.Indent;
		}

		var opener = row.Mark == DiagramOutlineMark.Up ? RowAt(row.Focus!) : -1;
		return Depth + 1 + (opener >= 0 ? Level.Outline!.Rows[opener].Indent : row.Indent);
	}

	// The index that follows head in text, or -1 when text is not head and digits alone.
	private static int Index(string text, string head)
	{
		if (!text.StartsWith(head, StringComparison.Ordinal) || text.Length == head.Length || text.Length - head.Length > 9)
		{
			return -1;
		}

		var value = 0;
		for (var i = head.Length; i < text.Length; i++)
		{
			var c = text[i];
			if (c < '0' || c > '9')
			{
				return -1;
			}

			value = (value * 10) + (c - '0');
		}

		return value;
	}
}
