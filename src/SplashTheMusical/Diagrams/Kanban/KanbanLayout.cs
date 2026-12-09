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
internal readonly record struct KanbanLabel(FlowchartLabelBox Box, double X, double Y);

/// <summary>
/// A column: the <c>g.cluster</c> <c>kanbanSection</c> draws, with its rect and its title above the cards.
/// </summary>
/// <param name="Id">The column's id, which names its box.</param>
/// <param name="Number">The column's place from 1, which gives its class <c>section-N</c>.</param>
internal sealed record KanbanSectionDrawing(string Id, int Number, double X, double Y, double Width, double Height, KanbanLabel Label);

/// <summary>
/// A card: the <c>g.node</c> <c>kanbanItem</c> draws, centred on <see cref="X"/> and <see cref="Y"/>, with its title, its
/// ticket and its assignee, and the line of its priority.
/// </summary>
/// <param name="Id">The card's id, which names its box.</param>
/// <param name="TicketLinked">Whether the ticket is in the <c>a.kanban-ticket-link</c> that <c>ticketBaseUrl</c> makes.</param>
internal sealed record KanbanCardDrawing(
	string Id,
	double X,
	double Y,
	double Width,
	double Height,
	KanbanLabel Title,
	KanbanLabel Ticket,
	bool TicketLinked,
	KanbanLabel Assigned,
	KanbanPriorityLine? Priority)
{
	/// <summary>The id of the column the card is drawn in.</summary>
	public string Column { get; init; } = "";

	/// <summary>The height of the box the column stacks the card by, which reaches past the rect where a label does.</summary>
	public double Stack { get; init; }
}

/// <summary>The line down the card's left edge, with the <c>stroke</c> of its priority or none.</summary>
internal readonly record struct KanbanPriorityLine(double X, double Y1, double Y2, string? Stroke);
