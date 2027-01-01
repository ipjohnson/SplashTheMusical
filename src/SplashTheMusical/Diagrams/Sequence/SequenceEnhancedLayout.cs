using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// A sequence diagram in the enhanced layout: a card for each participant over its lifeline, and a row for each message
/// and note. Every place is on the canvas.
/// </summary>
internal sealed class SequenceEnhancedDrawing(FrameLayout frame, SequenceColors colors)
{
	public FrameLayout Frame { get; } = frame;

	public SequenceColors Colors { get; } = colors;

	/// <summary>The radius of a card and a note.</summary>
	public double CornerRadius { get; init; }

	/// <summary><see cref="LookOptions.Shadow"/>, under each card and note.</summary>
	public LookShadow? Shadow { get; init; }

	/// <summary><see cref="LookOptions.Sheen"/>, over each card and note.</summary>
	public LookSheen? Sheen { get; init; }

	/// <summary>The areas of the source's <c>box</c> groups, behind everything else.</summary>
	public List<SequencePanel> Panels { get; } = [];

	/// <summary>The bands of the phases, over the groups and behind the blocks.</summary>
	public List<SequenceBand> Bands { get; } = [];

	/// <summary>The source's blocks, such as <c>loop</c> and <c>rect</c>, each after the one around it.</summary>
	public List<SequenceFrame> Frames { get; } = [];

	/// <summary>The parts of the lifelines, which a text that stands across one interrupts.</summary>
	public List<SequenceLifeline> Lifelines { get; } = [];

	/// <summary>The crosses at the ends of the destroyed participants' lifelines, by their middle.</summary>
	public List<SequenceLifeEnd> LifeEnds { get; } = [];

	/// <summary>The activations, an outer one before the ones in it.</summary>
	public List<SequenceActiveBar> Bars { get; } = [];

	/// <summary>The hatched stretches of the lifelines on which a sender waits.</summary>
	public List<SequenceWait> Waits { get; } = [];

	public List<SequenceCard> Cards { get; } = [];

	public List<SequenceRemark> Notes { get; } = [];

	/// <summary>The messages in the source's order.</summary>
	public List<SequenceArrowRow> Messages { get; } = [];

	/// <summary>The times and the notes at the right of the rows, the head over the times, and the numbered marks.</summary>
	public List<SequenceSide> Sides { get; } = [];
}

/// <summary>The texts and the numbered marks that belong together, over everything else.</summary>
/// <param name="element">The animation id of the follower they are, or <c>null</c> for what no animation names.</param>
internal sealed class SequenceSide(string? element)
{
	public string? Element { get; } = element;

	public List<SequenceLabel> Labels { get; } = [];

	/// <summary>The numbered marks, each by its middle.</summary>
	public List<(int Number, double X, double Y)> Marks { get; } = [];
}

/// <summary>What the enhanced layout draws in, each as <c>#rrggbb</c>.</summary>
internal sealed class SequenceColors
{
	public required string Background { get; init; }

	/// <summary>A message's text, readable on the background and on every panel.</summary>
	public required string Text { get; init; }

	/// <summary>A message's line.</summary>
	public required string Line { get; init; }

	public required string Lifeline { get; init; }

	public required string CardFill { get; init; }

	public required string CardOutline { get; init; }

	public required string CardText { get; init; }

	/// <summary>The kind of a participant and its links.</summary>
	public required string CardQuiet { get; init; }

	public required string NoteFill { get; init; }

	public required string NoteOutline { get; init; }

	public required string NoteText { get; init; }

	public required string BarFill { get; init; }

	public required string BarOutline { get; init; }

	/// <summary>The tab with the word and the text of a block or a branch.</summary>
	public required string TabFill { get; init; }

	public required string TabText { get; init; }

	/// <summary>The colour that every second branch of a block has a little of.</summary>
	public required string BranchTint { get; init; }

	/// <summary>The sides of a block and of its tabs, and the lines between its branches.</summary>
	public required string FrameOutline { get; init; }

	/// <summary>A text that matters less than a message's, readable on the same places.</summary>
	public required string Quiet { get; init; }

