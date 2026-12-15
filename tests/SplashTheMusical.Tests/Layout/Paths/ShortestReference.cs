using System.Globalization;

namespace SplashTheMusical.Tests.Layout.Paths;

/// <summary>
/// The layout project's <c>JsNumber</c> as it was before it was written in InauguralSwim's subset: .NET's "R" format,
/// the shortest digits that round-trip, laid out as ECMA-262's Number::toString lays them. The tests hold the subset
/// code to it.
/// </summary>
internal static class ShortestReference
{
	private const int MaxLength = 32;

	/// <summary>JsNumber.Format of a finite value other than 0, through .NET's shortest round-trip digits.</summary>
	public static string Format(double value)
	{
		Span<char> text = stackalloc char[MaxLength];
		return new string(text[..FormatShortest(value, text)]);
	}

	private static int FormatShortest(double value, Span<char> destination)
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
