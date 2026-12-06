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
}

/// <summary>A <c>rect</c> with its <c>fill</c> attribute, or <c>null</c> for none.</summary>
internal readonly record struct CynefinRect(double X, double Y, double Width, double Height, string? Fill);

/// <summary>The confusion ellipse at <see cref="X"/> and <see cref="Y"/>, with its <c>fill</c> attribute, or <c>null</c> for none.</summary>
internal readonly record struct CynefinEllipse(double X, double Y, double RadiusX, double RadiusY, string? Fill);

/// <summary>A <c>text</c> centred on <see cref="X"/> and <see cref="Y"/>.</summary>
internal readonly record struct CynefinText(string Text, double X, double Y);

/// <summary>
/// An item's badge: a <c>g</c> moved to <see cref="X"/> and <see cref="Y"/>, with a <c>rect</c> <see cref="Width"/>
/// wide and its text centred in it.
/// </summary>
/// <param name="Text">The text as the SVG shows it.</param>
/// <param name="Overflow">Whether the badge is the <c>+N more</c> of confusion's items past the third.</param>
internal sealed record CynefinItemDrawing(CynefinDomain Domain, string Text, double X, double Y, double Width, string? Fill, bool Overflow);

/// <summary>A transition's <c>path.cynefinArrowLine</c>, a quadratic curve, and its label, or <c>null</c>.</summary>
internal sealed record CynefinArrow(
	CynefinDomain From,
	CynefinDomain To,
	double X1,
	double Y1,
	double ControlX,
	double ControlY,
	double X2,
	double Y2,
	string? Label);
