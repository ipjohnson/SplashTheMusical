namespace SplashTheMusical.Animations;

/// <summary>
/// The resolved animation of a diagram, which every form of the front matter's <c>animation</c> block resolves to and
/// the players read: tracks with absolute times and known targets, and the steps a host steps through. It is
/// <see cref="MermaidDocument.Animation"/>.
/// </summary>
public sealed record DiagramAnimation
{
	internal DiagramAnimation()
	{
	}

	/// <summary>The length of one cycle: the end of the last step.</summary>
	public TimeSpan Duration { get; init; }

	/// <summary>Whether the cycle repeats, from <see cref="Intro"/>, after its final state has stayed for <see cref="Hold"/>. <c>true</c> unless the block says <c>loop: false</c>.</summary>
	public bool Loop { get; init; }

	/// <summary>The time the final state stays before a loop repeats.</summary>
	public TimeSpan Hold { get; init; }

	/// <summary>
	/// The end of the steps that play once, before the ones a loop repeats: the block's <c>intro</c>, or the leading
	/// steps of a preset or steps that only <c>show</c> and have no label. Zero when a loop repeats every step.
	/// </summary>
	public TimeSpan Intro { get; init; }

	/// <summary>The tracks that play, in source order, with absolute times and the elements their targets name.</summary>
	public IReadOnlyList<AnimationTrack> Tracks { get; init; } = [];

	/// <summary>The steps in time order and without gaps, from 0 to <see cref="Duration"/>: at least one, or none when the block plays nothing.</summary>
	public IReadOnlyList<AnimationStep> Steps { get; init; } = [];

	/// <summary>The problems found in the block, in source order. Each one dropped only the part it is in.</summary>
	public IReadOnlyList<AnimationProblem> Problems { get; init; } = [];

	/// <summary>
	/// The block's endings in source order, each a whole animation of the shared steps and its own, or none for a block
	/// without <c>endings</c>. With endings, <see cref="Duration"/>, <see cref="Intro"/>, <see cref="Tracks"/> and
	/// <see cref="Steps"/> are those of the first.
	/// </summary>
	public IReadOnlyList<AnimationEnding> Endings { get; init; } = [];

	/// <summary>The index in <see cref="Endings"/> of the ending a render plays, which the render's <see cref="AnimationOptions.Ending"/> chose.</summary>
	internal int Playing { get; init; }

	/// <summary>
	/// Whether the tracks only mark the layers of a still, as <see cref="CollapseLayers"/> makes them. A flowchart with
	/// <c>%% @view matrix</c> then draws the still without layers, because a collapse moves no row of a matrix.
	/// </summary>
	internal bool MarksStill { get; init; }
}

/// <summary>
/// One outcome of an animation with endings: its name, its role, and the animation it plays, the steps every ending
/// shares followed by its own.
/// </summary>
public sealed record AnimationEnding
{
	internal AnimationEnding()
	{
	}

	/// <summary>The ending's <c>name</c>, which a host offers as a choice and a screen reader hears before its steps.</summary>
	public string Name { get; init; } = "";

	/// <summary>The ending's <c>as</c>, such as <see cref="AnimationRole.Ok"/> for a happy path, or <c>null</c>.</summary>
	public AnimationRole? Role { get; init; }

	/// <summary>The end of the steps every ending shares, where the ending's own steps begin.</summary>
	public TimeSpan Begin { get; init; }

	/// <summary>The ending played whole, with its own duration, intro, tracks and steps. Its <see cref="DiagramAnimation.Endings"/> and <see cref="DiagramAnimation.Problems"/> are empty.</summary>
	public DiagramAnimation Animation { get; init; } = new();
}

/// <summary>
/// One step a host shows, such as "Step 3 of 6". <paramref name="From"/> and <paramref name="To"/> are the source ids of
/// the ends of the step's first <c>travel</c>, or of a mark's <c>from</c> and <c>to</c>.
/// </summary>
public sealed record AnimationStep(TimeSpan Begin, TimeSpan End, string Label, string? From, string? To);

/// <summary>
/// One property of the elements a target names, animated by keyframes or, for <see cref="AnimationProperty.Travel"/>,
/// by a span.
/// </summary>
public sealed record AnimationTrack
{
	internal AnimationTrack()
	{
	}

	/// <summary>The <c>id</c> the source gives the track, or <c>null</c>.</summary>
	public string? Id { get; init; }

	/// <summary>The target as the source wrote it, such as <c>A</c>, <c>class:hot</c> or <c>A -&gt; B</c>.</summary>
	public string Target { get; init; } = "";

