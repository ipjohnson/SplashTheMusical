using System.Globalization;
using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>What a text of an enhanced ER diagram is, which its class and its font tell.</summary>
internal enum ErTextKind
{
	/// <summary>The name of a table.</summary>
	Table,

	/// <summary>The title of a group.</summary>
	Group,

	/// <summary>The name of a primary key column.</summary>
	PrimaryKey,

	/// <summary>The name of any other column.</summary>
	Column,

	/// <summary>The type of a column.</summary>
	Type,

	/// <summary>The comment of a column.</summary>
	Comment,

	/// <summary>What one row of a table is.</summary>
	About,

	/// <summary>How many rows a table holds.</summary>
	Count,

	/// <summary>The name of a mark.</summary>
	Mark,

	/// <summary>The values a column may have.</summary>
	Values,

	/// <summary>A note on a card.</summary>
	Note,

	/// <summary>What stands before the first colon of a note.</summary>
	NoteHeading,

	/// <summary>The letters of a key, such as <c>PK</c>.</summary>
	Key,

	/// <summary>The label of a relationship.</summary>
	Label,
}

/// <summary>
/// The enhanced layout of an ER diagram: it measures a card for each table, has <see cref="ErPlacement"/> place them with
/// the engine the diagram names, or STM's own where it names none, and frames the picture with its title and the legend
/// of its signs.
/// </summary>
internal static partial class ErEnhancedLayoutStep
{
	/// <summary>The room a key's sign and its letters take in a row.</summary>
	public const double KeyWidth = 35;

	/// <summary>The width of a key's sign.</summary>
	public const double KeySignWidth = 14;

	private const double PadX = 10;
	private const double PartGap = 14;
	private const double RowPad = 4;
	private const double LeastRow = 24;
	private const double LeastHead = 34;
	private const double LeastWidth = 72;
	private const double CharacterGap = 7;

	/// <summary>The room a card keeps for each line that ends at its top or bottom.</summary>
	private const double EndRoom = 16;

	// The widths texts wrap at. A word that is longer gets up to the second, and is broken after that.
	private const double TitleWidth = 220;
	private const double TitleMost = 360;
	private const double CellWidth = 180;
	private const double CellMost = 300;
	private const double CommentWidth = 220;
	private const double LabelWidth = 160;
	private const double LabelMost = 260;
	private const double GroupWidth = 260;

	/// <summary>The room between two cards side by side, where the diagram does not set <c>er.nodeSpacing</c>.</summary>
	private const double NodeSpacing = 36;

	/// <summary>The room between two ranks past the collars of their cards, where the diagram does not set <c>er.rankSpacing</c>.</summary>
	private const double RankSpacing = 28;

	/// <summary>The room that the collars of two cards take of <c>er.rankSpacing</c>.</summary>
	private const double Collars = 40;

	/// <summary>How often the diagram is laid out again because a line goes through a title. Each time may move the lines.</summary>
	private const int MostWidenings = 3;

	public static FontSpec Font(ErTextKind kind, string family) => kind switch
	{
		ErTextKind.Table => new FontSpec(family, 14, 700),
		ErTextKind.Group => new FontSpec(family, 13, 600),
		ErTextKind.PrimaryKey => new FontSpec(family, 12, 600),
		ErTextKind.NoteHeading => new FontSpec(family, 11, 600),
		ErTextKind.Type or ErTextKind.Comment or ErTextKind.Count or ErTextKind.Mark or ErTextKind.Values or ErTextKind.Note => new FontSpec(family, 11),
		ErTextKind.Key => new FontSpec(family, 9, 600),
		_ => new FontSpec(family, 12),
	};

	public static double LineHeight(ErTextKind kind) => kind switch
	{
		ErTextKind.Table => 18,
		ErTextKind.Group => 17,
		ErTextKind.Type or ErTextKind.Comment or ErTextKind.Count or ErTextKind.Mark or ErTextKind.Values or ErTextKind.Note or ErTextKind.NoteHeading => 14,
		_ => 15,
	};

	public static ErLayout Run(ErDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new Step(document, context).Run();
	}

