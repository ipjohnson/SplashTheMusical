using System.Text;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// The attributes of one <c>path</c> of <c>RoughSVG.draw</c>, as strings in the order roughjs sets them. A null value is
/// an attribute roughjs does not set.
/// </summary>
internal sealed record RoughSvgPath(
	string D,
	string Stroke,
	string StrokeWidth,
	string Fill,
	string? FillRule,
	string? StrokeDashArray,
	string? StrokeDashOffset);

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
			var d = OpsToPath(drawing, o.Check, o.Budget);
			paths.Add(drawing.Type switch
			{
				RoughOpSetType.Path => new RoughSvgPath(
					d, o.Stroke, JsNumber.ToString(o.StrokeWidth), "none", null, DashArray(o.StrokeLineDash), DashOffset(o.StrokeLineDashOffset)),
				RoughOpSetType.FillPath => new RoughSvgPath(
					d, "none", "0", o.Fill ?? "", drawable.Shape is "curve" or "polygon" ? "evenodd" : null, null, null),
				_ => new RoughSvgPath(
					d, o.Fill ?? "", JsNumber.ToString(FillWeight(o)), "none", null, DashArray(o.FillLineDash), DashOffset(o.FillLineDashOffset)),
			});
		}

		return paths;
	}

	/// <summary><c>opsToPath</c> without fixed decimals.</summary>
	/// <param name="check">Ticked once per op, or <c>null</c> for no check.</param>
	/// <param name="budget">Reads the path's length before each op, or <c>null</c> for no limit.</param>
	public static string OpsToPath(RoughOpSet drawing, LayoutCheck? check = null, RoughStrokeBudget? budget = null)
	{
		check ??= LayoutCheck.None;
		budget ??= RoughStrokeBudget.None;
		var path = new StringBuilder();
		foreach (var item in drawing.Ops)
		{
			check.Tick();
			budget.Path(path.Length);
			switch (item.Kind)
			{
				case RoughOpKind.Move:
					path.Append('M').Append(Number(item.X)).Append(' ').Append(Number(item.Y)).Append(' ');
					break;
				case RoughOpKind.BCurveTo:
					path.Append('C').Append(Number(item.X1)).Append(' ').Append(Number(item.Y1)).Append(", ")
						.Append(Number(item.X2)).Append(' ').Append(Number(item.Y2)).Append(", ")
						.Append(Number(item.X)).Append(' ').Append(Number(item.Y)).Append(' ');
					break;
				case RoughOpKind.LineTo:
					path.Append('L').Append(Number(item.X)).Append(' ').Append(Number(item.Y)).Append(' ');
					break;
			}
		}

		return path.ToString().Trim();
	}

	/// <summary><c>fillSketch</c>'s stroke width: the fill weight, or half the stroke width when it is negative.</summary>
	private static double FillWeight(RoughOptions o) => o.FillWeight < 0 ? o.StrokeWidth / 2 : o.FillWeight;

	private static string? DashArray(IReadOnlyList<double>? dash) =>
		dash is null ? null : string.Join(' ', dash.Select(JsNumber.ToString)).Trim();

	/// <summary>roughjs sets the offset only when it is truthy, which 0 and NaN are not.</summary>
	private static string? DashOffset(double offset) =>
		offset != 0 && !double.IsNaN(offset) ? JsNumber.ToString(offset) : null;

	private static string Number(double value) => JsNumber.ToString(value);
}
