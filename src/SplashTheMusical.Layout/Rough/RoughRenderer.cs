using InauguralSwim;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Rough.Fill;

namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// The strokes of roughjs 4.6.6's <c>renderer.ts</c>: <c>line</c>, <c>linearPath</c>, <c>polygon</c>,
/// <c>rectangle</c>, <c>ellipse</c>, <c>arc</c>, <c>curve</c> and <c>svgPath</c> with their private helpers, and its
/// fills: <c>solidFillPolygon</c>, <c>patternFillPolygons</c> and <c>patternFillArc</c>. Each draw of the random
/// generator and each sum keeps roughjs's order, so a seeded call gives roughjs's ops and leaves its seed.
/// </summary>
internal static class RoughRenderer
{
	private const double Tau = Math.PI * 2;

	public static RoughOpSet Line(double x1, double y1, double x2, double y2, RoughOptions o) =>
		Path(DoubleLine(x1, y1, x2, y2, o));

	public static RoughOpSet LinearPath(IReadOnlyList<RoughPoint> points, bool close, RoughOptions o)
	{
		var len = points.Count;
		if (len > 2)
		{
			var ops = new List<RoughOp>();
			for (var i = 0; i < len - 1; i++)
			{
				DoubleLine(points[i].X, points[i].Y, points[i + 1].X, points[i + 1].Y, o, false, ops);
			}

			if (close)
			{
				DoubleLine(points[len - 1].X, points[len - 1].Y, points[0].X, points[0].Y, o, false, ops);
			}

			return Path(ops);
		}

		return len == 2 ? Line(points[0].X, points[0].Y, points[1].X, points[1].Y, o) : Path([]);
	}

	public static RoughOpSet Polygon(IReadOnlyList<RoughPoint> points, RoughOptions o) => LinearPath(points, true, o);