	/// <summary>The elements the target names that take <see cref="Property"/>, in the target's order.</summary>
	public IReadOnlyList<AnimationElement> Elements { get; init; } = [];

	/// <summary>
	/// The elements of <see cref="Elements"/> a <see cref="AnimationProperty.Travel"/> track runs from their last end to
	/// their first, because the target names them as a reply, such as <c>B -&gt; A</c> where only A has an edge to B.
	/// </summary>
	public IReadOnlyList<AnimationElement> Reversed { get; init; } = [];

	public AnimationProperty Property { get; init; }

	/// <summary>The keyframes in time order, or none for <see cref="AnimationProperty.Travel"/>.</summary>
	public IReadOnlyList<AnimationKeyframe> Keyframes { get; init; } = [];

	/// <summary>The span of a <see cref="AnimationProperty.Travel"/> track, or <c>null</c>.</summary>
	public AnimationTravel? Travel { get; init; }

	/// <summary>The time of the first keyframe, or the travel's begin.</summary>
	public TimeSpan Begin { get; init; }

	/// <summary>The time of the last keyframe, or the end of the travel's span.</summary>
	public TimeSpan End { get; init; }

	/// <summary>Whether this opacity track holds what the drawings and erasings of its link give it, as <see cref="AnimationMessages.LinkTrack"/> does.</summary>
	internal bool DrawsLink { get; init; }
}

/// <summary>The properties a track animates. Each is one both players draw the same way.</summary>
public enum AnimationProperty
{
	/// <summary><c>opacity</c>, a number from 0 to 1.</summary>
	Opacity,

	/// <summary><c>translate</c>, an <see cref="AnimationPoint"/> in diagram units.</summary>
	Translate,

	/// <summary><c>scale</c>, a factor about the element's centre.</summary>
	Scale,

	/// <summary><c>fill</c>, an <see cref="AnimationColor"/>.</summary>
	Fill,

	/// <summary><c>stroke</c>, an <see cref="AnimationColor"/>.</summary>
	Stroke,

	/// <summary><c>stroke-width</c>, in diagram units.</summary>
	StrokeWidth,

	/// <summary><c>dash</c>, an <see cref="AnimationDash"/>.</summary>
	Dash,

	/// <summary><c>travel</c>, a dot run along an edge or message, with or without a highlight of its path.</summary>
	Travel,

	/// <summary>
	/// <c>role</c>, an <see cref="AnimationRoleValue"/> or <see cref="AnimationNone"/>: a ring and a glyph around a node
	/// or participant, or the colour of an edge or a message, in the role's colour.
	/// </summary>
	Role,

	/// <summary><c>badge</c>, an <see cref="AnimationBadge"/> or <see cref="AnimationNone"/>: a short text pinned above a node or participant.</summary>
	Badge,

	/// <summary>
	/// <c>count</c>, an <see cref="AnimationCount"/> or <see cref="AnimationNone"/>: a number below a node or
	/// participant, which rolls through the values between two keys.
	/// </summary>
	Count,

	/// <summary><c>meter</c>, an <see cref="AnimationMeter"/> or <see cref="AnimationNone"/>: a row of slots below a node or participant, filled one by one between two keys.</summary>
	Meter,

	/// <summary>
	/// <c>focus</c>, an <see cref="AnimationFocus"/> or <see cref="AnimationNone"/>: while an element has it, every
	/// element the focus does not light is dimmed, and a close focus moves the view in on the lit elements.
	/// </summary>
	Focus,

	/// <summary>
	/// <c>callout</c>, an <see cref="AnimationNote"/> or <see cref="AnimationNone"/>: a short text clear of the diagram
	/// with a leader line to a node, a subgraph, an edge, a participant or a message.
	/// </summary>
	Callout,

	/// <summary><c>group</c>, an <see cref="AnimationNote"/> or <see cref="AnimationNone"/>: a labelled outline around the nodes or participants the target names.</summary>
	Group,

	/// <summary>
	/// <c>because</c>, an <see cref="AnimationNote"/> or <see cref="AnimationNone"/>: a curved line from the first node
	/// of a route of two to the second, with its reason beside the bend.
	/// </summary>
	Because,

	/// <summary><c>cut</c>, <see cref="AnimationOn"/> or <see cref="AnimationNone"/>: a break with a cross at the middle of an edge or a message.</summary>
	Cut,

	/// <summary>
	/// <c>ghost</c>, <see cref="AnimationOn"/> or <see cref="AnimationNone"/>: a dashed outline around a node or
	/// participant, or the gaps of a dashed line over an edge or a message.
	/// </summary>
	Ghost,

