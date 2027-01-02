using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places a figure's map by the rule of <c>docs/figure.md</c>: the routes run to the right from group to group and down
/// inside a group, so a group stands one column to the right of the one that a step first comes to it from, and what it
/// holds stands in one column in the order of the source. The groups of a column move up and down until the most steps
/// run level.
/// </summary>
/// <remarks>
/// The parts stand on a grid of 20 with sizes of whole squares, and a frame stands between two lines of it, so a line
/// that runs on the grid crosses a frame and never runs along one.
/// </remarks>
internal sealed class FigureMapPlacer
{
	private const double Grid = 20;

	/// <summary>The gap between two parts of a column. Between two frames it is wider by a half square for each.</summary>
	private const double Gap = 60;

	/// <summary>The same between two columns.</summary>
	private const double ColumnGap = 80;

	/// <summary>The room around a frame, which puts it between two lines of the grid.</summary>
	private const double Half = Grid / 2;

	/// <summary>The gap between a frame and what stands in it, at the left, the right and the bottom.</summary>
	private const double FramePadding = 30;

	private const double PartWidth = 200;

	/// <summary>The widest that a part gets for a long word.</summary>
	private const double MostPartWidth = 300;
	private const double LeastPartHeight = 60;
	private const double HeadingGap = 12;

	/// <summary>How much more a step of the first route counts than one of another.</summary>
	private const int FirstRouteWeight = 3;

	private readonly DiagramRenderContext _context;
	private readonly FigureTexts _texts;
	private readonly FigureCards _cards;
	private readonly FigureStepsPlacer _steps;
	private readonly FigureMap _map;
	private readonly FigurePlaces _places = new(FigureDirection.Down);
	private readonly FigureMapPlaces _found = new();
	private readonly double _partWidth;
	private readonly List<Root> _roots = [];

	// The place of each part by each of its names.
	private readonly Dictionary<string, Item> _parts = new(StringComparer.Ordinal);

	private FigureMapPlacer(FigureDocument document, FigureMap map, DiagramRenderContext context)
	{
		_context = context;
		_map = map;
		var family = Mermaid.FontFamily(context.Config);
		_texts = new FigureTexts(context.TextMeasurer, family, context.Checkpoint);
		_cards = new FigureCards(document, _texts, DiagramTones.Of(context), family, context.TextMeasurer);
		_steps = new FigureStepsPlacer(document, _places, _texts, family, context.TextMeasurer, context.Checkpoint);
		_places.Map = _found;
		_partWidth = FigureCards.Up(Math.Clamp(WidestWord(map.Parts), PartWidth, MostPartWidth), Grid);
		foreach (var part in map.Parts)
		{
			var root = new Root(_roots.Count, Measure(part));
			_roots.Add(root);
			Settle(root.Item, root, 0, 0);
		}

		Stack();
		ReadSteps(document.Routes);
	}

	public static FigurePlaces Place(FigureDocument document, FigureMap map, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(map);
		ArgumentNullException.ThrowIfNull(context);
		return new FigureMapPlacer(document, map, context).Place();
	}

	private FigurePlaces Place()
	{
		var columns = Columns();

		// To the right, back, and to the right again, because a column sees only those that are placed.
		for (var i = 0; i < columns.Count; i++)
		{
			PlaceColumn(columns[i]);
		}

		for (var i = columns.Count - 2; i >= 0; i--)
		{
			PlaceColumn(columns[i]);
		}

		for (var i = 1; i < columns.Count; i++)
		{
			PlaceColumn(columns[i]);
		}

		var x = 0.0;
		foreach (var column in columns)
		{
			var width = 0.0;
			foreach (var root in column)
			{
				width = Math.Max(width, root.Item.Width);
			}

			foreach (var root in column)
			{
				Put(root.Item, x + Middle(width, root.Item.Width), root.Y, 0);
			}

			x += width + ColumnGap;
		}

		Finish();
		return _places;
	}

	/// <summary>The widest word of the parts that are no group.</summary>
	private double WidestWord(List<FigureMapPart> parts)
	{
		var widest = 0.0;
		foreach (var part in parts)
		{
			widest = Math.Max(widest, part.IsGroup ? WidestWord(part.Parts) : _cards.WordWidth(part.Block));
		}

		return widest;
	}

