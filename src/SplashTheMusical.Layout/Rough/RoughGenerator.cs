namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// roughjs 4.6.6's <c>RoughGenerator</c> for lines, rectangles, ellipses, circles, linear paths, polygons, arcs and
/// curves, with their fills. A drawable's outline is computed first and drawn last, after its fill, as roughjs orders
/// them. The caller gives each call its own <see cref="RoughOptions"/>, which stand for the generator's merge of its
/// defaults and the call's options.
/// </summary>
internal static class RoughGenerator
{
	private const string None = "none";

	public static RoughDrawable Line(double x1, double y1, double x2, double y2, RoughOptions o) =>
		new("line", [RoughRenderer.Line(x1, y1, x2, y2, o)], o);

	public static RoughDrawable Rectangle(double x, double y, double width, double height, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		var outline = RoughRenderer.Rectangle(x, y, width, height, o);
		if (Filled(o))
		{
			RoughPoint[] points = [new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)];
			paths.Add(Solid(o) ? RoughRenderer.SolidFillPolygon([points], o) : RoughRenderer.PatternFillPolygons([points], o));
		}

		return Outlined("rectangle", paths, outline, o);
	}

	public static RoughDrawable Ellipse(double x, double y, double width, double height, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		var ellipseParams = RoughRenderer.GenerateEllipseParams(width, height, o);
		var outline = RoughRenderer.EllipseWithParams(x, y, o, ellipseParams, out var estimatedPoints);
		if (Filled(o))
		{
			paths.Add(Solid(o)
				? RoughRenderer.EllipseWithParams(x, y, o, ellipseParams) with { Type = RoughOpSetType.FillPath }
				: RoughRenderer.PatternFillPolygons([estimatedPoints], o));
		}

		return Outlined("ellipse", paths, outline, o);
	}

	public static RoughDrawable Circle(double x, double y, double diameter, RoughOptions o) =>
		Ellipse(x, y, diameter, diameter, o) with { Shape = "circle" };

	public static RoughDrawable LinearPath(IReadOnlyList<RoughPoint> points, RoughOptions o) =>
		new("linearPath", [RoughRenderer.LinearPath(points, false, o)], o);

	public static RoughDrawable Polygon(IReadOnlyList<RoughPoint> points, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		var outline = RoughRenderer.LinearPath(points, true, o);
		if (Filled(o))
		{
			paths.Add(Solid(o) ? RoughRenderer.SolidFillPolygon([points], o) : RoughRenderer.PatternFillPolygons([points], o));
		}

		return Outlined("polygon", paths, outline, o);
	}

	/// <summary><c>arc</c>, whose angles are in radians. A closed arc draws its two radii and is filled.</summary>
	public static RoughDrawable Arc(double x, double y, double width, double height, double start, double stop, bool closed, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		var outline = RoughRenderer.Arc(x, y, width, height, start, stop, closed, true, o);
		if (closed && Filled(o))
		{
			if (Solid(o))
			{
				var fillOptions = o with { DisableMultiStroke = true };
				paths.Add(RoughRenderer.Arc(x, y, width, height, start, stop, true, false, fillOptions) with { Type = RoughOpSetType.FillPath });
			}
			else
			{
				paths.Add(RoughRenderer.PatternFillArc(x, y, width, height, start, stop, o));
			}
		}

		return Outlined("arc", paths, outline, o);
	}

	public static RoughDrawable Curve(IReadOnlyList<RoughPoint> points, RoughOptions o) =>
		points.Count == 0 ? Curve(Array.Empty<IReadOnlyList<RoughPoint>>(), o) : Curve([points], o);

	/// <summary>
	/// <c>curve</c> of several lists of points, as one path. Only its solid fill is ported, because its pattern fills
	/// fill the points of points-on-curve's <c>pointsOnBezierCurves</c>.
	/// </summary>
	public static RoughDrawable Curve(IReadOnlyList<IReadOnlyList<RoughPoint>> pointsList, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		var outline = RoughRenderer.Curve(pointsList, o);
		if (Filled(o) && o.Fill != None)
		{
			if (!Solid(o))
			{
				throw new NotSupportedException($"roughjs's '{o.FillStyle}' fill of a curve fills points-on-curve's points, which are not ported.");
			}

			var fillShape = RoughRenderer.Curve(pointsList, o with
			{
				DisableMultiStroke = true,
				Roughness = o.Roughness != 0 ? o.Roughness + o.FillShapeRoughnessGain : 0,
			});
			paths.Add(new RoughOpSet(RoughOpSetType.FillPath, MergedShape(fillShape.Ops)));
		}

		return Outlined("curve", paths, outline, o);
	}

	private static RoughDrawable Outlined(string shape, List<RoughOpSet> paths, RoughOpSet outline, RoughOptions o)
	{
		if (o.Stroke != None)
		{
			paths.Add(outline);
		}

		return new RoughDrawable(shape, paths, o);
	}

	/// <summary>Whether roughjs's <c>o.fill</c> is truthy.</summary>
	private static bool Filled(RoughOptions o) => !string.IsNullOrEmpty(o.Fill);

	private static bool Solid(RoughOptions o) => o.FillStyle == "solid";

	/// <summary><c>_mergedShape</c>: the ops without each move but the first.</summary>
	private static List<RoughOp> MergedShape(List<RoughOp> input)
	{
		var merged = new List<RoughOp>(input.Count);
		for (var i = 0; i < input.Count; i++)
		{
			if (i == 0 || input[i].Kind != RoughOpKind.Move)
			{
				merged.Add(input[i]);
			}
		}

		return merged;
	}
}
