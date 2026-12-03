using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>The value field as the record's action reads it with <c>parseFloat</c>, and as the writer writes it back.</summary>
internal static class SankeyNumber
{
	/// <summary>
	/// JavaScript's <c>parseFloat</c>: the space at the start skipped, then the longest prefix that is a
	/// <c>StrDecimalLiteral</c>, which is a sign and <c>Infinity</c>, or a sign, digits with an optional <c>.</c> and an
	/// exponent with at least one digit. <see cref="double.NaN"/> when no prefix is one.
	/// </summary>
	public static double ParseFloat(ReadOnlySpan<char> text)
	{
		var at = 0;
		while (at < text.Length && PreambleParser.IsSpace(text[at]))
		{
			at++;
		}

		text = text[at..];
		var end = 0;
		var negative = false;
		if (end < text.Length && text[end] is '+' or '-')
		{
			negative = text[end] == '-';
			end++;
		}

		if (text[end..].StartsWith("Infinity", StringComparison.Ordinal))
		{
			return negative ? double.NegativeInfinity : double.PositiveInfinity;
		}

		var digits = Digits(text, ref end);
		if (end < text.Length && text[end] == '.')
		{
			var point = end;
			end++;
			digits += Digits(text, ref end);
			if (digits == 0)
			{
				end = point;
			}
		}

		if (digits == 0)
		{
			return double.NaN;
		}

		if (end < text.Length && text[end] is 'e' or 'E')
		{
			var exponent = end + 1;
			if (exponent < text.Length && text[exponent] is '+' or '-')
			{
				exponent++;
			}

			if (Digits(text, ref exponent) > 0)
			{
				end = exponent;
			}
		}

		return double.Parse(text[..end], NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// The text <see cref="ParseFloat"/> reads back as <paramref name="value"/>: JavaScript's <c>String</c> of it, and
	/// <c>-0</c> for negative zero, which <c>String</c> writes as <c>0</c>.
	/// </summary>
	public static string Format(double value) =>
		value == 0 && double.IsNegative(value) ? "-0" : JsNumber.ToString(value);

	private static int Digits(ReadOnlySpan<char> text, ref int at)
	{
		var start = at;
		while (at < text.Length && char.IsAsciiDigit(text[at]))
		{
			at++;
		}

		return at - start;
	}
}
