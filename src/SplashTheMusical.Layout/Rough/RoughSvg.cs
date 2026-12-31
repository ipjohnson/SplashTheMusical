using System.Text;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// The attributes of one <c>path</c> of <c>RoughSVG.draw</c>, as strings in the order roughjs sets them. A null value is
/// an attribute roughjs does not set.
/// </summary>
internal sealed class RoughSvgPath(string d, string stroke, string strokeWidth, string fill, string? fillRule, string? strokeDashArray,
	string? strokeDashOffset)
{
	public string D { get; } = d;

	public string Stroke { get; } = stroke;

	public string StrokeWidth { get; } = strokeWidth;

	public string Fill { get; } = fill;

	public string? FillRule { get; } = fillRule;

	public string? StrokeDashArray { get; } = strokeDashArray;

	public string? StrokeDashOffset { get; } = strokeDashOffset;
}

/// <summary>
/// The stroke, stroke width, fill, fill rule, dash array and dash offset roughjs sets on one path. A null
/// <see cref="FillRule"/> or <see cref="DashArray"/> is an attribute roughjs does not set.
/// </summary>
internal readonly struct RoughPathPaint(string stroke, double strokeWidth, string fill, string? fillRule, IReadOnlyList<double>? dashArray,
	double dashOffset)
{
	public string Stroke { get; } = stroke;

	public double StrokeWidth { get; } = strokeWidth;

	public string Fill { get; } = fill;

	public string? FillRule { get; } = fillRule;

	public IReadOnlyList<double>? DashArray { get; } = dashArray;

	public double DashOffset { get; } = dashOffset;

	/// <summary>roughjs sets the offset only when it is truthy, which 0 and NaN are not.</summary>
	public bool HasDashOffset => DashOffset != 0 && !double.IsNaN(DashOffset);
}

/// <summary>
/// roughjs 4.6.6's <c>RoughSVG.draw</c> in <c>svg.ts</c>: a path per op set of a drawable. An outline is stroked in
/// <see cref="RoughOptions.Stroke"/>, a solid fill is filled in <see cref="RoughOptions.Fill"/>, and a pattern fill is
/// stroked in the fill colour, <see cref="RoughOptions.FillWeight"/> wide, with <see cref="RoughOptions.FillLineDash"/>.
/// The option <c>fixedDecimalPlaceDigits</c> is not ported, so each number is written in full.
/// </summary>
internal static class RoughSvg
{
	public static List<RoughSvgPath> Draw(RoughDrawable drawable)
	{
		var o = drawable.Options;
		var paths = new List<RoughSvgPath>(drawable.Sets.Count);
		foreach (var drawing in drawable.Sets)
		{
			var paint = Paint(drawable, drawing);
			paths.Add(new RoughSvgPath(
				OpsToPath(drawing, o.Check, o.Budget),
				paint.Stroke,
				JsNumber.ToString(paint.StrokeWidth),
				paint.Fill,
				paint.FillRule,
				paint.DashArray is { } dash ? DashArray(dash) : null,
				paint.HasDashOffset ? JsNumber.ToString(paint.DashOffset) : null));
		}

		return paths;
	}

	/// <summary>The paint of the path of one op set of <paramref name="drawable"/>, which <see cref="Draw"/> writes as strings.</summary>
	public static RoughPathPaint Paint(RoughDrawable drawable, RoughOpSet drawing)
	{
		var o = drawable.Options;
		return drawing.Type switch
		{
			RoughOpSetType.Path => new(o.Stroke, o.StrokeWidth, "none", null, o.StrokeLineDash, o.StrokeLineDashOffset),
			RoughOpSetType.FillPath => new("none", 0, o.Fill ?? "", drawable.Shape is "curve" or "polygon" ? "evenodd" : null, null, 0),
			_ => new(o.Fill ?? "", drawing.Width > 0 ? drawing.Width : FillWeight(o), "none", null, o.FillLineDash, o.FillLineDashOffset),
		};
	}

	/// <summary>
	/// The <c>d</c> of one op set of <paramref name="drawable"/>: <see cref="OpsToPath"/>'s, or with
	/// <see cref="RoughOptions.Light"/> <see cref="RoughLightPath"/>'s.
	/// </summary>
	public static string DrawnPath(RoughDrawable drawable, RoughOpSet drawing) =>
		drawable.Options.Light ? RoughLightPath.Format(drawing, RoughLightPath.Straight(drawable, drawing)) : OpsToPath(drawing);

	/// <summary><c>opsToPath</c> without fixed decimals.</summary>
	/// <param name="check">Ticked once per op, or <c>null</c> for no check.</param>
	/// <param name="budget">Reads the path's length before each op, or <c>null</c> for no limit.</param>
	public static string OpsToPath(RoughOpSet drawing, LayoutCheck? check = null, RoughStrokeBudget? budget = null)
	{
		check ??= LayoutCheck.None;
		budget ??= RoughStrokeBudget.None;
		var path = new StringBuilder(drawing.Ops.Count * 64);
		foreach (var item in drawing.Ops)
		{
			check.Tick();
			budget.Path(path.Length);
			switch (item.Kind)
			{
				case RoughOpKind.Move:
					Number(path.Append('M'), item.X).Append(' ');
					Number(path, item.Y).Append(' ');
					break;
				case RoughOpKind.BCurveTo:
					Number(path.Append('C'), item.X1).Append(' ');
					Number(path, item.Y1).Append(", ");
					Number(path, item.X2).Append(' ');
					Number(path, item.Y2).Append(", ");
					Number(path, item.X).Append(' ');
					Number(path, item.Y).Append(' ');
					break;
				case RoughOpKind.LineTo:
					Number(path.Append('L'), item.X).Append(' ');
					Number(path, item.Y).Append(' ');
					break;
			}
		}

		if (path.Length > 0)
		{
			path.Length--;
		}

		return path.ToString();
	}

	/// <summary><c>fillSketch</c>'s stroke width: the fill weight, or half the stroke width when it is negative.</summary>
	private static double FillWeight(RoughOptions o) => o.FillWeight < 0 ? o.StrokeWidth / 2 : o.FillWeight;

	private static string DashArray(IReadOnlyList<double> dash)
	{
		var parts = new string[dash.Count];
		for (var i = 0; i < dash.Count; i++)
		{
			parts[i] = JsNumber.ToString(dash[i]);
		}

		return string.Join(' ', parts).Trim();
	}

	private static StringBuilder Number(StringBuilder path, double value)
	{
		Span<char> text = stackalloc char[JsNumber.MaxLength];
		return path.Append(text[..JsNumber.Format(value, text)]);
	}
}
