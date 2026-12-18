using System.Buffers;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The port of <c>preprocessBoxDrawing</c> in <c>packages/mermaid/src/diagrams/treeView/boxDrawingPreprocessor.ts</c> at
/// mermaid 12.3.0, which turns rows drawn with <c>├──</c>, <c>└──</c> and <c>│</c>, or their heavy forms, into rows
/// indented four spaces per level before langium reads them. It reads the lines after the first line that is
/// <c>treeView-beta</c> once trimmed. When none of them but blank, comment, title, accessibility and <c>│</c>-only lines
/// holds a box-drawing character, the text is left as it is.
/// </summary>
/// <remarks>
/// A line's columns count a tab as four. The width of a level is the column of the first branch character
/// (<c>├ └ ┣ ┗</c>) that is not in a line's first column, or 4. A line with a branch character is a row of the level
/// <c>round(column / width) + 1</c>, whose text follows the branch character, its dashes and its spaces, with its tabs
/// as four spaces and the space at its end taken off. A line of only space, dashes and <c>│</c> is dropped, a line with
/// another box-drawing character is kept as it is, and any other line that starts with space is an error, as is a
/// row with no text.
/// </remarks>
internal static class TreeViewBoxDrawing
{
	private const string Keyword = "treeView-beta";
	private const int TabWidth = 4;
	private const string IndentUnit = "    ";
	private static readonly SearchValues<char> BoxChars = SearchValues.Create("─━│┃└┗├┣");
	private static readonly SearchValues<char> BranchChars = SearchValues.Create("└┗├┣");

	/// <summary>
	/// Writes the indented form of <paramref name="text"/> to <paramref name="output"/>, with the 1-based number of the
	/// line of <paramref name="text"/> each line of it comes from in <paramref name="lines"/>, and returns
	/// <c>true</c>. Returns <c>false</c> and writes nothing when the text has no box-drawing rows. Returns <c>true</c>
	/// with the message <c>preprocessBoxDrawing</c> throws in <paramref name="error"/> on a line it refuses.
	/// </summary>
	public static bool Convert(ReadOnlySpan<char> text, ref PooledList<char> output, ref PooledList<int> lines, out string? error)
	{
		error = null;
		var keywordLine = -1;
		var keywordEnd = 0;
		var number = 0;
		foreach (var range in new LineRanges(text))
		{
			var start = range.Start;
			var end = range.End;
			if (Trim(text[start..end]).SequenceEqual(Keyword))
			{
				keywordLine = number;
				keywordEnd = end;
				break;
			}

			number++;
		}

		if (keywordLine < 0 || !HasBoxRows(text[keywordEnd..], out var width))
		{
			return false;
		}

		number = 0;
		var first = true;
		foreach (var range in new LineRanges(text))
		{
			var start = range.Start;
			var end = range.End;
			var line = text[start..end];
			number++;
			if (number <= keywordLine + 1 || Trim(line).IsEmpty || IsComment(line) || IsMetadata(line))
			{
				Emit(line, number, ref output, ref lines, ref first);
				continue;
			}

			if (IsDecorationOnly(line))
			{
				continue;
			}

			var branch = line.IndexOfAny(BranchChars);
			if (branch >= 0)
			{
				var depth = (int)Math.Floor(((double)Column(line, branch) / width) + 0.5) + 1;
				var at = branch + 1;
				while (at < line.Length && line[at] is '─' or '━')
				{
					at++;
				}

				while (at < line.Length && line[at] is ' ' or '\t')
				{
					at++;
				}

				var content = TrimEnd(line[at..]);
				if (content.IsEmpty)
				{
					error = $"Line {number}: Empty node — expected a filename or directory name after the box-drawing prefix";
					return true;
				}

				StartLine(number, ref output, ref lines, ref first);
				for (var level = 0; level < depth; level++)
				{
					output.AddRange(IndentUnit);
				}

				foreach (var c in content)
				{
					if (c == '\t')
					{
						output.AddRange(IndentUnit);
					}
					else
					{
						output.Add(c);
					}
				}

				continue;
			}

			if (IsDecoration(line))
			{
				continue;
			}

			if (line.ContainsAny(BoxChars) || !PreambleParser.IsSpace(line[0]))
			{
				Emit(line, number, ref output, ref lines, ref first);
				continue;
			}

			error = $"Line {number}: Unexpected indentation without box-drawing characters. In box-drawing format, use ├── or └── prefixes for indented nodes.";
			return true;
		}

		return true;
	}

