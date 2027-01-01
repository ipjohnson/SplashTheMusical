namespace SplashTheMusical.Rendering;

/// <summary>A point in time on a clock, such as a milestone, and its sample in the legend.</summary>
internal static class Diamond
{
	/// <param name="radius">The distance from the middle to each tip.</param>
	public static void Write(SvgWriter svg, double cx, double cy, double radius, string fill, string outline, double outlineWidth, string? id = null, string? @class = null)
	{
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement(SvgName.Path);
		if (id is not null)
		{
			svg.WriteAttribute(SvgName.Id, id);
		}

		if (@class is not null)
		{
			svg.WriteAttribute(SvgName.Class, @class);
		}

		var (left, top, right, bottom) = (Round(cx - radius), Round(cy - radius), Round(cx + radius), Round(cy + radius));
		svg.WriteAttribute(SvgName.D, $"M{Round(cx)},{top}L{right},{Round(cy)}L{Round(cx)},{bottom}L{left},{Round(cy)}Z");
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.WriteAttribute(SvgName.Stroke, outline);
		svg.WriteAttribute("stroke-width", outlineWidth);
		svg.WriteAttribute("stroke-linejoin", "round");
		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);
}
