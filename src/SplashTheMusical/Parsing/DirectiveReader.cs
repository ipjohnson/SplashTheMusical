namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads a <c>%%{ ... }%%</c> directive the way mermaid.js's <c>detectDirective</c> does in
/// <c>packages/mermaid/src/utils.ts</c>. Its pattern is
/// <c>%%{\s*(?:(\w+)\s*:|(\w+))\s*(?:(\w+)|((?:(?!}%%).|\r?\n)*))?\s*(?:}%%)?</c>. One word after the colon is kept as a
/// string. Anything else up to <c>}%%</c> has every <c>'</c> replaced with <c>"</c> and is parsed as JSON, here with
/// <see cref="DirectiveJson"/>. The closing <c>}%%</c> is optional, as in the pattern.
/// </summary>
internal static class DirectiveReader
{
	private const string Close = "}%%";

	/// <summary>
	/// Reads the directive at the cursor, which is at <c>%%{</c>. Returns <c>false</c>, without moving, when no type name
	/// follows <c>%%{</c>, because mermaid.js does not treat that as a directive. Otherwise moves past the directive and
	/// returns <c>true</c>. When the arguments are not valid JSON, which mermaid.js logs and ignores,
	/// <paramref name="directive"/> holds them in <see cref="MermaidDirective.InvalidArguments"/> and
	/// <paramref name="diagnostics"/> gets a warning.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">The JSON nests deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>.</exception>
	public static bool TryRead(
		ref SourceCursor cursor,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits limits,
		out MermaidDirective? directive)
	{
		directive = null;
		var source = cursor.Remaining;
		var typeStart = SkipSpace(source, 3);
		var typeEnd = SkipWord(source, typeStart);
		if (typeEnd == typeStart)
		{
			return false;
		}

		var type = source[typeStart..typeEnd].ToString();
		var afterType = SkipSpace(source, typeEnd);
		if (afterType < source.Length && source[afterType] == ':')
		{
			afterType++;
		}

		var argumentsStart = SkipSpace(source, afterType);
		var wordEnd = SkipWord(source, argumentsStart);
		var line = cursor.Line;
		var column = cursor.Column;
		MermaidValue? arguments = null;
		int end;
		if (wordEnd > argumentsStart)
		{
			arguments = MermaidValue.FromString(source[argumentsStart..wordEnd].ToString());
			end = SkipSpace(source, wordEnd);
		}
		else
		{
			var close = source[argumentsStart..].IndexOf(Close, StringComparison.Ordinal);
			end = close < 0 ? source.Length : argumentsStart + close;
			var json = source[argumentsStart..end].Trim();
			if (!json.IsEmpty && !DirectiveJson.TryRead(json, limits.MaxRecursionDepth, line, column, out arguments, out var error))
			{
				var length = EndAfterClose(source, end);
				diagnostics.Add(new MermaidDiagnostic(
					DiagnosticSeverity.Warning,
					$"The '{type}' directive is ignored because its arguments are not valid JSON. {error}",
					line,
					column)
				{ Length = length });
				cursor.Advance(length);
				directive = new MermaidDirective(type, null) { InvalidArguments = json.ToString() };
				return true;
			}
		}

		cursor.Advance(EndAfterClose(source, end));
		directive = new MermaidDirective(type, arguments);
		return true;
	}

	/// <summary>
	/// The length of the directive pattern's match at the start of <paramref name="source"/>, which is what mermaid.js's
	/// <c>removeDirectives</c> takes out, or 0 when the source does not start with <c>%%{</c> and a type name.
	/// </summary>
	public static int MatchLength(ReadOnlySpan<char> source)
	{
		if (!source.StartsWith("%%{", StringComparison.Ordinal))
		{
			return 0;
		}

		var typeStart = SkipSpace(source, 3);
		var typeEnd = SkipWord(source, typeStart);
		if (typeEnd == typeStart)
		{
			return 0;
		}

		var afterType = SkipSpace(source, typeEnd);
		if (afterType < source.Length && source[afterType] == ':')
		{
			afterType++;
		}

		var argumentsStart = SkipSpace(source, afterType);
		var wordEnd = SkipWord(source, argumentsStart);
		int end;
		if (wordEnd > argumentsStart)
		{
			end = SkipSpace(source, wordEnd);
		}
		else
		{
			var close = source[argumentsStart..].IndexOf(Close, StringComparison.Ordinal);
			end = close < 0 ? source.Length : argumentsStart + close;
		}

		return EndAfterClose(source, end);
	}

	private static int EndAfterClose(ReadOnlySpan<char> source, int end) =>
		source[end..].StartsWith(Close, StringComparison.Ordinal) ? end + Close.Length : end;

	/// <summary>JavaScript's <c>\s*</c>.</summary>
	private static int SkipSpace(ReadOnlySpan<char> source, int start)
	{
		var i = start;
		while (i < source.Length && (char.IsWhiteSpace(source[i]) || source[i] == (char)0xFEFF))
		{
			i++;
		}

		return i;
	}

	/// <summary>JavaScript's <c>\w+</c>, which is ASCII only.</summary>
	private static int SkipWord(ReadOnlySpan<char> source, int start)
	{
		var i = start;
		while (i < source.Length && (char.IsAsciiLetterOrDigit(source[i]) || source[i] == '_'))
		{
			i++;
		}

		return i;
	}
}
