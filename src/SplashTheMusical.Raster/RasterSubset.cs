using System.Collections.Frozen;

namespace SplashTheMusical.Raster;

/// <summary>
/// The elements and attributes of the attribute output, <c>SvgValues.AttributeOutputElements</c> and
/// <c>SvgValues.AttributeOutputAttributes</c>, split into those <see cref="SvgDrawer"/> draws or reads and those it does not.
/// docs/raster.md lists the second. A test fails when the attribute output gains a name neither set holds.
/// </summary>
internal static class RasterSubset
{
	/// <summary>
	/// The elements the drawer draws or reads. <c>svg</c> is drawn as the root only. <c>clipPath</c>, the gradients and
	/// <c>stop</c> are read where an element names them, and are not drawn in <c>defs</c> or anywhere else.
	/// </summary>
	public static readonly FrozenSet<string> DrawnElements = FrozenSet.Create(
		StringComparer.Ordinal,
		"svg", "g", "defs", "rect", "circle", "ellipse", "polygon", "polyline", "line", "path", "text", "tspan", "clipPath", "linearGradient", "radialGradient",
		"stop");

	/// <summary>
	/// The elements the drawer skips: <c>title</c> and <c>desc</c>, which hold text for assistive technology, and
	/// <c>mask</c>, which nothing in the attribute output applies, because its <c>mask</c> attribute is outside it.
	/// </summary>
	public static readonly FrozenSet<string> NotDrawnElements = FrozenSet.Create(StringComparer.Ordinal, "title", "desc", "mask");

	/// <summary>The attributes the drawer reads.</summary>
	public static readonly FrozenSet<string> DrawnAttributes = FrozenSet.Create(
		StringComparer.Ordinal,
		"id", "transform", "viewBox", "width", "height", "x", "y", "cx", "cy", "r", "rx", "ry", "x1", "y1", "x2", "y2", "points", "d", "fill", "stroke",
		"stroke-width", "stroke-dasharray", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit", "stroke-opacity", "fill-opacity", "fill-rule",
		"opacity", "font-family", "font-size", "font-weight", "text-anchor", "text-decoration", "dx", "dy", "offset", "stop-color", "stop-opacity",
		"gradientUnits", "display", "visibility", "clip-path");

	/// <summary>
	/// The attributes the drawer does not read: <c>class</c>, <c>role</c> and <c>name</c>, which draw nothing in the attribute output,
	/// and <c>preserveAspectRatio</c>, which changes nothing because the PNG has its viewBox's proportions.
	/// </summary>
	public static readonly FrozenSet<string> NotDrawnAttributes = FrozenSet.Create(StringComparer.Ordinal, "class", "role", "name", "preserveAspectRatio");
}
