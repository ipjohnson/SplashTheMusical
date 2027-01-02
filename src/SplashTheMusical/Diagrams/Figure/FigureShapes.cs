using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>Draws the shapes of a map's parts that are no card, in the picture and in the legend.</summary>
internal static class FigureShapes
{
	/// <summary>The height of the lid of a store over its rim, and of the tab of a folder.</summary>
	public const double Cap = 8;

	/// <summary>The size of a shape in the legend.</summary>
	public const double SampleWidth = 20;
	private const double SampleHeight = 16;
	private const double SampleCap = 3;
	private const double Corner = 4;
	private const double WidestTab = 64;

	/// <summary>The room that the shape takes at the top of its card.</summary>
	public static double TopRoom(FigureShape shape) => shape switch { FigureShape.Store => 12, FigureShape.Folder => Cap, _ => 0 };

	/// <summary>The room that the shape takes at the bottom of its card.</summary>
	public static double BottomRoom(FigureShape shape) => shape == FigureShape.Store ? 4 : 0;

	/// <summary>Writes the shape with its outline inside the box, so a line that ends at the box meets it.</summary>
	public static void Write(SvgWriter svg, FigureShape shape, FigureBox box, TonePaint paint, double outline, double cap = Cap)
	{
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(paint);
		var inset = outline / 2;
		var (left, top, right, bottom) = (R(box.X + inset), R(box.Y + inset), R(box.Right - inset), R(box.Bottom - inset));
		if (shape == FigureShape.Store)
		{
			var (rx, rim) = (R((right - left) / 2), R(top + cap));
			Start(svg, paint.Fill, paint.Outline, outline, "stm-figure-store");
			svg.WriteAttribute(SvgName.D, $"M{left},{rim}A{rx},{cap},0,0,1,{right},{rim}L{right},{R(bottom - cap)}A{rx},{cap},0,0,1,{left},{R(bottom - cap)}Z");
			svg.EndElement();
			Start(svg, "none", paint.Outline, outline, "stm-figure-store-rim");
			svg.WriteAttribute(SvgName.D, $"M{left},{rim}A{rx},{cap},0,0,0,{right},{rim}");
			svg.EndElement();
			return;
		}

		var corner = Math.Min(Corner, cap);
		var tab = R(left + Math.Min(WidestTab, box.Width / 2));
		var body = R(top + cap);
		Start(svg, paint.Fill, paint.Outline, outline, "stm-figure-folder");
		svg.WriteAttribute(
			SvgName.D,
			$"M{left},{R(top + corner)}Q{left},{top},{R(left + corner)},{top}L{R(tab - cap)},{top}L{tab},{body}L{R(right - corner)},{body}Q{right},{body},{right},{R(body + corner)}L{right},{R(bottom - corner)}Q{right},{bottom},{R(right - corner)},{bottom}L{R(left + corner)},{bottom}Q{left},{bottom},{left},{R(bottom - corner)}Z");
		svg.EndElement();
	}

	public static LegendEntry Legend(string text, FigureShape shape, TonePaint paint) =>
		LegendEntry.Drawing(text, SampleWidth, (svg, left, middle) => Write(svg, shape, new FigureBox(left, middle - (SampleHeight / 2), SampleWidth, SampleHeight), paint, 1, SampleCap));

	private static void Start(SvgWriter svg, string fill, string outline, double width, string @class)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, @class);
		svg.WriteAttribute(SvgName.Fill, fill);
		svg.WriteAttribute(SvgName.Stroke, outline);
		svg.WriteAttribute("stroke-width", width);
		svg.WriteAttribute("stroke-linejoin", "round");
	}

	private static double R(double value) => FrameLayout.Round(value);
}
