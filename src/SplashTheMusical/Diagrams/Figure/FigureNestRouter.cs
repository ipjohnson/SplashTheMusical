using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places the blocks of a figure's chains with <see cref="FigureNestPlacer"/>, and draws the edges between them with
/// <see cref="FigureNestGrid"/>, with their texts. A figure without an edge has the placer's places.
/// </summary>
/// <remarks>
/// The blocks are placed again with more room when a line finds no way or a text no place, each time in a round of its
/// own. A line that found none goes before the others in the next round. What still finds none is left out and reported.
/// </remarks>
internal sealed partial class FigureNestRouter
{
	private const double Grid = 4;

	/// <summary>The rounds in which everything that has no place may ask for more room.</summary>
	private const int MostRounds = 32;

	/// <summary>The rounds in which one line, or one text, may find no place before it is left out.</summary>
	private const int MostTries = 8;
	private const double GapStep = 8;
	private const double MostGap = 48;

	/// <summary>Half the gap in a level line where an upright one crosses it.</summary>
	private const double GapHalf = 4;

	/// <summary>The room between a line and the end of the picture.</summary>
	private const double Margin = 4;

	/// <summary>The part of its width that a text may be drawn wider than it is measured, in a font without a width table.</summary>
	private const double TextSlack = 0.05;

	private readonly FigureDocument _document;
	private readonly DiagramRenderContext _context;
	private readonly Checkpoint _checkpoint;
	private readonly FigureNestPlacer _placer;
	private readonly FigureNestRoom _room = new();
	private readonly List<Edge> _edges = [];
	private readonly Dictionary<FigureBlock, List<FigureBlock>> _holders;

	// The blocks in each block, and those of each chain that no block holds.
	private readonly Dictionary<FigureBlock, List<FigureBlock>> _held = [];
	private readonly List<List<FigureBlock>> _outermost = [];

	// What holds for the places of one round.
	private FigurePlaces _places = null!;
	private FigureNestPlaces _nest = null!;
	private readonly Dictionary<FigureBlock, FigureBox> _boxes = [];

	private FigureNestRouter(FigureDocument document, DiagramRenderContext context)
	{
		_document = document;
		_context = context;
		_checkpoint = context.Checkpoint;
		_placer = new FigureNestPlacer(document, context);
		_holders = FigureChains.Holders(document.Nests);
		foreach (var (block, holders) in _holders)
		{
			foreach (var holder in holders)
			{
				if (!_held.TryGetValue(holder, out var held))
				{
					held = [];
					_held.Add(holder, held);
				}

				held.Add(block);
			}
		}

		var blocks = new Dictionary<string, FigureBlock>(StringComparer.Ordinal);
		foreach (var block in FigureChains.Blocks(document.Nests))
		{
			foreach (var name in block.Names)
			{
				_ = blocks.TryAdd(name.Text, block);
			}
		}

		var tones = DiagramTones.Of(context);
		foreach (var nest in document.Nests)
		{
			_outermost.Add(nest.Blocks.ConvertAll(static nested => nested.Block));
			foreach (var source in nest.Edges)
			{
				_checkpoint.Check();
				var (from, to) = (BlockOf(source, 0, blocks), BlockOf(source, 1, blocks));
				var (aroundFrom, aroundTo) = (FigureChains.Around(_holders, from), FigureChains.Around(_holders, to));
				if (ReferenceEquals(from, to) || aroundFrom.Contains(to) || aroundTo.Contains(from))
				{
					throw new ArgumentException($"An edge of a figure's nesting joins '{from.Display}' and '{to.Display}', and one of them is the other or holds it.", nameof(document));
				}

				var hasSign = tones[FigureTones.OfKind(document, source.Kind)].Sign != ToneSign.None;
				_edges.Add(new Edge(source, from, to, aroundFrom, aroundTo, Wraps(source.Text), hasSign ? FigureTones.SignRoom : 0));
			}
		}
	}

	/// <summary>The places of the blocks, with the lines of the edges and their texts.</summary>
	/// <exception cref="ArgumentException">The figure has chains or an edge that no parse gives.</exception>
	public static FigurePlaces Route(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return document.Nests.Exists(static nest => nest.Edges.Count > 0)
			? new FigureNestRouter(document, context).Place()
			: new FigureNestPlacer(document, context).Place(null);
	}

