using System.Globalization;
using System.Numerics;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Cose;

/// <summary>
/// <see cref="JsMath.Sin"/> and <see cref="JsMath.Cos"/> past 2^19 times pi/2, where fdlibm reduces the argument with
/// <c>__kernel_rem_pio2</c>, against Node's results in Fixtures/Trig/large.txt, which <c>mise run trig-fixture</c>
/// rewrites, and <see cref="JsMath.ChromiumSin"/> and <see cref="JsMath.ChromiumCos"/> on the same arguments against
/// the correctly rounded results, which <see cref="CorrectlyRounded"/> computes with integers.
/// </summary>
public class JsMathLargeTrigTests
{
	private static readonly string TrigFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Trig", "large.txt");

	private static IEnumerable<(string Line, bool IsSin, double X, ulong Expected)> Rows()
	{
		foreach (var line in File.ReadLines(TrigFile))
		{
			if (line.StartsWith('#'))
			{
				continue;
			}

			var parts = line.Split('\t');
			yield return (line, parts[0] == "sin", double.Parse(parts[1], CultureInfo.InvariantCulture), ulong.Parse(parts[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture));
		}
	}

	[VerifyTest]
	public void TheResultsAreNodes()
	{
		var problems = new List<string>();
		var compared = 0;
		var dotnetDiffers = 0;
		var largest = false;
		foreach (var (line, isSin, x, expected) in Rows())
		{
			var (actual, dotnet) = isSin ? (JsMath.Sin(x), Math.Sin(x)) : (JsMath.Cos(x), Math.Cos(x));
			compared++;
			largest |= x == double.MaxValue;
			if (BitConverter.DoubleToUInt64Bits(dotnet) != expected)
			{
				dotnetDiffers++;
			}

			if (BitConverter.DoubleToUInt64Bits(actual) != expected)
			{
				problems.Add($"{line}: STM {BitConverter.DoubleToUInt64Bits(actual):x16}");
			}
		}

		compared.Should().BeGreaterThan(10000);
		largest.Should().BeTrue();
		dotnetDiffers.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void ChromiumsResultsAreCorrectlyRounded()
	{
		var problems = new List<string>();
		var pastExactReduction = 0;
		var fdlibmDiffers = 0;
		foreach (var (line, isSin, x, _) in Rows())
		{
			if (x < 0)
			{
				continue;
			}

			var (sin, cos) = CorrectlyRounded.SinCos(x);
			pastExactReduction += x > 1073741824.0 * 1.5707963267948966 ? 1 : 0;
			var (expected, actual, fdlibm) = isSin ? (sin, JsMath.ChromiumSin(x), JsMath.Sin(x)) : (cos, JsMath.ChromiumCos(x), JsMath.Cos(x));
			var negated = isSin ? -JsMath.ChromiumSin(-x) : JsMath.ChromiumCos(-x);
			if (fdlibm != expected)
			{
				fdlibmDiffers++;
			}

			if (BitConverter.DoubleToUInt64Bits(actual) != BitConverter.DoubleToUInt64Bits(expected) || BitConverter.DoubleToUInt64Bits(negated) != BitConverter.DoubleToUInt64Bits(expected))
			{
				problems.Add($"{line}: correctly rounded {BitConverter.DoubleToUInt64Bits(expected):x16}, STM {BitConverter.DoubleToUInt64Bits(actual):x16} and of -x {BitConverter.DoubleToUInt64Bits(negated):x16}");
			}
		}

		pastExactReduction.Should().BeGreaterThan(2000);
		fdlibmDiffers.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void TheReferenceGivesKnownValues()
	{
		CorrectlyRounded.SinCos(1e22).Should().Be((-0.8522008497671888, 0.523214785395139));
		CorrectlyRounded.SinCos(Math.PI).Should().Be((1.2246467991473532e-16, -1.0));
	}

	/// <summary>
	/// The correctly rounded sine and cosine of a double, from 2/pi and pi/2 to 1,400 bits past the binary point, which
	/// reduces every double to within 2^-370 of its remainder, and the Taylor series in fixed point.
	/// </summary>
	private static class CorrectlyRounded
	{
		private const int Bits = 1400;

		private static readonly BigInteger Pi = ComputePi();

		private static readonly BigInteger TwoOverPi = (BigInteger.One << (2 * Bits + 1)) / Pi;

		private static readonly BigInteger HalfPi = Pi >> 1;

		public static (double Sin, double Cos) SinCos(double x)
		{
			var bits = BitConverter.DoubleToInt64Bits(Math.Abs(x));
			var exponent = (int)(bits >> 52);
			var mantissa = new BigInteger(bits & 0xFFFFFFFFFFFFF);
			if (exponent == 0)
			{
				exponent = 1;
			}
			else
			{
				mantissa += BigInteger.One << 52;
			}

			var shift = exponent - 1075;
			var t = shift >= 0 ? (mantissa * TwoOverPi) << shift : (mantissa * TwoOverPi) >> -shift;
			var n = (t + (BigInteger.One << (Bits - 1))) >> Bits;
			var r = ((t - (n << Bits)) * HalfPi) >> Bits;
			var r2 = (r * r) >> Bits;

			var sin = r;
			var term = r;
			for (var k = 1; !term.IsZero; k++)
			{
				term = -((term * r2) >> Bits) / (2 * k * ((2 * k) + 1));
				sin += term;
			}

			var cos = BigInteger.One << Bits;
			term = cos;
			for (var k = 1; !term.IsZero; k++)
			{
				term = -((term * r2) >> Bits) / (((2 * k) - 1) * 2 * k);
				cos += term;
			}

			var (s, c) = (int)(n % 4) switch
			{
				0 => (sin, cos),
				1 => (cos, -sin),
				2 => (-sin, -cos),
				_ => (-cos, sin),
			};

			return (x < 0 ? -Round(s) : Round(s), Round(c));
		}

		// The double nearest to value / 2^Bits, with ties to even.
		private static double Round(BigInteger value)
		{
			var magnitude = BigInteger.Abs(value);
			var shift = (int)magnitude.GetBitLength() - 53;
			var significand = magnitude >> shift;
			var rest = magnitude - (significand << shift);
			var half = BigInteger.One << (shift - 1);
			if (rest > half || (rest == half && !significand.IsEven))
			{
				significand += 1;
			}

			var rounded = Math.ScaleB((double)significand, shift - Bits);
			return value.Sign < 0 ? -rounded : rounded;
		}

		// pi times 2^Bits, from Machin's formula with 64 guard bits.
		private static BigInteger ComputePi()
		{
			const int guard = 64;
			var pi = (16 * ArctanOfInverse(5, Bits + guard)) - (4 * ArctanOfInverse(239, Bits + guard));
			return pi >> guard;
		}

		private static BigInteger ArctanOfInverse(int inverse, int bits)
		{
			var power = (BigInteger.One << bits) / inverse;
			var sum = power;
			var square = inverse * inverse;
			for (var k = 1; !power.IsZero; k++)
			{
				power /= square;
				var term = power / ((2 * k) + 1);
				sum += k % 2 == 0 ? term : -term;
			}

			return sum;
		}
	}
}
