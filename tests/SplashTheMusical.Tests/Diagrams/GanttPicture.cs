using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A look that draws gantt charts in the enhanced layout, with the colours of another look when it has one.</summary>
public sealed class EnhancedGanttLook(string name = "enhanced-gantt", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedGanttLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public IThemeProvider? Themes => colors?.Themes;

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["gantt"] };
}

/// <summary>A gantt chart in the enhanced layout as its SVG gives it: the texts, the bars and the lines with their places.</summary>
public sealed class GanttPicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	private readonly List<Box> _signs = [];
	private readonly List<Box> _plates = [];
	private readonly List<Box> _marks = [];
	private readonly List<Box> _lines = [];

	public GanttPicture(string svg)
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the chart: {string.Join(", ", result.Violations)}");
		}

		Root = XDocument.Parse(svg).Root!;
		var view = ((string)Root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		foreach (var element in Root.Descendants())
		{
			var type = ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";
			var id = (string?)element.Attribute("id") ?? "";
			switch (element.Name.LocalName)
			{
				case "text" when element.Value.Length > 0:
					Texts.Add(ReadText(element, type, id));
					break;
				case "rect" when type is "stm-gantt-bar" or "stm-gantt-plate" or "stm-gantt-excluded":
					var rect = Rect(element, type, id);
					(type == "stm-gantt-bar" ? Bars : type == "stm-gantt-plate" ? _plates : Bands).Add(rect);
					break;
				case "rect" when type == "stm-gantt-progress":
					Progress.Add(Rect(element, type, id));
					break;
				case "rect" when (string?)element.Parent!.Attribute("class") == "stm-mark":
					_marks.Add(Rect(element, "a mark", id));
					break;
				case "path" when type == "stm-gantt-plan":
					Plans.Add(Bounds(element, type, id));
					break;
				case "path" when type is "stm-gantt-milestone":
					Bars.Add(Bounds(element, type, id));
					break;
				case "path" when type == "stm-gantt-wait":
					Waits.Add(Points(element));
					AddLines(Waits[^1]);
					break;
				case "line":
					var x = Number(element, "x1");
					Markers.Add(new Box(type, id, x, Number(element, "y1"), x, Number(element, "y2")));
					_lines.Add(Markers[^1]);
					break;
				case "circle" when ((string?)element.Parent!.Attribute("transform"))?.StartsWith("translate(", StringComparison.Ordinal) == true:
					var place = ((string)element.Parent.Attribute("transform")!)["translate(".Length..^1].Split(',');
					var (cx, cy, r) = (Parse(place[0]), Parse(place[1]), Number(element, "r"));
					_signs.Add(new Box("a sign", id, cx - r, cy - r, cx + r, cy + r));
					break;
				default:
					break;
			}
		}
	}

	public XElement Root { get; }

	public double Width { get; }

	public double Height { get; }

	/// <summary>Every text of the chart and its frame. <see cref="Box.Name"/> is its class.</summary>
	public List<TextBox> Texts { get; } = [];

	/// <summary>The bars and the milestones.</summary>
	public List<Box> Bars { get; } = [];

	/// <summary>The filled part of each bar with a progress.</summary>
	public List<Box> Progress { get; } = [];

	/// <summary>The outline of each plan.</summary>
	public List<Box> Plans { get; } = [];

	/// <summary>The numbers in the picture, and the same ones before their texts under it.</summary>
	public List<int> Numbers => [.. Texts.Where(IsNumber).Select(t => int.Parse(t.Lines[0], CultureInfo.InvariantCulture))];

	/// <summary>The excluded days.</summary>
	public List<Box> Bands { get; } = [];

	/// <summary>The lines of today and of the <c>vert</c> tasks.</summary>
	public List<Box> Markers { get; } = [];

	/// <summary>The lines of the waiting tasks.</summary>
	public List<List<(double X, double Y)>> Waits { get; } = [];

	/// <summary>The lines of text of a class, such as <c>stm-gantt-task</c>, each text's own joined with <c>|</c>.</summary>
	public List<string> Words(string type) => [.. Texts.Where(t => t.Name == type).Select(t => string.Join('|', t.Lines))];

	public Box Bar(string id) => Bars.Single(b => b.Id == "mermaid-" + id);

	public TextBox Name(string id) => Texts.Single(t => t.Id == $"mermaid-{id}-text");

	/// <summary>
	/// One line for each text over a bar that is not its own, over a plan, a sign, a mark or another text, or crossed by a line with no
	/// plate under it, and for each text, sign and bar past the canvas.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		foreach (var box in Texts.Concat(_signs).Concat(_marks).Concat(Bars).Concat(Plans).Concat(Markers))
		{
			if (box.Left < -Slack || box.Top < -Slack || box.Right > Width + Slack || box.Bottom > Height + Slack)
			{
				problems.Add($"{box} is cut at {Width} by {Height}");
			}
		}

		for (var i = 0; i < Texts.Count; i++)
		{
			var text = Texts[i];
			foreach (var bar in Bars.Where(text.Meets))
			{
				if (text.Id != bar.Id + "-text" || text.Left < bar.Left || text.Right > bar.Right)
				{
					problems.Add($"{text} is over {bar}");
				}
			}

			foreach (var other in Texts.Skip(i + 1).Concat(_signs).Concat(IsNumber(text) ? [] : _marks).Concat(text.Id.Length > 0 && Bars.Any(b => text.Id == b.Id + "-text") ? [] : Plans).Where(text.Meets))
			{
				problems.Add($"{text} is over {other}");
			}

			if (!IsNumber(text) && _lines.Any(text.Meets) && !_plates.Concat(Bars).Any(p => p.Left <= text.Left && p.Right >= text.Right && p.Meets(text)))
			{
				problems.Add($"{text} is crossed by a line");
			}
		}

		return problems;
	}

	private bool IsNumber(TextBox text) => text.Name.Length == 0 && _marks.Any(text.Meets);

	private static Box Rect(XElement element, string type, string id)
	{
		var (left, top) = (Number(element, "x"), Number(element, "y"));
		return new Box(type, id, left, top, left + Number(element, "width"), top + Number(element, "height"));
	}

	private void AddLines(List<(double X, double Y)> points)
	{
		for (var i = 1; i < points.Count; i++)
		{
			var (a, b) = (points[i - 1], points[i]);
			_lines.Add(new Box("a line", "", Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y)));
		}
	}

	private static TextBox ReadText(XElement element, string type, string id)
	{
		var spans = element.Elements().Where(e => e.Name.LocalName == "tspan" && e.Attribute("y") is not null).ToList();
		var parts = spans.Count > 0 ? spans : [element];
		var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
		var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
		var (left, top, right, bottom) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
		foreach (var part in parts)
		{
			var metrics = TextMeasurer.Default.Measure(part.Value, font);
			var x = Number(part, "x") - ((string?)element.Attribute("text-anchor") == "middle" ? metrics.Width / 2 : 0);
			var y = Number(part, "y");
			(left, top) = (Math.Min(left, x), Math.Min(top, y - metrics.Ascent));
			(right, bottom) = (Math.Max(right, x + metrics.Width), Math.Max(bottom, y + metrics.Descent));
		}

		return new TextBox(type, id, left, top, right, bottom, [.. parts.Select(p => p.Value)]);
	}

	private static Box Bounds(XElement path, string type, string id)
	{
		var points = Points(path);
		return new Box(type, id, points.Min(p => p.X), points.Min(p => p.Y), points.Max(p => p.X), points.Max(p => p.Y));
	}

	private static List<(double X, double Y)> Points(XElement path) =>
		[.. ((string)path.Attribute("d")!).Split(['M', 'L', 'Z'], StringSplitOptions.RemoveEmptyEntries).Select(p => p.Split(',')).Select(p => (Parse(p[0]), Parse(p[1])))];

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	public record Box(string Name, string Id, double Left, double Top, double Right, double Bottom)
	{
		public double Middle => (Left + Right) / 2;

		public bool Meets(Box other) =>
			Left < other.Right - Slack && other.Left < Right - Slack && Top < other.Bottom - Slack && other.Top < Bottom - Slack;

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name} {Id} at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}

	public sealed record TextBox(string Name, string Id, double Left, double Top, double Right, double Bottom, IReadOnlyList<string> Lines)
		: Box(Name, Id, Left, Top, Right, Bottom)
	{
		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"\"{string.Join('|', Lines)}\" at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}
}