	/// <summary>
	/// <c>replicas</c>, an <see cref="AnimationNumber"/> of 1 or more, or <see cref="AnimationNone"/> for 1: copies of a
	/// node's box stacked behind it with a ×n tag, added or removed one by one between two keys.
	/// </summary>
	Replicas,

	/// <summary>
	/// <c>note</c>, an <see cref="AnimationNote"/> or <see cref="AnimationNone"/>: a bracket clear of the diagram beside
	/// the span of messages, tasks or periods the target names, with what the span costs or means.
	/// </summary>
	Note,

	/// <summary>
	/// <c>sweep</c>, an <see cref="AnimationDate"/>: where a gantt chart's playhead stands, linear between two keys. Each
	/// task the target names is hidden until the playhead reaches its start, grows behind it, and shows whole once the
	/// playhead has passed its end.
	/// </summary>
	Sweep,

	/// <summary>
	/// <c>move</c>, an <see cref="AnimationColumn"/>: the kanban column a card stands in. Between two keys of other
	/// columns the card slides to the bottom of the later one, the cards below it close up, the columns' counts change
	/// and a column grows to hold its cards.
	/// </summary>
	Move,

	/// <summary>
	/// <c>value</c>, an <see cref="AnimationNumber"/>: the value an XY chart's bar shows, which it grows or shrinks to from
	/// its baseline, eased between two keys, with the number beyond its end once it holds still.
	/// </summary>
	Value,

	/// <summary>
	/// <c>text</c>, an <see cref="AnimationText"/> or <see cref="AnimationNone"/>: what a mockup's control shows, such as
	/// the characters typed in a field so far, the option a select shows, or <c>on</c> for a checked box. An empty text
	/// shows the control's placeholder, and <see cref="AnimationNone"/> shows nothing.
	/// </summary>
	Text,

	/// <summary>
	/// <c>caret</c>, an <see cref="AnimationNumber"/> of 0 or more, or <see cref="AnimationNone"/>: a mockup's text caret
	/// after that many characters of the text the control's <c>text</c> shows at the end.
	/// </summary>
	Caret,
}

/// <summary>The role a <c>mark</c> gives an element, and the colours of a badge or a count.</summary>
public enum AnimationRole
{
	/// <summary>Success, drawn with a check.</summary>
	Ok,

	/// <summary>Failure, drawn with a cross.</summary>
	Fail,

	/// <summary>A warning, drawn with an exclamation mark.</summary>
	Warn,

	/// <summary>Information, drawn with an i.</summary>
	Info,
}

/// <summary>An element a target names: its id in the source, or <c>msg:&lt;n&gt;</c> for a sequence message.</summary>
public readonly record struct AnimationElement(string Id, AnimationElementKind Kind);

public enum AnimationElementKind
{
	/// <summary>A flowchart node.</summary>
	Node,

	/// <summary>A flowchart subgraph.</summary>
	Group,

	/// <summary>A flowchart edge.</summary>
	Edge,

	/// <summary>A sequence or ZenUML diagram's participant or actor.</summary>
	Participant,

	/// <summary>A sequence or ZenUML diagram's message.</summary>
	Message,

	/// <summary>
	/// What a <c>role</c>, <c>badge</c>, <c>count</c>, <c>meter</c>, <c>callout</c>, <c>group</c>, <c>because</c>,
	/// <c>cut</c>, <c>ghost</c>, <c>replicas</c>, <c>text</c> or <c>caret</c> draws on or beside other elements, by an
	/// id such as <c>API~badge-0</c>, or what a travel's token, trail, stream or drawing draws along a link, such as
	/// <c>e1~token-0</c>. No target names it: it is a layer of the outputs, which its opacity, translate and dash tracks
	/// animate.
	/// </summary>
	Overlay,

	/// <summary>A sequence diagram's note, <c>note:&lt;n&gt;</c>.</summary>
	Note,

	/// <summary>A sequence diagram's activation or a ZenUML diagram's occurrence, <c>activation:&lt;n&gt;</c>.</summary>
	Activation,
}

/// <summary>A value at a time. <paramref name="Ease"/> is the easing of the change from the keyframe before it.</summary>
public readonly record struct AnimationKeyframe(TimeSpan At, AnimationValue Value, AnimationEase Ease);

