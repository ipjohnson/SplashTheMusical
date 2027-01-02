using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places the blocks of a figure with a main path: the path in one straight line with its points on the hops, each side's
/// blocks as near as they can stand to the places <see cref="FigurePulls"/> gives them, and the row above them.
/// </summary>
/// <remarks>
/// <para>
/// A path runs down, or to the right with the left side above it and the right side below it. The rules are the same for
/// both, so a place is counted along the path and across it, and only the last step turns it into the picture's x and y.
/// </para>
/// <para>
/// A block that no edge places stands at the foot of its side: at the path's end, or after the last block that an edge
/// places. Short ones stand beside each other there.
/// </para>
/// <para>
/// The constructor measures and finds every place along the path. <see cref="Place"/> then takes the widths of the two
/// channels, which the lines decide, and moves no block along the path.
/// </para>
/// </remarks>
internal sealed partial class FigurePlacer
{
	/// <summary>The width of a channel before the lines in it are known.</summary>
	public const double LeastChannel = 96;

	/// <summary>The least gap between two blocks of a side.</summary>
	public const double SideGap = 24;

	/// <summary>The gap between two blocks of the path, when its texts need no more.</summary>
	public const double Step = 48;

	/// <summary>The same for a path that runs to the right.</summary>
	public const double StepRight = 56;

	/// <summary>The width and the height of a point's diamond, when no more than two lines meet it at a side.</summary>
	public const double DiamondSize = 24;

	/// <summary>The grid that every block stands on.</summary>
	private const double Grid = 4;

	private const double LeastPathWidth = 240;
	private const double MostPathWidth = 304;
	private const double LeastSideWidth = 200;
	private const double MostSideWidth = 264;
	private const double LeastWidthRight = 136;
	private const double MostWidthRight = 216;
	private const double MostEventRight = 112;
	private const double MostHeadingRight = 120;

	/// <summary>The gap between two short blocks at the foot of a column.</summary>
	private const double ShortGap = 16;
	private const double LeastShortWidth = 104;
	private const double MostShortHeight = 80;
	private const int MostShortLines = 4;

	/// <summary>The dashed line of a stub with the gap between it and its sentences.</summary>
	private const double StubLength = 24;
	private const double StubGap = 4;

	private const double RowBlockWidth = 168;
	private const double RowGap = 32;
	private const double LeastRowWidth = (4 * RowBlockWidth) + (3 * RowGap);
	private const double LeastNoteWidth = 160;
	private const double MostNoteWidth = 360;
	private const double PartGap = 32;
	private const double HeadingGap = 8;

	/// <summary>The gap between an upright line and the text beside it.</summary>
	private const double TextGap = 12;

	/// <summary>The gap between a level line and the text over it, which an arrow's head needs.</summary>
	private const double TextRise = 6;

	private readonly FigureDocument _document;
	private readonly Checkpoint _checkpoint;
	private readonly FigureTexts _texts;
	private readonly DiagramTones _tones;
	private readonly FigureCards _cards;
	private readonly FigurePulls _pulls;
	private readonly FigureNets _nets;
	private readonly bool _turned;
	private readonly Dictionary<string, FigureName> _names = new(StringComparer.Ordinal);
	private readonly List<FigureCard> _path = [];
	private readonly List<HopPlan> _hops = [];
	private readonly double _pathWidth;
	private readonly Side _left;
	private readonly Side _right;
	private readonly List<FigureCard> _row = [];

	/// <summary>The width that the table under the picture needs, or 0 without one.</summary>
	private readonly double _tableWidth;

	/// <summary>The start of each block of the path along it, and then the path's end.</summary>
	private readonly double[] _starts;

