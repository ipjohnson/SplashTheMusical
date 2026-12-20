using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// The layout of a pie chart, as <c>draw</c> in <c>pieRenderer.ts</c> places it: the slices, their percentages, the
/// title and the legend, in a group translated to the middle of the 450 by 450 chart.
/// </summary>
public sealed class PieLayout : DiagramLayout
{
	internal PieLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The <c>transform</c> of the group of the circle and the slices, or <c>null</c> when it has none.</summary>
	internal string? PieTransform { get; init; }

	/// <summary>The offset of the group of the circle and the slices from the outer group's origin.</summary>
	internal (double X, double Y) PieOffset { get; init; }

	/// <summary>The radius of the <c>pieOuterCircle</c>: the pie's radius and half the outer stroke's width.</summary>
	internal double OuterCircleRadius { get; init; }

	/// <summary>The slices <c>draw</c> keeps, in the order of the sections.</summary>
	internal IReadOnlyList<PieSliceDrawing> Slices { get; init; } = [];

	/// <summary>One entry per section, drawn or not, in the order of the sections.</summary>
	internal IReadOnlyList<PieLegendDrawing> Legend { get; init; } = [];

	/// <summary>
	/// The unit direction from the legend towards the pie, which a legend entry moves along while its slice is moved out:
	/// left of a legend on the right or in the centre, right of one on the left, down from one on top and up from one below.
	/// </summary>
	internal (double X, double Y) LegendNudge { get; init; } = (-1, 0);

	/// <summary>The text of the title element, which is empty when the diagram has no title.</summary>
	internal string Title { get; init; } = "";

	/// <summary>The box of the title's text in the viewBox's space, or <c>null</c> when it has no text.</summary>
	internal PieBox? TitleBox { get; init; }
}

/// <summary>A box in the viewBox's space.</summary>
internal readonly record struct PieBox(double X, double Y, double Width, double Height);

/// <summary>A <c>path.pieCircle</c> and its percentage <c>text.slice</c>.</summary>
/// <param name="Path">The <c>d</c> of the arc.</param>
/// <param name="Fill">The slice's colour, or <c>null</c> when the theme's colour is not a paint the writer accepts.</param>
/// <param name="ClassName">The <c>class</c>: <c>pieCircle</c>, with <c>highlighted</c> or <c>highlightedOnHover</c>.</param>
/// <param name="Highlighted">Whether <c>highlightSlice</c> names the slice, which mermaid.js's stylesheet scales by 1.05.</param>
/// <param name="Percent">The text of the percentage.</param>
/// <param name="LabelTransform">The <c>transform</c> of the percentage, the centroid of the label arc.</param>
/// <param name="Box">The box of the slice's shape, scaled when it is highlighted.</param>
internal sealed record PieSliceDrawing(string Label, string Path, string? Fill, string ClassName, bool Highlighted, string Percent, string LabelTransform, PieBox Box)
{
	/// <summary>The unit direction from the centre through the middle of the arc, which a highlight pulls the slice out along.</summary>
	public PieBisector Bisector { get; init; }
}

/// <summary>The unit direction from the centre through the middle of a slice's arc.</summary>
internal readonly record struct PieBisector(double X, double Y);

/// <summary>A <c>g.legend</c>: the swatch and the label, with the value when the source has <c>showData</c>.</summary>
/// <param name="Color">The swatch's colour, or <c>null</c> when the theme's colour is not a paint the writer accepts.</param>
/// <param name="Transform">The group's <c>transform</c>.</param>
/// <param name="Box">The box of the swatch and the text.</param>
internal sealed record PieLegendDrawing(string Label, string Text, string? Color, string Transform, PieBox Box)
{
	/// <summary>The index of the entry's slice in <see cref="PieLayout.Slices"/>, or <c>null</c> when the chart draws no slice of it.</summary>
	public int? Slice { get; init; }
}
