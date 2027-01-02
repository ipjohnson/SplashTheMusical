using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>A treemap with <c>%% @view bars</c> as its SVG gives it: its bars with their texts from top to bottom, and the texts of the frame.</summary>
public sealed class TreemapBarsPicture
{
	/// <summary>The most a bar's rect may differ from its length, for an outline that stands inside it and a least length.</summary>
	private const double Slack = 2;

	private readonly SchemeColor _background;

	public TreemapBarsPicture(string svg, string background = "#ffffff")
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			throw new InvalidOperationException($"The sanitizer changed the bars: {string.Join(", ", result.Violations)}");
		}

		var root = XDocument.Parse(svg, LoadOptions.PreserveWhitespace).Root!;
		_background = SchemeColor.FromKhroma(background);
		var view = ((string)root.Attribute("viewBox")!).Split(' ');
		(Width, Height) = (Parse(view[2]), Parse(view[3]));
		Rows = [.. root.Descendants().Where(e => Class(e) == "stm-treemap-row").Select(e => new Row(e))];
		FrameTexts = [.. root.Descendants().Where(e => IsText(e) && e.Ancestors().All(a => Class(a) != "stm-treemap-row")).Select(e => new Text(e))];
	}

	public double Width { get; }

	public double Height { get; }

	public List<Row> Rows { get; }

	public List<Text> FrameTexts { get; }

	public Row this[string name] => Rows.Single(r => r.Name == name);

	/// <summary>
	/// One line for each text that is cut, covers another text or a bar, or has too little contrast, and for each bar that is
	/// missing, out of order, or not at its value.
	/// </summary>
	public List<string> Problems(TreemapDocument document)
	{
		var problems = new List<string>();
		var texts = Rows.SelectMany(r => r.Texts).Concat(FrameTexts).ToList();
		for (var i = 0; i < texts.Count; i++)
		{
			var text = texts[i];
			if (text.Left < 0 || text.Top < 0 || text.Right > Width + 0.1 || text.Bottom > Height + 0.1)
			{
				problems.Add($"{text} is cut");
			}

			if (SchemeColor.Contrast(SchemeColor.FromKhroma(text.Color), _background) < 4.5)
			{
				problems.Add($"{text} in {text.Color} has too little contrast");
			}

			problems.AddRange(texts.Skip(i + 1).Where(text.Meets).Select(other => $"{text} is over {other}"));
			problems.AddRange(Rows.Where(r => text.Meets(r.Bar)).Select(r => $"{text} is over the bar of {r.Name}"));
		}

		problems.AddRange(Rows.Zip(Rows.Skip(1)).Where(p => p.First.Bar.Bottom >= p.Second.Bar.Top).Select(p => $"The bars of {p.First.Name} and {p.Second.Name} touch"));
		CheckBars(document, problems);
		return problems;
	}

	private void CheckBars(TreemapDocument document, List<string> problems)
	{
		var expected = new List<(string Name, double Value, int Depth, bool IsGroup)>();
		Expect(document.Nodes, 0, document.Animation is null, expected);
		if (!Rows.Select(r => Solid(r.Name)).SequenceEqual(expected.Select(e => Solid(e.Name))))
		{
			problems.Add($"The bars are {string.Join(" | ", Rows.Select(r => r.Name))} and not {string.Join(" | ", expected.Select(e => e.Name))}");
			return;
		}

		var whole = document.Nodes.Sum(Sum);
		var largest = expected.Count == 0 ? 0 : expected.Max(e => e.Value);
		var scale = largest == 0 ? 0 : Rows[expected.FindIndex(e => e.Value == largest)].Bar.Width / largest;
		for (var i = 0; i < Rows.Count; i++)
		{
			var (row, (name, value, depth, isGroup)) = (Rows[i], expected[i]);
			if (Math.Abs(row.Bar.Width - (value * scale)) > Slack)
			{
				problems.Add($"The bar of {name} is {row.Bar.Width} long and not {value * scale}");
			}

			if (Math.Abs(row.Bar.Left - Rows[0].Bar.Left) > 1)
			{
				problems.Add($"The bar of {name} starts at {row.Bar.Left}");
			}

			if (row.IsGroup != isGroup && row.Name.Length > 0)
			{
				problems.Add($"{name} is drawn as {(row.IsGroup ? "a group" : "a value")}");
			}

			if (row.Share is null != (whole == 0) || (row.Share is { } share && Math.Abs(share - (value / whole * 100)) > 0.51))
			{
				problems.Add($"{name} has the share {row.ShareText} of {value} in {whole}");
			}

			// The bars of a group, its joined values among them, add up to the group's own.
			var held = Rows.Skip(i + 1).Zip(expected.Skip(i + 1)).TakeWhile(p => p.Second.Depth > depth).Where(p => p.Second.Depth == depth + 1).Select(p => p.First.Bar.Width).ToList();
			if (isGroup && Math.Abs(held.Sum() - row.Bar.Width) > Slack * (held.Count + 1))
			{
				problems.Add($"The bars of {name} are {held.Sum()} together and its own is {row.Bar.Width}");
			}
		}
	}

	/// <summary>The bars of a list of nodes: the largest first, and the values past the eighth in one bar when there are two of them or more.</summary>
	private static void Expect(List<TreemapNode> nodes, int depth, bool joins, List<(string Name, double Value, int Depth, bool IsGroup)> expected)
	{
		var values = nodes.Where(n => n.Children.Count == 0).OrderByDescending(Sum).ToList();
		var joined = joins && values.Count > 9 ? values.Skip(8).ToHashSet() : [];
		foreach (var node in nodes.OrderByDescending(Sum).Where(n => !joined.Contains(n)))
		{
			expected.Add((node.Name, Sum(node), depth, node.Children.Count > 0));
			Expect(node.Children, depth + 1, joins, expected);
		}

		if (joined.Count > 0)
		{
			expected.Add(($"{joined.Count} more", joined.Sum(Sum), depth, false));
		}
	}

	internal static double Sum(TreemapNode node) => node.Children.Count > 0 ? node.Children.Sum(Sum) : node.Value is { } value && !double.IsNaN(value) ? value : 0;

	private static string Solid(string text) => string.Concat(text.Where(c => !char.IsWhiteSpace(c)));

	/// <summary>Whether an element is a text that shows. The attribute output writes an empty one before a shape for flutter_svg.</summary>
	internal static bool IsText(XElement element) => element.Name.LocalName == "text" && element.Value.Length > 0;

	private static string Class(XElement element) => ((string?)element.Attribute("class"))?.Split(' ')[0] ?? "";

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	/// <summary>A bar with its texts.</summary>
	public sealed class Row
	{
		internal Row(XElement row)
		{
			Bar = new Box(row.Descendants().First(e => Class(e) == "stm-series-bar"));
			Texts = [.. row.Descendants().Where(IsText).Select(e => new Text(e))];
			IsStriped = row.Descendants().Any(e => Class(e) == "stm-series-stripes");
		}

		public Box Bar { get; }

		public List<Text> Texts { get; }

		public bool IsStriped { get; }

		public bool IsGroup => Texts.Exists(t => t.Name == "stm-treemap-group");

		public string Name => TextOf("stm-treemap-group") ?? TextOf("stm-treemap-name") ?? "";

		public string? ValueText => TextOf("stm-treemap-sum") ?? TextOf("stm-treemap-value");

		public string? ShareText => TextOf("stm-treemap-share");

		public double? Share => ShareText is { } share ? share[0] == '<' ? 0 : Parse(share[..^1]) : null;

		private string? TextOf(string name) => Texts.Find(t => t.Name == name) is { } text ? string.Join(' ', text.Lines) : null;
	}

	public class Box
	{
		internal Box(XElement rect)
		{
			(Left, Top) = (Number(rect, "x"), Number(rect, "y"));
			(Right, Bottom) = (Left + Number(rect, "width"), Top + Number(rect, "height"));
			Fill = (string?)rect.Attribute("fill") ?? "";
			Id = (string?)rect.Attribute("data-id");
		}

		private protected Box()
		{
		}

		public double Left { get; private protected init; }

		public double Top { get; private protected init; }

		public double Right { get; private protected init; }

		public double Bottom { get; private protected init; }

		public double Width => Right - Left;

		public string Fill { get; } = "";

		public string? Id { get; }

		public bool Meets(Box other) => Left < other.Right && other.Left < Right && Top < other.Bottom && other.Top < Bottom;

		public bool Holds(Box other) => Left <= other.Left && Top <= other.Top && Right >= other.Right && Bottom >= other.Bottom;
	}

	public sealed class Text : Box
	{
		internal Text(XElement element)
		{
			Name = Class(element);
			Color = (string)element.Attribute("fill")!;
			var spans = element.Elements().Where(e => e.Name.LocalName == "tspan" && e.Attribute("y") is not null).ToList();
			var parts = spans.Count > 0 ? spans : [element];
			var weight = element.Attribute("font-weight") is null ? 400 : (int)Number(element, "font-weight");
			var font = new FontSpec((string)element.Attribute("font-family")!, Number(element, "font-size"), weight);
			Left = parts.Min(p => Number(p, "x"));
			Right = parts.Max(p => Number(p, "x") + TextMeasurer.Default.Measure(p.Value, font).Width);
			Top = parts.Min(p => Number(p, "y") - TextMeasurer.Default.Measure("x", font).Ascent);
			Bottom = parts.Max(p => Number(p, "y") + TextMeasurer.Default.Measure("x", font).Descent);
			Lines = [.. parts.Select(p => p.Value)];
		}

		public string Name { get; }

		public string Color { get; }

		public List<string> Lines { get; }

		public override string ToString() => $"\"{string.Join('|', Lines)}\" at {Left:0.#},{Top:0.#}";
	}
}
