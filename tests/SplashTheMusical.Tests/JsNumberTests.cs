using AwesomeAssertions;
using CsCheck;

namespace SplashTheMusical.Tests;

public class JsNumberTests
{
	[Test]
	[Arguments(0d, "0")]
	[Arguments(-0d, "0")]
	[Arguments(16d, "16")]
	[Arguments(-8.5, "-8.5")]
	[Arguments(0.1, "0.1")]
	[Arguments(0.000001, "0.000001")]
	[Arguments(0.0000001, "1e-7")]
	[Arguments(1.5e-10, "1.5e-10")]
	[Arguments(1e15, "1000000000000000")]
	[Arguments(123456789012345680000d, "123456789012345680000")]
	[Arguments(1e21, "1e+21")]
	[Arguments(1.25e22, "1.25e+22")]
	[Arguments(double.NaN, "NaN")]
	[Arguments(double.NegativeInfinity, "-Infinity")]
	[Arguments(0.30000000000000004, "0.30000000000000004")]
	[Arguments(-1125899906842623.5, "-1125899906842623.5")]
	[Arguments(0.0012, "0.0012")]
	public void WritesNumbersAsJavaScriptDoes(double value, string text) => JsNumber.ToString(value).Should().Be(text);

	[Test]
	public void WritesAnyDoubleAsTheRoundTripDigitsDo() => Gen.Double.Sample(AgreesWithRoundTrip, iter: 200_000);

	[Test]
	public void WritesDecimalsAndTheirNeighboursAsTheRoundTripDigitsDo() =>
		Gen.Select(Gen.Long[-(1L << 53), 1L << 53], Gen.Int[0, 17], Gen.Int[-2, 2]).Sample((digits, scale, step) =>
		{
			var value = digits / Math.Pow(10, scale);
			for (; step < 0; step++)
			{
				value = Math.BitDecrement(value);
			}

			for (; step > 0; step--)
			{
				value = Math.BitIncrement(value);
			}

			AgreesWithRoundTrip(value);
		}, iter: 200_000);

	private static void AgreesWithRoundTrip(double value)
	{
		if (value == 0 || !double.IsFinite(value))
		{
			return;
		}

		Span<char> expected = stackalloc char[JsNumber.MaxLength];
		var length = JsNumber.FormatRoundTrip(value, expected);
		var core = JsNumber.ToString(value);
		var layout = SplashTheMusical.Layout.Paths.JsNumber.ToString(value);
		Verify(core == expected[..length].ToString(), $"{value:R}: {core}, round trip {expected[..length].ToString()}");
		Verify(layout == core, $"{value:R}: layout {layout}, core {core}");
	}
}
