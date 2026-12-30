using InauguralSwim;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Venn;

/// <summary>A circle of a venn layout. venn.js moves its circles in place, so this one is mutable.</summary>
internal sealed class VennCircleState(string setId, double x, double y, double radius)
{
	public string SetId = setId;
	public double X = x;
	public double Y = y;
	public double Radius = radius;

	/// <summary>The size of the set, which only <c>greedyLayout</c>'s circles carry.</summary>
	public double Size;

	public VennCircleState Copy() => new(SetId, X, Y, Radius) { Size = Size };
}

/// <summary>A point where two circles cross, and the indexes of the two circles.</summary>
internal sealed class IntersectionPoint(double x, double y)
{
	public readonly double X = x;
	public readonly double Y = y;
	public int Parent0;
	public int Parent1;
	public double Angle;

	public bool HasParent(int index) => Parent0 == index || Parent1 == index;
}

/// <summary>An arc of the outline of an intersection area, on <see cref="Circle"/> from <see cref="P1"/> to <see cref="P2"/>.</summary>
internal readonly struct VennArc(VennCircleState circle, double width, double p1X, double p1Y, double p2X, double p2Y, bool large, bool sweep)
{
	public VennCircleState Circle { get; } = circle;

	public double Width { get; } = width;

	public double P1X { get; } = p1X;

	public double P1Y { get; } = p1Y;

	public double P2X { get; } = p2X;

	public double P2Y { get; } = p2Y;

	public bool Large { get; } = large;

	public bool Sweep { get; } = sweep;
}

/// <summary>
/// circleintersection.js of @upsetjs/venn.js 2.0.0: the area where circles overlap, and its outline.
/// </summary>
internal static class CircleIntersection
{
	private const double Small = 1e-10;

	/// <summary>
	/// <c>intersectionArea</c>: the area inside every circle. With <paramref name="arcs"/>, also the arcs of its
	/// outline, as the stats argument's <c>arcs</c>.
	/// </summary>
	public static double IntersectionArea(IReadOnlyList<VennCircleState> circles, List<VennArc>? arcs = null)
	{
		var intersectionPoints = GetIntersectionPoints(circles);

		var innerPoints = new List<IntersectionPoint>();
		foreach (var point in intersectionPoints)
		{
			if (ContainedInCircles(point.X, point.Y, circles))
			{
				innerPoints.Add(point);
			}
		}

		var arcArea = 0.0;
		var polygonArea = 0.0;
		arcs?.Clear();

		if (innerPoints.Count > 1)
		{
			var (centerX, centerY) = GetCenter(innerPoints);
			foreach (var p in innerPoints)
			{
				p.Angle = JsMath.Atan2(p.X - centerX, p.Y - centerY);
			}

			JsSort.Sort(innerPoints, static (a, b) => b.Angle - a.Angle);

			var p2 = innerPoints[^1];
			foreach (var p1 in innerPoints)
			{
				polygonArea += (p2.X + p1.X) * (p1.Y - p2.Y);

				var midX = (p1.X + p2.X) / 2;
				var midY = (p1.Y + p2.Y) / 2;
				VennArc? arc = null;

				for (var j = 0; j < 2; ++j)
				{
					var parent = j == 0 ? p1.Parent0 : p1.Parent1;
					if (!p2.HasParent(parent))
					{
						continue;
					}

					var circle = circles[parent];
					var a1 = JsMath.Atan2(p1.X - circle.X, p1.Y - circle.Y);
					var a2 = JsMath.Atan2(p2.X - circle.X, p2.Y - circle.Y);

					var angleDiff = a2 - a1;
					if (angleDiff < 0)
					{
						angleDiff += 2 * Math.PI;
					}

					var a = a2 - (angleDiff / 2);
					var width = Distance(
						midX, midY, circle.X + (circle.Radius * JsMath.Sin(a)), circle.Y + (circle.Radius * JsMath.Cos(a)));

					if (width > circle.Radius * 2)
					{
						width = circle.Radius * 2;
					}

					if (arc is null || arc.Value.Width > width)
					{
						arc = new VennArc(circle, width, p1.X, p1.Y, p2.X, p2.Y, width > circle.Radius, true);
					}
				}

				if (arc is { } found)
				{
					arcs?.Add(found);
					arcArea += CircleArea(found.Circle.Radius, found.Width);
					p2 = p1;
				}
			}
		}
		else
		{
			var smallest = circles[0];
			for (var i = 1; i < circles.Count; ++i)
			{
				if (circles[i].Radius < smallest.Radius)
				{
					smallest = circles[i];
				}
			}

			var disjoint = false;
			for (var i = 0; i < circles.Count; ++i)
			{
				if (Distance(circles[i], smallest) > Math.Abs(smallest.Radius - circles[i].Radius))
				{
					disjoint = true;
					break;
				}
			}

			if (disjoint)
			{
				arcArea = polygonArea = 0;
			}
			else
			{
				arcArea = smallest.Radius * smallest.Radius * Math.PI;
				arcs?.Add(new VennArc(
					smallest,
					smallest.Radius * 2,
					smallest.X,
					smallest.Y + smallest.Radius,
					smallest.X - Small,
					smallest.Y + smallest.Radius,
					true,
					true));
			}
		}

		polygonArea /= 2;
		return arcArea + polygonArea;
	}

