using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using Box = SplashTheMusical.Tests.Diagrams.SequencePicture.Box;
using TextBox = SplashTheMusical.Tests.Diagrams.SequencePicture.TextBox;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>An ER diagram in the enhanced layout as its SVG gives it: the tables with their rows, the lines and the texts with their places.</summary>
public sealed class ErPicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	public ErPicture(string svg)
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the diagram: {string.Join(", ", result.Violations)}");
		}

		Root = XDocument.Parse(svg).Root!;
		var view = ((string)Root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (SequencePicture.Parse(view[2]), SequencePicture.Parse(view[3]));
		foreach (var element in Root.Descendants())
		{
			var type = TypeOf(element);
			switch (type)
			{
				case "stm-er-table":
					Tables.Add(ReadTable(element));
					break;
				case "stm-er-relationship":
					Lines.Add(ReadLine(element));
					break;
				case "stm-er-area":
					Groups.Add(SequencePicture.Rect(element, type, (string)element.Parent!.Attribute("data-id")!));
					break;
				case "stm-er-label-box":
					LabelBoxes.Add(SequencePicture.Rect(element, type, ""));
					break;
				case "stm-er-title-box":
					TitleBoxes.Add(SequencePicture.Rect(element, type, ""));
					break;
				case "stm-er-mark":
					Pills.Add(SequencePicture.Rect(element, type, element.Parent!.Value));
					break;
				case "" when element.Name.LocalName == "rect" && TypeOf(element.Parent!) == "stm-mark":
					Numbers.Add(SequencePicture.Rect(element, "stm-mark", element.Parent!.Value));
					break;
				default:
					break;
			}

			if (element.Name.LocalName == "text" && element.Value.Length > 0)
			{
				Texts.Add(SequencePicture.ReadText(element, type));
			}
		}
	}

	public XElement Root { get; }

	public double Width { get; }

	public double Height { get; }

	/// <summary>Every text of the diagram and its frame. <see cref="Box.Name"/> is its class.</summary>
	public List<TextBox> Texts { get; } = [];

	public List<Table> Tables { get; } = [];

	/// <summary>The lines of the relationships, in the source's order.</summary>
	public List<Line> Lines { get; } = [];

	public List<Box> Groups { get; } = [];

	/// <summary>The boxes under the labels of the relationships.</summary>
	public List<Box> LabelBoxes { get; } = [];

	/// <summary>The boxes under the titles of the groups that a line goes through.</summary>
	public List<Box> TitleBoxes { get; } = [];

	/// <summary>The pills of the marks, in the source's order of the tables. <see cref="Box.Id"/> is the mark's name.</summary>
	public List<Box> Pills { get; } = [];

	/// <summary>The numbered marks, in the picture and then under it. <see cref="Box.Id"/> is the number.</summary>
	public List<Box> Numbers { get; } = [];

	/// <summary>The texts of a class, such as <c>stm-er-name</c>, each text's own lines joined with <c>|</c>.</summary>
	public List<string> Words(string type) => [.. Texts.Where(t => t.Name == type).Select(t => string.Join('|', t.Lines))];

	public Table this[string name] => Tables.Single(t => t.Name == name);

	/// <summary>
	/// One line for each text or mark that is over another one, past its table or row, or crossed by a line, for each line through
	/// a table, for each pair of cardinalities or tables that meet, and for each part past the canvas.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		var signs = Lines.SelectMany(l => l.Signs).ToList();
		var tags = Pills.Concat(Numbers).ToList();
		foreach (var box in Texts.Concat(tags).Concat(Tables.Select(t => t.Box)).Concat(Groups).Concat(LabelBoxes).Concat(signs).Concat(Lines.Select(l => l.Box)))
		{
			if (box.Left < -Slack || box.Top < -Slack || box.Right > Width + Slack || box.Bottom > Height + Slack)
			{
				problems.Add($"{box} is cut at {Width} by {Height}");
			}
		}

		for (var i = 0; i < Texts.Count; i++)
		{
			var text = Texts[i];
			problems.AddRange(Texts.Skip(i + 1).Where(text.Covers).Select(o => $"{text} is over {o}"));
			problems.AddRange(signs.Where(text.Covers).Select(o => $"{text} is over {o}"));
			var own = tags.Find(t => t.Holds(text));
			var isLabel = text.Name == "stm-er-label" || (own?.Name == "stm-mark" && LabelBoxes.Exists(l => l.Holds(own)));
			problems.AddRange(tags.Where(t => t != own && text.Covers(t)).Select(t => $"{text} is over {t}"));
			if (text.Name == "stm-er-mark-name" && own is null)
			{
				problems.Add($"{text} is past its pill");
			}

			problems.AddRange(Tables.Where(t => text.Covers(t.Box) && !t.Texts.Any(o => o.Rows[0] == text.Rows[0])).Select(t => $"{text} is over {t.Box}"));

			// A label stands on its own line, and has a box under it.
			var crossing = Lines.Where(l => isLabel ? l.Crosses(text) : text.Rows.Any(l.Crosses)).ToList();
			if (crossing.Count > (isLabel ? 1 : 0) && !TitleBoxes.Exists(b => b.Holds(text)))
			{
				problems.Add($"{text} is crossed by {string.Join(" and ", crossing.Select(l => l.Box))}");
			}

		}

		foreach (var label in LabelBoxes)
		{
			problems.AddRange(signs.Concat(Tables.Select(t => t.Box)).Where(label.Meets).Select(o => $"{label} is over {o}"));
			if (!Lines.Exists(l => l.Crosses(label) || (l.From == l.To && Around(l.Box, 10).Meets(label))))
			{
				problems.Add($"{label} is on no line");
			}
		}

		for (var i = 0; i < tags.Count; i++)
		{
			var tag = tags[i];
			problems.AddRange(tags.Skip(i + 1).Concat(signs).Where(tag.Meets).Select(o => $"{tag} is over {o}"));
			problems.AddRange(Tables.Where(t => tag.Meets(t.Box) && !t.Tags.Contains(tag)).Select(t => $"{tag} is over {t.Box}"));
			if (!LabelBoxes.Concat(TitleBoxes).Any(l => l.Holds(tag)))
			{
				problems.AddRange(Lines.Where(l => l.Crosses(tag)).Select(l => $"{tag} is crossed by {l.Box}"));
			}
		}

		foreach (var table in Tables)
		{
			problems.AddRange(table.Problems());
			problems.AddRange(Lines.Where(l => l.Crosses(table.Box)).Select(l => $"{table.Box} is crossed by {l.Box}"));
			problems.AddRange(Tables.Where(t => t != table && t.Box.Meets(table.Box)).Select(t => $"{table.Box} is over {t.Box}"));
		}

		for (var i = 0; i < signs.Count; i++)
		{
			problems.AddRange(signs.Skip(i + 1).Where(signs[i].Meets).Select(o => $"{signs[i]} is over {o}"));
		}

		return problems;
	}

	/// <summary>
	/// One line for each relationship whose line does not end at the row of its foreign key, where the source shows which one
	/// it is, and for each other end at the side of a row, where it would point at a column that the source does not name.
	/// </summary>
	internal List<string> EndProblems(ErDocument document)
	{
		var db = ErDb.From(document);
		var columns = ErForeignKeys.Of(db);
		var problems = new List<string>();
		Lines.Count.Should().Be(db.Relationships.Count);
		for (var i = 0; i < Lines.Count; i++)
		{
			var (line, relationship, column) = (Lines[i], db.Relationships[i], columns[i]);
			Check(line.Start, relationship.EntityA, column is { AtA: true } a ? a.Column : null);
			Check(line.End, relationship.EntityB, column is { AtA: false } b ? b.Column : null);

			void Check((double X, double Y) end, string id, int? row)
			{
				if (db.Entities.Find(e => e.Id == id) is not { } entity || db.IsSubgraph(entity.Name))
				{
					var name = db.Entities.Find(e => e.Id == id)?.Name ?? id;
					if (!Groups.Exists(g => g.Id == name && IsOnBorder(g, end)))
					{
						problems.Add($"{line.Box} does not end at the group {name}");
					}

					return;
				}

				var table = this[entity.Name];
				if (!IsOnBorder(table.Box, end))
				{
					problems.Add($"{line.Box} ends at {end}, and not at {table.Box}");
				}
				else if (row is { } at)
				{
					if (table.RowAt(end) != at)
					{
						problems.Add($"{line.Box} ends at row {table.RowAt(end)} of {table.Box}, and not at {at}");
					}
				}
				else if (table.RowAt(end) >= 0)
				{
					problems.Add($"{line.Box} points at row {table.RowAt(end)} of {table.Box}");
				}
			}
		}

		return problems;
	}

	/// <summary>
	/// One line for each group of the source without an area, for each table of it that is not in the area, for each other
	/// table that the area meets, for two areas that meet where neither is in the other, and for a title outside its area.
	/// </summary>
	internal List<string> GroupProblems(ErDocument document)
	{
		var db = ErDb.From(document);
		var problems = new List<string>();

		// The id of what holds each subgraph and each table. A table is keyed by its name, which no subgraph has.
		var holders = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in db.Subgraphs)
		{
			foreach (var name in subgraph.Nodes)
			{
				holders.TryAdd(name, subgraph.Id);
			}
		}

		var groups = ErGroup.Of(document, db);
		foreach (var group in groups)
		{
			foreach (var table in group.Tables)
			{
				if (!holders.TryAdd(table, group.Id))
				{
					problems.Add($"{table} is in {group.Name} and in {holders[table]}");
				}
			}

			if (!Groups.Exists(g => g.Id == group.Id && Texts.Exists(t => t.Name == "stm-er-group-title" && g.Holds(t) && Joined(string.Concat(t.Lines)) == Joined(group.Name))))
			{
				problems.Add($"The title of {group.Name} is not in its area");
			}
		}

		var ids = db.Subgraphs.Select(s => s.Id).Concat(groups.Select(g => g.Id)).ToHashSet(StringComparer.Ordinal);
		if (!ids.SetEquals(Groups.Select(g => g.Id)) || ids.Count != Groups.Count)
		{
			problems.Add($"The areas are {string.Join(", ", Groups.Select(g => g.Id))}, and not {string.Join(", ", ids)}");
		}

		for (var i = 0; i < Groups.Count; i++)
		{
			var area = Groups[i];
			foreach (var table in Tables)
			{
				if (IsIn(table.Name, area.Id) ? !area.Holds(table.Box) : area.Meets(table.Box))
				{
					problems.Add($"{table.Box} {(IsIn(table.Name, area.Id) ? "is not in its" : "is over the")} {area}");
				}
			}

			foreach (var other in Groups.Skip(i + 1))
			{
				var isNested = IsIn(other.Id, area.Id) ? area.Holds(other) : IsIn(area.Id, other.Id) ? other.Holds(area) : !area.Meets(other);
				if (!isNested)
				{
					problems.Add($"{area} is over {other}");
				}
			}
		}

		return problems;

		static string Joined(string text) => text.Replace(" ", "", StringComparison.Ordinal);

		bool IsIn(string name, string area)
		{
			for (var depth = 0; depth <= holders.Count && holders.TryGetValue(name, out var holder); depth++)
			{
				if (holder == area)
				{
					return true;
				}

				name = holder;
			}

			return false;
		}
	}

	private static Box Around(Box box, double room) =>
		box with { Left = box.Left - room, Top = box.Top - room, Right = box.Right + room, Bottom = box.Bottom + room };

	private static bool IsOnBorder(Box box, (double X, double Y) point) =>
		point.X >= box.Left - Slack && point.X <= box.Right + Slack && point.Y >= box.Top - Slack && point.Y <= box.Bottom + Slack
		&& (Math.Abs(point.X - box.Left) <= Slack || Math.Abs(point.X - box.Right) <= Slack || Math.Abs(point.Y - box.Top) <= Slack || Math.Abs(point.Y - box.Bottom) <= Slack);

	private static string TypeOf(XElement element) => ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";

	// The attribute output writes an empty text after some others, for flutter_svg.
	private static List<TextBox> TextsOf(XElement element) =>
		[.. element.Elements().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0).Select(e => SequencePicture.ReadText(e, TypeOf(e)))];

	/// <summary>The texts and the marks in the element, also those of a pill or a number.</summary>
	private static (List<TextBox> Texts, List<Box> Tags) Inside(IEnumerable<XElement> elements)
	{
		var (texts, tags) = (new List<TextBox>(), new List<Box>());
		foreach (var element in elements)
		{
			if (TypeOf(element) is "stm-er-tag" or "stm-mark")
			{
				var isPill = TypeOf(element) == "stm-er-tag";
				tags.Add(SequencePicture.Rect(element.Elements().Single(e => e.Name.LocalName == "rect"), isPill ? "stm-er-mark" : "stm-mark", element.Value));
				texts.AddRange(TextsOf(element));
			}
		}

		return (texts, tags);
	}

	private static Table ReadTable(XElement element)
	{
		var name = (string)element.Attribute("data-id")!;
		var card = element.Elements().Single(e => TypeOf(e) == "stm-er-card");
		var box = SequencePicture.Rect(card, "the table", name);
		var (texts, tags) = Inside(element.Elements());
		texts.InsertRange(0, TextsOf(element));
		var rows = element.Elements().Where(e => TypeOf(e) == "stm-er-row").ToList();
		var foot = element.Elements().SingleOrDefault(e => TypeOf(e) == "stm-er-foot");
		var footTop = foot is null ? box.Bottom : RuleOf(foot);
		var tops = new List<double>();
		if (rows.Count > 0)
		{
			tops.Add(RuleOf(element));
			tops.AddRange(rows.Skip(1).Select(RuleOf));
		}

		var outline = element.Elements().Single(e => TypeOf(e) == "stm-er-outline");
		return new Table(name, box, texts, tags, [.. rows.Select((r, i) =>
		{
			var (names, marks) = Inside(r.Elements());
			return new Row(
				new Box("the row", $"{i} of {name}", box.Left, tops[i], box.Right, i + 1 < tops.Count ? tops[i + 1] : footTop),
				[.. TextsOf(r), .. names],
				marks,
				[.. r.Elements().Select(TypeOf).Where(t => t is "stm-er-primary" or "stm-er-foreign" or "stm-er-unique")]);
		})])
		{
			Head = new Box("the head", name, box.Left, box.Top, box.Right, tops.Count > 0 ? tops[0] : footTop),
			Foot = new Box("the foot", name, box.Left, footTop, box.Right, box.Bottom),
			FootTexts = foot is null ? [] : TextsOf(foot),
			Fill = (string)(element.Elements().FirstOrDefault(e => TypeOf(e) == "stm-er-head") ?? card).Attribute("fill")!,
			Body = (string)card.Attribute("fill")!,
			Outline = (string)outline.Attribute("stroke")!,
			OutlineWidth = (string)outline.Attribute("stroke-width")!,
			OutlineDash = (string?)outline.Attribute("stroke-dasharray"),
		};

		static double RuleOf(XElement part) => SequencePicture.Bounds(part.Elements().Single(e => TypeOf(e) == "stm-er-rule"), "").Top;
	}

	private static Line ReadLine(XElement element)
	{
		var (from, to) = ((string)element.Attribute("data-from")!, (string)element.Attribute("data-to")!);
		var path = element.Elements().Single(e => TypeOf(e) == "stm-er-line");
		var points = SequencePicture.Points(path);

		// Each cardinality is a path, and a circle after it for zero.
		var signs = new List<Box>();
		foreach (var sign in element.Elements().Where(e => TypeOf(e) == "stm-er-sign"))
		{
			if (sign.Name.LocalName == "circle")
			{
				var (x, y, r) = (Of("cx"), Of("cy"), Of("r"));
				var last = signs[^1];
				signs[^1] = last with { Left = Math.Min(last.Left, x - r), Top = Math.Min(last.Top, y - r), Right = Math.Max(last.Right, x + r), Bottom = Math.Max(last.Bottom, y + r) };
				double Of(string name) => SequencePicture.Parse((string)sign.Attribute(name)!);
			}
			else
			{
				signs.Add(SequencePicture.Bounds(sign, $"the cardinality of {from} to {to}"));
			}
		}

		return new Line(from, to, points, signs, (string?)path.Attribute("stroke-dasharray") is not null);
	}

	/// <summary>A table, with what stands in its head and its rows from the top.</summary>
	public sealed record Table(string Name, Box Box, IReadOnlyList<TextBox> HeadTexts, IReadOnlyList<Box> HeadTags, IReadOnlyList<Row> Rows)
	{
		public required Box Head { get; init; }

		/// <summary>The part with the notes under the rows. It has no height in a table without one.</summary>
		public required Box Foot { get; init; }

		public IReadOnlyList<TextBox> FootTexts { get; init; } = [];

		/// <summary>The fill of the head.</summary>
		public string Fill { get; init; } = "";

		/// <summary>The fill of the rows and the foot.</summary>
		public string Body { get; init; } = "";

		public string Outline { get; init; } = "";

		public string OutlineWidth { get; init; } = "";

		public string? OutlineDash { get; init; }

		public TextBox? Title => HeadTexts.FirstOrDefault(t => t.Name == "stm-er-name");

		public IEnumerable<TextBox> Texts => HeadTexts.Concat(Rows.SelectMany(r => r.Texts)).Concat(FootTexts);

		public IEnumerable<Box> Tags => HeadTags.Concat(Rows.SelectMany(r => r.Tags));

		/// <summary>The words of a text of the head by its class, such as <c>stm-er-about</c>, or null.</summary>
		public string? this[string type] => HeadTexts.Where(t => t.Name == type).Select(t => string.Join(' ', t.Lines)).FirstOrDefault();

		/// <summary>The place of the row whose side the point is on, or -1 at the table's top, bottom and name.</summary>
		public int RowAt((double X, double Y) point)
		{
			if (Math.Abs(point.X - Box.Left) > Slack && Math.Abs(point.X - Box.Right) > Slack)
			{
				return -1;
			}

			for (var i = 0; i < Rows.Count; i++)
			{
				if (point.Y > Rows[i].Box.Top && point.Y < Rows[i].Box.Bottom)
				{
					return i;
				}
			}

			return -1;
		}

		public IEnumerable<string> Problems()
		{
			foreach (var (part, boxes) in new[] { (Head, HeadTexts.Concat(HeadTags)), (Foot, FootTexts) }.Concat(Rows.Select(r => (r.Box, r.Texts.Concat(r.Tags)))))
			{
				foreach (var box in boxes.Where(b => !part.Holds(b)))
				{
					yield return $"{box} is past {part}";
				}
			}
		}
	}

	/// <summary>A row with its texts, its marks and the classes of its keys' signs.</summary>
	public sealed record Row(Box Box, IReadOnlyList<TextBox> Texts, IReadOnlyList<Box> Tags, IReadOnlyList<string> Signs)
	{
		/// <summary>The words of a text by its class, such as <c>stm-er-type</c>, or null.</summary>
		public string? this[string type] => Texts.Where(t => t.Name == type).Select(t => string.Join(' ', t.Lines)).FirstOrDefault();
	}

	/// <summary>The line of a relationship, from its first end.</summary>
	public sealed record Line(string From, string To, IReadOnlyList<(double X, double Y)> Points, IReadOnlyList<Box> Signs, bool IsDashed)
	{
		public (double X, double Y) Start => Points[0];

		public (double X, double Y) End => Points[^1];

		public Box Box => new("the line", $"{From} to {To}", Points.Min(p => p.X), Points.Min(p => p.Y), Points.Max(p => p.X), Points.Max(p => p.Y));

		/// <summary>Whether a part of the line goes through the box, which a slanted part may pass without doing so.</summary>
		public bool Crosses(Box box)
		{
			for (var i = 1; i < Points.Count; i++)
			{
				var (from, to) = (0.0, 1.0);
				var (a, b) = (Points[i - 1], Points[i]);
				if (Cut(a.X, b.X - a.X, box.Left + Slack, box.Right - Slack) && Cut(a.Y, b.Y - a.Y, box.Top + Slack, box.Bottom - Slack) && from < to)
				{
					return true;
				}

				bool Cut(double start, double length, double low, double high)
				{
					if (length == 0)
					{
						return start > low && start < high;
					}

					var (enter, leave) = ((low - start) / length, (high - start) / length);
					from = Math.Max(from, Math.Min(enter, leave));
					to = Math.Min(to, Math.Max(enter, leave));
					return from < to;
				}
			}

			return false;
		}
	}
}

/// <summary>A look that turns the enhanced layout of an ER diagram on, with the colours of another one.</summary>
public sealed class EnhancedErLook(string name = "enhanced-er", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedErLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public Themes.IThemeProvider? Themes => colors?.Themes;

	public IReadOnlyList<LookClass> Classes => colors?.Classes ?? [];

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["er"] };
}
