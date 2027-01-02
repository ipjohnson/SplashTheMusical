using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Figure;

/// <summary>
/// The blocks of a drawn nesting, read from its SVG: each box with its fill and its outline, each sign and each text, the
/// lines and the texts of the edges, and the fill that is under a point of the picture when they are drawn.
/// </summary>
internal sealed class FigureNestPicture
{
	private readonly string _background;
	private readonly List<(string Text, string Color, string Under)> _texts = [];
	private readonly HashSet<(string Color, string Under)> _lines = [];

	/// <param name="background">What the host paints behind the SVG.</param>
	public FigureNestPicture(string svg, string background)
	{
		_background = background;
		var root = NotNull(XDocument.Parse(svg).Root);
		Legend = string.Concat(root.Descendants().Where(e => Class(e) == "stm-frame-legend").Select(e => e.Value));
		Legend = Legend.Length > 0 ? Legend : root.Value;
		Visit(root.Descendants().Single(e => Class(e) == "stm-figure-blocks"), 0, 0);
		// The attribute output has an empty text for flutter_svg among them.
		foreach (var line in root.Descendants().Where(e => Class(e) == "stm-figure-lines").Elements().Where(e => e.Name.LocalName == "path"))
		{
			AddLine(line);
		}

		// The text of an edge lies on the fill of its chip, or on that of the frame.
		XElement? chip = null;
		foreach (var element in root.Descendants().Where(e => Class(e) == "stm-figure-texts").Elements())
		{
			if (Class(element) == "stm-figure-chip")
			{
				chip = element;
			}
			else if (element.Name.LocalName == "text" && element.Value.Length > 0)
			{
				var at = element.Attribute("x") is null ? element.Descendants().First(e => e.Attribute("x") is not null) : element;
				_texts.Add((element.Value, Attribute(element, "fill"), chip is null ? Under(Number(at, "x"), Number(at, "y") - 4) : Attribute(chip, "fill")));
				chip = null;
			}
		}
	}

	/// <summary>How many lines of edges there are, without their arrows.</summary>
	public int Lines { get; private set; }

	/// <summary>The boxes of the blocks and of their marks, in the order they are drawn.</summary>
	public List<Shape> Shapes { get; } = [];

	public List<(string Name, string Color, string? Glyph, string Under)> Signs { get; } = [];

	public string Legend { get; }

	/// <summary>Each text under 4.5 to 1, and each side of an outline and each sign under 3 to 1.</summary>
	public List<string> LowContrasts()
	{
		var problems = new List<string>();
		foreach (var (text, color, under) in _texts)
		{
			Check($"text '{text}'", color, under, DiagramTones.TextContrast);
		}

		foreach (var (color, under) in _lines)
		{
			Check("line of an edge", color, under, DiagramTones.LineContrast);
		}

		foreach (var shape in Shapes)
		{
			Check($"outline of '{shape.Name}'", shape.Outline, shape.Fill, DiagramTones.LineContrast);
			shape.Around.ForEach(around => Check($"outline of '{shape.Name}'", shape.Outline, around, DiagramTones.LineContrast));
		}

		foreach (var (name, color, glyph, under) in Signs)
		{
			Check($"sign of '{name}'", color, under, DiagramTones.LineContrast);
			if (glyph is not null)
			{
				Check($"glyph of '{name}'", glyph, color, DiagramTones.LineContrast);
			}
		}

		return problems;

		void Check(string what, string color, string under, double least)
		{
			var contrast = SchemeColor.Contrast(SchemeColor.FromKhroma(color), SchemeColor.FromKhroma(under));
			if (contrast < least)
			{
				problems.Add(string.Create(CultureInfo.InvariantCulture, $"{what}: {color} on {under} is {contrast:0.00} to 1"));
			}
		}
	}

	/// <summary>The distance of two colours in CIELAB, with the white of D65.</summary>
	public static double Distance(string a, string b)
	{
		var (first, second) = (Lab(SchemeColor.FromKhroma(a)), Lab(SchemeColor.FromKhroma(b)));
		return Math.Sqrt(Math.Pow(first.L - second.L, 2) + Math.Pow(first.A - second.A, 2) + Math.Pow(first.B - second.B, 2));
	}

	private static (double L, double A, double B) Lab(SchemeColor color)
	{
		static double Linear(byte channel) => channel / 255.0 is var c && c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
		static double F(double t) => t > 216.0 / 24389 ? Math.Cbrt(t) : ((24389.0 / 27 * t) + 16) / 116;
		var (r, g, b) = (Linear(color.R), Linear(color.G), Linear(color.B));
		var x = F(((0.4124 * r) + (0.3576 * g) + (0.1805 * b)) / 0.9505);
		var y = F((0.2126 * r) + (0.7152 * g) + (0.0722 * b));
		var z = F(((0.0193 * r) + (0.1192 * g) + (0.9505 * b)) / 1.089);
		return ((116 * y) - 16, 500 * (x - y), 200 * (y - z));
	}

