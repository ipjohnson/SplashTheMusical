using System.Globalization;

namespace SplashTheMusical.Layout.Paths;

/// <summary>
/// Formats a double as JavaScript's <c>Number.prototype.toString</c> does, the shortest digits that round-trip. The
/// layout project cannot reference the core, so this is a copy of the core's <c>JsNumber</c>, and a test holds the two
/// to the same output.
/// </summary>
internal static class JsNumber
{
	/// <summary>The most characters <see cref="Format"/> writes.</summary>
	public const int MaxLength = 32;

	public static string ToString(double value)
	{
		Span<char> text = stackalloc char[MaxLength];
		return new string(text[..Format(value, text)]);
	}

	/// <summary>Writes <paramref name="value"/> to <paramref name="destination"/>, which holds at least <see cref="MaxLength"/> characters, and returns the count written.</summary>
	public static int Format(double value, Span<char> destination)
	{
		if (double.IsNaN(value))
		{
			return Copy("NaN", destination);
		}

		if (double.IsInfinity(value))
		{
			return Copy(value > 0 ? "Infinity" : "-Infinity", destination);
		}

		if (value == 0)
		{
			return Copy("0", destination);
		}

		return TryFormatDecimal(value, destination) is var written and > 0 ? written : FormatShortest(value, destination);
	}

	/// <summary>The powers of ten <see cref="TryFormatDecimal"/> scales by, each exact as a double.</summary>
	private static readonly double[] Scales = [1, 10, 100, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8];

	private static readonly long[] LongScales = [1, 10, 100, 1_000, 10_000, 100_000, 1_000_000, 10_000_000, 100_000_000];

	/// <summary>
	/// Writes a value that is the double nearest to m / 10^k, with m an integer under 10^15 and k at most 8, and returns
	/// the count written, or returns 0 for any other value. Such a decimal has at most 15 significant digits, and two
	/// decimals of at most 15 digits are never the same double, so it is the shortest that round-trips. A value of at
	/// least 10^-6 and under 10^15 is one JavaScript writes without an exponent.
	/// </summary>
	private static int TryFormatDecimal(double value, Span<char> destination)
	{
		var magnitude = Math.Abs(value);
		if (!(magnitude >= 1e-6 && magnitude < 1e15))
		{
			return 0;
		}

		for (var k = 0; k < Scales.Length; k++)
		{
			var scaled = magnitude * Scales[k];
			if (scaled >= 1e15)
			{
				return 0;
			}

			if (scaled != Math.Floor(scaled) || scaled / Scales[k] != magnitude)
			{
				continue;
			}

			var m = (long)scaled;
			var decimals = k;
			while (decimals > 0 && m % 10 == 0)
			{
				m /= 10;
				decimals--;
			}

			var at = 0;
			if (value < 0)
			{
				destination[at++] = '-';
			}

			var scale = LongScales[decimals];
			var whole = m / scale;
			whole.TryFormat(destination[at..], out var written, provider: CultureInfo.InvariantCulture);
			at += written;
			if (decimals == 0)
			{
				return at;
			}

			destination[at++] = '.';
			var fraction = m - (whole * scale);
			for (var i = decimals - 1; i >= 0; i--)
			{
				destination[at + i] = (char)('0' + (fraction % 10));
				fraction /= 10;
			}

			return at + decimals;
		}

		return 0;
	}

	/// <summary>
	/// <see cref="Format"/> through .NET's shortest round-trip digits, for a finite value other than 0. It is internal so
	/// that a test can hold <see cref="TryFormatDecimal"/> to it.
	/// </summary>
	internal static int FormatShortest(double value, Span<char> destination)
	{
		// .NET's "R" gives the shortest round-trip digits, in its own layout, such as 1E+21 or 1E-07.
		Span<char> buffer = stackalloc char[MaxLength];
		Math.Abs(value).TryFormat(buffer, out var length, "R", CultureInfo.InvariantCulture);
		ReadOnlySpan<char> text = buffer[..length];
		var exponentAt = text.IndexOf('E');
		if (exponentAt < 0)
		{
			// "R" writes no exponent only on a value JavaScript also writes without one, and then in the same digits.
			var sign = 0;
			if (value < 0)
			{
				destination[sign++] = '-';
			}

			return sign + Copy(text, destination[sign..]);
		}

		var exponent = int.Parse(text[(exponentAt + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
		var mantissa = text[..exponentAt];
		var dot = mantissa.IndexOf('.');
		Span<char> digitBuffer = stackalloc char[MaxLength];
		var count = 0;
		foreach (var c in mantissa)
		{
			if (c != '.')
			{
				digitBuffer[count++] = c;
			}
		}

		ReadOnlySpan<char> digits = digitBuffer[..count];
		var integerLength = dot < 0 ? mantissa.Length : dot;
		var leading = 0;
		while (leading < digits.Length - 1 && digits[leading] == '0')
		{
			leading++;
		}

		digits = digits[leading..].TrimEnd('0');

		// The value is 0.digits times 10 to the power n, as in ECMA-262's Number::toString.
		var n = integerLength - leading + exponent;
		var k = digits.Length;
		var at = 0;
		if (value < 0)
		{
			destination[at++] = '-';
		}

		if (k <= n && n <= 21)
		{
			at += Copy(digits, destination[at..]);
			destination.Slice(at, n - k).Fill('0');
			return at + n - k;
		}

		if (0 < n && n <= 21)
		{
			at += Copy(digits[..n], destination[at..]);
			destination[at++] = '.';
			return at + Copy(digits[n..], destination[at..]);
		}

		if (-6 < n && n <= 0)
		{
			destination[at++] = '0';
			destination[at++] = '.';
			destination.Slice(at, -n).Fill('0');
			at += -n;
			return at + Copy(digits, destination[at..]);
		}

		destination[at++] = digits[0];
		if (k > 1)
		{
			destination[at++] = '.';
			at += Copy(digits[1..], destination[at..]);
		}

		var power = n - 1;
		destination[at++] = 'e';
		destination[at++] = power < 0 ? '-' : '+';
		Math.Abs(power).TryFormat(destination[at..], out var written, provider: CultureInfo.InvariantCulture);
		return at + written;
	}

	private static int Copy(ReadOnlySpan<char> text, Span<char> destination)
	{
		text.CopyTo(destination);
		return text.Length;
	}
}
