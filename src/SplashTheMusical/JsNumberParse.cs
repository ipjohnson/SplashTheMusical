namespace SplashTheMusical;

/// <summary>
/// Reads a decimal number without <see cref="double.Parse(ReadOnlySpan{char}, IFormatProvider?)"/> when the result is
/// exact: an optional sign, digits with at most one point, and an optional exponent, whose digits make an integer of
/// at most 2^53 and whose power of ten is at most 22. Such a number is the integer times or divided by an exact power
/// of ten, so one rounding gives the double <c>double.Parse</c> gives. Native AOT runs <c>double.Parse</c> without the
/// profile the JIT compiles it with, and the number writers read back the numbers they wrote in this form.
/// </summary>
internal static class JsNumberParse
{
	private const ulong MaxExact = 1UL << 53;

	// An array, not a span of constants: an unoptimized build allocates for each RuntimeHelpers.CreateSpan.
	private static readonly double[] PowersOfTen =
	[
		1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11,
		1e12, 1e13, 1e14, 1e15, 1e16, 1e17, 1e18, 1e19, 1e20, 1e21, 1e22,
	];

	/// <summary>Reads <paramref name="text"/> when its value is exact, and otherwise returns <c>false</c>.</summary>
	public static bool TryExact(ReadOnlySpan<char> text, out double value)
	{
		value = 0;
		var at = 0;
		var negative = false;
		if (at < text.Length && text[at] is '-' or '+')
		{
			negative = text[at] == '-';
			at++;
		}

		ulong digits = 0;
		var count = 0;
		var scale = 0;
		var point = false;
		for (; at < text.Length; at++)
		{
			var c = text[at];
			if (char.IsAsciiDigit(c))
			{
				if (digits > (MaxExact - 9) / 10)
				{
					return false;
				}

				digits = (digits * 10) + (uint)(c - '0');
				count++;
				if (point)
				{
					scale--;
				}
			}
			else if (c == '.' && !point)
			{
				point = true;
			}
			else
			{
				break;
			}
		}

		if (count == 0)
		{
			return false;
		}

		if (at < text.Length && text[at] is 'e' or 'E')
		{
			at++;
			var exponentNegative = false;
			if (at < text.Length && text[at] is '-' or '+')
			{
				exponentNegative = text[at] == '-';
				at++;
			}

			var exponent = 0;
			var exponentDigits = 0;
			for (; at < text.Length && char.IsAsciiDigit(text[at]); at++)
			{
				if (exponent > 1000)
				{
					return false;
				}

				exponent = (exponent * 10) + (text[at] - '0');
				exponentDigits++;
			}

			if (exponentDigits == 0)
			{
				return false;
			}

			scale += exponentNegative ? -exponent : exponent;
		}

		if (at != text.Length || scale < -22 || scale > 22)
		{
			return false;
		}

		var magnitude = scale >= 0 ? digits * PowersOfTen[scale] : digits / PowersOfTen[-scale];
		value = negative ? -magnitude : magnitude;
		return true;
	}
}
