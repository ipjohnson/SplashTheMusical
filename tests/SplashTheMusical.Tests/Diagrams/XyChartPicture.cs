using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>An XY chart in the enhanced layout as its SVG gives it: the texts, the bars and the lines with their places.</summary>
public sealed class XyChartPicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	private readonly SchemeColor _background;
	private readonly List<Box> _marks = [];
	private readonly List<Box> _plates = [];

	/// <param name="background">The colour of the page, which a chart with a background of its own covers.</param>
	public XyChartPicture(string svg, string background = "#ffffff")
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the chart: {string.Join(", ", result.Violations)}");
		}

		Root = XDocument.Parse(svg).Root!;
		_background = SchemeColor.FromKhroma(background);
		var view = ((string)Root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		foreach (var element in Root.Descendants())
		{
			var type = ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";
			var id = (string?)element.Attribute("data-id") ?? "";
			switch (element.Name.LocalName)
			{
				case "text" when element.Value.Length > 0:
					Texts.Add(ReadText(element, type));
					break;
				case "rect" when type == "stm-xy-background":
					_background = SchemeColor.FromKhroma((string)element.Attribute("fill")!);
					break;
				case "rect" when type == "stm-xy-plate":
					_plates.Add(Rect(element, type, id));
					break;
				case "rect" when type == "stm-series-bar" && id.Length > 0:
					Bars.Add(Rect(element, type, id));
					break;
				case "rect" when (string?)element.Parent!.Attribute("class") == "stm-mark":
					_marks.Add(Rect(element, type, id));
					break;
				case "path" when type == "stm-xy-line":
					Lines.Add(new Line(id, Points(element), (string)element.Attribute("stroke")!));
					break;
				case "path" when type == "stm-xy-leader":
					Leaders.Add(new Line(id, Points(element), (string)element.Attribute("stroke")!));
					break;
				case "path" when type is "stm-xy-step" or "stm-xy-tick" or "stm-xy-baseline":
					(type == "stm-xy-step" ? Grid : type == "stm-xy-tick" ? Ticks : Baselines).Add(new Line(type, Points(element), (string)element.Attribute("stroke")!));
					break;
				case "circle" or "path" when type == "stm-series-marker" && (string?)element.Parent!.Attribute("class") != "stm-frame-sample":
					Markers.Add(Marker(element));
					break;
				default:
					break;
			}
		}
	}

	public XElement Root { get; }

	public double Width { get; }

	public double Height { get; }

	/// <summary>Every text of the chart and its frame. <see cref="Text.Name"/> is its class.</summary>
	public List<Text> Texts { get; } = [];

	public List<Box> Bars { get; } = [];

	public List<Line> Lines { get; } = [];

	/// <summary>The middle of each marker with what draws it: the path of its shape, or its circle with the radius.</summary>
	public List<(double X, double Y, string Shape)> Markers { get; } = [];

	public List<Line> Leaders { get; } = [];

	public List<Line> Grid { get; } = [];

	public List<Line> Ticks { get; } = [];

	public List<Line> Baselines { get; } = [];

	/// <summary>The numbers of the marks, in the chart and under it.</summary>
	public int Marks => _marks.Count;

	/// <summary>The texts of a class, such as <c>stm-xy-name</c>, each text's own lines joined with <c>|</c>.</summary>
	public List<string> Words(string type) => [.. Texts.Where(t => t.Name == type).Select(t => string.Join('|', t.Lines))];

	public Text Word(string words) => Texts.Single(t => string.Join(' ', t.Lines) == words);

	public Box Bar(string id) => Bars.Single(b => b.Id == id);

	/// <summary>The value at a place, by the labels of the value axis, or <c>null</c> when the axis has fewer than two.</summary>
	public double? ValueAt(double place, bool horizontal)
	{
		var steps = Words("stm-xy-value").Distinct().Select(w => double.Parse(w, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture)).ToList();
		if (steps.Count < 2)
		{
			return null;
		}

		var (first, last) = horizontal ? (Grid[0].Points[0].X, Grid[steps.Count - 1].Points[0].X) : (Grid[0].Points[0].Y, Grid[steps.Count - 1].Points[0].Y);
		return steps[0] + ((steps[^1] - steps[0]) * (place - first) / (last - first));
	}

	/// <summary>
	/// One line for each text over another text, a line, a mark or a bar it is not inside of, or over the grid with no plate
	/// under it, for each text and bar past the canvas, for two bars that touch, and for each series and text that has too
	/// little contrast.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		foreach (var text in Texts)
		{
			if (text.Corners.Any(c => c.X < -Slack || c.Y < -Slack || c.X > Width + Slack || c.Y > Height + Slack))
			{
				problems.Add($"{text} is cut at {Width} by {Height}");
			}
		}

		foreach (var bar in Bars.Where(b => b.Left < -Slack || b.Top < -Slack || b.Right > Width + Slack || b.Bottom > Height + Slack))
		{
			problems.Add($"{bar} is cut at {Width} by {Height}");
		}

		foreach (var line in Lines.Where(l => l.Points.Exists(p => p.X < 0 || p.Y < 0 || p.X > Width || p.Y > Height)))
		{
			problems.Add($"{line.Id} is cut at {Width} by {Height}");
		}

		var bars = Bars.OrderBy(b => b.Left).ToList();
		for (var i = 0; i < bars.Count; i++)
		{
			for (var k = i + 1; k < bars.Count && bars[k].Left < bars[i].Right - Slack; k++)
			{
				if (bars[i].Meets(bars[k]))
				{
					problems.Add($"{bars[i]} is over {bars[k]}");
				}
			}
		}

		for (var i = 0; i < Texts.Count; i++)
		{
			var text = Texts[i];
			var fill = _background;
			for (var k = i + 1; k < Texts.Count; k++)
			{
				if (text.Meets(Texts[k]))
				{
					problems.Add($"{text} is over {Texts[k]}");
				}
			}

			// A numbered mark has its own ground, so it may stand on a bar.
			var mark = _marks.Find(m => text.Meets(m));
			foreach (var bar in Bars.Where(b => mark is null && text.Meets(b)))
			{
				fill = SchemeColor.FromKhroma(bar.Fill);
				if (text.Left < bar.Left - 1 || text.Right > bar.Right + 1 || text.Top < bar.Top - 1 || text.Bottom > bar.Bottom + 1)
				{
					problems.Add($"{text} is over {bar}");
				}
			}

			if (mark is not null)
			{
				if (text.Name.Length > 0)
				{
					problems.Add($"{text} is over {mark}");
				}

				fill = SchemeColor.FromKhroma(mark.Fill);
			}

			foreach (var line in Lines.Concat(Leaders).Where(l => mark is null && text.Meets(l)))
			{
				problems.Add($"{text} is over {line.Id} {line.Stroke}");
			}

			if (mark is null && fill.Hex == _background.Hex && Grid.Concat(Ticks).Concat(Baselines).Any(l => text.Meets(l)) && !_plates.Exists(p => p.Left <= text.Left + Slack && p.Right >= text.Right - Slack && text.Meets(p)))
			{
				problems.Add($"{text} is crossed by the grid");
			}

			if (SchemeColor.Contrast(SchemeColor.FromKhroma(text.Color), fill) < 4.5)
			{
				problems.Add($"{text} in {text.Color} on {fill.Hex} has too little contrast");
			}
		}

		foreach (var (id, color) in Lines.Select(l => (l.Id, l.Stroke)).Concat(Bars.Select(b => (b.Id, b.Stroke ?? b.Fill))))
		{
			if (SchemeColor.Contrast(SchemeColor.FromKhroma(color), _background) < 3)
			{
				problems.Add($"{id} in {color} on {_background.Hex} has too little contrast");
			}
		}

		return problems;
	}

	/// <summary>One line for each bar and point that is not at the value its plot gives it, and for each that is missing.</summary>
	internal List<string> ValueProblems(XyChartDb db)
	{
		var problems = new List<string>();
		var (bars, lines) = (0, 0);
		foreach (var plot in db.Plots)
		{
			if (plot.Kind == XyChartPlotKind.Bar)
			{
				foreach (var (_, value) in plot.Data)
				{
					var id = XyChartAnimation.BarId(bars++);
					var bar = Bars.Find(b => b.Id == id);
					if (value is null != bar is null)
					{
						problems.Add($"{id} of {value} is {(bar is null ? "missing" : "drawn")}");
					}
					else if (bar is not null)
					{
						var ends = db.Horizontal ? (bar.Left, bar.Right) : (bar.Top, bar.Bottom);
						Check(id, value!.Value, ValueAt(ends.Item1, db.Horizontal), ValueAt(ends.Item2, db.Horizontal));
					}
				}

				continue;
			}

			var values = plot.Data.Where(d => d.Value is not null).Select(d => d.Value!.Value).ToList();
			var lineId = XyChartAnimation.LineId(lines++);
			var line = Lines.Find(l => l.Id == lineId);
			if (values.Count > 1 && line?.Points.Count != values.Count)
			{
				problems.Add($"{lineId} has {line?.Points.Count ?? 0} points for {values.Count} values");
				continue;
			}

			for (var i = 0; line is not null && i < values.Count; i++)
			{
				var at = ValueAt(db.Horizontal ? line.Points[i].X : line.Points[i].Y, db.Horizontal);
				Check($"{lineId}.{i}", values[i], at, at);
			}
		}

		return problems;

		void Check(string id, double value, double? first, double? second)
		{
			// A bar is 1.5 long at least.
			var unit = Math.Abs((ValueAt(1, db.Horizontal) ?? 0) - (ValueAt(0, db.Horizontal) ?? 0));
			if (first is { } a && second is { } b && Math.Min(Math.Abs(a - value), Math.Abs(b - value)) > unit * 1.6)
			{
				problems.Add($"{id} of {value} reaches from {a} to {b}");
			}
		}
	}

	private static (double X, double Y, string Shape) Marker(XElement element)
	{
		if (element.Name.LocalName == "circle")
		{
			return (Number(element, "cx"), Number(element, "cy"), $"circle {(string)element.Attribute("r")!}");
		}

		var place = ((string)element.Attribute("transform")!)["translate(".Length..^1].Split(',');
		return (Parse(place[0]), Parse(place[1]), (string)element.Attribute("d")!);
	}

	private static Box Rect(XElement element, string type, string id)
	{
		var half = element.Attribute("stroke-width") is null ? 0 : Number(element, "stroke-width") / 2;
		var (left, top) = (Number(element, "x") - half, Number(element, "y") - half);
		return new Box(type, id, left, top, left + Number(element, "width") + (2 * half), top + Number(element, "height") + (2 * half), (string)element.Attribute("fill")!, (string?)element.Attribute("stroke"));
	}

	private static Text ReadText(XElement element, string type)
	{
		var spans = element.Elements().Where(e => e.Name.LocalName == "tspan" && e.Attribute("y") is not null).ToList();
		var parts = spans.Count > 0 ? spans : [element];
		var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
		var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
		var (left, top, right, bottom) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
		foreach (var part in parts)
		{
			var metrics = TextMeasurer.Default.Measure(part.Value, font);
			var x = Number(part, "x") - ((string?)element.Attribute("text-anchor") switch { "middle" => metrics.Width / 2, "end" => metrics.Width, _ => 0 });
			var y = Number(part, "y");
			(left, top) = (Math.Min(left, x), Math.Min(top, y - metrics.Ascent));
			(right, bottom) = (Math.Max(right, x + metrics.Width), Math.Max(bottom, y + metrics.Descent));
		}

		List<(double X, double Y)> corners = [(left, top), (right, top), (right, bottom), (left, bottom)];
		var angle = 0.0;
		if (((string?)element.Attribute("transform"))?.Split([' ', ',', '(', ')'], StringSplitOptions.RemoveEmptyEntries) is ["translate", var dx, var dy, "rotate", var turn])
		{
			angle = Parse(turn);
			var (sin, cos) = Math.SinCos(angle * Math.PI / 180);
			corners = [.. corners.Select(c => (Parse(dx) + (c.X * cos) - (c.Y * sin), Parse(dy) + (c.X * sin) + (c.Y * cos)))];
		}

		return new Text(type, corners, angle, (string)element.Attribute("fill")!, [.. parts.Select(p => p.Value)]);
	}

	private static List<(double X, double Y)> Points(XElement path) =>
		[.. ((string)path.Attribute("d")!).Split(['M', 'L'], StringSplitOptions.RemoveEmptyEntries).Select(p => p.Split(',')).Select(p => (Parse(p[0]), Parse(p[1])))];

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	public sealed record Box(string Name, string Id, double Left, double Top, double Right, double Bottom, string Fill, string? Stroke)
	{
		public bool Meets(Box other) =>
			Left < other.Right - Slack && other.Left < Right - Slack && Top < other.Bottom - Slack && other.Top < Bottom - Slack;

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name} {Id} at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}

	public sealed record Line(string Id, List<(double X, double Y)> Points, string Stroke);

	/// <summary>A text with the corners of its box, which a turned text has turned.</summary>
	public sealed record Text(string Name, List<(double X, double Y)> Corners, double Angle, string Color, IReadOnlyList<string> Lines)
	{
		public double Left => Corners.Min(c => c.X);

		public double Right => Corners.Max(c => c.X);

		public double Top => Corners.Min(c => c.Y);

		public double Bottom => Corners.Max(c => c.Y);

		public bool Meets(Text other) => !Apart(Corners, other.Corners) && !Apart(other.Corners, Corners);

		public bool Meets(Box box)
		{
			List<(double X, double Y)> corners = [(box.Left, box.Top), (box.Right, box.Top), (box.Right, box.Bottom), (box.Left, box.Bottom)];
			return !Apart(Corners, corners) && !Apart(corners, Corners);
		}

		public bool Meets(Line line)
		{
			for (var i = 1; i < line.Points.Count; i++)
			{
				List<(double X, double Y)> part = [line.Points[i - 1], line.Points[i]];
				if (!Apart(Corners, part) && !Apart(part, Corners))
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>Whether a side of <paramref name="a"/> has all of <paramref name="b"/> on its other side.</summary>
		private static bool Apart(List<(double X, double Y)> a, List<(double X, double Y)> b)
		{
			for (var i = 0; i < a.Count; i++)
			{
				var (from, to) = (a[i], a[(i + 1) % a.Count]);
				var (x, y) = (to.Y - from.Y, from.X - to.X);
				var length = Math.Sqrt((x * x) + (y * y));
				if (length == 0)
				{
					continue;
				}

				double Along((double X, double Y) point) => ((point.X * x) + (point.Y * y)) / length;
				if (a.Max(Along) <= b.Min(Along) + Slack || b.Max(Along) <= a.Min(Along) + Slack)
				{
					return true;
				}
			}

			return false;
		}

		public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"\"{string.Join('|', Lines)}\" at {Left:0.#},{Top:0.#} to {Right:0.#},{Bottom:0.#}");
	}
}

/// <summary>A look that draws XY charts in the enhanced layout, in the colours of another look.</summary>
public sealed class EnhancedXyChartLook(string name = "enhanced-xychart", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedXyChartLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public Themes.IThemeProvider? Themes => colors?.Themes;

	public IReadOnlyList<LookClass> Classes => colors?.Classes ?? [];

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["xychart"] };
}
