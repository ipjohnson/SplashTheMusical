using SplashTheMusical.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The number that stands in a picture for a text under it. <see cref="FrameLayout"/> draws the same number before the
/// text. It is a disc, and a pill where the number is too wide for a disc.
/// </summary>
internal static class NumberedMark
{
	public const double Height = 18;

	private const double Size = 11;

	/// <summary>The width of the mark, for a module that keeps room for it.</summary>
	public static double Width(int number, string fontFamily, ITextMeasurer measurer)
	{
		ArgumentNullException.ThrowIfNull(measurer);
		return Math.Max(Height, Math.Ceiling(measurer.Measure(JsNumber.ToString(number), Font(fontFamily)).Width) + 8);
	}

	/// <summary>Writes the mark with its middle at <paramref name="cx"/>, <paramref name="cy"/>.</summary>
	public static void Write(SvgWriter svg, DiagramTones tones, int number, double cx, double cy, string fontFamily, ITextMeasurer measurer)
	{
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(tones);
		var text = JsNumber.ToString(number);
		var width = Width(number, fontFamily, measurer);
		var metrics = measurer.Measure(text, Font(fontFamily));
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-mark");
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, FrameLayout.Round(cx - (width / 2)));
		svg.WriteAttribute(SvgName.Y, FrameLayout.Round(cy - (Height / 2)));
		svg.WriteAttribute(SvgName.Width, width);
		svg.WriteAttribute(SvgName.Height, Height);
		svg.WriteAttribute("rx", Height / 2);
		svg.WriteAttribute("ry", Height / 2);
		svg.WriteAttribute(SvgName.Fill, tones.MarkFill);
		svg.EndElement();
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.X, FrameLayout.Round(cx));
		svg.WriteAttribute(SvgName.Y, FrameLayout.Round(cy + ((metrics.Ascent - metrics.Descent) / 2)));
		svg.WriteAttribute(SvgName.TextAnchor, "middle");
		svg.WriteAttribute("font-family", fontFamily);
		svg.WriteAttribute(SvgName.FontSize, Size);
		svg.WriteAttribute("font-weight", 700);
		svg.WriteAttribute(SvgName.Fill, tones.MarkText);
		svg.WriteText(text);
		svg.EndElement();
		svg.EndElement();
	}

	private static FontSpec Font(string fontFamily) => new(fontFamily, Size, 700);
}