	public FigurePlacer(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		_document = document;
		_checkpoint = context.Checkpoint;
		_turned = document.Direction == FigureDirection.Right;
		var family = Mermaid.FontFamily(context.Config);
		_texts = new FigureTexts(context.TextMeasurer, family, _checkpoint);
		_tones = DiagramTones.Of(context);
		_cards = new FigureCards(document, _texts, _tones, family, context.TextMeasurer);
		_pulls = new FigurePulls(document, _checkpoint);
		_nets = new FigureNets(document, _checkpoint);
		var path = document.Path ?? new FigurePath();
		_left = new Side(document.Left);
		_right = new Side(document.Right);
		AddNames(document.Row?.Blocks);
		AddNames(path.Blocks);
		AddNames(document.Left?.Blocks);
		AddNames(document.Right?.Blocks);
		ReadItems(_left);
		ReadItems(_right);

		PlanHops(path);
		_pathWidth = PathWidth(path.Blocks);
		_starts = PlacePath(path.Blocks);
		PlaceSide(_left);
		PlaceSide(_right);
		MeasureRow();
		if (document.Table is { } table)
		{
			Table = new FigureTablePlacer(table, _texts, _checkpoint);
			_tableWidth = Table.LeastWidth();
		}
	}

	/// <summary>What places the table under the picture once its lines are drawn, or <c>null</c> without a table.</summary>
	public FigureTablePlacer? Table { get; }

	/// <summary>The lines that are to join the places.</summary>
	public FigureNets Nets => _nets;

	public FigureTexts Texts => _texts;

	/// <summary>The room before the text of an edge for the sign of its kind, or 0 for a kind without one.</summary>
	public double SignRoom(FigureEdge edge) => _tones[FigureTones.OfKind(_document, edge.Kind)].Sign == ToneSign.None ? 0 : FigureTones.SignRoom;

	/// <summary>The length of the path, from the start of its first block to the end of its last.</summary>
	private double PathEnd => _starts[^1];

	/// <summary>
	/// The tops nearest to the wanted ones at which no two boxes of a column are nearer than <see cref="SideGap"/> and none
	/// stands over the column's start: the isotonic regression of the wishes with their weights. Each size is a multiple
	/// of the grid, and so is each top.
	/// </summary>
	/// <param name="wishes">The top that each box wants, in the order the boxes stand.</param>
	internal static double[] Pack(double[] wishes, double[] weights, double[] sizes)
	{
		ArgumentNullException.ThrowIfNull(wishes);
		ArgumentNullException.ThrowIfNull(weights);
		ArgumentNullException.ThrowIfNull(sizes);
		var tops = new double[wishes.Length];
		var pools = new List<(double Top, double Weight, int Count)>();
		var offset = 0.0;
		for (var i = 0; i < wishes.Length; i++)
		{
			var pool = (Top: wishes[i] - offset, Weight: weights[i], Count: 1);
			while (pools.Count > 0 && pools[^1].Top > pool.Top)
			{
				var before = pools[^1];
				var weight = before.Weight + pool.Weight;
				pool = (((before.Top * before.Weight) + (pool.Top * pool.Weight)) / weight, weight, before.Count + pool.Count);
				pools.RemoveAt(pools.Count - 1);
			}

			pools.Add(pool);
			offset += sizes[i] + SideGap;
		}

		var at = 0;
		offset = 0;
		foreach (var (top, _, count) in pools)
		{
			var start = Math.Max(0, Math.Floor((top / Grid) + 0.5) * Grid);
			for (var i = 0; i < count; i++)
			{
				tops[at] = start + offset;
				offset += sizes[at] + SideGap;
				at++;
			}
		}

		return tops;
	}

	private void AddNames(List<FigureBlock>? blocks)
	{
		foreach (var block in blocks ?? [])
		{
			foreach (var name in block.Names)
			{
				_ = _names.TryAdd(name.Text, name);
			}
		}
	}

	/// <summary>Makes an item of each block of the side and of each stub that is drawn there and whose target is no block of a side.</summary>
	private void ReadItems(Side side)
	{
		foreach (var block in side.Blocks)
		{
			var item = new Item(block) { Key = _pulls.WishOf(block), Weight = _pulls.WeightOf(block) };
			side.Items.Add(item);
			foreach (var name in block.Names)
			{
				_ = side.Named.TryAdd(name.Text, item);
			}
		}

		if (ReferenceEquals(side, _right))
		{
			ReadStubs(_left);
			ReadStubs(_right);
			_left.Number();
			_right.Number();
		}
	}

