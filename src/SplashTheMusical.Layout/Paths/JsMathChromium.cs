namespace SplashTheMusical.Layout.Paths;

/// <summary>
/// <c>Math.sin</c> and <c>Math.cos</c> as Chromium 157's V8 computes them. Chromium builds V8 with its libm
/// trigonometric functions in the place of fdlibm's, and they give the correctly rounded result on every argument of
/// <c>Fixtures/Cose/chromium-trig.txt</c>, where fdlibm misrounds about one in thirty. These compute the correctly
/// rounded result: the argument is reduced by pi/2 exactly, and the Taylor series is summed in double-double
/// arithmetic, whose error of about 2^-104 leaves the rounding wrong only for a result that close to the middle of two
/// doubles. Past <see cref="ChromiumReductionLimit"/> the reduction is fdlibm's with the table of 2/pi, to about 2^-117
/// of the remainder.
/// </summary>
internal static partial class JsMath
{
	// The largest argument whose product with each part of pi/2 splits exactly into two doubles.
	private const double ChromiumReductionLimit = 1073741824.0 * 1.5707963267948966;

	// 2^-27. Below it x is the correctly rounded sine and 1 the correctly rounded cosine.
	private const double ChromiumTiny = 7.450580596923828e-09;

	// pi/2 as the sum of four doubles, about 215 bits.
	private const double HalfPi0 = 1.5707963267948966;
	private const double HalfPi1 = 6.123233995736766e-17;
	private const double HalfPi2 = -1.4973849048591698e-33;
	private const double HalfPi3 = 5.562271104316826e-50;

	private static ReadOnlySpan<double> HalfPiParts => [HalfPi0, HalfPi1, HalfPi2, HalfPi3];

	// 1/k! as double-double pairs, the high and the low part, for k from 0 to 30.
	private static ReadOnlySpan<double> InverseFactorials =>
	[
		1.0, 0.0,
		1.0, 0.0,
		0.5, 0.0,
		0.16666666666666666, 9.25185853854297e-18,
		0.041666666666666664, 2.3129646346357427e-18,
		0.008333333333333333, 1.1564823173178714e-19,
		0.001388888888888889, -5.300543954373577e-20,
		0.0001984126984126984, 1.7209558293420705e-22,
		2.48015873015873e-05, 2.1511947866775882e-23,
		2.7557319223985893e-06, -1.858393274046472e-22,
		2.755731922398589e-07, 2.3767714622250297e-23,
		2.505210838544172e-08, -1.448814070935912e-24,
		2.08767569878681e-09, -1.20734505911326e-25,
		1.6059043836821613e-10, 1.2585294588752098e-26,
		1.1470745597729725e-11, 2.0655512752830745e-28,
		7.647163731819816e-13, 7.03872877733453e-30,
		4.779477332387385e-14, 4.399205485834081e-31,
		2.8114572543455206e-15, 1.6508842730861433e-31,
		1.5619206968586225e-16, 1.1910679660273754e-32,
		8.22063524662433e-18, 2.2141894119604265e-34,
		4.110317623312165e-19, 1.4412973378659527e-36,
		1.9572941063391263e-20, -1.3643503830087908e-36,
		8.896791392450574e-22, -7.911402614872376e-38,
		3.868170170630684e-23, -8.843177655482344e-40,
		1.6117375710961184e-24, -3.6846573564509766e-41,
		6.446950284384474e-26, -1.9330404233703465e-42,
		2.4795962632247976e-27, -1.2953730964765229e-43,
		9.183689863795546e-29, 1.4303150396787322e-45,
		3.279889237069838e-30, 1.5117542744029879e-46,
		1.1309962886447716e-31, 1.0498015412959506e-47,
		3.7699876288159054e-33, 2.5870347832750324e-49,
	];

	// The correctly rounded sine by the exact reduction and the double-double series, which ChromiumSin falls back on.
	internal static double ChromiumSinExact(double x)
	{
		if (!double.IsFinite(x))
		{
			return double.NaN;
		}

		if (Math.Abs(x) < ChromiumTiny)
		{
			return x;
		}

		var (r, quadrant) = Math.Abs(x) > ChromiumReductionLimit ? ReduceLarge(x) : ReduceExactly(x);
		return quadrant switch
		{
			0 => SineSeries(r),
			1 => CosineSeries(r),
			2 => -SineSeries(r),
			_ => -CosineSeries(r),
		};
	}

	// The correctly rounded cosine by the exact reduction and the double-double series, which ChromiumCos falls back on.
	internal static double ChromiumCosExact(double x)
	{
		if (!double.IsFinite(x))
		{
			return double.NaN;
		}

		if (Math.Abs(x) < ChromiumTiny)
		{
			return 1.0;
		}

		var (r, quadrant) = Math.Abs(x) > ChromiumReductionLimit ? ReduceLarge(x) : ReduceExactly(x);
		return quadrant switch
		{
			0 => CosineSeries(r),
			1 => -SineSeries(r),
			2 => -CosineSeries(r),
			_ => SineSeries(r),
		};
	}