	public static RoughOpSet Rectangle(double x, double y, double width, double height, RoughOptions o) =>
		Polygon([new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)], o);

	/// <summary><c>curve</c> of one list of points.</summary>
	public static RoughOpSet Curve(IReadOnlyList<RoughPoint> points, RoughOptions o) =>
		points.Count == 0 ? Path([]) : Curves([points], o);

	/// <summary><c>curve</c> of several lists of points, whose curves after the first continue without a move.</summary>
	public static RoughOpSet Curves(IReadOnlyList<IReadOnlyList<RoughPoint>> pointsList, RoughOptions o)
	{
		if (pointsList.Count == 0)
		{
			return Path([]);
		}

		var o1 = CurveWithOffset(pointsList[0], 1 * (1 + o.Roughness * 0.2), o);
		List<RoughOp> o2 = o.DisableMultiStroke ? [] : CurveWithOffset(pointsList[0], 1.5 * (1 + o.Roughness * 0.22), o.AlterSeed());
		for (var i = 1; i < pointsList.Count; i++)
		{
			var points = pointsList[i];
			if (points.Count == 0)
			{
				continue;
			}

			var underlay = CurveWithOffset(points, 1 * (1 + o.Roughness * 0.2), o);
			List<RoughOp> overlay = o.DisableMultiStroke ? [] : CurveWithOffset(points, 1.5 * (1 + o.Roughness * 0.22), o.AlterSeed());
			foreach (var item in underlay)
			{
				if (item.Kind != RoughOpKind.Move)
				{
					o1.Add(item);
				}
			}

			foreach (var item in overlay)
			{
				if (item.Kind != RoughOpKind.Move)
				{
					o2.Add(item);
				}
			}
		}

		o1.AddRange(o2);
		return Path(o1);
	}

	public static RoughOpSet Ellipse(double x, double y, double width, double height, RoughOptions o) =>
		EllipseWithParams(x, y, o, GenerateEllipseParams(width, height, o));

	public static RoughEllipseParams GenerateEllipseParams(double width, double height, RoughOptions o)
	{
		var psq = Math.Sqrt(Math.PI * 2 * Math.Sqrt((JsMath.Pow(width / 2, 2) + JsMath.Pow(height / 2, 2)) / 2));
		var stepCount = Math.Ceiling(Math.Max(o.CurveStepCount, o.CurveStepCount / Math.Sqrt(200) * psq));
		var increment = Math.PI * 2 / stepCount;
		var rx = Math.Abs(width / 2);
		var ry = Math.Abs(height / 2);
		var curveFitRandomness = 1 - o.CurveFitting;
		rx += OffsetOpt(rx * curveFitRandomness, o);
		ry += OffsetOpt(ry * curveFitRandomness, o);
		return new RoughEllipseParams(increment, rx, ry);
	}

	/// <summary><c>ellipseWithParams</c>'s op set.</summary>
	public static RoughOpSet EllipseWithParams(double x, double y, RoughOptions o, RoughEllipseParams ellipseParams) =>
		EllipseWithParams(x, y, o, ellipseParams, out _);

	/// <summary><c>ellipseWithParams</c>: the op set and the estimated points, which roughjs's pattern fills fill.</summary>
	public static RoughOpSet EllipseWithParams(double x, double y, RoughOptions o, RoughEllipseParams ellipseParams, out List<RoughPoint> estimatedPoints)
	{
		estimatedPoints = [];
		var ap1 = ComputeEllipsePoints(
			ellipseParams.Increment, x, y, ellipseParams.Rx, ellipseParams.Ry, 1, ellipseParams.Increment * Offset(0.1, Offset(0.4, 1, o), o), o, estimatedPoints);
		var o1 = CurveOps(ap1, o);
		if (!o.DisableMultiStroke && o.Roughness != 0)
		{
			var ap2 = ComputeEllipsePoints(ellipseParams.Increment, x, y, ellipseParams.Rx, ellipseParams.Ry, 1.5, 0, o, null);
			o1.AddRange(CurveOps(ap2, o));
		}

		return Path(o1);
	}

	/// <summary>
	/// <c>patternFillPolygons</c>: the fill of <see cref="RoughOptions.FillStyle"/>, which is not <c>solid</c>, through
	/// <see cref="RoughFiller"/>. roughjs's fillers rotate the given points in place, and this rotates copies.
	/// </summary>
	public static RoughOpSet PatternFillPolygons(IReadOnlyList<IReadOnlyList<RoughPoint>> polygonList, RoughOptions o)
	{
		var polygons = new RoughPoint[polygonList.Count][];
		for (var i = 0; i < polygons.Length; i++)
		{
			polygons[i] = [.. polygonList[i]];
		}

		return RoughFiller.FillPolygons(polygons, o);
	}

	/// <summary><c>patternFillArc</c>: the pattern fill of a closed arc's points and centre, whose angles are in radians.</summary>
	public static RoughOpSet PatternFillArc(double x, double y, double width, double height, double start, double stop, RoughOptions o)
	{
		var cx = x;
		var cy = y;
		var rx = Math.Abs(width / 2);
		var ry = Math.Abs(height / 2);
		rx += OffsetOpt(rx * 0.01, o);
		ry += OffsetOpt(ry * 0.01, o);
		var strt = start;
		var stp = stop;
		while (strt < 0)
		{
			strt += Math.PI * 2;
			stp += Math.PI * 2;
		}

		if (stp - strt > Math.PI * 2)
		{
			strt = 0;
			stp = Math.PI * 2;
		}

		var increment = (stp - strt) / o.CurveStepCount;
		var points = new List<RoughPoint>();
		for (var angle = strt; angle <= stp; angle += increment)
		{
			points.Add(new(cx + rx * FillMath.Cos(angle, o.NodeMath), cy + ry * FillMath.Sin(angle, o.NodeMath)));
		}

		points.Add(new(cx + rx * FillMath.Cos(stp, o.NodeMath), cy + ry * FillMath.Sin(stp, o.NodeMath)));
		points.Add(new(cx, cy));
		return PatternFillPolygons([points], o);
	}

	/// <summary><c>doubleLineFillOps</c>: a line of a pattern fill, drawn once when <see cref="RoughOptions.DisableMultiStrokeFill"/> is set.</summary>
	public static void DoubleLineFillOps(double x1, double y1, double x2, double y2, RoughOptions o, List<RoughOp> ops) =>
		DoubleLine(x1, y1, x2, y2, o, true, ops);

	/// <summary><c>solidFillPolygon</c>: each list of more than two points as a move and lines, each point moved by up to <see cref="RoughOptions.MaxRandomnessOffset"/>.</summary>
	public static RoughOpSet SolidFillPolygon(IReadOnlyList<IReadOnlyList<RoughPoint>> polygonList, RoughOptions o)
	{
		var ops = new List<RoughOp>();
		foreach (var points in polygonList)
		{
			var offset = o.MaxRandomnessOffset;
			if (points.Count > 2)
			{
				ops.Add(RoughOp.Move(points[0].X + OffsetOpt(offset, o), points[0].Y + OffsetOpt(offset, o)));
				for (var i = 1; i < points.Count; i++)
				{
					ops.Add(RoughOp.LineTo(points[i].X + OffsetOpt(offset, o), points[i].Y + OffsetOpt(offset, o)));
				}
			}
		}

		return new RoughOpSet(RoughOpSetType.FillPath, ops);
	}

	/// <summary>
	/// STM's own fill of a rectangle for the light drawing, and no port: one line along the middle of the rectangle's
	/// longer side, as wide as its shorter side, which covers the rectangle as a hachure fill whose lines are as wide as
	/// their gap does. It is stroked as the fill's lines are, so a rule that colours them colours it.
	/// </summary>
	public static RoughOpSet Band(double x, double y, double width, double height)
	{
		var wide = Math.Abs(width) >= Math.Abs(height);
		var strokeWidth = Math.Abs(wide ? height : width);
		var (fromX, fromY) = wide ? (x, y + (height / 2)) : (x + (width / 2), y);
		var (toX, toY) = wide ? (x + width, y + (height / 2)) : (x + (width / 2), y + height);

		// RoughOpSet.Width reads the width from the move.
		return new RoughOpSet(RoughOpSetType.FillBand, [new RoughOp(RoughOpKind.Move, strokeWidth, 0, 0, 0, fromX, fromY), RoughOp.LineTo(toX, toY)]);
	}

	/// <summary><c>arc</c>, whose angles are in radians. With <paramref name="closed"/> it draws the two radii, rough with <paramref name="roughClosure"/>.</summary>
	public static RoughOpSet Arc(double x, double y, double width, double height, double start, double stop, bool closed, bool roughClosure, RoughOptions o)
	{
		var cx = x;
		var cy = y;
		var rx = Math.Abs(width / 2);
		var ry = Math.Abs(height / 2);
		rx += OffsetOpt(rx * 0.01, o);
		ry += OffsetOpt(ry * 0.01, o);
		var strt = start;
		var stp = stop;
		while (strt < 0)
		{
			strt += Math.PI * 2;
			stp += Math.PI * 2;
		}

		if (stp - strt > Math.PI * 2)
		{
			strt = 0;
			stp = Math.PI * 2;
		}

		var ellipseInc = Math.PI * 2 / o.CurveStepCount;
		var arcInc = Math.Min(ellipseInc / 2, (stp - strt) / 2);
		var ops = ArcOps(arcInc, cx, cy, rx, ry, strt, stp, 1, o);
		if (!o.DisableMultiStroke)
		{
			ops.AddRange(ArcOps(arcInc, cx, cy, rx, ry, strt, stp, 1.5, o));
		}

		if (closed)
		{
			if (roughClosure)
			{
				DoubleLine(cx, cy, cx + rx * FillMath.Cos(strt, o.NodeMath), cy + ry * FillMath.Sin(strt, o.NodeMath), o, false, ops);
				DoubleLine(cx, cy, cx + rx * FillMath.Cos(stp, o.NodeMath), cy + ry * FillMath.Sin(stp, o.NodeMath), o, false, ops);
			}
			else
			{
				ops.Add(RoughOp.LineTo(cx, cy));
				ops.Add(RoughOp.LineTo(cx + rx * FillMath.Cos(strt, o.NodeMath), cy + ry * FillMath.Sin(strt, o.NodeMath)));
			}
		}

		return Path(ops);
	}

	/// <summary><c>svgPath</c> of a path's <c>d</c>.</summary>
	public static RoughOpSet SvgPath(string path, RoughOptions o) =>
		SvgPath(PathData.Normalize(PathData.Absolutize(PathData.Parse(path)), o.NodeMath), o);

	/// <summary><c>svgPath</c> of a path already normalized by <see cref="PathData.Normalize"/>: each line and closing line as a double line, and each cubic curve as two rough curves.</summary>
	public static RoughOpSet SvgPath(List<PathSegment> normalized, RoughOptions o)
	{
		var ops = new List<RoughOp>();
		var first = new RoughPoint(0, 0);
		var current = new RoughPoint(0, 0);
		foreach (var segment in normalized)
		{
			var key = segment.Key;
			var data = segment.Data;
			switch (key)
			{
				case 'M':
					current = new(data[0], data[1]);
					first = current;
					break;
				case 'L':
					DoubleLine(current.X, current.Y, data[0], data[1], o, false, ops);
					current = new(data[0], data[1]);
					break;
				case 'C':
					BezierTo(data[0], data[1], data[2], data[3], data[4], data[5], current, o, ops);
					current = new(data[4], data[5]);
					break;
				case 'Z':
					DoubleLine(current.X, current.Y, first.X, first.Y, o, false, ops);
					current = first;
					break;
			}
		}

		return Path(ops);
	}

	private static RoughOpSet Path(List<RoughOp> ops) => new(RoughOpSetType.Path, ops);

	private static double Offset(double min, double max, RoughOptions o, double roughnessGain = 1) =>
		o.Roughness * roughnessGain * (o.Random() * (max - min) + min);

	private static double OffsetOpt(double x, RoughOptions o, double roughnessGain = 1) => Offset(-x, x, o, roughnessGain);

	private static List<RoughOp> DoubleLine(double x1, double y1, double x2, double y2, RoughOptions o)
	{
		var ops = new List<RoughOp>(4);
		DoubleLine(x1, y1, x2, y2, o, false, ops);
		return ops;
	}

	/// <summary><c>_doubleLine</c>, its ops added to <paramref name="ops"/>.</summary>
	private static void DoubleLine(double x1, double y1, double x2, double y2, RoughOptions o, bool filling, List<RoughOp> ops)
	{
		LineOps(x1, y1, x2, y2, o, true, false, ops);
		if (filling ? o.DisableMultiStrokeFill : o.DisableMultiStroke)
		{
			return;
		}

		LineOps(x1, y1, x2, y2, o, true, true, ops);
	}

	/// <summary><c>_line</c>, its ops added to <paramref name="ops"/>.</summary>
	private static void LineOps(double x1, double y1, double x2, double y2, RoughOptions o, bool move, bool overlay, List<RoughOp> ops)
	{
		var lengthSq = JsMath.Pow(x1 - x2, 2) + JsMath.Pow(y1 - y2, 2);
		var length = Math.Sqrt(lengthSq);
		var roughnessGain = length < 200 ? 1
			: length > 500 ? 0.4
			: -0.0016668 * length + 1.233334;
		var offset = o.MaxRandomnessOffset;
		if (offset * offset * 100 > lengthSq)
		{
			offset = length / 10;
		}

		var halfOffset = offset / 2;
		var divergePoint = 0.2 + o.Random() * 0.2;
		var midDispX = o.Bowing * o.MaxRandomnessOffset * (y2 - y1) / 200;
		var midDispY = o.Bowing * o.MaxRandomnessOffset * (x1 - x2) / 200;
		midDispX = OffsetOpt(midDispX, o, roughnessGain);
		midDispY = OffsetOpt(midDispY, o, roughnessGain);
		var preserveVertices = o.PreserveVertices;
		var vertexOffset = overlay ? halfOffset : offset;
		if (move)
		{
			ops.Add(RoughOp.Move(
				x1 + (preserveVertices ? 0 : OffsetOpt(vertexOffset, o, roughnessGain)),
				y1 + (preserveVertices ? 0 : OffsetOpt(vertexOffset, o, roughnessGain))));
		}

		ops.Add(RoughOp.BCurveTo(
			midDispX + x1 + (x2 - x1) * divergePoint + OffsetOpt(vertexOffset, o, roughnessGain),
			midDispY + y1 + (y2 - y1) * divergePoint + OffsetOpt(vertexOffset, o, roughnessGain),
			midDispX + x1 + 2 * (x2 - x1) * divergePoint + OffsetOpt(vertexOffset, o, roughnessGain),
			midDispY + y1 + 2 * (y2 - y1) * divergePoint + OffsetOpt(vertexOffset, o, roughnessGain),
			x2 + (preserveVertices ? 0 : OffsetOpt(vertexOffset, o, roughnessGain)),
			y2 + (preserveVertices ? 0 : OffsetOpt(vertexOffset, o, roughnessGain))));
	}

	/// <summary><c>_bezierTo</c>: a curve from <paramref name="current"/>, the second one with its start moved too.</summary>
	private static void BezierTo(double x1, double y1, double x2, double y2, double x, double y, RoughPoint current, RoughOptions o, List<RoughOp> ops)
	{
		var maxOffset = o.MaxRandomnessOffset != 0 && !double.IsNaN(o.MaxRandomnessOffset) ? o.MaxRandomnessOffset : 1;
		ReadOnlySpan<double> ros = [maxOffset, maxOffset + 0.3];
		var iterations = o.DisableMultiStroke ? 1 : 2;
		var preserveVertices = o.PreserveVertices;
		for (var i = 0; i < iterations; i++)
		{
			ops.Add(i == 0
				? RoughOp.Move(current.X, current.Y)
				: RoughOp.Move(
					current.X + (preserveVertices ? 0 : OffsetOpt(ros[0], o)),
					current.Y + (preserveVertices ? 0 : OffsetOpt(ros[0], o))));
			var (fx, fy) = preserveVertices ? (x, y) : (x + OffsetOpt(ros[i], o), y + OffsetOpt(ros[i], o));
			ops.Add(RoughOp.BCurveTo(
				x1 + OffsetOpt(ros[i], o),
				y1 + OffsetOpt(ros[i], o),
				x2 + OffsetOpt(ros[i], o),
				y2 + OffsetOpt(ros[i], o),
				fx,
				fy));
		}
	}

	private static List<RoughOp> CurveWithOffset(IReadOnlyList<RoughPoint> points, double offset, RoughOptions o)
	{
		if (points.Count == 0)
		{
			return [];
		}

		var ps = new List<RoughPoint>(points.Count + 2)
		{
			new(points[0].X + OffsetOpt(offset, o), points[0].Y + OffsetOpt(offset, o)),
			new(points[0].X + OffsetOpt(offset, o), points[0].Y + OffsetOpt(offset, o)),
		};
		for (var i = 1; i < points.Count; i++)
		{
			ps.Add(new(points[i].X + OffsetOpt(offset, o), points[i].Y + OffsetOpt(offset, o)));
			if (i == points.Count - 1)
			{
				ps.Add(new(points[i].X + OffsetOpt(offset, o), points[i].Y + OffsetOpt(offset, o)));
			}
		}

		return CurveOps(ps, o);
	}

	/// <summary><c>_curve</c> with no close point, the only way the strokes call it.</summary>
	private static List<RoughOp> CurveOps(List<RoughPoint> points, RoughOptions o)
	{
		var len = points.Count;
		var ops = new List<RoughOp>(Math.Max(len - 1, 2));
		if (len > 3)
		{
			var s = 1 - o.CurveTightness;
			ops.Add(RoughOp.Move(points[1].X, points[1].Y));
			for (var i = 1; i + 2 < len; i++)
			{
				var cached = points[i];
				ops.Add(RoughOp.BCurveTo(
					cached.X + (s * points[i + 1].X - s * points[i - 1].X) / 6,
					cached.Y + (s * points[i + 1].Y - s * points[i - 1].Y) / 6,
					points[i + 1].X + (s * points[i].X - s * points[i + 2].X) / 6,
					points[i + 1].Y + (s * points[i].Y - s * points[i + 2].Y) / 6,
					points[i + 1].X,
					points[i + 1].Y));
			}
		}
		else if (len == 3)
		{
			ops.Add(RoughOp.Move(points[1].X, points[1].Y));
			ops.Add(RoughOp.BCurveTo(points[1].X, points[1].Y, points[2].X, points[2].Y, points[2].X, points[2].Y));
		}
		else if (len == 2)
		{
			LineOps(points[0].X, points[0].Y, points[1].X, points[1].Y, o, true, true, ops);
		}

		return ops;
	}

	/// <summary><c>_computeEllipsePoints</c>'s points, with its core points added to <paramref name="corePoints"/> when it is given.</summary>
	private static List<RoughPoint> ComputeEllipsePoints(
		double increment, double cx, double cy, double rx, double ry, double offset, double overlap, RoughOptions o, List<RoughPoint>? corePoints)
	{
		var allPoints = new List<RoughPoint>();
		if (o.Roughness == 0)
		{
			increment /= 4;
			allPoints.Add(new(cx + rx * FillMath.Cos(-increment, o.NodeMath), cy + ry * FillMath.Sin(-increment, o.NodeMath)));
			for (var angle = 0.0; angle <= Tau; angle += increment)
			{
				var p = new RoughPoint(cx + rx * FillMath.Cos(angle, o.NodeMath), cy + ry * FillMath.Sin(angle, o.NodeMath));
				corePoints?.Add(p);
				allPoints.Add(p);
			}

			allPoints.Add(new(cx + rx * FillMath.Cos(0, o.NodeMath), cy + ry * FillMath.Sin(0, o.NodeMath)));
			allPoints.Add(new(cx + rx * FillMath.Cos(increment, o.NodeMath), cy + ry * FillMath.Sin(increment, o.NodeMath)));
		}
		else
		{
			var radOffset = OffsetOpt(0.5, o) - Math.PI / 2;
			allPoints.Add(new(
				OffsetOpt(offset, o) + cx + 0.9 * rx * FillMath.Cos(radOffset - increment, o.NodeMath),
				OffsetOpt(offset, o) + cy + 0.9 * ry * FillMath.Sin(radOffset - increment, o.NodeMath)));
			var endAngle = Tau + radOffset - 0.01;
			for (var angle = radOffset; angle < endAngle; angle += increment)
			{
				var p = new RoughPoint(
					OffsetOpt(offset, o) + cx + rx * FillMath.Cos(angle, o.NodeMath),
					OffsetOpt(offset, o) + cy + ry * FillMath.Sin(angle, o.NodeMath));
				corePoints?.Add(p);
				allPoints.Add(p);
			}

			allPoints.Add(new(
				OffsetOpt(offset, o) + cx + rx * FillMath.Cos(radOffset + Tau + overlap * 0.5, o.NodeMath),
				OffsetOpt(offset, o) + cy + ry * FillMath.Sin(radOffset + Tau + overlap * 0.5, o.NodeMath)));
			allPoints.Add(new(
				OffsetOpt(offset, o) + cx + 0.98 * rx * FillMath.Cos(radOffset + overlap, o.NodeMath),
				OffsetOpt(offset, o) + cy + 0.98 * ry * FillMath.Sin(radOffset + overlap, o.NodeMath)));
			allPoints.Add(new(
				OffsetOpt(offset, o) + cx + 0.9 * rx * FillMath.Cos(radOffset + overlap * 0.5, o.NodeMath),
				OffsetOpt(offset, o) + cy + 0.9 * ry * FillMath.Sin(radOffset + overlap * 0.5, o.NodeMath)));
		}

		return allPoints;
	}

	private static List<RoughOp> ArcOps(double increment, double cx, double cy, double rx, double ry, double strt, double stp, double offset, RoughOptions o)
	{
		var radOffset = strt + OffsetOpt(0.1, o);
		var points = new List<RoughPoint>
		{
			new(OffsetOpt(offset, o) + cx + 0.9 * rx * FillMath.Cos(radOffset - increment, o.NodeMath), OffsetOpt(offset, o) + cy + 0.9 * ry * FillMath.Sin(radOffset - increment, o.NodeMath)),
		};
		for (var angle = radOffset; angle <= stp; angle += increment)
		{
			points.Add(new(OffsetOpt(offset, o) + cx + rx * FillMath.Cos(angle, o.NodeMath), OffsetOpt(offset, o) + cy + ry * FillMath.Sin(angle, o.NodeMath)));
		}

		points.Add(new(cx + rx * FillMath.Cos(stp, o.NodeMath), cy + ry * FillMath.Sin(stp, o.NodeMath)));
		points.Add(new(cx + rx * FillMath.Cos(stp, o.NodeMath), cy + ry * FillMath.Sin(stp, o.NodeMath)));
		return CurveOps(points, o);
	}
}
