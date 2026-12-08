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
	[Arguments(71.6328125, "71.6328125")]
	[Arguments(-0.0703125, "-0.0703125")]
	[Arguments(15.399999999999999, "15.399999999999999")]
	[Arguments(0.30000000000000004, "0.30000000000000004")]
	[Arguments(999999999999999d, "999999999999999")]
	[Arguments(0.00000123, "0.00000123")]
	public void WritesNumbersAsJavaScriptDoes(double value, string text) => JsNumber.ToString(value).Should().Be(text);

	[Test]
	public void TheDecimalShortcutWritesWhatTheShortestDigitsGive()
	{
		var decimals = Gen.Select(Gen.Long[-999_999_999_999_999, 999_999_999_999_999], Gen.Int[0, 12], (m, k) => m / Math.Pow(10, k));
		var dyadic = Gen.Select(Gen.Long[-(1L << 40), 1L << 40], Gen.Int[0, 30], (m, k) => m / Math.Pow(2, k));
		var near = Gen.Select(decimals, Gen.Int[-3, 3], Step);
		Gen.OneOf(decimals, dyadic, near, Gen.Double).Sample(
			value =>
			{
				if (value == 0 || !double.IsFinite(value))
				{
					return;
				}

				var text = JsNumber.ToString(value);
				Span<char> shortest = stackalloc char[JsNumber.MaxLength];
				var expected = new string(shortest[..JsNumber.FormatShortest(value, shortest)]);
				text.Should().Be(expected, $"{value:R}: {text} against {expected}");
			},
			iter: 1_000_000);

		static double Step(double value, int steps)
		{
			for (var i = 0; i < Math.Abs(steps); i++)
			{
				value = steps > 0 ? Math.BitIncrement(value) : Math.BitDecrement(value);
			}

			return value;
		}
	}

	/// <summary>
	/// ECMA-262's Number::toString: the shortest digits that round-trip, with an exponent below 10^-6 and from 10^21 up,
	/// checked without the formatter's own steps.
	/// </summary>
	[Test]
	public void TheShortestDigitsTakeJavaScriptsLayout()
	{
		var scaled = Gen.Select(Gen.Double[1, 10], Gen.Int[-9, 23], Gen.Bool, (m, e, negative) => (negative ? -1 : 1) * m * Math.Pow(10, e));
		Gen.OneOf(scaled, Gen.Double).Sample(
			value =>
			{
				if (value == 0 || !double.IsFinite(value))
				{
					return;
				}

				var text = JsNumber.ToString(value);
				var magnitude = Math.Abs(value);
				var reason = $"{value:R} written {text}";
				double.Parse(text, System.Globalization.CultureInfo.InvariantCulture).Should().Be(value, reason);
				text.Contains('e', StringComparison.Ordinal).Should().Be(magnitude < 1e-6 || magnitude >= 1e21, reason);
				Digits(text).Should().Be(Digits(value.ToString("R", System.Globalization.CultureInfo.InvariantCulture)), reason);
			},
			iter: 1_000_000);

		// The significant digits, without the sign, the point, the exponent and the zeros at either end.
		static string Digits(string text)
		{
			var mantissa = text.Split('e', 'E')[0];
			return mantissa.Replace("-", "", StringComparison.Ordinal).Replace(".", "", StringComparison.Ordinal).Trim('0');
		}
	}
}
