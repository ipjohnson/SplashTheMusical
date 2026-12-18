using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// The value converters of the railroad grammars, <c>RailroadValueConverter</c>, <c>RailroadEbnfValueConverter</c>,
/// <c>RailroadPegValueConverter</c> and <c>RailroadAbnfValueConverter</c>: a string is read by
/// <c>decodeEscapedString</c>, and so is a title that starts and ends with the same quote. ABNF reads both without
/// escapes, as the text between the quotes.
/// </summary>
internal static class RailroadText
{
	/// <summary>Whether <c>runConverter</c> reads the converted title <paramref name="title"/> as a quoted string.</summary>
	public static bool IsQuoted(ReadOnlySpan<char> title) =>
		!title.IsEmpty && title[0] is '"' or '\'' && title[^1] == title[0];

	/// <summary>
	/// The value of the quoted <paramref name="quoted"/> in <paramref name="notation"/>: <see cref="Unescape"/>, or in
	/// ABNF the text between the first and the last character.
	/// </summary>
	public static void Unquote(ReadOnlySpan<char> quoted, RailroadNotation notation, ref PooledList<char> output)
	{
		if (notation != RailroadNotation.Abnf)
		{
			Unescape(quoted, ref output);
		}
		else if (quoted.Length >= 2)
		{
			output.AddRange(quoted[1..^1]);
		}
	}

	/// <summary>
	/// The text of the special node <c>transformPrefix</c> gives the db for <paramref name="lookahead"/>: the operator
	/// and <c>nodeToLabel</c> of the element, which is a terminal in double quotes, a nonterminal's name, a special
	/// node's text, and <c>(...)</c> for any other expression.
	/// </summary>
	public static string LookaheadText(RailroadLookahead lookahead)
	{
		ArgumentNullException.ThrowIfNull(lookahead);
		var label = lookahead.Element switch
		{
			RailroadTerminal terminal => "\"" + terminal.Value + "\"",
			RailroadNonterminal nonterminal => nonterminal.Name,
			RailroadSpecial special => special.Text,
			RailroadLookahead inner => LookaheadText(inner),
			_ => "(...)",
		};
		return (lookahead.Negative ? "!" : "&") + label;
	}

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
				var escaped = content[at];
				output.Add(escaped switch
				{
					'n' => '\n',
					'r' => '\r',
					't' => '\t',
					_ => escaped,
				});
				continue;
			}

			output.Add(c);
		}
	}
}
