using InauguralSwim;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough.Fill;

/// <summary>A line of a fill, from <see cref="Start"/> to <see cref="End"/>.</summary>
internal readonly struct RoughLine(RoughPoint start, RoughPoint end)
{
	public RoughPoint Start { get; } = start;

	public RoughPoint End { get; } = end;

	/// <summary><c>lineLength</c> in roughjs's <c>geometry.ts</c>.</summary>
	public double Length => Math.Sqrt(JsMath.Pow(Start.X - End.X, 2) + JsMath.Pow(Start.Y - End.Y, 2));
}

/// <summary>
/// hachure-fill 0.5.2's <c>hachureLines</c>: the lines of a scan-line fill of polygons at an angle. Like hachure-fill,
/// it rotates each polygon's points in place by the angle and back, so the points it leaves differ from the given ones
/// in the last bits, and a second fill of the same arrays starts from those.
/// </summary>
internal static class HachureFill
{
	/// <param name="nodeMath">Whether the rotations take Node's sines and cosines, as <see cref="RoughOptions.NodeMath"/> says, or Chromium's.</param>
	/// <param name="check">Ticked once per scan line, or <c>null</c> for no check.</param>
	public static List<RoughLine> Lines(RoughPoint[][] polygons, double hachureGap, double hachureAngle, double hachureStepOffset = 1, bool nodeMath = false, LayoutCheck? check = null)
	{
		var angle = hachureAngle;
		var gap = Math.Max(hachureGap, 0.1);
		var rotated = angle != 0 && !double.IsNaN(angle);
		if (rotated)
		{
			foreach (var polygon in polygons)
			{
				RotatePoints(polygon, angle, nodeMath);
			}
		}

		var lines = StraightHachureLines(polygons, gap, hachureStepOffset, check ?? LayoutCheck.None);
		if (rotated)
		{
			foreach (var polygon in polygons)
			{
				RotatePoints(polygon, -angle, nodeMath);
			}

			RotateLines(lines, -angle, nodeMath);
		}

		return lines;
	}

	/// <summary><c>rotatePoints</c> about the origin, the only centre <c>hachureLines</c> rotates about.</summary>
	private static void RotatePoints(RoughPoint[] points, double degrees, bool nodeMath)
	{
		var angle = Math.PI / 180 * degrees;
		var cos = FillMath.Cos(angle, nodeMath);
		var sin = FillMath.Sin(angle, nodeMath);
		for (var i = 0; i < points.Length; i++)
		{
			points[i] = Rotate(points[i], cos, sin);
		}
	}

	private static void RotateLines(List<RoughLine> lines, double degrees, bool nodeMath)
	{
		var angle = Math.PI / 180 * degrees;
		var cos = FillMath.Cos(angle, nodeMath);
		var sin = FillMath.Sin(angle, nodeMath);
		for (var i = 0; i < lines.Count; i++)
		{
			lines[i] = new RoughLine(Rotate(lines[i].Start, cos, sin), Rotate(lines[i].End, cos, sin));
		}
	}

	private static RoughPoint Rotate(RoughPoint p, double cos, double sin) =>
		new(p.X * cos - p.Y * sin, p.X * sin + p.Y * cos);

	private static List<RoughLine> StraightHachureLines(RoughPoint[][] polygons, double gap, double hachureStepOffset, LayoutCheck check)
	{
		var edges = new List<Edge>();
		foreach (var polygon in polygons)
		{
			if (polygon.Length == 0)
			{
				throw new ArgumentException("hachure-fill reads the first point of each polygon, and one is empty.", nameof(polygons));
			}

			var vertexCount = polygon.Length;
			if (!(polygon[0].X == polygon[^1].X && polygon[0].Y == polygon[^1].Y))
			{
				vertexCount++;
			}

			if (vertexCount <= 2)
			{
				continue;
			}

			for (var i = 0; i < vertexCount - 1; i++)
			{
				var p1 = polygon[i];
				var p2 = i + 1 < polygon.Length ? polygon[i + 1] : polygon[0];
				if (p1.Y != p2.Y)
				{
					var ymin = Math.Min(p1.Y, p2.Y);
					edges.Add(new Edge
					{
						YMin = ymin,
						YMax = Math.Max(p1.Y, p2.Y),
						X = ymin == p1.Y ? p1.X : p2.X,
						ISlope = (p2.X - p1.X) / (p2.Y - p1.Y),
					});
				}
			}
		}

		var lines = new List<RoughLine>();
		JsSort.Sort(edges, static (e1, e2) =>
		{
			if (e1.YMin < e2.YMin)
			{
				return -1;
			}

			if (e1.YMin > e2.YMin)
			{
				return 1;
			}

			if (e1.X < e2.X)
			{
				return -1;
			}

			if (e1.X > e2.X)
			{
				return 1;
			}

			return e1.YMax == e2.YMax ? 0 : (e1.YMax - e2.YMax) / Math.Abs(e1.YMax - e2.YMax);
		});
		if (edges.Count == 0)
		{
			return lines;
		}

		var activeEdges = new List<Edge>();
		var next = 0;
		var y = edges[0].YMin;
		var iteration = 0;
		while (activeEdges.Count > 0 || next < edges.Count)
		{
			check.Tick();
			if (next < edges.Count)
			{
				var ix = next - 1;
				for (var i = next; i < edges.Count; i++)
				{
					if (edges[i].YMin > y)
					{
						break;
					}

					ix = i;
				}

				for (var i = next; i <= ix; i++)
				{
					activeEdges.Add(edges[i]);
				}

				next = ix + 1;
			}

			var kept = 0;
			for (var i = 0; i < activeEdges.Count; i++)
			{
				if (activeEdges[i].YMax > y)
				{
					activeEdges[kept++] = activeEdges[i];
				}
			}

			activeEdges.RemoveRange(kept, activeEdges.Count - kept);
			JsSort.Sort(activeEdges, static (ae1, ae2) => ae1.X == ae2.X ? 0 : (ae1.X - ae2.X) / Math.Abs(ae1.X - ae2.X));
			if (hachureStepOffset != 1 || iteration % gap == 0)
			{
				for (var i = 0; i + 1 < activeEdges.Count; i += 2)
				{
					lines.Add(new RoughLine(new RoughPoint(JsMath.Round(activeEdges[i].X), y), new RoughPoint(JsMath.Round(activeEdges[i + 1].X), y)));
				}
			}

			y += hachureStepOffset;
			foreach (var edge in activeEdges)
			{
				edge.X += hachureStepOffset * edge.ISlope;
			}

			iteration++;
		}

		return lines;
	}

	private sealed class Edge
	{
		public double YMin { get; init; }

		public double YMax { get; init; }

		public double X { get; set; }

		public double ISlope { get; init; }
	}
}