	/// <summary>Finds the size of a part, or of a group with all that it holds.</summary>
	private Item Measure(FigureMapPart part)
	{
		_context.Checkpoint.Check();
		if (!part.IsGroup)
		{
			var card = _cards.Measure(part.Block, _partWidth);
			FigureCards.Stretch(card, FigureCards.Up(Math.Max(card.Height, LeastPartHeight), Grid));
			return new Item(part, card) { Width = card.Width, Height = card.Height };
		}

		var (width, height) = (0.0, -Gap);
		var inner = new List<Item>();
		foreach (var held in part.Parts)
		{
			var item = Measure(held);
			inner.Add(item);
			width = Math.Max(width, item.Width);
			height += Gap + item.Height;
		}

		var frame = FigureCards.Up(Math.Max(width + (2 * FramePadding), _cards.WordWidth(part.Block)), Grid);
		var head = _cards.Measure(part.Block, frame);

		// The first part starts on the grid, which the frame's top is a half square off.
		var header = FigureCards.Up(head.Height - Half, Grid) + Half;
		FigureCards.Stretch(head, header + height + FramePadding);
		var group = new Item(part, head) { Width = frame + Grid, Height = head.Height + Grid, Header = header };
		var y = Half + header;
		foreach (var item in inner)
		{
			item.X = Half + FramePadding + Middle(frame - (2 * FramePadding), item.Width);
			item.Y = y;
			y += item.Height + Gap;
			group.Inner.Add(item);
		}

		return group;
	}

	/// <summary>The start of something in the middle of a room, on the grid.</summary>
	private static double Middle(double room, double size) => Round((room - size) / 2);

	private static double Round(double value) => Math.Floor((value / Grid) + 0.5) * Grid;

	/// <summary>Gives each part its root and the height of its middle from the root's top.</summary>
	private void Settle(Item item, Root root, double x, double y)
	{
		item.Root = root;
		item.Middle = y + (item.Height / 2);
		foreach (var inner in item.Inner)
		{
			Settle(inner, root, x + inner.X, y + inner.Y);
		}

		if (item.Inner.Count == 0)
		{
			foreach (var name in item.Part.Block.Names)
			{
				_ = _parts.TryAdd(name.Text, item);
			}
		}
	}

	/// <summary>Hangs each root with a <c>below</c> under the one it names.</summary>
	private void Stack()
	{
		var named = new Dictionary<string, Root>(StringComparer.Ordinal);
		foreach (var root in _roots)
		{
			foreach (var name in root.Item.Part.Block.Names)
			{
				_ = named.TryAdd(name.Text, root);
			}
		}

		foreach (var root in _roots)
		{
			if (root.Item.Part.Below is { } below && named.TryGetValue(below, out var above) && !ReferenceEquals(above.Head, root))
			{
				root.Above = above;
				above.Under.Add(root);
			}
		}
	}

	/// <summary>
	/// Gives each stack its column and the order in which the steps meet it, and each root the steps that leave its column
	/// or come to it.
	/// </summary>
	private void ReadSteps(List<FigureMapRoute> routes)
	{
		var met = 0;
		for (var i = 0; i < routes.Count; i++)
		{
			foreach (var step in routes[i].Steps)
			{
				_context.Checkpoint.Check();
				for (var j = 1; j < step.Stops.Count; j++)
				{
					if (!_parts.TryGetValue(step.Stops[j - 1].Names[0], out var from) || !_parts.TryGetValue(step.Stops[j].Names[0], out var to))
					{
						continue;
					}

					var (start, end) = (from.Root!.Head, to.Root!.Head);
					if (start.Met < 0)
					{
						start.Met = met++;
						start.Column = !ReferenceEquals(start, end) && end.Met >= 0 ? end.Column - 1 : 0;
					}

					if (end.Met < 0)
					{
						end.Met = met++;
						end.Column = start.Column + 1;
					}

					var weight = i == 0 ? FirstRouteWeight : 1;
					from.Root.Ends.Add(new End(from, to, weight));
					to.Root.Ends.Add(new End(to, from, weight));
				}
			}
		}
	}

	/// <summary>The stacks of each column from left to right, in the order the steps meet them. One that no step meets is the last of the first column.</summary>
	private List<List<Root>> Columns()
	{
		var heads = new List<Root>();
		var first = 0;
		foreach (var root in _roots)
		{
			if (root.Above is null)
			{
				heads.Add(root);
				first = Math.Min(first, root.Column);
			}
		}

		heads.Sort(static (a, b) => a.Met != b.Met ? (a.Met < 0 ? int.MaxValue : a.Met).CompareTo(b.Met < 0 ? int.MaxValue : b.Met) : a.Index.CompareTo(b.Index));
		var columns = new SortedDictionary<int, List<Root>>();
		foreach (var head in heads)
		{
			head.Column = head.Met < 0 ? first : head.Column;
			if (!columns.TryGetValue(head.Column, out var column))
			{
				column = [];
				columns.Add(head.Column, column);
			}

			AddStack(head, column, head);
		}

		return [.. columns.Values];
	}