	private void Visit(XElement element, double x, double y)
	{
		foreach (var child in element.Elements())
		{
			var (left, top) = Moved(child, x, y);
			if (Class(child) == "stm-tone-sign")
			{
				var disc = child.Elements().First();
				var (fill, stroke) = (Attribute(disc, "fill"), (string?)disc.Attribute("stroke"));
				var glyph = child.Elements().Skip(1).FirstOrDefault();
				Signs.Add((NameOf(element), stroke ?? fill, glyph is null ? null : (string?)glyph.Attribute("stroke") ?? Attribute(glyph, "fill"), Under(left, top)));
			}
			else if (child.Name.LocalName == "g")
			{
				Visit(child, left, top);
			}
			else if (child.Name.LocalName == "text")
			{
				// The attribute output has an empty text for flutter_svg, which draws nothing.
				if (child.Value.Length == 0)
				{
					continue;
				}

				var at = child.Attribute("x") is null ? child.Descendants().First(e => e.Attribute("x") is not null) : child;
				_texts.Add((child.Value, Attribute(child, "fill"), Under(left + Number(at, "x"), top + Number(at, "y") - 4)));
			}
			else
			{
				Add(child, left, top);
			}
		}
	}

	private void Add(XElement element, double x, double y)
	{
		var width = Number(element, "stroke-width");
		var (left, top, right, bottom) = (x, y, x, y);
		var open = 0;
		if (element.Name.LocalName == "rect")
		{
			(left, top) = (x + Number(element, "x"), y + Number(element, "y"));
			(right, bottom) = (left + Number(element, "width"), top + Number(element, "height"));
		}
		else
		{
			// A frame that is open at the seam starts there.
			var numbers = Attribute(element, "d").Split(['M', 'L', 'Q', ','], StringSplitOptions.RemoveEmptyEntries).Select(number => double.Parse(number, CultureInfo.InvariantCulture)).ToList();
			var (across, down) = (numbers.Where((_, i) => i % 2 == 0).ToList(), numbers.Where((_, i) => i % 2 == 1).ToList());
			(left, top, right, bottom) = (x + across.Min(), y + down.Min(), x + across.Max(), y + down.Max());
			open = across[0] == across.Min() ? -1 : 1;
		}

		// What is drawn before this box, just outside the middle and near the ends of each side.
		var around = new List<string>();
		foreach (var part in new[] { 0.1, 0.5, 0.9 })
		{
			var (across, down) = (left + (part * (right - left)), top + (part * (bottom - top)));
			around.AddRange([Under(across, top - width), Under(across, bottom + width)]);
			around.AddRange(open == -1 ? Array.Empty<string>() : [Under(left - width, down)]);
			around.AddRange(open == 1 ? Array.Empty<string>() : [Under(right + width, down)]);
		}

		Shapes.Add(new Shape(Class(element)!, NameOf(element.Parent!), left, top, right, bottom, Attribute(element, "fill"), Attribute(element, "stroke"), element.Attribute("stroke-dasharray") is not null, around));
	}

	/// <summary>Adds the fills under a line of level and upright parts, which are looked up every 4 units, or under an arrow's tip.</summary>
	private void AddLine(XElement element)
	{
		var isArrow = Class(element) == "stm-figure-arrow";
		Lines += isArrow ? 0 : 1;
		var color = Attribute(element, isArrow ? "fill" : "stroke");
		foreach (var piece in Attribute(element, "d").TrimEnd('Z').Split('M', StringSplitOptions.RemoveEmptyEntries))
		{
			var points = piece.Split('L').Select(point => point.Split(',').Select(number => double.Parse(number, CultureInfo.InvariantCulture)).ToArray()).ToList();
			if (isArrow)
			{
				// The middle of the arrow, because its tip is at the border of a block.
				_ = _lines.Add((color, Under(points.Average(point => point[0]), points.Average(point => point[1]))));
				continue;
			}

			for (var i = 1; i < points.Count; i++)
			{
				var (from, to) = (points[i - 1], points[i]);
				var length = Math.Abs(to[0] - from[0]) + Math.Abs(to[1] - from[1]);
				for (var at = 2.0; at < length - 1; at += 4)
				{
					_ = _lines.Add((color, Under(from[0] + ((to[0] - from[0]) * at / length), from[1] + ((to[1] - from[1]) * at / length))));
				}
			}
		}
	}

	/// <summary>The fill of the last box drawn so far that holds the point.</summary>
	private string Under(double x, double y) => Shapes.FindLast(shape => x >= shape.Left && x <= shape.Right && y >= shape.Top && y <= shape.Bottom)?.Fill ?? _background;

	/// <summary>The name of the block that an element is drawn for, or its first text.</summary>
	private static string NameOf(XElement group)
	{
		var texts = group.Descendants().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0).ToList();
		return (texts.Find(e => Class(e) == "stm-figure-name") ?? texts.FirstOrDefault())?.Value ?? "";
	}

	private static (double X, double Y) Moved(XElement element, double x, double y)
	{
		if ((string?)element.Attribute("transform") is not { } transform || !transform.StartsWith("translate(", StringComparison.Ordinal))
		{
			return (x, y);
		}

		var numbers = transform["translate(".Length..^1].Split(',');
		return (x + double.Parse(numbers[0], CultureInfo.InvariantCulture), y + double.Parse(numbers[1], CultureInfo.InvariantCulture));
	}

	private static string? Class(XElement element) => (string?)element.Attribute("class");

	private static string Attribute(XElement element, string name) => NotNull((string?)element.Attribute(name));

	private static double Number(XElement element, string name) => (double?)element.Attribute(name) ?? 0;

	/// <param name="around">The fills at the outside of its outline.</param>
	internal sealed record Shape(string Class, string Name, double Left, double Top, double Right, double Bottom, string Fill, string Outline, bool IsDashed, List<string> Around);
}
