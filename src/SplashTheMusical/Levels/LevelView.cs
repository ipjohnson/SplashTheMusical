namespace SplashTheMusical.Levels;

/// <summary>
/// What a render draws of a <see cref="LevelTree"/>: the level its trail shows, the page and the index in
/// <see cref="Level.Filters"/> of the filter shown, and the frame.
/// </summary>
internal sealed class LevelView(LevelTrail trail, LevelFrame frame, int page, int filter)
{
	public LevelTrail Trail { get; } = trail;

	public LevelFrame Frame { get; } = frame;

	public int Page { get; } = page;

	public int Filter { get; } = filter;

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
		var described = new DiagramLevelRow[level.Rows.Count];
		for (var i = 0; i < described.Length; i++)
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
			LevelRenderer.CrumbHeight);
	}
}
