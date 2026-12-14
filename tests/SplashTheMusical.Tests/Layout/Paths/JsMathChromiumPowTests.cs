using System.Globalization;
using System.Numerics;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Paths;

/// <summary>
/// <see cref="JsMath.ChromiumPow"/> against the correctly rounded power, which a fixed-point reference with 320 bits after
/// the point gives. A power the reference finds too near the middle of two doubles to round is skipped.
/// </summary>
public class JsMathChromiumPowTests
{
	private const int Bits = 320;
	private static readonly BigInteger One = BigInteger.One << Bits;
	private static readonly BigInteger Ln2 = LnTwo();
	private static readonly string CoseMathFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cose", "math.txt");

	[VerifyTest]
	public void PowersAreCorrectlyRounded()
	{
		var random = new Random(0x504f57);
		var arguments = new List<(double X, double Y)>();
		for (var i = 0; i < 4000; i++)
		{
			arguments.Add((i % 8) switch
			{
				0 => (random.NextDouble() * 10, (random.NextDouble() * 10) - 5),
				1 => (random.Next(1, 3000), random.NextDouble() * 3),
				2 => (Math.Exp((random.NextDouble() * 1400) - 700), (random.NextDouble() * 4) - 2),
				3 => ((random.NextDouble() * 10) + 1, (random.NextDouble() < 0.5 ? 1 : -1) * (300 + (random.NextDouble() * 20))),
				4 => (1 + ((random.NextDouble() - 0.5) * 1e-6), random.NextDouble() * 1e6),
				5 => (random.NextDouble() * 2, random.Next(-40, 40)),
				6 => (2 + (random.NextDouble() * 1e-3), -1074 - (random.NextDouble() * 3)),
				_ => (random.NextDouble() * 1e-310, random.NextDouble() * 1.2),
			});
		}

		foreach (var line in File.ReadLines(CoseMathFile))
		{
			var parts = line.Split('\t');
			if (parts[0] == "pow")
			{
				var x = double.Parse(parts[1], CultureInfo.InvariantCulture);
				if (x > 0)
				{
					arguments.Add((x, double.Parse(parts[2], CultureInfo.InvariantCulture)));
				}
			}
		}

		for (var d = -22; d <= 22; d++)
		{
			arguments.Add((10, d));
		}

		arguments.Add((2, -52));
		arguments.Add((2, -966));
		arguments.Add((2, -1074));
		arguments.Add((2, 1023));
		arguments.Add((1.0000001, 7.1e9));

		var problems = new List<string>();
		var compared = 0;
		foreach (var (x, y) in arguments)
		{
			if (CorrectlyRounded(x, y) is not { } expected)
			{
				continue;
			}

			compared++;
			var actual = JsMath.ChromiumPow(x, y);
			if (BitConverter.DoubleToInt64Bits(actual) != BitConverter.DoubleToInt64Bits(expected))
			{
				problems.Add($"pow({x:R}, {y:R}): STM {actual:R}, correctly rounded {expected:R}");
			}
		}

		compared.Should().BeGreaterThan(arguments.Count - 10);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	[Row(-2.5, 3.0, -15.625)]
	[Row(-2.5, 2.0, 6.25)]
	[Row(-2.5, -1.0, -0.4)]
	[Row(-1.5, 4.0, 5.0625)]
	public void ANegativeBaseTakesTheSignOfItsIntegerPower(double x, double y, double expected) =>
		JsMath.ChromiumPow(x, y).Should().Be(expected);

	[VerifyTest]
	public void JavaScriptsSpecialPowersAreKept()
	{
		double.IsNaN(JsMath.ChromiumPow(-2, 0.5)).Should().BeTrue();
		double.IsNaN(JsMath.ChromiumPow(1, double.PositiveInfinity)).Should().BeTrue();
		double.IsNaN(JsMath.ChromiumPow(double.NaN, 1)).Should().BeTrue();
		JsMath.ChromiumPow(double.NaN, 0).Should().Be(1);
		JsMath.ChromiumPow(0, -1).Should().Be(double.PositiveInfinity);
		JsMath.ChromiumPow(10, 400).Should().Be(double.PositiveInfinity);
		JsMath.ChromiumPow(10, -400).Should().Be(0);
		JsMath.ChromiumPow(-10, -401).Should().Be(-0.0);
		double.IsNegative(JsMath.ChromiumPow(-10, -401)).Should().BeTrue();
	}

	// The double nearest x^y for a positive finite x, or null when x^y is within 2^-190 of an ulp of the middle of two
	// doubles.
	private static double? CorrectlyRounded(double x, double y)
	{
		var t = Multiply(Ln(x), y);
		var n = FloorDivide(t, Ln2);
		var r = t - (n * Ln2);
		var e = Exp(r);
		var exponent = (int)n;
		if (exponent > 1023)
		{
			return double.PositiveInfinity;
		}

		var kept = exponent >= -1022 ? 52 : exponent + 1074;
		var shift = Bits - kept;
		var whole = e >> shift;
		var remainder = e - (whole << shift);
		var half = BigInteger.One << (shift - 1);
		if (BigInteger.Abs(remainder - half) < BigInteger.One << (shift - 190))
		{
			return null;
		}

		if (remainder > half)
		{
			whole++;
		}

		var result = Math.ScaleB((double)whole, exponent >= -1022 ? exponent - 52 : -1074);
		return result;
	}

	// ln x with Bits bits after the point: (e + 52) ln 2 + 2 atanh((M - 2^52) / (M + 2^52)) for x = M 2^e.
	private static BigInteger Ln(double x)
	{
		var bits = BitConverter.DoubleToInt64Bits(x);
		var biased = (int)(bits >> 52);
		long mantissa = bits & 0xFFFFFFFFFFFFFL;
		int exponent;
		if (biased == 0)
		{
			exponent = -1074;
		}
		else
		{
			mantissa |= 1L << 52;
			exponent = biased - 1075;
		}

		while (mantissa < 1L << 52)
		{
			mantissa <<= 1;
			exponent--;
		}

		return ((exponent + 52) * Ln2) + (2 * Atanh(mantissa - (1L << 52), mantissa + (1L << 52)));
	}

	private static BigInteger LnTwo() => 2 * Atanh(1, 3);

	// atanh(a / b) = sum of (a / b)^(2i + 1) / (2i + 1), for 0 <= a / b <= 1 / 3.
	private static BigInteger Atanh(BigInteger a, BigInteger b)
	{
		var power = (One * a) / b;
		var sum = BigInteger.Zero;
		for (var i = 0; !power.IsZero; i++)
		{
			sum += power / ((2 * i) + 1);
			power = power * a * a / (b * b);
		}

		return sum;
	}

	// e^r for 0 <= r < ln 2.
	private static BigInteger Exp(BigInteger r)
	{
		var term = One;
		var sum = BigInteger.Zero;
		for (var k = 1; !term.IsZero; k++)
		{
			sum += term;
			term = (term * r >> Bits) / k;
		}

		return sum;
	}

	private static BigInteger Multiply(BigInteger value, double y)
	{
		var bits = BitConverter.DoubleToInt64Bits(y);
		var biased = (int)((bits >> 52) & 0x7FF);
		long mantissa = bits & 0xFFFFFFFFFFFFFL;
		var exponent = biased == 0 ? -1074 : biased - 1075;
		if (biased != 0)
		{
			mantissa |= 1L << 52;
		}

		var product = value * mantissa;
		product = exponent >= 0 ? product << exponent : product >> -exponent;
		return y < 0 ? -product : product;
	}

	private static BigInteger FloorDivide(BigInteger a, BigInteger b)
	{
		var quotient = BigInteger.DivRem(a, b, out var remainder);
		return remainder.Sign < 0 ? quotient - 1 : quotient;
	}
}