	private static FigureBlock BlockOf(FigureChain edge, int stop, Dictionary<string, FigureBlock> blocks) =>
		edge.Stops.Count == 2 && edge.Stops[stop].Ends is [{ Kind: FigureEndKind.Block } end] && blocks.TryGetValue(end.Names[0], out var block)
			? block
			: throw new ArgumentException("An edge of a figure's nesting joins two blocks of its chains by their names.", nameof(edge));

	private FigurePlaces Place()
	{
		var order = new List<Edge>(_edges);
		for (var round = 1; ; round++)
		{
			_checkpoint.Check();
			PlaceBlocks();
			if (!Draw(order, isLast: round >= MostRounds))
			{
				continue;
			}

			if (PlaceTexts(isLast: round >= MostRounds))
			{
				break;
			}

			// The lines that keep room for their texts find their ways before the others.
			var apart = order.FindAll(static edge => edge.IsApart);
			_ = order.RemoveAll(static edge => edge.IsApart);
			order.InsertRange(0, apart);
		}

		Finish();
		return _places;
	}

	private void PlaceBlocks()
	{
		_places = _placer.Place(_room);
		_nest = _places.Nest!;
		_boxes.Clear();
		foreach (var card in _nest.Cards)
		{
			_boxes.Add(card.Card.Block, card.Box);
		}

		foreach (var shared in _nest.Shared)
		{
			_boxes.Add(shared.Card.Block, shared.Box);
		}

		foreach (var frame in _nest.Frames)
		{
			_boxes.Add(frame.Block, frame.Box);
		}
	}

	/// <summary>Finds the way of each edge. Returns false when one has none and the blocks are to be placed again.</summary>
	/// <param name="order">The edges in the order they find their ways. One without a way goes to its start.</param>
	private bool Draw(List<Edge> order, bool isLast)
	{
		var counts = new Dictionary<FigureBlock, int>();
		foreach (var edge in _edges)
		{
			counts[edge.From] = counts.GetValueOrDefault(edge.From) + 1;
			counts[edge.To] = counts.GetValueOrDefault(edge.To) + 1;
		}

		var ends = new List<(FigureBox Box, int Edges)>();
		foreach (var (block, count) in counts)
		{
			ends.Add((_boxes[block], count));
		}

		var grid = new FigureNestGrid(_nest, _holders, Solids(), ends, _room.Gap, _edges.Exists(static edge => edge.IsApart), _checkpoint);
		var lost = new List<Edge>();
		foreach (var edge in order)
		{
			_checkpoint.Check();
			edge.Way = null;
			if (edge.IsLeftOut)
			{
				continue;
			}

			var holds = new int[_nest.Frames.Count];
			for (var i = 0; i < holds.Length; i++)
			{
				var block = _nest.Frames[i].Block;
				holds[i] = (edge.AroundFrom.Contains(block) ? 1 : 0) + (edge.AroundTo.Contains(block) ? 1 : 0);
			}

			edge.Way = grid.Find(EndOf(edge.From), EndOf(edge.To), holds, edge.OnlyUpright, ApartOf(edge));
			if (edge.Way is null)
			{
				edge.LostWays++;
				edge.IsApart = false;
				edge.IsLeftOut = isLast || edge.LostWays > MostTries;
				lost.Add(edge);
			}
		}

		if (lost.Count == 0 || isLast)
		{
			return true;
		}

		if (lost.Exists(static edge => edge.LostWays > 1))
		{
			_room.Gap = Math.Min(MostGap, _room.Gap + GapStep);
		}

		_ = order.RemoveAll(lost.Contains);
		order.InsertRange(0, lost);
		return false;
	}

	private FigureNestGrid.End EndOf(FigureBlock block)
	{
		foreach (var frame in _nest.Frames)
		{
			if (ReferenceEquals(frame.Block, block))
			{
				return new FigureNestGrid.End(frame.Box, FigureNestRenderer.Radius, frame.Opening);
			}
		}

		foreach (var cards in new[] { _nest.Cards, _nest.Shared })
		{
			foreach (var card in cards)
			{
				if (ReferenceEquals(card.Card.Block, block))
				{
					return new FigureNestGrid.End(card.Box, card.Card.Radius, FigureNestOpening.None);
				}
			}
		}

		throw new ArgumentException($"The block '{block.Display}' of a figure's edge has no place.", nameof(block));
	}

