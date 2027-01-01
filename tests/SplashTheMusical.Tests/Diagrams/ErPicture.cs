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

	/// <summary>The texts of a class, such as <c>stm-er-name</c>, each text's own lines joined with <c>|</c>.</summary>
	public List<string> Words(string type) => [.. Texts.Where(t => t.Name == type).Select(t => string.Join('|', t.Lines))];

	public Table this[string name] => Tables.Single(t => t.Name == name);

	/// <summary>
	/// One line for each text that is over another text, past its table or row, or crossed by a line, for each line through
	/// a table, for each pair of cardinalities or tables that meet, and for each part past the canvas.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		var signs = Lines.SelectMany(l => l.Signs).ToList();
		foreach (var box in Texts.Concat(Tables.Select(t => t.Box)).Concat(Groups).Concat(LabelBoxes).Concat(signs).Concat(Lines.Select(l => l.Box)))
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
			var isLabel = text.Name == "stm-er-label";
			var isOfTable = text.Name is "stm-er-name" or "stm-er-column" or "stm-er-type" or "stm-er-comment" or "stm-er-key";
			problems.AddRange(Tables.Where(t => text.Covers(t.Box) && !(isOfTable && t.Box.Holds(text))).Select(t => $"{text} is over {t.Box}"));

			// A label stands on its own line, and has a box under it. The label of a table's relationship with itself stands
			// beside the line.
			var crossing = Lines.Where(l => isLabel ? l.Crosses(text) : text.Rows.Any(l.Crosses)).ToList();
			if (crossing.Count > (isLabel ? 1 : 0))
			{
				problems.Add($"{text} is crossed by {string.Join(" and ", crossing.Select(l => l.Box))}");
			}

			if (isLabel && crossing.Count == 0 && !Lines.Exists(l => l.From == l.To && Around(l.Box, 10).Meets(text)))
			{
				problems.Add($"{text} is on no line");
			}
		}

		foreach (var label in LabelBoxes)
		{
			problems.AddRange(signs.Concat(Tables.Select(t => t.Box)).Where(label.Meets).Select(o => $"{label} is over {o}"));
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

	private static Box Around(Box box, double room) =>
		box with { Left = box.Left - room, Top = box.Top - room, Right = box.Right + room, Bottom = box.Bottom + room };

	private static bool IsOnBorder(Box box, (double X, double Y) point) =>
		point.X >= box.Left - Slack && point.X <= box.Right + Slack && point.Y >= box.Top - Slack && point.Y <= box.Bottom + Slack
		&& (Math.Abs(point.X - box.Left) <= Slack || Math.Abs(point.X - box.Right) <= Slack || Math.Abs(point.Y - box.Top) <= Slack || Math.Abs(point.Y - box.Bottom) <= Slack);

	private static string TypeOf(XElement element) => ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";

	// The attribute output writes an empty text after some others, for flutter_svg.
	private static List<TextBox> TextsOf(XElement element) =>
		[.. element.Elements().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0).Select(e => SequencePicture.ReadText(e, TypeOf(e)))];

	private static Table ReadTable(XElement element)
	{
		var name = (string)element.Attribute("data-id")!;
		var card = element.Elements().Single(e => TypeOf(e) == "stm-er-card");
		var box = SequencePicture.Rect(card, "the table", name);
		var title = TextsOf(element);
		var rows = element.Elements().Where(e => TypeOf(e) == "stm-er-row").ToList();
		var head = element.Elements().Where(e => TypeOf(e) == "stm-er-rule").Select(e => SequencePicture.Bounds(e, "").Top).ToList();
		var tops = new List<double>(head);
		tops.AddRange(rows.Skip(1).Select(r => SequencePicture.Bounds(r.Elements().Single(e => TypeOf(e) == "stm-er-rule"), "").Top));
		var outline = element.Elements().Single(e => TypeOf(e) == "stm-er-outline");
		return new Table(name, box, title.Count == 0 ? null : title[0], [.. rows.Select((r, i) => new Row(
			new Box("the row", $"{i} of {name}", box.Left, tops[i], box.Right, i + 1 < tops.Count ? tops[i + 1] : box.Bottom),
			TextsOf(r),
			[.. r.Elements().Select(TypeOf).Where(t => t is "stm-er-primary" or "stm-er-foreign" or "stm-er-unique")]))])
		{
			Fill = (string)(element.Elements().FirstOrDefault(e => TypeOf(e) == "stm-er-head") ?? card).Attribute("fill")!,
			Outline = (string)outline.Attribute("stroke")!,
			OutlineWidth = (string)outline.Attribute("stroke-width")!,
			OutlineDash = (string?)outline.Attribute("stroke-dasharray"),
		};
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

	/// <summary>A table, with its rows from the top.</summary>
	public sealed record Table(string Name, Box Box, TextBox? Title, IReadOnlyList<Row> Rows)
	{
		public string Fill { get; init; } = "";

		public string Outline { get; init; } = "";

		public string OutlineWidth { get; init; } = "";

		public string? OutlineDash { get; init; }

		public IEnumerable<TextBox> Texts => Rows.SelectMany(r => r.Texts).Concat(Title is null ? [] : [Title]);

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
			if (Title is { } title && !(Box with { Bottom = Rows.Count > 0 ? Rows[0].Box.Top : Box.Bottom }).Holds(title))
			{
				yield return $"{title} is past the name's part of {Box}";
			}

			foreach (var row in Rows)
			{
				foreach (var text in row.Texts.Where(t => !row.Box.Holds(t)))
				{
					yield return $"{text} is past {row.Box}";
				}
			}
		}
	}

	/// <summary>A row with its texts and the classes of its keys' signs.</summary>
	public sealed record Row(Box Box, IReadOnlyList<TextBox> Texts, IReadOnlyList<string> Signs)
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
