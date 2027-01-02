using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>A sankey in the enhanced layout. Every place is on the canvas.</summary>
internal sealed class SankeyLaneDrawing(FrameLayout frame, string text, string quiet)
{
	public FrameLayout Frame { get; } = frame;

	/// <summary>The colour of the names.</summary>
	public string Text { get; } = text;

	/// <summary>The colour of the values.</summary>
	public string Quiet { get; } = quiet;

	/// <summary>The flows in the order they are drawn, the largest first.</summary>
	public List<SankeyFlow> Flows { get; } = [];

	/// <summary>The bar of each node, in the order of the nodes.</summary>
	public List<SankeyBar> Bars { get; } = [];

	/// <summary>The name of each node that has a text, in the order of the nodes.</summary>
	public List<SankeyName> Names { get; } = [];
}

/// <summary>The bar of a node.</summary>
/// <param name="id">The node's id in the db.</param>
internal sealed class SankeyBar(string id, ShapeBounds box, string color)
{
	public string Id { get; } = id;

	public ShapeBounds Box { get; } = box;

	public string Color { get; } = color;
}

/// <summary>A flow from its source's bar to its target's, with a part between each two columns.</summary>
/// <param name="id">The id of <see cref="SankeyAnimation.LinkId"/>.</param>
internal sealed class SankeyFlow(string id, double width, string color, double opacity)
{
	public string Id { get; } = id;

	/// <summary>The height of the flow where it is level.</summary>
	public double Width { get; } = width;

	public string Color { get; } = color;

	public double Opacity { get; } = opacity;

	/// <summary>The parts from left to right. The flow is level between two of them, where it goes through a column.</summary>
	public List<SankeyFlowPart> Parts { get; } = [];
}

/// <summary>The upper edge of a flow between two columns, a curve that is level at both ends.</summary>
internal readonly struct SankeyFlowPart(double x1, double y1, double x2, double y2)
{
	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	/// <summary>How far along the width the curve is at <paramref name="t"/>, from 0 to 1. Both its controls stand at the middle.</summary>
	public static double Across(double t) => t * (1.5 - (1.5 * t) + (t * t));

	/// <summary>How far along the height the curve is at <paramref name="t"/>, from 0 to 1.</summary>
	public static double Down(double t) => t * t * (3 - (2 * t));
}

/// <summary>The name of a node with its value.</summary>
/// <param name="node">The index of the node.</param>
internal sealed class SankeyName(int node, bool isLarge, List<SankeyNameLine> lines, SankeyNameSide side, double x, double top)
{
	public int Node { get; } = node;

	/// <summary>Whether the node is one of the large ones, whose names are bold.</summary>
	public bool IsLarge { get; } = isLarge;

	public List<SankeyNameLine> Lines { get; } = lines;

	public SankeyNameSide Side { get; } = side;

	/// <summary>Where each line starts, ends or has its middle, by <see cref="Side"/>.</summary>
	public double X { get; } = x;

	public double Top { get; } = top;

	public ShapeBounds Box
	{
		get
		{
			var width = 0.0;
			foreach (var line in Lines)
			{
				width = Math.Max(width, line.Width);
			}

			var left = Side switch { SankeyNameSide.Start => X, SankeyNameSide.Middle => X - (width / 2), _ => X - width };
			return new ShapeBounds(left, Top, left + width, Top + (Lines.Count * SankeyEnhancedLayoutStep.LineHeight));
		}
	}
}

/// <summary>The part of a name's line that stands at <see cref="SankeyName.X"/>.</summary>
internal enum SankeyNameSide
{
	Start,
	Middle,
	End,
}

/// <summary>A line of a name, with the value or a part of it after the words, or alone.</summary>
internal readonly struct SankeyNameLine(string words, string value, double width)
{
	public string Words { get; } = words;

	public string Value { get; } = value;

	public double Width { get; } = width;
}
