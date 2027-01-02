using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places the chains of a figure. Two chains are two halves of one width that close in from the left and from the right,
/// and what sits in both stands on the seam between them. One chain is frames inside frames.
/// </summary>
/// <remarks>
/// <para>
/// A block that holds a shared one is open at the seam. Any other block that holds some is a closed frame, and ends before
/// the seam as a card does. Each frame stands <see cref="Inset"/> inside the one around it.
/// </para>
/// <para>
/// Both halves are filled from the top down. At a shared block the half that is there first waits for the other one, and
/// the last blocks of both end together. <see cref="FigureNestOrder"/> gives the order of the shared blocks.
/// </para>
/// <para>
/// A figure with edges has more room around each block, where <see cref="FigureNestRouter"/> draws them.
/// </para>
/// </remarks>
internal sealed class FigureNestPlacer
{
	private const double Grid = 4;
	private const double LeastHalf = 400;
	private const double LeastOne = 400;
	private const double MostOne = 800;

	/// <summary>The width of a block on the seam, when its words need no more.</summary>
	private const double SharedWidth = 260;

	/// <summary>The least width of a card, and of the words of a frame.</summary>
	private const double LeastWidth = 208;

	/// <summary>The widest that a block gets for a long word.</summary>
	private const double MostWordWidth = 304;

	/// <summary>The gap between two blocks, and between a block and the sides of its frame or the seam, in a figure without edges.</summary>
	private const double UsualGap = 16;

	/// <summary>The gap between the words of a frame and what it holds, in a figure without edges.</summary>
	private const double UsualHeadGap = 8;
	private const double HeadingGap = 8;

	/// <summary>The gap between the seam and the words of a frame at its right, which the words have from a border too.</summary>
	private const double SeamGap = 8;

	private readonly FigureDocument _document;
	private readonly Checkpoint _checkpoint;
	private readonly FigureTexts _texts;
	private readonly FigureCards _cards;
	private FigurePlaces _places = new(FigureDirection.Down);
	private FigureNestPlaces _nest = new();

	/// <summary>The room for the edges, or <c>null</c> for a figure without one.</summary>
	private FigureNestRoom? _room;

	// What each block holds, in every chain.
	private readonly Dictionary<FigureBlock, List<FigureBlock>> _held = [];

	// The place of each block that stands on the seam, from the top.
	private readonly Dictionary<FigureBlock, int> _onSeam = [];
	private readonly Dictionary<FigureBlock, double> _leastWidths = [];

	public FigureNestPlacer(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		_document = document;
		_checkpoint = context.Checkpoint;
		var family = Mermaid.FontFamily(context.Config);
		_texts = new FigureTexts(context.TextMeasurer, family, _checkpoint);
		_cards = new FigureCards(document, _texts, DiagramTones.Of(context), family, context.TextMeasurer);
		foreach (var nest in document.Nests)
		{
			AddHeld(nest.Blocks);
		}
	}

	public FigureTexts Texts => _texts;

	/// <summary>The distance between the sides of a frame and what it holds, and between the seam and a card.</summary>
	private double Inset => _room?.Gap ?? UsualGap;

	/// <summary>The gap between two blocks.</summary>
	private double Gap => _room?.Gap ?? UsualGap;

	/// <summary>The gap between the words of a frame and what it holds.</summary>
	private double HeadGap => _room?.Gap ?? UsualHeadGap;

	/// <summary>Places the one chain or the two of a figure.</summary>
	/// <param name="room">The room for the edges, or <c>null</c> for none.</param>
	/// <exception cref="ArgumentException">The figure has more chains, or two that no order of the shared blocks fits, which no parse gives.</exception>
	public FigurePlaces Place(FigureNestRoom? room)
	{
		_room = room;
		_nest = new FigureNestPlaces();
		_places = new FigurePlaces(FigureDirection.Down) { Nest = _nest };
		_onSeam.Clear();
		return _document.Nests.Count switch
		{
			1 => PlaceOne(_document.Nests[0]),
			2 => PlaceTwo(_document.Nests[0], _document.Nests[1]),
			_ => throw new ArgumentException($"A figure has one chain or two, and this one has {_document.Nests.Count}.", nameof(room)),
		};
	}

