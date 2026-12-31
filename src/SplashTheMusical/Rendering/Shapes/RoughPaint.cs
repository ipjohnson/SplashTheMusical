namespace SplashTheMusical.Rendering.Shapes;

/// <summary>
/// The options roughjs draws a shape element with, as <c>userNodeOverrides</c> gives them for a node: the fill, the
/// stroke, the stroke width and the dash array, each as roughjs's SVG renderer writes it on its paths.
/// </summary>
internal sealed class RoughPaint(string? fill, string? stroke, string strokeWidth, string dash)
{
	/// <summary>The fill, or <c>null</c> for the theme's <c>mainBkg</c>, which the renderer paints.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The stroke, or <c>null</c> for the theme's <c>nodeBorder</c>, which the renderer paints.</summary>
	public string? Stroke { get; } = stroke;

	/// <summary>The stroke width, such as <c>1.3</c>.</summary>
	public string StrokeWidth { get; } = strokeWidth;

	/// <summary><c>strokeLineDash</c> joined by a space, such as <c>0 0</c>.</summary>
	public string Dash { get; } = dash;

	/// <summary>Whether roughjs fills the shape. It does not when the <c>fill</c> option is unset, or for a line.</summary>
	public bool Filled { get; init; } = true;
}
