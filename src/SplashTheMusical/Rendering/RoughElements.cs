using SplashTheMusical.Layout.Rough;

namespace SplashTheMusical.Rendering;

/// <summary>
/// Writes a roughjs drawable as <c>RoughSVG.draw</c> inserts it: a <c>g</c> with a <c>path</c> per op set, each with
/// the stroke, fill and dash array roughjs sets. A value the writer's grammar refuses is left out.
/// </summary>
internal static class RoughElements
{
	/// <summary>The paths of the drawable, each closed.</summary>
	public static void WritePaths(SvgWriter svg, RoughDrawable drawable)
	{
		foreach (var path in RoughSvg.Draw(drawable))
		{
			svg.StartElement(SvgName.Path);
			WritePathAttributes(svg, path);
			svg.EndElement();
		}
	}

	/// <summary>The <c>d</c>, stroke, stroke width, fill, fill rule and dash array of one path, in the order roughjs sets them.</summary>
	public static void WritePathAttributes(SvgWriter svg, RoughSvgPath path)
	{
		svg.WriteAttribute(SvgName.D, path.D);
		Checked(svg, "stroke", path.Stroke);
		Checked(svg, "stroke-width", path.StrokeWidth);
		Checked(svg, "fill", path.Fill);
		if (path.FillRule is { } rule)
		{
			Checked(svg, "fill-rule", rule);
		}

		if (path.StrokeDashArray is { } dash)
		{
			Checked(svg, "stroke-dasharray", dash);
		}

		if (path.StrokeDashOffset is { } offset)
		{
			Checked(svg, "stroke-dashoffset", offset);
		}
	}

	private static void Checked(SvgWriter svg, string name, string value)
	{
		var svgName = SvgName.Of(name);
		if (svgName.IsWriterAttribute && SvgValues.IsAllowedValue(svgName.Grammar, value))
		{
			svg.WriteAttribute(svgName, value);
		}
	}
}