	/// <summary>The room for the text of an edge over a block, beside the gap there.</summary>
	private double Above(FigureBlock block) => _room?.Above.GetValueOrDefault(block) ?? 0;

	/// <summary>The same under the last block that a frame holds.</summary>
	private double Under(FigureBlock block) => _room?.Under.GetValueOrDefault(block) ?? 0;

	private void AddHeld(List<FigureNested> blocks)
	{
		foreach (var nested in blocks)
		{
			_checkpoint.Check();
			if (!_held.TryGetValue(nested.Block, out var held))
			{
				held = [];
				_held.Add(nested.Block, held);
				_leastWidths.Add(nested.Block, Math.Max(LeastWidth, Math.Min(MostWordWidth, _cards.WordWidth(nested.Block))));
			}

			foreach (var inner in nested.Held)
			{
				if (!held.Contains(inner.Block))
				{
					held.Add(inner.Block);
				}
			}

			AddHeld(nested.Held);
		}
	}

	private FigurePlaces PlaceOne(FigureNest nest)
	{
		var blocks = nest.Blocks.ConvertAll(static nested => nested.Block);
		var width = FigureCards.Up(Math.Max(Math.Clamp(UsualWidth(blocks), LeastOne, MostOne), WidthIn(blocks)));
		var heading = Heading(nest.Heading, width);
		AddHeading(heading, 0, heading.Height);
		_places.Width = width;
		_places.Height = PlaceIn(blocks, 0, Top(heading.Height), width, 0);
		return _places;
	}

	private FigurePlaces PlaceTwo(FigureNest first, FigureNest second)
	{
		var order = FigureNestOrder.Of(first, second, FigureChains.Shared(_document.Nests), _checkpoint, out _, out _)
			?? throw new ArgumentException("No order of the shared blocks of a figure's chains keeps each block around what it holds.", nameof(second));
		for (var i = 0; i < order.Count; i++)
		{
			_onSeam.Add(order[i], i);
		}

		var shared = SharedWidth;
		foreach (var block in order)
		{
			shared = Math.Max(shared, WidthOf(block));
		}

		shared = FigureCards.Up(shared);
		var (left, right) = (new Half(FigureNestOpening.Right, Gap), new Half(FigureNestOpening.Left, Gap));
		Plan(left, first.Blocks.ConvertAll(static nested => nested.Block), 0);
		Plan(right, second.Blocks.ConvertAll(static nested => nested.Block), 0);
		var half = FigureCards.Up(Math.Max(LeastHalf, Math.Max(WidthOf(left, shared), WidthOf(right, shared))));
		var (leftHeading, rightHeading) = (Heading(first.Heading, half - Inset), Heading(second.Heading, half - Inset));
		var heading = Math.Max(leftHeading.Height, rightHeading.Height);
		AddHeading(leftHeading, 0, heading);
		AddHeading(rightHeading, half, heading);
		_nest.Seam = half;
		_places.Width = 2 * half;
		left.Y = right.Y = Top(heading);
		foreach (var block in order)
		{
			Fill(left, half);
			Fill(right, half);
			var y = Math.Max(left.Next, right.Next) + Above(block);
			var bottom = PlaceShared(block, half - (shared / 2), y, shared, Math.Max(left.Level, right.Level));
			left.End(bottom);
			right.End(bottom);
		}

		Fill(left, half);
		Fill(right, half);
		_places.Height = Math.Max(left.Y, right.Y);
		left.Last?.StretchTo(_places.Height);
		right.Last?.StretchTo(_places.Height);
		return _places;
	}

