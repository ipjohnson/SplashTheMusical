namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// A short fluent way to build a <see cref="KanbanDocument"/> for the common case: columns, each followed by its cards.
/// A column is indented two spaces and a card four, and each has its text in square brackets. For other indentation,
/// shapes, icons and classes, add <see cref="KanbanNode"/>s to <see cref="KanbanDocument.Nodes"/>.
/// </summary>
/// <example>
/// <code>
/// var document = new KanbanBuilder()
///     .Column("todo", "To do")
///     .Card("docs", "Write the documentation", assigned: "knsv", ticket: "MC-2037", priority: "High")
///     .Column("done", "Done")
///     .Card("tests", "Write the tests")
///     .Build();
/// </code>
/// </example>
public sealed class KanbanBuilder
{
	private const int ColumnIndent = 2;
	private const int CardIndent = 4;

	private readonly KanbanDocument _document = new();

	/// <summary>Adds the column <c>id[text]</c>, or <c>[text]</c> when <paramref name="id"/> is <c>null</c>, whose id is then its text.</summary>
	public KanbanBuilder Column(string? id, string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		_document.Nodes.Add(new KanbanNode(ColumnIndent, id, text) { Shape = KanbanNodeShape.Rect });
		return this;
	}

	/// <summary>Adds the card <c>id[text]</c> to the last column, with a <c>@{ }</c> block of the values that are not <c>null</c>.</summary>
	public KanbanBuilder Card(string? id, string text, string? assigned = null, string? ticket = null, string? priority = null)
	{
		ArgumentNullException.ThrowIfNull(text);
		if (_document.Nodes.Count == 0)
		{
			throw new InvalidOperationException("A card follows a column.");
		}

		KanbanMetadata? metadata = null;
		if (assigned is not null || ticket is not null || priority is not null)
		{
			metadata = new KanbanMetadata { Assigned = assigned, Ticket = ticket, Priority = priority };
		}

		_document.Nodes.Add(new KanbanNode(CardIndent, id, text) { Shape = KanbanNodeShape.Rect, Metadata = metadata });
		return this;
	}

	public KanbanDocument Build() => _document;
}
