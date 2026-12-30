using System.Globalization;
using InauguralSwim;

namespace SplashTheMusical.Layout.Paths;

/// <summary>
/// A path's length and its points by length, as a browser's <c>getTotalLength</c> and <c>getPointAtLength</c> give
/// them, for the path data STM's curves, rounded paths and line jumps write: <c>M</c>, <c>L</c>, <c>H</c>, <c>V</c>,
/// <c>C</c>, <c>Q</c>, <c>A</c> and <c>Z</c>, absolute or relative. A curve or an arc is measured as a run of
/// <see cref="Pieces"/> chords, which is within a thousandth of a unit of its arc length on an edge's curves.
/// </summary>
internal sealed class PathSampler
{
	/// <summary>The chords a curve or an arc is measured as.</summary>
	public const int Pieces = ArcSteps * ArcSteps;

	private const int ArcSteps = 16;

	private readonly List<PathPoint> _points = [];

	// The length from the path's start to each point, and whether the segment ending at the point is drawn.
	private readonly List<double> _lengths = [];
	private readonly List<bool> _drawn = [];

	// The index in the path's data that Parse reads next.
	private int _at;

	private PathSampler()
	{
	}

	/// <summary>The length of the path's drawn segments. A move adds none.</summary>
	public double TotalLength => _lengths.Count == 0 ? 0 : _lengths[^1];

	/// <summary>The path's data read, or <c>null</c> for data it does not read.</summary>
	public static PathSampler? Read(string data)
	{
		ArgumentNullException.ThrowIfNull(data);
		var sampler = new PathSampler();
		return sampler.Parse(data) ? sampler : null;
	}

	/// <summary>
	/// The point <paramref name="distance"/> along the path, clamped to its length: the start for a distance of 0 or
	/// less and the end for the length or more. <c>null</c> for a path without points.
	/// </summary>
	public PathPoint? PointAtLength(double distance)
	{
		if (_points.Count == 0)
		{
			return null;
		}

		if (!(distance > 0))
		{
			return _points[0];
		}

		for (var i = 1; i < _points.Count; i++)
		{
			if (!_drawn[i] || _lengths[i] < distance)
			{
				continue;
			}

			var span = _lengths[i] - _lengths[i - 1];
			var t = span > 0 ? (distance - _lengths[i - 1]) / span : 1;
			var (a, b) = (_points[i - 1], _points[i]);
			return new PathPoint(a.X + ((b.X - a.X) * t), a.Y + ((b.Y - a.Y) * t));
		}

		return _points[^1];
	}

	/// <summary>The box of the path's points, its curves and arcs measured as chords, or <c>null</c> for a path without points.</summary>
	public PathBox? Bounds()
	{
		if (_points.Count == 0)
		{
			return null;
		}

		var (minX, minY, maxX, maxY) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
		foreach (var point in _points)
		{
			minX = Math.Min(minX, point.X);
			minY = Math.Min(minY, point.Y);
			maxX = Math.Max(maxX, point.X);
			maxY = Math.Max(maxY, point.Y);
		}

		return new PathBox(minX, minY, maxX, maxY);
	}

	private void Add(PathPoint point, bool drawn)
	{
		var length = _lengths.Count == 0 ? 0 : _lengths[^1];
		if (drawn && _points.Count > 0)
		{
			length += Math.Sqrt(((point.X - _points[^1].X) * (point.X - _points[^1].X)) + ((point.Y - _points[^1].Y) * (point.Y - _points[^1].Y)));
		}

		_points.Add(point);
		_lengths.Add(length);
		_drawn.Add(drawn && _points.Count > 1);
	}