/// <summary>
/// A keyframe's value: an <see cref="AnimationNumber"/>, <see cref="AnimationPoint"/>, <see cref="AnimationColor"/>,
/// <see cref="AnimationDash"/>, <see cref="AnimationRoleValue"/>, <see cref="AnimationBadge"/>,
/// <see cref="AnimationCount"/>, <see cref="AnimationMeter"/>, <see cref="AnimationFocus"/>,
/// <see cref="AnimationNote"/>, <see cref="AnimationDate"/>, <see cref="AnimationColumn"/>, <see cref="AnimationText"/>,
/// <see cref="AnimationOn"/> or <see cref="AnimationNone"/>.
/// </summary>
public abstract record AnimationValue
{
	private protected AnimationValue()
	{
	}
}

/// <summary>The value of <c>opacity</c>, <c>scale</c> or <c>stroke-width</c>.</summary>
public sealed record AnimationNumber(double Value) : AnimationValue;

/// <summary>The value of <c>translate</c>, in diagram units.</summary>
public sealed record AnimationPoint(double X, double Y) : AnimationValue;

/// <summary>
/// The value of <c>fill</c> or <c>stroke</c>: <c>#rrggbb</c>, <c>#rrggbbaa</c> when it is not opaque, or
/// <c>inherit</c> for the element's own paint.
/// </summary>
public sealed record AnimationColor(string Value) : AnimationValue
{
	public const string InheritValue = "inherit";

	public static AnimationColor Inherit { get; } = new(InheritValue);

	public bool IsInherit => Value == InheritValue;
}

/// <summary>The value of <c>dash</c>: a dash pattern and its offset, in diagram units.</summary>
public sealed record AnimationDash(IReadOnlyList<double> Pattern, double Offset) : AnimationValue
{
	public bool Equals(AnimationDash? other) =>
		other is not null && Offset.Equals(other.Offset) && SamePattern(Pattern, other.Pattern);

	public override int GetHashCode() => HashCode.Combine(Offset, Pattern.Count);

	private static bool SamePattern(IReadOnlyList<double> a, IReadOnlyList<double> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}

		for (var i = 0; i < a.Count; i++)
		{
			if (!a[i].Equals(b[i]))
			{
				return false;
			}
		}

		return true;
	}
}

/// <summary>
/// The value <c>none</c> of <c>role</c>, <c>badge</c>, <c>count</c>, <c>meter</c>, <c>focus</c>, <c>callout</c>,
/// <c>group</c>, <c>because</c>, <c>cut</c>, <c>ghost</c>, <c>replicas</c>, <c>text</c> and <c>caret</c>: nothing is drawn. A key holds its
/// value from just after its time, so <c>none</c> clears what the key before it drew.
/// </summary>
public sealed record AnimationNone : AnimationValue
{
	private AnimationNone()
	{
	}

	public static AnimationNone Instance { get; } = new();
}

/// <summary>The value <c>true</c> of <c>cut</c> and <c>ghost</c>: the state is drawn.</summary>
public sealed record AnimationOn : AnimationValue
{
	private AnimationOn()
	{
	}

	public static AnimationOn Instance { get; } = new();
}

/// <summary>The value of <c>role</c>.</summary>
public sealed record AnimationRoleValue(AnimationRole Role) : AnimationValue;

/// <summary>The value of <c>badge</c>: its text, and the role whose colours it takes, or <c>null</c> for the theme's.</summary>
public sealed record AnimationBadge(string Text, AnimationRole? Role) : AnimationValue;

/// <summary>
/// The value of <c>count</c>: a finite number, the unit written after it, which may be empty, and the role whose
/// colours it takes, or <c>null</c> for the theme's.
/// </summary>
public sealed record AnimationCount(double Value, string Unit, AnimationRole? Role) : AnimationValue;

/// <summary>The value of <c>meter</c>: <paramref name="Value"/> of <paramref name="Slots"/> slots filled.</summary>
public sealed record AnimationMeter(int Value, int Slots) : AnimationValue;

/// <summary>The value of <c>focus</c>: <c>on</c>, or <c>close</c>, which also moves the view in.</summary>
public sealed record AnimationFocus(bool Close) : AnimationValue
{
	public static AnimationFocus On { get; } = new(false);

	public static AnimationFocus CloseIn { get; } = new(true);
}

/// <summary>
/// The value of <c>callout</c>, <c>group</c>, <c>because</c> and <c>note</c>: the callout's or the note's text, the
/// group's label or the reason, which is empty for a group or a reason without one, and the role whose colours it takes,
/// or <c>null</c> for the theme's.
/// </summary>
public sealed record AnimationNote(string Text, AnimationRole? Role) : AnimationValue;

