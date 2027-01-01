using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>A line of a figure that is not blank, a comment or a directive.</summary>
internal readonly struct FigureLine(int start, int end, int indent, int line)
{
	/// <summary>The offset in the source of the first character that is not space.</summary>
	public int Start { get; } = start;

	/// <summary>The offset after the last character that is not space.</summary>
	public int End { get; } = end;

	/// <summary>The spaces before <see cref="Start"/>.</summary>
	public int Indent { get; } = indent;

	public int Line { get; } = line;
}

/// <summary>
/// Splits a figure into its lines. An indent says which line another belongs to, so a line is the token the reader
/// walks, and <see cref="FigureSyntax"/> splits one.
/// </summary>
internal static class FigureLexer
{
	/// <summary>
	/// Adds the lines from <see cref="DiagramParseContext.BodyStart"/> on, the keyword line first. Returns <c>false</c>
	/// with an error in <paramref name="problems"/> where the lines after it cannot be told apart.
	/// </summary>
	public static bool Read(ReadOnlySpan<char> source, DiagramParseContext context, ref PooledList<FigureLine> lines, List<MermaidDiagnostic> problems)
	{
		var guard = ResourceGuard.Start(source, context);
		var cursor = new SourceCursor(source);
		cursor.Advance(context.BodyStart);
		while (!cursor.IsAtEnd)
		{
			if (!ReadLine(ref cursor, ref lines, problems))
			{
				return false;
			}

			guard.Statement(cursor);
			_ = cursor.SkipLineBreak();
		}

		return true;
	}

	/// <summary>Reads to the next line break, and adds the line when it holds something.</summary>
	private static bool ReadLine(ref SourceCursor cursor, ref PooledList<FigureLine> lines, List<MermaidDiagnostic> problems)
	{
		var column = cursor.Column;
		var hasTab = SkipSpace(ref cursor);
		var afterDirective = false;
		while (DirectiveReader.MatchLength(cursor.Remaining) is > 0 and var directive)
		{
			cursor.Advance(directive);
			_ = SkipSpace(ref cursor);
			afterDirective = true;
		}

		if (cursor.IsAtComment)
		{
			_ = cursor.ReadComment();
			return true;
		}

		var (line, at) = (cursor.Line, cursor.Column);
		var token = cursor.ReadToEndOfLine(TokenKind.Identifier);
		var text = cursor.Source.Slice(token.Start, token.Length);
		var length = text.Length;
		while (length > 0 && PreambleParser.IsSpace(text[length - 1]))
		{
			length--;
		}

		if (length == 0)
		{
			return true;
		}

		var opening = afterDirective ? 0 : text.IndexOf("%%{", StringComparison.Ordinal);
		if (opening >= 0)
		{
			problems.Add(new MermaidDiagnostic(
				DiagnosticSeverity.Error,
				"'%%{' starts a directive, which stands on a line of its own.",
				line,
				at + opening)
			{ Code = FigureProblems.InvalidLine, Length = afterDirective ? length : 3 });
			return false;
		}

		if (hasTab && lines.Count > 0)
		{
			problems.Add(new MermaidDiagnostic(
				DiagnosticSeverity.Error,
				"The line is indented with something other than spaces. Write two spaces for each level, and no tab.",
				line,
				column)
			{ Code = FigureProblems.InvalidIndent, Length = at - column });
			return false;
		}

		lines.Add(new FigureLine(token.Start, token.Start + length, at - 1, line));
		return true;
	}

	/// <summary>Skips the space up to the next line break, and says whether any of it is not a space character.</summary>
	private static bool SkipSpace(ref SourceCursor cursor)
	{
		var other = false;
		while (!cursor.IsAtEnd && cursor.Current is not ('\n' or '\r') && PreambleParser.IsSpace(cursor.Current))
		{
			other |= cursor.Current != ' ';
			cursor.Advance(1);
		}

		return other;
	}
}