	private void ReadStubs(Side side)
	{
		foreach (var edge in side.Edges)
		{
			if (edge is not FigureChain chain)
			{
				continue;
			}

			for (var i = 1; i < chain.Stops.Count; i++)
			{
				if (!FigurePulls.IsStub(chain.Stops[i - 1], chain.Stops[i]))
				{
					continue;
				}

				var runs = Sentence(edge, chain.Stops[i - 1]);
				foreach (var target in chain.Stops[i].Ends)
				{
					var item = target.Kind == FigureEndKind.Block && target.Names.Count > 0 ? _left.Find(target.Names[0]) ?? _right.Find(target.Names[0]) : null;
					if (item is null)
					{
						if (_pulls.KeyOf(target) is not { } key)
						{
							continue;
						}

						item = new Item(null) { Key = key, Weight = FigurePulls.FromPath };
						side.Items.Add(item);
					}

					item.Target ??= target;
					item.Sentences.Add(new StubText(edge, runs, SignRoom(edge)));
				}
			}
		}
	}

	/// <summary>What a stub says: the edge's text and where it comes from.</summary>
	private List<FigureRun> Sentence(FigureEdge edge, FigureStop from)
	{
		var runs = FigureTexts.Runs(edge.Text);
		void Add(string text, bool code = false)
		{
			if (runs.Count > 0 && runs[^1] is { Bold: false } last && last.Code == code && !ReferenceEquals(last, FigureRun.Break))
			{
				runs[^1] = new FigureRun(last.Text + text, code);
			}
			else
			{
				runs.Add(new FigureRun(text, code));
			}
		}

		Add(runs.Count > 0 ? ": from " : "From ");
		if (from.Ends[0].Kind == FigureEndKind.Any)
		{
			Add("any state that has not ended");
			return runs;
		}

		for (var i = 0; i < from.Ends.Count; i++)
		{
			if (i > 0)
			{
				Add(i == from.Ends.Count - 1 ? " and " : ", ");
			}

			var names = from.Ends[i].Names;
			for (var j = 0; j < names.Count; j++)
			{
				if (j > 0)
				{
					Add(" + ");
				}

				Add(names[j], from.Ends[i].Kind == FigureEndKind.Block && _names.TryGetValue(names[j], out var name) && name.Code);
			}
		}

		return runs;
	}

	private void PlanHops(FigurePath path)
	{
		var most = (MostPathWidth / 2) - TextGap - Grid;
		for (var i = 0; i < path.Hops.Count; i++)
		{
			var hop = path.Hops[i];
			var plan = new HopPlan(hop);
			_hops.Add(plan);
			plan.Event = _texts.Wrap(FigureTextKind.Event, FigureTexts.Runs(hop.Event), _turned ? MostEventRight : most);
			var (least, padding) = _turned ? (StepRight, 16) : (Step, 8);
			var length = plan.Event.Lines.Count > 0 ? Along(plan.Event) + padding : 0;
			if (hop.Point is not { } point)
			{
				plan.Length = FigureCards.Up(Math.Max(least, length));
				continue;
			}

			var size = plan.Size = _nets.SizeOf(i, DiamondSize);
			plan.Name = _texts.Wrap(FigureTextKind.Point, [new FigureRun(point)], _turned ? MostEventRight : most - (size / 2));
			var (left, right) = (_nets.TouchesPoint(i, FigureChannel.Left), _nets.TouchesPoint(i, FigureChannel.Right));
			plan.NameAt = !right ? NamePlace.Right : !left ? NamePlace.Left : NamePlace.After;
			var name = Along(plan.Name);
			plan.Over = plan.NameAt == NamePlace.After ? 0 : Math.Max(0, (name - size) / 2);
			var half = least / 2;
			var before = plan.NameAt == NamePlace.Left ? Math.Max(length, padding) + plan.Over : Math.Max(length, plan.Over + padding);
			plan.Before = FigureCards.Up(Math.Max(half, before), Grid);
			plan.After = FigureCards.Up(Math.Max(half, plan.NameAt == NamePlace.After ? name + padding : plan.Over + padding), Grid);
			plan.Length = plan.Before + size + plan.After;
		}
	}

