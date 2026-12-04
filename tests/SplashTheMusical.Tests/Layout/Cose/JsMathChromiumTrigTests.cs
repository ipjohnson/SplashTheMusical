using System.Globalization;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Cose;

/// <summary>
/// <see cref="JsMath.ChromiumSin"/> and <see cref="JsMath.ChromiumCos"/>, which the cose-bilkent port calls in mermaid's
/// layouts, against Chromium's results in Fixtures/Cose/chromium-trig.txt, which <c>mise run cose-fixture</c> rewrites.
/// Node's fdlibm, <see cref="JsMath.Sin"/> and <see cref="JsMath.Cos"/>, gives other last bits on some of them.
/// </summary>
public class JsMathChromiumTrigTests
{
	private static readonly string TrigFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cose", "chromium-trig.txt");

	[Test]
	public void TheResultsAreChromiums()
	{
		var problems = new List<string>();
		var compared = 0;
		var fdlibmDiffers = 0;
		foreach (var line in File.ReadLines(TrigFile))
		{
			if (line.StartsWith('#'))
			{
				continue;
			}

			var parts = line.Split('\t');
			var x = double.Parse(parts[1], CultureInfo.InvariantCulture);
			var expected = ulong.Parse(parts[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			var (actual, fdlibm) = parts[0] == "sin" ? (JsMath.ChromiumSin(x), JsMath.Sin(x)) : (JsMath.ChromiumCos(x), JsMath.Cos(x));
			compared++;
			if (BitConverter.DoubleToUInt64Bits(fdlibm) != expected)
			{
				fdlibmDiffers++;
			}

			if (BitConverter.DoubleToUInt64Bits(actual) != expected)
			{
				problems.Add($"{line}: STM {BitConverter.DoubleToUInt64Bits(actual):x16}");
			}
		}

		Verify(() => compared > 5000);
		Verify(() => fdlibmDiffers > 0);
		Verify(!problems.Any(), $"{string.Join('\n', problems.Take(20))}");
	}

	[Test]
	public void TheEdgesAreKept()
	{
		Verify(() => double.IsNaN(JsMath.ChromiumSin(double.NaN)));
		Verify(() => double.IsNaN(JsMath.ChromiumCos(double.PositiveInfinity)));
		Verify(() => double.IsNegative(JsMath.ChromiumSin(-0.0)));
		Verify(() => JsMath.ChromiumCos(-0.0) == 1);
		Verify(() => JsMath.ChromiumSin(1e-300) == 1e-300);
		Verify(() => JsMath.ChromiumCos(7.4e-9) == 1);
		Verify(() => JsMath.ChromiumCos(1.4e-8) == 1 - Math.Pow(2, -53));
		Verify(() => JsMath.ChromiumSin(Math.PI) == 1.2246467991473532e-16);
		Verify(() => JsMath.ChromiumCos(Math.PI / 2) == 6.123233995736766e-17);
	}
}
