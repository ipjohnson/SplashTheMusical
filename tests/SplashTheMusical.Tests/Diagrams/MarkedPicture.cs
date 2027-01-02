using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Text;
using Box = SplashTheMusical.Tests.Diagrams.SequencePicture.Box;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The numbered marks on the parts of a picture and the texts under it, as an SVG of the attribute output gives them, in
/// the coordinates of its root.
/// </summary>
public sealed class MarkedPicture
{
	// Half of a mark and half a line around an edge.
	private const double Near = 1.5;

	public static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private readonly Dictionary<string, XElement> _parts = [];

	public MarkedPicture(string svg)
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the diagram: {string.Join(", ", result.Violations)}");
		}

		Root = XDocument.Parse(svg).Root!;
		var picture = Root.Elements().SingleOrDefault(e => Class(e) == "stm-framed-picture");
		if (picture is not null)
		{
			var clip = Root.Descendants().Single(e => e.Name.LocalName == "clipPath" && $"url(#{(string?)e.Attribute("id")})" == (string?)picture.Attribute("clip-path"));
			Canvas = At(clip.Elements().Single(), picture);
		}

		var under = new List<(int Number, Box Box)>();
		foreach (var element in Root.Descendants().Where(e => e.Name.LocalName is "g" or "text" && !e.Ancestors().Any(a => a.Name.LocalName is "defs" or "clipPath")))
		{
			var inPicture = picture is not null && element.Ancestors().Contains(picture);
			if (Class(element) == "stm-mark")
			{
				var mark = (int.Parse(element.Value, CultureInfo.InvariantCulture), At(element.Elements().First(e => e.Name.LocalName == "rect"), element));
				(inPicture ? Marks : under).Add(mark);
			}
			else if (element.Name.LocalName == "text" && inPicture && element.Value.Trim().Length > 0 && Class(element.Parent!) != "stm-mark")
			{
				Texts.Add(Text(element));
			}
			else if ((string?)element.Attribute("data-id") is { } id && Class(element).Split(' ', '-').Contains("node"))
			{
				_parts[id] = element;
			}
			else if ((string?)element.Attribute("data-id") is { } group && Class(element).Contains("cluster", StringComparison.Ordinal))
			{
				_parts[group] = element;
			}
		}

		var words = Root.Descendants().Where(e => Class(e) is "stm-frame-note" or "stm-frame-note-heading").ToList();
		foreach (var (number, box) in under)
		{
			// The words of a mark start in its first line and end at the next mark of its column.
			var next = under.Where(u => u.Box.Top > box.Top && Math.Abs(u.Box.Left - box.Left) < 20).Select(u => u.Box.Top).DefaultIfEmpty(double.PositiveInfinity).Min();
			var right = under.Where(u => u.Box.Left > box.Left + 20).Select(u => u.Box.Left).DefaultIfEmpty(double.PositiveInfinity).Min();
			var own = words.Where(w => Number(w, "x") > box.Left && Number(w, "x") < right && Number(w, "y") > box.Top && Number(w, "y") < next).ToList();
			Notes.Add((number, string.Join(' ', own.Where(w => Class(w) == "stm-frame-note-heading").Select(w => w.Value)), string.Join(' ', own.Where(w => Class(w) == "stm-frame-note").Select(w => w.Value))));
		}
	}

	/// <summary>Draws the diagram in both outputs, and fails when <see cref="Problems"/> finds one or the outputs have other marks.</summary>
	/// <param name="count">How many notes have a number.</param>
	public static MarkedPicture Draw(string source, int count, RenderOptions? options = null)
	{
		var picture = new MarkedPicture(Mermaid.Default.RenderSvg(source, (options ?? Attributes) with { Output = SvgOutput.Attributes }));
		var problems = picture.Problems(count);
		problems.Should().BeEmpty($"{source}\n{string.Join('\n', problems)}");
		var styled = Mermaid.Default.RenderSvg(source, (options ?? Attributes) with { Output = SvgOutput.Stylesheet });
		styled.Split("class=\"stm-mark\"").Should().HaveCount((2 * count) + 1, "a number in the picture and one under it");
		return picture;
	}

	public static (double X, double Y) Middle(Box box) => ((box.Left + box.Right) / 2, (box.Top + box.Bottom) / 2);

	public static void ShouldBeAt(Box mark, double x, double y)
	{
		Middle(mark).X.Should().BeInRange(x - Near, x + Near);
		Middle(mark).Y.Should().BeInRange(y - Near, y + Near);
	}

	public XElement Root { get; }

	/// <summary>What the picture can draw on, or <c>null</c> without a frame.</summary>
	public Box? Canvas { get; }

	/// <summary>The marks in the picture, in the order they are drawn.</summary>
	public List<(int Number, Box Box)> Marks { get; } = [];

	/// <summary>The numbers under the picture, each with the heading and the text beside it.</summary>
	public List<(int Number, string Heading, string Text)> Notes { get; } = [];

	/// <summary>The texts of the picture without the numbers of its marks. <see cref="Box.Id"/> is the text.</summary>
	public List<Box> Texts { get; } = [];

	/// <summary>The box of the node or the group with the id.</summary>
	public Box Part(string id) => Shape(_parts[id]);

	/// <summary>The box of the mark with the number.</summary>
	public Box this[int number] => Marks.Single(m => m.Number == number).Box;

	/// <summary>The numbers whose text under the picture is <paramref name="text"/>.</summary>
	public int NumberOf(string text) => Notes.Single(n => n.Text == text).Number;

	/// <summary>
	/// One line for each number that is not both in the picture and under it once, and for each mark that is cut, over a text
	/// or over another mark.
	/// </summary>
	public List<string> Problems(int count)
	{
		var problems = new List<string>();
		var numbers = Enumerable.Range(1, count).ToList();
		if (!Marks.Select(m => m.Number).Order().SequenceEqual(numbers))
		{
			problems.Add($"the picture has the marks {string.Join(',', Marks.Select(m => m.Number))}, not 1 to {count}");
		}

		if (!Notes.Select(n => n.Number).Order().SequenceEqual(numbers))
		{
			problems.Add($"the texts have the marks {string.Join(',', Notes.Select(n => n.Number))}, not 1 to {count}");
		}

		problems.AddRange(Notes.Where(n => n.Text.Length == 0).Select(n => $"mark {n.Number} has no text"));
		for (var i = 0; i < Marks.Count; i++)
		{
			var (number, box) = Marks[i];
			if (Canvas is not { } canvas || !canvas.Holds(box))
			{
				problems.Add($"mark {number} is cut");
			}

			problems.AddRange(Texts.Where(t => t.Meets(box)).Select(t => $"mark {number} is over '{t.Id}'"));
			problems.AddRange(Marks.Take(i).Where(m => m.Box.Meets(box)).Select(m => $"mark {number} is over mark {m.Number}"));
		}

		return problems;
	}

	/// <summary>
	/// The boxes of the discs, the pills and the slots that an animation's states draw at the parts. The copies behind a
	/// scaled part are shapes that a mark may lie on.
	/// </summary>
	public List<Box> Signs()
	{
		var signs = new List<Box>();
		foreach (var state in Root.Descendants().Where(e => Class(e).StartsWith("stm-state stm-state-", StringComparison.Ordinal)))
		{
			foreach (var circle in state.Descendants().Where(e => e.Name.LocalName == "circle"))
			{
				var radius = Number(circle, "r");
				signs.Add(ToRoot(new Box("", "", -radius, -radius, radius, radius), circle));
			}

			if (Class(state) is not ("stm-state stm-state-mark" or "stm-state stm-state-replica"))
			{
				signs.AddRange(state.Descendants().Where(e => e.Name.LocalName == "rect").Select(rect => At(rect, rect)));
			}
		}

		return signs;
	}

	private static string Class(XElement element) => (string?)element.Attribute("class") ?? "";

	/// <summary>The box of a <c>rect</c>, moved by the transforms of <paramref name="from"/> and what it is in.</summary>
	private static Box At(XElement rect, XElement from)
	{
		return ToRoot(new Box("", "", Number(rect, "x"), Number(rect, "y"), Number(rect, "x") + Number(rect, "width"), Number(rect, "y") + Number(rect, "height")), from);
	}

	private static Box Shape(XElement node)
	{
		// A lane has a rect for its title and one for the rest.
		if (Class(node).Contains("swimlane", StringComparison.Ordinal) && node.Elements().Where(e => e.Name.LocalName == "rect").Select(e => At(e, node)).ToList() is { Count: > 1 } rects)
		{
			return Around(rects);
		}

		if (node.Descendants().FirstOrDefault(e => e.Name.LocalName == "rect") is { } rect)
		{
			return At(rect, node);
		}

		var path = node.Descendants().First(e => e.Name.LocalName == "path");
		var box = NotNull(PathSampler.Read((string)path.Attribute("d")!)).Bounds()!.Value;
		return ToRoot(new Box("", "", box.MinX, box.MinY, box.MaxX, box.MaxY), node);
	}

	private static Box Text(XElement text)
	{
		var spans = text.Elements().Where(e => e.Name.LocalName == "tspan" && e.Value.Length > 0).ToList();
		var boxes = new List<Box>();

		// A part with no place of its own follows the one before it on the same line. SVG draws no space at the start of a line.
		foreach (var line in Lines(spans.Count > 0 ? spans : [text]))
		{
			var (width, ascent, descent) = (0.0, 0.0, 0.0);
			foreach (var part in line)
			{
				var weight = Inherited(part, "font-weight") switch { null or "normal" => 400, "bold" => 700, var value => (int)Parse(value) };
				var metrics = TextMeasurer.Default.Measure(ReferenceEquals(part, line[0]) ? part.Value.TrimStart() : part.Value, new FontSpec(Inherited(part, "font-family") ?? "sans-serif", Parse((Inherited(part, "font-size") ?? "16").Replace("px", "", StringComparison.Ordinal)), weight));
				(width, ascent, descent) = (width + metrics.Width, Math.Max(ascent, metrics.Ascent), Math.Max(descent, metrics.Descent));
			}

			var (x, y) = (Parse(Inherited(line[0], "x") ?? "0"), Parse(Inherited(line[0], "y") ?? "0"));
			var left = Inherited(line[0], "text-anchor") switch { "middle" => x - (width / 2), "end" => x - width, _ => x };
			boxes.Add(new Box("", "", left, y - ascent, left + width, y + descent));
		}

		return ToRoot(Around(boxes) with { Id = text.Value }, text);
	}

	private static List<List<XElement>> Lines(List<XElement> parts)
	{
		var lines = new List<List<XElement>>();
		foreach (var part in parts)
		{
			if (lines.Count == 0 || part.Attribute("x") is not null || part.Attribute("y") is not null)
			{
				lines.Add([]);
			}

			lines[^1].Add(part);
		}

		return lines;
	}

	private static Box Around(List<Box> boxes) => new("", "", boxes.Min(b => b.Left), boxes.Min(b => b.Top), boxes.Max(b => b.Right), boxes.Max(b => b.Bottom));

	/// <summary>The box, moved, scaled and turned by the transforms of <paramref name="from"/> and what it is in.</summary>
	private static Box ToRoot(Box box, XElement from)
	{
		foreach (var transform in from.AncestorsAndSelf().Select(e => (string?)e.Attribute("transform")).OfType<string>())
		{
			foreach (var step in transform.Split(')', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Reverse())
			{
				var name = step[..step.IndexOf('(', StringComparison.Ordinal)];
				var numbers = step[(name.Length + 1)..].Split([',', ' '], StringSplitOptions.RemoveEmptyEntries).Select(Parse).ToList();
				box = (name, numbers) switch
				{
					("translate", [var x, var y]) => box with { Left = box.Left + x, Top = box.Top + y, Right = box.Right + x, Bottom = box.Bottom + y },
					("rotate", [-90]) => box with { Left = box.Top, Top = -box.Right, Right = box.Bottom, Bottom = -box.Left },
					("rotate", [90]) => box with { Left = -box.Bottom, Top = box.Left, Right = -box.Top, Bottom = box.Right },
					("scale", [> 0 and var x, .. var rest]) when rest is [] or [> 0] => box with { Left = box.Left * x, Top = box.Top * rest.DefaultIfEmpty(x).First(), Right = box.Right * x, Bottom = box.Bottom * rest.DefaultIfEmpty(x).First() },
					_ => throw new InvalidOperationException($"{transform} is not a move, a scale or a quarter turn."),
				};
			}
		}

		return box;
	}

	private static string? Inherited(XElement element, string name) => (string?)element.AncestorsAndSelf().Select(e => e.Attribute(name)).FirstOrDefault(a => a is not null);

	private static double Number(XElement element, string name) => Parse((string?)element.Attribute(name) ?? "0");

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