	private bool Parse(string data)
	{
		_at = 0;
		var command = '\0';
		var current = new PathPoint(0, 0);
		var start = current;
		var span = data.AsSpan();
		while (true)
		{
			SkipSeparators(span);
			if (_at >= span.Length)
			{
				return true;
			}

			if (char.IsAsciiLetter(span[_at]))
			{
				command = span[_at++];
			}
			else if (command is '\0' or 'Z' or 'z')
			{
				return false;
			}

			// Path data starts with a move.
			if (_points.Count == 0 && command is not ('M' or 'm'))
			{
				return false;
			}

			var relative = char.IsAsciiLetterLower(command);
			var origin = relative ? current : new PathPoint(0, 0);
			switch (char.ToUpperInvariant(command))
			{
				case 'M':
					{
						if (!Pair(span, origin, out var to))
						{
							return false;
						}

						Add(to, drawn: false);
						current = start = to;

						// Pairs after a move are lines.
						command = relative ? 'l' : 'L';
						break;
					}

				case 'L':
					{
						if (!Pair(span, origin, out var to))
						{
							return false;
						}

						Add(to, drawn: true);
						current = to;
						break;
					}

				case 'H':
					{
						if (!Number(span, out var x))
						{
							return false;
						}

						current = new PathPoint(x + origin.X, current.Y);
						Add(current, drawn: true);
						break;
					}

				case 'V':
					{
						if (!Number(span, out var y))
						{
							return false;
						}

						current = new PathPoint(current.X, y + origin.Y);
						Add(current, drawn: true);
						break;
					}

				case 'C':
					{
						if (!Pair(span, origin, out var c1) || !Pair(span, origin, out var c2) || !Pair(span, origin, out var to))
						{
							return false;
						}

						var from = current;
						for (var i = 1; i <= Pieces; i++)
						{
							var t = (double)i / Pieces;
							var u = 1 - t;
							Add(
								new PathPoint(
									(u * u * u * from.X) + (3 * u * u * t * c1.X) + (3 * u * t * t * c2.X) + (t * t * t * to.X),
									(u * u * u * from.Y) + (3 * u * u * t * c1.Y) + (3 * u * t * t * c2.Y) + (t * t * t * to.Y)),
								drawn: true);
						}

						current = to;
						break;
					}

				case 'Q':
					{
						if (!Pair(span, origin, out var c) || !Pair(span, origin, out var to))
						{
							return false;
						}

						var from = current;
						for (var i = 1; i <= Pieces; i++)
						{
							var t = (double)i / Pieces;
							var u = 1 - t;
							Add(new PathPoint((u * u * from.X) + (2 * u * t * c.X) + (t * t * to.X), (u * u * from.Y) + (2 * u * t * c.Y) + (t * t * to.Y)), drawn: true);
						}

						current = to;
						break;
					}

				case 'A':
					{
						if (!Number(span, out var rx) || !Number(span, out var ry) || !Number(span, out var rotation)
							|| !Flag(span, out var large) || !Flag(span, out var sweep) || !Pair(span, origin, out var to))
						{
							return false;
						}

						Arc(current, to, Math.Abs(rx), Math.Abs(ry), rotation, large, sweep);
						current = to;
						break;
					}

				case 'Z':
					Add(start, drawn: true);
					current = start;
					break;
				default:
					return false;
			}
		}
	}

