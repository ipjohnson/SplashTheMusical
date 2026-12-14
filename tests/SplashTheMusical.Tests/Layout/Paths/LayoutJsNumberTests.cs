using System.Globalization;
using System.Numerics;
using CsCheck;
using LayoutJsNumber = SplashTheMusical.Layout.Paths.JsNumber;

namespace SplashTheMusical.Tests.Layout.Paths;

/// <summary>The layout project's <c>JsNumber</c>, which is written in InauguralSwim's subset, held to .NET's formats.</summary>
public class LayoutJsNumberTests
{
	[VerifyTest]
	[Row(0d, "0")]
	[Row(-0d, "0")]
	[Row(16d, "16")]
	[Row(-8.5, "-8.5")]
	[Row(0.1, "0.1")]
	[Row(0.000001, "0.000001")]
	[Row(0.0000001, "1e-7")]
	[Row(-0.0000001, "-1e-7")]
	[Row(1.5e-10, "1.5e-10")]
	[Row(1e15, "1000000000000000")]
	[Row(1e16, "10000000000000000")]
	[Row(9007199254740992d, "9007199254740992")]
	[Row(1152921504606846976d, "1152921504606847000")]
	[Row(123456789012345680000d, "123456789012345680000")]
	[Row(1e21, "1e+21")]
	[Row(1.25e22, "1.25e+22")]
	[Row(1e23, "1e+23")]
	[Row(-1.5e300, "-1.5e+300")]
	[Row(1.7976931348623157e308, "1.7976931348623157e+308")]
	[Row(2.2250738585072014e-308, "2.2250738585072014e-308")]
	[Row(5e-324, "5e-324")]
	[Row(1.5e-323, "1.5e-323")]
	[Row(9.5367431640625e-7, "9.5367431640625e-7")]
	[Row(3.4028234663852886e38, "3.4028234663852886e+38")]
	[Row(double.NaN, "NaN")]
	[Row(double.PositiveInfinity, "Infinity")]
	[Row(double.NegativeInfinity, "-Infinity")]
	[Row(71.6328125, "71.6328125")]
	[Row(-0.0703125, "-0.0703125")]
	[Row(15.399999999999999, "15.399999999999999")]
	[Row(0.30000000000000004, "0.30000000000000004")]
	[Row(1.2345678901234567, "1.2345678901234567")]
	[Row(999999999999999d, "999999999999999")]
	[Row(0.00000123, "0.00000123")]
	public void WritesNumbersAsJavaScriptDoes(double value, string text) => LayoutJsNumber.ToString(value).Should().Be(text);

	/// <summary>
	/// .NET's "R" format writes digits that do not read back at some powers of two, where the gap below is half the gap
	/// above. JavaScript writes digits that do. A row's double is written with "R" too, so these are made here.
	/// </summary>
	[VerifyTest]
	public void PowersOfTwoReadBack()
	{
		var power = Math.ScaleB(1.0, -25);
		LayoutJsNumber.ToString(power).Should().Be("2.9802322387695312e-8");
		LayoutJsNumber.ToString(Math.BitDecrement(power)).Should().Be("2.980232238769531e-8");
		LayoutJsNumber.ToString(Math.BitIncrement(power)).Should().Be("2.980232238769532e-8");
		ShortestReference.Format(power).Should().Be("2.980232238769531e-8");
	}

	/// <summary>
	/// The digits read back as the value, and they are .NET's shortest round-trip digits wherever those read back too.
	/// </summary>
	[VerifyTest]
	public void TheDigitsAreDotNetsShortestRoundTrip()
	{
		var decimals = Gen.Select(Gen.Long[-999_999_999_999_999, 999_999_999_999_999], Gen.Int[0, 20], (m, k) => m / Math.Pow(10, k));
		var dyadic = Gen.Select(Gen.Long[-(1L << 53), 1L << 53], Gen.Int[-60, 60], (m, k) => Math.ScaleB(m, k));
		var powersOfTwo = Gen.Select(Gen.Int[-1074, 1023], Gen.Int[-2, 2], (e, steps) => Step(Math.ScaleB(1.0, e), steps));
		var scaled = Gen.Select(Gen.Double[1, 10], Gen.Int[-30, 30], (m, e) => m * Math.Pow(10, e));
		var subnormal = Gen.Long[1, (1L << 52) - 1].Select(BitConverter.Int64BitsToDouble);
		var anyBits = Gen.Long.Select(BitConverter.Int64BitsToDouble);
		var near = Gen.Select(decimals, Gen.Int[-3, 3], Step);
		Gen.OneOf(decimals, near, dyadic, powersOfTwo, scaled, subnormal, anyBits, Gen.Double).Sample(
			value =>
			{
				if (value == 0 || !double.IsFinite(value))
				{
					return;
				}

				var text = LayoutJsNumber.ToString(value);
				var reference = ShortestReference.Format(value);
				var reason = $"{value:R}: {text} against {reference}";
				double.Parse(text, CultureInfo.InvariantCulture).Should().Be(value, reason);
				if (double.Parse(reference, CultureInfo.InvariantCulture) == value)
				{
					text.Should().Be(reference, reason);
				}

			},
			iter: 300_000);

		static double Step(double value, int steps)
		{
			for (var i = 0; i < Math.Abs(steps); i++)
			{
				value = steps > 0 ? Math.BitIncrement(value) : Math.BitDecrement(value);
			}

			return value;
		}
	}

