// Upstream: d3-shape 3.2.1 src/arc.js, src/pie.js
// Upstream: d3-path 3.1.1 src/path.js
using System.Text;
using InauguralSwim;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>An arc of d3's <c>pie</c>: the angles of one value, clockwise from twelve o'clock, in radians.</summary>
internal readonly struct PieAngles(double startAngle, double endAngle)
{
	public double StartAngle { get; } = startAngle;

	public double EndAngle { get; } = endAngle;
}

/// <summary>
/// d3-shape's <c>pie</c> and <c>arc</c> as <c>pieRenderer.ts</c> calls them: <c>pie().value(d =&gt; d.value).sort(null)</c>,
/// and <c>arc()</c> with no corner radius and no pad angle, whose path d3-path writes with 3 digits.
/// </summary>
internal static class PieArc
{
	private const double ArcEpsilon = 1e-12;
	private const double PathEpsilon = 1e-6;
	private const double HalfPi = Math.PI / 2;
	private const double Tau = 2 * Math.PI;

	/// <summary><c>pie(data)</c> with <c>sort(null)</c>: the angles of each value, in the order given, over a full turn.</summary>
	public static PieAngles[] Pie(IReadOnlyList<double> values)
	{
		var sum = 0.0;
		foreach (var value in values)
		{
			if (value > 0)
			{
				sum += value;
			}
		}

		var k = sum != 0 ? Tau / sum : 0;
		var arcs = new PieAngles[values.Count];
		var a0 = 0.0;
		for (var i = 0; i < values.Count; i++)
		{
			var v = values[i];
			var a1 = a0 + (v > 0 ? v * k : 0);
			arcs[i] = new PieAngles(a0, a1);
			a0 = a1;
		}

		return arcs;
	}

	/// <summary><c>arc().innerRadius(r0).outerRadius(r1)</c> of the angles.</summary>
	public static string Path(double innerRadius, double outerRadius, PieAngles angles)
	{
		var path = new D3Path(new StringBuilder());
		var r0 = innerRadius;
		var r1 = outerRadius;
		var a0 = angles.StartAngle - HalfPi;
		var a1 = angles.EndAngle - HalfPi;
		var da = Math.Abs(a1 - a0);
		var cw = a1 > a0;
		if (r1 < r0)
		{
			(r0, r1) = (r1, r0);
		}

		if (!(r1 > ArcEpsilon))
		{
			path.MoveTo(0, 0);
		}
		else if (da > Tau - ArcEpsilon)
		{
			path.MoveTo(r1 * JsMath.Cos(a0), r1 * JsMath.Sin(a0));
			path.Arc(r1, a0, a1, !cw);
			if (r0 > ArcEpsilon)
			{
				path.MoveTo(r0 * JsMath.Cos(a1), r0 * JsMath.Sin(a1));
				path.Arc(r0, a1, a0, cw);
			}
		}
		else
		{
			var x01 = r1 * JsMath.Cos(a0);
			var y01 = r1 * JsMath.Sin(a0);
			var x10 = r0 * JsMath.Cos(a1);
			var y10 = r0 * JsMath.Sin(a1);
			path.MoveTo(x01, y01);
			if (da > ArcEpsilon)
			{
				path.Arc(r1, a0, a1, !cw);
			}

			if (!(r0 > ArcEpsilon) || !(da > ArcEpsilon))
			{
				path.LineTo(x10, y10);
			}
			else
			{
				path.Arc(r0, a1, a0, cw);
			}
		}

		path.ClosePath();
		return path.Text.ToString();
	}

	/// <summary><c>arc.centroid</c>: the middle of the arc's angles at the middle of its radii.</summary>
	public static (double X, double Y) Centroid(double innerRadius, double outerRadius, PieAngles angles)
	{
		var r = (innerRadius + outerRadius) / 2;
		var a = ((angles.StartAngle + angles.EndAngle) / 2) - (Math.PI / 2);
		return (JsMath.Cos(a) * r, JsMath.Sin(a) * r);
	}

