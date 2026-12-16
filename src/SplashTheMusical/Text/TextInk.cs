namespace SplashTheMusical.Text;

/// <summary>
/// The box of the outlines of a line of text, in pixels from the start of its alphabetic baseline, with y down.
/// Chromium unites it with the line box in the <c>getBBox</c> of an SVG <c>text</c>, so a descender that reaches below
/// the rounded descent makes the box taller.
/// </summary>
internal readonly record struct TextInk(double Left, double Top, double Right, double Bottom);