	private sealed partial class Step
	{
		private readonly ErDocument _document;
		private readonly DiagramRenderContext _context;
		private readonly ErDb _db;
		private readonly ErDetails _details;
		private readonly List<ErGroup> _groups;
		private readonly DiagramTones _tones;
		private readonly string _family;
		private readonly bool _autoWrap;
		private readonly Paints _paints;
		private readonly List<ErCard> _cards = [];
		private readonly List<ErArea> _areas = [];
		private readonly List<ErLine> _lines = [];
		private readonly Dictionary<string, int> _cardOf = new(StringComparer.Ordinal);
		private readonly Dictionary<string, int> _areaOf = new(StringComparer.Ordinal);

		public Step(ErDocument document, DiagramRenderContext context)
		{
			_document = document;
			_context = context;
			_db = ErDb.From(document);
			_details = ErDetails.Of(document, _db);
			_groups = ErGroup.Of(document, _db);
			_tones = DiagramTones.Of(context);
			_family = Mermaid.FontFamily(context.Config);
			_autoWrap = context.Config.MarkdownAutoWrap ?? true;
			_paints = new Paints(context, _tones);
		}

		public ErLayout Run()
		{
			ReadDetails();
			var (nodes, _) = Data();
			var isCyclic = GraphDrawing.HasParentCycle(nodes);
			AddAreas(nodes, isCyclic);
			AddCards(nodes);
			AddLines();
			var placement = new ErPlacement(
				_cards,
				_areas,
				_lines,
				_db.Direction,
				Sets("layout", null) ? _context.Config.Layout : GraphLayoutChoice.Dread,
				Given("nodeSpacing", _context.Config.Er.NodeSpacing) ?? NodeSpacing,
				Given("rankSpacing", _context.Config.Er.RankSpacing) is { } between ? Math.Max(8, between - Collars) : RankSpacing,
				Data,
				isCyclic,
				_context);
			placement.Run();
			for (var i = 0; !PlaceTitles() && i < MostWidenings; i++)
			{
				placement.RunAgain();
			}

			return Finish();
		}

		/// <summary>Places the title of each group. False when a line goes through one, which a wider group has room for.</summary>
		private bool PlaceTitles()
		{
			var areFree = true;
			foreach (var area in _areas)
			{
				PlaceTitle(area);
				if (area.IsCrossed && WidthForTitle(area) is { } width && width > area.LabelWidth)
				{
					area.LabelWidth = width;
					areFree = false;
				}
			}

			return areFree;
		}

		/// <summary>The nodes and edges of <see cref="ErData.Get"/>, with a node for each <c>@group</c>.</summary>
		private (List<FlowNode> Nodes, List<FlowEdge> Edges) Data()
		{
			var data = ErData.Get(_db);
			ErGroup.AddTo(data.Nodes, _groups, _db);
			return data;
		}

		/// <summary>The value of an <c>er</c> setting, when the site or the diagram sets it.</summary>
		private double? Given(string name, double? value) =>
			value is { } number && double.IsFinite(number) && number > 0 && Sets("er", name) ? number : null;

		private bool Sets(string name, string? inner)
		{
			var key = _context.Styles.Key;
			return Has(key.Site.Initialized.Delta) || Has(key.DocumentConfig);

			bool Has(MermaidValue config) => (inner is null ? config[name] : config[name]?[inner]) is not null;
		}

		/// <summary>The groups, each after the one around it.</summary>
		private void AddAreas(List<FlowNode> nodes, bool isCyclic)
		{
			var left = new List<FlowNode>();
			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var node in nodes)
			{
				if (node.IsGroup && ids.Add(node.Id))
				{
					left.Add(node);
				}
			}

