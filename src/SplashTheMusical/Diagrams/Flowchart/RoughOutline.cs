// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/handDrawnShapeStyles.ts
using System.Globalization;
using System.Text;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// What roughjs's SVG renderer writes for a rect, line or polygon mermaid.js draws at roughness 0 with a solid fill: a
/// <c>g</c> of the fill's <c>path</c>, without a stroke, and the outline's <c>path</c>, without a fill. Rules such as
/// <c>[data-look="neo"].node path</c> style these paths, and not a <c>rect</c> or a <c>line</c>.
/// </summary>
/// <remarks>
/// roughjs draws each side of the outline twice, as curves that lie on the side at roughness 0. The outline here is a
/// subpath per side, so its corners have no joins either.
/// </remarks>
internal static class RoughOutline
{
	/// <summary>
	/// The thickness of a divider. mermaid.js draws a divider 0.001 or 0.0001 thick, so that a gradient stroke has a box to
	/// paint. Compact output writes two decimals, which would leave such a box no height, so STM's dividers are 0.02 thick,
	/// which their stroke covers.
	/// </summary>
	public const double DividerThickness = 0.02;

	/// <summary><c>userNodeOverrides(node, {})</c>: the fill, stroke, stroke width and dash array of the node's styles.</summary>
	public static RoughPaint Paint(FlowNode node)
	{
		ArgumentNullException.ThrowIfNull(node);
		string? Style(string name)
		{
			var value = FlowchartStyles.StyleValue(node.CssCompiledStyles, node.CssStyles, name);
			return value?.Replace("!important", "", StringComparison.Ordinal).Trim();
		}

		string? Color(string name) => Style(name) is { Length: > 0 } value && Rendering.SvgValues.IsAllowedPaint(value) ? value : null;
		var strokeWidthStyle = Style("stroke-width");
		var width = strokeWidthStyle?.Replace("px", "", StringComparison.Ordinal).Trim();
		var strokeWidth = width is { Length: > 0 } && double.TryParse(width, NumberStyles.Float, CultureInfo.InvariantCulture, out _) ? width : "1.3";
		return new RoughPaint(Color("fill"), Color("stroke"), strokeWidth, Dash(Style("stroke-dasharray")));
	}

	/// <summary><c>lineToPolygon</c>: the line widened to the thickness, as mermaid.js draws a divider.</summary>
	public static ShapePoint[] Thick(double x1, double y1, double x2, double y2, double thickness)
	{
		var length = Math.Sqrt(((x2 - x1) * (x2 - x1)) + ((y2 - y1) * (y2 - y1)));
		var nx = -(y2 - y1) / length * (thickness / 2);
		var ny = (x2 - x1) / length * (thickness / 2);
		return [new(x1 + nx, y1 + ny), new(x2 + nx, y2 + ny), new(x2 - nx, y2 - ny), new(x1 - nx, y1 - ny)];
	}

	/// <summary>The paths roughjs draws for the element: the fill's, when it fills, and the outline's.</summary>
	public static List<ShapeElement> Paths(ShapeElement element, RoughPaint paint)
	{
		ArgumentNullException.ThrowIfNull(element);
		ArgumentNullException.ThrowIfNull(paint);
		IReadOnlyList<ShapePoint> points = element.Kind switch
		{
			ShapeElementKind.Rect =>
			[
				new(element.X, element.Y),
				new(element.X + element.Width, element.Y),
				new(element.X + element.Width, element.Y + element.Height),
				new(element.X, element.Y + element.Height),
			],
			ShapeElementKind.Line => [new(element.X, element.Y), new(element.Width, element.Height)],
			ShapeElementKind.Polygon => element.Points!,
			_ => throw new ArgumentException($"roughjs draws no {element.Kind} here.", nameof(element)),
		};
		var line = element.Kind == ShapeElementKind.Line;
		var paths = new List<ShapeElement>(2);
		if (paint.Filled && !line)
		{
			var fill = new List<KeyValuePair<string, string>>(4) { new("stroke", "none"), new("stroke-width", "0") };
			if (paint.Fill is { } color)
			{
				fill.Add(new("fill", color));
			}

			if (element.Kind == ShapeElementKind.Polygon)
			{
				fill.Add(new("fill-rule", "evenodd"));
			}

			paths.Add(new ShapeElement { Kind = ShapeElementKind.Path, PathData = FillData(points), Attributes = fill });
		}

		var stroke = new List<KeyValuePair<string, string>>(4);
		if (paint.Stroke is { } strokeColor)
		{
			stroke.Add(new("stroke", strokeColor));
		}

		stroke.Add(new("stroke-width", paint.StrokeWidth));
		stroke.Add(new("fill", "none"));

		// A dash array of zeros draws a solid line, as no dash array does.
		if (paint.Dash != "0 0")
		{
			stroke.Add(new("stroke-dasharray", paint.Dash));
		}

		paths.Add(new ShapeElement { Kind = ShapeElementKind.Path, PathData = StrokeData(points, closed: !line), Attributes = stroke });
		return paths;
	}

	/// <summary><c>getStrokeDashArray</c>: the first two numbers of the value, one number twice, and 0 for one that is not a number.</summary>
	private static string Dash(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "0 0";
		}

		var parts = value.Split([' ', '\t', '\n', '\r', '\f'], StringSplitOptions.RemoveEmptyEntries);
		var first = Number(parts[0]);
		var second = parts.Length == 1 ? first : Number(parts[1]);
		return ShapePaths.N(first) + " " + ShapePaths.N(second);
	}

	private static double Number(string text) =>
		double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number : 0;

	private static string FillData(IReadOnlyList<ShapePoint> points)
	{
		var data = new StringBuilder();
		for (var i = 0; i < points.Count; i++)
		{
			data.Append(i == 0 ? "M" : " L").Append(ShapePaths.N(points[i].X)).Append(' ').Append(ShapePaths.N(points[i].Y));
		}

		return data.ToString();
	}

	private static string StrokeData(IReadOnlyList<ShapePoint> points, bool closed)
	{
		var data = new StringBuilder();
		var sides = closed ? points.Count : points.Count - 1;
		for (var i = 0; i < sides; i++)
		{
			var from = points[i];
			var to = points[(i + 1) % points.Count];
			data.Append(i == 0 ? "M" : " M").Append(ShapePaths.N(from.X)).Append(' ').Append(ShapePaths.N(from.Y))
				.Append(" L").Append(ShapePaths.N(to.X)).Append(' ').Append(ShapePaths.N(to.Y));
		}

		return data.ToString();
	}
}