	/// <summary>The top of what stands under headings of a height.</summary>
	private double Top(double heading) =>
		heading > 0 ? FigureCards.Up(heading + (_room is null ? HeadingGap : Gap), Grid) + (_room?.Top ?? 0) : 0;

	private FigureLines Heading(string? text, double width) => _texts.Wrap(FigureTextKind.Heading, FigureTexts.Runs(text), width);

	private void AddHeading(FigureLines lines, double x, double bottom)
	{
		if (lines.Lines.Count > 0)
		{
			_places.Labels.Add(new FigureLabel(lines, x, bottom - lines.Height));
		}
	}

	/// <summary>The least width of a block with all that is in it, each inside the other.</summary>
	private double WidthOf(FigureBlock block) => Math.Max(_leastWidths[block], _held[block].Count == 0 ? 0 : WidthIn(_held[block]) + (2 * Inset));

	private double WidthIn(List<FigureBlock> blocks)
	{
		var width = 0.0;
		foreach (var block in blocks)
		{
			width = Math.Max(width, WidthOf(block));
		}

		return width;
	}

	/// <summary>The width at which the cards of each block stand beside each other.</summary>
	private double UsualWidth(List<FigureBlock> blocks)
	{
		var (width, cards) = (0.0, 0);
		foreach (var block in blocks)
		{
			cards = _held[block].Count == 0 ? cards + 1 : 0;
			width = Math.Max(width, (cards * (LeastWidth + Gap)) - Gap);
			width = Math.Max(width, _held[block].Count == 0 ? 0 : UsualWidth(_held[block]) + (2 * Inset));
		}

		return width;
	}

	/// <summary>The least width of a half in which its blocks and the halves of the shared ones have room.</summary>
	private double WidthOf(Half half, double shared)
	{
		var width = 0.0;
		foreach (var step in half.Steps)
		{
			if (step.Kind != StepKind.Close)
			{
				var inside = step.Kind switch
				{
					StepKind.Open => _leastWidths[step.Blocks[0]] + SeamGap,
					StepKind.Meet => shared / 2,
					_ => WidthIn(step.Blocks) + Inset,
				};
				width = Math.Max(width, (step.Level * Inset) + inside);
			}
		}

		return width;
	}

	private bool ReachesSeam(FigureBlock block) => _onSeam.ContainsKey(block) || _held[block].Exists(ReachesSeam);

	/// <summary>The blocks with those that reach the seam in the order of the shared ones. Every other block keeps its place.</summary>
	private List<FigureBlock> InOrder(List<FigureBlock> blocks)
	{
		var reaching = blocks.FindAll(ReachesSeam);
		reaching.Sort((a, b) => FirstOnSeam(a).CompareTo(FirstOnSeam(b)));
		var next = 0;
		return blocks.ConvertAll(block => ReachesSeam(block) ? reaching[next++] : block);
	}

	private int FirstOnSeam(FigureBlock block)
	{
		if (_onSeam.TryGetValue(block, out var place))
		{
			return place;
		}

		var first = int.MaxValue;
		foreach (var held in _held[block])
		{
			first = Math.Min(first, FirstOnSeam(held));
		}

		return first;
	}

	/// <summary>Writes down in which order a half is filled.</summary>
	private void Plan(Half half, List<FigureBlock> blocks, int level)
	{
		foreach (var block in InOrder(blocks))
		{
			_checkpoint.Check();
			if (_onSeam.ContainsKey(block))
			{
				half.Steps.Add(new Step(StepKind.Meet, [block], level));
			}
			else if (ReachesSeam(block))
			{
				half.Steps.Add(new Step(StepKind.Open, [block], level));
				Plan(half, _held[block], level + 1);
				half.Steps.Add(new Step(StepKind.Close, [block], level));
			}
			else if (half.Steps.Count > 0 && half.Steps[^1] is { Kind: StepKind.Closed } last && last.Level == level)
			{
				last.Blocks.Add(block);
			}
			else
			{
				half.Steps.Add(new Step(StepKind.Closed, [block], level));
			}
		}
	}

