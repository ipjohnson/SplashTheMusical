using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The place of an error as langium's <c>MermaidParseError</c> words it. Its message names the place of each problem, and
/// the diagnostic is put over the first one.
/// </summary>
internal static class LangiumError
{
	private const string OffsetMarker = "at offset: ";
	private const string SkippedMarker = ", skipped ";

	/// <summary>
	/// Adds <paramref name="message"/> over the characters <paramref name="lexerError"/> skipped, or else over the parser's
	/// token of <paramref name="tokenLength"/> at <paramref name="tokenStart"/>, which is -1 when the parser refused
	/// nothing. The offsets are in <paramref name="text"/>, the body as the lexer read it. <paramref name="lines"/> gives
	/// the body's line of each line of <paramref name="text"/> when a step before the lexer moved them.
	/// </summary>
	public static void Add(
		DiagramParseContext context,
		string message,
		ReadOnlySpan<char> source,
		ReadOnlySpan<char> text,
		string? lexerError,
		int tokenStart,
		int tokenLength,
		ReadOnlySpan<int> lines = default)
	{
		int start;
		int length;
		if (Skipped(lexerError) is { } skipped)
		{
			(start, length) = skipped;
		}
		else if (tokenStart >= 0)
		{
			start = Math.Min(tokenStart, text.Length);
			length = DiagramParseContext.TokenLength(text, tokenStart, tokenLength);
		}
		else
		{
			var (bodyLine, bodyColumn) = TextPosition.Of(source, context.BodyStart);
			context.AddError(message, bodyLine, bodyColumn);
			return;
		}

		var (line, column) = TextPosition.Of(text, start);
		if (line >= 1 && line <= lines.Length)
		{
			line = lines[line - 1];
		}

		context.AddError(message, line + TextPosition.Of(source, context.BodyStart).Line - 1, column, length);
	}

	/// <summary>
	/// The offset and the count of characters that the first lexer error in <paramref name="message"/> names, as
	/// <c>at offset: 12, skipped 2 characters</c>, or <c>null</c> when it names none.
	/// </summary>
	public static (int Offset, int Length)? Skipped(string? message)
	{
		if (message is null)
		{
			return null;
		}

		var at = message.IndexOf(OffsetMarker, StringComparison.Ordinal);
		if (at < 0)
		{
			return null;
		}

		at += OffsetMarker.Length;
		var comma = message.IndexOf(SkippedMarker, at, StringComparison.Ordinal);
		if (comma < 0 || !int.TryParse(message.AsSpan(at, comma - at), NumberStyles.None, CultureInfo.InvariantCulture, out var offset))
		{
			return null;
		}

		var count = comma + SkippedMarker.Length;
		var end = count;
		while (end < message.Length && char.IsAsciiDigit(message[end]))
		{
			end++;
		}

		return int.TryParse(message.AsSpan(count, end - count), NumberStyles.None, CultureInfo.InvariantCulture, out var skipped)
			? (offset, skipped)
			: null;
	}
}
