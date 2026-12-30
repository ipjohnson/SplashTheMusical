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
internal readonly struct PieBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>A <c>path.pieCircle</c> and its percentage <c>text.slice</c>.</summary>
internal sealed class PieSliceDrawing(string label, string path, string? fill, string className, bool highlighted, string percent, string labelTransform, PieBox box)
{
	public string Label { get; } = label;

	/// <summary>The <c>d</c> of the arc.</summary>
	public string Path { get; } = path;

	/// <summary>The slice's colour, or <c>null</c> when the theme's colour is not a paint the writer accepts.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The <c>class</c>: <c>pieCircle</c>, with <c>highlighted</c> or <c>highlightedOnHover</c>.</summary>
	public string ClassName { get; } = className;

	/// <summary>Whether <c>highlightSlice</c> names the slice, which mermaid.js's stylesheet scales by 1.05.</summary>
	public bool Highlighted { get; } = highlighted;

	/// <summary>The text of the percentage.</summary>
	public string Percent { get; } = percent;

	/// <summary>The <c>transform</c> of the percentage, the centroid of the label arc.</summary>
	public string LabelTransform { get; } = labelTransform;

	/// <summary>The box of the slice's shape, scaled when it is highlighted.</summary>
	public PieBox Box { get; } = box;

	/// <summary>The unit direction from the centre through the middle of the arc, which a highlight pulls the slice out along.</summary>
	public PieBisector Bisector { get; init; }
}

/// <summary>The unit direction from the centre through the middle of a slice's arc.</summary>
internal readonly struct PieBisector(double x, double y)
{
	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>A <c>g.legend</c>: the swatch and the label, with the value when the source has <c>showData</c>.</summary>
internal sealed class PieLegendDrawing(string label, string text, string? color, string transform, PieBox box)
{
	public string Label { get; } = label;

	public string Text { get; } = text;

	/// <summary>The swatch's colour, or <c>null</c> when the theme's colour is not a paint the writer accepts.</summary>
	public string? Color { get; } = color;

	/// <summary>The group's <c>transform</c>.</summary>
	public string Transform { get; } = transform;

	/// <summary>The box of the swatch and the text.</summary>
	public PieBox Box { get; } = box;

	/// <summary>The index of the entry's slice in <see cref="PieLayout.Slices"/>, or <c>null</c> when the chart draws no slice of it.</summary>
	public int? Slice { get; init; }
}
