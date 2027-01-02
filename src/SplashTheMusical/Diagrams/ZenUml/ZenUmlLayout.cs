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

	/// <summary>Whether a line under the title parts a header from the content.</summary>
	internal bool HasHeader { get; init; } = true;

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
internal readonly struct ZenUmlRect(double x, double y, double width, double height)
{
	public double X { get; init; } = x;

	public double Y { get; init; } = y;

	public double Width { get; init; } = width;

	public double Height { get; } = height;

	public double Right => X + Width;

	public double Bottom => Y + Height;

	public static ZenUmlRect FromEdges(double left, double top, double right, double bottom) => new(left, top, right - left, bottom - top);

	public ZenUmlRect Union(ZenUmlRect other) =>
		FromEdges(Math.Min(X, other.X), Math.Min(Y, other.Y), Math.Max(Right, other.Right), Math.Max(Bottom, other.Bottom));

	public ZenUmlRect Offset(double dx, double dy) => this with { X = X + dx, Y = Y + dy };
}

internal sealed class ZenUmlBox(string kind, string name, ZenUmlRect rect)
{
	/// <summary>The extractor's kind: <c>title</c>, <c>participant</c>, <c>group</c>, <c>message</c> or <c>fragment</c>.</summary>
	public string Kind { get; } = kind;

	public string Name { get; } = name;

	public ZenUmlRect Rect { get; } = rect;
}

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

internal sealed class ZenUmlLifelineGeometry(string participant, double x, double topY, double bottomY)
{
	public string Participant { get; } = participant;

	public double X { get; } = x;

	public double TopY { get; } = topY;

	public double BottomY { get; } = bottomY;
}

internal sealed class ZenUmlMessageGeometry(double fromX, double toX, double y, string label, bool open, bool isReverse, string? number,
	string from, string to)
{
	public double FromX { get; } = fromX;

	public double ToX { get; } = toX;

	public double Y { get; } = y;

	public string Label { get; } = label;

	public bool Open { get; } = open;

	public bool IsReverse { get; } = isReverse;

	public string? Number { get; } = number;

	public string From { get; } = from;

	public string To { get; } = to;
}

internal sealed class ZenUmlSelfCallGeometry(double x, double y, double width, double height, string label, bool open, string? number,
	string participant)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string Label { get; } = label;

	public bool Open { get; } = open;

	public string? Number { get; } = number;

	public string Participant { get; } = participant;
}

/// <summary>An occurrence, with the number of the sync message or creation that starts it.</summary>
internal sealed class ZenUmlOccurrenceGeometry(double x, double y, double width, double height, string participant, string? number = null)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string Participant { get; } = participant;

	public string? Number { get; } = number;
}

/// <summary>
/// A message the diagram draws: its number, its ends and its label. <see cref="Occurs"/> is whether it starts an
/// occurrence on its receiver, as a sync message and a creation do.
/// </summary>
internal sealed class ZenUmlSent(string number, string from, string to, string label, bool occurs)
{
	public string Number { get; } = number;

	public string From { get; } = from;

	public string To { get; } = to;

	public string Label { get; } = label;

	public bool Occurs { get; } = occurs;
}

/// <summary>A statement the diagram draws: the number its geometry carries, its label, and the kind of a fragment.</summary>
internal sealed class ZenUmlNumbered(ZenUmlStatement statement, string number, string from, string to, string label, string? fragment)
{
	public ZenUmlStatement Statement { get; } = statement;

	public string Number { get; } = number;

	public string From { get; } = from;

	public string To { get; } = to;

	public string Label { get; } = label;

	/// <summary>The <see cref="ZenUmlFragmentGeometry.Kind"/> of a fragment, or <c>null</c>.</summary>
	public string? Fragment { get; } = fragment;
}

internal sealed class ZenUmlCreationGeometry(ZenUmlParticipantGeometry participant, ZenUmlMessageGeometry message)
{
	public ZenUmlParticipantGeometry Participant { get; } = participant;

	public ZenUmlMessageGeometry Message { get; } = message;
}

internal sealed class ZenUmlReturnGeometry(double fromX, double toX, double y, string label, bool isReverse, bool isSelf, string? number,
	string from, string to)
{
	public double FromX { get; } = fromX;

	public double ToX { get; } = toX;

	public double Y { get; } = y;

	public string Label { get; } = label;

	public bool IsReverse { get; } = isReverse;

	public bool IsSelf { get; } = isSelf;

	public string? Number { get; } = number;

	public string From { get; } = from;

	public string To { get; } = to;
}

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

internal sealed class ZenUmlDividerGeometry(double y, double width, string label, double labelWidth)
{
	public double Y { get; } = y;

	public double Width { get; } = width;

	public string Label { get; } = label;

	public double LabelWidth { get; } = labelWidth;

	/// <summary>The number of the divider's statement, which the diagram does not draw.</summary>
	public string? Number { get; init; }
}

internal sealed class ZenUmlCommentGeometry
{
	public double X { get; set; }

	public double Y { get; init; }

	public required List<string> Lines { get; init; }

	public bool FragmentComment { get; init; }
}

internal sealed class ZenUmlGroupGeometry(string name, double x, double y, double width, double height)
{
	public string Name { get; } = name;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}
