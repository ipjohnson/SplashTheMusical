namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// roughjs 4.6.6's <c>RoughGenerator</c> for lines, rectangles, ellipses, circles, linear paths, polygons, arcs,
/// curves and SVG paths, with their fills. A drawable's outline is computed first and drawn last, after its fill, as
/// roughjs orders them. The caller gives each call its own <see cref="RoughOptions"/>, which stand for the generator's
/// merge of its defaults and the call's options.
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
			if (o.Light && o.StrokedFill && Covers(o))
			{
				paths.Add(RoughRenderer.Band(x, y, width, height));
			}
			else
			{
				RoughPoint[] points = [new(x, y), new(x + width, y), new(x + width, y + height), new(x, y + height)];
				paths.Add(Solid(o) ? RoughRenderer.SolidFillPolygon([points], o) : RoughRenderer.PatternFillPolygons([points], o));
			}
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
			if (Solid(o))
			{
				var solid = RoughRenderer.EllipseWithParams(x, y, o, ellipseParams);
				paths.Add(new RoughOpSet(RoughOpSetType.FillPath, solid.Ops));
			}
			else
			{
				paths.Add(RoughRenderer.PatternFillPolygons([estimatedPoints], o));
			}
		}

		return Outlined("ellipse", paths, outline, o);
	}

	public static RoughDrawable Circle(double x, double y, double diameter, RoughOptions o)
	{
		var ellipse = Ellipse(x, y, diameter, diameter, o);
		return new RoughDrawable("circle", ellipse.Sets, ellipse.Options);
	}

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
				var fillOptions = new RoughOptions(o) { DisableMultiStroke = true };
				var solid = RoughRenderer.Arc(x, y, width, height, start, stop, true, false, fillOptions);
				paths.Add(new RoughOpSet(RoughOpSetType.FillPath, solid.Ops));
			}
			else
			{
				paths.Add(RoughRenderer.PatternFillArc(x, y, width, height, start, stop, o));
			}
		}

		return Outlined("arc", paths, outline, o);
	}

	public static RoughDrawable Curve(IReadOnlyList<RoughPoint> points, RoughOptions o) =>
		points.Count == 0 ? Curves(Array.Empty<IReadOnlyList<RoughPoint>>(), o) : Curves([points], o);

	/// <summary>
	/// <c>curve</c> of several lists of points, as one path. Only its solid fill is ported, because its pattern fills
	/// fill the points of points-on-curve's <c>pointsOnBezierCurves</c>.
	/// </summary>
	public static RoughDrawable Curves(IReadOnlyList<IReadOnlyList<RoughPoint>> pointsList, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		var outline = RoughRenderer.Curves(pointsList, o);
		if (Filled(o) && o.Fill != None)
		{
			if (!Solid(o))
			{
				throw new NotSupportedException($"roughjs's '{o.FillStyle}' fill of a curve fills points-on-curve's points, which are not ported.");
			}

			var fillShape = RoughRenderer.Curves(pointsList, new RoughOptions(o)
			{
				DisableMultiStroke = true,
				Roughness = o.Roughness != 0 ? o.Roughness + o.FillShapeRoughnessGain : 0,
			});
			paths.Add(new RoughOpSet(RoughOpSetType.FillPath, MergedShape(fillShape.Ops)));
		}

		return Outlined("curve", paths, outline, o);
	}

	/// <summary>
	/// <c>path</c> of an SVG path's <c>d</c>. A solid fill follows the path's own segments when it has one subpath, and
	/// fills the flattened points of each subpath otherwise. With <see cref="RoughOptions.Simplification"/> under 1 the
	/// outline is a linear path through each subpath's simplified points. It throws <see cref="RoughPathException"/> on a
	/// <c>d</c> roughjs cannot read.
	/// </summary>
	public static RoughDrawable Path(string? d, RoughOptions o)
	{
		var paths = new List<RoughOpSet>(2);
		if (string.IsNullOrEmpty(d))
		{
			return new RoughDrawable("path", paths, o);
		}

		var normalized = PathData.Normalize(PathData.Absolutize(PathData.Parse(CleanPath(d))), o.NodeMath);
		var hasFill = Filled(o) && o.Fill != "transparent" && o.Fill != None;
		var hasStroke = o.Stroke != None;
		var simplified = o.Simplification != 0 && o.Simplification < 1;
		var distance = simplified ? 4 - 4 * o.Simplification : (1 + o.Roughness) / 2;

		// The light drawing flattens the path only where its points are read: for a pattern fill, for a solid fill of
		// several subpaths and for a simplified outline. roughjs flattens every path.
		var flattened = !o.Light || (hasFill && !Solid(o)) || (hasStroke && simplified) || !SingleSubpath(normalized);
		var sets = flattened ? PointsOnPath.Run(normalized, 1, distance) : [];
		var shape = RoughRenderer.SvgPath(normalized, o);
		if (hasFill)
		{
			if (!Solid(o))
			{
				paths.Add(RoughRenderer.PatternFillPolygons([.. sets], o));
			}
			else if (!flattened || sets.Count == 1)
			{
				var fillShape = RoughRenderer.SvgPath(normalized, new RoughOptions(o)
				{
					DisableMultiStroke = true,
					Roughness = o.Roughness != 0 && !double.IsNaN(o.Roughness) ? o.Roughness + o.FillShapeRoughnessGain : 0,
				});
				paths.Add(new RoughOpSet(RoughOpSetType.FillPath, MergedShape(fillShape.Ops)));
			}
			else
			{
				paths.Add(RoughRenderer.SolidFillPolygon([.. sets], o));
			}
		}

		if (hasStroke)
		{
			if (simplified)
			{
				foreach (var set in sets)
				{
					paths.Add(RoughRenderer.LinearPath(set, false, o));
				}
			}
			else
			{
				paths.Add(shape);
			}
		}

		return new RoughDrawable("path", paths, o);
	}

	/// <summary>
	/// The replacements <c>path</c> makes before it reads <c>d</c>: each line feed as a space, and each white space after
	/// a minus sign dropped. Its third replacement is given the string <c>'/(\s\s)/g'</c>, which JavaScript reads as
	/// <c>/(ss)/g</c>, and not a regular expression, so it replaces the first occurrence of that text.
	/// </summary>
	internal static string CleanPath(string d)
	{
		var text = new System.Text.StringBuilder(d.Length);
		for (var i = 0; i < d.Length; i++)
		{
			var c = d[i] == '\n' ? ' ' : d[i];
			text.Append(c);
			if (c == '-' && i + 1 < d.Length && IsJsWhiteSpace(d[i + 1]))
			{
				i++;
			}
		}

		var cleaned = text.ToString();
		const string Literal = "/(ss)/g";
		var at = cleaned.IndexOf(Literal, StringComparison.Ordinal);
		return at < 0 ? cleaned : string.Concat(cleaned.AsSpan(0, at), " ", cleaned.AsSpan(at + Literal.Length));
	}

	/// <summary>Whether a character matches JavaScript's <c>\s</c>.</summary>
	private static bool IsJsWhiteSpace(char c) =>
		(int)c is (>= 0x09 and <= 0x0D) or 0x20 or 0xA0 or 0x1680 or (>= 0x2000 and <= 0x200A) or 0x2028 or 0x2029 or 0x202F or 0x205F or 0x3000 or 0xFEFF;

	private static RoughDrawable Outlined(string shape, List<RoughOpSet> paths, RoughOpSet outline, RoughOptions o)
	{
		if (o.Stroke != None)
		{
			paths.Add(outline);
		}

		return new RoughDrawable(shape, paths, o);
	}

	/// <summary>
	/// Whether roughjs's <c>o.fill</c> is truthy. The light drawing leaves out a fill of <c>none</c> or
	/// <c>transparent</c>, whose lines roughjs draws in no colour, unless a rule colours them, as
	/// <see cref="RoughOptions.StrokedFill"/> says.
	/// </summary>
	private static bool Filled(RoughOptions o) =>
		!string.IsNullOrEmpty(o.Fill) && !(o.Light && !o.StrokedFill && (o.Fill == None || o.Fill == "transparent"));

	/// <summary>
	/// Whether the fill is one filled shape: roughjs's <c>solid</c>, and in the light drawing a hachure fill that
	/// <see cref="Covers"/> its shape too.
	/// </summary>
	private static bool Solid(RoughOptions o) => o.FillStyle == "solid" || (o.Light && !o.StrokedFill && Covers(o));

	/// <summary>
	/// Whether a hachure fill's lines are at least as wide as they are apart, so they cover the shape, as the lines of
	/// <c>userNodeOverrides</c> do, 1.5 wide and 1.5 apart.
	/// </summary>
	private static bool Covers(RoughOptions o)
	{
		if (o.FillStyle is not ("hachure" or RoughOptions.StrokedHachure))
		{
			return false;
		}

		var weight = o.FillWeight < 0 ? o.StrokeWidth / 2 : o.FillWeight;
		var gap = o.HachureGap < 0 ? o.StrokeWidth * 4 : o.HachureGap;
		return weight > 0 && weight >= gap;
	}

	/// <summary>Whether a normalized path has one move, so points-on-path gives it one set of points.</summary>
	private static bool SingleSubpath(List<PathSegment> normalized)
	{
		var moves = 0;
		foreach (var segment in normalized)
		{
			if (segment.Key == 'M')
			{
				moves++;
			}
		}

		return moves == 1 && normalized[0].Key == 'M';
	}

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
