using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// An entity relationship diagram in the enhanced layout: a card for each table with a row for each column, and a line for
/// each relationship. Every place is on the canvas.
/// </summary>
internal sealed class ErEnhancedDrawing(FrameLayout frame, ErColors colors)
{
	public FrameLayout Frame { get; } = frame;

	public ErColors Colors { get; } = colors;

	/// <summary>The radius of a card and of a group's area.</summary>
	public double CornerRadius { get; init; }

	/// <summary><see cref="LookOptions.Shadow"/>, under each card.</summary>
	public LookShadow? Shadow { get; init; }

	/// <summary><see cref="LookOptions.Sheen"/>, over each card.</summary>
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
	/// <summary>The fill of a card's head, or of a group.</summary>
	public required string Fill { get; init; }

	/// <summary>The fill of a card's rows.</summary>
	public string Body { get; init; } = "none";

	public required string Outline { get; init; }

	public double OutlineWidth { get; init; } = 1;

	/// <summary>The outline's <c>stroke-dasharray</c>, or <c>null</c>.</summary>
	public string? OutlineDash { get; init; }

	/// <summary>The name of a table or a group.</summary>
	public required string Name { get; init; }

	/// <summary>A column's name and the signs of its keys.</summary>
	public string Text { get; init; } = "";

	/// <summary>A column's type and comment, and the letters of its keys.</summary>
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

/// <summary>The key of a column. <see cref="ErKeySign"/> draws each with a shape of its own.</summary>
internal enum ErKey
{
	Primary,
	Foreign,
	Unique,
}

/// <summary>A table.</summary>
internal sealed class ErCard(string id, string name, ErPaint paint, ErText title, List<ErRow> rows)
{
	/// <summary>The entity's id in the db.</summary>
	public string Id { get; } = id;

	/// <summary>The entity's name in the source.</summary>
	public string Name { get; } = name;

	public ErPaint Paint { get; } = paint;

	public ErText Title { get; } = title;

	public List<ErRow> Rows { get; } = rows;

	/// <summary>The place of the group that holds the card, or -1.</summary>
	public int Area { get; init; } = -1;

	public double X { get; set; }

	public double Y { get; set; }

	public double Width { get; set; }

	public double Height { get; private set; }

	/// <summary>The height of the part with the table's name, at least. It is the whole card of a table with no columns.</summary>
	public double HeadHeight { get; set; }

	/// <summary>The left of each part of a row, from the card's left.</summary>
	public double KeysX { get; init; }

	public double NameX { get; init; }

	public double TypeX { get; init; }

	public double CommentX { get; init; }

	public double Right => X + Width;

	public double Bottom => Y + Height;

	public SequenceRect Box => new(X, Y, Width, Height);

	/// <summary>Places the rows under each other and sets the card's height from them.</summary>
	public void Stack()
	{
		var top = HeadHeight;
		foreach (var row in Rows)
		{
			row.Top = top;
			top += row.Height;
		}

		Height = top;
	}
}

/// <summary>A column of a table.</summary>
internal sealed class ErRow(ErAttribute column, List<ErKey> keys, ErText name, ErText type, ErText comment)
{
	public ErAttribute Column { get; } = column;

	public List<ErKey> Keys { get; } = keys;

	public ErText Name { get; } = name;

	public ErText Type { get; } = type;

	public ErText Comment { get; } = comment;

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

	public string? Direction { get; init; }

	public SequenceRect Box { get; set; }

	/// <summary>The left and the top of the title.</summary>
	public double TitleX { get; set; }

	/// <inheritdoc cref="TitleX"/>
	public double TitleY { get; set; }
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

	/// <summary>Whether the relationship is not an identifying one.</summary>
	public bool IsDashed { get; } = isDashed;

	/// <summary>Whether it is a relationship of a table with itself.</summary>
	public bool IsLoop => From.Card >= 0 && From.Card == To.Card;

	/// <summary>The line from its first end to its second.</summary>
	public List<PathPoint> Points { get; set; } = [];

	/// <summary>The middle of the label.</summary>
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
		LabelX - (Label.Width / 2) - LabelPadX,
		LabelY - (Label.Height / 2) - LabelPadY,
		Label.Width + (2 * LabelPadX),
		Label.Height + (2 * LabelPadY));
}
