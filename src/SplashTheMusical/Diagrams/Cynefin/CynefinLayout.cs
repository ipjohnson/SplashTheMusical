using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// The layout of a Cynefin diagram, as <c>draw</c> in <c>cynefinRenderer.ts</c> places it: the four quadrants, the
/// boundaries, the confusion ellipse, the domain labels and descriptions, the item badges, the transition arrows and
/// the title, in a group moved by the padding, in a viewBox as large as the diagram and its padding.
/// </summary>
public sealed class CynefinLayout : DiagramLayout
{
	internal CynefinLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The padding the root group is moved by.</summary>
	internal double Padding { get; init; }

	/// <summary>The accessibility title <c>draw</c> writes again as a <c>title</c> without an id, or <c>null</c>.</summary>
	internal string? AccessibilityTitle { get; init; }

	/// <summary>The accessibility description <c>draw</c> writes again as a <c>desc</c> without an id, or <c>null</c>.</summary>
	internal string? AccessibilityDescription { get; init; }

	/// <summary>The <c>rect.cynefinDomain</c> of each quadrant: complex, complicated, chaotic and clear.</summary>
	internal IReadOnlyList<CynefinRect> Quadrants { get; init; } = [];

	/// <summary>The two <c>path.cynefinBoundary</c>: the fold down the middle, then the boundary across it.</summary>
	internal IReadOnlyList<CynefinCurve> Boundaries { get; init; } = [];

	/// <summary>The <c>path.cynefinCliff</c>.</summary>
	internal CynefinCurve Cliff { get; init; }

	/// <summary>The <c>path.cynefinConfusion</c> ellipse.</summary>
	internal CynefinEllipse Confusion { get; init; }

	/// <summary>The <c>text.cynefinDomainLabel</c> of each quadrant, then of confusion.</summary>
	internal IReadOnlyList<CynefinText> DomainLabels { get; init; } = [];

	/// <summary>The <c>text.cynefinSubtitle</c>s, empty when <c>showDomainDescriptions</c> is off.</summary>
	internal IReadOnlyList<CynefinText> Subtitles { get; init; } = [];

	/// <summary>Each item's badge, a <c>g</c> of <c>.cynefin-items</c>, in drawing order.</summary>
	internal IReadOnlyList<CynefinItemDrawing> Items { get; init; } = [];

	/// <summary>The transitions' arrows, in the db's order.</summary>
	internal IReadOnlyList<CynefinArrow> Arrows { get; init; } = [];

	/// <summary>The id of the arrowhead's <c>marker</c>.</summary>
	internal string MarkerId { get; init; } = "";

	/// <summary>The <c>text.cynefinTitle</c>, or <c>null</c> when the diagram has no title.</summary>
	internal CynefinText? Title { get; init; }

	/// <summary>The font size of <c>.cynefinDomainLabel</c> in pixels.</summary>
	internal double DomainFontSize { get; init; }

	/// <summary>The font size of <c>.cynefinItemText</c> in pixels.</summary>
	internal double ItemFontSize { get; init; }

	/// <summary>The font size of <c>.cynefinSubtitle</c> and <c>.cynefinArrowLabel</c> in pixels.</summary>
	internal double LabelFontSize { get; init; }

	/// <summary>The font size of <c>.cynefinTitle</c> in pixels.</summary>
	internal double TitleFontSize { get; init; }

	/// <summary>The font family of the text, from the theme.</summary>
	internal string FontFamily { get; init; } = "";

	/// <summary>
	/// The box of each domain's label and descriptions in the group, by its <see cref="CynefinAnimation"/> id, which the
	/// domain's ring and scale are about.
	/// </summary>
	internal IReadOnlyDictionary<string, Rendering.Shapes.ShapeBounds> DomainExtents { get; init; } = new Dictionary<string, Rendering.Shapes.ShapeBounds>(StringComparer.Ordinal);
}

/// <summary>A <c>rect</c> with its <c>fill</c> attribute, or <c>null</c> for none.</summary>
internal readonly struct CynefinRect(double x, double y, double width, double height, string? fill)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string? Fill { get; } = fill;
}

/// <summary>The confusion ellipse at <see cref="X"/> and <see cref="Y"/>, with its <c>fill</c> attribute, or <c>null</c> for none.</summary>
internal readonly struct CynefinEllipse(double x, double y, double radiusX, double radiusY, string? fill)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double RadiusX { get; } = radiusX;

	public double RadiusY { get; } = radiusY;

	public string? Fill { get; } = fill;
}

/// <summary>A <c>text</c> centred on <see cref="X"/> and <see cref="Y"/>.</summary>
internal readonly struct CynefinText(string text, double x, double y, string? owner = null)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	/// <summary>The <see cref="CynefinAnimation"/> id of the domain a label or a description belongs to, or <c>null</c>.</summary>
	public string? Owner { get; } = owner;
}

/// <summary>
/// An item's badge: a <c>g</c> moved to <see cref="X"/> and <see cref="Y"/>, with a <c>rect</c> <see cref="Width"/>
/// wide and its text centred in it.
/// </summary>
internal sealed class CynefinItemDrawing(CynefinDomain domain, string text, double x, double y, double width, string? fill, bool overflow)
{
	public CynefinDomain Domain { get; } = domain;

	/// <summary>The text as the SVG shows it.</summary>
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public string? Fill { get; } = fill;

	/// <summary>Whether the badge is the <c>+N more</c> of confusion's items past the third.</summary>
	public bool Overflow { get; } = overflow;

	/// <summary>The item's <see cref="CynefinAnimation"/> id.</summary>
	public string Owner { get; init; } = "";
}

/// <summary>A transition's <c>path.cynefinArrowLine</c>, a quadratic curve, and its label, or <c>null</c>.</summary>
internal sealed class CynefinArrow(
	CynefinDomain from,
	CynefinDomain to,
	double x1,
	double y1,
	double controlX,
	double controlY,
	double x2,
	double y2,
	string? label)
{
	public CynefinDomain From { get; } = from;

	public CynefinDomain To { get; } = to;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double ControlX { get; } = controlX;

	public double ControlY { get; } = controlY;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	public string? Label { get; } = label;

	/// <summary>The transition's <see cref="CynefinAnimation"/> id.</summary>
	public string Owner { get; init; } = "";
}