	/// <summary>The colour that a phase's band has a little of.</summary>
	public required string BandTint { get; init; }

	/// <summary>The line and the sign of a message that failed.</summary>
	public required TonePaint Failed { get; init; }

	/// <summary>The line and the sign of a message that tries again.</summary>
	public required TonePaint Retried { get; init; }

	/// <summary>The line and the sign of a message that worked.</summary>
	public required TonePaint Worked { get; init; }

	/// <summary>The stretch of a wait, in the colours of an activation.</summary>
	public required TonePaint Wait { get; init; }

	public required DiagramTones Tones { get; init; }
}

/// <summary>What a text of the diagram is, which its class and its font tell.</summary>
internal enum SequenceLabelKind
{
	/// <summary>The title of a <c>box</c> group.</summary>
	Group,

	/// <summary>The name of a participant.</summary>
	Name,

	/// <summary>The kind of a participant, such as Database.</summary>
	Kind,

	/// <summary>The names of a participant's links.</summary>
	Links,
	Message,
	Number,
	Note,

	/// <summary>The word of a block or a branch, such as <c>loop</c> or <c>else</c>.</summary>
	Block,

	/// <summary>The text of a block or a branch.</summary>
	BlockTitle,

	/// <summary>What a participant is, on its card.</summary>
	About,

	/// <summary>The name of a phase.</summary>
	Phase,

	/// <summary>The total time of a phase.</summary>
	PhaseTime,

	/// <summary>The total time of the longest phase.</summary>
	LongestPhaseTime,

	/// <summary>The time of a message.</summary>
	Time,

	/// <summary>The time of the message that took longest.</summary>
	LongestTime,

	/// <summary>A word about a time, such as <c>longest</c>, and the head of the times.</summary>
	TimeWord,

	/// <summary>What a sender waited for.</summary>
	Wait,

	/// <summary>The heading of an <c>@note</c> beside its row.</summary>
	RemarkHeading,

	/// <summary>The text of an <c>@note</c> beside its row.</summary>
	Remark,
}

/// <summary>A text of one line or more. Each line is centred on its own middle.</summary>
/// <param name="middle">The middle of the first line.</param>
/// <param name="anchor">-1 for lines that start at <paramref name="x"/>, 0 for centred ones and 1 for lines that end there.</param>
internal sealed class SequenceLabel(SequenceLabelKind kind, List<string> lines, double x, double middle, int anchor, string color)
{
	public SequenceLabelKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	public double X { get; } = x;

	public double Middle { get; } = middle;

	public int Anchor { get; } = anchor;

	public string Color { get; } = color;
}

/// <summary>The area of a <c>box</c> group around its participants.</summary>
internal sealed class SequencePanel(SequenceRect box, string fill, SequenceLabel? title)
{
	public SequenceRect Box { get; } = box;

	public string Fill { get; } = fill;

	public SequenceLabel? Title { get; } = title;
}

/// <summary>The band of a phase, with its name and its total time at the left.</summary>
internal sealed class SequenceBand(SequenceRect box)
{
	public SequenceRect Box { get; } = box;

	public List<SequenceLabel> Labels { get; } = [];
}

/// <summary>The hatched stretch of a wait before a message, with what the sender waits for.</summary>
/// <param name="element">The animation id of the follower that it is a part of.</param>
internal sealed class SequenceWait(string element, SequenceRect box, SequenceLabel text)
{
	public string Element { get; } = element;

	public SequenceRect Box { get; } = box;

	public SequenceLabel Text { get; } = text;
}

/// <summary>A block of the source around its messages.</summary>
internal sealed class SequenceFrame(int id, SequenceRect box, string? fill)
{
	/// <summary>The db id of the statement that starts it.</summary>
	public int Id { get; } = id;

	public SequenceRect Box { get; } = box;

	/// <summary>The colour of a <c>rect</c>, which has no outline and no branch, or <c>null</c> for any other block.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The parts of the block from the top, or none for a <c>rect</c>. A line stands between each two.</summary>
	public List<SequenceBranch> Branches { get; } = [];
}

