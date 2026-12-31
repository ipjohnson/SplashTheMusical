using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Icons;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// The layout of an architecture diagram: the edges, services, junctions and groups as <c>architectureRenderer.ts</c>
/// draws them, in its order, and the view box <c>setupGraphViewbox</c> gives the diagram.
/// </summary>
public sealed class ArchitectureLayout : DiagramLayout
{
	internal ArchitectureLayout(
		double width,
		double? height,
		SvgViewBox viewBox,
		IReadOnlyList<ArchitectureEdgeDrawing> edges,
		IReadOnlyList<ArchitectureServiceDrawing> services,
		IReadOnlyList<ArchitectureJunctionDrawing> junctions,
		IReadOnlyList<ArchitectureGroupDrawing> groups,
		double fontSize)
		: base(width, height)
	{
		ViewBox = viewBox;
		Edges = edges;
		Services = services;
		Junctions = junctions;
		Groups = groups;
		FontSize = fontSize;
	}

	internal IReadOnlyList<ArchitectureEdgeDrawing> Edges { get; }

	internal IReadOnlyList<ArchitectureServiceDrawing> Services { get; }

	internal IReadOnlyList<ArchitectureJunctionDrawing> Junctions { get; }

	internal IReadOnlyList<ArchitectureGroupDrawing> Groups { get; }

	/// <summary>The font size of the labels, the theme's.</summary>
	internal double FontSize { get; }
}

/// <summary>A box in the diagram's coordinates.</summary>
internal readonly struct ArchitectureBox(double x, double y, double width, double height)
{
	public double X { get; init; } = x;

	public double Y { get; init; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double Right => X + Width;

	public double Bottom => Y + Height;

	public static ArchitectureBox FromEdges(double x1, double y1, double x2, double y2) => new(x1, y1, x2 - x1, y2 - y1);

	public ArchitectureBox Union(ArchitectureBox other) =>
		FromEdges(Math.Min(X, other.X), Math.Min(Y, other.Y), Math.Max(Right, other.Right), Math.Max(Bottom, other.Bottom));
}

/// <summary>
/// A label <c>createText</c> writes as SVG text: its lines, the <c>transform</c> of its <c>g</c>, its
/// <c>dominant-baseline</c> and <c>text-anchor</c>, and the box it draws in the diagram's coordinates.
/// </summary>
internal sealed class ArchitectureLabel(FlowchartLabelBox text, string transform, string baseline, string anchor, ArchitectureBox box)
{
	public FlowchartLabelBox Text { get; } = text;

	public string Transform { get; } = transform;

	public string Baseline { get; } = baseline;

	public string Anchor { get; } = anchor;

	public ArchitectureBox Box { get; } = box;
}

/// <summary>An arrowhead: the points of its polygon, its translate and the size of its square.</summary>
internal readonly struct ArchitectureArrow(string points, double x, double y, double size)
{
	public string Points { get; } = points;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Size { get; } = size;
}

/// <summary>A point of an edge's path.</summary>
internal readonly struct ArchitecturePoint(double x, double y)
{
	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>An edge: its path's three points, its arrowheads and its label.</summary>
internal sealed class ArchitectureEdgeDrawing(
	string source,
	string target,
	ArchitecturePoint start,
	ArchitecturePoint middle,
	ArchitecturePoint end,
	ArchitectureArrow? sourceArrow,
	ArchitectureArrow? targetArrow,
	ArchitectureLabel? label)
{
	public string Source { get; } = source;

	public string Target { get; } = target;

	public ArchitecturePoint Start { get; } = start;

	public ArchitecturePoint Middle { get; } = middle;

	public ArchitecturePoint End { get; } = end;

	public ArchitectureArrow? SourceArrow { get; } = sourceArrow;

	public ArchitectureArrow? TargetArrow { get; } = targetArrow;

	public ArchitectureLabel? Label { get; } = label;

	/// <summary>The box of the path's points, which is what <c>getBBox</c> gives a path of lines.</summary>
	public ArchitectureBox Box =>
		ArchitectureBox.FromEdges(
			Math.Min(Start.X, Math.Min(Middle.X, End.X)),
			Math.Min(Start.Y, Math.Min(Middle.Y, End.Y)),
			Math.Max(Start.X, Math.Max(Middle.X, End.X)),
			Math.Max(Start.Y, Math.Max(Middle.Y, End.Y)));
}

/// <summary>
/// A service at the translate <see cref="X"/>, <see cref="Y"/>, which is the centre fcose gives it, so its icon is drawn
/// down and right of that centre as mermaid.js draws it. It draws an icon, a blank icon with
/// <see cref="IconText"/>, or with neither the rounded square of <c>node-bkg</c>.
/// </summary>
internal sealed class ArchitectureServiceDrawing(
	string id,
	double x,
	double y,
	double iconSize,
	MermaidIcon? icon,
	ArchitectureIconText? iconText,
	ArchitectureLabel? title,
	ArchitectureBox box)
{
	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double IconSize { get; } = iconSize;

	public MermaidIcon? Icon { get; } = icon;

	public ArchitectureIconText? IconText { get; } = iconText;

	public ArchitectureLabel? Title { get; } = title;

	public ArchitectureBox Box { get; } = box;
}

/// <summary>
/// The text a service draws in place of an icon: its lines, each centred on <see cref="CenterX"/>, at most as many as
/// fit, as the <c>node-icon-text</c> HTML of mermaid.js shows them.
/// </summary>
internal sealed class ArchitectureIconText(IReadOnlyList<string> lines, double centerX, double firstBaseline, double lineHeight, double fontSize)
{
	public IReadOnlyList<string> Lines { get; } = lines;

	public double CenterX { get; } = centerX;

	public double FirstBaseline { get; } = firstBaseline;

	public double LineHeight { get; } = lineHeight;

	public double FontSize { get; } = fontSize;
}

/// <summary>A junction: the empty square of its <c>rect</c> at the centre fcose gives it.</summary>
internal sealed class ArchitectureJunctionDrawing(string id, double x, double y, double size)
{
	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Size { get; } = size;

	public ArchitectureBox Box => new(X, Y, Size, Size);
}

/// <summary>A group: its dashed rectangle, its icon at <see cref="IconX"/>, <see cref="IconY"/> and its title.</summary>
internal sealed class ArchitectureGroupDrawing(
	string id,
	ArchitectureBox box,
	MermaidIcon? icon,
	double iconX,
	double iconY,
	double iconSize,
	ArchitectureLabel? title)
{
	public string Id { get; } = id;

	public ArchitectureBox Box { get; } = box;

	public MermaidIcon? Icon { get; } = icon;

	public double IconX { get; } = iconX;

	public double IconY { get; } = iconY;

	public double IconSize { get; } = iconSize;

	public ArchitectureLabel? Title { get; } = title;
}
