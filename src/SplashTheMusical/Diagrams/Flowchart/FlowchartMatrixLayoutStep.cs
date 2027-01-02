using System.Globalization;
using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Lays a flowchart with <c>%% @view matrix</c> out as rows and columns. Each node is a row and a column, in the order of
/// <see cref="FlowchartMatrixOrder"/>, and a filled cell is an edge from the node of its row to the node of its column. The
/// rows of a subgraph stand under its title, and each row and each column ends in the number of its cells.
/// </summary>
/// <remarks>
/// The nodes and the edges are those of <see cref="FlowchartData"/>, which the flowchart's own layouts draw, so a collapsed
/// subgraph is one node here too. A subgraph that an edge ends at has a row and a column of its own.
/// </remarks>
internal sealed class FlowchartMatrixLayoutStep
{
	private const double NameWidth = 240;
	private const double ColumnNameWidth = 170;
	private const double LeastNameWidth = 120;
	private const double Indent = 12;
	private const double MostIndent = 96;
	private const double NameGap = 10;
	private const double CountGap = 8;

	/// <summary>The room before the mark of a note about a name.</summary>
	private const double MarkGap = 4;

	/// <summary>The room between the lines of a name and the edges of its row or its column.</summary>
	private const double NamePadding = 3;
	private const double TitlePadding = 4;
	private const double BandGap = 6;
	private const double GuideInset = 3;
	private const double CellInset = 3;

	private readonly IReadOnlyList<FlowNode> _nodes;
	private readonly IReadOnlyList<FlowEdge> _edges;
	private readonly DiagramRenderContext _context;
	private readonly string _family;
	private readonly Dictionary<string, FlowNode> _byId = new(StringComparer.Ordinal);
	private readonly List<Item> _items = [];
	private readonly List<Cell> _cells = [];
	private readonly Dictionary<(int From, int To), Cell> _cellOf = [];
	private readonly Dictionary<string, Cell> _cellOfEdge = new(StringComparer.Ordinal);

	private FlowchartMatrixLayoutStep(IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges, DiagramRenderContext context)
	{
		_nodes = nodes;
		_edges = edges;
		_context = context;
		_family = Mermaid.FontFamily(context.Config);
	}

	public static FontSpec Font(FlowchartMatrixTextKind kind, string family, bool isBold) => kind switch
	{
		FlowchartMatrixTextKind.Title => new(family, 13, 700),
		FlowchartMatrixTextKind.Name => new(family, 13, isBold ? 700 : 400),
		_ => new(family, 12, isBold ? 700 : 400),
	};

	public static double LineHeight(FlowchartMatrixTextKind kind) => kind is FlowchartMatrixTextKind.Name or FlowchartMatrixTextKind.Title ? 16 : 15;

	/// <summary>Places the matrix of the nodes and the edges <see cref="FlowchartData"/> gives of <paramref name="document"/>.</summary>
	/// <param name="notes">The notes about the nodes, the edges and the subgraphs.</param>
	public static FlowchartMatrixDrawing Run(FlowchartDocument document, IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges, IReadOnlyList<PartNote> notes, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var step = new FlowchartMatrixLayoutStep(nodes, edges, context);
		step.ReadItems();
		step.ReadCells();
		step.Order();
		return step.Place(document, notes);
	}

	/// <summary>A node or a linked subgraph before it has a place.</summary>
	private sealed class Item(FlowNode node, double place, List<string> path)
	{
		public FlowNode Node { get; } = node;

		/// <summary>Where the source names it first.</summary>
		public double Place { get; } = place;

		/// <summary>The ids of the subgraphs that hold it, the outermost first. A linked subgraph is the last of its own.</summary>
		public List<string> Path { get; } = path;

		public string Name { get; set; } = "";

		public bool IsOnCycle { get; set; }

		public int RowCount { get; set; }

		public int ColumnCount { get; set; }

		public bool IsBold => Node.IsGroup || IsOnCycle;

		public FlowchartMatrixTextKind Kind => Node.IsGroup ? FlowchartMatrixTextKind.Title : FlowchartMatrixTextKind.Name;

