using System.Globalization;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Animations;

/// <summary>A card as the layout draws it: its centre and the height the column stacks it by.</summary>
internal sealed class BoardCard(double x, double y, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Height { get; } = height;
}

/// <summary>
/// A column as the layout draws it: its rect, where its first card's box starts, and where its count is drawn.
/// </summary>
internal sealed class BoardColumn(string id, double x, double y, double width, double height, double cardsTop, ShapePoint count)
{
	public string Id { get; } = id;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double CardsTop { get; } = cardsTop;

	/// <summary>The centre of the pill of the column's count, at the right of its title.</summary>
	public ShapePoint Count { get; } = count;
}

/// <summary>
/// A kanban board as its layout draws it: its columns in order, its cards by their element ids, the cards each column
/// stacks in order, the gap between two cards, and the height a column has for the height of its stack.
/// </summary>
internal sealed class BoardGeometry(IReadOnlyList<BoardColumn> columns, IReadOnlyDictionary<string, BoardCard> cards,
	IReadOnlyDictionary<string, IReadOnlyList<string>> stacks, double gap, Func<double, double> heightOf, double viewBottom, double padding)
{
	public IReadOnlyList<BoardColumn> Columns { get; } = columns;

	public IReadOnlyDictionary<string, BoardCard> Cards { get; } = cards;

	public IReadOnlyDictionary<string, IReadOnlyList<string>> Stacks { get; } = stacks;

	public double Gap { get; } = gap;

	public Func<double, double> HeightOf { get; } = heightOf;

	/// <summary>The bottom of the layout's view box.</summary>
	public double ViewBottom { get; } = viewBottom;

	/// <summary>How far the view box reaches below the lowest column.</summary>
	public double Padding { get; } = padding;
}

/// <summary>
/// The lowering of the <c>move</c> tracks after the layout, to what both players draw: a <c>translate</c> track on each
/// card whose place changes, the moved card to the bottom of its new column and the cards below its old place up by its
/// height, a copy of a column's rect at each greater height it grows to, which fades in as the card slides, and the
/// count of each column's cards on a pill at the right of its title, a pill per count that shows while it holds.
/// </summary>
internal static class AnimationMoves
{
	private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(1);

	/// <summary>Lowers <paramref name="moves"/>, and returns how far the grown columns reach below the view box.</summary>
	public static double Lower(
		IReadOnlyList<AnimationTrack> moves,
		BoardGeometry board,
		List<AnimationTrack> tracks,
		List<MessageOverlay> overlays,
		Func<AnimationElement, string, string> name)
	{
		var elements = new Dictionary<string, AnimationElement>(StringComparer.Ordinal);
		var events = new List<(TimeSpan From, TimeSpan To, AnimationEase Ease, string Card, string Column)>();
		foreach (var track in moves)
		{
			var keys = new List<AnimationKeyframe>();
			foreach (var key in track.Keyframes)
			{
				if (key.Value is AnimationColumn)
				{
					keys.Add(key);
				}
			}

			foreach (var element in track.Elements)
			{
				if (!board.Cards.ContainsKey(element.Id))
				{
					continue;
				}

				elements.TryAdd(element.Id, element);
				for (var i = 0; i < keys.Count; i++)
				{
					// The first key places the card from the start, and each later one of another column slides it.
					var column = ((AnimationColumn)keys[i].Value).Column;
					var stands = i == 0
						? board.Stacks.TryGetValue(column, out var stack) && Holds(stack, element.Id)
						: ((AnimationColumn)keys[i - 1].Value).Column == column;
					if (!stands)
					{
						events.Add((i == 0 ? TimeSpan.Zero : keys[i - 1].At, i == 0 ? TimeSpan.Zero : keys[i].At, keys[i].Ease, element.Id, column));
					}
				}
			}
		}

		var stacks = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var column in board.Columns)
		{
			stacks.Add(column.Id, board.Stacks.TryGetValue(column.Id, out var cards) ? [.. cards] : []);
		}

		var translates = new Dictionary<string, List<AnimationKeyframe>>(StringComparer.Ordinal);
		var counts = new Dictionary<string, List<(TimeSpan At, int Count)>>(StringComparer.Ordinal);
		var heights = new Dictionary<string, double>(StringComparer.Ordinal);
		foreach (var column in board.Columns)
		{
			counts.Add(column.Id, [(TimeSpan.Zero, stacks[column.Id].Count)]);
			heights.Add(column.Id, column.Height);
		}

		var groups = new Dictionary<(TimeSpan From, TimeSpan To), List<(TimeSpan From, TimeSpan To, AnimationEase Ease, string Card, string Column)>>();
		var spans = new List<(TimeSpan From, TimeSpan To)>();
		foreach (var move in events)
		{
			if (!stacks.ContainsKey(move.Column))
			{
				continue;
			}

			if (!groups.TryGetValue((move.From, move.To), out var group))
			{
				groups[(move.From, move.To)] = group = [];
				spans.Add((move.From, move.To));
			}

			group.Add(move);
		}