	/// <summary>Adds the root and then what stands under it, in the order of the source.</summary>
	private static void AddStack(Root root, List<Root> column, Root head)
	{
		root.Column = head.Column;
		root.Met = head.Met;
		column.Add(root);
		foreach (var under in root.Under)
		{
			AddStack(under, column, head);
		}
	}

	/// <summary>
	/// Sorts the stacks of a column by the height of the parts in the other columns that a step joins them to, and gives
	/// each root the top at which the most steps run level.
	/// </summary>
	private void PlaceColumn(List<Root> column)
	{
		_context.Checkpoint.Check();
		for (var i = 0; i < column.Count; i++)
		{
			var root = column[i];
			root.Wishes.Clear();
			root.Height = double.PositiveInfinity;
			root.Order = i;
			if (root.Above is not null)
			{
				(root.Height, root.Order) = (root.Above.Height, i);
				continue;
			}

			var heights = new List<Wish>();
			foreach (var end in root.Ends)
			{
				var other = end.Other.Root!;
				if (other.IsPlaced && other.Column != root.Column)
				{
					var height = other.Y + end.Other.Middle;
					heights.Add(new Wish(height, end.Weight));
					root.Wishes.Add(new Wish(height - end.Own.Middle, end.Weight));
				}
			}

			if (heights.Count > 0)
			{
				heights.Sort(Wish.Compare);
				root.Wishes.Sort(Wish.Compare);
				root.Height = Wish.Middle(heights);
			}
		}

		// Two stacks of one height keep the order in which the steps meet them, and a stack keeps its own.
		column.Sort(static (a, b) =>
		{
			var order = a.Height.CompareTo(b.Height);
			order = order != 0 ? order : a.Met != b.Met ? (a.Met < 0 ? int.MaxValue : a.Met).CompareTo(b.Met < 0 ? int.MaxValue : b.Met) : 0;
			return order != 0 ? order : a.Order.CompareTo(b.Order);
		});
		Pack(column);
		foreach (var root in column)
		{
			root.IsPlaced = true;
		}
	}

	/// <summary>
	/// Gives the roots of a column the tops that keep their order and the gap between them and are nearest to their wishes,
	/// by distance, so most wishes are met exactly. One with no wish stands right under the one over it.
	/// </summary>
	private static void Pack(List<Root> column)
	{
		var pools = new List<(List<Wish> Wishes, int Count)>();
		var offset = 0.0;
		foreach (var root in column)
		{
			var pool = (Wishes: root.Wishes.ConvertAll(wish => new Wish(wish.Value - offset, wish.Weight)), Count: 1);
			while (pools.Count > 0 && (pool.Wishes.Count == 0 || pools[^1].Wishes.Count == 0 || Wish.Middle(pools[^1].Wishes) > Wish.Middle(pool.Wishes)))
			{
				pool = (Wish.Merge(pools[^1].Wishes, pool.Wishes), pools[^1].Count + pool.Count);
				pools.RemoveAt(pools.Count - 1);
			}

			pools.Add(pool);
			offset += root.Item.Height + Gap;
		}

		var at = 0;
		offset = 0;
		foreach (var (wishes, count) in pools)
		{
			var top = wishes.Count == 0 ? 0 : Round(Wish.Middle(wishes));
			for (var i = 0; i < count; i++)
			{
				column[at].Y = top + offset;
				offset += column[at].Item.Height + Gap;
				at++;
			}
		}
	}

	/// <summary>Adds an item and what stands in it to the places.</summary>
	private void Put(Item item, double x, double y, int depth)
	{
		_context.Checkpoint.Check();
		if (!item.Part.IsGroup)
		{
			_found.Parts.Add(new FigurePlacedBlock(item.Card, x, y));
			return;
		}

		_found.Groups.Add(new FigurePlacedGroup(item.Part, new FigurePlacedBlock(item.Card, x + Half, y + Half), depth, item.Header));
		foreach (var inner in item.Inner)
		{
			Put(inner, x + inner.X, y + inner.Y, depth + 1);
		}
	}

