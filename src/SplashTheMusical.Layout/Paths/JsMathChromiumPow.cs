namespace SplashTheMusical.Layout.Paths;

/// <summary>
/// <c>Math.pow</c> as Chromium's V8 computes it. Chromium's V8 calls the platform's <c>pow</c>, which on the oracle's
/// macOS is Apple's libm, whose source is not published, and not fdlibm's as Node's V8 does. This computes the correctly
/// rounded power, which that <c>pow</c> also gives except on some arguments whose power lies within a small fraction of an
/// ulp of the middle of two doubles. The logarithm and the exponential are summed in double-double arithmetic, whose error
/// of about 2^-95 leaves the rounding wrong only for a power that close to the middle of two doubles. An integer power can
/// be exactly halfway, and may then round either way.
/// </summary>
internal static partial class JsMath
{
	// ln 2 as a double-double.
	private const double Ln2Hi = 6.93147180559945286227e-01;
	private const double Ln2Lo = 2.31904681384629955842e-17;

	/// <summary><c>Math.pow</c> as Chromium's V8 computes it, the correctly rounded power.</summary>
	public static double ChromiumPow(double x, double y)
	{
		// The powers whose results IEEE 754 and JavaScript fix, and those fdlibm computes with one rounded operation.
		if (!double.IsFinite(x) || !double.IsFinite(y) || x == 0 || x == 1 || y == 0 || y == 1 || y == -1 || y == 2 || y == 0.5)
		{
			return Pow(x, y);
		}

		var negative = false;
		if (x < 0)
		{
			if (Math.Floor(y) != y)
			{
				return double.NaN;
			}

			negative = Math.Abs(y) < 9007199254740992.0 && Math.Floor(y * 0.5) != y * 0.5;
			x = -x;
		}

		var t = DoubleDouble.Multiply(LogDoubleDouble(x), new DoubleDouble(y, 0));
		double result;
		if (t.Hi > 710)
		{
			result = double.PositiveInfinity;
		}
		else if (t.Hi < -746)
		{
			result = 0;
		}
		else
		{
			var n = Math.Floor(Fma(t.Hi, 1.4426950408889634, 0.5));
			var r = DoubleDouble.Add(t, DoubleDouble.Multiply(new DoubleDouble(Ln2Hi, Ln2Lo), new DoubleDouble(-n, 0)));
			result = TimesPowerOfTwo(ExpSeries(r), (int)n);
		}

		return negative ? -result : result;
	}

	// ln x for a positive finite x: k ln 2 + ln m with m in [sqrt(2)/2, sqrt(2)], and ln m = 2 atanh(s) with
	// s = (m - 1) / (m + 1), summed to s^45.
	private static DoubleDouble LogDoubleDouble(double x)
	{
		var k = 0;
		if (x < 2.2250738585072014e-308)
		{
			x *= 18014398509481984.0;
			k = -54;
		}

		var hx = High(x);
		k += (hx >> 20) - 1023;
		var m = FromWords((hx & 0x000fffff) | 0x3ff00000, Low(x));
		if (m > 1.4142135623730951)
		{
			m *= 0.5;
			k++;
		}

		var (denominatorHi, denominatorLo) = TwoSum(m, 1.0);
		var s = Divide(new DoubleDouble(m - 1.0, 0), new DoubleDouble(denominatorHi, denominatorLo));
		var z = DoubleDouble.Multiply(s, s);
		var sum = OddReciprocal(22);
		for (var i = 21; i >= 0; i--)
		{
			sum = DoubleDouble.Add(DoubleDouble.Multiply(sum, z), OddReciprocal(i));
		}

		var lnM = DoubleDouble.Multiply(s, new DoubleDouble(2 * sum.Hi, 2 * sum.Lo));
		return DoubleDouble.Add(DoubleDouble.Multiply(new DoubleDouble(Ln2Hi, Ln2Lo), new DoubleDouble(k, 0)), lnM);
	}

	// 1 / (2i + 1) as a double-double.
	private static DoubleDouble OddReciprocal(int i)
	{
		var d = (2.0 * i) + 1;
		var hi = 1.0 / d;
		return new DoubleDouble(hi, Fma(-hi, d, 1.0) / d);
	}

	// e^r for |r| up to ln 2 / 2, to r^24/24!.
	private static DoubleDouble ExpSeries(DoubleDouble r)
	{
		var factorials = InverseFactorials;
		var sum = new DoubleDouble(factorials[48], factorials[49]);
		for (var k = 23; k >= 0; k--)
		{
			sum = DoubleDouble.Add(DoubleDouble.Multiply(sum, r), new DoubleDouble(factorials[2 * k], factorials[(2 * k) + 1]));
		}

		return sum;
	}

	// e times 2^n, rounded once to the nearest double, normal or subnormal. e is near 1.
	private static double TimesPowerOfTwo(DoubleDouble e, int n)
	{
		if (n > -1022)
		{
			return n > 1023 ? e.Value * 2.0 * PowerOfTwo(n - 1) : e.Value * PowerOfTwo(n);
		}

		// The result is a multiple of 2^-1074: round e times 2^(n + 1074) to an integer, with halves to even.
		var scale = PowerOfTwo(n + 1074);
		var u = e.Hi * scale;
		var whole = Math.Floor(u);
		var fraction = (u - whole) + (e.Lo * scale);
		if (fraction > 0.5 || (fraction == 0.5 && Math.Floor(whole * 0.5) != whole * 0.5))
		{
			whole++;
		}

		return whole * PowerOfTwo(-52) * PowerOfTwo(-1022);
	}

	// 2^n for n from -1022 to 1023.
	private static double PowerOfTwo(int n) => FromWords((n + 1023) << 20, 0);

	private static DoubleDouble Divide(DoubleDouble a, DoubleDouble b)
	{
		var q1 = a.Hi / b.Hi;
		var r = DoubleDouble.Add(a, DoubleDouble.Multiply(b, new DoubleDouble(-q1, 0)));
		var q2 = r.Hi / b.Hi;
		r = DoubleDouble.Add(r, DoubleDouble.Multiply(b, new DoubleDouble(-q2, 0)));
		var q3 = r.Hi / b.Hi;
		var (hi, lo) = TwoSum(q1, q2);
		return DoubleDouble.Add(new DoubleDouble(hi, lo), new DoubleDouble(q3, 0));
	}
}