	/// <summary>Places the blocks of a half down to the next shared one, or to its end.</summary>
	private void Fill(Half half, double seam)
	{
		var isLeft = half.Opening == FigureNestOpening.Right;
		for (; half.At < half.Steps.Count && half.Steps[half.At].Kind != StepKind.Meet; half.At++)
		{
			_checkpoint.Check();
			var step = half.Steps[half.At];
			var (x, right) = isLeft ? (step.Level * Inset, seam) : (seam, (2 * seam) - (step.Level * Inset));
			if (step.Kind == StepKind.Open)
			{
				var textLeft = isLeft ? x : x + SeamGap;
				var y = half.Next + Above(step.Blocks[0]);
				var head = Head(step.Blocks[0], textLeft, y, right - textLeft);
				var frame = new FigureNestFrame(head, new FigureBox(x, y, right - x, head.Box.Height), half.Opening, step.Level, isShared: false);
				_nest.Frames.Add(frame);
				half.Open.Add(frame);
				half.Start(head.Box.Bottom);
				half.Level = step.Level + 1;
			}
			else if (step.Kind == StepKind.Close)
			{
				var frame = half.Open[^1];
				half.Open.RemoveAt(half.Open.Count - 1);
				half.End(half.Y + Inset + Under(frame.Block));
				frame.StretchTo(half.Y);
				half.Level = step.Level;
				half.Last = step.Level == 0 ? frame : half.Last;
			}
			else
			{
				var (from, frames) = (isLeft ? x : x + Inset, _nest.Frames.Count);
				half.End(PlaceIn(step.Blocks, from, half.Next, right - (isLeft ? Inset : 0) - from, step.Level));
				half.Last = step.Level == 0 && _held[step.Blocks[^1]].Count > 0 ? _nest.Frames.Find(frame => ReferenceEquals(frame.Block, step.Blocks[^1])) : step.Level == 0 ? null : half.Last;
			}
		}

		if (half.At < half.Steps.Count)
		{
			half.Last = half.Steps[half.At].Level == 0 ? null : half.Last;
			half.At++;
		}
	}

	/// <summary>Places blocks under each other, and cards that follow each other side by side where two have room. Returns the bottom of the last.</summary>
	private double PlaceIn(List<FigureBlock> blocks, double x, double y, double width, int level)
	{
		var bottom = y;
		for (var i = 0; i < blocks.Count;)
		{
			y = i == 0 ? y : bottom + Gap;
			if (_held[blocks[i]].Count > 0)
			{
				bottom = PlaceClosed(blocks[i], x, y + Above(blocks[i]), width, level, isShared: false);
				i++;
				continue;
			}

			var (end, least) = (i, LeastWidth);
			for (; end < blocks.Count && _held[blocks[end]].Count == 0; end++)
			{
				least = Math.Max(least, _leastWidths[blocks[end]]);
			}

			var columns = (int)Math.Clamp(Math.Floor((width + Gap) / (least + Gap)), 1, end - i);
			bottom = PlaceCards(blocks.GetRange(i, end - i), columns, x, y, width);
			i = end;
		}

		return bottom;
	}

	private double PlaceCards(List<FigureBlock> blocks, int columns, double x, double y, double width)
	{
		var cardWidth = Math.Floor((width - ((columns - 1) * Gap)) / columns / Grid) * Grid;
		var bottom = y;
		for (var i = 0; i < blocks.Count; i += columns)
		{
			_checkpoint.Check();
			var row = blocks.GetRange(i, Math.Min(columns, blocks.Count - i));
			var (above, height) = (0.0, 0.0);
			foreach (var block in row)
			{
				above = Math.Max(above, Above(block));
			}

			y = (i == 0 ? y : bottom + Gap) + above;
			var cards = row.ConvertAll(block => _cards.Measure(block, cardWidth));
			foreach (var card in cards)
			{
				height = Math.Max(height, card.Height);
			}

			for (var j = 0; j < cards.Count; j++)
			{
				FigureCards.Stretch(cards[j], height);
				_nest.Cards.Add(new FigurePlacedBlock(cards[j], x + (j * (cardWidth + Gap)), y));
			}

			bottom = y + height;
		}

		return bottom;
	}

