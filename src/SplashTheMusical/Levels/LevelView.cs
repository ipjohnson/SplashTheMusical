using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Levels;

/// <summary>
/// What a render draws of a <see cref="LevelTree"/>: the level its trail shows, the page and the index in
/// <see cref="Level.Filters"/> of the filter shown, and the frame. For a type drawn as an outline it holds the outline.
/// </summary>
internal sealed class LevelView(LevelTrail trail, LevelFrame frame, int page, int filter, LevelOutline? outline = null)
{
	public LevelTrail Trail { get; } = trail;

	public LevelFrame Frame { get; } = frame;

	public int Page { get; } = page;

	public int Filter { get; } = filter;

	/// <summary>The outline of the level, or <c>null</c> when the level is drawn alone.</summary>
	public LevelOutline? Outline { get; } = outline;

	/// <summary>The height of the drawing, which an outline fits to its rows.</summary>
	public double Height => Outline is null ? Frame.Height : LevelOutlineRenderer.Height(Outline, Frame);

	/// <summary>
	/// The view of the level <paramref name="focus"/> names, as <see cref="LevelTrail.Resolve"/> reads it, with its page
	/// held to its pages and the filter <paramref name="filter"/> names. A filter the level has not adds a warning to
	/// <paramref name="diagnostics"/>, and the level's <see cref="Level.DefaultFilter"/> is shown.
	/// </summary>
	public static LevelView Resolve(LevelTree tree, LevelFrame frame, LevelChoice? choice, string? focus, ICollection<MermaidDiagnostic>? diagnostics)
	{
		var trail = LevelTrail.Resolve(tree, choice?.Focus ?? focus, diagnostics);
		var level = trail.Level;
		var shown = level.DefaultFilter;
		if (choice?.Filter is { } name)
		{
			var found = -1;
			for (var i = 0; i < level.Filters.Count && found < 0; i++)
			{
				if (level.Filters[i].Name == name)
				{
					found = i;
				}
			}

			if (found >= 0)
			{
				shown = found;
			}
			else
			{
				var why = level.Filters.Count == 0 ? $"{level.CrumbText} has no switch" : $"The switch of {level.CrumbText} has no filter '{name}'";
				diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"{why}, so the filter it shows first is drawn.", 0, 0));
			}
		}

		var page = LevelPage.Of(level.RowsOf(shown).Count, frame.Rows, choice?.Page ?? 0);
		return new LevelView(trail, frame, page.Index, shown);
	}

	/// <summary>The view of a level that an animation shows: its first page, with its first filter and without a list of open rows.</summary>
	public static LevelView Played(LevelTrail trail, LevelFrame frame, bool outline) =>
		new(trail, frame, 0, trail.Level.DefaultFilter, outline ? LevelOutline.Of(trail, 0, null, frame.Rows) : null);

	/// <summary>Draws the view into an open element of <paramref name="svg"/>, an outline at <paramref name="height"/> and a level alone at its frame's.</summary>
	public void Draw(SvgWriter svg, double height, LevelStyle style, ITextMeasurer measurer, string svgId)
	{
		if (Outline is { } outline)
		{
			LevelOutlineRenderer.Render(svg, outline, Frame, height, style, measurer, svgId);
		}
		else
		{
			LevelRenderer.Render(svg, Trail, Frame, style, measurer, svgId, Page, Filter);
		}
	}

	/// <summary>
	/// The view of the level <paramref name="focus"/> names, alone or as the top of an <paramref name="outline"/>. An outline
	/// has the rows of <paramref name="choice"/> open, or else those of <paramref name="openRows"/>, or else each that
	/// <see cref="LevelOutline.Of"/> opens without a list. A trail that names no row adds a warning to
	/// <paramref name="diagnostics"/>.
	/// </summary>
	public static LevelView Resolve(LevelTree tree, LevelFrame frame, bool outline, LevelChoice? choice, string? focus, IReadOnlyList<string>? openRows, ICollection<MermaidDiagnostic>? diagnostics, Checkpoint checkpoint)
	{
		var view = Resolve(tree, frame, choice, focus, diagnostics);
		if (!outline)
		{
			return view;
		}

		var open = choice?.OpenRows ?? openRows;
		for (var i = 0; diagnostics is not null && open is not null && i < open.Count; i++)
		{
			checkpoint.Check();
			if (!LevelTrail.NamesRow(tree, open[i], out var why))
			{
				diagnostics.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The open row '{open[i]}' names no row, so it opens none. {why}", 0, 0));
			}
		}

		return new LevelView(view.Trail, frame, view.Page, view.Filter, LevelOutline.Of(view.Trail, view.Page, open, frame.Rows, checkpoint));
	}

	/// <summary>The view as a viewer reads it, with the ids that start with <paramref name="svgId"/>.</summary>
	public DiagramLevel Describe(string svgId)
	{
		var level = Trail.Level;
		var crumbs = new DiagramCrumb[Trail.Depth + 1];
		for (var d = 0; d < Trail.Depth; d++)
		{
			var above = Trail.LevelAt(d);
			var rows = above.RowsOf(above.DefaultFilter);
			var page = 0;
			for (var i = 0; i < rows.Count; i++)
			{
				if (ReferenceEquals(rows[i], Trail.RowAt(d)))
				{
					page = LevelPage.Holding(rows.Count, Frame.Rows, i).Index;
					break;
				}
			}

			crumbs[d] = new DiagramCrumb(above.CrumbText, Trail.Up(d).Focus(), page);
		}

		crumbs[Trail.Depth] = new DiagramCrumb(level.CrumbText, Trail.Focus(), Page);
		var described = Outline is null ? new DiagramLevelRow[level.Rows.Count] : DescribeRows(Outline);
		for (var i = 0; Outline is null && i < described.Length; i++)
		{
			var row = level.Rows[i];
			var back = Trail.DepthOf(row);
			var focus = back == Trail.Depth ? null
				: back >= 0 ? Trail.Up(back).Focus()
				: Trail.Tree.Opens(row) ? Trail.FocusThrough(row)
				: null;
			described[i] = new DiagramLevelRow(row.Name, focus);
		}

		var filters = new DiagramLevelFilter[level.Filters.Count];
		for (var f = 0; f < filters.Length; f++)
		{
			var kept = new List<int>();
			for (var i = 0; i < level.Rows.Count; i++)
			{
				if (level.Filters[f].Includes(level.Rows[i]))
				{
					kept.Add(i);
				}
			}

			filters[f] = new DiagramLevelFilter(level.Filters[f].Name, kept);
		}

		var pages = LevelPage.Of(level.RowsOf(Filter).Count, Frame.Rows, Page).Pages;
		return new DiagramLevel(
			svgId,
			Trail.Focus(),
			crumbs,
			described,
			filters,
			filters.Length == 0 ? -1 : Filter,
			Page,
			pages,
			Frame.Rows,
			Frame.Width,
			Frame.Height,
			LevelRenderer.CrumbHeight)
		{
			Outline = Outline is null ? null : DescribeOutline(Outline, svgId),
		};
	}

	// The rows an outline shows, so the row at an index has the id its drawing gives it. Each has the focus that makes its level the top.
	private static DiagramLevelRow[] DescribeRows(LevelOutline outline)
	{
		var described = new DiagramLevelRow[outline.Rows.Count];
		for (var i = 0; i < described.Length; i++)
		{
			described[i] = new DiagramLevelRow(NameOf(outline.Rows[i]), LevelFocus(outline.Rows[i]));
		}

		return described;
	}

	private DiagramOutline DescribeOutline(LevelOutline outline, string svgId)
	{
		var rows = new DiagramOutlineRow[outline.Rows.Count];
		for (var i = 0; i < rows.Length; i++)
		{
			var shown = outline.Rows[i];
			var mark = shown.Mark switch
			{
				LevelOutlineMark.Open => DiagramOutlineMark.Open,
				LevelOutlineMark.Close => DiagramOutlineMark.Close,
				LevelOutlineMark.Drill => shown.Row is null ? DiagramOutlineMark.More : DiagramOutlineMark.Top,
				LevelOutlineMark.Up => DiagramOutlineMark.Up,
				_ => DiagramOutlineMark.None,
			};
			var focus = mark is DiagramOutlineMark.Open or DiagramOutlineMark.Close ? null : LevelFocus(shown);
			rows[i] = new DiagramOutlineRow(NameOf(shown), shown.Trail, shown.Indent, mark, $"{svgId}-row-{i}", LevelOutlineRenderer.RowBox(outline, Frame, i), focus);
		}

		// A copy, because the list is the host's, which may change it after the call.
		var open = new string[outline.OpenRows.Count];
		for (var i = 0; i < open.Length; i++)
		{
			open[i] = outline.OpenRows[i];
		}

		return new DiagramOutline(rows, open, LevelOutlineRenderer.HeadBox(outline, Frame), Height);
	}

	private static string NameOf(LevelOutlineRow shown) => shown.Row?.Name ?? LevelRenderer.Ellipsis;

	/// <summary>The focus that makes the level of <paramref name="shown"/> the top, or <c>null</c> for a row with no mark.</summary>
	private static string? LevelFocus(LevelOutlineRow shown) => shown.Mark switch
	{
		LevelOutlineMark.None => null,
		LevelOutlineMark.Up => shown.Parent.Up(shown.Parent.DepthOf(shown.Row!)).Focus(),
		_ => shown.Trail,
	};
}