	/// <summary>
	/// Whether a line of <paramref name="body"/> that is not blank, a comment, a title, an accessibility statement or
	/// <c>│</c> alone holds a box-drawing character, and the width of a level.
	/// </summary>
	private static bool HasBoxRows(ReadOnlySpan<char> body, out int width)
	{
		width = 0;
		var found = false;
		foreach (var range in new LineRanges(body))
		{
			var start = range.Start;
			var end = range.End;
			var line = body[start..end];
			if (Trim(line).IsEmpty || IsComment(line) || IsMetadata(line) || IsDecorationOnly(line))
			{
				continue;
			}

			found |= line.ContainsAny(BoxChars);
			var branch = line.IndexOfAny(BranchChars);
			if (width == 0 && branch >= 0 && Column(line, branch) > 0)
			{
				width = Column(line, branch);
			}
		}

		if (width == 0)
		{
			width = TabWidth;
		}

		return found;
	}

	private static void Emit(ReadOnlySpan<char> line, int number, ref PooledList<char> output, ref PooledList<int> lines, ref bool first)
	{
		StartLine(number, ref output, ref lines, ref first);
		output.AddRange(line);
	}

	private static void StartLine(int number, ref PooledList<char> output, ref PooledList<int> lines, ref bool first)
	{
		if (!first)
		{
			output.Add('\n');
		}

		first = false;
		lines.Add(number);
	}

	/// <summary>The column of <paramref name="index"/> with each tab before it four columns.</summary>
	private static int Column(ReadOnlySpan<char> line, int index) => index + ((TabWidth - 1) * line[..index].Count('\t'));

	/// <summary><c>/^\s*%%/</c>.</summary>
	private static bool IsComment(ReadOnlySpan<char> line) => TrimStart(line).StartsWith("%%");

	/// <summary><c>/^\s*(title[\t ]|accTitle[\t ]*:|accDescr[\t ]*[:{])/</c>.</summary>
	private static bool IsMetadata(ReadOnlySpan<char> line)
	{
		var text = TrimStart(line);
		if (text.StartsWith("title"))
		{
			return text.Length > 5 && text[5] is '\t' or ' ';
		}

		if (text.StartsWith("accTitle"))
		{
			return SkipBlanks(text[8..]).StartsWith(":");
		}

		if (text.StartsWith("accDescr"))
		{
			var rest = SkipBlanks(text[8..]);
			return !rest.IsEmpty && rest[0] is ':' or '{';
		}

		return false;
	}

	/// <summary><c>/^[\s│┃]+$/</c>.</summary>
	private static bool IsDecorationOnly(ReadOnlySpan<char> line)
	{
		foreach (var c in line)
		{
			if (c is not ('│' or '┃') && !PreambleParser.IsSpace(c))
			{
				return false;
			}
		}

		return !line.IsEmpty;
	}

	/// <summary><c>/^[\s─━│┃└┗├┣]+$/</c>.</summary>
	private static bool IsDecoration(ReadOnlySpan<char> line)
	{
		foreach (var c in line)
		{
			if (!BoxChars.Contains(c) && !PreambleParser.IsSpace(c))
			{
				return false;
			}
		}

		return !line.IsEmpty;
	}

	private static ReadOnlySpan<char> SkipBlanks(ReadOnlySpan<char> text) => text.TrimStart(" \t");

	/// <summary>JavaScript's <c>trim</c>.</summary>
	private static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text) => TrimEnd(TrimStart(text));

	private static ReadOnlySpan<char> TrimStart(ReadOnlySpan<char> text)
	{
		var start = 0;
		while (start < text.Length && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		return text[start..];
	}

	private static ReadOnlySpan<char> TrimEnd(ReadOnlySpan<char> text)
	{
		var end = text.Length;
		while (end > 0 && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[..end];
	}

	/// <summary>The lines of a text, split at each <c>\n</c> as <c>split('\n')</c> splits it, as start and end offsets.</summary>
	private readonly ref struct LineRanges(ReadOnlySpan<char> text)
	{
		private readonly ReadOnlySpan<char> _text = text;

		public Enumerator GetEnumerator() => new(_text);

		public ref struct Enumerator(ReadOnlySpan<char> text)
		{
			private readonly ReadOnlySpan<char> _text = text;
			private int _next;
			private bool _done;

			public (int Start, int End) Current { get; private set; }

			public bool MoveNext()
			{
				if (_done)
				{
					return false;
				}

				var start = _next;
				var newline = _text[start..].IndexOf('\n');
				if (newline < 0)
				{
					Current = (start, _text.Length);
					_done = true;
					return true;
				}

				Current = (start, start + newline);
				_next = start + newline + 1;
				return true;
			}
		}
	}
}
