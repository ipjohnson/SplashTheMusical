using SplashTheMusical.Layout.Venn;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// The layout of a Venn diagram, as <c>draw</c> in <c>vennRenderer.ts</c> places it: the title, then a group moved
/// down by the title's height that holds an area per subset venn.js draws and the text nodes, in drawing order.
/// </summary>
public sealed class VennLayout : DiagramLayout
{
	internal VennLayout(double width, double? height, SvgViewBox viewBox, IReadOnlyList<CssRule> elementRules)
		: base(width, height)
	{
		ViewBox = viewBox;
		ElementRules = elementRules;
	}

	/// <summary>The title, or <c>null</c> when the diagram has none.</summary>
	internal VennTitleDrawing? Title { get; init; }

	/// <summary>How far the group of the areas and the text nodes is moved down: the title's height.</summary>
	internal double OffsetY { get; init; }

	/// <summary>The <c>g.venn-area</c> of each subset venn.js's chart draws, in the order it is given them.</summary>
	internal IReadOnlyList<VennAreaDrawing> Areas { get; init; } = [];

	/// <summary>Whether the diagram has text nodes, which mermaid.js draws a <c>g.venn-text-nodes</c> for.</summary>
	internal bool HasTextNodes { get; init; }

	/// <summary>The <c>g.venn-text-area</c> of each area that has text nodes, in the order the first of them comes.</summary>
	internal IReadOnlyList<VennTextAreaDrawing> TextAreas { get; init; } = [];

	/// <summary>
	/// The rules of the <c>style</c> attributes mermaid.js and venn.js write on the title, the areas' paths and texts and
	/// the text nodes, one <c>stm-style-N</c> class each.
	/// </summary>
	internal override IReadOnlyList<CssRule> ElementRules { get; }
}

/// <summary>The <c>text.venn-title</c>, centred at <see cref="X"/>, with the class of its <c>fill</c>.</summary>
internal sealed record VennTitleDrawing(string Text, double X, double Y, string FontSize, string? StyleClass);

/// <summary>
/// A <c>g.venn-area</c>: the outline of the area where the circles of <see cref="Sets"/> overlap, and its label.
/// </summary>
/// <param name="Sets">The sets, sorted, as the db keeps them.</param>
/// <param name="ClassName">The group's <c>class</c>: <c>venn-area venn-circle venn-set-N</c> or <c>venn-area venn-intersection</c>.</param>
/// <param name="Path">The outline, venn.js's <c>intersectionAreaPath</c> of the chart's circles.</param>
/// <param name="Label">The text of the label's <c>tspan</c>, which is empty for an intersection without a label.</param>
/// <param name="LabelX">The label's <c>x</c>, the text centre rounded down.</param>
/// <param name="LabelY">The label's <c>y</c>, the text centre rounded down.</param>
internal sealed record VennAreaDrawing(
	IReadOnlyList<string> Sets,
	string ClassName,
	VennPath Path,
	string? PathStyleClass,
	string Label,
	double LabelX,
	double LabelY,
	string? LabelStyleClass)
{
	/// <summary>The roughjs drawable written in place of the path in the <c>handDrawn</c> look, or null.</summary>
	public Layout.Rough.RoughDrawable? Rough { get; init; }

	/// <summary>A set's fill, which a lit overlap's region takes again, or <c>null</c> for an intersection.</summary>
	public string? Fill { get; init; }

	/// <summary>A set's <c>fill-opacity</c>, as its style gives it.</summary>
	public string? FillOpacity { get; init; }
}

/// <summary>A <c>g.venn-text-area</c>: the text nodes of one area, with the debug circle when <c>useDebugLayout</c> is on.</summary>
internal sealed record VennTextAreaDrawing(string FontSize, VennDebugCircle? Debug, IReadOnlyList<VennTextNodeDrawing> Nodes)
{
	/// <summary>The sets of the area, sorted, as <see cref="VennAreaDrawing.Sets"/> gives them.</summary>
	public IReadOnlyList<string> Sets { get; init; } = [];
}

/// <summary>The circle <c>useDebugLayout</c> draws around the room for an area's text nodes.</summary>
internal sealed record VennDebugCircle(double X, double Y, double Radius, double Scale);

/// <summary>
/// A text node: the box of its <c>foreignObject</c>, drawn as SVG text centred in the box, a <c>tspan</c> per line.
/// </summary>
/// <param name="Lines">Each line and its baseline.</param>
/// <param name="Debug">The cell <c>useDebugLayout</c> draws, or <c>null</c>.</param>
internal sealed record VennTextNodeDrawing(
	double X,
	double Y,
	double Width,
	double Height,
	IReadOnlyList<(string Text, double Baseline)> Lines,
	string? StyleClass,
	VennDebugCell? Debug);

/// <summary>A grid cell <c>useDebugLayout</c> draws.</summary>
internal sealed record VennDebugCell(double X, double Y, double Width, double Height, double Scale);

/// <summary>
/// venn.js's <c>arcsToPath</c> without rounding: <c>M 0 0</c> without arcs, the circle for one arc, and otherwise a
/// move to the first arc's end and an <c>A</c> per arc. venn.js puts a newline before each command, which draws the
/// same and is left out.
/// </summary>
/// <remarks>
/// venn.js's <c>circlePath</c> draws a circle as two relative half arcs. Rounded to fewer decimals, as the compact
/// output writes them, a half arc's radius and chord no longer agree and its centre moves off the chord, so STM draws
/// the same circle as four absolute quarter arcs, whose shape rounding does not change.
/// </remarks>
internal readonly struct VennPath(IReadOnlyList<VennArc> arcs) : ISvgValue
{
	public IReadOnlyList<VennArc> Arcs { get; } = arcs;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		if (Arcs.Count == 0)
		{
			text.Append("M 0 0");
		}
		else if (Arcs.Count == 1)
		{
			var circle = Arcs[0].Circle;
			var (x, y, r) = (circle.X, circle.Y, circle.Radius);
			text.Append("M ");
			Point(ref text, x - r, y);
			QuarterArc(ref text, r, x, y + r);
			QuarterArc(ref text, r, x + r, y);
			QuarterArc(ref text, r, x, y - r);
			QuarterArc(ref text, r, x - r, y);
		}
		else
		{
			text.Append("M ");
			text.Append(Arcs[0].P2X);
			text.Append(" ");
			text.Append(Arcs[0].P2Y);
			foreach (var arc in Arcs)
			{
				text.Append(" A ");
				Radii(ref text, arc.Circle.Radius);
				text.Append(arc.Large ? " 0 1 " : " 0 0 ");
				text.Append(arc.Sweep ? "1 " : "0 ");
				text.Append(arc.P1X);
				text.Append(" ");
				text.Append(arc.P1Y);
			}
		}

		written = text.Length;
		return !text.Overflowed;
	}

	public override string ToString() => SvgText.Format(this);

	private static void QuarterArc(ref SvgText text, double r, double x, double y)
	{
		text.Append(" A ");
		Radii(ref text, r);
		text.Append(" 0 0 0 ");
		Point(ref text, x, y);
	}

	private static void Point(ref SvgText text, double x, double y)
	{
		text.Append(x);
		text.Append(" ");
		text.Append(y);
	}

	private static void Radii(ref SvgText text, double r)
	{
		text.Append(r);
		text.Append(" ");
		text.Append(r);
	}
}
