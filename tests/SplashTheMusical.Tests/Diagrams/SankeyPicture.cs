using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A sankey in the enhanced layout as its SVG gives it: its flows, its bars, its names and the texts of its frame.</summary>
public sealed class SankeyPicture
{
	// Coordinates are written with two decimals.
	private const double Slack = 0.05;

	/// <summary>The least height of a bar and of a flow.</summary>
	private const double LeastBar = 2;
	private const double LeastFlow = 1;

	private readonly SchemeColor? _background;

	/// <param name="background">The page under the sankey, or <c>null</c> when it is not known and no contrast is checked.</param>
	public SankeyPicture(string svg, string? background = "#ffffff")
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the sankey: {string.Join(", ", result.Violations)}");
		}

		var root = XDocument.Parse(svg).Root!;
		_background = background is null ? null : SchemeColor.FromKhroma(background);
		var view = ((string)root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		foreach (var element in root.Descendants())
		{
			switch ((string?)element.Attribute("class"))
			{
				case "stm-sankey-flow":
					Flows.Add(new Flow(element));
					break;
				case "stm-sankey-bar":
					Bars.Add(new Bar(element));
					break;
				case "stm-sankey-name":
					Names.Add(new Name(element));
					break;
				default:
					if (element.Name.LocalName == "text" && element.Value.Length > 0)
					{
						FrameTexts.Add(new Name(element));
					}

					break;
			}
		}
	}

	public double Width { get; }

	public double Height { get; }

	/// <summary>The flows in the order of the source.</summary>
	public List<Flow> Flows
	{
		get
		{
			field.Sort((a, b) => a.Index.CompareTo(b.Index));
			return field;
		}
	} = [];

	/// <summary>The bars in the order of the nodes.</summary>
	public List<Bar> Bars { get; } = [];

	/// <summary>The names in the order of the nodes.</summary>
	public List<Name> Names { get; } = [];

	public List<Name> FrameTexts { get; } = [];

	/// <summary>The left sides of the columns.</summary>
	public List<double> Columns => [.. Bars.Select(b => b.Box.Left).Distinct().Order()];

	/// <summary>The number of the column of a node, from 0.</summary>
	public int ColumnOf(string id) => Columns.IndexOf(BarOf(id).Box.Left);

	public Bar BarOf(string id) => Bars.Single(b => b.Id == id);

	public Name NameOf(string id) => Names.Single(n => BarAt(n)?.Id == id);

	/// <summary>
	/// One line for each text that is cut, has too little contrast or stands over another text or a bar, for each bar that is cut
	/// or over another, and for each flow that leaves the canvas or goes behind the bar of a node it does not end at.
	/// </summary>
	public List<string> Problems()
	{
		var problems = new List<string>();
		var texts = Names.Concat(FrameTexts).ToList();
		var boxes = Bars.Select(b => b.Box).Concat(texts.Select(t => t.Box)).ToList();
		for (var i = 0; i < boxes.Count; i++)
		{
			if (boxes[i].Left < 0 || boxes[i].Top < 0 || boxes[i].Right > Width || boxes[i].Bottom > Height)
			{
				problems.Add($"{boxes[i]} is cut");
			}

			for (var k = i + 1; k < boxes.Count; k++)
			{
				if (boxes[i].Meets(boxes[k]))
				{
					problems.Add($"{boxes[i]} is over {boxes[k]}");
				}
			}
		}

		foreach (var flow in Flows)
		{
			if (flow.Points.Exists(p => p.Y < 0 || p.Y + flow.Width > Height))
			{
				problems.Add($"{flow} leaves the canvas");
			}

			foreach (var bar in Bars.Where(b => b.Box.Left >= flow.Points[0].X && b.Box.Right <= flow.Points[^1].X))
			{
				// The flow is level where it goes through a column.
				var level = flow.Points.Where(p => Math.Abs(p.X - bar.Box.Left) < Slack || Math.Abs(p.X - bar.Box.Right) < Slack).ToList();
				if (level.Count != 2 || Math.Abs(level[0].Y - level[1].Y) > Slack)
				{
					problems.Add($"{flow} is not level at the column of {bar.Box}");
				}
				else if (level[0].Y < bar.Box.Bottom - Slack && level[0].Y + flow.Width > bar.Box.Top + Slack)
				{
					problems.Add($"{flow} goes behind {bar.Box}");
				}
			}
		}

		if (_background is { } page)
		{
			var behind = new List<SchemeColor> { page };
			behind.AddRange(Flows.Select(f => f.Color).Distinct().Select(c => SchemeColor.Mix(SchemeColor.FromKhroma(c.Fill), page, c.Opacity)));
			foreach (var text in texts)
			{
				foreach (var color in text.Colors)
				{
					var least = behind.Min(b => SchemeColor.Contrast(SchemeColor.FromKhroma(color), b));
					if (least < 4.45)
					{
						problems.Add($"{text.Box} has a contrast of {least}");
					}
				}
			}
		}

		return problems;
	}

	/// <summary>
	/// One line for each node of the source whose bar, name or value is missing, for each bar that is not as high as the larger
	/// sum of its flows, and for each flow that is missing, has the wrong height or does not fill its own part of its two bars.
	/// </summary>
	public List<string> SourceProblems(SankeyDocument document, bool showValues = true)
	{
		var problems = new List<string>();
		var db = SankeyDb.From(document);
		if (!Bars.Select(b => b.Id).SequenceEqual(db.Nodes) || !Flows.Select(f => f.Index).SequenceEqual(Enumerable.Range(1, db.Links.Count)))
		{
			problems.Add($"{Bars.Count} bars and {Flows.Count} flows for {db.Nodes.Count} nodes and {db.Links.Count} links");
			return problems;
		}

		var weights = db.Links.Select(l => double.IsFinite(l.Value) ? Math.Max(0, l.Value) : 0).ToList();
		double Larger(int node, Func<int, double> of) => Math.Max(
			Enumerable.Range(0, weights.Count).Where(i => db.Links[i].Source == node).Sum(of),
			Enumerable.Range(0, weights.Count).Where(i => db.Links[i].Target == node).Sum(of));
		var sums = Enumerable.Range(0, db.Nodes.Count).Select(i => Larger(i, l => weights[l])).ToList();
		var largest = sums.IndexOf(sums.Max());
		var scale = sums[largest] > 0 ? Bars[largest].Box.Height / sums[largest] : 0;
		for (var i = 0; i < Bars.Count; i++)
		{
			if (Math.Abs(Bars[i].Box.Height - Math.Max(LeastBar, sums[i] * scale)) > Slack)
			{
				problems.Add($"{Bars[i].Box} is {Bars[i].Box.Height} high for {sums[i]} at the scale {scale}");
			}

			var words = EntityCodes.Decode(db.Nodes[i]);
			var value = showValues ? SankeyEnhancedLayoutStep.ValueText(Larger(i, l => double.IsNaN(db.Links[l].Value) ? 0 : db.Links[l].Value)) : "";
			var names = Names.Where(n => BarAt(n) == Bars[i]).ToList();
			var expected = Solid(words + value);
			if (expected.Length == 0 ? names.Count > 0 : names.Count != 1 || !IsNameOf(names[0], Solid(words), Solid(value)))
			{
				problems.Add($"{Bars[i].Box} has the names {string.Join(", ", names.Select(n => n.Words))} and not {words} {value}");
			}
		}

		for (var i = 0; i < Flows.Count; i++)
		{
			var flow = Flows[i];
			var (from, to) = (Bars[db.Links[i].Source].Box, Bars[db.Links[i].Target].Box);
			var (start, end) = (flow.Points[0], flow.Points[^1]);
			if (Math.Abs(flow.Width - Math.Max(LeastFlow, weights[i] * scale)) > Slack)
			{
				problems.Add($"{flow} is {flow.Width} high for {weights[i]} at the scale {scale}");
			}

			if (Math.Abs(start.X - from.Right) > Slack || Math.Abs(end.X - to.Left) > Slack || !Holds(from, start.Y, flow.Width) || !Holds(to, end.Y, flow.Width))
			{
				problems.Add($"{flow} does not join {from} and {to}");
			}
		}

		for (var node = 0; node < db.Nodes.Count; node++)
		{
			CheckStack(Enumerable.Range(0, Flows.Count).Where(i => db.Links[i].Source == node).Select(i => (Flows[i], Flows[i].Points[0].Y)), problems);
			CheckStack(Enumerable.Range(0, Flows.Count).Where(i => db.Links[i].Target == node).Select(i => (Flows[i], Flows[i].Points[^1].Y)), problems);
		}

		return problems;
	}

	/// <summary>The name holds the words first and the value last, with a prefix or a suffix of the config around it.</summary>
	private static bool IsNameOf(Name name, string words, string value)
	{
		var text = Solid(name.Words);
		return text.StartsWith(words, StringComparison.Ordinal) && text[words.Length..].Contains(value, StringComparison.Ordinal) && (value.Length > 0 || text.Length == words.Length);
	}

	/// <summary>Two flows of one side of a bar stand under each other. One of the least height may be over its neighbour's edge.</summary>
	private static void CheckStack(IEnumerable<(Flow Flow, double Top)> flows, List<string> problems)
	{
		var stack = flows.OrderBy(f => f.Top + (f.Flow.Width / 2)).ToList();
		for (var i = 1; i < stack.Count; i++)
		{
			var (upper, lower) = (stack[i - 1], stack[i]);
			if (upper.Flow.Width > LeastFlow + Slack && lower.Flow.Width > LeastFlow + Slack && upper.Top + upper.Flow.Width > lower.Top + Slack)
			{
				problems.Add($"{upper.Flow} and {lower.Flow} stand over each other at a bar");
			}
		}
	}

	private static bool Holds(Box bar, double top, double width) => top >= bar.Top - (LeastFlow / 2) - Slack && top + width <= bar.Bottom + (LeastFlow / 2) + Slack;

	/// <summary>The bar whose left, right or top a name stands at.</summary>
	private Bar? BarAt(Name name)
	{
		var middle = (name.Box.Top + name.Box.Bottom) / 2;
		return Bars.Find(b => Math.Abs(((b.Box.Top + b.Box.Bottom) / 2) - middle) < 2 && (Math.Abs(name.X + 7 - b.Box.Left) < Slack || Math.Abs(name.X - 7 - b.Box.Right) < Slack))
			?? Bars.Find(b => b.Box.Top - name.Box.Bottom is > 0 and < 8 && name.X >= b.Box.Left - Slack && name.X <= b.Box.Right + Slack);
	}

	/// <summary>The text without its spaces, because a line may end in a long word.</summary>
	private static string Solid(string text) => string.Concat(text.Replace("<br/>", "", StringComparison.Ordinal).Replace("<br>", "", StringComparison.Ordinal).Where(c => !char.IsWhiteSpace(c)));

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	/// <summary>A box with the words that name it in a problem.</summary>
	public sealed class Box(string name, double left, double top, double right, double bottom)
	{
		public double Left => left;

		public double Top => top;

		public double Right => right;

		public double Bottom => bottom;

		public double Height => bottom - top;

		public bool Meets(Box other) => left < other.Right - Slack && other.Left < right - Slack && top < other.Bottom - Slack && other.Top < bottom - Slack;

		public override string ToString() => FormattableString.Invariant($"{name} at {left:0.##},{top:0.##} to {right:0.##},{bottom:0.##}");
	}

	public sealed class Bar
	{
		internal Bar(XElement element)
		{
			Id = (string)element.Attribute("data-id")!;
			Fill = (string)element.Attribute("fill")!;
			var (x, y) = (Number(element, "x"), Number(element, "y"));
			Box = new Box($"the bar {Id}", x, y, x + Number(element, "width"), y + Number(element, "height"));
		}

		public string Id { get; }

		public string Fill { get; }

		public Box Box { get; }
	}

	/// <summary>A flow by the points of its upper edge, where it leaves and comes to each column, and its height.</summary>
	public sealed class Flow
	{
		internal Flow(XElement element)
		{
			Index = int.Parse(((string)element.Attribute("data-id")!)[SankeyAnimation.LinkPrefix.Length..], CultureInfo.InvariantCulture);
			Color = ((string)element.Attribute("fill")!, Number(element, "fill-opacity"));

			// The upper edge to the right and the lower one back, each as an M or an L and a C for each part.
			var points = new List<(double X, double Y)>();
			foreach (var part in ((string)element.Attribute("d")!).TrimEnd('Z').Split(['M', 'L', 'C'], StringSplitOptions.RemoveEmptyEntries))
			{
				var numbers = part.Split([',', ' ']).Select(Parse).ToList();
				points.Add((numbers[^2], numbers[^1]));
			}

			Points = points[..(points.Count / 2)];
			Width = points[points.Count / 2].Y - Points[^1].Y;
		}

		/// <summary>The number of the flow in the source, from 1.</summary>
		public int Index { get; }

		public (string Fill, double Opacity) Color { get; }

		public List<(double X, double Y)> Points { get; }

		public double Width { get; }

		public override string ToString() => $"the flow {Index}";
	}

	/// <summary>A name with its value, or a text of the frame.</summary>
	public sealed class Name
	{
		internal Name(XElement element)
		{
			var fill = (string)element.Attribute("fill")!;
			var family = (string)element.Attribute("font-family")!;
			var size = Number(element, "font-size");
			var spans = element.Elements().ToList();
			var (left, top, right, bottom) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
			var lines = new List<List<XElement>>();
			foreach (var span in spans.Count > 0 ? spans : [element])
			{
				if (span.Attribute("y") is not null)
				{
					lines.Add([]);
				}

				lines[^1].Add(span);
				Colors.Add((string?)span.Attribute("fill") ?? fill);
			}

			foreach (var line in lines)
			{
				var width = 0.0;
				var tall = TextMeasurer.Default.Measure("x", new FontSpec(family, size));
				foreach (var span in line)
				{
					var weight = (span.Attribute("font-weight") ?? element.Attribute("font-weight")) is { } given ? int.Parse(given.Value, CultureInfo.InvariantCulture) : 400;
					width += TextMeasurer.Default.Measure(span.Value, new FontSpec(family, size, weight)).Width;
				}

				X = Number(line[0], "x");
				var y = Number(line[0], "y");
				var start = X - ((string?)element.Attribute("text-anchor") switch { "middle" => width / 2, "end" => width, _ => 0 });
				(left, top) = (Math.Min(left, start), Math.Min(top, y - tall.Ascent));
				(right, bottom) = (Math.Max(right, start + width), Math.Max(bottom, y + tall.Descent));
				Lines.Add(string.Concat(line.Select(s => s.Value)));
			}

			Words = string.Join(' ', Lines);
			Box = new Box($"\"{string.Join('|', Lines)}\"", left, top, right, bottom);
		}

		public List<string> Lines { get; } = [];

		public string Words { get; }

		public List<string> Colors { get; } = [];

		/// <summary>The start, the middle or the end of the lines.</summary>
		public double X { get; }

		public Box Box { get; }
	}
}

/// <summary>A look that draws sankeys in the enhanced layout, in the colours of another look.</summary>
public sealed class EnhancedSankeyLook(string name = "enhanced-sankey", IDiagramLook? colors = null) : IDiagramLook
{
	public static EnhancedSankeyLook Instance { get; } = new();

	public string Name => name;

	public MermaidValue? ConfigDefaults => colors?.ConfigDefaults;

	public Themes.IThemeProvider? Themes => colors?.Themes;

	public IReadOnlyList<LookClass> Classes => colors?.Classes ?? [];

	public LookOptions Options { get; } = (colors?.Options ?? LookOptions.Default) with { EnhancedTypes = ["sankey"] };
}