/// <summary>
/// The value of <c>sweep</c>: a time of a gantt chart's plan, in milliseconds since 1970 as JavaScript's <c>Date</c>
/// reads the chart's dates in local time.
/// </summary>
public sealed record AnimationDate(double Time) : AnimationValue;

/// <summary>The value of <c>move</c>: the id of the kanban column a card stands in.</summary>
public sealed record AnimationColumn(string Column) : AnimationValue;

/// <summary>The value of <c>text</c>: what a mockup's control shows, or an empty text for its placeholder.</summary>
public sealed record AnimationText(string Text) : AnimationValue;

/// <summary>A cubic Bézier easing from (0, 0) to (1, 1), as CSS's <c>cubic-bezier</c> takes it.</summary>
public readonly record struct AnimationEase(double X1, double Y1, double X2, double Y2)
{
	public static AnimationEase Linear { get; } = new(0, 0, 1, 1);

	public static AnimationEase Ease { get; } = new(0.25, 0.1, 0.25, 1);

	public static AnimationEase EaseIn { get; } = new(0.42, 0, 1, 1);

	public static AnimationEase EaseOut { get; } = new(0, 0, 0.58, 1);

	public static AnimationEase EaseInOut { get; } = new(0.42, 0, 0.58, 1);
}

/// <summary>
/// The span of a <c>travel</c> track: a dot runs along the path from <paramref name="Begin"/> for
/// <paramref name="Duration"/>, and a highlight of the path lasts until its <see cref="AnimationHighlight.Until"/>. A
/// travel with a token, a <see cref="Becomes"/>, an end other than <see cref="AnimationTravelEnd.Arrives"/>, a stream or a
/// link change is drawn by overlays of its link, which the outputs move with opacity, translate and dash alone.
/// </summary>
public sealed record AnimationTravel(TimeSpan Begin, TimeSpan Duration, AnimationEase Ease, AnimationDot? Dot, AnimationHighlight? Highlight)
{
	/// <summary>The token that runs in place of the dot, a pill with its text or a dot in its role's colour, or <c>null</c>.</summary>
	public AnimationToken? Token { get; init; }

	/// <summary>What the token becomes halfway along the travel, or <c>null</c>.</summary>
	public AnimationToken? Becomes { get; init; }

	/// <summary>Whether the dot or token arrives, is lost halfway, or stalls short of the end.</summary>
	public AnimationTravelEnd Ends { get; init; }

	/// <summary>The rate of a continuous flow of tokens along the path for the span, or <c>null</c>.</summary>
	public AnimationStreamRate? Stream { get; init; }

	/// <summary>Whether the travel draws the link from its start or erases it back to its start, or <c>null</c>.</summary>
	public AnimationLinkChange? Link { get; init; }

	/// <summary>The role whose colour the highlight takes where no token carries one, or <c>null</c>.</summary>
	internal AnimationRole? HighlightRole { get; init; }
}

/// <summary>A travelling token: its text, empty for a dot, and the role whose colours it takes, or <c>null</c> for the theme's.</summary>
public sealed record AnimationToken(string Text, AnimationRole? Role);

/// <summary>How a travel ends.</summary>
public enum AnimationTravelEnd
{
	/// <summary>The dot or token reaches the path's end.</summary>
	Arrives,

	/// <summary>The dot or token is dropped halfway: it falls and fades there.</summary>
	Lost,

	/// <summary>The dot or token stops short, at seven tenths of the path, and stays there.</summary>
	Stall,
}

/// <summary>How many tokens a stream runs along a path.</summary>
public enum AnimationStreamRate
{
	/// <summary>One token every 48 diagram units.</summary>
	Trickle,

	/// <summary>One token every 24 diagram units.</summary>
	Steady,

	/// <summary>One token every 12 diagram units.</summary>
	Busy,
}

/// <summary>What a travel does to its link.</summary>
public enum AnimationLinkChange
{
	/// <summary>The link is hidden until the travel, drawn from its start during it, and its arrowhead lands at its end.</summary>
	Draw,

	/// <summary>The link loses its arrowhead as the travel begins, is taken back to its start during it, and is hidden after.</summary>
	Erase,
}

/// <summary>A travel's dot. <paramref name="Fill"/> is <c>#rrggbb</c> or <c>#rrggbbaa</c>, or <c>null</c> for the path's stroke colour.</summary>
public sealed record AnimationDot(double Radius, string? Fill)
{
	public static AnimationDot Default { get; } = new(4, null);
}

/// <summary>A travel's highlight of its path, in the path's stroke colour.</summary>
public sealed record AnimationHighlight(double Width, double Opacity, TimeSpan Until);
