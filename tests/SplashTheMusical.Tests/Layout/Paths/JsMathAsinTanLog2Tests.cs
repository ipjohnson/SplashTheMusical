using System.Globalization;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Tests.Layout.Paths;

/// <summary>
/// <see cref="JsMath.Asin"/>, <see cref="JsMath.Tan"/> and <see cref="JsMath.Log2"/> against V8's results in
/// Fixtures/Math/asin-tan-log2.txt, which <c>mise run math-fixture</c> rewrites.
/// </summary>
public class JsMathAsinTanLog2Tests
{
	private static readonly string MathFile = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Math", "asin-tan-log2.txt");

	[VerifyTest]
	[Row("asin")]
	[Row("tan")]
	[Row("log2")]
	public void TheResultsAreV8s(string function)
	{
		var problems = new List<string>();
		var compared = 0;
		foreach (var line in File.ReadLines(MathFile))
		{
			var parts = line.Split('\t');
			if (line.StartsWith('#') || parts[0] != function)
			{
				continue;
			}

			var expected = ulong.Parse(parts[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			var x = double.Parse(parts[1], CultureInfo.InvariantCulture);
			var actual = function switch
			{
				"asin" => JsMath.Asin(x),
				"tan" => JsMath.Tan(x),
				_ => JsMath.Log2(x),
			};

			compared++;
			if (BitConverter.DoubleToUInt64Bits(actual) != expected && !(double.IsNaN(actual) && double.IsNaN(BitConverter.UInt64BitsToDouble(expected))))
			{
				problems.Add($"{line}: STM {BitConverter.DoubleToUInt64Bits(actual):x16}");
			}
		}

		compared.Should().BeGreaterThan(500);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(20))}");
	}

	[VerifyTest]
	public void Log2OfAPowerOfTwoIsItsExponent()
	{
		for (var k = -1074; k <= 1023; k++)
		{
			JsMath.Log2(Math.ScaleB(1.0, k)).Should().Be(k);
		}
	}
}