		public List<string> RowLines { get; set; } = [];

		public List<string> ColumnLines { get; set; } = [];

		public MarkRow Marks { get; } = new();

		public double Left { get; set; }

		public double Width { get; set; }

		public double Top { get; set; }

		public double Height { get; set; }
	}

	/// <summary>The notes about one name, whose marks stand in a row after it.</summary>
	private sealed class MarkRow
	{
		public List<PartNote> Notes { get; } = [];

		/// <summary>The number of the first.</summary>
		public int First { get; set; }

		/// <summary>The width of the marks with the room before each, or 0.</summary>
		public double Width { get; set; }
	}

	/// <summary>The edges from one node to another.</summary>
	private sealed class Cell(int from, int to)
	{
		public List<string> Edges { get; } = [];

		public int From { get; set; } = from;

		public int To { get; set; } = to;

		public bool Points { get; set; }

		public List<string> Labels { get; } = [];

		public List<PartNote> Notes { get; } = [];
	}

	/// <summary>A band before it has a place: the subgraph, its depth, its rows, and its title unless its first row is its own.</summary>
	private sealed class Band(string id, int depth, int first)
	{
		public string Id { get; } = id;

		public int Depth { get; } = depth;

		public int First { get; } = first;

		public int Last { get; set; } = first;

		public List<string>? Title { get; set; }

		public MarkRow Marks { get; } = new();

		public double Top { get; set; }

		public double Height { get; set; }
	}

	/// <summary>Makes an item of each node, and of each subgraph that an edge ends at or that holds nothing, in the order of the source.</summary>
	private void ReadItems()
	{
		var holders = new HashSet<string>(StringComparer.Ordinal);
		foreach (var node in _nodes)
		{
			_ = _byId.TryAdd(node.Id, node);
			if (node.ParentId is { } parent)
			{
				_ = holders.Add(parent);
			}
		}

		// A subgraph comes where the first of its members does.
		var first = new Dictionary<string, double>(StringComparer.Ordinal);
		for (var i = 0; i < _nodes.Count; i++)
		{
			_context.Checkpoint.Check();
			var node = _nodes[i];
			if (node.IsGroup && holders.Contains(node.Id))
			{
				continue;
			}

			// The subgraphs of the data are in the reverse order of the source.
			var place = node.Declared >= 0 ? node.Declared : (2.0 * _nodes.Count) - i;
			var path = PathOf(node);
			foreach (var holder in path)
			{
				first[holder] = Math.Min(place, first.GetValueOrDefault(holder, place));
			}

			_items.Add(new Item(node, place, path));
		}

		var linked = new HashSet<string>(StringComparer.Ordinal);
		foreach (var edge in _edges)
		{
			if (edge.Stroke != FlowchartStroke.Invisible)
			{
				_ = linked.Add(edge.Start);
				_ = linked.Add(edge.End);
			}
		}

		foreach (var node in _nodes)
		{
			if (node.IsGroup && holders.Contains(node.Id) && linked.Contains(node.Id))
			{
				var path = PathOf(node);
				path.Add(node.Id);
				_items.Add(new Item(node, first.GetValueOrDefault(node.Id) - 0.5, path));
			}
		}

		_items.Sort(static (a, b) => a.Place != b.Place ? a.Place.CompareTo(b.Place) : a.Path.Count.CompareTo(b.Path.Count));
		foreach (var item in _items)
		{
			var name = TextOf(item.Node.Label, item.Node.LabelType);
			item.Name = name.Length > 0 ? name : item.Node.Id;
		}
	}

	private List<string> PathOf(FlowNode node)
	{
		var path = new List<string>();
		for (var id = node.ParentId; id is not null && path.Count <= _nodes.Count; id = _byId.TryGetValue(id, out var parent) ? parent.ParentId : null)
		{
			path.Insert(0, id);
		}

		return path;
	}

	/// <summary>The words of a label on one line, as a browser shows them.</summary>
	private static string TextOf(string label, FlowchartLabelType type)
	{
		var text = new StringBuilder();
		foreach (var line in FlowchartLabelText.Lines(label, type, html: true))
		{
			if (text.Length > 0)
			{
				_ = text.Append(' ');
			}

			foreach (var run in line)
			{
				_ = text.Append(run.Text);
			}
		}

		return text.ToString().Trim();
	}

