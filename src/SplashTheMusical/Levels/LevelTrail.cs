using System.Text;

namespace SplashTheMusical.Levels;

/// <summary>
/// The way from a tree's top level down to the level shown: each level, and the row of each that opened the next. A
/// trail does not change, so a drill and a step up each give a new one.
/// </summary>
internal sealed class LevelTrail
{
	private readonly Level[] _levels;
	private readonly LevelRow[] _rows;

	private LevelTrail(LevelTree tree, Level[] levels, LevelRow[] rows)
	{
		Tree = tree;
		_levels = levels;
		_rows = rows;
	}

	public LevelTree Tree { get; }

	/// <summary>The number of drills from the top level. The top level's trail has depth 0.</summary>
	public int Depth => _rows.Length;

	/// <summary>The level shown.</summary>
	public Level Level => _levels[_rows.Length];

	public static LevelTrail Top(LevelTree tree) => new(tree, [tree.Root], []);

	/// <summary>The level at <paramref name="depth"/>, from 0 for the top level to <see cref="Depth"/>.</summary>
	public Level LevelAt(int depth) => _levels[depth];

	/// <summary>The row of the level at <paramref name="depth"/> that opened the next, for a depth below <see cref="Depth"/>.</summary>
	public LevelRow RowAt(int depth) => _rows[depth];

	/// <summary>The breadcrumbs' texts, from the top level to the level shown.</summary>
	public IReadOnlyList<string> Crumbs()
	{
		var crumbs = new string[_levels.Length];
		for (var i = 0; i < _levels.Length; i++)
		{
			crumbs[i] = _levels[i].CrumbText;
		}
		return crumbs;
	}

	/// <summary>
	/// The trail one level down, through <paramref name="row"/> of the level shown. <c>null</c> when the row opens no
	/// level, as a leaf does.
	/// </summary>
	/// <exception cref="ArgumentException"><paramref name="row"/> is not a row of the level shown.</exception>
	public LevelTrail? Drill(LevelRow row)
	{
		if (!Holds(Level, row))
		{
			throw new ArgumentException($"The row '{row.Name}' is not a row of '{Level.CrumbText}'.", nameof(row));
		}
		var opened = Tree.Open(row);
		return opened is null ? null : Push(row, opened);
	}