	[VerifyTest]
	[Row(1.005, 2, "1.00")]
	[Row(1.45, 1, "1.4")]
	[Row(0.5, 0, "1")]
	[Row(0.125, 2, "0.13")]
	[Row(0.0009765625, 9, "0.000976563")]
	[Row(2.5, 0, "3")]
	[Row(-2.5, 0, "-3")]
	[Row(123.456, 0, "123")]
	[Row(123.456, 3, "123.456")]
	[Row(0.1, 20, "0.10000000000000000555")]
	[Row(0.000001, 7, "0.0000010")]
	[Row(1e-10, 3, "0.000")]
	[Row(-0.0001, 2, "-0.00")]
	[Row(-0d, 2, "0.00")]
	[Row(0d, 0, "0")]
	[Row(12345678901234567890d, 2, "12345678901234567168.00")]
	[Row(1e21, 2, "1e+21")]
	[Row(-1e21, 2, "-1e+21")]
	[Row(double.NaN, 2, "NaN")]
	[Row(double.PositiveInfinity, 1, "Infinity")]
	[Row(double.NegativeInfinity, 1, "-Infinity")]
	public void ToFixedWritesAsJavaScriptDoes(double value, int digits, string text) => LayoutJsNumber.ToFixed(value, digits).Should().Be(text);

	[VerifyTest]
	public void ToFixedRoundsTheExactValueHalfUp()
	{
		var scaled = Gen.Select(Gen.Double[-10, 10], Gen.Int[-12, 20], (m, e) => m * Math.Pow(10, e));
		var ties = Gen.Select(Gen.Int[-1_000_000, 1_000_000], Gen.Int[1, 12], (m, k) => Math.ScaleB(m + 0.5, -k));
		var decimals = Gen.Select(Gen.Long[-999_999_999_999_999, 999_999_999_999_999], Gen.Int[0, 12], (m, k) => m / Math.Pow(10, k));
		Gen.Select(Gen.OneOf(scaled, ties, decimals, Gen.Double), Gen.OneOf(Gen.Int[0, 12], Gen.Int[0, 100])).Sample(
			(value, digits) =>
			{
				if (double.IsNaN(value) || Math.Abs(value) >= 1e21)
				{
					return;
				}

				LayoutJsNumber.ToFixed(value, digits).Should().Be(FixedReference(value, digits), $"{value:R} to {digits}");
			},
			iter: 300_000);

		// ECMA-262's toFixed in exact integers: n is the integer nearest the value times 10^digits, the larger of two.
		// .NET's F format rounds a tie to even, so it is no reference.
		static string FixedReference(double value, int digits)
		{
			var bits = BitConverter.DoubleToInt64Bits(Math.Abs(value));
			var biased = (int)(bits >> 52);
			var significand = new BigInteger(biased == 0 ? bits : (bits & ((1L << 52) - 1)) | (1L << 52));
			var exponent = (biased == 0 ? 1 : biased) - 1075;
			var numerator = significand * BigInteger.Pow(10, digits);
			var denominator = BigInteger.One;
			if (exponent >= 0)
			{
				numerator <<= exponent;
			}
			else
			{
				denominator <<= -exponent;
			}

			var n = ((2 * numerator) + denominator) / (2 * denominator);
			var text = n.ToString(CultureInfo.InvariantCulture).PadLeft(digits + 1, '0');
			if (digits > 0)
			{
				text = text[..^digits] + "." + text[^digits..];
			}

			return value < 0 ? "-" + text : text;
		}
	}

	[VerifyTest]
	public void ToFixedTakesZeroToAHundredDigits()
	{
		LayoutJsNumber.ToFixed(5e-324, 100).Should().Be("0." + new string('0', 100));
		LayoutJsNumber.ToFixed(-1e20, 100).Length.Should().Be(LayoutJsNumber.MaxFixedLength);
		Throws<ArgumentOutOfRangeException>(() => LayoutJsNumber.ToFixed(1, 101));
		Throws<ArgumentOutOfRangeException>(() => LayoutJsNumber.ToFixed(1, -1));
	}

	[VerifyTest]
	[Row(0d, "0")]
	[Row(9d, "9")]
	[Row(10d, "10")]
	[Row(1234567d, "1234567")]
	[Row(9007199254740992d, "9007199254740992")]
	public void FormatWholeWritesTheDigits(double whole, string text)
	{
		Span<char> buffer = stackalloc char[LayoutJsNumber.MaxLength];
		new string(buffer[..LayoutJsNumber.FormatWhole(whole, buffer)]).Should().Be(text);
	}
}
