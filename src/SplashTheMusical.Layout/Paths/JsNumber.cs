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

		return TryFormatScaled(value, destination, out var written) ? written : FormatRoundTrip(value, destination);
	}

	// An integer of at most 2^50 divided by an exact power of ten: one unit of the integer is wider than the values that
	// read back as the double, so only one integer at the smallest such power reads back, and its digits are the
	// shortest. From 1e-6 up, JavaScript writes such a value without an exponent.
	private const double ScaledLimit = 1L << 50;

	// Arrays, not spans of constants: an unoptimized build allocates for each RuntimeHelpers.CreateSpan.
	private static readonly double[] PowersOfTen = [1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11, 1e12, 1e13, 1e14, 1e15];

	private static readonly long[] IntegerPowersOfTen =
	[
		1, 10, 100, 1_000, 10_000, 100_000, 1_000_000, 10_000_000, 100_000_000, 1_000_000_000, 10_000_000_000,
		100_000_000_000, 1_000_000_000_000, 10_000_000_000_000, 100_000_000_000_000, 1_000_000_000_000_000,
	];

	private static bool TryFormatScaled(double value, Span<char> destination, out int written)
	{
		written = 0;
		var magnitude = Math.Abs(value);
		if (!(magnitude >= 1e-6 && magnitude < ScaledLimit))
		{
			return false;
		}

		var powers = PowersOfTen;
		for (var scale = 0; scale < powers.Length; scale++)
		{
			var scaled = magnitude * powers[scale];
			if (scaled >= ScaledLimit)
			{
				return false;
			}

			var integer = Math.Round(scaled);
			if (integer / powers[scale] != magnitude)
			{
				continue;
			}

			var at = 0;
			if (value < 0)
			{
				destination[at++] = '-';
			}

			var digits = (long)integer;
			var unit = IntegerPowersOfTen[scale];
			(digits / unit).TryFormat(destination[at..], out var whole, provider: CultureInfo.InvariantCulture);
			at += whole;
			if (scale > 0)
			{
				destination[at++] = '.';
				var fraction = digits % unit;
				for (var place = at + scale - 1; place >= at; place--)
				{
					destination[place] = (char)('0' + (fraction % 10));
					fraction /= 10;
				}

				at += scale;
			}

			written = at;
			return true;
		}

		return false;
	}

	/// <summary><see cref="Format"/> through .NET's round-trip digits, for any finite value other than zero.</summary>
	internal static int FormatRoundTrip(double value, Span<char> destination)
	{
		// .NET's "R" gives the shortest round-trip digits, in its own layout, such as 1E+21 or 1E-07.
		Span<char> buffer = stackalloc char[MaxLength];
		Math.Abs(value).TryFormat(buffer, out var length, "R", CultureInfo.InvariantCulture);
		ReadOnlySpan<char> text = buffer[..length];
		var exponentAt = text.IndexOf('E');
		var exponent = exponentAt < 0 ? 0 : int.Parse(text[(exponentAt + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
		var mantissa = exponentAt < 0 ? text : text[..exponentAt];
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
