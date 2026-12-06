using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// The value converters of the railroad grammars, <c>RailroadValueConverter</c> and <c>RailroadEbnfValueConverter</c>:
/// a string is read by <c>decodeEscapedString</c>, and so is a title that starts and ends with the same quote.
/// </summary>
internal static class RailroadText
{
	/// <summary>Whether <c>runConverter</c> reads the converted title <paramref name="title"/> as a quoted string.</summary>
	public static bool IsQuoted(ReadOnlySpan<char> title) =>
		!title.IsEmpty && title[0] is '"' or '\'' && title[^1] == title[0];

	/// <summary>
	/// <c>decodeEscapedString</c>: the text between the first and the last character, with <c>\n</c>, <c>\r</c> and
	/// <c>\t</c> read as their characters, any other escaped character as itself, and a last <c>\</c> kept.
	/// </summary>
	public static void Unescape(ReadOnlySpan<char> quoted, ref PooledList<char> output)
	{
		var content = quoted.Length < 2 ? [] : quoted[1..^1];
		for (var at = 0; at < content.Length; at++)
		{
			var c = content[at];
			if (c == '\\' && at + 1 < content.Length)
			{
				at++;
				output.Add(content[at] switch
				{
					'n' => '\n',
					'r' => '\r',
					't' => '\t',
					var other => other,
				});
				continue;
			}

			output.Add(c);
		}
	}
}
