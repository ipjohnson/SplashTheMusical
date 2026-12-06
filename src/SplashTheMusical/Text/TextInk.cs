namespace SplashTheMusical.Text;

/// <summary>
/// The box of the outlines of a line of text, in pixels from the start of its alphabetic baseline, with y down.
/// Chromium unites it with the line box in the <c>getBBox</c> of an SVG <c>text</c>, so a descender that reaches below
/// the rounded descent makes the box taller.
/// </summary>
internal readonly record struct TextInk(double Left, double Top, double Right, double Bottom);

/// <summary>A measurer that knows the outlines of the glyphs it measures.</summary>
internal interface ITextInkMeasurer
{
	/// <summary>
	/// The box of the outlines of the characters of <paramref name="text"/> whose outlines it knows, placed as
	/// <see cref="ITextMeasurer.Measure"/> lays the line out, or <c>null</c> when none of them has an outline it knows.
	/// </summary>
	TextInk? Ink(ReadOnlySpan<char> text, in FontSpec font);
}
