using SplashTheMusical.Common;

namespace SplashTheMusical.Tests.Common;

/// <summary>JavaMath gives what Java's Math, Double and Integer give where .NET's own functions differ.</summary>
public sealed class JavaMathTests
{
	private static readonly double[] Values =
	[
		double.NegativeInfinity, -1e300, -2.5, -1.0, -0.5, -double.Epsilon, -0.0, 0.0, double.Epsilon, 0.5, 1.0, 2.5, 1e300,
		double.PositiveInfinity, double.NaN,
	];

	[Test]
	[Arguments(0.5, 1.0)]
	[Arguments(1.5, 2.0)]
	[Arguments(2.5, 3.0)]
	[Arguments(-0.5, 0.0)]
	[Arguments(-1.5, -1.0)]
	[Arguments(-2.5, -2.0)]
	[Arguments(3.7, 4.0)]
	[Arguments(-3.7, -4.0)]
	[Arguments(0.49999999999999994, 0.0)]
	[Arguments(-0.49999999999999994, 0.0)]
	[Arguments(-0.2, 0.0)]
	[Arguments(-0.0, 0.0)]
	[Arguments(4503599627370497.0, 4503599627370497.0)]
	[Arguments(1e18, 1e18)]
	[Arguments(double.NaN, 0.0)]
	public void RoundsAsJavasMathRound(double value, double rounded)
	{
		var result = JavaMath.Round(value);

		result.Should().Be(rounded);
		double.IsNegative(result).Should().Be(double.IsNegative(rounded));
	}

	[Test]
	public void SignumKeepsZerosAndNaN()
	{
		JavaMath.Signum(2.5).Should().Be(1.0);
		JavaMath.Signum(-1e-300).Should().Be(-1.0);
		JavaMath.Signum(double.NegativeInfinity).Should().Be(-1.0);
		double.IsNegative(JavaMath.Signum(-0.0)).Should().BeTrue();
		JavaMath.Signum(0.0).Should().Be(0.0);
		double.IsNegative(JavaMath.Signum(0.0)).Should().BeFalse();
		double.IsNaN(JavaMath.Signum(double.NaN)).Should().BeTrue();
	}

	/// <summary>The JDK's Double.compare: after the operators, the order of the values' bits, with every NaN as Java's one NaN.</summary>
	[Test]
	public void ComparesAsJavasDoubleCompare()
	{
		var problems = new List<string>();
		foreach (var left in Values)
		{
			foreach (var right in Values)
			{
				var expected = Documented(left, right);
				var actual = JavaMath.Compare(left, right);
				if (actual != expected)
					problems.Add($"Compare({left}, {right}) is {actual}, Java gives {expected}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	public void MaxAndMinTakeNaNAndOrderTheZeros()
	{
		double.IsNaN(JavaMath.Max(double.NaN, 1.0)).Should().BeTrue();
		double.IsNaN(JavaMath.Min(1.0, double.NaN)).Should().BeTrue();
		double.IsNegative(JavaMath.Max(-0.0, 0.0)).Should().BeFalse();
		double.IsNegative(JavaMath.Min(0.0, -0.0)).Should().BeTrue();
		JavaMath.Max(-2.0, 3.5).Should().Be(3.5);
		JavaMath.Min(-2.0, 3.5).Should().Be(-2.0);
	}

	[Test]
	public void IntFunctionsAreJavas()
	{
		JavaMath.MaxInt(-3, 2).Should().Be(2);
		JavaMath.MinInt(-3, 2).Should().Be(-3);
		JavaMath.AbsInt(-7).Should().Be(7);
		JavaMath.CompareInt(int.MinValue, int.MaxValue).Should().Be(-1);
		JavaMath.CompareInt(int.MaxValue, int.MinValue).Should().Be(1);
		JavaMath.CompareInt(5, 5).Should().Be(0);
	}

	[Test]
	public void FloorCeilAbsAndSqrtAreIeees()
	{
		JavaMath.Floor(-2.5).Should().Be(-3.0);
		JavaMath.Ceil(-2.5).Should().Be(-2.0);
		double.IsNegative(JavaMath.Ceil(-0.5)).Should().BeTrue();
		JavaMath.Abs(-0.0).Should().Be(0.0);
		double.IsNegative(JavaMath.Abs(-0.0)).Should().BeFalse();
		JavaMath.Sqrt(2.0).Should().Be(1.4142135623730951);
	}

	private static int Documented(double left, double right)
	{
		if (left < right)
			return -1;
		if (left > right)
			return 1;
		// .NET's double.NaN has the sign bit set, and Java's doubleToLongBits gives 0x7FF8000000000000 for every NaN.
		var a = double.IsNaN(left) ? 0x7FF8000000000000L : BitConverter.DoubleToInt64Bits(left);
		var b = double.IsNaN(right) ? 0x7FF8000000000000L : BitConverter.DoubleToInt64Bits(right);
		return a == b ? 0 : a < b ? -1 : 1;
	}
}