	/// <summary><c>containedInCircles</c>: whether the point is inside every circle.</summary>
	public static bool ContainedInCircles(double x, double y, IReadOnlyList<VennCircleState> circles)
	{
		foreach (var circle in circles)
		{
			if (!(Distance(x, y, circle.X, circle.Y) < circle.Radius + Small))
			{
				return false;
			}
		}

		return true;
	}

	private static List<IntersectionPoint> GetIntersectionPoints(IReadOnlyList<VennCircleState> circles)
	{
		var result = new List<IntersectionPoint>();
		for (var i = 0; i < circles.Count; ++i)
		{
			for (var j = i + 1; j < circles.Count; ++j)
			{
				var a = circles[i];
				var b = circles[j];
				if (CircleCircleIntersection(a.X, a.Y, a.Radius, b.X, b.Y, b.Radius) is { } points)
				{
					result.Add(new IntersectionPoint(points.X1, points.Y1) { Parent0 = i, Parent1 = j });
					result.Add(new IntersectionPoint(points.X2, points.Y2) { Parent0 = i, Parent1 = j });
				}
			}
		}

		return result;
	}

	/// <summary><c>circleArea</c>: the area of the segment of width <paramref name="width"/> of a circle.</summary>
	public static double CircleArea(double r, double width) =>
		(r * r * JsMath.Acos(1 - (width / r))) - ((r - width) * Math.Sqrt(width * ((2 * r) - width)));

	public static double Distance(double x1, double y1, double x2, double y2) =>
		Math.Sqrt(((x1 - x2) * (x1 - x2)) + ((y1 - y2) * (y1 - y2)));

	public static double Distance(VennCircleState a, VennCircleState b) => Distance(a.X, a.Y, b.X, b.Y);

	/// <summary><c>circleOverlap</c>: the overlap of two circles whose centres are <paramref name="d"/> apart.</summary>
	public static double CircleOverlap(double r1, double r2, double d)
	{
		if (d >= r1 + r2)
		{
			return 0;
		}

		if (d <= Math.Abs(r1 - r2))
		{
			return Math.PI * Math.Min(r1, r2) * Math.Min(r1, r2);
		}

		var w1 = r1 - (((d * d) - (r2 * r2) + (r1 * r1)) / (2 * d));
		var w2 = r2 - (((d * d) - (r1 * r1) + (r2 * r2)) / (2 * d));
		return CircleArea(r1, w1) + CircleArea(r2, w2);
	}

	/// <summary>
	/// <c>circleCircleIntersection</c>: the two points where the circles cross, or null when they are apart, one holds
	/// the other or they touch.
	/// </summary>
	public static (double X1, double Y1, double X2, double Y2)? CircleCircleIntersection(
		double x1, double y1, double r1, double x2, double y2, double r2)
	{
		var d = Distance(x1, y1, x2, y2);

		if (d >= r1 + r2 || d <= Math.Abs(r1 - r2))
		{
			return null;
		}

		var a = ((r1 * r1) - (r2 * r2) + (d * d)) / (2 * d);
		var h = Math.Sqrt((r1 * r1) - (a * a));
		var x0 = x1 + (a * (x2 - x1) / d);
		var y0 = y1 + (a * (y2 - y1) / d);
		var rx = -(y2 - y1) * (h / d);
		var ry = -(x2 - x1) * (h / d);

		return (x0 + rx, y0 - ry, x0 - rx, y0 + ry);
	}

	/// <summary><c>getCenter</c>: the mean of the points.</summary>
	public static (double X, double Y) GetCenter(IReadOnlyList<IntersectionPoint> points)
	{
		var x = 0.0;
		var y = 0.0;
		foreach (var point in points)
		{
			x += point.X;
			y += point.Y;
		}

		x /= points.Count;
		y /= points.Count;
		return (x, y);
	}
}
