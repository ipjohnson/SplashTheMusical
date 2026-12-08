namespace SplashTheMusical.Rendering.Shapes;

/// <summary>
/// The options roughjs draws a shape element with, as <c>userNodeOverrides</c> gives them for a node: the fill, the
/// stroke, the stroke width and the dash array, each as roughjs's SVG renderer writes it on its paths.
/// </summary>
/// <param name="Fill">The fill, or <c>null</c> for the theme's <c>mainBkg</c>, which the renderer paints.</param>
/// <param name="Stroke">The stroke, or <c>null</c> for the theme's <c>nodeBorder</c>, which the renderer paints.</param>
/// <param name="StrokeWidth">The stroke width, such as <c>1.3</c>.</param>
/// <param name="Dash"><c>strokeLineDash</c> joined by a space, such as <c>0 0</c>.</param>
internal sealed record RoughPaint(string? Fill, string? Stroke, string StrokeWidth, string Dash)
{
	/// <summary>Whether roughjs fills the shape. It does not when the <c>fill</c> option is unset, or for a line.</summary>
	public bool Filled { get; init; } = true;
}