	/// <summary>Moves the map under its heading, with its first frame at the left, puts the steps under it, and gives the picture its size.</summary>
	private void Finish()
	{
		var (left, top, right, bottom) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
		void Add(FigureBox box)
		{
			(left, top) = (Math.Min(left, box.X), Math.Min(top, box.Y));
			(right, bottom) = (Math.Max(right, box.Right), Math.Max(bottom, box.Bottom));
		}

		_found.Groups.ForEach(group => Add(group.Block.Box));
		_found.Parts.ForEach(part => Add(part.Box));
		if (left > right)
		{
			return;
		}

		var heading = _texts.Wrap(FigureTextKind.Heading, FigureTexts.Runs(_map.Heading), right - left);
		var down = 0.0;
		if (heading.Lines.Count > 0)
		{
			_places.Labels.Add(new FigureLabel(heading, 0, 0));
			down = heading.Height + HeadingGap;
		}

		for (var i = 0; i < _found.Groups.Count; i++)
		{
			var group = _found.Groups[i];
			_found.Groups[i] = new FigurePlacedGroup(group.Group, new FigurePlacedBlock(group.Block.Card, group.Block.Box.X - left, group.Block.Box.Y - top + down), group.Depth, group.Header);
		}

		for (var i = 0; i < _found.Parts.Count; i++)
		{
			var part = _found.Parts[i];
			var moved = new FigurePlacedBlock(part.Card, part.Box.X - left, part.Box.Y - top + down);
			_found.Parts[i] = moved;
			foreach (var name in part.Card.Block.Names)
			{
				_ = _places.Blocks.TryAdd(name.Text, moved);
			}
		}

		(_places.Width, _places.Height) = (right - left, bottom - top + down);
		_steps.Place(_found);
	}

	/// <summary>A part or a group with its size, which has the room around a frame in it.</summary>
	private sealed class Item(FigureMapPart part, FigureCard card)
	{
		public FigureMapPart Part { get; } = part;

		public FigureCard Card { get; } = card;

		public double Width { get; init; }

		public double Height { get; init; }

		public double Header { get; init; }

		public List<Item> Inner { get; } = [];

		/// <summary>Its left from that of the group it stands in.</summary>
		public double X { get; set; }

		public double Y { get; set; }

		/// <summary>What of the map itself it is or stands in.</summary>
		public Root? Root { get; set; }

		/// <summary>The height of its middle from the root's top.</summary>
		public double Middle { get; set; }
	}

	/// <summary>A group of the map itself, or a part that stands in none. Those joined by <c>below</c> are a stack, which has one column.</summary>
	private sealed class Root(int index, Item item)
	{
		/// <summary>Its place in the source.</summary>
		public int Index { get; } = index;

		public Item Item { get; } = item;

		public Root? Above { get; set; }

		public List<Root> Under { get; } = [];

		/// <summary>The top one of its stack.</summary>
		public Root Head
		{
			get
			{
				var head = this;
				while (head.Above is { } above)
				{
					head = above;
				}

				return head;
			}
		}

		/// <summary>The stack's column, which may be less than 0.</summary>
		public int Column { get; set; }

		/// <summary>When a step first comes to the stack, or -1 for one that none does.</summary>
		public int Met { get; set; } = -1;

		public List<End> Ends { get; } = [];

		/// <summary>The tops at which each step runs level, in their order.</summary>
		public List<Wish> Wishes { get; } = [];

		/// <summary>The height in the middle of the parts that the top one of the stack is joined to.</summary>
		public double Height { get; set; }

		public int Order { get; set; }

		public double Y { get; set; }

		public bool IsPlaced { get; set; }
	}

	/// <summary>A step as one of its two roots sees it.</summary>
	private sealed class End(Item own, Item other, int weight)
	{
		public Item Own { get; } = own;

		public Item Other { get; } = other;

		public int Weight { get; } = weight;
	}

	/// <summary>A height that steps ask for.</summary>
	private readonly struct Wish(double value, int weight)
	{
		public double Value { get; } = value;

		public int Weight { get; } = weight;

		public static int Compare(Wish a, Wish b) => a.Value != b.Value ? a.Value.CompareTo(b.Value) : a.Weight.CompareTo(b.Weight);

		/// <summary>The value in the middle of sorted ones by their weight, the lower of two.</summary>
		public static double Middle(List<Wish> sorted)
		{
			var all = 0;
			foreach (var wish in sorted)
			{
				all += wish.Weight;
			}

			var before = 0;
			foreach (var wish in sorted)
			{
				before += wish.Weight;
				if (2 * before >= all)
				{
					return wish.Value;
				}
			}

			return 0;
		}

		public static List<Wish> Merge(List<Wish> a, List<Wish> b)
		{
			var merged = new List<Wish>(a.Count + b.Count);
			var (i, j) = (0, 0);
			while (i < a.Count || j < b.Count)
			{
				merged.Add(j == b.Count || (i < a.Count && Compare(a[i], b[j]) <= 0) ? a[i++] : b[j++]);
			}

			return merged;
		}
	}
}
