using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Paths;

/// <summary>
/// <see cref="JsMath.ChromiumSin"/> and <see cref="JsMath.ChromiumCos"/>, which round on a fast path when they can,
/// against the exact sums they fall back on, on seeded arguments that reach the fast path, its fallback and both sides
/// of its limit.
/// </summary>
public class JsMathChromiumFastTests
{
	[VerifyTest]
	public void TheFastPathGivesTheExactSumsResults()
	{
		var random = new Random(0x51c05);
		var problems = new List<string>();
		for (var i = 0; i < 200_000; i++)
		{
			var x = (i % 6) switch
			{
				0 => (random.NextDouble() - 0.5) * 4 * Math.PI,
				1 => (random.NextDouble() - 0.5) * 2000,
				2 => (random.NextDouble() - 0.5) * 2.2e6,
				3 => (random.NextDouble() - 0.5) * 1e-3,
				4 => (Math.PI / 2 * random.Next(-1000, 1000)) + ((random.NextDouble() - 0.5) * 1e-9),
				_ => random.Next(-720, 720) * Math.PI / 180,
			};

			Compare("sin", x, JsMath.ChromiumSin(x), JsMath.ChromiumSinExact(x), problems);
			Compare("cos", x, JsMath.ChromiumCos(x), JsMath.ChromiumCosExact(x), problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	[Row(0.0)]
	[Row(-0.0)]
	[Row(1e-300)]
	[Row(1048575.9)]
	[Row(1048576.0)]
	[Row(double.NaN)]
	[Row(double.PositiveInfinity)]
	public void TheEdgesGiveTheExactSumsResults(double x)
	{
		BitConverter.DoubleToInt64Bits(JsMath.ChromiumSin(x)).Should().Be(BitConverter.DoubleToInt64Bits(JsMath.ChromiumSinExact(x)));
		BitConverter.DoubleToInt64Bits(JsMath.ChromiumCos(x)).Should().Be(BitConverter.DoubleToInt64Bits(JsMath.ChromiumCosExact(x)));
	}

	private static void Compare(string function, double x, double actual, double exact, List<string> problems)
	{
		if (BitConverter.DoubleToInt64Bits(actual) != BitConverter.DoubleToInt64Bits(exact))
		{
			problems.Add($"{function}({x:R}): {actual:R}, the exact sum {exact:R}");
		}
	}
}
