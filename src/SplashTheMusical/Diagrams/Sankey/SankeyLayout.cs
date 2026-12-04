namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The layout of a sankey diagram, as <c>draw</c> in <c>sankeyRenderer.ts</c> places it from d3-sankey's layout: the
/// nodes, their labels and the links, in the db's orders.
/// </summary>
public sealed class SankeyLayout : DiagramLayout
{
	internal SankeyLayout(double width, double? height)
		: base(width, height) { }

	internal IReadOnlyList<SankeyNodeDrawing> Nodes { get; init; } = [];

	/// <summary>One label per node, in the order of the nodes.</summary>
	internal IReadOnlyList<SankeyLabelDrawing> Labels { get; init; } = [];

	/// <summary>Whether <c>labelStyle</c> is <c>outlined</c>, which draws each label twice, an outline under the text.</summary>
	internal bool Outlined { get; init; }

	/// <summary>The <c>dy</c> of every label: <c>0em</c> with the values shown and <c>0.35em</c> without.</summary>
	internal string LabelDy { get; init; } = "0.35em";

	internal IReadOnlyList<SankeyLinkDrawing> Links { get; init; } = [];
}

/// <summary>A <c>g.node</c> and its <c>rect</c>, from d3-sankey's <c>x0</c>, <c>y0</c>, <c>x1</c> and <c>y1</c>.</summary>
/// <param name="Id">The node's id in the db, which is the label's text.</param>
/// <param name="ElementId">The group's <c>id</c>.</param>
/// <param name="Fill">The rect's colour, or <c>null</c> when the configured colour is not a paint the writer accepts.</param>
internal sealed record SankeyNodeDrawing(string Id, string ElementId, double X0, double Y0, double X1, double Y1, string? Fill);

/// <summary>A label's <c>text</c>: its content, its <c>x</c> and <c>y</c> before the <c>dy</c>, its anchor and the box Chromium gives it.</summary>
internal sealed record SankeyLabelDrawing(string Text, double X, double Y, bool AnchorEnd, SankeyBox Box);

/// <summary>A <c>g.link</c>: the gradient when <c>linkColor</c> is <c>gradient</c>, and the path.</summary>
/// <param name="GradientId">The <c>linearGradient</c>'s <c>id</c>, or <c>null</c> when the link has none.</param>
/// <param name="GradientX1">The gradient's <c>x1</c>, the source's right side.</param>
/// <param name="GradientX2">The gradient's <c>x2</c>, the target's left side.</param>
/// <param name="StartColor">The first stop's colour, or <c>null</c> when it is not a paint the writer accepts.</param>
/// <param name="EndColor">The last stop's colour, or <c>null</c> when it is not a paint the writer accepts.</param>
/// <param name="Path">The <c>d</c> of <c>sankeyLinkHorizontal</c>.</param>
/// <param name="Stroke">The path's <c>stroke</c>, or <c>null</c> when it is not a paint the writer accepts.</param>
/// <param name="Box">The box of the path's geometry, without its stroke.</param>
internal sealed record SankeyLinkDrawing(
	string Source,
	string Target,
	string? GradientId,
	double GradientX1,
	double GradientX2,
	string? StartColor,
	string? EndColor,
	string Path,
	string? Stroke,
	double StrokeWidth,
	SankeyBox Box);

/// <summary>A box in the viewBox's space.</summary>
internal readonly record struct SankeyBox(double X, double Y, double Width, double Height);