	/// <summary>The trail cut back to <paramref name="depth"/>, as a click on a crumb goes up.</summary>
	/// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is negative or deeper than <see cref="Depth"/>.</exception>
	public LevelTrail Up(int depth)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(depth);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(depth, Depth);
		if (depth == Depth)
		{
			return this;
		}
		var levels = new Level[depth + 1];
		Array.Copy(_levels, levels, depth + 1);
		var rows = new LevelRow[depth];
		Array.Copy(_rows, rows, depth);
		return new LevelTrail(Tree, levels, rows);
	}

	/// <summary>
	/// The focus that names the level shown: the rows' keys from the top level down, separated by <c>&gt;</c>, where a row
	/// that <see cref="LevelRow.Continues"/> joins the segment before it. A <c>&gt;</c> or a <c>\</c> in a key is escaped
	/// with <c>\</c>. <see cref="Resolve"/> reads it back to this trail. The top level's focus is empty.
	/// </summary>
	public string Focus()
	{
		var text = new StringBuilder();
		for (var i = 0; i < _rows.Length; i++)
		{
			Append(text, _rows[i], i == 0);
		}
		return text.ToString();
	}

	/// <summary>
	/// The depth of the level on the trail that <paramref name="row"/>'s definition is, the deepest when the trail holds it
	/// more than once, 0 for the top level's <see cref="LevelTree.RootName"/>, or -1 when the row refers to no definition on
	/// the trail. A viewer's drill on such a row goes back up to that level, so a cycle of references never deepens the
	/// trail. At <see cref="Depth"/> the row refers to the level shown and opens none. It reads only the rows of the trail,
	/// so it builds no level.
	/// </summary>
	public int DepthOf(LevelRow row)
	{
		if (row.Reference is not { } name)
		{
			return -1;
		}
		for (var d = _rows.Length; d >= 1; d--)
		{
			if (_rows[d - 1].Reference == name)
			{
				return d;
			}
		}
		return name == Tree.RootName ? 0 : -1;
	}

	/// <summary>
	/// The focus of the trail one level down through <paramref name="row"/> of the level shown, without opening its level,
	/// as <see cref="Drill"/> and then <see cref="Focus"/> give it.
	/// </summary>
	public string FocusThrough(LevelRow row)
	{
		var text = new StringBuilder(Focus());
		Append(text, row, _rows.Length == 0);
		return text.ToString();
	}

	private static void Append(StringBuilder text, LevelRow row, bool first)
	{
		if (!first && !row.Continues)
		{
			text.Append(" > ");
		}
		var key = row.TrailKey;
		for (var c = 0; c < key.Length; c++)
		{
			if (key[c] is '>' or '\\')
			{
				text.Append('\\');
			}
			text.Append(key[c]);
		}
	}

	/// <summary>
	/// The trail a focus names, such as <c>/plans/{id}/steps &gt; POST &gt; 201 &gt; Step</c>, as <see cref="TryResolve"/>
	/// reads it. A focus that names no level adds a warning to <paramref name="diagnostics"/> and gives the top level.
	/// </summary>
	public static LevelTrail Resolve(LevelTree tree, string? focus, ICollection<MermaidDiagnostic>? diagnostics)
	{
		if (TryResolve(tree, focus, out var why) is { } trail)
		{
			return trail;
		}

		diagnostics?.Add(new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The focus '{focus}' names no level, so the top level is shown. {why}", 0, 0));
		return Top(tree);
	}

	/// <summary>
	/// The trail a focus names. Each segment between <c>&gt;</c> names a row of the level reached so far by its key, or a
	/// reference row by the definition it refers to, and the row's level is the next. A segment that begins with a row's
	/// key goes on to the rows of that row's level that <see cref="LevelRow.Continues"/>, so one segment can name a path
	/// of several levels. An empty focus is the top level. <c>null</c>, with why in <paramref name="why"/>, when the
	/// focus names no level.
	/// </summary>
	public static LevelTrail? TryResolve(LevelTree tree, string? focus, out string? why)
	{
		why = null;
		var top = Top(tree);
		if (string.IsNullOrWhiteSpace(focus))
		{
			return top;
		}
		var trail = top;
		var segments = Segments(focus);
		for (var s = 0; s < segments.Count; s++)
		{
			var segment = segments[s];
			var from = trail.Level;
			var rest = segment;
			var continuing = false;
			if (rest.Length == 0)
			{
				why = $"It has an empty segment after '{from.CrumbText}'.";
				return null;
			}
			while (rest.Length > 0)
			{
				var row = Match(trail.Level, rest, continuing, out var exact);
				if (row is null)
				{
					why = $"{from.CrumbText} has no row '{segment}'.";
					return null;
				}
				var opened = tree.Open(row);
				if (opened is null)
				{
					why = row.Kind == LevelRowKind.Reference
						? $"The row '{row.TrailKey}' of {trail.Level.CrumbText} refers to '{row.Reference}', which is not defined."
						: $"The row '{row.TrailKey}' of {trail.Level.CrumbText} opens no level.";
					return null;
				}
				trail = trail.Push(row, opened);
				rest = exact ? "" : rest.Substring(row.TrailKey.Length);
				continuing = true;
			}
		}
		return trail;
	}

	private LevelTrail Push(LevelRow row, Level opened)
	{
		var levels = new Level[_levels.Length + 1];
		Array.Copy(_levels, levels, _levels.Length);
		levels[_levels.Length] = opened;
		var rows = new LevelRow[_rows.Length + 1];
		Array.Copy(_rows, rows, _rows.Length);
		rows[_rows.Length] = row;
		return new LevelTrail(Tree, levels, rows);
	}

	private static bool Holds(Level level, LevelRow row)
	{
		for (var i = 0; i < level.Rows.Count; i++)
		{
			if (ReferenceEquals(level.Rows[i], row))
			{
				return true;
			}
		}
		return false;
	}

	// A key that equals the rest wins. Then, outside a continued segment, a reference to a definition of that name. Then
	// the longest key the rest begins with.
	private static LevelRow? Match(Level level, string rest, bool continuing, out bool exact)
	{
		exact = true;
		LevelRow? longest = null;
		for (var i = 0; i < level.Rows.Count; i++)
		{
			var row = level.Rows[i];
			if (continuing && !row.Continues)
			{
				continue;
			}
			var key = row.TrailKey;
			if (key == rest)
			{
				return row;
			}
			if (key.Length > 0 && key.Length < rest.Length && rest.StartsWith(key, StringComparison.Ordinal)
				&& (longest is null || key.Length > longest.TrailKey.Length))
			{
				longest = row;
			}
		}
		if (!continuing)
		{
			for (var i = 0; i < level.Rows.Count; i++)
			{
				if (level.Rows[i].Reference == rest)
				{
					return level.Rows[i];
				}
			}
		}
		exact = false;
		return longest;
	}

	private static List<string> Segments(string focus)
	{
		var segments = new List<string>();
		var current = new StringBuilder();
		for (var i = 0; i < focus.Length; i++)
		{
			var c = focus[i];
			if (c == '\\' && i + 1 < focus.Length && focus[i + 1] is '>' or '\\')
			{
				current.Append(focus[i + 1]);
				i++;
			}
			else if (c == '>')
			{
				segments.Add(current.ToString().Trim());
				current.Clear();
			}
			else
			{
				current.Append(c);
			}
		}
		segments.Add(current.ToString().Trim());
		return segments;
	}
}
