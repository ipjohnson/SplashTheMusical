using System.Text;

namespace SplashTheMusical.Levels;

/// <summary>
/// Reads a focus, such as <c>/plans/{id}/steps &gt; POST</c>, one row at a time. The caller gives the level each row is
/// of, so a reader opens no level itself. <see cref="LevelTrail.TryResolve"/> tells how a segment names a row.
/// </summary>
internal sealed class LevelFocusReader
{
	private readonly List<string> _segments;
	private int _segment;
	private string _rest;

	public LevelFocusReader(string focus)
	{
		_segments = Segments(focus);
		_rest = _segments[0];
	}

	/// <summary>Whether every segment has been read.</summary>
	public bool AtEnd => _segment == _segments.Count;

	/// <summary>The segment the next row is named in.</summary>
	public string Segment => _segments[_segment];

	/// <summary>Whether the next row continues the segment that named the row before it.</summary>
	public bool Continuing { get; private set; }

	/// <summary>
	/// The row of <paramref name="level"/> that the focus names next, or <c>null</c> when it names none, as at the end and
	/// at an empty segment.
	/// </summary>
	public LevelRow? Next(Level level)
	{
		if (_rest.Length == 0 || Match(level, _rest, Continuing, out var exact) is not { } row)
		{
			return null;
		}
		_rest = exact ? "" : _rest.Substring(row.TrailKey.Length);
		Continuing = _rest.Length > 0;
		if (!Continuing)
		{
			_segment++;
			_rest = AtEnd ? "" : _segments[_segment];
		}
		return row;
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
