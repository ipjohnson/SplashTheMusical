using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// A laid out kanban diagram: the columns of <c>g.sections</c> and the cards of <c>g.items</c>, as <c>draw</c> in
/// <c>kanbanRenderer.ts</c> places them, in a viewBox around them.
/// </summary>
public sealed class KanbanLayout : DiagramLayout
{
	internal KanbanLayout(double width, double? height, IReadOnlyList<KanbanSectionDrawing> sections, IReadOnlyList<KanbanCardDrawing> cards)
		: base(width, height)
	{
		Sections = sections;
		Cards = cards;
	}

	internal IReadOnlyList<KanbanSectionDrawing> Sections { get; }

	internal IReadOnlyList<KanbanCardDrawing> Cards { get; }

	/// <summary>The data-look every column's group carries: the config's <c>look</c>.</summary>
	internal string Look { get; init; } = "classic";

	/// <summary>The size of the labels' text in pixels, the theme's <c>fontSize</c>.</summary>
	internal double FontSize { get; init; } = 16;

	/// <summary>Where every column's first card's box starts, below the tallest title.</summary>
	internal double CardsTop { get; init; }

	/// <summary>How much taller than its stack and its padding a column is, for a title taller than the default.</summary>
	internal double TitleExtra { get; init; }

	/// <summary>How far the view box reaches past the drawing.</summary>
	internal double Padding { get; init; }
}

/// <summary>A label at the top left <see cref="X"/> and <see cref="Y"/> of its box, in the space of its group.</summary>
internal readonly struct KanbanLabel(FlowchartLabelBox box, double x, double y)
{
	public FlowchartLabelBox Box { get; } = box;

	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>
/// A column: the <c>g.cluster</c> <c>kanbanSection</c> draws, with its rect and its title above the cards.
/// </summary>
internal sealed class KanbanSectionDrawing(string id, int number, double x, double y, double width, double height, KanbanLabel label)
{
	/// <summary>The column's id, which names its box.</summary>
	public string Id { get; } = id;

	/// <summary>The column's place from 1, which gives its class <c>section-N</c>.</summary>
	public int Number { get; } = number;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public KanbanLabel Label { get; } = label;

	/// <summary>The index of the column's node in the document.</summary>
	public int Index { get; init; }
}

/// <summary>
/// A card: the <c>g.node</c> <c>kanbanItem</c> draws, centred on <see cref="X"/> and <see cref="Y"/>, with its title, its
/// ticket and its assignee, and the line of its priority.
/// </summary>
internal sealed class KanbanCardDrawing(
	string id,
	double x,
	double y,
	double width,
	double height,
	KanbanLabel title,
	KanbanLabel ticket,
	bool ticketLinked,
	KanbanLabel assigned,
	KanbanPriorityLine? priority)
{
	/// <summary>The card's id, which names its box.</summary>
	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public KanbanLabel Title { get; } = title;

	public KanbanLabel Ticket { get; } = ticket;

	/// <summary>Whether the ticket is in the <c>a.kanban-ticket-link</c> that <c>ticketBaseUrl</c> makes.</summary>
	public bool TicketLinked { get; } = ticketLinked;

	public KanbanLabel Assigned { get; } = assigned;

	public KanbanPriorityLine? Priority { get; } = priority;

	/// <summary>The id of the column the card is drawn in.</summary>
	public string Column { get; init; } = "";

	/// <summary>The height of the box the column stacks the card by, which reaches past the rect where a label does.</summary>
	public double Stack { get; init; }

	/// <summary>The index of the card's node in the document. A column that shares its id with another draws the cards of both.</summary>
	public int Index { get; init; }
}

/// <summary>The line down the card's left edge, with the <c>stroke</c> of its priority or none.</summary>
internal readonly struct KanbanPriorityLine(double x, double y1, double y2, string? stroke)
{
	public double X { get; } = x;

	public double Y1 { get; } = y1;

	public double Y2 { get; } = y2;

	public string? Stroke { get; } = stroke;
}
