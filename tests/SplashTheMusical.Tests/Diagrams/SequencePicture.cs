using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A sequence diagram in the enhanced layout as its SVG gives it: the texts, the boxes and the lines with their places.</summary>
public sealed class SequencePicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	public SequencePicture(string svg)
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the diagram: {string.Join(", ", result.Violations)}");
		}

		Root = XDocument.Parse(svg).Root!;
		var view = ((string)Root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		foreach (var element in Root.Descendants())
		{
			var type = ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";
			switch (element.Name.LocalName)
			{
				case "text" when element.Value.Length > 0:
					Texts.Add(ReadText(element, type));
					break;
				case "rect" when type.StartsWith("stm-seq-", StringComparison.Ordinal):
					Boxes(type).Add(Rect(element, type, (string?)element.Parent!.Attribute("data-id") ?? ""));
					break;
				case "path" when type is "stm-seq-lifeline" or "stm-seq-life-end":
					(type == "stm-seq-lifeline" ? Lifelines : LifeEnds).Add(Bounds(element, type));
					break;
				case "path" when type == "stm-seq-line":
					var points = Points(element);
					var words = element.Parent!.Elements().FirstOrDefault(e => (string?)e.Attribute("class") == "stm-seq-text");
					Lines.Add(new Line((string)element.Parent!.Attribute("data-from")!, (string)element.Parent!.Attribute("data-to")!, points, element.Attribute("stroke-dasharray") is not null)
					{
						Text = words is null ? null : ReadText(words, "stm-seq-text"),
					});
					break;
				case "path" when type is "stm-seq-tab" or "stm-seq-divider":
					(type == "stm-seq-tab" ? Tabs : Dividers).Add(Bounds(element, type) with { Id = (string)element.Parent!.Attribute("data-id")! });
					break;
				case "path" when type == "stm-seq-branch":
					Tints.Add(Bounds(element, type));
					break;
				case "path" when type == "stm-seq-head":
					Heads.Add(Bounds(element, type));
					break;
				case "path" when type == "stm-seq-sign":
					var place = ((string)element.Attribute("transform")!)["translate(".Length..^1].Split(',');
					Signs.Add(new Box(type, "", Parse(place[0]), Parse(place[1]), Parse(place[0]) + 18, Parse(place[1]) + 18));
					break;
				case "circle" when (string?)element.Parent!.Attribute("class") == "stm-tone-sign":
					var middle = ((string)element.Parent.Attribute("transform")!)["translate(".Length..^1].Split(',');
					var (signX, signY, radius) = (Parse(middle[0]), Parse(middle[1]), Number(element, "r"));
					Outcomes.Add(new Box("stm-tone-sign", (string?)element.Parent.Parent!.Attribute("data-id") ?? "", signX - radius, signY - radius, signX + radius, signY + radius));
					break;
				case "rect" when (string?)element.Parent!.Attribute("class") == "stm-mark":
					Marks.Add(Rect(element, "stm-mark", element.Parent.Value));
					break;
				case "circle":
					var (cx, cy, r) = (Number(element, "cx"), Number(element, "cy"), Number(element, "r"));
					Circles.Add(new Box(type, "", cx - r, cy - r, cx + r, cy + r));
					break;
				default:
					break;
			}
		}
	}

	public XElement Root { get; }

	public double Width { get; }

	public double Height { get; }

	/// <summary>Every text of the diagram and its frame. <see cref="Box.Name"/> is its class.</summary>
	public List<TextBox> Texts { get; } = [];

	/// <summary>The cards. One that is repeated under the rows has an empty <see cref="Box.Id"/>.</summary>
	public List<Box> Cards { get; } = [];

	public List<Box> Notes { get; } = [];

	public List<Box> Activations { get; } = [];

	/// <summary>The areas of the groups.</summary>
	public List<Box> Groups { get; } = [];

	/// <summary>The blocks such as <c>loop</c>, in the source's order. <see cref="Box.Id"/> is the db id with an <c>i</c>.</summary>
	public List<Box> Frames { get; } = [];

	/// <summary>The areas of the <c>rect</c> blocks, in the source's order.</summary>
	public List<Box> Areas { get; } = [];

	/// <summary>The tabs of the blocks and their branches, with the id of the block.</summary>
	public List<Box> Tabs { get; } = [];

	/// <summary>The lines over the second branch of a block and each later one.</summary>
	public List<Box> Dividers { get; } = [];

	/// <summary>The tints of every second branch.</summary>
	public List<Box> Tints { get; } = [];

	/// <summary>The pills around the numbers.</summary>
	public List<Box> Pills { get; } = [];

	/// <summary>The parts of the lifelines.</summary>
	public List<Box> Lifelines { get; } = [];

	public List<Box> LifeEnds { get; } = [];

	/// <summary>The lines of the messages, in the source's order.</summary>
	public List<Line> Lines { get; } = [];

	public List<Box> Heads { get; } = [];

	public List<Box> Signs { get; } = [];

	/// <summary>The bands of the phases, in the source's order.</summary>
	public List<Box> Bands { get; } = [];

	/// <summary>The hatched stretches of the waits.</summary>
	public List<Box> Waits { get; } = [];

	/// <summary>The signs of how the messages went, with the id of the message, and the ones of the legend without an id.</summary>
	public List<Box> Outcomes { get; } = [];

	/// <summary>The numbered marks, in the picture and under it. <see cref="Box.Id"/> is the number.</summary>
	public List<Box> Marks { get; } = [];

	/// <summary>The circles of the central connections.</summary>
	public List<Box> Circles { get; } = [];

	/// <summary>The texts of a class, such as <c>stm-seq-text</c>, each text's own lines joined with <c>|</c>.</summary>
	public List<string> Words(string type) => [.. Texts.Where(t => t.Name == type).Select(t => string.Join('|', t.Lines))];

	public Box Card(string id) => Cards.Single(c => c.Id == id);

	public TextBox Text(string words) => Texts.Single(t => string.Join(' ', t.Lines) == words);

	/// <summary>Where the lifeline of a participant stands.</summary>
	public double X(string id) => Card(id).Middle;

	/// <summary>
	/// One line for each text that is over another text, over a card, a note or an activation that is not its own, or on a
	/// line, and for each part past the canvas. A lifeline behind a note or a tab counts as no line under its text. The sides
	/// of the blocks count as lines, and two blocks that touch have a line too.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		foreach (var box in Texts.Concat(Cards).Concat(Notes).Concat(Activations).Concat(Groups).Concat(Frames).Concat(Areas).Concat(Tabs).Concat(Dividers).Concat(Pills).Concat(Lifelines).Concat(LifeEnds).Concat(Heads).Concat(Bands).Concat(Waits).Concat(Outcomes).Concat(Marks).Concat(Lines.Select(l => l.Box)))
		{
			if (box.Left < -Slack || box.Top < -Slack || box.Right > Width + Slack || box.Bottom > Height + Slack)
			{
				problems.Add($"{box} is cut at {Width} by {Height}");
			}
		}

		for (var i = 0; i < Texts.Count; i++)
		{
			var text = Texts[i];
			var own = text.Name switch
			{
				"stm-seq-name" or "stm-seq-kind" or "stm-seq-about" or "stm-seq-links" => Cards,
				"stm-seq-phase-name" or "stm-seq-phase-time" => Bands,
				"stm-seq-note-text" => Notes,
				"stm-seq-number" => Pills,
				"stm-seq-block-word" or "stm-seq-block-title" => Tabs,
				_ when Marks.Any(m => m.Holds(text)) => Cards,
				_ => [],
			};
			if (text.Name.StartsWith("stm-seq-", StringComparison.Ordinal) && text.Name is not ("stm-seq-text" or "stm-seq-group-title" or "stm-seq-time" or "stm-seq-time-word" or "stm-seq-wait-text" or "stm-seq-remark" or "stm-seq-remark-heading") && !own.Any(b => b.Holds(text)))
			{
				problems.Add($"{text} is past its box");
			}

			foreach (var other in Texts.Skip(i + 1).Concat(Cards.Concat(Notes).Concat(Pills).Concat(Tabs).Where(b => !own.Contains(b) || !b.Holds(text))).Concat(Activations.Where(_ => own != Notes && own != Tabs)).Concat(LifeEnds).Concat(Heads).Concat(Circles).Concat(Signs).Concat(Waits).Concat(Outcomes).Concat(Marks.Where(m => !m.Holds(text))))
			{
				if (text.Covers(other))
				{
					problems.Add($"{text} is over {other}");
				}
			}

			foreach (var line in Lines.SelectMany(l => l.Parts).Concat(own == Notes || own == Cards || own == Tabs ? [] : Lifelines).Concat(own == Tabs ? [] : Sides()))
			{
				if (text.Covers(line))
				{
					problems.Add($"{text} is crossed by {line}");
				}
			}
		}

		foreach (var (box, others) in Cards.Select(c => (c, Cards.Concat(Notes))).Concat(Notes.Select(n => (n, Notes.AsEnumerable()))).Concat(Tabs.Select(t => (t, Tabs.Concat(Cards).Concat(Notes).Concat(Heads).Concat(LifeEnds)))))
		{
			problems.AddRange(others.Where(o => o != box && o.Meets(box)).Select(o => $"{box} is over {o}"));
			problems.AddRange(Lines.Where(l => l.Parts.Any(box.Meets)).Select(l => $"{box} is crossed by the line of {l}"));
		}

		foreach (var mark in Marks.Concat(Outcomes).Concat(Waits))
		{
			problems.AddRange(Cards.Where(c => mark.Name != "stm-mark" || !c.Holds(mark)).Concat(Notes).Concat(Tabs).Concat(Marks).Concat(Outcomes).Concat(Heads).Where(o => o != mark && o.Meets(mark)).Select(o => $"{mark} is over {o}"));
			problems.AddRange(Lines.Where(l => l.Parts.Any(mark.Meets)).Select(l => $"{mark} is crossed by the line of {l}"));
			problems.AddRange(Sides().Where(mark.Meets).Select(s => $"{mark} is crossed by {s}"));
		}

		for (var i = 1; i < Bands.Count; i++)
		{
			if (Bands[i].Top < Bands[i - 1].Bottom)
			{
				problems.Add($"{Bands[i]} is over {Bands[i - 1]}");
			}
		}

		foreach (var side in Sides())
		{
			problems.AddRange(Cards.Concat(Notes).Concat(Heads).Concat(LifeEnds).Where(b => b.Meets(side)).Select(b => $"{b} is crossed by {side}"));
			problems.AddRange(Lines.Where(l => l.Parts.Any(p => p.Touches(side))).Select(l => $"{side} crosses the line of {l}"));
		}

		var blocks = Frames.Concat(Areas).ToList();
		for (var i = 0; i < blocks.Count; i++)
		{
			foreach (var other in blocks.Skip(i + 1))
			{
				if (!blocks[i].IsApart(other))
				{
					problems.Add($"{blocks[i]} touches {other}");
				}
			}
		}

		return problems;
	}

	/// <summary>
	/// One line for each message and note that is not between the sides of every block that holds it in the source, under the
	/// tab of its branch and over the next one, and for each that is in a block that does not hold it.
	/// </summary>
	internal List<string> BlockProblems(SequenceDb db)
	{
		var problems = new List<string>();
		if (Cards.Count == 0)
		{
			// A block without a participant has nothing to be around.
			(Frames.Count + Areas.Count).Should().Be(0);
			return problems;
		}

		var (frames, areas, lines, notes) = (new Queue<Box>(Frames), new Queue<Box>(Areas), new Queue<Line>(Lines), new Queue<Box>(Notes));
		var open = new List<(Box Box, int Branch)>();
		foreach (var message in db.Messages)
		{
			switch (message.Type)
			{
				case SequenceLineType.RectStart:
					open.Add((areas.Dequeue(), 0));
					continue;
				case SequenceLineType.LoopStart or SequenceLineType.AltStart or SequenceLineType.OptStart or SequenceLineType.ParStart
					or SequenceLineType.ParOverStart or SequenceLineType.CriticalStart or SequenceLineType.BreakStart:
					open.Add((frames.Dequeue(), 0));
					open[^1].Box.Id.Should().Be($"i{message.Id}");
					continue;
				case SequenceLineType.AltElse or SequenceLineType.ParAnd or SequenceLineType.CriticalOption:
					open[^1] = (open[^1].Box, open[^1].Branch + 1);
					continue;
				case SequenceLineType.LoopEnd or SequenceLineType.AltEnd or SequenceLineType.OptEnd or SequenceLineType.ParEnd
					or SequenceLineType.CriticalEnd or SequenceLineType.BreakEnd or SequenceLineType.RectEnd:
					open.RemoveAt(open.Count - 1);
					continue;
			}

			if (message.To is null)
			{
				continue;
			}

			var parts = new List<Box>();
			if (message.Type == SequenceLineType.Note)
			{
				parts.Add(notes.Dequeue());
			}
			else
			{
				var line = lines.Dequeue();
				parts.Add(line.Box);
				if (line.Text is { } text)
				{
					parts.Add(text);
				}
			}

			foreach (var part in parts)
			{
				foreach (var (box, branch) in open)
				{
					var tabs = Tabs.Where(t => t.Id == box.Id && t.Id.Length > 0).ToList();
					var (top, bottom) = tabs.Count == 0 ? (box.Top, box.Bottom) : (tabs[branch].Bottom, branch + 1 < tabs.Count ? tabs[branch + 1].Top : box.Bottom);
					if (!(box with { Top = top, Bottom = bottom }).Holds(part))
					{
						problems.Add($"{part} is not in branch {branch} of {box}");
					}
				}

				problems.AddRange(Frames.Concat(Areas).Where(b => !open.Exists(o => o.Box == b) && b.Touches(part)).Select(b => $"{part} is in {b}"));
			}
		}

		(frames.Count + areas.Count).Should().Be(0);
		return problems;
	}

	/// <summary>The sides of every block and the lines between the branches, each as a box without a width or a height.</summary>
	private IEnumerable<Box> Sides() => Frames.Concat(Areas).SelectMany(f => new[]
	{
		f with { Name = "the left of " + f.Name, Right = f.Left },
		f with { Name = "the right of " + f.Name, Left = f.Right },
		f with { Name = "the top of " + f.Name, Bottom = f.Top },
		f with { Name = "the bottom of " + f.Name, Top = f.Bottom },
	}).Concat(Dividers);

	private List<Box> Boxes(string type) => type switch
	{
		"stm-seq-card" => Cards,
		"stm-seq-note" => Notes,
		"stm-seq-activation" => Activations,
		"stm-seq-group" => Groups,
		"stm-seq-pill" => Pills,
		"stm-seq-frame" => Frames,
		"stm-seq-rect" => Areas,
		"stm-seq-phase" => Bands,
		"stm-seq-wait" => Waits,
		_ => throw new InvalidOperationException($"No test knows the box {type}."),
	};

	internal static Box Rect(XElement element, string type, string id)
	{
		var (left, top) = (Number(element, "x"), Number(element, "y"));
		return new Box(type, id, left, top, left + Number(element, "width"), top + Number(element, "height"));
	}

	internal static TextBox ReadText(XElement element, string type)
	{
		var spans = element.Elements().Where(e => e.Name.LocalName == "tspan").ToList();
		var parts = spans.Count > 0 ? spans : [element];
		var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
		var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
		var rows = new List<Box>();
		foreach (var part in parts)
		{
			var metrics = TextMeasurer.Default.Measure(part.Value, font);
			var before = (string?)element.Attribute("text-anchor") switch
			{
				"middle" => metrics.Width / 2,
				"end" => metrics.Width,
				_ => 0,
			};
			var (x, y) = (Number(part, "x") - before, Number(part, "y"));
			rows.Add(new Box(type, "", x, y - metrics.Ascent, x + metrics.Width, y + metrics.Descent));
		}

		return new TextBox(type, rows.Min(r => r.Left), rows.Min(r => r.Top), rows.Max(r => r.Right), rows.Max(r => r.Bottom), [.. parts.Select(p => p.Value)]) { Rows = rows, Fill = (string)element.Attribute("fill")! };
	}

	internal static Box Bounds(XElement path, string type)
	{
		var points = Points(path);
		return new Box(type, "", points.Min(p => p.X), points.Min(p => p.Y), points.Max(p => p.X), points.Max(p => p.Y));
	}

	/// <summary>The ends of a path's lines and curves. A curve of a loop counts with its corner.</summary>
	internal static List<(double X, double Y)> Points(XElement path)
	{
		var numbers = ((string)path.Attribute("d")!).Split(['M', 'L', 'Q', 'Z', ','], StringSplitOptions.RemoveEmptyEntries).Select(Parse).ToList();
		return [.. Enumerable.Range(0, numbers.Count / 2).Select(i => (numbers[2 * i], numbers[(2 * i) + 1]))];
	}

	private static double Number(XElement element, string name) => Parse((string?)element.Attribute(name) ?? throw new InvalidOperationException($"{element} has no {name}"));

	internal static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	public record Box(string Name, string Id, double Left, double Top, double Right, double Bottom)
	{
		public double Middle => Math.Round((Left + Right) / 2, 2);

		/// <summary>Whether the two share a part. A line has no width, and meets a box that it goes through.</summary>
		public bool Meets(Box other) =>
			Left < other.Right + (other.Left == other.Right ? Slack : -Slack) && other.Left < Right - Slack && Top < other.Bottom + (other.Top == other.Bottom ? Slack : -Slack) && other.Top < Bottom - Slack
			&& Left < other.Right && Top < other.Bottom;

		public bool Holds(Box other) => other.Left >= Left - Slack && other.Right <= Right + Slack && other.Top >= Top - Slack && other.Bottom <= Bottom + Slack;

		/// <summary>Whether the two share a point, also when both are lines.</summary>
		public bool Touches(Box other) => Left <= other.Right && other.Left <= Right && Top <= other.Bottom && other.Top <= Bottom;

		/// <summary>Whether the two blocks stand beside each other, or one in the other, with room between their sides.</summary>
		public bool IsApart(Box other)
		{
			const double Room = 5;
			bool In(Box inner, Box outer) => inner.Left - outer.Left >= Room && outer.Right - inner.Right >= Room && inner.Top - outer.Top >= Room && outer.Bottom - inner.Bottom >= Room;
			return In(this, other) || In(other, this) || !(this with { Left = Left - Room, Top = Top - Room, Right = Right + Room, Bottom = Bottom + Room }).Touches(other);
		}

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name} {Id} at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}

	public sealed record TextBox(string Name, double Left, double Top, double Right, double Bottom, IReadOnlyList<string> Lines)
		: Box(Name, "", Left, Top, Right, Bottom)
	{
		public string Fill { get; init; } = "";

		/// <summary>The place of each line.</summary>
		public IReadOnlyList<Box> Rows { get; init; } = [];

		/// <summary>Whether one of the lines meets the box, or a line of the other text. A number stands beside a short first line.</summary>
		public bool Covers(Box other) => Rows.Any(r => other is TextBox text ? text.Rows.Any(r.Meets) : r.Meets(other));

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"\"{string.Join('|', Lines)}\" at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}

	/// <summary>The line of a message, from its sender.</summary>
	public sealed record Line(string From, string To, IReadOnlyList<(double X, double Y)> Points, bool Dashed)
	{
		public double Y => Points[0].Y;

		public TextBox? Text { get; init; }

		public Box Box => new("the line", $"{From} to {To}", Points.Min(p => p.X), Points.Min(p => p.Y), Points.Max(p => p.X), Points.Max(p => p.Y));

		public IEnumerable<Box> Parts => Enumerable.Range(1, Points.Count - 1).Select(i => new Box(
			"the line",
			$"{From} to {To}",
			Math.Min(Points[i - 1].X, Points[i].X),
			Math.Min(Points[i - 1].Y, Points[i].Y),
			Math.Max(Points[i - 1].X, Points[i].X),
			Math.Max(Points[i - 1].Y, Points[i].Y)));
	}
}

/// <summary>A look that turns the enhanced layout of a sequence diagram on, with the colours of another one.</summary>
public sealed class EnhancedSequenceLook(string name = "enhanced-sequence", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedSequenceLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public Themes.IThemeProvider? Themes => colors?.Themes;

	public IReadOnlyList<LookClass> Classes => colors?.Classes ?? [];

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["sequence"] };
}