	/// <summary>The cards, the headings, and the words, the marks and the signs of the frames.</summary>
	private List<FigureBox> Solids()
	{
		static FigureBox Wider(FigureBox box) => new(box.X, box.Y, box.Width * (1 + TextSlack), box.Height);
		var solids = new List<FigureBox>();
		foreach (var card in _nest.Cards)
		{
			solids.Add(card.Box);
		}

		foreach (var shared in _nest.Shared)
		{
			solids.Add(shared.Box);
		}

		foreach (var label in _places.Labels)
		{
			solids.Add(Wider(label.Box));
		}

		foreach (var frame in _nest.Frames)
		{
			var (card, at) = (frame.Head.Card, frame.Head.Box);
			FigureBox Placed(FigureBox box) => new(at.X + box.X, at.Y + box.Y, box.Width, box.Height);
			foreach (var label in card.Labels)
			{
				solids.Add(Wider(Placed(label.Box)));
			}

			foreach (var mark in card.Marks)
			{
				solids.Add(Placed(mark.Box));
			}

			if (card.SignBox.Width > 0)
			{
				solids.Add(Placed(card.SignBox));
			}
		}

		return solids;
	}

	/// <summary>Makes the lines and the texts of what has a way, moves the picture so that all of it is on the canvas, and reports the rest.</summary>
	private void Finish()
	{
		var drawn = new List<(Edge Edge, FigureStroke Line)>();
		foreach (var edge in _edges)
		{
			if (edge.Way is { } way)
			{
				drawn.Add((edge, new FigureStroke(way, edge.Source.Stops[1].Both, hasArrowAtEnd: true)));
			}
			else
			{
				Report(edge, FigureProblems.NoRoomForEdge, $"The edge from '{edge.From.Display}' to '{edge.To.Display}' is not drawn, because its line has no way that crosses no block and no text. Leave out an edge that says what another one says.");
			}

			if (edge.Way is not null && edge.Wraps.Count > 0 && edge.Chip is null)
			{
				Report(edge, FigureProblems.NoRoomForText, $"The text of the edge from '{edge.From.Display}' to '{edge.To.Display}' is not drawn, because it has no place where it covers nothing: '{edge.Source.Text}'. Write fewer words.");
			}
		}

		foreach (var (edge, line) in drawn)
		{
			_checkpoint.Check();
			foreach (var (other, across) in drawn)
			{
				if (!ReferenceEquals(edge, other))
				{
					AddGaps(line, across);
				}
			}

			SortGaps(line);
		}

		var (left, top, right, bottom) = (0.0, 0.0, _places.Width, _places.Height);
		foreach (var (edge, line) in drawn)
		{
			foreach (var point in line.Points)
			{
				(left, top) = (Math.Min(left, point.X - Margin), Math.Min(top, point.Y - Margin));
				(right, bottom) = (Math.Max(right, point.X + Margin), Math.Max(bottom, point.Y + Margin));
			}

			if (edge.Chip is { } chip)
			{
				(top, bottom) = (Math.Min(top, chip.Box.Y), Math.Max(bottom, chip.Box.Bottom));
			}
		}

		var (x, y) = (FigureCards.Up(-left, Grid), FigureCards.Up(-top, Grid));
		foreach (var (edge, line) in drawn)
		{
			var route = new FigureRoute(edge.Source, isDashed: false);
			var nestEdge = new FigureNestEdge(route);
			foreach (var run in RunsOf(edge.Way!))
			{
				var frame = run.Region < 0 ? null : _nest.Frames[run.Region];
				if (!nestEdge.Under.Contains(frame))
				{
					nestEdge.Under.Add(frame);
				}
			}

			FigurePoint Moved(FigurePoint point) => new(point.X + x, point.Y + y);
			FigureBox MovedBox(FigureBox box) => new(box.X + x, box.Y + y, box.Width, box.Height);
			var moved = new FigureStroke(line.Points.ConvertAll(Moved), line.HasArrowAtStart, line.HasArrowAtEnd);
			moved.Gaps.AddRange(line.Gaps.ConvertAll(gap => new FigureGap(gap.Part, Moved(gap.From), Moved(gap.To))));
			route.Lines.Add(moved);
			if (edge.Chip is { } chip)
			{
				var region = RegionAt(chip.Box.MiddleX, chip.Box.MiddleY);
				nestEdge.UnderText = region < 0 ? null : _nest.Frames[region];
				route.Chips.Add(new FigureChip(new FigureLabel(chip.Label.Text, chip.Label.X + x, chip.Label.Y + y), MovedBox(chip.Box), chip.Sign is { } sign ? MovedBox(sign) : null));
			}

			_places.Routes.Add(route);
			_nest.Edges.Add(nestEdge);
		}

		Move(x, y);
		(_places.Width, _places.Height) = (FigureCards.Up(right + x, Grid), FigureCards.Up(bottom + y, Grid));
	}