	// An elliptical arc from its endpoint parameters, after section B.2.4 of SVG 1.1's implementation notes.
	private void Arc(PathPoint from, PathPoint to, double rx, double ry, double rotation, bool large, bool sweep)
	{
		if (rx == 0 || ry == 0 || (from.X == to.X && from.Y == to.Y))
		{
			Add(to, drawn: true);
			return;
		}

		var phi = rotation * Math.PI / 180;
		var (cos, sin) = (JsMath.Cos(phi), JsMath.Sin(phi));
		var dx = (from.X - to.X) / 2;
		var dy = (from.Y - to.Y) / 2;
		var x1 = (cos * dx) + (sin * dy);
		var y1 = (-sin * dx) + (cos * dy);
		var lambda = (x1 * x1 / (rx * rx)) + (y1 * y1 / (ry * ry));
		if (lambda > 1)
		{
			rx *= Math.Sqrt(lambda);
			ry *= Math.Sqrt(lambda);
		}

		var numerator = (rx * rx * ry * ry) - (rx * rx * y1 * y1) - (ry * ry * x1 * x1);
		var denominator = (rx * rx * y1 * y1) + (ry * ry * x1 * x1);
		var factor = Math.Sqrt(Math.Max(0, numerator / denominator)) * (large == sweep ? -1 : 1);
		var cx1 = factor * rx * y1 / ry;
		var cy1 = -factor * ry * x1 / rx;
		var cx = (cos * cx1) - (sin * cy1) + ((from.X + to.X) / 2);
		var cy = (sin * cx1) + (cos * cy1) + ((from.Y + to.Y) / 2);
		var theta = JsMath.Atan2((y1 - cy1) / ry, (x1 - cx1) / rx);
		var end = JsMath.Atan2((-y1 - cy1) / ry, (-x1 - cx1) / rx);
		var delta = end - theta;
		if (sweep && delta < 0)
		{
			delta += 2 * Math.PI;
		}
		else if (!sweep && delta > 0)
		{
			delta -= 2 * Math.PI;
		}

		// The angle of piece i = ArcSteps a + b is an anchor, theta + delta a / ArcSteps, plus an offset, delta b / Pieces.
		// Its cosine and sine come from theirs by angle addition, so an arc takes 2 ArcSteps cosines and sines and not
		// Pieces of them.
		Span<double> offsetCos = stackalloc double[ArcSteps];
		Span<double> offsetSin = stackalloc double[ArcSteps];
		for (var b = 0; b < ArcSteps; b++)
		{
			var offset = delta * b / Pieces;
			offsetCos[b] = JsMath.Cos(offset);
			offsetSin[b] = JsMath.Sin(offset);
		}

		for (var a = 0; a < ArcSteps; a++)
		{
			var anchor = theta + (delta * a / ArcSteps);
			var (anchorCos, anchorSin) = (JsMath.Cos(anchor), JsMath.Sin(anchor));
			for (var b = a == 0 ? 1 : 0; b < ArcSteps; b++)
			{
				var ex = rx * ((anchorCos * offsetCos[b]) - (anchorSin * offsetSin[b]));
				var ey = ry * ((anchorSin * offsetCos[b]) + (anchorCos * offsetSin[b]));
				Add(new PathPoint((cos * ex) - (sin * ey) + cx, (sin * ex) + (cos * ey) + cy), drawn: true);
			}
		}

		Add(to, drawn: true);
	}

	private void SkipSeparators(ReadOnlySpan<char> span)
	{
		while (_at < span.Length && (span[_at] is ',' || char.IsWhiteSpace(span[_at])))
		{
			_at++;
		}
	}

	private bool Pair(ReadOnlySpan<char> span, PathPoint origin, out PathPoint point)
	{
		point = new PathPoint(0, 0);
		if (!Number(span, out var x) || !Number(span, out var y))
		{
			return false;
		}

		point = new PathPoint(x + origin.X, y + origin.Y);
		return true;
	}

	private bool Flag(ReadOnlySpan<char> span, out bool flag)
	{
		SkipSeparators(span);
		flag = false;
		if (_at >= span.Length || span[_at] is not ('0' or '1'))
		{
			return false;
		}

		flag = span[_at++] == '1';
		return true;
	}

	private bool Number(ReadOnlySpan<char> span, out double value)
	{
		SkipSeparators(span);
		var begin = _at;
		if (_at < span.Length && span[_at] is '+' or '-')
		{
			_at++;
		}

		var dot = false;
		while (_at < span.Length && (char.IsAsciiDigit(span[_at]) || (span[_at] == '.' && !dot)))
		{
			dot |= span[_at] == '.';
			_at++;
		}

		if (_at < span.Length && span[_at] is 'e' or 'E' && _at + 1 < span.Length
			&& (char.IsAsciiDigit(span[_at + 1]) || (span[_at + 1] is '+' or '-' && _at + 2 < span.Length && char.IsAsciiDigit(span[_at + 2]))))
		{
			_at += 2;
			while (_at < span.Length && char.IsAsciiDigit(span[_at]))
			{
				_at++;
			}
		}

		return double.TryParse(span[begin.._at], NumberStyles.Float, CultureInfo.InvariantCulture, out value);
	}
}

/// <summary>The box of a path's points, which <see cref="PathSampler.Bounds"/> gives.</summary>
internal readonly struct PathBox(double minX, double minY, double maxX, double maxY)
{
	public double MinX { get; } = minX;

	public double MinY { get; } = minY;

	public double MaxX { get; } = maxX;

	public double MaxY { get; } = maxY;
}
