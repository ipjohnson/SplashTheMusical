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

	/// <summary>The sankey in the enhanced layout, or <c>null</c> in mermaid.js's. The other parts are empty with it.</summary>
	internal SankeyLaneDrawing? Enhanced { get; init; }
}

/// <summary>A <c>g.node</c> and its <c>rect</c>, from d3-sankey's <c>x0</c>, <c>y0</c>, <c>x1</c> and <c>y1</c>.</summary>
internal sealed class SankeyNodeDrawing(string id, string elementId, double x0, double y0, double x1, double y1, string? fill)
{
	/// <summary>The node's id in the db, which is the label's text.</summary>
	public string Id { get; } = id;

	/// <summary>The group's <c>id</c>.</summary>
	public string ElementId { get; } = elementId;

	public double X0 { get; } = x0;

	public double Y0 { get; } = y0;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	/// <summary>The rect's colour, or <c>null</c> when the configured colour is not a paint the writer accepts.</summary>
	public string? Fill { get; } = fill;
}

/// <summary>A label's <c>text</c>: its content, its <c>x</c> and <c>y</c> before the <c>dy</c>, its anchor and the box Chromium gives it.</summary>
internal sealed class SankeyLabelDrawing(string text, double x, double y, bool anchorEnd, SankeyBox box)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public bool AnchorEnd { get; } = anchorEnd;

	public SankeyBox Box { get; } = box;
}

/// <summary>A <c>g.link</c>: the gradient when <c>linkColor</c> is <c>gradient</c>, and the path.</summary>
internal sealed class SankeyLinkDrawing(
	string source,
	string target,
	string? gradientId,
	double gradientX1,
	double gradientX2,
	string? startColor,
	string? endColor,
	string path,
	string? stroke,
	double strokeWidth,
	SankeyBox box)
{
	public string Source { get; } = source;

	public string Target { get; } = target;

	/// <summary>The <c>linearGradient</c>'s <c>id</c>, or <c>null</c> when the link has none.</summary>
	public string? GradientId { get; } = gradientId;

	/// <summary>The gradient's <c>x1</c>, the source's right side.</summary>
	public double GradientX1 { get; } = gradientX1;

	/// <summary>The gradient's <c>x2</c>, the target's left side.</summary>
	public double GradientX2 { get; } = gradientX2;

	/// <summary>The first stop's colour, or <c>null</c> when it is not a paint the writer accepts.</summary>
	public string? StartColor { get; } = startColor;

	/// <summary>The last stop's colour, or <c>null</c> when it is not a paint the writer accepts.</summary>
	public string? EndColor { get; } = endColor;

	/// <summary>The <c>d</c> of <c>sankeyLinkHorizontal</c>.</summary>
	public string Path { get; } = path;

	/// <summary>The path's <c>stroke</c>, or <c>null</c> when it is not a paint the writer accepts.</summary>
	public string? Stroke { get; } = stroke;

	public double StrokeWidth { get; } = strokeWidth;

	/// <summary>The box of the path's geometry, without its stroke.</summary>
	public SankeyBox Box { get; } = box;
}

/// <summary>A box in the viewBox's space.</summary>
internal readonly struct SankeyBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}
