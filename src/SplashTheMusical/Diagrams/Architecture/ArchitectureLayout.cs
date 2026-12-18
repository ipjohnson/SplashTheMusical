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
internal readonly record struct ArchitectureBox(double X, double Y, double Width, double Height)
{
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
internal sealed record ArchitectureLabel(FlowchartLabelBox Text, string Transform, string Baseline, string Anchor, ArchitectureBox Box);

/// <summary>An arrowhead: the points of its polygon, its translate and the size of its square.</summary>
internal readonly record struct ArchitectureArrow(string Points, double X, double Y, double Size);

/// <summary>A point of an edge's path.</summary>
internal readonly record struct ArchitecturePoint(double X, double Y);

/// <summary>An edge: its path's three points, its arrowheads and its label.</summary>
internal sealed record ArchitectureEdgeDrawing(
	string Source,
	string Target,
	ArchitecturePoint Start,
	ArchitecturePoint Middle,
	ArchitecturePoint End,
	ArchitectureArrow? SourceArrow,
	ArchitectureArrow? TargetArrow,
	ArchitectureLabel? Label)
{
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
internal sealed record ArchitectureServiceDrawing(
	string Id,
	double X,
	double Y,
	double IconSize,
	MermaidIcon? Icon,
	ArchitectureIconText? IconText,
	ArchitectureLabel? Title,
	ArchitectureBox Box);

/// <summary>
/// The text a service draws in place of an icon: its lines, each centred on <see cref="CenterX"/>, at most as many as
/// fit, as the <c>node-icon-text</c> HTML of mermaid.js shows them.
/// </summary>
internal sealed record ArchitectureIconText(IReadOnlyList<string> Lines, double CenterX, double FirstBaseline, double LineHeight, double FontSize);

/// <summary>A junction: the empty square of its <c>rect</c> at the centre fcose gives it.</summary>
internal sealed record ArchitectureJunctionDrawing(string Id, double X, double Y, double Size)
{
	public ArchitectureBox Box => new(X, Y, Size, Size);
}

/// <summary>A group: its dashed rectangle, its icon at <see cref="IconX"/>, <see cref="IconY"/> and its title.</summary>
internal sealed record ArchitectureGroupDrawing(
	string Id,
	ArchitectureBox Box,
	MermaidIcon? Icon,
	double IconX,
	double IconY,
	double IconSize,
	ArchitectureLabel? Title);
