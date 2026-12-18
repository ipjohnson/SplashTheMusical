using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Kanban;

/// <summary>
/// What an animation names on a kanban board: each column as a group and each card as a node, by its id or its label,
/// in the order <see cref="KanbanData"/> gives them. A card or a column whose id an earlier one has is no target.
/// </summary>
internal static class KanbanAnimation
{
	/// <summary>How far left of its column's right edge a count's pill is centred.</summary>
	private const double CountInset = 18;

	public static AnimationScope Scope(KanbanDocument document)
	{
		List<KanbanDataNode> nodes;
		try
		{
			nodes = KanbanData.From(document).Nodes;
		}
		catch (MermaidParseException)
		{
			return AnimationScope.None("kanban");
		}

		var seen = new HashSet<string>(StringComparer.Ordinal);
		var elements = new List<ScopeElement>();
		var columns = new List<ScopeElement>();
		var cards = new Dictionary<string, IReadOnlyList<ScopeElement>>(StringComparer.Ordinal);
		List<ScopeElement>? stack = null;
		foreach (var node in nodes)
		{
			if (node.IsGroup)
			{
				stack = null;
			}

			if (!seen.Add(node.Id))
			{
				continue;
			}

			if (node.IsGroup)
			{
				var column = new ScopeElement(new AnimationElement(node.Id, AnimationElementKind.Group), node.Id, node.Label, null, null, []);
				elements.Add(column);
				columns.Add(column);
				cards[node.Id] = stack = [];
				continue;
			}

			var classes = node.CssClasses?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];
			var card = new ScopeElement(new AnimationElement(node.Id, AnimationElementKind.Node), node.Id, node.Label, null, null, classes);
			elements.Add(card);
			stack?.Add(card);
		}

		ScopeElement? busiest = null;
		var most = 0;
		foreach (var column in columns)
		{
			var count = cards[column.Element.Id].Count;
			if (busiest is null || count > most)
			{
				busiest = column;
				most = count;
			}
		}

		return AnimationScope.Graph(
			"kanban board",
			elements,
			new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal),
			new ScopeWords("card", "link", "card or column"),
			board: new AnimationBoard(columns, cards),
			biggest: busiest is null ? [] : [busiest]);
	}

	/// <summary>Each card a position, column by column, and each column with its first card or alone when it has none.</summary>
	public static AnimationOrder Order(AnimationScope scope)
	{
		var positions = new List<List<ScopeElement>>();
		if (scope.Board is not { } board)
		{
			return new AnimationOrder([], []);
		}

		foreach (var column in board.Columns)
		{
			var cards = board.Cards[column.Element.Id];
			positions.Add(cards.Count > 0 ? [column, cards[0]] : [column]);
			for (var i = 1; i < cards.Count; i++)
			{
				positions.Add([cards[i]]);
			}
		}

		return new AnimationOrder([.. positions], []);
	}

	/// <summary>The busiest column, which <c>point</c> rings, or <c>null</c> for a board without columns.</summary>
	public static PointPick? Point(AnimationScope scope) => scope.Biggest is [var busiest] ? PointPick.Of([busiest]) : null;

	/// <summary>Where a card or a column is drawn: a card's rect, and a column's rect anchored at its title.</summary>
	public static AttentionPlace? Place(KanbanLayout layout, AnimationElement element)
	{
		if (element.Kind == AnimationElementKind.Group)
		{
			return SectionWithId(layout, element.Id) is { } section
				? new AttentionPlace(
					new ShapeBounds(section.X, section.Y, section.X + section.Width, section.Y + section.Height),
					new ShapeBounds(section.X, section.Y, section.X + section.Width, layout.CardsTop))
				: null;
		}

		KanbanCardDrawing? card = null;
		foreach (var drawn in layout.Cards)
		{
			if (drawn.Id == element.Id)
			{
				card = drawn;
				break;
			}
		}

		if (card is null)
		{
			return null;
		}

		var box = new ShapeBounds(card.X - (card.Width / 2), card.Y - (card.Height / 2), card.X + (card.Width / 2), card.Y + (card.Height / 2));
		return new AttentionPlace(box, box);
	}

	private static KanbanSectionDrawing? SectionWithId(KanbanLayout layout, string id)
	{
		foreach (var section in layout.Sections)
		{
			if (section.Id == id)
			{
				return section;
			}
		}

		return null;
	}

	/// <summary>The board as the layout draws it, for <c>move</c>.</summary>
	public static BoardGeometry Board(KanbanLayout layout)
	{
		var columns = new List<BoardColumn>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var section in layout.Sections)
		{
			if (seen.Add(section.Id))
			{
				var title = section.Label;
				var count = new ShapePoint(section.X + section.Width - CountInset, title.Box.HasText ? title.Y + (title.Box.Height / 2) : section.Y + 14);
				columns.Add(new BoardColumn(section.Id, section.X, section.Y, section.Width, section.Height, layout.CardsTop, count));
			}
		}

		var cards = new Dictionary<string, BoardCard>(StringComparer.Ordinal);
		var stacks = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var column in columns)
		{
			stacks.Add(column.Id, []);
		}

		foreach (var card in layout.Cards)
		{
			if (stacks.TryGetValue(card.Column, out var stack) && cards.TryAdd(card.Id, new BoardCard(card.X, card.Y, card.Stack)))
			{
				stack.Add(card.Id);
			}
		}

		var extra = layout.TitleExtra;
		var bottom = layout.ViewBox is { } view ? view.Y + view.Height : 0;
		var stackLists = new Dictionary<string, IReadOnlyList<string>>(stacks.Count, StringComparer.Ordinal);
		foreach (var (id, stack) in stacks)
		{
			stackLists.Add(id, stack);
		}

		return new BoardGeometry(
			columns,
			cards,
			stackLists,
			KanbanLayoutStep.CardGap,
			stack => KanbanLayoutStep.ColumnHeight(stack, extra),
			bottom,
			layout.Padding);
	}
}