			while (left.Count > 0)
			{
				_context.Checkpoint.Check();
				var waiting = new List<FlowNode>();
				foreach (var node in left)
				{
					var parent = node.ParentId is { } id && ids.Contains(id) ? _areaOf.GetValueOrDefault(id, -2) : -1;
					if (parent == -2 && !isCyclic)
					{
						waiting.Add(node);
						continue;
					}

					_areaOf.Add(node.Id, _areas.Count);
					var paint = _paints.Group(node, parent >= 0 ? _areas[parent].Paint.Fill : _paints.Background.Hex);
					var title = node.LabelType == FlowchartLabelType.Markdown
						? Measure(node.Label, GroupWidth, GroupWidth, ErTextKind.Group, generics: false)
						: Fit(node.Label, GroupWidth, GroupWidth, ErTextKind.Group);
					_areas.Add(new ErArea(node.Id, Math.Max(parent, -1), paint, title)
					{
						Tags = Tags([], _details.Group(node.Id), GroupWidth),
						Direction = node.Dir,
					});
				}

				left = waiting;
			}
		}

		private void AddCards(List<FlowNode> nodes)
		{
			var entities = new Dictionary<string, ErDbEntity>(StringComparer.Ordinal);
			var ends = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var entity in _db.Entities)
			{
				entities.Add(entity.Id, entity);
			}

			foreach (var relationship in _db.Relationships)
			{
				ends[relationship.EntityA] = ends.GetValueOrDefault(relationship.EntityA) + 1;
				ends[relationship.EntityB] = ends.GetValueOrDefault(relationship.EntityB) + 1;
			}

			// A note that is too long for one card is a number in its head, which moves the names of all cards to the left. So
			// every card is measured under its head before any head is.
			var bodies = new List<CardBody>();
			foreach (var node in nodes)
			{
				_context.Checkpoint.Check();
				if (!node.IsGroup)
				{
					var body = Body(node, entities[node.Id].Name);
					_hasHeadDetails |= body.Numbered.Count > 0;
					bodies.Add(body);
				}
			}

