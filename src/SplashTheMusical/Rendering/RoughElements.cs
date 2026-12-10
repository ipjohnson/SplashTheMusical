using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Rendering;

/// <summary>
/// Writes a roughjs drawable as <c>RoughSVG.draw</c> inserts it: a <c>g</c> with a <c>path</c> per op set, each with
/// the stroke, fill and dash array roughjs sets, the attributes of <see cref="RoughSvg.Draw"/> written without a
/// string per value. A value the writer's grammar refuses is left out. With <see cref="RoughOptions.Light"/> each
/// <c>d</c> is <see cref="RoughLightPath"/>'s.
/// </summary>
internal static class RoughElements
{
	private static readonly SvgName StrokeWidth = SvgName.Of("stroke-width");
	private static readonly SvgName FillRule = SvgName.Of("fill-rule");
	private static readonly SvgName StrokeDashArray = SvgName.Of("stroke-dasharray");
	private static readonly SvgName StrokeDashOffset = SvgName.Of("stroke-dashoffset");

	/// <summary>The paths of the drawable, each closed.</summary>
	public static void WritePaths(SvgWriter svg, RoughDrawable drawable)
	{
		var o = drawable.Options;
		foreach (var drawing in drawable.Sets)
		{
			svg.StartElement(SvgName.Path);
			if (o.Light)
			{
				var data = new RoughLightPathData(drawing, RoughLightPath.Straight(drawable, drawing), o.Check, o.Budget);
				svg.WriteAttribute(SvgName.D, data, drawing.Ops.Count * RoughLightPath.CharsPerOp);
			}
			else
			{
				svg.WriteAttribute(SvgName.D, new RoughPathData(drawing, o.Check, o.Budget), drawing.Ops.Count * RoughPathData.CharsPerOp);
			}

			var paint = RoughSvg.Paint(drawable, drawing);
			Checked(svg, SvgName.Stroke, paint.Stroke);
			Number(svg, StrokeWidth, paint.StrokeWidth);
			Checked(svg, SvgName.Fill, paint.Fill);
			if (paint.FillRule is { } rule)
			{
				Checked(svg, FillRule, rule);
			}

			if (paint.DashArray is { } dash)
			{
				DashArray(svg, dash);
			}

			if (paint.HasDashOffset)
			{
				Number(svg, StrokeDashOffset, paint.DashOffset);
			}

			svg.EndElement();
		}
	}

	private static void Number(SvgWriter svg, SvgName name, double value)
	{
		Span<char> text = stackalloc char[JsNumber.MaxLength];
		Checked(svg, name, text[..JsNumber.Format(value, text)]);
	}

	/// <summary>The numbers separated by a space, as <c>RoughSVG.draw</c> joins them.</summary>
	private static void DashArray(SvgWriter svg, IReadOnlyList<double> dash)
	{
		Span<char> text = dash.Count <= 8 ? stackalloc char[8 * (JsNumber.MaxLength + 1)] : new char[dash.Count * (JsNumber.MaxLength + 1)];
		var length = 0;
		for (var i = 0; i < dash.Count; i++)
		{
			if (i > 0)
			{
				text[length++] = ' ';
			}

			length += JsNumber.Format(dash[i], text[length..]);
		}

		Checked(svg, StrokeDashArray, text[..length].Trim());
	}

	private static void Checked(SvgWriter svg, SvgName name, ReadOnlySpan<char> value)
	{
		if (name.IsWriterAttribute && SvgValues.IsAllowedValue(name.Grammar, value))
		{
			svg.WriteAttribute(name, value);
		}
	}
}
