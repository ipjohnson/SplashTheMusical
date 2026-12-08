using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The layout of a ZenUML diagram: the geometry <c>buildGeometry</c> of @zenuml/core gives, in the space of the content
/// group, which <c>composeSvg</c> moves by <see cref="ContentX"/> and <see cref="ContentY"/> inside its frame.
/// </summary>
public sealed class ZenUmlLayout : DiagramLayout
{
	internal ZenUmlLayout(double width, double? height, SvgViewBox viewBox, IReadOnlyList<CssRule> elementRules)
		: base(width, height)
	{
		ViewBox = viewBox;
		ElementRules = elementRules;
	}

	/// <summary>The fill of each participant with a colour, which @zenuml/core writes as a <c>style</c> attribute.</summary>
	internal override IReadOnlyList<CssRule> ElementRules { get; }

	/// <summary>The x of the content group: the frame's border, its padding and the left frame border of the fragments.</summary>
	internal double ContentX { get; init; }

	/// <summary>The y of the content group, below the frame's header.</summary>
	internal double ContentY { get; init; }

	internal string? Title { get; init; }

	internal List<ZenUmlParticipantGeometry> Participants { get; init; } = [];

	internal List<ZenUmlLifelineGeometry> Lifelines { get; init; } = [];

	internal List<ZenUmlMessageGeometry> Messages { get; init; } = [];

	internal List<ZenUmlSelfCallGeometry> SelfCalls { get; init; } = [];

	internal List<ZenUmlOccurrenceGeometry> Occurrences { get; init; } = [];

	internal List<ZenUmlCreationGeometry> Creations { get; init; } = [];

	internal List<ZenUmlReturnGeometry> Returns { get; init; } = [];

	internal List<ZenUmlFragmentGeometry> Fragments { get; init; } = [];

	internal List<ZenUmlDividerGeometry> Dividers { get; init; } = [];

	internal List<ZenUmlCommentGeometry> Comments { get; init; } = [];

	internal List<ZenUmlGroupGeometry> Groups { get; init; } = [];

	/// <summary>
	/// The messages in the order they happen, the animation's <c>msg:n</c>, whose numbers name the geometry of each:
	/// a message, a self call, a creation or a return.
	/// </summary>
	internal List<ZenUmlSent> Sent { get; init; } = [];

	/// <summary>
	/// The box of each drawn part the oracle names, in the viewBox's space and in the order the SVG draws them: the
	/// title, the participants, the groups, the messages, self calls, creations and returns, and the fragments.
	/// </summary>
	internal List<ZenUmlBox> Boxes { get; init; } = [];
}

/// <summary>A rectangle in user units.</summary>
internal readonly record struct ZenUmlRect(double X, double Y, double Width, double Height)
{
	public double Right => X + Width;

	public double Bottom => Y + Height;

	public static ZenUmlRect FromEdges(double left, double top, double right, double bottom) => new(left, top, right - left, bottom - top);

	public ZenUmlRect Union(ZenUmlRect other) =>
		FromEdges(Math.Min(X, other.X), Math.Min(Y, other.Y), Math.Max(Right, other.Right), Math.Max(Bottom, other.Bottom));

	public ZenUmlRect Offset(double dx, double dy) => this with { X = X + dx, Y = Y + dy };
}

/// <param name="Kind">The extractor's kind: <c>title</c>, <c>participant</c>, <c>group</c>, <c>message</c> or <c>fragment</c>.</param>
internal sealed record ZenUmlBox(string Kind, string Name, ZenUmlRect Rect);

internal sealed class ZenUmlParticipantGeometry
{
	public required string Name { get; init; }

	public required string Label { get; init; }

	/// <summary>The center of the box and of the lifeline.</summary>
	public double X { get; init; }

	public double Y { get; init; }

	public double Width { get; init; }

	public double Height { get; init; }

	public bool IsStarter { get; init; }

	public double? LabelWidth { get; init; }

	public string? Type { get; init; }

	public string? Stereotype { get; init; }

	public double? StereotypeWidth { get; init; }

	public string? Color { get; init; }

	/// <summary>The <c>stm-style-N</c> class whose rule fills the box with <see cref="Color"/>, or <c>null</c>.</summary>
	public string? ColorClass { get; init; }

	public string? Emoji { get; init; }

	public string? GroupId { get; init; }
}

internal sealed record ZenUmlLifelineGeometry(string Participant, double X, double TopY, double BottomY);

internal sealed record ZenUmlMessageGeometry(double FromX, double ToX, double Y, string Label, bool Open, bool IsReverse, string? Number, string From, string To);

internal sealed record ZenUmlSelfCallGeometry(double X, double Y, double Width, double Height, string Label, bool Open, string? Number, string Participant);

/// <summary>An occurrence, with the number of the sync message or creation that starts it.</summary>
internal sealed record ZenUmlOccurrenceGeometry(double X, double Y, double Width, double Height, string Participant, string? Number = null);

/// <summary>
/// A message the diagram draws: its number, its ends and its label. <paramref name="Occurs"/> is whether it starts an
/// occurrence on its receiver, as a sync message and a creation do.
/// </summary>
internal sealed record ZenUmlSent(string Number, string From, string To, string Label, bool Occurs);

internal sealed record ZenUmlCreationGeometry(ZenUmlParticipantGeometry Participant, ZenUmlMessageGeometry Message);

internal sealed record ZenUmlReturnGeometry(double FromX, double ToX, double Y, string Label, bool IsReverse, bool IsSelf, string? Number, string From, string To);

internal sealed class ZenUmlFragmentGeometry
{
	/// <summary>The renderer's kind: <c>loop</c>, <c>alt</c>, <c>opt</c>, <c>par</c>, <c>critical</c>, <c>section</c>, <c>tcf</c> or <c>ref</c>.</summary>
	public required string Kind { get; init; }

	public required string Label { get; init; }

	public double? LabelWidth { get; init; }

	public double X { get; set; }

	public double Y { get; init; }

	public double Width { get; set; }

	public double Height { get; init; }

	public double HeaderY { get; init; }

	public List<ZenUmlSectionGeometry> Sections { get; init; } = [];

	public string? Number { get; init; }
}

internal sealed class ZenUmlSectionGeometry
{
	public string Label { get; init; } = "";

	public double Y { get; init; }

	public double? LabelWidth { get; init; }

	public string? InnerLabel { get; init; }

	public double? InnerLabelWidth { get; init; }

	public string? Keyword { get; init; }

	public double? KeywordWidth { get; init; }

	public string? Detail { get; init; }

	public double? DetailWidth { get; init; }

	public double ContentInsetLeft { get; init; }
}

internal sealed record ZenUmlDividerGeometry(double Y, double Width, string Label, double LabelWidth);

internal sealed class ZenUmlCommentGeometry
{
	public double X { get; set; }

	public double Y { get; init; }

	public required List<string> Lines { get; init; }

	public bool FragmentComment { get; init; }
}

internal sealed record ZenUmlGroupGeometry(string Name, double X, double Y, double Width, double Height);
