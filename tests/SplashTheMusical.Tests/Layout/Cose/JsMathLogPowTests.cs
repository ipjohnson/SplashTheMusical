using System.Globalization;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Cose;

/// <summary>
/// <see cref="JsMath.Log"/> and <see cref="JsMath.Pow"/>, which cose-base's cooling calls, against V8's results in
/// Fixtures/Cose/math.txt, which <c>mise run cose-fixture</c> rewrites. .NET's <c>Math.Log</c> and <c>Math.Pow</c>
/// give other last bits on some of them.
/// </summary>
public class JsMathLogPowTests
{
	private static readonly string MathFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cose", "math.txt");

	[Test]
	public void TheResultsAreV8s()
	{
		var problems = new List<string>();
		var compared = 0;
		var dotnetDiffers = 0;
		foreach (var line in File.ReadLines(MathFile))
		{
			if (line.StartsWith('#'))
			{
				continue;
			}

			var parts = line.Split('\t');
			var expected = ulong.Parse(parts[^1], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			var x = double.Parse(parts[1], CultureInfo.InvariantCulture);
			double actual;
			double dotnet;
			if (parts[0] == "log")
			{
				actual = JsMath.Log(x);
				dotnet = Math.Log(x);
			}
			else
			{
				var y = double.Parse(parts[2], CultureInfo.InvariantCulture);
				actual = JsMath.Pow(x, y);
				dotnet = Math.Pow(x, y);
			}

			compared++;
			if (BitConverter.DoubleToUInt64Bits(dotnet) != expected)
			{
				dotnetDiffers++;
			}

			if (BitConverter.DoubleToUInt64Bits(actual) != expected)
			{
				problems.Add($"{line}: STM {BitConverter.DoubleToUInt64Bits(actual):x16}");
			}
		}

		Verify(() => compared > 1000);
		Verify(() => dotnetDiffers > 0);
		Verify(!problems.Any(), $"{string.Join('\n', problems.Take(20))}");
	}

	[Test]
	[Arguments(1.0, double.PositiveInfinity)]
	[Arguments(-1.0, double.NegativeInfinity)]
	[Arguments(2.0, double.NaN)]
	public void JavaScriptsSpecialPowersAreKept(double x, double y) => Verify(() => double.IsNaN(JsMath.Pow(x, y)));

	[Test]
	public void TheEdgesOfLogAreKept()
	{
		Verify(() => JsMath.Log(0) == double.NegativeInfinity);
		Verify(() => double.IsNaN(JsMath.Log(-1)));
		Verify(() => JsMath.Log(1) == 0);
		Verify(() => JsMath.Log(double.PositiveInfinity) == double.PositiveInfinity);
		Verify(() => JsMath.Log(double.Epsilon) == -744.4400719213812);
	}
}
