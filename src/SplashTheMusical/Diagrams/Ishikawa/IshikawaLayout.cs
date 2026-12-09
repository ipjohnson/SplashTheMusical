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
/// <param name="MarkerId">The id of the arrowhead marker every branch and bone starts with.</param>
/// <param name="Spine">The <c>line.ishikawa-spine</c>, from the left of the branches to the head.</param>
/// <param name="Pairs">The <c>g.ishikawa-pair</c> of each two causes, from the head leftwards.</param>
internal sealed record IshikawaDrawing(string MarkerId, IshikawaLine Spine, IshikawaHead Head, IReadOnlyList<IshikawaPair> Pairs);

internal readonly record struct IshikawaLine(double X1, double Y1, double X2, double Y2);

/// <summary>A box in the diagram's coordinates, as <c>getBBox</c> gives it.</summary>
internal readonly record struct IshikawaBox(double X, double Y, double Width, double Height)
{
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
/// <param name="ClassName">The text's <c>class</c>.</param>
/// <param name="Anchor">The <c>text-anchor</c> attribute <c>drawMultilineText</c> writes.</param>
/// <param name="Baseline">The <c>dominant-baseline</c> the type's styles give the text, or <c>null</c> for none.</param>
/// <param name="BoxAnchor">The <c>text-anchor</c> the styles give the text, which places its box.</param>
/// <param name="Lines">The lines as the browser shows them, with the characters the entity codes name.</param>
/// <param name="Measured">The lines mermaid.js measures, with <c>encodeEntities</c>'s placeholders.</param>
/// <param name="Box">The text's <c>getBBox</c> in its own coordinates, before a transform.</param>
internal sealed record IshikawaText(
	string ClassName,
	string Anchor,
	string BoxAnchor,
	string? Baseline,
	double X,
	double Y,
	double LineHeight,
	IReadOnlyList<string> Lines,
	IReadOnlyList<string> Measured,
	Text.FontSpec Font,
	IshikawaBox Box)
{
	/// <summary>The extractor's <c>textContent</c> of the text: the lines run together.</summary>
	public string Key => string.Concat(Lines);
}

/// <summary>
/// The <c>g.ishikawa-head-group</c>, moved down to the spine: the fish's head, a path <see cref="Width"/> wide and
/// <see cref="Height"/> high, and the effect's text inside it.
/// </summary>
/// <param name="Y">The group's <c>translate</c>, the spine's y.</param>
/// <param name="Label">The text, centred on x 0 before its <c>transform</c>.</param>
/// <param name="LabelDx">The x of the text's <c>translate</c>.</param>
/// <param name="LabelDy">The y of the text's <c>translate</c>.</param>
/// <param name="Box">The group's box in the diagram's coordinates.</param>
internal sealed record IshikawaHead(double Y, double Width, double Height, IshikawaText Label, double LabelDx, double LabelDy, IshikawaBox Box)
{
	/// <summary>The effect, whose animation id <see cref="IshikawaLayout.IdOf"/> gives.</summary>
	public required IshikawaNode Node { get; init; }
}

/// <summary>A <c>g.ishikawa-pair</c>: the branches of two causes, or of one for the last of an odd count.</summary>
internal sealed record IshikawaPair(IReadOnlyList<IshikawaBranch> Branches);

/// <summary>
/// A cause of the root: its <c>line.ishikawa-branch</c> from the spine, its <c>g.ishikawa-label-group</c> at the line's
/// far end, and a <c>g.ishikawa-sub-group</c> per cause below it.
/// </summary>
/// <param name="LabelBox">The <c>rect.ishikawa-label-box</c> round the label.</param>
/// <param name="Bones">The causes below the cause, in drawing order.</param>
internal sealed record IshikawaBranch(IshikawaLine Line, IshikawaBox LabelBox, IshikawaText Label, IReadOnlyList<IshikawaBone> Bones)
{
	/// <summary>The cause, whose animation id <see cref="IshikawaLayout.IdOf"/> gives.</summary>
	public required IshikawaNode Node { get; init; }

	/// <summary>The line and the label's box, which the cause's ring and scale are about.</summary>
	public IshikawaBox Extent => IshikawaBox.Of(Line).Union(LabelBox).Union(Label.Box);
}

/// <summary>A <c>g.ishikawa-sub-group</c>: the <c>line.ishikawa-sub-branch</c> of a cause below a cause, and its text.</summary>
internal sealed record IshikawaBone(IshikawaLine Line, IshikawaText Label)
{
	/// <summary>The cause, whose animation id <see cref="IshikawaLayout.IdOf"/> gives.</summary>
	public required IshikawaNode Node { get; init; }

	/// <summary>The line and the text's box.</summary>
	public IshikawaBox Extent => IshikawaBox.Of(Line).Union(Label.Box);
}