	/// <summary>Moves the blocks and the headings.</summary>
	private void Move(double x, double y)
	{
		if (x == 0 && y == 0)
		{
			return;
		}

		foreach (var frame in _nest.Frames)
		{
			frame.Move(x, y);
		}

		foreach (var cards in new[] { _nest.Cards, _nest.Shared })
		{
			for (var i = 0; i < cards.Count; i++)
			{
				cards[i] = new FigurePlacedBlock(cards[i].Card, cards[i].Box.X + x, cards[i].Box.Y + y);
			}
		}

		for (var i = 0; i < _places.Labels.Count; i++)
		{
			var label = _places.Labels[i];
			_places.Labels[i] = new FigureLabel(label.Text, label.X + x, label.Y + y, label.Anchor);
		}

		_nest.Seam = _nest.Seam is { } seam ? seam + x : null;
	}

	private void Report(Edge edge, string code, string message) =>
		_context.Report(new MermaidDiagnostic(DiagnosticSeverity.Warning, message, edge.Source.Line, edge.Source.Column) { Code = code });

	/// <summary>Adds a gap to each level part of a line where an upright part of another one crosses it.</summary>
	private static void AddGaps(FigureStroke line, FigureStroke across)
	{
		for (var i = 1; i < line.Points.Count; i++)
		{
			var (from, to) = (line.Points[i - 1], line.Points[i]);
			for (var j = 1; from.Y == to.Y && j < across.Points.Count; j++)
			{
				var (x, low, high) = (across.Points[j].X, across.Points[j - 1].Y, across.Points[j].Y);
				if (across.Points[j - 1].X == x
					&& x > Math.Min(from.X, to.X) && x < Math.Max(from.X, to.X)
					&& from.Y > Math.Min(low, high) && from.Y < Math.Max(low, high))
				{
					var half = to.X > from.X ? GapHalf : -GapHalf;
					line.Gaps.Add(new FigureGap(i - 1, new(x - half, from.Y), new(x + half, from.Y)));
				}
			}
		}
	}

	/// <summary>Puts the gaps in the order of the points, and makes one of two that touch.</summary>
	private static void SortGaps(FigureStroke line)
	{
		double Along(FigureGap gap) => Math.Abs(gap.From.X - line.Points[gap.Part].X);
		line.Gaps.Sort((a, b) => a.Part != b.Part ? a.Part.CompareTo(b.Part) : Along(a).CompareTo(Along(b)));
		for (var i = line.Gaps.Count - 1; i > 0; i--)
		{
			var (first, second) = (line.Gaps[i - 1], line.Gaps[i]);
			if (first.Part == second.Part && Math.Abs(second.From.X - first.From.X) < (2 * GapHalf) + 2)
			{
				line.Gaps[i - 1] = new FigureGap(first.Part, first.From, second.To);
				line.Gaps.RemoveAt(i);
			}
		}
	}

	/// <summary>An edge with what is known of its line and its text.</summary>
	/// <param name="aroundFrom">The blocks that hold the first block, at any depth.</param>
	/// <param name="wraps">The text in the lines it may stand in, the best first, or none for an edge without a text.</param>
	private sealed class Edge(FigureChain source, FigureBlock from, FigureBlock to, HashSet<FigureBlock> aroundFrom, HashSet<FigureBlock> aroundTo, List<FigureLines> wraps, double signRoom)
	{
		public FigureChain Source { get; } = source;

		public FigureBlock From { get; } = from;

		public FigureBlock To { get; } = to;

		public HashSet<FigureBlock> AroundFrom { get; } = aroundFrom;

		public HashSet<FigureBlock> AroundTo { get; } = aroundTo;

		public List<FigureLines> Wraps { get; } = wraps;

		/// <summary>The room before the text for the sign of the edge's kind.</summary>
		public double SignRoom { get; } = signRoom;

		/// <summary>The ends and the corners of its line, or <c>null</c> without a way.</summary>
		public List<FigurePoint>? Way { get; set; }

		public FigureChip? Chip { get; set; }

		/// <summary>The rounds in which it had no way.</summary>
		public int LostWays { get; set; }

		/// <summary>The rounds in which its text had no place.</summary>
		public int LostTexts { get; set; }

		/// <summary>Whether its line leaves each block at the top or the bottom, because its text has no place beside one that does not.</summary>
		public bool OnlyUpright { get; set; }

		/// <summary>Whether the other lines stay so far from it that its text has room beside it.</summary>
		public bool IsApart { get; set; }

		public bool IsLeftOut { get; set; }
	}
}
