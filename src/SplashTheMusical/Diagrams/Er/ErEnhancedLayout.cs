using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// An entity relationship diagram in the enhanced layout: a card for each table with a row for each column, and a line for
/// each relationship. Every place is on the canvas.
/// </summary>
internal sealed class ErEnhancedDrawing(FrameLayout frame, ErColors colors, DiagramTones tones)
{
	public FrameLayout Frame { get; } = frame;

	public ErColors Colors { get; } = colors;

	/// <summary>What the pills of the marks and the numbered marks are drawn in.</summary>
	public DiagramTones Tones { get; } = tones;

	/// <summary>The radius of a card and of a group's area.</summary>
	public double CornerRadius { get; init; }

	/// <summary><see cref="LookOptions.Shadow"/>, under each card.</summary>
	public LookShadow? Shadow { get; init; }

	/// <summary><see cref="LookOptions.Sheen"/>, over each card whose texts it leaves readable.</summary>
	public LookSheen? Sheen { get; init; }

	/// <summary>The groups, each after the one around it.</summary>
	public required List<ErArea> Areas { get; init; }

	public required List<ErCard> Cards { get; init; }

	/// <summary>The relationships in the source's order.</summary>
	public required List<ErLine> Lines { get; init; }
}

/// <summary>What the enhanced layout draws in, each as <c>#rrggbb</c>.</summary>
internal sealed class ErColors
{
	public required string Background { get; init; }

	/// <summary>A relationship's line and the signs at its ends, readable on the background and on every group.</summary>
	public required string Line { get; init; }

	/// <summary>A relationship's label, readable on the background and on every group.</summary>
	public required string Text { get; init; }
}

/// <summary>The fills and the texts of one card or group, each as <c>#rrggbb</c>.</summary>
internal sealed class ErPaint
{
	/// <summary>The fill of a card, which shows in its head, or of a group.</summary>
	public required string Fill { get; init; }

	/// <summary>The fill of a card's rows, over <see cref="Fill"/>.</summary>
	public string Body { get; init; } = "none";

	public required string Outline { get; init; }

	public double OutlineWidth { get; init; } = 1;

	/// <summary>The outline's <c>stroke-dasharray</c>, or <c>null</c>.</summary>
	public string? OutlineDash { get; init; }

	/// <summary>The name of a table or a group.</summary>
	public required string Name { get; init; }

	/// <summary>A table's sentence and its number of rows, on the head.</summary>
	public string About { get; init; } = "";

	/// <summary>A column's name, its values and the signs of its keys.</summary>
	public string Text { get; init; } = "";

	/// <summary>A column's type and comment, the notes, and the letters of the keys.</summary>
	public string Quiet { get; init; } = "";

	/// <summary>The line between two rows.</summary>
	public string Rule { get; init; } = "";
}

/// <summary>A text of one line or more, measured.</summary>
internal sealed class ErText(List<string> lines, double width, double height)
{
	public static ErText None { get; } = new([], 0, 0);

	public List<string> Lines { get; } = lines;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>A text that stands over or under others.</summary>
internal sealed class ErPart(ErTextKind kind, ErText text)
{
	public ErTextKind Kind { get; } = kind;

	public ErText Text { get; } = text;

	/// <summary>The top of the text, from the top of the first.</summary>
	public double Top { get; set; }
}

/// <summary>Texts under each other, such as the comment, the values and the notes of a column.</summary>
internal sealed class ErParts
{
	private const double Gap = 2;

	public List<ErPart> Parts { get; } = [];

	public double Width { get; private set; }

	public double Height { get; private set; }

	public void Add(ErTextKind kind, ErText text, double gap = Gap)
	{
		if (text.Lines.Count == 0)
		{
			return;
		}

		var part = new ErPart(kind, text) { Top = Parts.Count == 0 ? 0 : Height + gap };
		Parts.Add(part);
		Width = Math.Max(Width, text.Width);
		Height = part.Top + text.Height;
	}
}

/// <summary>A mark by its name, which stands in a pill, or the number of a note whose text is under the picture.</summary>
internal sealed class ErTag(ErText name, FrameNote? note, double width, double height)
{
	/// <summary>The name, or <see cref="ErText.None"/> for a number.</summary>
	public ErText Name { get; } = name;

	public FrameNote? Note { get; } = note;

	public double Width { get; } = width;

	public double Height { get; } = height;

	/// <summary>The note's number, once every place is known.</summary>
	public int Number { get; set; }

	/// <summary>The left and the top, from those of <see cref="ErTags"/>.</summary>
	public double X { get; set; }

	/// <inheritdoc cref="X"/>
	public double Y { get; set; }
}

/// <summary>The marks and the numbers of a table, a column, a relationship or a group, in rows that wrap.</summary>
internal sealed class ErTags
{
	private const double GapX = 5;
	private const double GapY = 3;

