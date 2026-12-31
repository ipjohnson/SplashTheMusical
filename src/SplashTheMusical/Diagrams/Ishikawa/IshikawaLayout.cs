namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The layout of an Ishikawa diagram, as <c>draw</c> in <c>ishikawaRenderer.ts</c> places it: the spine, the head at its
/// right end, and a pair of branches for each two causes, the first above the spine and the second below it.
/// </summary>
public sealed class IshikawaLayout : DiagramLayout
{
	internal IshikawaLayout(double width, double? height)
		: base(width, height)
	{
	}

	private Dictionary<IshikawaNode, string>? _ids;

	/// <summary>The drawing, or <c>null</c> when the diagram has no root, which <c>draw</c> leaves empty.</summary>
	internal IshikawaDrawing? Drawing { get; init; }

	/// <summary>The effect, whose tree <see cref="IdOf"/> names.</summary>
	internal IshikawaNode? Root { get; init; }

	/// <summary>
	/// The animation id of a node of the drawing, as <see cref="IshikawaAnimation.Ids(IshikawaNode)"/> gives it. The ids are worked
	/// out on first use, because a cause's id holds the text of every cause above it and a still render uses none.
	/// </summary>
	internal string IdOf(IshikawaNode node) =>
		LazyInitializer.EnsureInitialized(ref _ids, () => IshikawaAnimation.Ids(Root!))[node];
}

/// <summary>The <c>g.ishikawa</c> of a diagram with a root.</summary>
internal sealed class IshikawaDrawing(string markerId, IshikawaLine spine, IshikawaHead head, IReadOnlyList<IshikawaPair> pairs)
{
	/// <summary>The id of the arrowhead marker every branch and bone starts with.</summary>
	public string MarkerId { get; } = markerId;

	/// <summary>The <c>line.ishikawa-spine</c>, from the left of the branches to the head.</summary>
	public IshikawaLine Spine { get; } = spine;

	public IshikawaHead Head { get; } = head;

	/// <summary>The <c>g.ishikawa-pair</c> of each two causes, from the head leftwards.</summary>
	public IReadOnlyList<IshikawaPair> Pairs { get; } = pairs;
}

internal readonly struct IshikawaLine(double x1, double y1, double x2, double y2)
{
	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;
}

