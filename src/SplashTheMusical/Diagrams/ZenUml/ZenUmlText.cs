using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>The text functions of <c>@zenuml/core</c>.</summary>
internal static class ZenUmlText
{
	/// <summary><see cref="Format(ReadOnlySpan{char}, ref PooledList{char})"/> as a string.</summary>
	public static string Format(ReadOnlySpan<char> text)
	{
		var output = new PooledList<char>(text.Length);
		try
		{
			Format(text, ref output);
			return new string(output.AsSpan());
		}
		finally
		{
			output.Dispose();
		}
	}

	/// <summary>
	/// <c>formatText</c> of <c>StringUtil.ts</c>, which <c>getFormattedText</c> runs on a rule's text: each run of space
	/// becomes one space, the space around <c>,</c>, <c>;</c> and <c>.</c>, around <c>(</c> and before <c>)</c> goes,
	/// then the space at the end, then the quotes around the whole text.
	/// </summary>
	public static void Format(ReadOnlySpan<char> text, ref PooledList<char> output)
	{
		var start = output.Count;
		var collapsed = new PooledList<char>(text.Length);
		try
		{
			foreach (var c in text)
			{
				if (!PreambleParser.IsSpace(c))
				{
					collapsed.Add(c);
				}
				else if (collapsed.Count == 0 || collapsed[collapsed.Count - 1] != ' ')
				{
					collapsed.Add(' ');
				}
			}

			var spaced = collapsed.AsSpan();
			var punctuated = new PooledList<char>(spaced.Length);
			try
			{
				for (var i = 0; i < spaced.Length; i++)
				{
					if (spaced[i] != ' ' || !((i > 0 && spaced[i - 1] is ',' or ';' or '.') || (i + 1 < spaced.Length && spaced[i + 1] is ',' or ';' or '.')))
					{
						punctuated.Add(spaced[i]);
					}
				}

				var marked = punctuated.AsSpan();
				for (var i = 0; i < marked.Length; i++)
				{
					if (marked[i] != ' ' || !((i > 0 && marked[i - 1] == '(') || (i + 1 < marked.Length && marked[i + 1] is '(' or ')')))
					{
						output.Add(marked[i]);
					}
				}
			}
			finally
			{
				punctuated.Dispose();
			}
		}
		finally
		{
			collapsed.Dispose();
		}

		if (output.Count > start && output[output.Count - 1] == ' ')
		{
			output.Truncate(output.Count - 1);
		}

		var formatted = output.AsSpan()[start..];
		if (formatted.Length >= 2 && formatted[0] == '"' && formatted[^1] == '"')
		{
			formatted[1..^1].CopyTo(formatted);
			output.Truncate(output.Count - 2);
		}
	}

	/// <summary>
	/// The text of each line <c>renderComment</c> draws for a comment, which it reads with <c>marked</c> and line
	/// breaks on: <c>**strong**</c>, <c>*emphasis*</c>, their <c>_</c> forms and <c>`code`</c> lose their marks, and
	/// a line that starts a heading, a list or a quote stays as written, as <c>marked</c>'s raw text of the block.
	/// Blank lines are dropped.
	/// </summary>
	public static List<string> MarkdownLines(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		var lines = new List<string>();
		foreach (var line in text.Split('\n'))
		{
			if (Trim(line).IsEmpty)
			{
				continue;
			}

			lines.Add(StartsBlock(line) ? line : Inline(line));
		}

		return lines;
	}

	private static bool StartsBlock(string line)
	{
		var at = 0;
		while (at < line.Length && at < 3 && line[at] == ' ')
		{
			at++;
		}

		var rest = line.AsSpan(at);
		if (rest.Length == 0)
		{
			return false;
		}

		if (rest[0] is '#' or '>')
		{
			return true;
		}

		if (rest[0] is '-' or '*' or '+')
		{
			return rest.Length == 1 || rest[1] is ' ' or '\t';
		}

		var digits = 0;
		while (digits < rest.Length && digits < 9 && char.IsAsciiDigit(rest[digits]))
		{
			digits++;
		}

		return digits > 0 && digits < rest.Length && rest[digits] is '.' or ')' && (digits + 1 == rest.Length || rest[digits + 1] is ' ' or '\t');
	}

	/// <summary><c>marked</c>'s inline tokens, with the marks of strong, emphasis and code spans taken out.</summary>
	private static string Inline(string text)
	{
		var output = new System.Text.StringBuilder(text.Length);
		var at = 0;
		while (at < text.Length)
		{
			var c = text[at];
			if (c == '\\' && at + 1 < text.Length && text[at + 1] is > ' ' and < '\u007f' && !char.IsAsciiLetterOrDigit(text[at + 1]))
			{
				output.Append(c).Append(text[at + 1]);
				at += 2;
				continue;
			}

			if (c == '`')
			{
				var run = Run(text, at, '`');
				var close = text.IndexOf(new string('`', run), at + run, StringComparison.Ordinal);
				while (close >= 0 && (close + run < text.Length && text[close + run] == '`'))
				{
					close = text.IndexOf(new string('`', run), close + Run(text, close, '`'), StringComparison.Ordinal);
				}

				if (close < 0)
				{
					output.Append('`', run);
					at += run;
					continue;
				}

				var code = text.AsSpan(at + run, close - at - run);
				if (code.Length > 2 && code[0] == ' ' && code[^1] == ' ' && !code.Trim(' ').IsEmpty)
				{
					code = code[1..^1];
				}

				output.Append(code);
				at = close + run;
				continue;
			}

			if (c is '*' or '_' && Emphasis(text, at) is var (inner, end))
			{
				output.Append(Inline(inner));
				at = end;
				continue;
			}

			output.Append(c);
			at++;
		}

		return output.ToString();
	}

	/// <summary>Strong or emphasis that opens at <paramref name="at"/>: its inner text and where it ends, or <c>null</c>.</summary>
	private static (string Inner, int End)? Emphasis(string text, int at)
	{
		var mark = text[at];
		var run = Run(text, at, mark);
		if (mark == '_' && at > 0 && char.IsLetterOrDigit(text[at - 1]))
		{
			return null;
		}

		for (var width = Math.Min(run, 2); width >= 1; width--)
		{
			var open = at + width;
			if (open >= text.Length || PreambleParser.IsSpace(text[open]))
			{
				continue;
			}

			var delimiter = new string(mark, width);
			for (var close = text.IndexOf(delimiter, open + 1, StringComparison.Ordinal); close >= 0; close = text.IndexOf(delimiter, close + 1, StringComparison.Ordinal))
			{
				var end = close + width;
				if (PreambleParser.IsSpace(text[close - 1]) || (end < text.Length && text[end] == mark && width == 1))
				{
					continue;
				}

				if (mark == '_' && end < text.Length && char.IsLetterOrDigit(text[end]))
				{
					continue;
				}

				return (text[open..close], end);
			}
		}

		return null;
	}

	private static int Run(string text, int at, char c)
	{
		var end = at;
		while (end < text.Length && text[end] == c)
		{
			end++;
		}

		return end - at;
	}

	/// <summary>JavaScript's <c>trim</c>.</summary>
	public static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text)
	{
		var start = 0;
		while (start < text.Length && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		var end = text.Length;
		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}
}
