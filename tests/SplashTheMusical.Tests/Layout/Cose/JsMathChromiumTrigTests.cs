using System.Globalization;
using SplashTheMusical.Layout.Paths;
using VerificationGlue.Fluent;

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

		compared.Should().BeGreaterThan(5000);
		fdlibmDiffers.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[Test]
	public void TheEdgesAreKept()
	{
		double.IsNaN(JsMath.ChromiumSin(double.NaN)).Should().BeTrue();
		double.IsNaN(JsMath.ChromiumCos(double.PositiveInfinity)).Should().BeTrue();
		double.IsNegative(JsMath.ChromiumSin(-0.0)).Should().BeTrue();
		JsMath.ChromiumCos(-0.0).Should().Be(1);
		JsMath.ChromiumSin(1e-300).Should().Be(1e-300);
		JsMath.ChromiumCos(7.4e-9).Should().Be(1);
		JsMath.ChromiumCos(1.4e-8).Should().Be(1 - Math.Pow(2, -53));
		JsMath.ChromiumSin(Math.PI).Should().Be(1.2246467991473532e-16);
		JsMath.ChromiumCos(Math.PI / 2).Should().Be(6.123233995736766e-17);
	}
}
