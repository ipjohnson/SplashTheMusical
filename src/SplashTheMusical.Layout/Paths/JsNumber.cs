namespace SplashTheMusical.Layout.Paths;

/// <summary>
/// Formats a double as JavaScript's <c>Number.prototype.toString</c> and <c>toFixed</c> do. The layout project cannot
/// reference the core, so <see cref="Format"/> gives what the core's <c>JsNumber</c> gives, and a test holds the two to
/// the same output. Every number the layout project writes comes from here, in code of InauguralSwim's subset: integer
/// and double arithmetic, with none of .NET's number formatting.
/// </summary>
internal static class JsNumber
{
	/// <summary>The most characters <see cref="Format"/> writes.</summary>
	public const int MaxLength = 32;

	/// <summary>The most characters <see cref="FormatFixed"/> writes: a sign, 21 digits, a point and 100 decimals.</summary>
	public const int MaxFixedLength = 123;

	/// <summary>The most decimals <c>toFixed</c> takes.</summary>
	public const int MaxFixedDigits = 100;

	private const int LimbBits = 27;

	/// <summary>The base of a limb of the integers <see cref="FormatDigits"/> and <see cref="FormatFixed"/> compute with.</summary>
	private const int LimbBase = 134217728;

	private const int MinExponent = -1074;

	private const double Log10Of2 = 0.30102999566398119521373889472449302676818988146210854131;

	private const double TwoTo32 = 4294967296.0;

	private const double TwoTo52 = 4503599627370496.0;

	private const double TwoTo53 = 9007199254740992.0;

	private const double TwoTo61 = 2305843009213693952.0;

	private const double TwoTo85 = 38685626227668133590597632.0;

	public static string ToString(double value)
	{
		Span<char> text = stackalloc char[MaxLength];
		var length = Format(value, text);
		return new string(text[..length]);
	}

	/// <summary>Writes <paramref name="value"/> to <paramref name="destination"/>, which holds at least <see cref="MaxLength"/> characters, and returns the count written.</summary>
	public static int Format(double value, Span<char> destination)
	{
		var word = double.IsNaN(value) ? "NaN"
			: value == double.PositiveInfinity ? "Infinity"
			: value == double.NegativeInfinity ? "-Infinity"
			: value == 0 ? "0"
			: null;
		if (word is not null)
		{
			ReadOnlySpan<char> text = word;
			return Copy(text, destination);
		}

		if (TryFormatDecimal(value, destination) is var written and > 0)
		{
			return written;
		}

		return TryFormatShortest(value, destination) is var shortest and > 0 ? shortest : FormatDigits(value, destination);
	}

	/// <summary><c>value.toFixed(digits)</c>.</summary>
	public static string ToFixed(double value, int digits)
	{
		Span<char> text = stackalloc char[MaxFixedLength];
		var length = FormatFixed(value, digits, text);
		return new string(text[..length]);
	}