	/// <summary>
	/// The tight box of the arc's shape around its centre, as a browser measures the path: the ends of both arcs, the
	/// centre when there is no hole, and each point of the outer circle at a quarter turn the arc passes.
	/// </summary>
	public static (double MinX, double MinY, double MaxX, double MaxY) Bounds(double innerRadius, double outerRadius, PieAngles angles)
	{
		var r0 = Math.Min(innerRadius, outerRadius);
		var r1 = Math.Max(innerRadius, outerRadius);
		var start = Math.Min(angles.StartAngle, angles.EndAngle);
		var end = Math.Max(angles.StartAngle, angles.EndAngle);
		if (end - start > Tau - ArcEpsilon)
		{
			return (-r1, -r1, r1, r1);
		}

		var minX = double.PositiveInfinity;
		var minY = double.PositiveInfinity;
		var maxX = double.NegativeInfinity;
		var maxY = double.NegativeInfinity;
		void Add(double x, double y)
		{
			minX = Math.Min(minX, x);
			minY = Math.Min(minY, y);
			maxX = Math.Max(maxX, x);
			maxY = Math.Max(maxY, y);
		}

		void AddAt(double radius, double angle) => Add(radius * JsMath.Sin(angle), -radius * JsMath.Cos(angle));

		AddAt(r1, start);
		AddAt(r1, end);
		if (r0 > ArcEpsilon)
		{
			AddAt(r0, start);
			AddAt(r0, end);
		}
		else
		{
			Add(0, 0);
		}

		for (var quarter = Math.Ceiling(start / HalfPi) * HalfPi; quarter < end; quarter += HalfPi)
		{
			AddAt(r1, quarter);
		}

		return (minX, minY, maxX, maxY);
	}

	/// <summary>d3-path's <c>Path</c> with 3 digits, for the commands <c>arc</c> writes.</summary>
	private struct D3Path(StringBuilder text)
	{
		private readonly PathWriter _numbers = new(text, PathWriter.LineDigits);
		private double _x0;
		private double _y0;
		private double? _x1;
		private double _y1;

		public readonly StringBuilder Text => text;

		public void MoveTo(double x, double y)
		{
			_x0 = x;
			_y0 = y;
			_x1 = x;
			_y1 = y;
			Command('M', x, y);
		}

		public void LineTo(double x, double y)
		{
			_x1 = x;
			_y1 = y;
			Command('L', x, y);
		}

		public void ClosePath()
		{
			if (_x1 is not null)
			{
				_x1 = _x0;
				_y1 = _y0;
				text.Append('Z');
			}
		}

		/// <summary><c>arc(0, 0, r, a0, a1, ccw)</c>.</summary>
		public void Arc(double r, double a0, double a1, bool ccw)
		{
			var dx = r * JsMath.Cos(a0);
			var dy = r * JsMath.Sin(a0);
			var cw = ccw ? 0 : 1;
			var da = ccw ? a0 - a1 : a1 - a0;
			if (_x1 is not { } x1)
			{
				Command('M', dx, dy);
			}
			else if (Math.Abs(x1 - dx) > PathEpsilon || Math.Abs(_y1 - dy) > PathEpsilon)
			{
				Command('L', dx, dy);
			}

			if (r == 0)
			{
				return;
			}

			if (da < 0)
			{
				da = (da % Tau) + Tau;
			}

			if (da > Tau - PathEpsilon)
			{
				ArcCommand(r, 1, cw, -dx, -dy);
				ArcCommand(r, 1, cw, dx, dy);
				_x1 = dx;
				_y1 = dy;
			}
			else if (da > PathEpsilon)
			{
				var x = r * JsMath.Cos(a1);
				var y = r * JsMath.Sin(a1);
				ArcCommand(r, da >= Math.PI ? 1 : 0, cw, x, y);
				_x1 = x;
				_y1 = y;
			}
		}

		private readonly void ArcCommand(double r, int large, int sweep, double x, double y)
		{
			text.Append('A');
			_numbers.Number(r);
			text.Append(',');
			_numbers.Number(r);
			text.Append(",0,");
			_numbers.Number(large);
			text.Append(',');
			_numbers.Number(sweep);
			text.Append(',');
			_numbers.Number(x);
			text.Append(',');
			_numbers.Number(y);
		}

		private readonly void Command(char command, double x, double y)
		{
			text.Append(command);
			_numbers.Number(x);
			text.Append(',');
			_numbers.Number(y);
		}
	}
}