	/// <summary>The one width of the path's blocks. A path to the right shares it with its sides.</summary>
	private double PathWidth(List<FigureBlock> blocks)
	{
		var most = _turned ? MostWidthRight : MostPathWidth;
		var widest = Widest(blocks, most, blocks.Count);
		if (_turned)
		{
			widest = Math.Max(widest, Math.Max(Widest(_left, most), Widest(_right, most)));
			return Math.Max(Math.Clamp(FigureCards.Up(widest), LeastWidthRight, most), LongestFace());
		}

		foreach (var hop in _hops)
		{
			widest = Math.Max(widest, 2 * (hop.Event.Width + TextGap + Grid));
			widest = Math.Max(widest, hop.Name is { } name ? 2 * (name.Width + TextGap + (hop.Size / 2) + Grid) : 0);
		}

		return Math.Clamp(FigureCards.Up(widest), LeastPathWidth, most);
	}

	/// <summary>The length that the lines of the block with the most of them need, for a path to the right.</summary>
	private double LongestFace()
	{
		var longest = 0.0;
		foreach (var blocks in new[] { _document.Path?.Blocks ?? [], _left.Blocks, _right.Blocks })
		{
			foreach (var block in blocks)
			{
				longest = Math.Max(longest, _nets.LengthOf(block));
			}
		}

		return longest;
	}

	/// <summary>The block in a card, which is at least as high as its lines need beside a path that runs down.</summary>
	private FigureCard Measure(FigureBlock block, double width, int number = 0, int numbers = 0)
	{
		var card = _cards.Measure(block, width, number, numbers);
		if (!_turned)
		{
			card.Height = Math.Max(card.Height, _nets.LengthOf(block));
		}

		return card;
	}

	private double Widest(List<FigureBlock> blocks, double most, int numbers)
	{
		var widest = 0.0;
		for (var i = 0; i < blocks.Count; i++)
		{
			_checkpoint.Check();
			widest = Math.Max(widest, _cards.Measure(blocks[i], most, numbers > 0 ? i + 1 : 0, numbers).LeastWidth);
		}

		return widest;
	}

	/// <summary>The width that the blocks and the stubs of a side need to keep their lines at <paramref name="most"/>.</summary>
	private double Widest(Side side, double most)
	{
		var widest = Widest(side.Blocks, most, 0);
		foreach (var item in side.Items)
		{
			foreach (var sentence in item.Sentences)
			{
				widest = Math.Max(widest, sentence.SignRoom + _texts.Wrap(FigureTextKind.Stub, sentence.Runs, most - sentence.SignRoom).Width);
			}
		}

		return widest;
	}

	private double[] PlacePath(List<FigureBlock> blocks)
	{
		var starts = new double[blocks.Count + 1];
		for (var i = 0; i < blocks.Count; i++)
		{
			var card = Measure(blocks[i], _pathWidth, i + 1, blocks.Count);
			_path.Add(card);
			starts[i + 1] = starts[i] + Along(card);
			if (i < _hops.Count)
			{
				_hops[i].Start = starts[i + 1];
				starts[i + 1] += i + 1 < blocks.Count ? _hops[i].Length : 0;
			}
		}

		return starts;
	}

	/// <summary>The middle of a block of the path, or of a point, along the path.</summary>
	private double Middle(int key)
	{
		var i = key / 2;
		return i >= _path.Count ? 0
			: key % 2 == 1 ? _hops[i].Start + _hops[i].Before + (_hops[i].Size / 2)
			: _starts[i] + (Along(_path[i]) / 2);
	}

	/// <summary>Measures the blocks of a side and finds where each stands along the path.</summary>
	private void PlaceSide(Side side)
	{
		if (side.Items.Count == 0)
		{
			// A line from the row would run through a heading that stands over the channel.
			side.Width = _nets.TouchesRow && !_turned && side.Edges.Count > 0 && !string.IsNullOrWhiteSpace(side.Heading) ? LeastSideWidth : 0;
			return;
		}

		side.Width = _turned ? _pathWidth : Math.Clamp(FigureCards.Up(Widest(side, MostSideWidth)), LeastSideWidth, MostSideWidth);
		var placed = new List<Item>();
		var foot = new List<Item>();
		foreach (var item in side.Items)
		{
			_checkpoint.Check();
			Measure(item, side.Width);
			(item.Key is null ? foot : placed).Add(item);
		}

		placed.Sort(static (a, b) => a.Key != b.Key ? a.Key!.Value - b.Key!.Value : a.Order - b.Order);
		var (wishes, weights, sizes) = (new double[placed.Count], new double[placed.Count], new double[placed.Count]);
		for (var i = 0; i < placed.Count; i++)
		{
			var item = placed[i];
			sizes[i] = Along(item);
			weights[i] = item.Weight;
			wishes[i] = Middle(item.Key!.Value) - (_turned ? item.Width / 2 : item.Before + (item.Height / 2));
		}

		var starts = Pack(wishes, weights, sizes);
		for (var i = 0; i < placed.Count; i++)
		{
			placed[i].Start = starts[i];
			side.End = starts[i] + sizes[i];
			side.Depth = Math.Max(side.Depth, Across(placed[i]));
		}

		foreach (var item in foot)
		{
			side.Depth = Math.Max(side.Depth, Across(item));
		}

		PlaceFoot(side, foot);
		side.Placed.AddRange(placed);
		side.Placed.AddRange(foot);
	}