		spans.Sort((a, b) => a.From != b.From ? a.From.CompareTo(b.From) : a.To.CompareTo(b.To));
		var below = 0.0;
		var positions = Positions(board, stacks);
		foreach (var (from, to) in spans)
		{
			var group = groups[(from, to)];
			var ease = group[0].Ease;
			foreach (var (_, _, _, card, column) in group)
			{
				foreach (var stack in stacks.Values)
				{
					stack.Remove(card);
				}

				stacks[column].Add(card);
			}

			var after = Positions(board, stacks);
			foreach (var (card, place) in after)
			{
				if (positions[card] == place)
				{
					continue;
				}

				if (!translates.TryGetValue(card, out var keys))
				{
					translates[card] = keys = [];
				}

				keys.Add(new(from, Point(positions[card]), AnimationEase.Linear));
				keys.Add(new(to, Point(place), ease));
			}

			var middle = from + ((to - from) / 2);
			foreach (var column in board.Columns)
			{
				var count = stacks[column.Id].Count;
				if (counts[column.Id][^1].Count != count)
				{
					counts[column.Id].Add((middle, count));
				}

				var stacked = 0.0;
				foreach (var card in stacks[column.Id])
				{
					stacked += board.Cards[card].Height + board.Gap;
				}

				var height = board.HeightOf(stacked);
				if (height > heights[column.Id] + 0.001)
				{
					heights[column.Id] = height;
					var owner = new AnimationElement(column.Id, AnimationElementKind.Group);
					var grown = Add(overlays, new MessageOverlay(name(owner, "grow"), owner, MessageOverlayKind.Grow)
					{
						Box = (column.X, column.Y, column.Width, height),
					});
					Add(tracks, grown.Id, AnimationProperty.Opacity, to > from
						? [new(TimeSpan.Zero, Number(0), AnimationEase.Linear), new(from, Number(0), AnimationEase.Linear), new(to, Number(1), AnimationEase.EaseOut)]
						: [new(TimeSpan.Zero, Number(1), AnimationEase.Linear)]);
					below = Math.Max(below, column.Y + height + board.Padding - board.ViewBottom);
				}
			}

			positions = after;
		}

		foreach (var (card, keys) in translates)
		{
			Add(tracks, card, elements.TryGetValue(card, out var element) ? element : new AnimationElement(card, AnimationElementKind.Node), AnimationProperty.Translate, keys);
		}

		foreach (var column in board.Columns)
		{
			var owner = new AnimationElement(column.Id, AnimationElementKind.Group);
			var changes = counts[column.Id];
			for (var k = 0; k < changes.Count; k++)
			{
				var pill = Add(overlays, new MessageOverlay(name(owner, "count"), owner, MessageOverlayKind.Token)
				{
					Token = new AnimationToken(changes[k].Count.ToString(CultureInfo.InvariantCulture), null),
					Start = (column.Count.X, column.Count.Y),
				});
				var shown = new List<AnimationKeyframe>();
				if (k == 0)
				{
					shown.Add(new(TimeSpan.Zero, Number(1), AnimationEase.Linear));
				}
				else
				{
					shown.Add(new(TimeSpan.Zero, Number(0), AnimationEase.Linear));
					shown.Add(new(changes[k].At, Number(0), AnimationEase.Linear));
					shown.Add(new(changes[k].At + Step, Number(1), AnimationEase.Linear));
				}

				if (k + 1 < changes.Count)
				{
					shown.Add(new(changes[k + 1].At, Number(1), AnimationEase.Linear));
					shown.Add(new(changes[k + 1].At + Step, Number(0), AnimationEase.Linear));
				}

				Add(tracks, pill.Id, AnimationProperty.Opacity, shown);
			}
		}

		return below;
	}

	/// <summary>How far each card is from where the layout draws it, with the columns stacking <paramref name="stacks"/>.</summary>
	private static Dictionary<string, (double X, double Y)> Positions(BoardGeometry board, Dictionary<string, List<string>> stacks)
	{
		var places = new Dictionary<string, (double X, double Y)>(StringComparer.Ordinal);
		foreach (var column in board.Columns)
		{
			var y = column.CardsTop;
			foreach (var id in stacks[column.Id])
			{
				var card = board.Cards[id];
				var centre = y + (card.Height / 2);
				places[id] = (Round(column.X + (column.Width / 2) - card.X), Round(centre - card.Y));
				y = centre + (card.Height / 2) + board.Gap;
			}
		}

		return places;
	}

	private static bool Holds(IReadOnlyList<string> stack, string card)
	{
		for (var i = 0; i < stack.Count; i++)
		{
			if (stack[i] == card)
			{
				return true;
			}
		}

		return false;
	}

	private static AnimationPoint Point((double X, double Y) offset) => new(offset.X, offset.Y);

	private static MessageOverlay Add(List<MessageOverlay> overlays, MessageOverlay overlay)
	{
		overlays.Add(overlay);
		return overlay;
	}

	private static void Add(List<AnimationTrack> tracks, string id, AnimationProperty property, List<AnimationKeyframe> keys) =>
		Add(tracks, id, new AnimationElement(id, AnimationElementKind.Overlay), property, keys);

	private static void Add(List<AnimationTrack> tracks, string target, AnimationElement element, AnimationProperty property, List<AnimationKeyframe> keys)
	{
		var sorted = new List<(AnimationKeyframe Key, int Index)>(keys.Count);
		for (var i = 0; i < keys.Count; i++)
		{
			sorted.Add((keys[i], i));
		}

		sorted.Sort((a, b) => a.Key.At != b.Key.At ? a.Key.At.CompareTo(b.Key.At) : a.Index.CompareTo(b.Index));
		var kept = new List<AnimationKeyframe>(keys.Count);
		foreach (var (key, _) in sorted)
		{
			if (kept.Count > 0 && key.At <= kept[^1].At)
			{
				var merged = kept[^1] with { Value = key.Value };
				kept[^1] = merged;
				continue;
			}

			kept.Add(key);
		}

		if (kept.Count == 0)
		{
			return;
		}

		tracks.Add(new AnimationTrack
		{
			Target = target,
			Elements = [element],
			Property = property,
			Keyframes = kept,
			Begin = kept[0].At,
			End = kept[^1].At,
		});
	}

	private static double Round(double value) => Math.Round(value, 3);

	private static AnimationNumber Number(double value) => new(value);
}
