namespace SplashTheMusical.Raster;

/// <summary>How <see cref="RasterImage.Png"/> draws an SVG.</summary>
public sealed record RasterOptions
{
	/// <summary>A scale of 2, a white background and no fonts.</summary>
	public static RasterOptions Default { get; } = new();

	/// <summary>
	/// The pixels per unit of the SVG's viewBox: the PNG is the viewBox's width and height times the scale, each rounded to
	/// a whole pixel. 2 by default, for sharp text on a high-density screen.
	/// </summary>
	public double Scale { get; init; } = 2;

	/// <summary>The colour under the drawing, in any form CSS reads, such as <c>#ffffff</c>, or <c>transparent</c>. White by default.</summary>
	public string Background { get; init; } = "#ffffff";

	/// <summary>
	/// The bytes of the font files every text is drawn in, one file per face, such as Liberation Sans Regular and Bold,
	/// which STM measures its labels with. A text takes the face nearest its weight, and a bold text with only a regular
	/// face is emboldened. A character none of the fonts has is drawn in a font of the system that has it. With no fonts,
	/// a text is drawn in the system's font of its <c>font-family</c>, or in SkiaSharp's default typeface when the system
	/// has none of that family.
	/// </summary>
	public IReadOnlyList<byte[]> Fonts { get; init; } = [];
}