	// x minus n times pi/2, with n the nearest integer to x divided by pi/2. Each product of n and a part of pi/2 is
	// split exactly into two doubles, and the terms are summed into an expansion without error, so the only error is
	// the part of pi/2 past the fourth double.
	private static (DoubleDouble R, int Quadrant) ReduceExactly(double x)
	{
		var n = Math.Round(x * 0.6366197723675814);
		if (n == 0)
		{
			return (new DoubleDouble(x, 0), 0);
		}

		Span<double> expansion = stackalloc double[9];
		var length = Grow(expansion, 0, x);
		foreach (var part in HalfPiParts)
		{
			var product = -n * part;
			length = Grow(expansion, length, product);
			length = Grow(expansion, length, Math.FusedMultiplyAdd(-n, part, -product));
		}

		return (Sum(expansion, length), (int)((long)n & 3));
	}

	// x minus n times pi/2 past ChromiumReductionLimit, from fdlibm's __kernel_rem_pio2 with the precision of its prec 3.
	// Its terms are exact, so their expansion is too.
	private static (DoubleDouble R, int Quadrant) ReduceLarge(double x)
	{
		Span<double> fq = stackalloc double[20];
		var n = KernelRemPio2(x, 6, fq, out var jz, out var ih);
		Span<double> expansion = stackalloc double[20];
		var length = 0;
		for (var i = jz; i >= 0; i--)
		{
			length = Grow(expansion, length, fq[i]);
		}

		var r = Sum(expansion, length);
		if ((ih != 0) != (x < 0))
		{
			r = new DoubleDouble(-r.Hi, -r.Lo);
		}

		return (r, (x < 0 ? -n : n) & 3);
	}

	// The expansion, whose parts are in increasing magnitude, as a double-double.
	private static DoubleDouble Sum(Span<double> expansion, int length)
	{
		var sum = new DoubleDouble(0, 0);
		for (var i = 0; i < length; i++)
		{
			sum = DoubleDouble.Add(sum, new DoubleDouble(expansion[i], 0));
		}

		return sum;
	}

	// Shewchuk's Grow-Expansion: adds b to the expansion, whose parts stay in increasing magnitude, and drops zeros.
	// It gives the expansion's new length.
	private static int Grow(Span<double> expansion, int length, double b)
	{
		var q = b;
		var kept = 0;
		for (var i = 0; i < length; i++)
		{
			var (sum, error) = TwoSum(q, expansion[i]);
			q = sum;
			if (error != 0)
			{
				expansion[kept++] = error;
			}
		}

		expansion[kept++] = q;
		return kept;
	}

	// sin r = r (1 - r^2/3! + r^4/5! - ...), to r^29/29!.
	private static double SineSeries(DoubleDouble r)
	{
		var z = DoubleDouble.Multiply(r, r);
		var sum = Term(29);
		for (var k = 27; k >= 1; k -= 2)
		{
			sum = DoubleDouble.Add(DoubleDouble.Multiply(sum, z), Term(k));
		}

		return DoubleDouble.Multiply(r, sum).Value;
	}

	// cos r = 1 - r^2/2! + r^4/4! - ..., to r^30/30!.
	private static double CosineSeries(DoubleDouble r)
	{
		var z = DoubleDouble.Multiply(r, r);
		var sum = Term(30);
		for (var k = 28; k >= 0; k -= 2)
		{
			sum = DoubleDouble.Add(DoubleDouble.Multiply(sum, z), Term(k));
		}

		return sum.Value;
	}

	// The coefficient of r^k in the series of sin r / r or cos r: (-1)^(k / 2) / k!.
	private static DoubleDouble Term(int k)
	{
		var factorials = InverseFactorials;
		var sign = (k / 2) % 2 == 0 ? 1.0 : -1.0;
		return new DoubleDouble(sign * factorials[2 * k], sign * factorials[(2 * k) + 1]);
	}

	private static (double Sum, double Error) TwoSum(double a, double b)
	{
		var sum = a + b;
		var bVirtual = sum - a;
		var aVirtual = sum - bVirtual;
		return (sum, (a - aVirtual) + (b - bVirtual));
	}

	private readonly record struct DoubleDouble(double Hi, double Lo)
	{
		public double Value => Hi + Lo;

		public static DoubleDouble Add(DoubleDouble a, DoubleDouble b)
		{
			var (s, e) = TwoSum(a.Hi, b.Hi);
			var (t, f) = TwoSum(a.Lo, b.Lo);
			e += t;
			(s, e) = QuickTwoSum(s, e);
			e += f;
			return Normalized(s, e);
		}

		public static DoubleDouble Multiply(DoubleDouble a, DoubleDouble b)
		{
			var p = a.Hi * b.Hi;
			var e = Math.FusedMultiplyAdd(a.Hi, b.Hi, -p);
			e += (a.Hi * b.Lo) + (a.Lo * b.Hi);
			return Normalized(p, e);
		}

		private static DoubleDouble Normalized(double hi, double lo)
		{
			var (s, e) = QuickTwoSum(hi, lo);
			return new DoubleDouble(s, e);
		}

		private static (double Sum, double Error) QuickTwoSum(double a, double b)
		{
			var sum = a + b;
			return (sum, b - (sum - a));
		}
	}
}
