using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// points-on-curve 0.2.0, which roughjs 4.6.6 flattens a path with: <c>pointsOnBezierCurves</c>, which splits each cubic
/// curve in halves until it is flat within the tolerance, and <c>simplify</c>, the Ramer–Douglas–Peucker algorithm.
/// </summary>
internal static class PointsOnCurve
{
	/// <summary>
	/// The depth past which a curve is refused. A curve of finite coordinates is flat long before it, and JavaScript
	/// overflows its stack on a curve that never is.
	/// </summary>
	private const int MaxDepth = 1100;

	/// <summary>
	/// <c>pointsOnBezierCurves</c> of the cubic curves that share their ends in <paramref name="points"/>, without the
	/// distance points-on-path never passes.
	/// </summary>
	public static List<RoughPoint> PointsOnBezierCurves(IReadOnlyList<RoughPoint> points, double tolerance)
	{
		var newPoints = new List<RoughPoint>();
		var numSegments = (points.Count - 1) / 3;
		for (var i = 0; i < numSegments; i++)
		{
			var offset = i * 3;
			PointsOnBezierCurveWithSplitting(points[offset], points[offset + 1], points[offset + 2], points[offset + 3], tolerance, newPoints, 0);
		}

		return newPoints;
	}

	/// <summary>
	/// <c>simplify</c>. It throws <see cref="ArgumentOutOfRangeException"/> on a negative distance, on which
	/// points-on-curve recurses until JavaScript's stack overflows.
	/// </summary>
	public static List<RoughPoint> Simplify(IReadOnlyList<RoughPoint> points, double distance)
	{
		if (distance < 0)
		{
			throw new ArgumentOutOfRangeException(nameof(distance), distance, "points-on-curve never ends on a negative distance.");
		}

		return SimplifyPoints(points, 0, points.Count, distance, []);
	}

	private static double Distance(RoughPoint p1, RoughPoint p2) => Math.Sqrt(DistanceSq(p1, p2));

	private static double DistanceSq(RoughPoint p1, RoughPoint p2) => JsMath.Pow(p1.X - p2.X, 2) + JsMath.Pow(p1.Y - p2.Y, 2);

	private static double DistanceToSegmentSq(RoughPoint p, RoughPoint v, RoughPoint w)
	{
		var l2 = DistanceSq(v, w);
		if (l2 == 0)
		{
			return DistanceSq(p, v);
		}

		var t = ((p.X - v.X) * (w.X - v.X) + (p.Y - v.Y) * (w.Y - v.Y)) / l2;
		t = JsMax(0, JsMin(1, t));
		return DistanceSq(p, Lerp(v, w, t));
	}

	private static RoughPoint Lerp(RoughPoint a, RoughPoint b, double t) => new(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t);

	/// <summary><c>Math.min</c> of two numbers, NaN when either is.</summary>
	private static double JsMin(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Min(a, b);

	private static double JsMax(double a, double b) => double.IsNaN(a) || double.IsNaN(b) ? double.NaN : Math.Max(a, b);

	private static double Flatness(RoughPoint p1, RoughPoint p2, RoughPoint p3, RoughPoint p4)
	{
		var ux = 3 * p2.X - 2 * p1.X - p4.X;
		ux *= ux;
		var uy = 3 * p2.Y - 2 * p1.Y - p4.Y;
		uy *= uy;
		var vx = 3 * p3.X - 2 * p4.X - p1.X;
		vx *= vx;
		var vy = 3 * p3.Y - 2 * p4.Y - p1.Y;
		vy *= vy;
		if (ux < vx)
		{
			ux = vx;
		}

		if (uy < vy)
		{
			uy = vy;
		}

		return ux + uy;
	}

	private static void PointsOnBezierCurveWithSplitting(
		RoughPoint p1, RoughPoint p2, RoughPoint p3, RoughPoint p4, double tolerance, List<RoughPoint> outPoints, int depth)
	{
		var flatness = Flatness(p1, p2, p3, p4);
		if (flatness < tolerance)
		{
			if (outPoints.Count == 0 || Distance(outPoints[^1], p1) > 1)
			{
				outPoints.Add(p1);
			}

			outPoints.Add(p4);
			return;
		}

		if (double.IsNaN(flatness) || double.IsNaN(tolerance) || depth >= MaxDepth)
		{
			throw new ArgumentException("points-on-curve never ends on a curve that does not get flat.", nameof(tolerance));
		}

		const double t = .5;
		var q1 = Lerp(p1, p2, t);
		var q2 = Lerp(p2, p3, t);
		var q3 = Lerp(p3, p4, t);
		var r1 = Lerp(q1, q2, t);
		var r2 = Lerp(q2, q3, t);
		var red = Lerp(r1, r2, t);
		PointsOnBezierCurveWithSplitting(p1, q1, r1, red, tolerance, outPoints, depth + 1);
		PointsOnBezierCurveWithSplitting(red, r2, q3, p4, tolerance, outPoints, depth + 1);
	}

	/// <summary>
	/// <c>simplifyPoints</c>, which starts its farthest index at 1 and not at <paramref name="start"/> + 1, as
	/// points-on-curve does.
	/// </summary>
	private static List<RoughPoint> SimplifyPoints(IReadOnlyList<RoughPoint> points, int start, int end, double epsilon, List<RoughPoint> outPoints)
	{
		var s = points[start];
		var e = points[end - 1];
		var maxDistSq = 0.0;
		var maxNdx = 1;
		for (var i = start + 1; i < end - 1; ++i)
		{
			var distSq = DistanceToSegmentSq(points[i], s, e);
			if (distSq > maxDistSq)
			{
				maxDistSq = distSq;
				maxNdx = i;
			}
		}

		if (Math.Sqrt(maxDistSq) > epsilon)
		{
			SimplifyPoints(points, start, maxNdx + 1, epsilon, outPoints);
			SimplifyPoints(points, maxNdx, end, epsilon, outPoints);
		}
		else
		{
			if (outPoints.Count == 0)
			{
				outPoints.Add(s);
			}

			outPoints.Add(e);
		}

		return outPoints;
	}
}