	/// <summary>
	/// Writes <c>value.toFixed(digits)</c> to <paramref name="destination"/>, which holds at least
	/// <see cref="MaxFixedLength"/> characters, and returns the count written. The digits are those of the integer nearest
	/// to the value times 10^digits, the larger of two, so the exact value rounds half away from zero.
	/// </summary>
	public static int FormatFixed(double value, int digits, Span<char> destination)
	{
		if (digits < 0 || digits > MaxFixedDigits)
		{
			throw new ArgumentOutOfRangeException(nameof(digits), "toFixed() digits argument must be between 0 and 100");
		}

		var magnitude = Math.Abs(value);
		if (double.IsNaN(value) || !(magnitude < 1e21))
		{
			return Format(value, destination);
		}

		var at = 0;
		if (value < 0)
		{
			destination[at++] = '-';
		}

		Span<char> whole = stackalloc char[MaxFixedLength];
		if (digits < Powers.Length)
		{
			// The value times 10^digits is product + error exactly. Under 2^53 its integer part and the half are exact.
			var product = magnitude * Powers[digits];
			if (product < TwoTo53)
			{
				var error = ProductError(magnitude, Powers[digits], product);
				var floor = Math.Floor(product);
				var rounded = product - floor - 0.5 >= -error ? floor + 1 : floor;
				var wholeLength = FormatWhole(rounded, whole);
				return at + FixedLayout(whole[..wholeLength], digits, destination[at..]);
			}
		}

		var exponent = 0;
		var significand = magnitude == 0 ? 0 : Decompose(magnitude, out exponent);
		var size = ((75 + (4 * digits)) / LimbBits) + 2;
		Span<int> n = stackalloc int[size];
		var length = Set(n, significand);
		length = MultiplyByPowerOf10(n, length, digits);
		if (exponent >= 0)
		{
			length = ShiftLeft(n, length, exponent);
		}
		else
		{
			// The value times 10^digits is n / 2^-exponent, and adding a half before the floor rounds a tie up.
			length = ShiftRight(n, length, -exponent - 1);
			length = AddOne(n, length);
			length = ShiftRight(n, length, 1);
		}

		var count = 0;
		while (length > 0)
		{
			var remainder = 0;
			for (var i = length - 1; i >= 0; i--)
			{
				var current = (remainder * LimbBase) + n[i];
				n[i] = current / 10;
				remainder = current % 10;
			}

			whole[count++] = (char)('0' + remainder);
			length = Trim(n, length);
		}

		for (var i = 0; i < count / 2; i++)
		{
			var swap = whole[i];
			whole[i] = whole[count - 1 - i];
			whole[count - 1 - i] = swap;
		}

		return at + FixedLayout(whole[..count], digits, destination[at..]);
	}

	/// <summary>Writes the integer of <paramref name="integer"/>'s digits over 10^<paramref name="digits"/> as <c>toFixed</c> does.</summary>
	private static int FixedLayout(ReadOnlySpan<char> integer, int digits, Span<char> destination)
	{
		var count = integer.Length;
		var total = Math.Max(count, digits + 1);
		var at = 0;
		for (var i = 0; i < total; i++)
		{
			if (digits > 0 && i == total - digits)
			{
				destination[at++] = '.';
			}

			destination[at++] = i < total - count ? '0' : integer[i - (total - count)];
		}

		return at;
	}

	/// <summary>Writes the digits of <paramref name="whole"/>, an integer from 0 up to 2^53, and returns the count written.</summary>
	public static int FormatWhole(double whole, Span<char> destination)
	{
		if (whole < 2147483648.0)
		{
			var small = (int)whole;
			var digits = 1;
			for (var rest = small; rest >= 10; rest /= 10)
			{
				digits++;
			}

			WriteDigits(small, destination[..digits]);
			return digits;
		}

		var count = 1;
		for (var power = 10.0; power <= whole; power *= 10)
		{
			count++;
		}

		for (var i = count - 1; i >= 0; i--)
		{
			var quotient = Math.Floor(whole / 10);
			destination[i] = (char)('0' + (int)(whole - (quotient * 10)));
			whole = quotient;
		}

		return count;
	}

	/// <summary>Writes the last digits of <paramref name="value"/>, which is not negative, in all of <paramref name="destination"/>, with zeros before them.</summary>
	private static void WriteDigits(int value, Span<char> destination)
	{
		for (var i = destination.Length - 1; i >= 0; i--)
		{
			var quotient = value / 10;
			destination[i] = (char)('0' + (value - (quotient * 10)));
			value = quotient;
		}
	}

	/// <summary>The powers of ten <see cref="TryFormatDecimal"/> scales by, each exact as a double.</summary>
	private static readonly double[] Scales = [1, 10, 100, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8];