	/// <summary>Measures the item's block and its stub's sentences in a width.</summary>
	private void Measure(Item item, double width)
	{
		item.Width = width;
		var height = 0.0;
		foreach (var sentence in item.Sentences)
		{
			sentence.Lines = _texts.Wrap(FigureTextKind.Stub, sentence.Runs, width - sentence.SignRoom);
			height += sentence.Lines.Height;
		}

		if (item.Block is { } block)
		{
			item.Card = Measure(block, width);
			item.Height = item.Card.Height;
			item.Before = item.Sentences.Count > 0 ? FigureCards.Up(height, Grid) + StubLength : 0;
		}
		else
		{
			item.Height = FigureCards.Up(height);
		}
	}

	/// <summary>
	/// Places the blocks that no edge places, in the order of the source, so that the last ends where the path does. Two
	/// short ones share the width of a column, and those of a path to the right share the depth of their side. A block that
	/// a line meets stands alone, so the line has a way to it.
	/// </summary>
	private void PlaceFoot(Side side, List<Item> foot)
	{
		var groups = new List<List<Item>>();
		if (_turned)
		{
			var used = 0.0;
			foreach (var item in foot)
			{
				if (groups.Count > 0 && !IsTouched(item) && !IsTouched(groups[^1][0]) && used + SideGap + Across(item) <= side.Depth)
				{
					item.Across = used + SideGap;
					groups[^1].Add(item);
				}
				else
				{
					groups.Add([item]);
				}

				used = item.Across + Across(item);
			}
		}
		else
		{
			var half = (side.Width - ShortGap) / 2;
			for (var i = 0; i < foot.Count; i++)
			{
				if (i + 1 < foot.Count && IsShort(foot[i], half) && IsShort(foot[i + 1], half))
				{
					Measure(foot[i], half);
					Measure(foot[i + 1], half);
					foot[i + 1].Across = half + ShortGap;
					groups.Add([foot[i], foot[i + 1]]);
					i++;
				}
				else
				{
					groups.Add([foot[i]]);
				}
			}
		}

		var lengths = new double[groups.Count];
		var whole = 0.0;
		for (var i = 0; i < groups.Count; i++)
		{
			var (before, height) = (0.0, 0.0);
			foreach (var item in groups[i])
			{
				before = Math.Max(before, item.Before);
				height = Math.Max(height, item.Height);
			}

			lengths[i] = _turned ? side.Width : before + height;
			whole += lengths[i] + (i > 0 ? SideGap : 0);
			foreach (var item in groups[i])
			{
				// The blocks of a group start at one height, and a shorter stub starts lower.
				item.Start = _turned ? 0 : before - item.Before;
			}
		}

		var at = Math.Max(side.End > 0 ? side.End + SideGap : 0, PathEnd - whole);
		for (var i = 0; i < groups.Count; i++)
		{
			foreach (var item in groups[i])
			{
				item.Start += at;
			}

			side.End = at + lengths[i];
			at = side.End + SideGap;
		}
	}

	private bool IsTouched(Item item) => item.Block is not { } block || _nets.Touches(block);

