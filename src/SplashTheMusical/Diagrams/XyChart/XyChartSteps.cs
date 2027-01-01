using InauguralSwim;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>The round steps of a number axis, and the ends of the axis. Each step is 1, 2, 2.5 or 5 times a power of ten.</summary>
internal sealed class XyChartSteps(double low, double high, List<double> values)
{
	/// <summary>The size over which a number is taken for a missing one, so no sum of two numbers of a chart is infinite.</summary>
	public const double Largest = 1e300;

	/// <summary>The number from which an axis groups its digits. The years of an axis stay under it.</summary>
	private const double Grouped = 10000;

	/// <summary>The steps that <see cref="Of"/> tries of each power of ten, times ten.</summary>
	private static readonly int[] Sizes = BuildSizes();

	public double Low { get; } = low;

	public double High { get; } = high;

	/// <summary>The values with a label, from the lowest.</summary>
	public List<double> Values { get; } = values;

	/// <summary>The decimals of each label.</summary>
	public int Decimals { get; private init; }

	/// <summary>The steps between two ends.</summary>
	/// <param name="openLow">Whether the low end may move down to a round step. A closed one stays where the source puts it.</param>
	/// <param name="ideal">The number of steps to come near to.</param>
	/// <param name="most">The most steps the axis has room for.</param>
	/// <param name="whole">Whether the axis counts, so no step is smaller than 1.</param>
	public static XyChartSteps Of(double low, double high, bool openLow, bool openHigh, double ideal, double most, bool whole)
	{
		var span = high - low;
		var first = (int)Math.Floor(JsMath.Log10(span / Math.Max(1, most)));
		XyChartSteps? best = null;
		var least = double.PositiveInfinity;
		for (var power = first; power <= (whole ? Math.Max(0, first + 2) : first + 2); power++)
		{
			foreach (var size in Sizes)
			{
				var exponent = power - 1;
				if (whole && (power < 0 || (power == 0 && size == 25)))
				{
					continue;
				}

				var step = At(1, size, exponent);
				var (from, to) = (low / step, high / step);
				var slack = 1e-9 * Math.Max(1, Math.Max(Math.Abs(from), Math.Abs(to)));
				var start = openLow ? Math.Floor(from + slack) : Math.Ceiling(from - slack);
				var end = openHigh ? Math.Ceiling(to - slack) : Math.Floor(to + slack);
				var (newLow, newHigh) = (openLow ? At(start, size, exponent) : low, openHigh ? At(end, size, exponent) : high);
				var steps = (newHigh - newLow) / step;
				if (!(steps <= most + 1e-6) || !(end >= start))
				{
					continue;
				}

				// A closed end that a step meets has a label, which tells the reader where the axis starts or ends.
				var missed = (!openLow && Math.Abs(from - Math.Round(from)) > slack ? 1 : 0) + (!openHigh && Math.Abs(to - Math.Round(to)) > slack ? 1 : 0);
				var score = Math.Abs(steps - ideal) + (size == 25 ? 0.75 : 0) + (4 * missed) + (4 * (1 - (span / (newHigh - newLow))));
				if (score >= least)
				{
					continue;
				}

				least = score;
				var values = new List<double>();
				for (var k = 0; k <= (int)(end - start); k++)
				{
					values.Add(At(start + k, size, exponent));
				}

				best = new XyChartSteps(newLow, newHigh, values) { Decimals = Math.Max(0, size == 25 ? 1 - power : -power) };
			}
		}

		return best ?? new XyChartSteps(low, high, [low]);
	}

	/// <summary>The labels of <see cref="Values"/>, all with the same decimals.</summary>
	public List<string> Labels()
	{
		var grouped = Groups(Low, High);
		return Values.ConvertAll(value => Format(value, Decimals, grouped));
	}

	/// <summary>Whether the digits of an axis between two ends stand in groups of three.</summary>
	public static bool Groups(double low, double high) => Math.Max(Math.Abs(low), Math.Abs(high)) >= Grouped;

	/// <summary>A number with <paramref name="decimals"/> decimals or more, and a comma before each three digits when <paramref name="grouped"/>.</summary>
	public static string Format(double value, int decimals, bool grouped)
	{
		var text = JsNumber.ToString(value);
		if (text.Contains('e', StringComparison.Ordinal))
		{
			return text;
		}

		var dot = text.IndexOf('.', StringComparison.Ordinal);
		var whole = dot < 0 ? text : text[..dot];
		var rest = dot < 0 ? "" : text[(dot + 1)..];
		while (rest.Length < decimals)
		{
			rest += "0";
		}

		if (grouped)
		{
			var first = whole[0] == '-' ? 1 : 0;
			for (var at = whole.Length - 3; at > first; at -= 3)
			{
				whole = whole[..at] + "," + whole[at..];
			}
		}

		return rest.Length == 0 ? whole : whole + "." + rest;
	}

	// A division by a power of ten gives the number nearest to the decimal one, which a product with 0.1 does not.
	private static double At(double count, int size, int exponent) =>
		count == 0 ? 0 : exponent < 0 ? count * size / JsMath.Pow(10, -exponent) : count * size * JsMath.Pow(10, exponent);

	private static int[] BuildSizes() => [10, 20, 25, 50];
}