	/// <summary>
	/// Writes a value that is the double nearest to m / 10^k, with m an integer under 10^15 and k at most 8, and returns
	/// the count written, or returns 0 for any other value. Such a decimal has at most 15 significant digits, and two
	/// decimals of at most 15 digits are never the same double, so it is the shortest that round-trips. A value of at
	/// least 10^-6 and under 10^15 is one JavaScript writes without an exponent. Each integer here is under 2^53, so a
	/// double holds it and its quotients by powers of ten exactly.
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

			var m = scaled;
			var decimals = k;
			while (decimals > 0 && Math.Floor(m / 10) * 10 == m)
			{
				m /= 10;
				decimals--;
			}

			var at = 0;
			if (value < 0)
			{
				destination[at++] = '-';
			}

			var scale = Scales[decimals];
			var whole = Math.Floor(m / scale);
			at += FormatWhole(whole, destination[at..]);
			if (decimals == 0)
			{
				return at;
			}

			destination[at++] = '.';
			WriteDigits((int)(m - (whole * scale)), destination.Slice(at, decimals));
			return at + decimals;
		}

		return 0;
	}

	/// <summary>2^0 to 2^16.</summary>
	private static readonly double[] Powers2 = [1, 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192, 16384, 32768, 65536];

	/// <summary>The powers of ten that are ints.</summary>
	private static readonly int[] IntPowers = [1, 10, 100, 1_000, 10_000, 100_000, 1_000_000, 10_000_000, 100_000_000, 1_000_000_000];

	/// <summary>The powers of ten that are exact as doubles.</summary>
	private static readonly double[] Powers =
	[
		1e0, 1e1, 1e2, 1e3, 1e4, 1e5, 1e6, 1e7, 1e8, 1e9, 1e10, 1e11, 1e12, 1e13, 1e14, 1e15, 1e16, 1e17, 1e18, 1e19, 1e20,
		1e21, 1e22,
	];

	/// <summary>
	/// What <see cref="FormatDigits"/> writes, for a value from 10^-6 up to 10^17, or 0 for any other value. The value
	/// times 10^q, for the q that puts it from 10^16 up to 10^17, is N = product + error exactly, as are the bounds of the
	/// values that read as the value, N - lower and N + upper. Those are under 13 apart, so the shortest digits are those
	/// of the multiples of the largest power of ten that one lies between them. The integers near N are written as an
	/// offset t from product, which is an integer.
	/// </summary>
	private static int TryFormatShortest(double value, Span<char> destination)
	{
		var magnitude = Math.Abs(value);
		if (!(magnitude >= 1e-6 && magnitude < 1e17))
		{
			return 0;
		}

		var f = Decompose(magnitude, out var e);
		var q = 16 - (int)Math.Floor((e + 52) * Log10Of2);
		var product = 0.0;
		for (var attempt = 0; attempt < 4; attempt++)
		{
			if (q < 0 || q >= Powers.Length)
			{
				return 0;
			}

			product = magnitude * Powers[q];
			if (product < 1e16)
			{
				q++;
			}
			else if (product >= 1e17)
			{
				q--;
			}
			else
			{
				break;
			}
		}

		if (!(product >= 1e16 && product < 1e17))
		{
			return 0;
		}

		var error = ProductError(magnitude, Powers[q], product);

		// Half the gaps to the neighbouring doubles, times 10^q. A power of two times 10^q is exact.
		var upper = magnitude / f * 0.5 * Powers[q];
		var lower = f == TwoTo52 ? upper * 0.5 : upper;
		var even = f % 2 == 0;
		var highSum = error + upper;
		var highError = SumError(error, upper, highSum);
		var lowSum = error - lower;
		var lowError = SumError(error, -lower, lowSum);

		// product is high times 10^8 plus low.
		var high = Math.Floor(product / 1e8);
		var low = product - (high * 1e8);
		if (low < 0)
		{
			high--;
			low += 1e8;
		}
		else if (low >= 1e8)
		{
			high++;
			low -= 1e8;
		}

		var highDigits = (int)high;
		var lowDigits = (int)low;
		var level = -1;
		var below = 0.0;
		var above = 0.0;
		var belowWithin = false;
		var aboveWithin = false;
		for (var j = 0; j < 18; j++)
		{
			// The offsets of the multiples of 10^j at or below N and above it.
			double down;
			double up;
			if (j == 0)
			{
				down = Math.Floor(error);
				up = down + 1;
			}
			else
			{
				if (j <= 8)
				{
					var rest = lowDigits % IntPowers[j];
					down = -rest;
					up = Powers[j] - rest;
				}
				else
				{
					// Only a multiple of 10^j within 10^8 of product matters, and only its offset need be exact.
					var rest = highDigits % IntPowers[j - 8];
					if (rest == 0)
					{
						down = -low;
						up = Powers[j] - low;
					}
					else if (rest == IntPowers[j - 8] - 1)
					{
						up = 1e8 - low;
						down = up - Powers[j];
					}
					else
					{
						break;
					}
				}

				if (error < down)
				{
					up = down;
					down -= Powers[j];
				}
				else if (error >= up)
				{
					down = up;
					up += Powers[j];
				}
			}

			var downWithin = Within(down, lowSum, lowError, highSum, highError, even);
			var upWithin = Within(up, lowSum, lowError, highSum, highError, even);
			if (!downWithin && !upWithin)
			{
				break;
			}

			level = j;
			below = down;
			above = up;
			belowWithin = downWithin;
			aboveWithin = upWithin;
		}

		if (level < 0)
		{
			return 0;
		}

		// The nearer of two to N, and the one of even digits when they are as near.
		var tie = false;
		var offset = belowWithin ? below : above;
		if (belowWithin && aboveWithin)
		{
			var twice = 2 * error;
			var sum = below + above;
			offset = twice < sum ? below : above;
			tie = twice == sum;
		}

		Span<char> digits = stackalloc char[MaxLength];
		var count = Digits(high, low, offset, digits);
		if (tie && (digits[count - 1 - level] - '0') % 2 == 1)
		{
			count = Digits(high, low, below, digits);
		}

		var n = count - q;
		while (digits[count - 1] == '0')
		{
			count--;
		}

		return Layout(value < 0, digits[..count], n, destination);
	}

	/// <summary>Writes the digits of high times 10^8 plus low plus offset, and returns the count written.</summary>
	private static int Digits(double high, double low, double offset, Span<char> destination)
	{
		low += offset;
		if (low < 0)
		{
			high--;
			low += 1e8;
		}
		else if (low >= 1e8)
		{
			high++;
			low -= 1e8;
		}

		var count = FormatWhole(high, destination);
		WriteDigits((int)low, destination.Slice(count, 8));
		return count + 8;
	}

	/// <summary>Whether the offset t lies between the bounds, each a sum and its error, or strictly between them when <paramref name="even"/> is false.</summary>
	private static bool Within(double t, double lowSum, double lowError, double highSum, double highError, bool even)
	{
		var aboveLow = CompareToSum(t, lowSum, lowError);
		var belowHigh = CompareToSum(t, highSum, highError);
		return even ? aboveLow >= 0 && belowHigh <= 0 : aboveLow > 0 && belowHigh < 0;
	}

	/// <summary>
	/// Compares a double t with sum + error, where error is the rounding error of sum. Two doubles differ by more than
	/// such an error, so only equal ones need the error.
	/// </summary>
	private static int CompareToSum(double t, double sum, double error)
	{
		if (t != sum)
		{
			return t < sum ? -1 : 1;
		}

		return error > 0 ? -1 : error < 0 ? 1 : 0;
	}

	/// <summary>The rounding error of a + b = sum, exact, by Knuth's TwoSum.</summary>
	private static double SumError(double a, double b, double sum)
	{
		var bPart = sum - a;
		return (a - (sum - bPart)) + (b - bPart);
	}

	/// <summary>The rounding error of a times b = product, exact without overflow, by Dekker's product of halves.</summary>
	private static double ProductError(double a, double b, double product)
	{
		var aSplit = 134217729.0 * a;
		var aHigh = aSplit - (aSplit - a);
		var aLow = a - aHigh;
		var bSplit = 134217729.0 * b;
		var bHigh = bSplit - (bSplit - b);
		var bLow = b - bHigh;
		return ((aHigh * bHigh) - product + (aHigh * bLow) + (aLow * bHigh)) + (aLow * bLow);
	}

	/// <summary>
	/// <see cref="Format"/> of a finite value other than 0: the shortest digits that round-trip, the nearest to the value
	/// of those and the even one of two, by Burger and Dybvig's free-format algorithm ("Printing Floating-Point Numbers
	/// Quickly and Accurately", 1996) on integers of 27-bit limbs, laid out as ECMA-262's Number::toString lays them.
	/// </summary>
	private static int FormatDigits(double value, Span<char> destination)
	{
		var f = Decompose(Math.Abs(value), out var e);

		// A midpoint between two doubles reads as the one of even significand, so an even one keeps its bounds.
		var even = f % 2 == 0;

		// The gap below a power of two is half the gap above it.
		var closer = f == TwoTo52 && e > MinExponent;
		var bits = 53;
		if (f < TwoTo52)
		{
			bits = 0;
			for (var power = 1.0; power <= f; power *= 2)
			{
				bits++;
			}
		}

		// 10^(k-1) is at most the value. The digits start at 10^(k-1), or at 10^k when the upper bound reaches 10^k.
		var k = (int)Math.Ceiling(((e + bits - 1) * Log10Of2) - 1e-10);
		var size = ((64 + Math.Abs(e) + (4 * Math.Abs(k))) / LimbBits) + 2;
		Span<int> work = stackalloc int[5 * size];
		var r = work[..size];
		var s = work.Slice(size, size);
		var high = work.Slice(2 * size, size);
		var low = work.Slice(3 * size, size);
		var sum = work.Slice(4 * size, size);

		// The value is r / s, and the bounds of the values that read as it are (r - low) / s and (r + high) / s.
		var rLength = Set(r, f);
		int sLength;
		int highLength;
		var lowLength = Set(low, 1);
		if (e >= 0)
		{
			rLength = ShiftLeft(r, rLength, e + (closer ? 2 : 1));
			sLength = Set(s, closer ? 4 : 2);
			highLength = ShiftLeft(high, Set(high, 1), closer ? e + 1 : e);
			lowLength = ShiftLeft(low, lowLength, e);
		}
		else
		{
			rLength = ShiftLeft(r, rLength, closer ? 2 : 1);
			sLength = ShiftLeft(s, Set(s, 1), closer ? 2 - e : 1 - e);
			highLength = Set(high, closer ? 2 : 1);
		}

		if (k >= 0)
		{
			sLength = MultiplyByPowerOf10(s, sLength, k);
		}
		else
		{
			rLength = MultiplyByPowerOf10(r, rLength, -k);
			highLength = MultiplyByPowerOf10(high, highLength, -k);
			lowLength = MultiplyByPowerOf10(low, lowLength, -k);
		}

		if (ReachesScale(r, rLength, high, highLength, s, sLength, sum, even))
		{
			sLength = MultiplyBySmall(s, sLength, 10);
			k++;
		}

		Span<char> digits = stackalloc char[MaxLength];
		var count = 0;
		while (true)
		{
			rLength = MultiplyBySmall(r, rLength, 10);
			highLength = MultiplyBySmall(high, highLength, 10);
			lowLength = MultiplyBySmall(low, lowLength, 10);
			var digit = 0;
			while (Compare(r, rLength, s, sLength) >= 0)
			{
				rLength = Subtract(r, rLength, s, sLength);
				digit++;
			}

			var belowLow = Compare(r, rLength, low, lowLength);
			var lowEnds = even ? belowLow <= 0 : belowLow < 0;
			var highEnds = ReachesScale(r, rLength, high, highLength, s, sLength, sum, even);
			if (!lowEnds && !highEnds)
			{
				digits[count++] = (char)('0' + digit);
				continue;
			}

			if (lowEnds && highEnds)
			{
				// Both digit and digit + 1 read as the value. The nearer one is taken, and the even one of two as near.
				r[..rLength].CopyTo(sum);
				var twice = Compare(sum, MultiplyBySmall(sum, rLength, 2), s, sLength);
				if (twice > 0 || (twice == 0 && digit % 2 == 1))
				{
					digit++;
				}
			}
			else if (highEnds)
			{
				digit++;
			}

			digits[count++] = (char)('0' + digit);
			break;
		}

		return Layout(value < 0, digits[..count], k, destination);
	}

	/// <summary>Writes 0.digits times 10^n as ECMA-262's Number::toString does, and returns the count written.</summary>
	private static int Layout(bool negative, ReadOnlySpan<char> digits, int n, Span<char> destination)
	{
		var at = 0;
		if (negative)
		{
			destination[at++] = '-';
		}

		var k = digits.Length;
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
		return at + FormatWhole(Math.Abs(power), destination[at..]);
	}

	/// <summary>
	/// The significand f of a finite positive value, an integer under 2^53, and its exponent e, with the value f times
	/// 2^e. f is at least 2^52 unless e is the least, as a subnormal value has. Each step scales by a power of two, which
	/// is exact.
	/// </summary>
	private static double Decompose(double magnitude, out int exponent)
	{
		var f = magnitude;
		var e = 0;
		while (f >= TwoTo53)
		{
			if (f >= TwoTo85)
			{
				f /= TwoTo32;
				e += 32;
			}
			else if (f >= TwoTo61)
			{
				f /= 256;
				e += 8;
			}
			else
			{
				f /= 2;
				e++;
			}
		}

		while (f * TwoTo32 < TwoTo53 && e - 32 >= MinExponent)
		{
			f *= TwoTo32;
			e -= 32;
		}

		// f is short of 2^52 by fewer than 32 bits now, or e is near the least.
		for (var step = 16; step >= 1; step /= 2)
		{
			var scale = Powers2[step];
			if (f * scale < TwoTo53 && e - step >= MinExponent)
			{
				f *= scale;
				e -= step;
			}
		}

		exponent = e;
		return f;
	}

	/// <summary>Whether r + high reaches s, or passes it when <paramref name="even"/> is false.</summary>
	private static bool ReachesScale(Span<int> r, int rLength, Span<int> high, int highLength, Span<int> s, int sLength, Span<int> sum, bool even)
	{
		r[..rLength].CopyTo(sum);
		var compared = Compare(sum, Add(sum, rLength, high, highLength), s, sLength);
		return even ? compared >= 0 : compared > 0;
	}

	// The integers below are limbs of LimbBits bits, the least first, with a length that leaves out the zero limbs on top.

	/// <summary>Sets <paramref name="x"/> to <paramref name="value"/>, an integer from 0 up to 2^53, and returns its length.</summary>
	private static int Set(Span<int> x, double value)
	{
		var length = 0;
		while (value > 0)
		{
			var quotient = Math.Floor(value / LimbBase);
			x[length++] = (int)(value - (quotient * LimbBase));
			value = quotient;
		}

		return length;
	}

	/// <summary>Multiplies <paramref name="x"/> by <paramref name="factor"/>, from 1 to 16, so that no product passes int.</summary>
	private static int MultiplyBySmall(Span<int> x, int length, int factor)
	{
		var carry = 0;
		for (var i = 0; i < length; i++)
		{
			var product = (x[i] * factor) + carry;
			x[i] = product % LimbBase;
			carry = product / LimbBase;
		}

		if (carry > 0)
		{
			x[length++] = carry;
		}

		return length;
	}

	private static int MultiplyByPowerOf10(Span<int> x, int length, int power)
	{
		for (var i = 0; i < power; i++)
		{
			length = MultiplyBySmall(x, length, 10);
		}

		return length;
	}

	private static int ShiftLeft(Span<int> x, int length, int bits)
	{
		if (length == 0)
		{
			return 0;
		}

		var part = bits % LimbBits;
		for (; part >= 4; part -= 4)
		{
			length = MultiplyBySmall(x, length, 16);
		}

		length = MultiplyBySmall(x, length, part == 3 ? 8 : part == 2 ? 4 : part == 1 ? 2 : 1);
		var whole = bits / LimbBits;
		if (whole == 0)
		{
			return length;
		}

		for (var i = length - 1; i >= 0; i--)
		{
			x[i + whole] = x[i];
		}

		x[..whole].Clear();
		return length + whole;
	}

	/// <summary>Divides <paramref name="x"/> by 2^<paramref name="bits"/>, rounding down.</summary>
	private static int ShiftRight(Span<int> x, int length, int bits)
	{
		var whole = bits / LimbBits;
		if (whole >= length)
		{
			return 0;
		}

		length -= whole;
		for (var i = 0; i < length; i++)
		{
			x[i] = x[i + whole];
		}

		var divisor = 1;
		for (var i = bits % LimbBits; i > 0; i--)
		{
			divisor *= 2;
		}

		var carried = LimbBase / divisor;
		for (var i = 0; i < length; i++)
		{
			x[i] = (x[i] / divisor) + (i + 1 < length ? x[i + 1] % divisor * carried : 0);
		}

		return Trim(x, length);
	}

	private static int AddOne(Span<int> x, int length)
	{
		for (var i = 0; i < length; i++)
		{
			if (x[i] < LimbBase - 1)
			{
				x[i]++;
				return length;
			}

			x[i] = 0;
		}

		x[length] = 1;
		return length + 1;
	}

	/// <summary>Adds <paramref name="y"/> to <paramref name="x"/>.</summary>
	private static int Add(Span<int> x, int xLength, Span<int> y, int yLength)
	{
		var length = Math.Max(xLength, yLength);
		var carry = 0;
		for (var i = 0; i < length; i++)
		{
			var total = (i < xLength ? x[i] : 0) + (i < yLength ? y[i] : 0) + carry;
			carry = total >= LimbBase ? 1 : 0;
			x[i] = total - (carry * LimbBase);
		}

		if (carry > 0)
		{
			x[length++] = carry;
		}

		return length;
	}

	/// <summary>Subtracts <paramref name="y"/> from <paramref name="x"/>, which is at least as large.</summary>
	private static int Subtract(Span<int> x, int xLength, Span<int> y, int yLength)
	{
		var borrow = 0;
		for (var i = 0; i < xLength && (i < yLength || borrow > 0); i++)
		{
			var difference = x[i] - (i < yLength ? y[i] : 0) - borrow;
			borrow = difference < 0 ? 1 : 0;
			x[i] = difference + (borrow * LimbBase);
		}

		return Trim(x, xLength);
	}

	private static int Compare(Span<int> x, int xLength, Span<int> y, int yLength)
	{
		if (xLength != yLength)
		{
			return xLength < yLength ? -1 : 1;
		}

		for (var i = xLength - 1; i >= 0; i--)
		{
			if (x[i] != y[i])
			{
				return x[i] < y[i] ? -1 : 1;
			}
		}

		return 0;
	}

	private static int Trim(Span<int> x, int length)
	{
		while (length > 0 && x[length - 1] == 0)
		{
			length--;
		}

		return length;
	}

	private static int Copy(ReadOnlySpan<char> text, Span<char> destination)
	{
		text.CopyTo(destination);
		return text.Length;
	}
}