	/// <summary>Makes a cell of the edges from one node to another. An edge with an arrowhead at both ends is in two cells.</summary>
	private void ReadCells()
	{
		var at = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < _items.Count; i++)
		{
			at[_items[i].Node.Id] = i;
		}

		foreach (var edge in _edges)
		{
			_context.Checkpoint.Check();
			if (edge.Stroke == FlowchartStroke.Invisible || !at.TryGetValue(edge.Start, out var start) || !at.TryGetValue(edge.End, out var end))
			{
				continue;
			}

			var label = TextOf(edge.Label, edge.LabelType);
			AddEdge(edge.Id, start, end, edge.ArrowTypeEnd != "none", label);
			if (edge.ArrowTypeStart != "none" && start != end)
			{
				AddEdge(edge.Id, end, start, true, label);
			}
		}
	}

	private void AddEdge(string id, int from, int to, bool points, string label)
	{
		if (!_cellOf.TryGetValue((from, to), out var cell))
		{
			cell = new Cell(from, to);
			_cellOf[(from, to)] = cell;
			_cells.Add(cell);
		}

		if (!cell.Edges.Contains(id))
		{
			cell.Edges.Add(id);
		}

		_ = _cellOfEdge.TryAdd(id, cell);
		cell.Points |= points;
		if (label.Length > 0 && !cell.Labels.Contains(label))
		{
			cell.Labels.Add(label);
		}
	}

	/// <summary>Puts the items in the order of the matrix and the cells by rows, and counts the cells of each row and column.</summary>
	private void Order()
	{
		var order = FlowchartMatrixOrder.Of(_items.ConvertAll(static item => item.Path), _cells.ConvertAll(static cell => (cell.From, cell.To)), _context.Checkpoint);
		var items = new List<Item>(_items);
		var rowOf = new int[items.Count];
		_items.Clear();
		for (var i = 0; i < order.Count; i++)
		{
			_items.Add(items[order[i]]);
			rowOf[order[i]] = i;
		}

		foreach (var cell in _cells)
		{
			(cell.From, cell.To) = (rowOf[cell.From], rowOf[cell.To]);
			_items[cell.From].RowCount++;
			_items[cell.To].ColumnCount++;
			if (ClosesCycle(cell))
			{
				_items[cell.From].IsOnCycle = true;
				_items[cell.To].IsOnCycle = true;
			}
		}

		_cells.Sort(static (a, b) => a.From != b.From ? a.From.CompareTo(b.From) : a.To.CompareTo(b.To));
	}

	private static bool ClosesCycle(Cell cell) => cell.From >= cell.To;

	/// <summary>The edges with a cell that mermaid.js's <c>step</c> plays, in the order of the source, or <c>null</c>.</summary>
	private EdgeAnimations? Steps()
	{
		var steps = new List<EdgeStep>();
		var (duration, count) = (0.0, 0);
		foreach (var edge in _edges)
		{
			if (edge.Step is { } step && _cells.Exists(cell => cell.Edges.Contains(edge.Id)))
			{
				steps.Add(new EdgeStep(edge.Id, step.Step));
				(duration, count) = (step.Duration, Math.Max(count, step.Count));
			}
		}

		return steps.Count == 0 ? null : new EdgeAnimations([], steps, TimeSpan.FromSeconds(duration), count);
	}

	/// <summary>Gives each note to its name or its cell, and returns the notes about what the matrix does not have.</summary>
	private List<FrameNote> ReadNotes(IReadOnlyList<PartNote> notes, List<Band> bands)
	{
		var unplaced = new List<FrameNote>();
		if (notes.Count == 0)
		{
			return unplaced;
		}

		// A subgraph's own row has its name, and no band has its title then.
		var names = new Dictionary<string, MarkRow>(StringComparer.Ordinal);
		foreach (var item in _items)
		{
			names[item.Node.Id] = item.Marks;
		}

		foreach (var band in bands)
		{
			_ = names.TryAdd(band.Id, band.Marks);
		}

		foreach (var note in notes)
		{
			if (note.Element.Kind == AnimationElementKind.Edge)
			{
				if (_cellOfEdge.TryGetValue(note.Element.Id, out var cell))
				{
					cell.Notes.Add(note);
					continue;
				}
			}
			else if (names.TryGetValue(note.Element.Id, out var name))
			{
				name.Notes.Add(note);
				continue;
			}

			unplaced.Add(note.ToFrameNote());
		}

		return unplaced;
	}

	/// <summary>
	/// Numbers the texts under the picture from the top row to the last, in each row the titles over it, its name and then
	/// its cells. A cell has one number for its labels and its notes.
	/// </summary>
	private List<FrameNote> NumberTexts(List<Band> bands, Dictionary<Cell, int> markOf)
	{
		var marks = new List<FrameNote>();
		var (nextBand, nextCell) = (0, 0);
		for (var i = 0; i < _items.Count; i++)
		{
			for (; nextBand < bands.Count && bands[nextBand].First == i; nextBand++)
			{
				AddAll(bands[nextBand].Marks);
			}

			AddAll(_items[i].Marks);
			for (; nextCell < _cells.Count && _cells[nextCell].From == i; nextCell++)
			{
				var cell = _cells[nextCell];
				if (cell.Labels.Count + cell.Notes.Count == 0)
				{
					continue;
				}

				var heading = $"{_items[cell.From].Name} → {_items[cell.To].Name}";
				if (cell.Labels.Count == 0 && cell.Notes.Count == 1)
				{
					var note = FrameNote.Of(cell.Notes[0].Text);
					marks.Add(note.Heading is null ? new FrameNote(note.Text, heading) : note);
				}
				else
				{
					var texts = new List<string>(cell.Labels);
					foreach (var note in cell.Notes)
					{
						texts.Add(note.Text);
					}

					marks.Add(new FrameNote(string.Join("<br>", texts), heading));
				}

				markOf[cell] = marks.Count;
			}
		}

		return marks;

		void AddAll(MarkRow row)
		{
			row.First = marks.Count + 1;
			foreach (var note in row.Notes)
			{
				marks.Add(note.ToFrameNote());
				row.Width += MarkGap + MarkWidth(marks.Count);
			}
		}
	}

	private double MarkWidth(int number) => NumberedMark.Width(number, _family, _context.TextMeasurer);

	private FlowchartMatrixDrawing Place(FlowchartDocument document, IReadOnlyList<PartNote> notes)
	{
		var markOf = new Dictionary<Cell, int>();
		var bands = Bands();
		var unplaced = ReadNotes(notes, bands);
		var marks = NumberTexts(bands, markOf);
		var side = _items.Count <= 15 ? 28.0 : _items.Count <= 30 ? 25 : 22;
		if (markOf.Count > 0)
		{
			// The colour of the cell shows around its mark.
			side = Math.Max(side, MarkWidth(marks.Count) + (2 * CellInset) + 1);
		}

		var deepest = 0;
		foreach (var item in _items)
		{
			deepest = Math.Max(deepest, item.Path.Count);
		}

		var indent = Math.Min(Indent, MostIndent / Math.Max(1, deepest));
		var (names, heads) = MeasureNames(bands, side, indent);
		var toCounts = Measure("Points at", FlowchartMatrixTextKind.Caption);
		var fromCounts = Measure("Pointed at by", FlowchartMatrixTextKind.Caption);
		names = Math.Max(names, fromCounts);
		heads = Math.Max(heads, toCounts);

		// The cells start after the names, and every place here is from the picture's own corner.
		var gridLeft = Math.Ceiling(names) + NameGap;
		var gridTop = Math.Ceiling(heads) + NameGap;
		var gridRight = gridLeft;
		foreach (var item in _items)
		{
			item.Left = gridRight;
			gridRight += item.Width;
		}

		var gridBottom = PlaceRows(bands, gridTop);
		var counts = LineHeight(FlowchartMatrixTextKind.Caption);
		foreach (var item in _items)
		{
			counts = Math.Max(counts, Measure(Number(item.RowCount), FlowchartMatrixTextKind.Count));
		}

		counts = Math.Ceiling(counts);
		var width = gridRight + CountGap + counts;
		var height = gridBottom + CountGap + LineHeight(FlowchartMatrixTextKind.Count);

		var tones = DiagramTones.Of(_context);
		var colors = ColorsOf(tones);
		var words = DiagramFrame.Of(document.DiagramAnnotations, document.Title, Legend(colors), marks, unplaced);
		var frame = FrameLayout.Of(words, width, height, tones, _family, _context.TextMeasurer, _context.Checkpoint);
		var margin = 0.0;
		if (frame.PictureX == 0)
		{
			margin = FrameLayout.Margin;
			frame = FrameLayout.Of(words, width + (2 * margin), height + (2 * margin), tones, _family, _context.TextMeasurer, _context.Checkpoint);
		}

		var (x, y) = (frame.PictureX + margin, frame.PictureY + margin);
		var grid = Grid(x, y, gridLeft, gridTop, gridRight, gridBottom);
		var drawing = new FlowchartMatrixDrawing(frame, colors, grid)
		{
			Steps = Steps(),
			Right = x + width,
		};
		AddBands(drawing, bands, x, y, gridLeft, gridRight, indent);
		AddNodes(drawing, x, y, gridLeft, gridTop, gridRight, gridBottom, counts, indent);
		foreach (var cell in _cells)
		{
			var box = CellBox(cell.From, cell.To, side, x, y);
			var drawn = new FlowchartMatrixCell(cell.Edges, cell.From, cell.To, box, cell.Points, ClosesCycle(cell), markOf.GetValueOrDefault(cell));
			drawing.Cells.Add(drawn);
			foreach (var edge in cell.Edges)
			{
				if (!drawing.CellsOf.TryGetValue(edge, out var own))
				{
					drawing.CellsOf[edge] = own = [];
				}

				own.Add(drawn);
			}
		}

		var quiet = Readable(tones[DiagramTone.Muted].Text, colors);
		var line = LineHeight(FlowchartMatrixTextKind.Caption);
		var middle = x + gridRight + CountGap + (counts / 2);
		drawing.Captions.Add(new FlowchartMatrixText(
			FlowchartMatrixTextKind.Caption,
			["Points at"],
			new ShapeBounds(middle - (line / 2), y + gridTop - NameGap - toCounts, middle + (line / 2), y + gridTop - NameGap),
			quiet,
			runsUp: true));
		drawing.Captions.Add(new FlowchartMatrixText(
			FlowchartMatrixTextKind.Caption,
			["Pointed at by"],
			new ShapeBounds(x, y + gridBottom + CountGap, x + fromCounts, y + gridBottom + CountGap + line),
			quiet));
		return drawing;
	}

	/// <summary>The bands of the rows in their order. A subgraph whose rows stand apart has a band for each part.</summary>
	private List<Band> Bands()
	{
		var bands = new List<Band>();
		var open = new List<Band>();
		for (var i = 0; i < _items.Count; i++)
		{
			var path = _items[i].Path;
			var kept = i == 0 ? 0 : FlowchartMatrixOrder.Shared(path, _items[i - 1].Path);
			open.RemoveRange(kept, open.Count - kept);
			for (var depth = kept; depth < path.Count; depth++)
			{
				var band = new Band(path[depth], depth, i);
				open.Add(band);
				bands.Add(band);
			}

			foreach (var band in open)
			{
				band.Last = i;
			}
		}

		return bands;
	}

	/// <summary>Breaks the names and the titles into lines, and sizes the rows and the columns. Returns the widths of the names before and over the cells.</summary>
	private (double Names, double Heads) MeasureNames(List<Band> bands, double side, double indent)
	{
		var (names, heads) = (0.0, 0.0);
		foreach (var item in _items)
		{
			_context.Checkpoint.Check();
			var font = Font(item.Kind, _family, item.IsBold);
			var left = LeftOf(item, indent);
			item.RowLines = Lines(item.Name, Math.Max(LeastNameWidth, NameWidth - left), font);
			item.ColumnLines = Lines(item.Name, ColumnNameWidth, font);
			names = Math.Max(names, left + WrappedText.Widest(item.RowLines, font, _context.TextMeasurer) + item.Marks.Width);
			heads = Math.Max(heads, WrappedText.Widest(item.ColumnLines, font, _context.TextMeasurer));
			var line = LineHeight(item.Kind);
			item.Height = Math.Max(side, (item.RowLines.Count * line) + (2 * NamePadding));
			item.Width = Math.Max(side, (item.ColumnLines.Count * line) + (2 * NamePadding));
		}

		var titleFont = Font(FlowchartMatrixTextKind.Title, _family, isBold: true);
		foreach (var band in bands)
		{
			if (_items[band.First].Node.Id == band.Id)
			{
				continue;
			}

			var title = _byId.TryGetValue(band.Id, out var group) ? TextOf(group.Label, group.LabelType) : "";
			var left = (band.Depth * indent) + (2 * GuideInset);
			band.Title = Lines(title.Length > 0 ? title : band.Id, Math.Max(LeastNameWidth, NameWidth - left), titleFont);
			band.Height = (band.Title.Count * LineHeight(FlowchartMatrixTextKind.Title)) + (2 * TitlePadding);
			names = Math.Max(names, left + WrappedText.Widest(band.Title, titleFont, _context.TextMeasurer) + band.Marks.Width);
		}

		return (names, heads);
	}

	/// <summary>Where a name starts. A subgraph's own row starts where its title would.</summary>
	private static double LeftOf(Item item, double indent)
	{
		var depth = item.Path.Count;
		return item.Node.Id == (depth > 0 ? item.Path[depth - 1] : null) ? ((depth - 1) * indent) + (2 * GuideInset) : depth == 0 ? 0 : (depth * indent) + (2 * GuideInset);
	}

	private List<string> Lines(string text, double width, in FontSpec font) =>
		WrappedText.Lines(text, width, font, _context.TextMeasurer, _context.Checkpoint, tags: false);

	/// <summary>Places the rows under each other with the titles of the bands between them, and returns their bottom.</summary>
	private double PlaceRows(List<Band> bands, double top)
	{
		var y = top;
		var next = 0;
		for (var i = 0; i < _items.Count; i++)
		{
			var parts = i > 0 && _items[i].Path.Count < _items[i - 1].Path.Count;
			if (i > 0 && (parts || (next < bands.Count && bands[next].First == i)))
			{
				y += BandGap;
			}

			for (; next < bands.Count && bands[next].First == i; next++)
			{
				bands[next].Top = y;
				y += bands[next].Height;
			}

			_items[i].Top = y;
			y += _items[i].Height;
		}

		return y;
	}

	private FlowchartMatrixColors ColorsOf(DiagramTones tones)
	{
		var background = AnimationRoles.Opaque(AnimationRoles.Variable(_context.Config.ThemeVariables, "background"), SchemeColor.White);
		var text = SchemeColor.FromKhroma(tones[DiagramTone.Plain].Text);
		var ask = tones[DiagramTone.Ask];
		return new FlowchartMatrixColors
		{
			Tones = tones,
			Background = background.Hex,
			Line = SchemeColor.Mix(text, background, 0.14).Hex,
			Band = SchemeColor.Mix(text, background, 0.07).Hex,
			Diagonal = SchemeColor.Mix(text, background, 0.14).Hex,
			Block = tones[DiagramTone.Muted].Outline,
			Edge = tones.Series[0],
			Cycle = new TonePaint(ask.Fill, ask.Outline, ask.Text, ask.Label, ToneSign.Again),
			CycleOutline = tones[DiagramTone.Plain].Text,
		};
	}

	/// <summary>The colour, moved until it can be read on the background and on a band.</summary>
	private static string Readable(string color, FlowchartMatrixColors colors) =>
		SchemeColor.Readable(SchemeColor.FromKhroma(color), [SchemeColor.FromKhroma(colors.Background), SchemeColor.FromKhroma(colors.Band)], DiagramTones.TextContrast).Hex;

	/// <summary>An entry for each sort of cell the matrix has.</summary>
	private List<LegendEntry> Legend(FlowchartMatrixColors colors)
	{
		const double Side = 16;
		var legend = new List<LegendEntry>();
		void Add(string text, bool points, bool closesCycle) =>
			legend.Add(LegendEntry.Drawing(text, Side, (svg, x, y) =>
				FlowchartMatrixRenderer.WriteCell(svg, colors, new ShapeBounds(x, y - (Side / 2), x + Side, y + (Side / 2)), points, closesCycle, hasSign: closesCycle, id: null)));

		if (_cells.Exists(static cell => cell.Points && !ClosesCycle(cell)))
		{
			Add("The row points at the column", points: true, closesCycle: false);
		}

		if (_cells.Exists(static cell => !cell.Points && !ClosesCycle(cell)))
		{
			Add("A line with no arrowhead", points: false, closesCycle: false);
		}

		if (_cells.Exists(static cell => cell.Points && ClosesCycle(cell)))
		{
			Add("Points back, which closes a cycle", points: true, closesCycle: true);
		}

		if (_cells.Exists(static cell => !cell.Points && ClosesCycle(cell)))
		{
			Add("A line with no arrowhead that closes a cycle", points: false, closesCycle: true);
		}

		return legend;
	}

	private FlowchartMatrixGrid Grid(double x, double y, double left, double top, double right, double bottom)
	{
		var columns = new List<double>(_items.Count + 1);
		var rows = new List<double>(_items.Count + 1);
		foreach (var item in _items)
		{
			columns.Add(x + item.Left);
			if (rows.Count == 0 || rows[^1] != y + item.Top)
			{
				rows.Add(y + item.Top);
			}

			rows.Add(y + item.Top + item.Height);
		}

		columns.Add(x + right);
		return new FlowchartMatrixGrid(columns, rows, new ShapeBounds(x + left, y + top, x + right, y + bottom));
	}

	private void AddBands(FlowchartMatrixDrawing drawing, List<Band> bands, double x, double y, double gridLeft, double gridRight, double indent)
	{
		var color = Readable(drawing.Colors.Tones[DiagramTone.Plain].Text, drawing.Colors);
		foreach (var band in bands)
		{
			var (first, last) = (_items[band.First], _items[band.Last]);
			var left = x + (band.Depth * indent);
			var barTop = y + band.Top;
			var bar = new ShapeBounds(left, barTop, x + gridRight, barTop + (band.Title is null ? first.Height : band.Height));
			FlowchartMatrixText? title = null;
			if (band.Title is { } lines)
			{
				var font = Font(FlowchartMatrixTextKind.Title, _family, isBold: true);
				var textLeft = left + (2 * GuideInset);
				title = new FlowchartMatrixText(
					FlowchartMatrixTextKind.Title,
					lines,
					new ShapeBounds(textLeft, bar.MinY + TitlePadding, textLeft + WrappedText.Widest(lines, font, _context.TextMeasurer), bar.MaxY - TitlePadding),
					color,
					isBold: true);
				AddMarks(drawing, band.Marks, title.Box, band.Id, FlowchartMatrixAnimation.BandId(band.Id));
			}

			drawing.Bands.Add(new FlowchartMatrixBand(
				band.Id,
				title,
				bar,
				new ShapeBounds(x + first.Left, y + first.Top, x + last.Left + last.Width, y + last.Top + last.Height),
				left + (GuideInset / 2)));
		}
	}

	/// <summary>Adds the marks of a name after the box of its text.</summary>
	private void AddMarks(FlowchartMatrixDrawing drawing, MarkRow marks, ShapeBounds text, string owner, string element)
	{
		var left = text.MaxX;
		var middle = (text.MinY + text.MaxY) / 2;
		for (var i = 0; i < marks.Notes.Count; i++)
		{
			var width = MarkWidth(marks.First + i);
			left += MarkGap;
			drawing.Marks.Add(new FlowchartMatrixMark(owner, element, marks.First + i, new ShapeBounds(left, middle - (NumberedMark.Height / 2), left + width, middle + (NumberedMark.Height / 2))));
			left += width;
		}
	}

	private void AddNodes(FlowchartMatrixDrawing drawing, double x, double y, double gridLeft, double gridTop, double gridRight, double gridBottom, double counts, double indent)
	{
		var colors = drawing.Colors;
		var text = Readable(colors.Tones[DiagramTone.Plain].Text, colors);
		var cycle = Readable(colors.Cycle.Label, colors);
		var quiet = Readable(colors.Tones[DiagramTone.Muted].Text, colors);
		var most = 2;
		foreach (var item in _items)
		{
			most = Math.Max(most, item.ColumnCount);
		}

		foreach (var item in _items)
		{
			_context.Checkpoint.Check();
			var font = Font(item.Kind, _family, item.IsBold);
			var line = LineHeight(item.Kind);
			var color = item.IsOnCycle ? cycle : text;
			var (middleX, middleY) = (x + item.Left + (item.Width / 2), y + item.Top + (item.Height / 2));

			var left = x + LeftOf(item, indent);
			var half = item.RowLines.Count * line / 2;
			var row = new FlowchartMatrixText(
				item.Kind,
				item.RowLines,
				new ShapeBounds(left, middleY - half, left + WrappedText.Widest(item.RowLines, font, _context.TextMeasurer), middleY + half),
				color,
				isBold: item.IsBold);
			AddMarks(drawing, item.Marks, row.Box, item.Node.Id, AnimationFollowers.TextsId(item.Node.Id));

			half = item.ColumnLines.Count * line / 2;
			var bottom = y + gridTop - NameGap;
			var column = new FlowchartMatrixText(
				item.Kind,
				item.ColumnLines,
				new ShapeBounds(middleX - half, bottom - WrappedText.Widest(item.ColumnLines, font, _context.TextMeasurer), middleX + half, bottom),
				color,
				runsUp: true,
				isBold: item.IsBold);

			drawing.Nodes.Add(new FlowchartMatrixNode(
				item.Node.Id,
				row,
				column,
				Count(item.RowCount, x + gridRight + CountGap + (counts / 2), middleY, isMost: false),
				Count(item.ColumnCount, middleX, y + gridBottom + CountGap + (LineHeight(FlowchartMatrixTextKind.Count) / 2), item.ColumnCount == most),
				new ShapeBounds(x + item.Left, y + item.Top, x + item.Left + item.Width, y + item.Top + item.Height))
			{
				RowHead = new ShapeBounds(left, row.Box.MinY, x + gridLeft - NameGap, row.Box.MaxY),
				ColumnHead = new ShapeBounds(column.Box.MinX, y, column.Box.MaxX, bottom),
			});
		}

		FlowchartMatrixText Count(int count, double middleX, double middleY, bool isMost)
		{
			var number = Number(count);
			var width = _context.TextMeasurer.Measure(number, Font(FlowchartMatrixTextKind.Count, _family, isMost)).Width;
			var half = LineHeight(FlowchartMatrixTextKind.Count) / 2;
			return new FlowchartMatrixText(
				FlowchartMatrixTextKind.Count,
				[number],
				new ShapeBounds(middleX - (width / 2), middleY - half, middleX + (width / 2), middleY + half),
				isMost ? text : quiet,
				isBold: isMost);
		}
	}

	/// <summary>The square in the middle of where a row and a column meet.</summary>
	private ShapeBounds CellBox(int from, int to, double side, double x, double y)
	{
		var (row, column) = (_items[from], _items[to]);
		var (middleX, middleY) = (x + column.Left + (column.Width / 2), y + row.Top + (row.Height / 2));
		var half = (side / 2) - CellInset;
		return new ShapeBounds(middleX - half, middleY - half, middleX + half, middleY + half);
	}

	private double Measure(string text, FlowchartMatrixTextKind kind) => _context.TextMeasurer.Measure(text, Font(kind, _family, isBold: false)).Width;

	private static string Number(int count) => count.ToString(CultureInfo.InvariantCulture);
}
