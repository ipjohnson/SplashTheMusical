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

	/// <summary>
	/// Whether <see cref="FocusThrough"/> of <paramref name="row"/>, a row of the level shown, names that row. It does not
	/// for the second of two rows with one key, and for a key that is empty or starts or ends with a space.
	/// </summary>
	public bool Names(LevelRow row)
	{
		var reader = new LevelFocusReader(FocusThrough(row));
		for (var d = 0; d < _rows.Length; d++)
		{
			if (!ReferenceEquals(reader.Next(_levels[d]), _rows[d]))
			{
				return false;
			}
		}
		return ReferenceEquals(reader.Next(Level), row) && reader.AtEnd;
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
		var from = top.Level;
		var reader = new LevelFocusReader(focus);
		while (!reader.AtEnd)
		{
			if (!reader.Continuing)
			{
				from = trail.Level;
			}
			var segment = reader.Segment;
			var row = reader.Next(trail.Level);
			if (row is null)
			{
				why = segment.Length == 0
					? $"It has an empty segment after '{from.CrumbText}'."
					: $"{from.CrumbText} has no row '{segment}'.";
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
		}
		return trail;
	}

	/// <summary>
	/// Whether <paramref name="focus"/> names a row of <paramref name="tree"/>, which may open no level, as
	/// <see cref="TryResolve"/> reads it. When it does not, <paramref name="why"/> tells why.
	/// </summary>
	public static bool NamesRow(LevelTree tree, string focus, out string? why)
	{
		why = null;
		var level = tree.Root;
		var reader = new LevelFocusReader(focus);
		while (true)
		{
			var segment = reader.Segment;
			if (reader.Next(level) is not { } row)
			{
				why = segment.Length == 0 ? "It has an empty segment." : $"{level.CrumbText} has no row '{segment}'.";
				return false;
			}
			if (reader.AtEnd)
			{
				return true;
			}
			if (tree.Open(row) is not { } opened)
			{
				why = $"The row '{row.TrailKey}' of {level.CrumbText} opens no level.";
				return false;
			}
			level = opened;
		}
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
}
