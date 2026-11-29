// Upstream: d3-scale 4.0.3 src/linear.js, src/continuous.js, src/band.js and d3-array 3.2.5 src/ticks.js
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// d3's <c>scaleLinear()</c> with a domain and a range of two numbers each, as <c>bimap</c> builds it with
/// <c>interpolateNumber</c>, and its <c>ticks()</c>.
/// </summary>
internal readonly struct XyChartLinearScale(double d0, double d1, double r0, double r1)
{
	/// <summary>The scale of <paramref name="x"/>, which is NaN, d3's <c>unknown</c>, for NaN.</summary>
	public double Map(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}

		return d1 < d0 ? Interpolate(r1, r0, Normalize(d1, d0, x)) : Interpolate(r0, r1, Normalize(d0, d1, x));
	}

	/// <summary><c>scale.ticks()</c>: d3-array's <c>ticks</c> of the domain, 10 of them as near as round numbers allow.</summary>
	public List<double> Ticks() => Ticks(d0, d1, 10);

	private static double Normalize(double a, double b, double x)
	{
		var span = b - a;
		return span != 0 && !double.IsNaN(span) ? (x - a) / span : double.IsNaN(span) ? double.NaN : 0.5;
	}

	private static double Interpolate(double a, double b, double t) => (a * (1 - t)) + (b * t);

	private static readonly double E10 = Math.Sqrt(50);
	private static readonly double E5 = Math.Sqrt(10);
	private static readonly double E2 = Math.Sqrt(2);

	internal static List<double> Ticks(double start, double stop, double count)
	{
		if (!(count > 0))
		{
			return [];
		}

		if (start == stop)
		{
			return [start];
		}

		var reverse = stop < start;
		var (i1, i2, inc) = reverse ? TickSpec(stop, start, count) : TickSpec(start, stop, count);
		if (!(i2 >= i1))
		{
			return [];
		}

		var n = (int)(i2 - i1 + 1);
		var ticks = new List<double>(n);
		for (var i = 0; i < n; i++)
		{
			var k = reverse ? i2 - i : i1 + i;
			ticks.Add(inc < 0 ? k / -inc : k * inc);
		}

		return ticks;
	}

	private static (double I1, double I2, double Inc) TickSpec(double start, double stop, double count)
	{
		var step = (stop - start) / Math.Max(0, count);
		var power = Math.Floor(Math.Log10(step));
		var error = step / Math.Pow(10, power);
		var factor = error >= E10 ? 10 : error >= E5 ? 5 : error >= E2 ? 2 : 1;
		double i1, i2, inc;
		if (power < 0)
		{
			inc = Math.Pow(10, -power) / factor;
			i1 = JsMath.Round(start * inc);
			i2 = JsMath.Round(stop * inc);
			if (i1 / inc < start)
			{
				++i1;
			}

			if (i2 / inc > stop)
			{
				--i2;
			}

			inc = -inc;
		}
		else
		{
			inc = Math.Pow(10, power) * factor;
			i1 = JsMath.Round(start / inc);
			i2 = JsMath.Round(stop / inc);
			if (i1 * inc < start)
			{
				++i1;
			}

			if (i2 * inc > stop)
			{
				--i2;
			}
		}

		if (i2 < i1 && count >= 0.5 && count < 2)
		{
			return TickSpec(start, stop, count * 2);
		}

		return (i1, i2, inc);
	}
}

/// <summary>
/// d3's <c>scaleBand().domain(categories).range([r0, r1]).paddingInner(1).paddingOuter(0).align(0.5)</c>, as
/// <c>BandAxis.recalculateScale</c> sets it. The domain holds each category once, at its first place.
/// </summary>
internal sealed class XyChartBandScale
{
	private readonly Dictionary<string, int> _index = new(StringComparer.Ordinal);
	private readonly double[] _values;

	public XyChartBandScale(IReadOnlyList<string> categories, double r0, double r1)
	{
		foreach (var category in categories)
		{
			_index.TryAdd(category, _index.Count);
		}

		var n = _index.Count;
		var reverse = r1 < r0;
		var start = reverse ? r1 : r0;
		var stop = reverse ? r0 : r1;
		var step = (stop - start) / Math.Max(1, n - 1);
		start += (stop - start - (step * (n - 1))) * 0.5;
		_values = new double[n];
		for (var i = 0; i < n; i++)
		{
			_values[reverse ? n - 1 - i : i] = start + (step * i);
		}
	}

	/// <summary>The place of <paramref name="category"/>, or <c>null</c>, d3's <c>unknown</c>, when the domain lacks it.</summary>
	public double? Map(string category) => _index.TryGetValue(category, out var i) ? _values[i] : null;
}