	/// <summary>Places a block with a border all around it and what it holds. Returns its bottom.</summary>
	private double PlaceClosed(FigureBlock block, double x, double y, double width, int level, bool isShared)
	{
		_checkpoint.Check();
		var head = Head(block, x, y, width);
		var frame = new FigureNestFrame(head, new FigureBox(x, y, width, head.Box.Height), FigureNestOpening.None, level, isShared);
		_nest.Frames.Add(frame);
		var bottom = PlaceIn(_held[block], x + Inset, head.Box.Bottom, width - (2 * Inset), level + 1) + Inset + Under(block);
		frame.StretchTo(bottom);
		return bottom;
	}

	private double PlaceShared(FigureBlock block, double x, double y, double width, int level)
	{
		if (_held[block].Count > 0)
		{
			return PlaceClosed(block, x, y, width, level, isShared: true);
		}

		var placed = new FigurePlacedBlock(_cards.Measure(block, width), x, y);
		_nest.Shared.Add(placed);
		return placed.Box.Bottom;
	}

	/// <summary>The words of a frame, in a box that ends where what it holds may start.</summary>
	private FigurePlacedBlock Head(FigureBlock block, double x, double y, double width)
	{
		var card = _cards.Measure(block, width);
		var bottom = 0.0;
		foreach (var label in card.Labels)
		{
			bottom = Math.Max(bottom, label.Box.Bottom);
		}

		foreach (var mark in card.Marks)
		{
			bottom = Math.Max(bottom, mark.Box.Bottom);
		}

		card.Height = FigureCards.Up(bottom + HeadGap, Grid);
		return new FigurePlacedBlock(card, x, y);
	}

	private enum StepKind
	{
		/// <summary>A frame that is open at the seam starts.</summary>
		Open,

		/// <summary>Blocks that no shared one is in, which end before the seam.</summary>
		Closed,

		/// <summary>A shared block.</summary>
		Meet,

		/// <summary>The last frame that started ends.</summary>
		Close,
	}

	/// <param name="level">How many frames are around the blocks.</param>
	private sealed class Step(StepKind kind, List<FigureBlock> blocks, int level)
	{
		public StepKind Kind { get; } = kind;

		public List<FigureBlock> Blocks { get; } = blocks;

		public int Level { get; } = level;
	}

	/// <summary>A half, as far as it is filled.</summary>
	/// <param name="opening">The side at which its frames are open.</param>
	/// <param name="gap">The gap between two blocks.</param>
	private sealed class Half(FigureNestOpening opening, double gap)
	{
		private bool _isAtStart = true;

		public FigureNestOpening Opening { get; } = opening;

		public List<Step> Steps { get; } = [];

		/// <summary>The step that is next.</summary>
		public int At { get; set; }

		/// <summary>The frames that have not ended.</summary>
		public List<FigureNestFrame> Open { get; } = [];

		/// <summary>How many frames are around what comes next.</summary>
		public int Level { get; set; }

		/// <summary>The bottom of what stands in the half.</summary>
		public double Y { get; set; }

		/// <summary>The top of what comes next.</summary>
		public double Next => _isAtStart ? Y : Y + gap;

		/// <summary>The last block that no frame is around, or <c>null</c> when it holds none or stands on the seam.</summary>
		public FigureNestFrame? Last { get; set; }

		/// <summary>Goes on under the words of a frame, which leave a gap of their own.</summary>
		public void Start(double y) => (Y, _isAtStart) = (y, true);

		/// <summary>Goes on under a block.</summary>
		public void End(double y) => (Y, _isAtStart) = (y, false);
	}
}