	private double _left;
	private double _top;

	public List<ErTag> Items { get; } = [];

	public double Width { get; private set; }

	public double Height { get; private set; }

	/// <summary>Places the tag after the last one, or in a row under it when it would pass <paramref name="most"/>.</summary>
	public void Add(ErTag tag, double most)
	{
		if (_left > 0 && _left + tag.Width > most)
		{
			(_left, _top) = (0, Height + GapY);
		}

		(tag.X, tag.Y) = (_left, _top);
		Items.Add(tag);
		Width = Math.Max(Width, _left + tag.Width);
		Height = Math.Max(Height, _top + tag.Height);
		_left += tag.Width + GapX;
	}
}

/// <summary>The key of a column. <see cref="ErKeySign"/> draws each with a shape of its own.</summary>
internal enum ErKey
{
	Primary,
	Foreign,
	Unique,
}

/// <summary>A table.</summary>
internal sealed class ErCard(string id, string name, ErPaint paint, ErHead head, List<ErRow> rows)
{
	/// <summary>The entity's id in the db.</summary>
	public string Id { get; } = id;

	/// <summary>The entity's name in the source.</summary>
	public string Name { get; } = name;

	public ErPaint Paint { get; } = paint;

	public ErHead Head { get; } = head;

	public List<ErRow> Rows { get; } = rows;

	/// <summary>The place of the group that holds the card, or -1.</summary>
	public int Area { get; init; } = -1;

	public double X { get; set; }

	public double Y { get; set; }

	public double Width { get; set; }

	public double Height { get; private set; }

	/// <summary>The height of the part with the table's name, at least. It is the whole card of a table with no columns.</summary>
	public double HeadHeight { get; set; }

	/// <summary>The notes about the table, under its rows.</summary>
	public ErParts Foot { get; init; } = new();

	/// <summary>The top of the part with the notes, from the card's top.</summary>
	public double FootTop { get; private set; }

	/// <summary>The left of each part of a row, from the card's left.</summary>
	public double KeysX { get; init; }

	public double NameX { get; init; }

	public double TypeX { get; init; }

	public double TagsX { get; init; }

	public double DetailsX { get; init; }

	public double Right => X + Width;

	public double Bottom => Y + Height;

	public SequenceRect Box => new(X, Y, Width, Height);

	/// <summary>The room over and under the notes in the card's foot.</summary>
	public const double FootPad = 6;

	/// <summary>Places the rows and the notes under each other and sets the card's height from them.</summary>
	public void Stack()
	{
		var top = HeadHeight;
		foreach (var row in Rows)
		{
			row.Top = top;
			top += row.Height;
		}

		FootTop = top;
		Height = top + (Foot.Parts.Count == 0 ? 0 : Foot.Height + (2 * FootPad));
	}
}

/// <summary>
/// What stands in a card's head: the table's name with its number of rows at the right, its marks and its sentence. In a
/// diagram that says none of these of any table, the name stands in the middle.
/// </summary>
internal sealed class ErHead(ErText title)
{
	public ErText Title { get; } = title;

	public bool IsCentred { get; init; }

	/// <summary>The number of rows, such as <c>8.4M rows</c>.</summary>
	public ErText Count { get; init; } = ErText.None;

	public ErTags Tags { get; init; } = new();

	public ErText About { get; init; } = ErText.None;

	/// <summary>The left and the top of the marks, from those of the name.</summary>
	public double TagsX { get; set; }

	/// <inheritdoc cref="TagsX"/>
	public double TagsY { get; set; }

	/// <summary>The top of the sentence, from that of the name.</summary>
	public double AboutY { get; set; }

	public double Width { get; set; }

	public double Height { get; set; }
}

/// <summary>A column of a table.</summary>
internal sealed class ErRow(ErAttribute column, List<ErKey> keys, ErText name, ErText type, ErTags tags, ErParts details)
{
	public ErAttribute Column { get; } = column;

	public List<ErKey> Keys { get; } = keys;

	public ErText Name { get; } = name;

	public ErText Type { get; } = type;

	public ErTags Tags { get; } = tags;

	/// <summary>The names of the marks in <see cref="Tags"/>.</summary>
	public List<string> Marks { get; init; } = [];

	/// <summary>The comment, the values and the notes.</summary>
	public ErParts Details { get; } = details;

	/// <summary>The top of the row, from the card's top.</summary>
	public double Top { get; set; }

	public double Height { get; set; }

	public double Middle => Top + (Height / 2);
}

/// <summary>A group of tables.</summary>
internal sealed class ErArea(string id, int parent, ErPaint paint, ErText title)
{
	public string Id { get; } = id;