/// <summary>A box in the diagram's coordinates, as <c>getBBox</c> gives it.</summary>
internal readonly struct IshikawaBox(double x, double y, double width, double height)
{
	public double X { get; init; } = x;

	public double Y { get; init; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double Right => X + Width;

	public double Bottom => Y + Height;

	/// <summary>The box of both, which takes in a box of no size as <c>getBBox</c> of a group does.</summary>
	public IshikawaBox Union(IshikawaBox other)
	{
		var x = Math.Min(X, other.X);
		var y = Math.Min(Y, other.Y);
		return new IshikawaBox(x, y, Math.Max(Right, other.Right) - x, Math.Max(Bottom, other.Bottom) - y);
	}

	public static IshikawaBox Of(IshikawaLine line)
	{
		var x = Math.Min(line.X1, line.X2);
		var y = Math.Min(line.Y1, line.Y2);
		return new IshikawaBox(x, y, Math.Abs(line.X2 - line.X1), Math.Abs(line.Y2 - line.Y1));
	}
}

/// <summary>
/// A <c>text</c> of <c>drawMultilineText</c>: a <c>tspan</c> per line at <see cref="X"/>, the first at <see cref="Y"/>
/// and each next one <see cref="LineHeight"/> lower.
/// </summary>
internal sealed class IshikawaText(
	string className,
	string anchor,
	string boxAnchor,
	string? baseline,
	double x,
	double y,
	double lineHeight,
	IReadOnlyList<string> lines,
	IReadOnlyList<string> measured,
	Text.FontSpec font,
	IshikawaBox box)
{
	/// <summary>The text's <c>class</c>.</summary>
	public string ClassName { get; } = className;

	/// <summary>The <c>text-anchor</c> attribute <c>drawMultilineText</c> writes.</summary>
	public string Anchor { get; } = anchor;

	/// <summary>The <c>text-anchor</c> the styles give the text, which places its box.</summary>
	public string BoxAnchor { get; } = boxAnchor;

	/// <summary>The <c>dominant-baseline</c> the type's styles give the text, or <c>null</c> for none.</summary>
	public string? Baseline { get; } = baseline;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double LineHeight { get; } = lineHeight;

	/// <summary>The lines as the browser shows them, with the characters the entity codes name.</summary>
	public IReadOnlyList<string> Lines { get; } = lines;

	/// <summary>The lines mermaid.js measures, with <c>encodeEntities</c>'s placeholders.</summary>
	public IReadOnlyList<string> Measured { get; } = measured;

	public Text.FontSpec Font { get; } = font;

	/// <summary>The text's <c>getBBox</c> in its own coordinates, before a transform.</summary>
	public IshikawaBox Box { get; } = box;

	/// <summary>The extractor's <c>textContent</c> of the text: the lines run together.</summary>
	public string Key => string.Concat(Lines);

	public IshikawaText WithBox(IshikawaBox box) =>
		new(ClassName, Anchor, BoxAnchor, Baseline, X, Y, LineHeight, Lines, Measured, Font, box);
}

/// <summary>
/// The <c>g.ishikawa-head-group</c>, moved down to the spine: the fish's head, a path <see cref="Width"/> wide and
/// <see cref="Height"/> high, and the effect's text inside it.
/// </summary>
internal sealed class IshikawaHead(double y, double width, double height, IshikawaText label, double labelDx, double labelDy, IshikawaBox box)
{
	/// <summary>The group's <c>translate</c>, the spine's y.</summary>
	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	/// <summary>The text, centred on x 0 before its <c>transform</c>.</summary>
	public IshikawaText Label { get; } = label;

	/// <summary>The x of the text's <c>translate</c>.</summary>
	public double LabelDx { get; } = labelDx;

	/// <summary>The y of the text's <c>translate</c>.</summary>
	public double LabelDy { get; } = labelDy;

	/// <summary>The group's box in the diagram's coordinates.</summary>
	public IshikawaBox Box { get; } = box;

	/// <summary>The effect, whose animation id <see cref="IshikawaLayout.IdOf"/> gives.</summary>
	public required IshikawaNode Node { get; init; }
}

/// <summary>A <c>g.ishikawa-pair</c>: the branches of two causes, or of one for the last of an odd count.</summary>
internal sealed class IshikawaPair(IReadOnlyList<IshikawaBranch> branches)
{
	public IReadOnlyList<IshikawaBranch> Branches { get; } = branches;
}

/// <summary>
/// A cause of the root: its <c>line.ishikawa-branch</c> from the spine, its <c>g.ishikawa-label-group</c> at the line's
/// far end, and a <c>g.ishikawa-sub-group</c> per cause below it.
/// </summary>
internal sealed class IshikawaBranch(IshikawaLine line, IshikawaBox labelBox, IshikawaText label, IReadOnlyList<IshikawaBone> bones)
{
	public IshikawaLine Line { get; } = line;

	/// <summary>The <c>rect.ishikawa-label-box</c> round the label.</summary>
	public IshikawaBox LabelBox { get; } = labelBox;

	public IshikawaText Label { get; } = label;

	/// <summary>The causes below the cause, in drawing order.</summary>
	public IReadOnlyList<IshikawaBone> Bones { get; } = bones;

	/// <summary>The cause, whose animation id <see cref="IshikawaLayout.IdOf"/> gives.</summary>
	public required IshikawaNode Node { get; init; }

	/// <summary>The line and the label's box, which the cause's ring and scale are about.</summary>
	public IshikawaBox Extent => IshikawaBox.Of(Line).Union(LabelBox).Union(Label.Box);
}

/// <summary>A <c>g.ishikawa-sub-group</c>: the <c>line.ishikawa-sub-branch</c> of a cause below a cause, and its text.</summary>
internal sealed class IshikawaBone(IshikawaLine line, IshikawaText label)
{
	public IshikawaLine Line { get; } = line;

	public IshikawaText Label { get; } = label;

	/// <summary>The cause, whose animation id <see cref="IshikawaLayout.IdOf"/> gives.</summary>
	public required IshikawaNode Node { get; init; }

	/// <summary>The line and the text's box.</summary>
	public IshikawaBox Extent => IshikawaBox.Of(Line).Union(Label.Box);
}
