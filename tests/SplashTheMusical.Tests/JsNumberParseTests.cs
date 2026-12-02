using System.Globalization;
using CsCheck;

namespace SplashTheMusical.Tests;

public class JsNumberParseTests
{
	[Test]
	[Arguments("0", 0d)]
	[Arguments("-0", -0d)]
	[Arguments("+12.5", 12.5)]
	[Arguments("1.", 1d)]
	[Arguments(".25", 0.25)]
	[Arguments("1e3", 1000d)]
	[Arguments("1.5E-2", 0.015)]
	[Arguments("4503599627370496", 4503599627370496d)]
	public void ReadsExactNumbers(string text, double expected)
	{
		Verify(() => JsNumberParse.TryExact(text, out var value) && value.Equals(expected) && double.IsNegative(value) == double.IsNegative(expected));
	}

	[Test]
	[Arguments("")]
	[Arguments("-")]
	[Arguments(".")]
	[Arguments("1.2.3")]
	[Arguments("1e")]
	[Arguments(" 1")]
	[Arguments("1e23")]
	[Arguments("0.12345678901234567")]
	[Arguments("90071992547409931")]
	public void LeavesOtherTextToDoubleParse(string text) => Verify(() => !JsNumberParse.TryExact(text, out _));

	[Test]
	public void ReadsWhatItReadsAsDoubleParseDoes() =>
		Gen.Select(Gen.Double, Gen.Int[0, 3]).Sample((value, form) =>
		{
			if (!double.IsFinite(value))
			{
				return;
			}

			var text = form switch
			{
				0 => value.ToString("R", CultureInfo.InvariantCulture),
				1 => JsNumber.ToString(value),
				2 => value.ToString("F6", CultureInfo.InvariantCulture),
				_ => Math.Round(value % 1e6, 3).ToString(CultureInfo.InvariantCulture),
			};
			if (JsNumberParse.TryExact(text, out var exact))
			{
				var parsed = double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
				Verify(BitConverter.DoubleToInt64Bits(exact) == BitConverter.DoubleToInt64Bits(parsed), $"{text}: {exact:R}, double.Parse {parsed:R}");
			}
		}, iter: 200_000);
}
