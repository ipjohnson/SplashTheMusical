using System.Globalization;
using InauguralSwim;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The first and last point of a <c>path</c>, <c>line</c> or <c>polyline</c>, and its direction there in degrees, where
/// the attribute output puts the shapes of its markers.
/// </summary>
/// <remarks>
/// The direction at an end is that of the nearest segment with a length, as browsers take it, so a zero-length last
/// segment takes the direction of the one before it. A curve whose control point is on its end point takes the
/// direction towards the next control point. With no segment of any length the direction is 0.
/// </remarks>
internal readonly struct MarkerEnds(double startX, double startY, double startAngle, double endX, double endY, double endAngle)
{
	public double StartX { get; } = startX;

	public double StartY { get; } = startY;

	public double StartAngle { get; } = startAngle;

	public double EndX { get; } = endX;

	public double EndY { get; } = endY;

	public double EndAngle { get; } = endAngle;

	/// <summary>
	/// The ends of the path data <paramref name="data"/>: the commands M, L, H, V, C, Q, A and Z in both cases. A browser
	/// draws a path up to its first error, so a number JavaScript writes as <c>NaN</c> or <c>Infinity</c> ends it there.
	/// </summary>
	/// <returns>The ends, or <c>null</c> when the data draws nothing.</returns>
	/// <exception cref="FormatException">The data holds another command.</exception>
	public static MarkerEnds? Path(ReadOnlySpan<char> data)
	{
		var reader = new Reader(data);
		var ends = new Builder();
		double x = 0, y = 0, startX = 0, startY = 0;
		var command = '\0';
		var closed = false;
		while (reader.Next(ref command))
		{
			var relative = char.IsLower(command);
			var ox = relative ? x : 0;
			var oy = relative ? y : 0;
			switch (char.ToUpperInvariant(command))
			{
				case 'M':
					{
						var mx = reader.Number() + ox;
						var my = reader.Number() + oy;
						if (reader.Failed)
						{
							return ends.Result(x, y);
						}

						(x, y, startX, startY) = (mx, my, mx, my);
						ends.Move(x, y);
						command = relative ? 'l' : 'L';
						break;
					}

				case 'L':
				case 'H':
				case 'V':
					{
						var upper = char.ToUpperInvariant(command);
						var lx = upper == 'V' ? x : reader.Number() + ox;
						var ly = upper == 'H' ? y : reader.Number() + oy;
						if (reader.Failed)
						{
							return ends.Result(x, y);
						}

						ends.Segment(lx - x, ly - y, lx - x, ly - y);
						(x, y) = (lx, ly);
						break;
					}

				case 'C':
					{
						var c1x = reader.Number() + ox;
						var c1y = reader.Number() + oy;
						var c2x = reader.Number() + ox;
						var c2y = reader.Number() + oy;
						var cx = reader.Number() + ox;
						var cy = reader.Number() + oy;
						if (reader.Failed)
						{
							return ends.Result(x, y);
						}

						var (sx, sy) = First(c1x - x, c1y - y, c2x - x, c2y - y, cx - x, cy - y);
						var (ex, ey) = First(cx - c2x, cy - c2y, cx - c1x, cy - c1y, cx - x, cy - y);
						ends.Segment(sx, sy, ex, ey);
						(x, y) = (cx, cy);
						break;
					}

				case 'Q':
					{
						var qx = reader.Number() + ox;
						var qy = reader.Number() + oy;
						var qEndX = reader.Number() + ox;
						var qEndY = reader.Number() + oy;
						if (reader.Failed)
						{
							return ends.Result(x, y);
						}

						var (sx, sy) = First(qx - x, qy - y, qEndX - x, qEndY - y, 0, 0);
						var (ex, ey) = First(qEndX - qx, qEndY - qy, qEndX - x, qEndY - y, 0, 0);
						ends.Segment(sx, sy, ex, ey);
						(x, y) = (qEndX, qEndY);
						break;
					}

				case 'A':
					{
						var rx = reader.Number();
						var ry = reader.Number();
						var rotation = reader.Number();
						var large = reader.Number() != 0;
						var sweep = reader.Number() != 0;
						var ax = reader.Number() + ox;
						var ay = reader.Number() + oy;
						if (reader.Failed)
						{
							return ends.Result(x, y);
						}

						var (sx, sy, ex, ey) = ArcTangents(x, y, rx, ry, rotation, large, sweep, ax, ay);
						ends.Segment(sx, sy, ex, ey);
						(x, y) = (ax, ay);
						break;
					}

				case 'Z':
					ends.Segment(startX - x, startY - y, startX - x, startY - y);
					(x, y) = (startX, startY);
					closed = true;
					continue;
				default:
					throw new FormatException($"The attribute output does not place markers on the path command '{command}' in {data}");
			}

			closed = false;
		}

		return ends.Result(x, y, closed);
	}

	/// <summary>The ends of a <c>line</c>.</summary>
	public static MarkerEnds Line(double x1, double y1, double x2, double y2)
	{
		var ends = new Builder();
		ends.Move(x1, y1);
		ends.Segment(x2 - x1, y2 - y1, x2 - x1, y2 - y1);
		return ends.Result(x2, y2)!.Value;
	}

	/// <summary>The ends of a <c>polyline</c>'s <paramref name="points"/>, or <c>null</c> when it has none.</summary>
	/// <remarks>A browser draws the points up to an odd last number or one it cannot read.</remarks>
	public static MarkerEnds? Polyline(ReadOnlySpan<char> points)
	{
		var reader = new Reader(points);
		var ends = new Builder();
		double x = 0, y = 0;
		var first = true;
		while (reader.More())
		{
			var px = reader.Number();
			var py = reader.Number();
			if (reader.Failed)
			{
				break;
			}

			if (first)
			{
				ends.Move(px, py);
				first = false;
			}
			else
			{
				ends.Segment(px - x, py - y, px - x, py - y);
			}

			(x, y) = (px, py);
		}

		return ends.Result(x, y);
	}

	// The first of the vectors with a length, or the last when none has one.
	private static (double X, double Y) First(double ax, double ay, double bx, double by, double cx, double cy) =>
		ax != 0 || ay != 0 ? (ax, ay) : bx != 0 || by != 0 ? (bx, by) : (cx, cy);

	// The directions an arc leaves its start and reaches its end, from the SVG spec's centre parameterization. An arc
	// with a radius of 0 is a line.
	private static (double StartX, double StartY, double EndX, double EndY) ArcTangents(double x1, double y1, double rx, double ry, double rotation, bool large, bool sweep, double x2, double y2)
	{
		rx = Math.Abs(rx);
		ry = Math.Abs(ry);
		if (x1 == x2 && y1 == y2)
		{
			return (0, 0, 0, 0);
		}

		if (rx == 0 || ry == 0)
		{
			return (x2 - x1, y2 - y1, x2 - x1, y2 - y1);
		}

		var phi = rotation * Math.PI / 180;
		var cos = JsMath.Cos(phi);
		var sin = JsMath.Sin(phi);
		var dx = (x1 - x2) / 2;
		var dy = (y1 - y2) / 2;
		var x1p = (cos * dx) + (sin * dy);
		var y1p = (-sin * dx) + (cos * dy);
		var lambda = (x1p * x1p / (rx * rx)) + (y1p * y1p / (ry * ry));
		if (lambda > 1)
		{
			rx *= Math.Sqrt(lambda);
			ry *= Math.Sqrt(lambda);
		}

		var numerator = (rx * rx * ry * ry) - (rx * rx * y1p * y1p) - (ry * ry * x1p * x1p);
		var denominator = (rx * rx * y1p * y1p) + (ry * ry * x1p * x1p);
		var coefficient = Math.Sqrt(Math.Max(0, numerator / denominator)) * (large == sweep ? -1 : 1);
		var cxp = coefficient * rx * y1p / ry;
		var cyp = -coefficient * ry * x1p / rx;
		var start = JsMath.Atan2((y1p - cyp) / ry, (x1p - cxp) / rx);
		var end = JsMath.Atan2((-y1p - cyp) / ry, (-x1p - cxp) / rx);
		var direction = sweep ? 1 : -1;
		var (sx, sy) = Tangent(start);
		var (ex, ey) = Tangent(end);
		return (sx, sy, ex, ey);

		(double X, double Y) Tangent(double angle) =>
			(direction * ((-rx * cos * JsMath.Sin(angle)) - (ry * sin * JsMath.Cos(angle))),
				direction * ((-rx * sin * JsMath.Sin(angle)) + (ry * cos * JsMath.Cos(angle))));
	}

	private static double Degrees(double x, double y) => x == 0 && y == 0 ? 0 : JsMath.Atan2(y, x) * 180 / Math.PI;

	private struct Builder
	{
		private bool _started;
		private double _startX;
		private double _startY;
		private double _startDx;
		private double _startDy;
		private double _endDx;
		private double _endDy;
		private bool _directed;
		private double _subpathDx;
		private double _subpathDy;
		private bool _subpathDirected;

		public void Move(double x, double y)
		{
			if (!_started)
			{
				(_started, _startX, _startY) = (true, x, y);
			}

			(_subpathDirected, _subpathDx, _subpathDy) = (false, 0, 0);
		}

		// A segment that leaves in the direction (sx, sy) and arrives in (ex, ey). One of no length has (0, 0).
		public void Segment(double sx, double sy, double ex, double ey)
		{
			if (!_started || (ex == 0 && ey == 0))
			{
				return;
			}

			if (!_directed)
			{
				(_directed, _startDx, _startDy) = (true, sx, sy);
			}

			if (!_subpathDirected)
			{
				(_subpathDirected, _subpathDx, _subpathDy) = (true, sx, sy);
			}

			(_endDx, _endDy) = (ex, ey);
		}

		// At the end of a closed subpath the direction is half way between the one it arrives in and the one the subpath
		// started in, as SVG says.
		public readonly MarkerEnds? Result(double x, double y, bool closed = false)
		{
			if (!_started)
			{
				return null;
			}

			var end = Degrees(_endDx, _endDy);
			if (closed && _subpathDirected)
			{
				var first = Degrees(_subpathDx, _subpathDy);
				if (Math.Abs(end - first) > 180)
				{
					end += end < first ? 360 : -360;
				}

				end = (end + first) / 2;
			}

			return new MarkerEnds(_startX, _startY, Degrees(_startDx, _startDy), x, y, end);
		}
	}

	/// <summary>Reads the commands and numbers of path data, as SVG repeats a command before a number.</summary>
	internal ref struct Reader(ReadOnlySpan<char> text)
	{
		private readonly ReadOnlySpan<char> _text = text;
		private int _at;

		/// <summary>Whether the reader has met a number it cannot read, which ends the data.</summary>
		public bool Failed { get; private set; }

		public bool More()
		{
			Skip();
			return _at < _text.Length && !Failed;
		}

		/// <summary>Moves to the next command letter, or keeps the command when a number follows, as SVG repeats it.</summary>
		public bool Next(ref char command)
		{
			if (!More())
			{
				return false;
			}

			if (char.IsAsciiLetter(_text[_at]) && _text[_at] is not ('e' or 'E' or 'N' or 'I'))
			{
				command = _text[_at++];
			}
			else if (command is '\0' or 'Z' or 'z')
			{
				// A number after Z, or before the first command, is an error.
				return false;
			}

			return true;
		}

		public double Number()
		{
			Skip();
			if (Failed)
			{
				return double.NaN;
			}

			var start = _at;
			if (_at < _text.Length && _text[_at] is '-' or '+')
			{
				_at++;
			}

			var dot = false;
			while (_at < _text.Length && (char.IsAsciiDigit(_text[_at]) || (_text[_at] == '.' && !dot)))
			{
				dot |= _text[_at] == '.';
				_at++;
			}

			if (_at < _text.Length && _text[_at] is 'e' or 'E')
			{
				_at++;
				if (_at < _text.Length && _text[_at] is '-' or '+')
				{
					_at++;
				}

				while (_at < _text.Length && char.IsAsciiDigit(_text[_at]))
				{
					_at++;
				}
			}

			if (!double.TryParse(_text[start.._at], NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || !double.IsFinite(number))
			{
				Failed = true;
				return double.NaN;
			}

			return number;
		}

		private void Skip()
		{
			while (_at < _text.Length && (char.IsWhiteSpace(_text[_at]) || _text[_at] == ','))
			{
				_at++;
			}
		}
	}
}