	private bool IsShort(Item item, double width)
	{
		if (width < LeastShortWidth || IsTouched(item) || item.Block is not { } block || block.Rows.Count > 0 || block.Notes.Count > 0)
		{
			return false;
		}

		var card = _cards.Measure(block, width);
		var lines = 0;
		foreach (var sentence in item.Sentences)
		{
			lines += _texts.Wrap(FigureTextKind.Stub, sentence.Runs, width - sentence.SignRoom).Lines.Count;
		}

		return card.Height <= MostShortHeight && card.Labels[0].Text.Lines.Count == 1 && lines <= MostShortLines;
	}

	private void MeasureRow()
	{
		foreach (var block in _document.Row?.Blocks ?? [])
		{
			_checkpoint.Check();
			_row.Add(_cards.Measure(block, RowBlockWidth));
		}
	}

	private double Along(FigureCard card) => _turned ? card.Width : card.Height;

	private double Along(FigureLines text) => _turned ? text.Width : text.Height;

	private double Along(Item item) => _turned ? item.Width : item.Before + item.Height;

	private double Across(Item item) => _turned ? item.Before + item.Height : item.Width;

	/// <summary>Where the name of a point stands. Left and right are above and below for a path to the right.</summary>
	private enum NamePlace
	{
		Right,
		Left,

		/// <summary>Beside the line that leaves the diamond, because an edge of the point leaves at each side.</summary>
		After,
	}

	/// <summary>A hop with its lengths along the path.</summary>
	private sealed class HopPlan(FigureHop hop)
	{
		public FigureHop Hop { get; } = hop;

		public FigureLines Event { get; set; } = null!;

		public FigureLines? Name { get; set; }

		public NamePlace NameAt { get; set; }

		/// <summary>How far the name stands out over each end of the diamond.</summary>
		public double Over { get; set; }

		/// <summary>The size of the diamond, or 0 without one.</summary>
		public double Size { get; set; }

		public double Start { get; set; }

		public double Length { get; set; }

		/// <summary>The length before the diamond.</summary>
		public double Before { get; set; }

		/// <summary>The length after the diamond.</summary>
		public double After { get; set; }
	}

	private sealed class Side(FigureSide? side)
	{
		public string? Heading { get; } = side?.Heading;

		public List<FigureBlock> Blocks { get; } = side?.Blocks ?? [];

		public List<FigureEdge> Edges { get; } = side?.Edges ?? [];

		public List<Item> Items { get; } = [];

		/// <summary>The items in the order they stand.</summary>
		public List<Item> Placed { get; } = [];

		public Dictionary<string, Item> Named { get; } = new(StringComparer.Ordinal);

		public double Width { get; set; }

		/// <summary>The size across the path of the largest item.</summary>
		public double Depth { get; set; }

		public double End { get; set; }

		/// <summary>Whether a line may run at this side, so there is a channel.</summary>
		public bool HasChannel => Blocks.Count > 0 || Edges.Count > 0;

		public Item? Find(string name) => Named.TryGetValue(name, out var item) ? item : null;

		public void Number()
		{
			for (var i = 0; i < Items.Count; i++)
			{
				Items[i].Order = i;
			}
		}
	}

	/// <summary>A block of a side with its stub, or the sentence alone of a stub into the path.</summary>
	private sealed class Item(FigureBlock? block)
	{
		public FigureBlock? Block { get; } = block;

		public FigureCard? Card { get; set; }

		public FigureEnd? Target { get; set; }

		public List<StubText> Sentences { get; } = [];

		public int? Key { get; init; }

		public double Weight { get; init; }

		public int Order { get; set; }

		public double Width { get; set; }

		/// <summary>The height of the block, or of the sentence alone.</summary>
		public double Height { get; set; }

		/// <summary>The height of the stub.</summary>
		public double Before { get; set; }

		/// <summary>Where it starts along the path.</summary>
		public double Start { get; set; }

		/// <summary>Where it starts across the path, from its side's start, for one that shares the foot.</summary>
		public double Across { get; set; }
	}

	private sealed class StubText(FigureEdge edge, List<FigureRun> runs, double signRoom)
	{
		/// <summary>The room before the text for the sign of the edge's kind.</summary>
		public double SignRoom { get; } = signRoom;

		public FigureEdge Edge { get; } = edge;

		public List<FigureRun> Runs { get; } = runs;

		public FigureLines Lines { get; set; } = null!;
	}
}