	/// <summary>The place of the group around it, or -1.</summary>
	public int Parent { get; } = parent;

	public ErPaint Paint { get; } = paint;

	public ErText Title { get; } = title;

	/// <summary>The numbers of the notes about the group, after its title.</summary>
	public ErTags Tags { get; init; } = new();

	/// <summary>The width of the title with the numbers after it.</summary>
	public double TitleWidth => ErTagged.Width(Title, Tags);

	public double TitleHeight => ErTagged.Height(Title, Tags);

	/// <summary>The width that the engine keeps for the title. It is more than the title's where lines come through beside it.</summary>
	public double LabelWidth { get; set; }

	public string? Direction { get; init; }

	public SequenceRect Box { get; set; }

	/// <summary>The left and the top of the title.</summary>
	public double TitleX { get; set; }

	/// <inheritdoc cref="TitleX"/>
	public double TitleY { get; set; }

	/// <summary>Whether a line goes through the title's place, so a box of the group's fill stands under the title.</summary>
	public bool IsCrossed { get; set; }
}

/// <summary>A side of a card or a group.</summary>
internal enum ErSide
{
	Top,
	Right,
	Bottom,
	Left,
}

/// <summary>An end of a relationship's line.</summary>
/// <param name="card">The place of the card it meets, or -1 when it meets a group.</param>
/// <param name="area">The place of the group it meets, or -1.</param>
/// <param name="row">The place of the column it meets in <see cref="ErCard.Rows"/>, or -1 for the card itself.</param>
internal sealed class ErEnd(int card, int area, int row, ErCardinality cardinality)
{
	public int Card { get; } = card;

	public int Area { get; } = area;

	public int Row { get; } = row;

	public ErCardinality Cardinality { get; } = cardinality;

	/// <summary>The point where the line meets the card or the group.</summary>
	public PathPoint Point { get; set; }

	/// <summary>The side of the card or the group it meets there.</summary>
	public ErSide Side { get; set; }

	/// <summary>What the end stands on, which shows through its signs.</summary>
	public string Behind { get; set; } = "";
}

/// <summary>A relationship.</summary>
internal sealed class ErLine(string id, int index, ErEnd from, ErEnd to, ErText label, bool isDashed)
{
	/// <summary>The edge's id, as <see cref="ErData.EdgeId"/> gives it.</summary>
	public string Id { get; } = id;

	/// <summary>The relationship's place in the db.</summary>
	public int Index { get; } = index;

	public ErEnd From { get; } = from;

	public ErEnd To { get; } = to;

	public ErText Label { get; } = label;

	/// <summary>The numbers of the notes about the relationship, after its label.</summary>
	public ErTags Tags { get; init; } = new();

	public bool HasLabel => Label.Lines.Count > 0 || Tags.Items.Count > 0;

	/// <summary>The width of the label with the numbers after it.</summary>
	public double LabelWidth => ErTagged.Width(Label, Tags);

	public double LabelHeight => ErTagged.Height(Label, Tags);

	/// <summary>Whether the relationship is not an identifying one.</summary>
	public bool IsDashed { get; } = isDashed;

	/// <summary>Whether it is a relationship of a table with itself.</summary>
	public bool IsLoop => From.Card >= 0 && From.Card == To.Card;

	/// <summary>The line from its first end to its second.</summary>
	public List<PathPoint> Points { get; set; } = [];

	/// <summary>The middle of the label with its numbers.</summary>
	public double LabelX { get; set; }

	/// <inheritdoc cref="LabelX"/>
	public double LabelY { get; set; }

	/// <summary>The fill of the label's box: what the label stands on.</summary>
	public string LabelFill { get; set; } = "";

	/// <summary>The room around the label's text in its box, on each side.</summary>
	public const double LabelPadX = 4;

	/// <inheritdoc cref="LabelPadX"/>
	public const double LabelPadY = 2;

	public SequenceRect LabelBox => new(
		LabelX - (LabelWidth / 2) - LabelPadX,
		LabelY - (LabelHeight / 2) - LabelPadY,
		LabelWidth + (2 * LabelPadX),
		LabelHeight + (2 * LabelPadY));
}

/// <summary>A text with the numbers of its notes after it, each in the middle of the other's height.</summary>
internal static class ErTagged
{
	private const double Gap = 5;

	/// <summary>The left of the numbers, from that of the text.</summary>
	public static double Left(ErText text) => text.Lines.Count == 0 ? 0 : text.Width + Gap;

	public static double Width(ErText text, ErTags tags) => tags.Items.Count == 0 ? text.Width : Left(text) + tags.Width;

	public static double Height(ErText text, ErTags tags) => Math.Max(text.Height, tags.Height);
}
