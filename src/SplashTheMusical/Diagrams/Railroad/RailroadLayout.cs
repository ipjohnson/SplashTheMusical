using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// The layout of a railroad diagram, as <c>renderDiagram</c> in <c>railroadRenderer.ts</c> places it: a
/// <c>g.railroad-rule</c> per rule, one below the other, in a viewBox from the origin.
/// </summary>
public sealed class RailroadLayout : DiagramLayout
{
	internal RailroadLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The rules in the db's order.</summary>
	internal IReadOnlyList<RailroadRuleDrawing> Rules { get; init; } = [];

	/// <summary>The font of the texts, as the stylesheet sets it.</summary>
	internal Text.FontSpec Font { get; init; }

	/// <summary>The radius of the corners of the nonterminal and special boxes, from the look, or <c>null</c> for square corners.</summary>
	internal double? CornerRadius { get; init; }
}

/// <summary>
/// A rule as <c>renderRule</c> draws it: moved down by <see cref="Y"/>, its definition moved to
/// <see cref="DefinitionX"/> and <see cref="DefinitionY"/>, its name on the line at <see cref="BaselineY"/>, and the
/// start and end markers joined to the definition by a line each.
/// </summary>
internal sealed class RailroadRuleDrawing(
	string name,
	double y,
	double definitionX,
	double definitionY,
	double baselineY,
	double startX,
	double endX,
	double markerRadius,
	RailroadItem definition)
{
	/// <summary>The name followed by <c> =</c>, as the SVG shows it.</summary>
	public string Name { get; } = name;

	public double Y { get; } = y;

	public double DefinitionX { get; } = definitionX;

	public double DefinitionY { get; } = definitionY;

	public double BaselineY { get; } = baselineY;

	/// <summary>The centre of the start marker, the name's width and 20.</summary>
	public double StartX { get; } = startX;

	/// <summary>The centre of the end marker, 10 past the definition's right end.</summary>
	public double EndX { get; } = endX;

	public double MarkerRadius { get; } = markerRadius;

	public RailroadItem Definition { get; } = definition;

	/// <summary>The animation id of the rule, as <see cref="RailroadAnimation.Ids"/> gives it.</summary>
	public string Owner { get; set; } = "";
}

/// <summary>The <c>g</c> classes of <c>railroadRenderer.ts</c>, one per node type it draws.</summary>
internal enum RailroadItemKind
{
	Terminal,
	Nonterminal,
	Special,
	Sequence,
	Choice,
	Optional,
	Repetition,
}

/// <summary>
/// An expression as a <c>render*</c> method of <c>railroadRenderer.ts</c> draws it: a <c>g</c> of its kind's class,
/// moved to <see cref="X"/> and <see cref="Y"/> in its parent, with the dimensions the method returns. A terminal,
/// nonterminal or special is a box with <see cref="Text"/> centred in it. Any other kind holds its
/// <see cref="Children"/>, each followed by the <see cref="Paths"/> whose <see cref="RailroadPath.After"/> is its index.
/// </summary>
internal sealed class RailroadItem(RailroadItemKind kind, double width, double height, double up, double down)
{
	public RailroadItemKind Kind { get; } = kind;

	public double Width { get; } = width;

	public double Height { get; } = height;

	/// <summary>The height above the line the item is entered and left on.</summary>
	public double Up { get; } = up;

	/// <summary>The height below that line.</summary>
	public double Down { get; } = down;

	/// <summary>Whether the item is moved into place, which every item but a rule's definition is.</summary>
	public bool Placed { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public string Text { get; init; } = "";

	/// <summary>The animation id of a terminal, nonterminal or special box, as <see cref="RailroadAnimation.Ids"/> gives it.</summary>
	public string Owner { get; set; } = "";

	public IReadOnlyList<RailroadItem> Children { get; init; } = [];

	public IReadOnlyList<RailroadPath> Paths { get; init; } = [];
}

/// <summary>A <c>path.railroad-line</c>, written after the child at index <see cref="After"/>.</summary>
internal readonly struct RailroadPath(int after, RailroadPathData data)
{
	public int After { get; } = after;

	public RailroadPathData Data { get; } = data;
}

/// <summary>
/// The <c>d</c> of a line as <c>PathBuilder</c> writes it: each command followed by its numbers, separated by spaces.
/// <see cref="Commands"/> holds a letter per command: <c>M</c> and <c>L</c> take an x and a y, and <c>A</c> takes the
/// radii, the rotation, the large-arc and sweep flags as 0 or 1, and the end's x and y.
/// </summary>
internal readonly struct RailroadPathData(string commands, double[] values) : ISvgValue
{
	public string Commands { get; } = commands;

	public double[] Values { get; } = values;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		var at = 0;
		for (var i = 0; i < Commands.Length; i++)
		{
			if (i > 0)
			{
				text.Append(" ");
			}

			var command = Commands[i];
			text.Append(command == 'A' ? "A" : command == 'L' ? "L" : "M");
			var count = command == 'A' ? 7 : 2;
			for (var n = 0; n < count; n++)
			{
				text.Append(" ");
				text.Append(Values[at++]);
			}
		}

		written = text.Length;
		return !text.Overflowed;
	}
}
