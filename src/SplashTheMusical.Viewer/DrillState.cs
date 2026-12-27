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
}

/// <summary>
/// A move of a <see cref="DrillState"/>: the level, page and filter a viewer draws next, with
/// <see cref="ViewerRequest.Focus"/>, <see cref="ViewerRequest.LevelPage"/> and <see cref="ViewerRequest.LevelFilter"/>,
/// and the depth of that level. <see cref="Filter"/> is <c>null</c> for the filter the level shows first.
/// </summary>
public sealed record DrillMove(DrillMoveKind Kind, string Focus, int Page, string? Filter, int Depth)
{
	/// <summary>The request with the move's focus, page and filter on it.</summary>
	public ViewerRequest Request(ViewerRequest request) => request with { Focus = Focus, LevelPage = Page, LevelFilter = Filter };
}

/// <summary>
/// What a level showed when the trail went down from it: its focus, its page and the name of its filter, or
/// <c>null</c> for the filter it shows first. A move up shows the level so again.
/// </summary>
public sealed record DrillStop(string Focus, int Page, string? Filter);

/// <summary>
/// The level a viewer shows of a diagram drawn one level at a time, and the moves a click, a key and the pager make from
/// it, as docs/viewers.md's "Drill through levels" sets out. It is a value. A move gives the level to draw next, and
/// <see cref="Arrive"/> gives the state of the drawing the viewer then made.
/// </summary>
public sealed class DrillState
{
	private readonly DrillStop[] _stops;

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

	/// <summary>Whether there is a level above, which Back and Escape go up to.</summary>
	public bool CanGoUp => _stops.Length > 0;

	public bool HasPreviousPage => Level.Page > 0;

	public bool HasNextPage => Level.Page < Level.Pages - 1;

	/// <summary>Whether the row at <paramref name="row"/> of <see cref="DiagramLevel.Rows"/> opens a level.</summary>
	public bool Opens(int row) => row >= 0 && row < Level.Rows.Count && Level.Rows[row].Focus is not null;

	/// <summary>
	/// The move of a click on the part with the id <paramref name="id"/>, as the hit index finds it: a row opens its level,
	/// a crumb goes up to its level, a segment of the switch shows its filter and a pager arrow turns the page. <c>null</c>
	/// for any other id, and for a part that moves nothing, such as a leaf, the last crumb, the filter drawn or an arrow
	/// at the end of the pages.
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
			return Open(row);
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
	/// <see cref="ToCrumb"/> does. <c>null</c> for a row that opens none.
	/// </summary>
	public DrillMove? Open(int row)
	{
		if (!Opens(row))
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

		return new DrillMove(DrillMoveKind.Down, focus, 0, null, Depth + 1);
	}

	/// <summary>Up one level, as Back and Escape go. <c>null</c> at the top level.</summary>
	public DrillMove? Up() => CanGoUp ? ToCrumb(Depth - 1) : null;

	/// <summary>
	/// Up to the level at <paramref name="depth"/>, as a click on its crumb goes, with the page and filter it showed when
	/// the trail went down from it. <c>null</c> for the level drawn and for a depth outside the crumbs.
	/// </summary>
	public DrillMove? ToCrumb(int depth)
	{
		if (depth < 0 || depth >= _stops.Length)
		{
			return null;
		}

		var stop = _stops[depth];
		return new DrillMove(DrillMoveKind.Up, stop.Focus, stop.Page, stop.Filter, depth);
	}

	/// <summary>The next page, with the same filter. <c>null</c> on the last page.</summary>
	public DrillMove? NextPage() => HasNextPage ? new DrillMove(DrillMoveKind.NextPage, Level.Focus, Level.Page + 1, Filter, Depth) : null;

	/// <summary>The previous page, with the same filter. <c>null</c> on the first page.</summary>
	public DrillMove? PreviousPage() => HasPreviousPage ? new DrillMove(DrillMoveKind.PreviousPage, Level.Focus, Level.Page - 1, Filter, Depth) : null;

	/// <summary>The filter at <paramref name="filter"/> of <see cref="DiagramLevel.Filters"/>, on its first page. <c>null</c> for the filter drawn and for an index outside the switch.</summary>
	public DrillMove? ShowFilter(int filter) =>
		filter >= 0 && filter < Level.Filters.Count && filter != Level.Filter
			? new DrillMove(DrillMoveKind.Switch, Level.Focus, 0, Level.Filters[filter].Name, Depth)
			: null;

	/// <summary>
	/// The state of <paramref name="level"/>, which a viewer drew for <paramref name="move"/>. A move down keeps what this
	/// level showed, so a move back up shows it again. A level the move did not reach, as when a focus named no level and
	/// the top level was drawn, keeps only the stops above it that it shares.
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
			stops.Add(new DrillStop(Level.Focus, Level.Page, Filter));
		}

		return new DrillState(level, stops);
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