			foreach (var body in bodies)
			{
				_context.Checkpoint.Check();
				_cardOf.Add(body.Node.Id, _cards.Count);
				_cards.Add(Card(body, ends.GetValueOrDefault(body.Node.Id)));
			}
		}

		private CardBody Body(FlowNode node, string name)
		{
			var rows = new List<ErRow>();
			var (keys, names, types, tags, details) = (0, 0.0, 0.0, 0.0, 0.0);
			foreach (var column in node.Attributes ?? [])
			{
				_context.Checkpoint.Check();
				var row = Row(column);
				rows.Add(row);
				keys = Math.Max(keys, row.Keys.Count);
				names = Math.Max(names, row.Name.Width);
				types = Math.Max(types, row.Type.Width);
				tags = Math.Max(tags, row.Tags.Width);
				details = Math.Max(details, row.Details.Width);
			}

			var nameX = PadX + (keys * KeyWidth);
			var typeX = nameX + names + PartGap;
			var tagsX = typeX + types + (tags > 0 ? PartGap : 0);
			var detailsX = tagsX + tags + (details > 0 ? PartGap : 0);
			var width = rows.Count == 0 ? 0 : detailsX + details + PadX;
			var numbered = new List<string>();
			var foot = Foot(_details.Table(name).Notes, width - (2 * PadX), numbered);
			return new CardBody(node, name, rows, foot, numbered) { Width = width, NameX = nameX, TypeX = typeX, TagsX = tagsX, DetailsX = detailsX };
		}

		private ErCard Card(CardBody body, int ends)
		{
			var (node, foot, width) = (body.Node, body.Foot, body.Width);
			var head = Head(node.Label, _details.Table(body.Name), body.Numbered, Math.Max(width - (2 * PadX), foot.Width));
			var inside = Math.Max(head.Width, foot.Width) + (2 * PadX);
			var card = new ErCard(node.Id, body.Name, _paints.Card(node, body.Rows.Count > 0), head, body.Rows)
			{
				Area = node.ParentId is { } parent ? _areaOf.GetValueOrDefault(parent, -1) : -1,
				Width = Math.Ceiling(Math.Max(Math.Max(width, LeastWidth), Math.Max(inside, (ends + 1) * EndRoom))),
				HeadHeight = Math.Max(LeastHead, head.Height + (2 * HeadPad)),
				Foot = foot,
				KeysX = PadX,
				NameX = body.NameX,
				TypeX = body.TypeX,
				TagsX = body.TagsX,
				DetailsX = body.DetailsX,
			};
			card.Stack();
			return card;
		}

		/// <summary>The rows and the foot of a card, which are measured before its head.</summary>
		private sealed class CardBody(FlowNode node, string name, List<ErRow> rows, ErParts foot, List<string> numbered)
		{
			public FlowNode Node { get; } = node;

			/// <summary>The table's name in the source.</summary>
			public string Name { get; } = name;

			public List<ErRow> Rows { get; } = rows;

			public ErParts Foot { get; } = foot;

			/// <summary>The notes about the table that are numbers in its head.</summary>
			public List<string> Numbered { get; } = numbered;

			/// <summary>The width that the rows take, or 0 without one.</summary>
			public double Width { get; init; }

			public double NameX { get; init; }

			public double TypeX { get; init; }

			public double TagsX { get; init; }

			public double DetailsX { get; init; }
		}

		private ErRow Row(ErAttribute column)
		{
			var keys = new List<ErKey>(column.Keys.Count);
			foreach (var key in (ReadOnlySpan<ErKey>)[ErKey.Primary, ErKey.Foreign, ErKey.Unique])
			{
				if (ErForeignKeys.Has(column, ErKeySign.Letters(key)))
				{
					keys.Add(key);
				}
			}

			var name = Measure(column.Name, CellWidth, CellMost, NameKind(keys));
			var type = Measure(column.Type, CellWidth, CellMost, ErTextKind.Type);
			var said = new ErColumnDetails(column.Annotations);
			var numbered = new List<string>();
			var details = Beside(column, said, numbered);
			var tags = Tags(said.Marks, numbered, CellWidth);
			var height = Math.Max(Math.Max(name.Height, type.Height), Math.Max(tags.Height, details.Height));
			return new ErRow(column, keys, name, type, tags, details) { Marks = said.Marks, Height = Math.Max(LeastRow, height + (2 * RowPad)) };
		}

		private void AddLines()
		{
			var columns = ErForeignKeys.Of(_db, _context.Checkpoint);
			for (var i = 0; i < _db.Relationships.Count; i++)
			{
				_context.Checkpoint.Check();
				var relationship = _db.Relationships[i];
				var source = relationship.Source;
				var column = columns[i];
				var notes = new List<string>();
				ErDetails.AddNotes(notes, source.Annotations);
				_lines.Add(new ErLine(
					ErData.EdgeId(relationship, i),
					i,
					End(relationship.EntityA, source.CardinalityA, column is { AtA: true } a ? a.Column : -1),
					End(relationship.EntityB, source.CardinalityB, column is { AtA: false } b ? b.Column : -1),
					Measure(source.Role, LabelWidth, LabelMost, ErTextKind.Label, generics: false),
					!source.Identifying)
				{
					Tags = Tags([], notes, LabelWidth),
				});
			}
		}

		// An entity whose name a later subgraph has is drawn as the subgraph, and so is the end of a line to it.
		private ErEnd End(string id, ErCardinality cardinality, int column)
		{
			if (_cardOf.TryGetValue(id, out var card))
			{
				return new ErEnd(card, -1, column, cardinality);
			}

			if (!_areaOf.TryGetValue(id, out var area))
			{
				foreach (var entity in _db.Entities)
				{
					if (entity.Id == id)
					{
						area = _areaOf[entity.Name];
					}
				}
			}

			return new ErEnd(-1, area, -1, cardinality);
		}

		/// <summary>The text as the source means it, without its Markdown, in lines.</summary>
		/// <param name="generics">
		/// Whether a pair of <c>~</c> is the <c>&lt;</c> and <c>&gt;</c> of a generic type, as mermaid.js reads it in the name and the
		/// cells of an entity only.
		/// </param>
		private ErText Measure(string text, double width, double most, ErTextKind kind, bool generics = true) =>
			string.IsNullOrWhiteSpace(text) ? ErText.None : Fit(Plain(text, generics), width, most, kind);

		// The characters that the text shows, a part for each line. A tag among them is one that the source escapes.
		private List<string> Plain(string text, bool generics)
		{
			// A browser reads </br> as <br>.
			text = text.Replace("</br>", "<br>", StringComparison.Ordinal);
			var generic = generics ? Class.ClassMemberText.GenericTypes(text) : text;
			if (generic != text)
			{
				generic = generic.Replace("<", "&lt;", StringComparison.Ordinal).Replace(">", "&gt;", StringComparison.Ordinal);
			}

			var parts = new List<string>();
			var part = new StringBuilder(text.Length);
			foreach (var line in FlowchartLabelText.Lines(generic, FlowchartLabelType.Markdown, true, _autoWrap))
			{
				foreach (var run in line)
				{
					part.Append(run.Text);
				}

				parts.Add(part.ToString());
				part.Clear();
			}

			return parts;
		}

		/// <summary>Puts a group's title at the left of its top, past any line that comes through there. One with no free place stands over a line.</summary>
		private void PlaceTitle(ErArea area)
		{
			var (width, height) = (area.TitleWidth, area.TitleHeight);
			var (left, right) = (area.Box.X + PadX, area.Box.Right - PadX - width);
			area.TitleY = area.Box.Y + 8;
			(area.TitleX, area.IsCrossed) = (left, true);
			var (top, bottom) = (area.TitleY - 2, area.TitleY + height + 2);
			for (var x = left; x <= right;)
			{
				var next = x;
				foreach (var line in _lines)
				{
					for (var i = 1; i < line.Points.Count; i++)
					{
						var (a, b) = (line.Points[i - 1], line.Points[i]);
						if (Math.Min(a.Y, b.Y) < bottom && Math.Max(a.Y, b.Y) > top && Math.Min(a.X, b.X) < x + width + CharacterGap && Math.Max(a.X, b.X) > x - CharacterGap)
						{
							next = Math.Max(next, Math.Max(a.X, b.X) + CharacterGap + 0.5);
						}
					}

					if (line.HasLabel && line.LabelBox is var box && box.Y < bottom && box.Bottom > top && box.X < x + width && box.Right > x)
					{
						next = Math.Max(next, box.Right + 0.5);
					}
				}

				if (next == x)
				{
					(area.TitleX, area.IsCrossed) = (x, false);
					return;
				}

				x = next;
			}
		}

		/// <summary>
		/// The width of a title with which the group has a free place for it beside all lines that come through its top, or
		/// <c>null</c> when a line runs along the top. The engine keeps the members in the middle of a wider group.
		/// </summary>
		private double? WidthForTitle(ErArea area)
		{
			var (box, low, high) = (area.Box, double.PositiveInfinity, double.NegativeInfinity);
			var (top, bottom) = (area.TitleY - 2, area.TitleY + area.TitleHeight + 2);
			void Take(double left, double right, double upper, double lower)
			{
				if (upper < bottom && lower > top && left < box.Right && right > box.X)
				{
					(low, high) = (Math.Min(low, left), Math.Max(high, right));
				}
			}

			foreach (var line in _lines)
			{
				for (var i = 1; i < line.Points.Count; i++)
				{
					var (a, b) = (line.Points[i - 1], line.Points[i]);
					Take(Math.Min(a.X, b.X), Math.Max(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.Y, b.Y));
				}

				if (line.HasLabel)
				{
					Take(line.LabelBox.X, line.LabelBox.Right, line.LabelBox.Y, line.LabelBox.Bottom);
				}
			}

			if (low <= box.X && high >= box.Right)
			{
				return null;
			}

			var middle = box.X + (box.Width / 2);
			var half = Math.Min(middle - low, high - middle) + CharacterGap + 1 + area.TitleWidth + PadX;
			return Math.Ceiling(2 * (half - ErPlacement.AreaPadding));
		}

		private ErLayout Finish()
		{
			var (left, top, right, bottom) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
			void Take(SequenceRect box)
			{
				(left, top) = (Math.Min(left, box.X), Math.Min(top, box.Y));
				(right, bottom) = (Math.Max(right, box.Right), Math.Max(bottom, box.Bottom));
			}

			foreach (var area in _areas)
			{
				Take(area.Box);
				Take(new SequenceRect(area.TitleX, area.TitleY, area.TitleWidth, area.TitleHeight));
			}

			foreach (var card in _cards)
			{
				Take(card.Box);
			}

			foreach (var line in _lines)
			{
				foreach (var point in line.Points)
				{
					Take(new SequenceRect(point.X - 1, point.Y - 1, 2, 2));
				}

				if (line.HasLabel)
				{
					Take(line.LabelBox);
				}
			}

			var (width, height) = right >= left ? (right - left, bottom - top) : (0, 0);
			var title = _document.Title;
			var stray = new List<FrameNote>();
			foreach (var note in _details.Stray)
			{
				stray.Add(FrameNote.Of(note));
			}

			var words = DiagramFrame.Of(_document.DiagramAnnotations, string.IsNullOrWhiteSpace(title) ? null : EntityCodes.Decode(title), Legend(), Number(), stray);
			var margin = 0.0;
			var frame = FrameLayout.Of(words, width, height, _context);
			if (frame.PictureX == 0)
			{
				margin = FrameLayout.Margin;
				frame = FrameLayout.Of(words, width + (2 * margin), height + (2 * margin), _context);
			}

			if (right >= left)
			{
				Move(frame.PictureX + margin - left, frame.PictureY + margin - top);
			}

			foreach (var line in _lines)
			{
				line.From.Behind = Behind(line.From);
				line.To.Behind = Behind(line.To);
				line.LabelFill = Behind(line);
			}

			var drawing = new ErEnhancedDrawing(frame, _paints.Colors(_areas), _tones)
			{
				CornerRadius = _context.Look.CornerRadius ?? 6,
				Shadow = _context.Look.Shadow,
				Sheen = _context.Look.Sheen,
				Areas = _areas,
				Cards = _cards,
				Lines = _lines,
			};
			var config = _context.Config;
			return new ErLayout(
				frame.Width,
				config.Er.UseMaxWidth ?? true ? null : frame.Height,
				new SvgViewBox(0, 0, frame.Width, frame.Height),
				new FlowchartDrawing(),
				null,
				new FlowchartStyle(FlowchartDagre.ErDiagramType, config.Look ?? "classic", null, null, null, null, null, null, config.FontSize ?? 16),
				[],
				[])
			{
				Enhanced = drawing,
			};
		}

		private void Move(double dx, double dy)
		{
			foreach (var area in _areas)
			{
				area.Box = new SequenceRect(area.Box.X + dx, area.Box.Y + dy, area.Box.Width, area.Box.Height);
				(area.TitleX, area.TitleY) = (area.TitleX + dx, area.TitleY + dy);
			}

			foreach (var card in _cards)
			{
				(card.X, card.Y) = (card.X + dx, card.Y + dy);
			}

			foreach (var line in _lines)
			{
				for (var i = 0; i < line.Points.Count; i++)
				{
					line.Points[i] = new(line.Points[i].X + dx, line.Points[i].Y + dy);
				}

				line.From.Point = new(line.From.Point.X + dx, line.From.Point.Y + dy);
				line.To.Point = new(line.To.Point.X + dx, line.To.Point.Y + dy);
				(line.LabelX, line.LabelY) = (line.LabelX + dx, line.LabelY + dy);
			}
		}

		// The fill under the signs of an end: that of the group around the card, or around the group, that it meets.
		private string Behind(ErEnd end)
		{
			var area = end.Card >= 0 ? _cards[end.Card].Area : _areas[end.Area].Parent;
			return area >= 0 ? _areas[area].Paint.Fill : _paints.Background.Hex;
		}

		// The fill of the innermost group around the label. A group comes after the ones around it.
		private string Behind(ErLine line)
		{
			var fill = _paints.Background.Hex;
			foreach (var area in _areas)
			{
				if (line.LabelX >= area.Box.X && line.LabelX <= area.Box.Right && line.LabelY >= area.Box.Y && line.LabelY <= area.Box.Bottom)
				{
					fill = area.Paint.Fill;
				}
			}

			return fill;
		}

		/// <summary>The signs that the picture has, each with its words.</summary>
		private List<LegendEntry> Legend()
		{
			var legend = new List<LegendEntry>();
			var ink = _paints.Ink.Hex;
			foreach (var key in (ReadOnlySpan<ErKey>)[ErKey.Primary, ErKey.Foreign, ErKey.Unique])
			{
				if (HasKey(key))
				{
					legend.Add(LegendEntry.Drawing(ErKeySign.Words(key), KeySignWidth, (svg, x, y) => ErKeySign.Write(svg, key, x + (KeySignWidth / 2), y, ink)));
				}
			}

			AddMarks(legend);
			var (line, background) = (_paints.Colors(_areas).Line, _paints.Background.Hex);
			foreach (var cardinality in (ReadOnlySpan<ErCardinality>)[ErCardinality.OnlyOne, ErCardinality.ZeroOrOne, ErCardinality.OneOrMore, ErCardinality.ZeroOrMore])
			{
				if (HasCardinality(cardinality))
				{
					legend.Add(LegendEntry.Drawing(Words(cardinality), 30, (svg, x, y) => ErEnhancedRenderer.WriteSample(svg, cardinality, x, x + 30, y, line, background)));
				}
			}

			foreach (var relationship in _lines)
			{
				if (relationship.IsDashed)
				{
					legend.Add(LegendEntry.Line("Non-identifying", line, ErEnhancedRenderer.Dash));
					break;
				}
			}

			return legend;
		}

		private bool HasKey(ErKey key)
		{
			foreach (var card in _cards)
			{
				foreach (var row in card.Rows)
				{
					if (row.Keys.Contains(key))
					{
						return true;
					}
				}
			}

			return false;
		}

		private bool HasCardinality(ErCardinality cardinality)
		{
			foreach (var line in _lines)
			{
				if (line.From.Cardinality == cardinality || line.To.Cardinality == cardinality)
				{
					return true;
				}
			}

			return false;
		}

		private static string Words(ErCardinality cardinality) => cardinality switch
		{
			ErCardinality.OnlyOne => "Exactly one",
			ErCardinality.ZeroOrOne => "Zero or one",
			ErCardinality.OneOrMore => "One or more",
			_ => "Zero or more",
		};
	}

	/// <summary>The font of a column's name by its keys.</summary>
	public static ErTextKind NameKind(List<ErKey> keys) => keys.Contains(ErKey.Primary) ? ErTextKind.PrimaryKey : ErTextKind.Column;

	/// <summary>The colours of the theme and of the source's styles, kept readable on what they stand on.</summary>
	private sealed class Paints
	{
		private const double GroupStrength = 0.5;
		private const double HeadTint = 0.07;

		/// <summary>The contrast under which the name of a table does not stand out from its columns.</summary>
		private const double LeastTint = 1.03;
		private const double RuleStrength = 0.14;
		private const double QuietStrength = 0.72;

		private readonly MermaidValue? _variables;
		private readonly SchemeColor _line;
		private readonly SchemeColor _outline;
		private readonly SchemeColor _head;
		private readonly SchemeColor _body;
		private readonly SchemeColor _group;
		private readonly SchemeColor _groupOutline;
		private ErColors? _colors;

		public Paints(DiagramRenderContext context, DiagramTones tones)
		{
			_variables = context.Config.ThemeVariables;
			var plain = tones[DiagramTone.Plain];
			Background = Of("background", SchemeColor.White);
			Ink = SchemeColor.FromKhroma(plain.Text);
			_line = Of("lineColor", Ink);
			_outline = Of("nodeBorder", SchemeColor.FromKhroma(plain.Outline));
			_head = Of("mainBkg", SchemeColor.FromKhroma(plain.Fill));
			_body = Of("rowOdd", SchemeColor.Mix(_head, Background, 0.3));
			if (SchemeColor.Contrast(_head, _body) < LeastTint)
			{
				_head = SchemeColor.Mix(Ink, _head, HeadTint);
			}

			_group = SchemeColor.Mix(Of("clusterBkg", _head), Background, GroupStrength);
			_groupOutline = Of("clusterBorder", _outline);
		}

		public SchemeColor Background { get; }

		public SchemeColor Ink { get; }

		private SchemeColor Of(string name, SchemeColor fallback) => AnimationRoles.Opaque(AnimationRoles.Variable(_variables, name), fallback);

		public ErColors Colors(List<ErArea> areas)
		{
			if (_colors is null)
			{
				var behind = new SchemeColor[areas.Count + 1];
				behind[0] = Background;
				for (var i = 0; i < areas.Count; i++)
				{
					behind[i + 1] = SchemeColor.FromKhroma(areas[i].Paint.Fill);
				}

				_colors = new ErColors
				{
					Background = Background.Hex,
					Line = SchemeColor.Readable(_line, behind, DiagramTones.LineContrast).Hex,
					Text = SchemeColor.Readable(Ink, behind, DiagramTones.TextContrast).Hex,
				};
			}

			return _colors;
		}

		public ErPaint Card(FlowNode node, bool hasRows)
		{
			var fill = Style(node, "fill", _head);
			var ink = Style(node, "color", Ink);
			var body = hasRows ? _body : fill;
			var text = SchemeColor.Readable(ink, [body], DiagramTones.TextContrast);
			return new ErPaint
			{
				Fill = fill.Hex,
				Body = body.Hex,
				Outline = Outline(node, _outline, [Background]).Hex,
				OutlineWidth = OutlineWidth(node),
				OutlineDash = OutlineDash(node),
				Name = SchemeColor.Readable(ink, [fill], DiagramTones.TextContrast).Hex,
				About = SchemeColor.Readable(SchemeColor.Mix(ink, fill, QuietStrength), [fill], DiagramTones.TextContrast).Hex,
				Text = text.Hex,
				Quiet = SchemeColor.Readable(SchemeColor.Mix(text, body, QuietStrength), [body], DiagramTones.TextContrast).Hex,
				Rule = SchemeColor.Mix(text, body, RuleStrength).Hex,
			};
		}

		public ErPaint Group(FlowNode node, string around)
		{
			var fill = Style(node, "fill", _group);
			return new ErPaint
			{
				Fill = fill.Hex,
				Outline = Outline(node, _groupOutline, [SchemeColor.FromKhroma(around)]).Hex,
				OutlineWidth = OutlineWidth(node),
				OutlineDash = OutlineDash(node),
				Name = SchemeColor.Readable(Style(node, "color", Ink), [fill], DiagramTones.TextContrast).Hex,
			};
		}

		private static SchemeColor Style(FlowNode node, string property, SchemeColor fallback)
		{
			var value = FlowchartStyles.StyleValue(node.CssCompiledStyles, node.CssStyles, property);
			return value is null ? fallback : AnimationRoles.Opaque(Plain(value), fallback);
		}

		// An outline that the source gives is drawn as given. The theme's is kept visible.
		private static SchemeColor Outline(FlowNode node, SchemeColor theme, ReadOnlySpan<SchemeColor> behind)
		{
			var visible = SchemeColor.Readable(theme, behind, DiagramTones.LineContrast);
			return Style(node, "stroke", visible);
		}

		private static string Plain(string value)
		{
			var end = value.IndexOf("!important", StringComparison.Ordinal);
			return end < 0 ? value : value[..end].Trim();
		}

		private static double OutlineWidth(FlowNode node)
		{
			var value = FlowchartStyles.StyleValue(node.CssCompiledStyles, node.CssStyles, "stroke-width");
			if (value is null)
			{
				return 1;
			}

			value = Plain(value);
			value = value.EndsWith("px", StringComparison.Ordinal) ? value[..^2].Trim() : value;
			return double.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var width) ? Math.Clamp(width, 0.5, 6) : 1;
		}

		private static string? OutlineDash(FlowNode node)
		{
			var value = FlowchartStyles.StyleValue(node.CssCompiledStyles, node.CssStyles, "stroke-dasharray");
			if (value is null)
			{
				return null;
			}

			value = Plain(value).Replace("px", "", StringComparison.Ordinal);
			return value.Length == 0 || value.Length > 40 || value.AsSpan().ContainsAnyExcept("0123456789., ") ? null : value;
		}
	}
}
