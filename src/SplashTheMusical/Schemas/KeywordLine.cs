using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Schemas;

/// <summary>The line that holds only a type's keyword, such as <c>jsonschema</c> or <c>avro</c>, before a schema.</summary>
internal static class KeywordLine
{
	/// <summary>Whether <paramref name="text"/> starts with <paramref name="keyword"/>, which ends at a space or the end.</summary>
	public static bool Starts(ReadOnlySpan<char> text, string keyword) =>
		text.StartsWith(keyword, StringComparison.Ordinal) && (text.Length == keyword.Length || char.IsWhiteSpace(text[keyword.Length]));

	/// <summary>
	/// The offset of the line after the keyword line, whose keyword starts at <paramref name="at"/> of
	/// <paramref name="source"/>, or -1 with an error when the line holds more than the keyword.
	/// </summary>
	public static int After(ReadOnlySpan<char> source, int at, string keyword, DiagramParseContext context)
	{
		at += keyword.Length;
		while (at < source.Length && source[at] is ' ' or '\t')
		{
			at++;
		}

		if (at == source.Length)
		{
			return at;
		}

		if (source[at] is not ('\r' or '\n'))
		{
			var (line, column) = TextPosition.Of(source, at);
			context.AddError($"The keyword line holds only '{keyword}', and the schema starts on the next line.", line, column, DiagramParseContext.TokenLength(source, at, 1));
			return -1;
		}

		return at + (source[at] == '\r' && at + 1 < source.Length && source[at + 1] == '\n' ? 2 : 1);
	}
}