/// <summary>A part of a block, with a tab at its top left.</summary>
internal sealed class SequenceBranch(SequenceRect box, bool tinted, SequenceRect tab, SequenceLabel word, SequenceLabel? title)
{
	public SequenceRect Box { get; } = box;

	/// <summary>Whether it is every second branch, which has a tint over what is behind the block.</summary>
	public bool Tinted { get; } = tinted;

	public SequenceRect Tab { get; } = tab;

	public SequenceLabel Word { get; } = word;

	public SequenceLabel? Title { get; } = title;
}

/// <summary>A part of a participant's lifeline.</summary>
internal readonly struct SequenceLifeline(string actor, double x, double top, double bottom)
{
	public string Actor { get; } = actor;

	public double X { get; } = x;

	public double Top { get; } = top;

	public double Bottom { get; } = bottom;
}

/// <summary>The end of a destroyed participant, by its middle.</summary>
internal readonly struct SequenceLifeEnd(string actor, double x, double y)
{
	public string Actor { get; } = actor;

	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>An activation on its participant's lifeline.</summary>
/// <param name="element">Its animation id, or the id of the follower of its message for one that never ends.</param>
internal readonly struct SequenceActiveBar(string element, SequenceRect box)
{
	public string Element { get; } = element;

	public SequenceRect Box { get; } = box;
}

/// <summary>A participant's card: at the top, at the message that creates it, or again under the rows of a tall diagram.</summary>
internal sealed class SequenceCard(string actor, string type, SequenceRect box, bool repeated)
{
	public string Actor { get; } = actor;

	/// <summary>mermaid's participant type, such as <c>database</c>, which <see cref="SequenceKinds"/> draws a sign for.</summary>
	public string Type { get; } = type;

	public SequenceRect Box { get; } = box;

	/// <summary>Whether it is the one under the rows.</summary>
	public bool Repeated { get; } = repeated;

	/// <summary>The top left of the kind's sign, or <c>null</c> for a card without one.</summary>
	public (double X, double Y)? Sign { get; init; }

	public List<SequenceLabel> Labels { get; } = [];
}

/// <summary>A note of the source.</summary>
internal sealed class SequenceRemark(int id, SequenceRect box, SequenceLabel? text)
{
	/// <summary>The db id of the note.</summary>
	public int Id { get; } = id;

	public SequenceRect Box { get; } = box;

	public SequenceLabel? Text { get; } = text;
}

/// <summary>A message: its line from <see cref="X1"/> at the sender to <see cref="X2"/> at the receiver, with its text.</summary>
internal sealed class SequenceArrowRow(SequenceDbMessage message, double x1, double y1, double x2, double y2)
{
	public SequenceDbMessage Message { get; } = message;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	/// <summary>The same as <see cref="Y1"/>, except for a message to its own sender, which comes back under it.</summary>
	public double Y2 { get; } = y2;

	/// <summary>How far right a message to its own sender goes, or <c>null</c> for a straight one.</summary>
	public double? LoopX { get; init; }

	/// <summary>The middle of each circle of a central connection.</summary>
	public List<(double X, double Y)> Circles { get; } = [];

	public SequenceLabel? Text { get; set; }

	/// <summary>The message's number, or <c>null</c> without one, and the pill around it.</summary>
	public SequenceLabel? Number { get; set; }

	public SequenceRect NumberBox { get; set; }

	/// <summary>The line's colour.</summary>
	public required string Color { get; init; }

	/// <summary>All that is drawn of the message, with its wait and what stands at the right of its row.</summary>
	public ShapeBounds Extent { get; set; }

	/// <summary>The line and the text alone.</summary>
	public ShapeBounds Body { get; set; }

	/// <summary>The right end of what stands at the right of the row, or <c>null</c> for nothing.</summary>
	public double? SidesRight { get; set; }

	/// <summary>The signs of how the message went, each by its middle.</summary>
	public List<(TonePaint Paint, double X, double Y)> Signs { get; } = [];
}
