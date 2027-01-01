using System.Globalization;
using System.Xml.Linq;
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
					Lines.Add(new Line((string)element.Parent!.Attribute("data-from")!, (string)element.Parent!.Attribute("data-to")!, points, element.Attribute("stroke-dasharray") is not null));
					break;
				case "path" when type == "stm-seq-head":
					Heads.Add(Bounds(element, type));
					break;
				case "path" when type == "stm-seq-sign":
					var place = ((string)element.Attribute("transform")!)["translate(".Length..^1].Split(',');
					Signs.Add(new Box(type, "", Parse(place[0]), Parse(place[1]), Parse(place[0]) + 18, Parse(place[1]) + 18));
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

	/// <summary>The pills around the numbers.</summary>
	public List<Box> Pills { get; } = [];

	/// <summary>The parts of the lifelines.</summary>
	public List<Box> Lifelines { get; } = [];

	public List<Box> LifeEnds { get; } = [];

	/// <summary>The lines of the messages, in the source's order.</summary>
	public List<Line> Lines { get; } = [];

	public List<Box> Heads { get; } = [];

	public List<Box> Signs { get; } = [];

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
	/// line, and for each part past the canvas. A lifeline behind a note counts as no line under the note's text.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		foreach (var box in Texts.Concat(Cards).Concat(Notes).Concat(Activations).Concat(Groups).Concat(Pills).Concat(Lifelines).Concat(LifeEnds).Concat(Heads).Concat(Lines.Select(l => l.Box)))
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
				"stm-seq-name" or "stm-seq-kind" or "stm-seq-links" => Cards,
				"stm-seq-note-text" => Notes,
				"stm-seq-number" => Pills,
				_ => [],
			};
			if (text.Name.StartsWith("stm-seq-", StringComparison.Ordinal) && text.Name is not ("stm-seq-text" or "stm-seq-group-title") && !own.Any(b => b.Holds(text)))
			{
				problems.Add($"{text} is past its box");
			}

			foreach (var other in Texts.Skip(i + 1).Concat(Cards.Concat(Notes).Concat(Pills).Where(b => !own.Contains(b) || !b.Holds(text))).Concat(Activations.Where(_ => own != Notes)).Concat(LifeEnds).Concat(Heads).Concat(Circles).Concat(Signs))
			{
				if (text.Covers(other))
				{
					problems.Add($"{text} is over {other}");
				}
			}

			foreach (var line in Lines.SelectMany(l => l.Parts).Concat(own == Notes || own == Cards ? [] : Lifelines))
			{
				if (text.Covers(line))
				{
					problems.Add($"{text} is crossed by {line}");
				}
			}
		}

		foreach (var (box, others) in Cards.Select(c => (c, Cards.Concat(Notes))).Concat(Notes.Select(n => (n, Notes.AsEnumerable()))))
		{
			problems.AddRange(others.Where(o => o != box && o.Meets(box)).Select(o => $"{box} is over {o}"));
			problems.AddRange(Lines.Where(l => l.Parts.Any(box.Meets)).Select(l => $"{box} is crossed by the line of {l}"));
		}

		return problems;
	}

	private List<Box> Boxes(string type) => type switch
	{
		"stm-seq-card" => Cards,
		"stm-seq-note" => Notes,
		"stm-seq-activation" => Activations,
		"stm-seq-group" => Groups,
		"stm-seq-pill" => Pills,
		_ => throw new InvalidOperationException($"No test knows the box {type}."),
	};

	private static Box Rect(XElement element, string type, string id)
	{
		var (left, top) = (Number(element, "x"), Number(element, "y"));
		return new Box(type, id, left, top, left + Number(element, "width"), top + Number(element, "height"));
	}

	private static TextBox ReadText(XElement element, string type)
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

	private static Box Bounds(XElement path, string type)
	{
		var points = Points(path);
		return new Box(type, "", points.Min(p => p.X), points.Min(p => p.Y), points.Max(p => p.X), points.Max(p => p.Y));
	}

	/// <summary>The ends of a path's lines and curves. A curve of a loop counts with its corner.</summary>
	private static List<(double X, double Y)> Points(XElement path)
	{
		var numbers = ((string)path.Attribute("d")!).Split(['M', 'L', 'Q', 'Z', ','], StringSplitOptions.RemoveEmptyEntries).Select(Parse).ToList();
		return [.. Enumerable.Range(0, numbers.Count / 2).Select(i => (numbers[2 * i], numbers[(2 * i) + 1]))];
	}

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	public record Box(string Name, string Id, double Left, double Top, double Right, double Bottom)
	{
		public double Middle => Math.Round((Left + Right) / 2, 2);

		/// <summary>Whether the two share a part. A line has no width, and meets a box that it goes through.</summary>
		public bool Meets(Box other) =>
			Left < other.Right + (other.Left == other.Right ? Slack : -Slack) && other.Left < Right - Slack && Top < other.Bottom + (other.Top == other.Bottom ? Slack : -Slack) && other.Top < Bottom - Slack
			&& Left < other.Right && Top < other.Bottom;

		public bool Holds(Box other) => other.Left >= Left - Slack && other.Right <= Right + Slack && other.Top >= Top - Slack && other.Bottom <= Bottom + Slack;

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
