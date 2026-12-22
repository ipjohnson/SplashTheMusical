using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance.DrawingFaults;

public readonly record struct Pt(double X, double Y)
{
	public static Pt operator -(Pt a, Pt b) => new(a.X - b.X, a.Y - b.Y);

	public double Length => Math.Sqrt((X * X) + (Y * Y));
}

/// <summary>An SVG transform: x' = a x + c y + e, y' = b x + d y + f.</summary>
public readonly record struct Affine(double A, double B, double C, double D, double E, double F)
{
	public static readonly Affine Identity = new(1, 0, 0, 1, 0, 0);

	public Pt Apply(Pt p) => new((A * p.X) + (C * p.Y) + E, (B * p.X) + (D * p.Y) + F);

	/// <summary>This transform applied after <paramref name="inner"/>.</summary>
	public Affine Then(Affine inner) =>
		new(
			(A * inner.A) + (C * inner.B),
			(B * inner.A) + (D * inner.B),
			(A * inner.C) + (C * inner.D),
			(B * inner.C) + (D * inner.D),
			(A * inner.E) + (C * inner.F) + E,
			(B * inner.E) + (D * inner.F) + F
		);
}

public enum ItemKind
{
	Shape,
	Line,
	Text,
}

/// <summary>A drawn element in the root's user units. A text item is one line of a text element.</summary>
public sealed class SvgItem
{
	public required ItemKind Kind { get; init; }

	public required XElement Element { get; init; }

	/// <summary>The flattened subpaths in root units. A text line has its box as one closed outline.</summary>
	public required List<Pt[]> Outlines { get; init; }

	public required Rect Bounds { get; init; }

	public bool Filled { get; init; }

	public bool Stroked { get; init; }

	public string Text { get; init; } = "";

	/// <summary>The text element a text line belongs to.</summary>
	public XElement? TextElement { get; init; }
}

/// <summary>Reads the drawn elements of an SVG with their transforms, inherited paint and measured text.</summary>
public static class SvgGeometry
{
	private static readonly HashSet<string> Skipped =
	[
		"defs", "clipPath", "mask", "marker", "symbol", "style", "title", "desc", "pattern", "linearGradient", "radialGradient", "filter", "metadata",
	];

	private sealed record Inherited(string Fill, string Stroke, double FontSize, string FontFamily, string FontWeight, string FontStyle, string Anchor, string Baseline);

	public static (Rect ViewBox, List<SvgItem> Items) Read(string svg)
	{
		var root = XDocument.Parse(svg).Root!;
		var viewBox = ViewBox(root);
		var items = new List<SvgItem>();
		var inherited = new Inherited("black", "none", 16, "sans-serif", "normal", "normal", "start", "auto");
		Walk(root, Affine.Identity, inherited, items, isRoot: true);
		return (viewBox, items);
	}

	private static Rect ViewBox(XElement root)
	{
		if (root.Attribute("viewBox")?.Value is { } text)
		{
			var n = Numbers(text);
			if (n.Count == 4)
			{
				return new Rect(n[0], n[1], n[2], n[3]);
			}
		}

		return new Rect(0, 0, Length(root.Attribute("width")?.Value, 0, 0), Length(root.Attribute("height")?.Value, 0, 0));
	}

	private static string? Attr(XElement e, string name, Dictionary<string, string>? style) =>
		style is not null && style.TryGetValue(name, out var v) ? v : e.Attribute(name)?.Value;

	private static Dictionary<string, string>? Style(XElement e)
	{
		if (e.Attribute("style")?.Value is not { Length: > 0 } text)
		{
			return null;
		}

		var map = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var part in text.Split(';'))
		{
			var colon = part.IndexOf(':', StringComparison.Ordinal);
			if (colon > 0)
			{
				map[part[..colon].Trim()] = part[(colon + 1)..].Replace("!important", "", StringComparison.Ordinal).Trim();
			}
		}

		return map;
	}

	private static void Walk(XElement e, Affine parent, Inherited inherited, List<SvgItem> items, bool isRoot = false)
	{
		var tag = e.Name.LocalName;
		if (Skipped.Contains(tag))
		{
			return;
		}

		var style = Style(e);
		if (Attr(e, "display", style) == "none" || Attr(e, "visibility", style) == "hidden" || Attr(e, "opacity", style) is "0")
		{
			return;
		}

		var m = isRoot ? parent : parent.Then(Transform(e.Attribute("transform")?.Value));
		var fontSize = Length(Attr(e, "font-size", style), inherited.FontSize, inherited.FontSize);
		var here = new Inherited(
			Attr(e, "fill", style) ?? inherited.Fill,
			Attr(e, "stroke", style) ?? inherited.Stroke,
			fontSize,
			Attr(e, "font-family", style) ?? inherited.FontFamily,
			Attr(e, "font-weight", style) ?? inherited.FontWeight,
			Attr(e, "font-style", style) ?? inherited.FontStyle,
			Attr(e, "text-anchor", style) ?? inherited.Anchor,
			Attr(e, "dominant-baseline", style) ?? inherited.Baseline
		);
		var filled = here.Fill != "none" && Attr(e, "fill-opacity", style) is not "0";
		var stroked = here.Stroke != "none" && Attr(e, "stroke-width", style) is not "0";
		switch (tag)
		{
			case "g":
			case "a":
			case "switch":
			case "svg":
				foreach (var child in e.Elements())
				{
					Walk(child, m, here, items);
				}

				return;
			case "text":
				Text(e, m, here, items);
				return;
			case "rect":
			case "image":
			case "foreignObject":
				{
					var x = Length(e.Attribute("x")?.Value, 0, fontSize);
					var y = Length(e.Attribute("y")?.Value, 0, fontSize);
					var w = Length(e.Attribute("width")?.Value, 0, fontSize);
					var h = Length(e.Attribute("height")?.Value, 0, fontSize);
					if (w <= 0 || h <= 0)
					{
						return;
					}

					Add(items, ItemKind.Shape, e, [Box(m, new Rect(x, y, w, h))], filled || tag != "rect", stroked);
					return;
				}
			case "circle":
			case "ellipse":
				{
					var cx = Length(e.Attribute("cx")?.Value, 0, fontSize);
					var cy = Length(e.Attribute("cy")?.Value, 0, fontSize);
					var rx = Length(e.Attribute(tag == "circle" ? "r" : "rx")?.Value, 0, fontSize);
					var ry = Length(e.Attribute(tag == "circle" ? "r" : "ry")?.Value, 0, fontSize);
					if (rx <= 0 || ry <= 0)
					{
						return;
					}

					var ring = new Pt[25];
					for (var i = 0; i < 25; i++)
					{
						var t = i * Math.PI * 2 / 24;
						ring[i] = m.Apply(new Pt(cx + (rx * Math.Cos(t)), cy + (ry * Math.Sin(t))));
					}

					Add(items, ItemKind.Shape, e, [ring], filled, stroked);
					return;
				}
			case "line":
				{
					var a = m.Apply(new Pt(Length(e.Attribute("x1")?.Value, 0, fontSize), Length(e.Attribute("y1")?.Value, 0, fontSize)));
					var b = m.Apply(new Pt(Length(e.Attribute("x2")?.Value, 0, fontSize), Length(e.Attribute("y2")?.Value, 0, fontSize)));
					Add(items, ItemKind.Line, e, [[a, b]], false, stroked);
					return;
				}
			case "polyline":
			case "polygon":
				{
					var n = Numbers(e.Attribute("points")?.Value ?? "");
					var pts = new List<Pt>();
					for (var i = 0; i + 1 < n.Count; i += 2)
					{
						pts.Add(m.Apply(new Pt(n[i], n[i + 1])));
					}

					if (tag == "polygon" && pts.Count > 0)
					{
						pts.Add(pts[0]);
					}

					if (pts.Count > 1)
					{
						Add(items, tag == "polygon" || filled ? ItemKind.Shape : ItemKind.Line, e, [pts.ToArray()], filled, stroked);
					}

					return;
				}
			case "path":
				{
					var subpaths = Path(e.Attribute("d")?.Value ?? "", m, out var closed);
					if (subpaths.Count > 0)
					{
						Add(items, filled || closed ? ItemKind.Shape : ItemKind.Line, e, subpaths, filled, stroked);
					}

					return;
				}
		}
	}

	private static void Add(List<SvgItem> items, ItemKind kind, XElement e, List<Pt[]> outlines, bool filled, bool stroked)
	{
		if (!filled && !stroked)
		{
			return;
		}

		var bounds = BoundsOf(outlines);
		if (!double.IsFinite(bounds.X) || !double.IsFinite(bounds.Width))
		{
			return;
		}

		items.Add(new SvgItem { Kind = kind, Element = e, Outlines = outlines, Bounds = bounds, Filled = filled, Stroked = stroked });
	}

	public static Rect BoundsOf(IEnumerable<Pt[]> outlines)
	{
		double x0 = double.PositiveInfinity, y0 = double.PositiveInfinity, x1 = double.NegativeInfinity, y1 = double.NegativeInfinity;
		foreach (var line in outlines)
		{
			foreach (var p in line)
			{
				x0 = Math.Min(x0, p.X);
				y0 = Math.Min(y0, p.Y);
				x1 = Math.Max(x1, p.X);
				y1 = Math.Max(y1, p.Y);
			}
		}

		return new Rect(x0, y0, x1 - x0, y1 - y0);
	}

	private static Pt[] Box(Affine m, Rect r) =>
		[m.Apply(new Pt(r.X, r.Y)), m.Apply(new Pt(r.Right, r.Y)), m.Apply(new Pt(r.Right, r.Bottom)), m.Apply(new Pt(r.X, r.Bottom)), m.Apply(new Pt(r.X, r.Y))];

	private sealed class TextLine
	{
		public double X;
		public double Y;
		public string Anchor = "start";
		public string Baseline = "auto";
		public FontSpec Font;
		public readonly System.Text.StringBuilder Content = new();
		public double Advance;
	}

	private static void Text(XElement text, Affine m, Inherited inherited, List<SvgItem> items)
	{
		var lines = new List<TextLine>();
		var x = Length(text.Attribute("x")?.Value, 0, inherited.FontSize);
		var y = Length(text.Attribute("y")?.Value, 0, inherited.FontSize) + Length(text.Attribute("dy")?.Value, 0, inherited.FontSize);
		x += Length(text.Attribute("dx")?.Value, 0, inherited.FontSize);
		TextLine? current = null;
		void Visit(XElement e, Inherited inh, ref double cx, ref double cy)
		{
			foreach (var node in e.Nodes())
			{
				if (node is XText t)
				{
					var s = t.Value;
					if (string.IsNullOrWhiteSpace(s) && current is null)
					{
						continue;
					}

					if (current is null)
					{
						current = NewLine(cx, cy, inh);
						lines.Add(current);
					}

					current.Content.Append(s);
					current.Advance += Measure(s, Font(inh));
				}
				else if (node is XElement { Name.LocalName: "tspan" } span)
				{
					var style = Style(span);
					var size = Length(Attr(span, "font-size", style), inh.FontSize, inh.FontSize);
					var spanInh = inh with
					{
						FontSize = size,
						FontFamily = Attr(span, "font-family", style) ?? inh.FontFamily,
						FontWeight = Attr(span, "font-weight", style) ?? inh.FontWeight,
						FontStyle = Attr(span, "font-style", style) ?? inh.FontStyle,
						Anchor = Attr(span, "text-anchor", style) ?? inh.Anchor,
						Baseline = Attr(span, "dominant-baseline", style) ?? inh.Baseline,
					};
					if (Attr(span, "display", style) == "none" || Attr(span, "visibility", style) == "hidden")
					{
						continue;
					}

					var hasX = span.Attribute("x") is not null;
					var hasY = span.Attribute("y") is not null;
					var dy = Length(span.Attribute("dy")?.Value, 0, size);
					var dx = Length(span.Attribute("dx")?.Value, 0, size);
					if (hasX || hasY || dy != 0)
					{
						cx = (hasX ? Length(span.Attribute("x")!.Value, 0, size) : cx) + dx;
						cy = (hasY ? Length(span.Attribute("y")!.Value, 0, size) : cy) + dy;
						current = null;
					}

					Visit(span, spanInh, ref cx, ref cy);
				}
			}
		}

		Visit(text, inherited, ref x, ref y);
		foreach (var line in lines)
		{
			var content = line.Content.ToString().Trim();
			if (content.Length == 0)
			{
				continue;
			}

			var metrics = TextMeasurer.Default.Measure(content, line.Font);
			var width = metrics.Width;
			var left = line.Anchor switch
			{
				"middle" => line.X - (width / 2),
				"end" => line.X - width,
				_ => line.X,
			};
			var height = metrics.Height > 0 ? metrics.Height : line.Font.Size * 1.15;
			var top = line.Baseline switch
			{
				"middle" or "central" => line.Y - (height / 2),
				"hanging" or "text-before-edge" => line.Y,
				"text-after-edge" or "ideographic" => line.Y - height,
				_ => line.Y - (metrics.Ascent > 0 ? metrics.Ascent : line.Font.Size * 0.9),
			};
			var box = Box(m, new Rect(left, top, width, height));
			items.Add(
				new SvgItem
				{
					Kind = ItemKind.Text,
					Element = text,
					TextElement = text,
					Outlines = [box],
					Bounds = BoundsOf([box]),
					Filled = true,
					Text = content,
				}
			);
		}
	}

	private static TextLine NewLine(double x, double y, Inherited inh) =>
		new()
		{
			X = x,
			Y = y,
			Anchor = inh.Anchor,
			Baseline = inh.Baseline,
			Font = Font(inh),
		};

	private static FontSpec Font(Inherited inh)
	{
		var weight = inh.FontWeight switch
		{
			"bold" or "bolder" => 700,
			"normal" or "lighter" => 400,
			var w when int.TryParse(w, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) => n,
			_ => 400,
		};
		var style = inh.FontStyle is "italic" ? FontStyle.Italic : inh.FontStyle is "oblique" ? FontStyle.Oblique : FontStyle.Normal;
		return new FontSpec(inh.FontFamily, inh.FontSize, weight, style);
	}

	private static double Measure(string s, FontSpec font) => TextMeasurer.Default.Measure(s, font).Width;

	private static double Length(string? text, double fallback, double fontSize)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return fallback;
		}

		text = text.Trim();
		var scale = 1.0;
		if (text.EndsWith("em", StringComparison.Ordinal) && !text.EndsWith("rem", StringComparison.Ordinal))
		{
			scale = fontSize;
			text = text[..^2];
		}
		else if (text.EndsWith("px", StringComparison.Ordinal) || text.EndsWith("pt", StringComparison.Ordinal))
		{
			text = text[..^2];
		}
		else if (text.EndsWith('%'))
		{
			return fallback;
		}

		var n = Numbers(text);
		return n.Count > 0 ? n[0] * scale : fallback;
	}

	public static List<double> Numbers(string text)
	{
		var result = new List<double>();
		var i = 0;
		while (i < text.Length)
		{
			var c = text[i];
			if (char.IsAsciiDigit(c) || c is '-' or '+' or '.')
			{
				var start = i;
				if (c is '-' or '+')
				{
					i++;
				}

				var dot = false;
				while (i < text.Length && (char.IsAsciiDigit(text[i]) || (text[i] == '.' && !dot)))
				{
					dot |= text[i] == '.';
					i++;
				}

				if (i < text.Length && text[i] is 'e' or 'E' && i + 1 < text.Length && (char.IsAsciiDigit(text[i + 1]) || text[i + 1] is '-' or '+'))
				{
					i += 2;
					while (i < text.Length && char.IsAsciiDigit(text[i]))
					{
						i++;
					}
				}

				if (double.TryParse(text.AsSpan(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
				{
					result.Add(value);
				}
				else if (i == start)
				{
					i++;
				}
			}
			else
			{
				i++;
			}
		}

		return result;
	}

	public static Affine Transform(string? text)
	{
		var m = Affine.Identity;
		if (string.IsNullOrWhiteSpace(text))
		{
			return m;
		}

		var i = 0;
		while (i < text.Length)
		{
			while (i < text.Length && !char.IsAsciiLetter(text[i]))
			{
				i++;
			}

			var nameStart = i;
			while (i < text.Length && char.IsAsciiLetter(text[i]))
			{
				i++;
			}

			var name = text[nameStart..i];
			var open = text.IndexOf('(', i);
			var close = open < 0 ? -1 : text.IndexOf(')', open);
			if (open < 0 || close < 0)
			{
				break;
			}

			var n = Numbers(text[(open + 1)..close]);
			i = close + 1;
			Affine t = name switch
			{
				"translate" => new(1, 0, 0, 1, n.Count > 0 ? n[0] : 0, n.Count > 1 ? n[1] : 0),
				"scale" => new(n.Count > 0 ? n[0] : 1, 0, 0, n.Count > 1 ? n[1] : (n.Count > 0 ? n[0] : 1), 0, 0),
				"rotate" => Rotate(n),
				"matrix" when n.Count == 6 => new(n[0], n[1], n[2], n[3], n[4], n[5]),
				"skewX" => new(1, 0, Math.Tan(n[0] * Math.PI / 180), 1, 0, 0),
				"skewY" => new(1, Math.Tan(n[0] * Math.PI / 180), 0, 1, 0, 0),
				_ => Affine.Identity,
			};
			m = m.Then(t);
		}

		return m;
	}

	private static Affine Rotate(List<double> n)
	{
		var a = (n.Count > 0 ? n[0] : 0) * Math.PI / 180;
		var (cos, sin) = (Math.Cos(a), Math.Sin(a));
		var r = new Affine(cos, sin, -sin, cos, 0, 0);
		if (n.Count >= 3)
		{
			var to = new Affine(1, 0, 0, 1, n[1], n[2]);
			var back = new Affine(1, 0, 0, 1, -n[1], -n[2]);
			return to.Then(r).Then(back);
		}

		return r;
	}

	/// <summary>The subpaths of a path's data, flattened, in root units. <paramref name="closed"/> tells whether any subpath closes.</summary>
	public static List<Pt[]> Path(string d, Affine m, out bool closed)
	{
		var anyClosed = false;
		var result = new List<Pt[]>();
		var current = new List<Pt>();
		var p = new Pt(0, 0);
		var start = p;
		var lastControl = p;
		var lastCommand = ' ';
		var i = 0;
		var command = ' ';
		var args = new List<double>();

		void Flush()
		{
			if (current.Count > 1)
			{
				result.Add(current.Select(m.Apply).ToArray());
			}

			current = [];
		}

		while (i < d.Length)
		{
			var c = d[i];
			if (char.IsAsciiLetter(c) && c is not 'e' and not 'E')
			{
				command = c;
				i++;
				var j = i;
				while (j < d.Length && (!char.IsAsciiLetter(d[j]) || d[j] is 'e' or 'E'))
				{
					j++;
				}

				args = command is 'A' or 'a' ? ArcNumbers(d[i..j]) : Numbers(d[i..j]);
				i = j;
				Run(command, args);
			}
			else
			{
				i++;
			}
		}

		Flush();
		closed = anyClosed;
		return result;

		void Run(char cmd, List<double> a)
		{
			var rel = char.IsLower(cmd);
			var up = char.ToUpperInvariant(cmd);
			if (up == 'Z')
			{
				if (current.Count > 0)
				{
					current.Add(start);
					anyClosed = true;
				}

				Flush();
				p = start;
				lastCommand = 'Z';
				return;
			}

			var arity = up switch
			{
				'M' or 'L' or 'T' => 2,
				'H' or 'V' => 1,
				'C' => 6,
				'S' or 'Q' => 4,
				'A' => 7,
				_ => 0,
			};
			if (arity == 0)
			{
				return;
			}

			for (var k = 0; k + arity <= a.Count; k += arity)
			{
				var o = rel ? p : new Pt(0, 0);
				switch (up)
				{
					case 'M':
						if (k == 0)
						{
							Flush();
							p = new Pt(o.X + a[k], o.Y + a[k + 1]);
							start = p;
							current.Add(p);
						}
						else
						{
							p = new Pt(o.X + a[k], o.Y + a[k + 1]);
							current.Add(p);
						}

						lastControl = p;
						break;
					case 'L':
						p = new Pt(o.X + a[k], o.Y + a[k + 1]);
						current.Add(p);
						lastControl = p;
						break;
					case 'H':
						p = new Pt((rel ? p.X : 0) + a[k], p.Y);
						current.Add(p);
						lastControl = p;
						break;
					case 'V':
						p = new Pt(p.X, (rel ? p.Y : 0) + a[k]);
						current.Add(p);
						lastControl = p;
						break;
					case 'C':
						{
							var c1 = new Pt(o.X + a[k], o.Y + a[k + 1]);
							var c2 = new Pt(o.X + a[k + 2], o.Y + a[k + 3]);
							var end = new Pt(o.X + a[k + 4], o.Y + a[k + 5]);
							Cubic(p, c1, c2, end);
							lastControl = c2;
							p = end;
							break;
						}
					case 'S':
						{
							var c1 = lastCommand is 'C' or 'S' ? new Pt((2 * p.X) - lastControl.X, (2 * p.Y) - lastControl.Y) : p;
							var c2 = new Pt(o.X + a[k], o.Y + a[k + 1]);
							var end = new Pt(o.X + a[k + 2], o.Y + a[k + 3]);
							Cubic(p, c1, c2, end);
							lastControl = c2;
							p = end;
							break;
						}
					case 'Q':
						{
							var c1 = new Pt(o.X + a[k], o.Y + a[k + 1]);
							var end = new Pt(o.X + a[k + 2], o.Y + a[k + 3]);
							Quad(p, c1, end);
							lastControl = c1;
							p = end;
							break;
						}
					case 'T':
						{
							var c1 = lastCommand is 'Q' or 'T' ? new Pt((2 * p.X) - lastControl.X, (2 * p.Y) - lastControl.Y) : p;
							var end = new Pt(o.X + a[k], o.Y + a[k + 1]);
							Quad(p, c1, end);
							lastControl = c1;
							p = end;
							break;
						}
					case 'A':
						{
							var end = new Pt(o.X + a[k + 5], o.Y + a[k + 6]);
							Arc(p, a[k], a[k + 1], a[k + 2], a[k + 3] != 0, a[k + 4] != 0, end);
							p = end;
							lastControl = p;
							break;
						}
				}

				lastCommand = up;
				if (up == 'M')
				{
					up = 'L';
				}
			}
		}

		void Cubic(Pt p0, Pt c1, Pt c2, Pt p3)
		{
			const int N = 8;
			for (var s = 1; s <= N; s++)
			{
				var t = (double)s / N;
				var u = 1 - t;
				current.Add(
					new Pt(
						(u * u * u * p0.X) + (3 * u * u * t * c1.X) + (3 * u * t * t * c2.X) + (t * t * t * p3.X),
						(u * u * u * p0.Y) + (3 * u * u * t * c1.Y) + (3 * u * t * t * c2.Y) + (t * t * t * p3.Y)
					)
				);
			}
		}

		void Quad(Pt p0, Pt c1, Pt p2)
		{
			const int N = 6;
			for (var s = 1; s <= N; s++)
			{
				var t = (double)s / N;
				var u = 1 - t;
				current.Add(new Pt((u * u * p0.X) + (2 * u * t * c1.X) + (t * t * p2.X), (u * u * p0.Y) + (2 * u * t * c1.Y) + (t * t * p2.Y)));
			}
		}

		void Arc(Pt p0, double rx, double ry, double angle, bool large, bool sweep, Pt p1)
		{
			rx = Math.Abs(rx);
			ry = Math.Abs(ry);
			if (rx == 0 || ry == 0 || (p0.X == p1.X && p0.Y == p1.Y))
			{
				current.Add(p1);
				return;
			}

			var phi = angle * Math.PI / 180;
			var (cos, sin) = (Math.Cos(phi), Math.Sin(phi));
			var dx = (p0.X - p1.X) / 2;
			var dy = (p0.Y - p1.Y) / 2;
			var x1 = (cos * dx) + (sin * dy);
			var y1 = (-sin * dx) + (cos * dy);
			var lambda = ((x1 * x1) / (rx * rx)) + ((y1 * y1) / (ry * ry));
			if (lambda > 1)
			{
				rx *= Math.Sqrt(lambda);
				ry *= Math.Sqrt(lambda);
			}

			var num = (rx * rx * ry * ry) - (rx * rx * y1 * y1) - (ry * ry * x1 * x1);
			var den = (rx * rx * y1 * y1) + (ry * ry * x1 * x1);
			var coef = Math.Sqrt(Math.Max(0, num / den)) * (large == sweep ? -1 : 1);
			var cxp = coef * rx * y1 / ry;
			var cyp = -coef * ry * x1 / rx;
			var cx = (cos * cxp) - (sin * cyp) + ((p0.X + p1.X) / 2);
			var cy = (sin * cxp) + (cos * cyp) + ((p0.Y + p1.Y) / 2);
			double Ang(double ux, double uy, double vx, double vy)
			{
				var a = Math.Atan2((ux * vy) - (uy * vx), (ux * vx) + (uy * vy));
				return a;
			}

			var t1 = Ang(1, 0, (x1 - cxp) / rx, (y1 - cyp) / ry);
			var dt = Ang((x1 - cxp) / rx, (y1 - cyp) / ry, (-x1 - cxp) / rx, (-y1 - cyp) / ry);
			if (!sweep && dt > 0)
			{
				dt -= 2 * Math.PI;
			}
			else if (sweep && dt < 0)
			{
				dt += 2 * Math.PI;
			}

			var n = Math.Max(4, (int)Math.Ceiling(Math.Abs(dt) / (Math.PI / 12)));
			for (var s = 1; s <= n; s++)
			{
				var t = t1 + (dt * s / n);
				var ex = rx * Math.Cos(t);
				var ey = ry * Math.Sin(t);
				current.Add(new Pt((cos * ex) - (sin * ey) + cx, (sin * ex) + (cos * ey) + cy));
			}
		}
	}

	/// <summary>The numbers of an arc's arguments, where a flag may run into the next number, as in <c>0,0,1100,0</c>.</summary>
	private static List<double> ArcNumbers(string text)
	{
		var result = new List<double>();
		var i = 0;
		while (i < text.Length)
		{
			var slot = result.Count % 7;
			if (slot is 3 or 4)
			{
				while (i < text.Length && text[i] is not '0' and not '1')
				{
					i++;
				}

				if (i < text.Length)
				{
					result.Add(text[i] - '0');
					i++;
				}

				continue;
			}

			while (i < text.Length && !(char.IsAsciiDigit(text[i]) || text[i] is '-' or '+' or '.'))
			{
				i++;
			}

			if (i >= text.Length)
			{
				break;
			}

			var start = i;
			if (text[i] is '-' or '+')
			{
				i++;
			}

			var dot = false;
			while (i < text.Length && (char.IsAsciiDigit(text[i]) || (text[i] == '.' && !dot)))
			{
				dot |= text[i] == '.';
				i++;
			}

			if (i < text.Length && text[i] is 'e' or 'E')
			{
				i++;
				if (i < text.Length && text[i] is '-' or '+')
				{
					i++;
				}

				while (i < text.Length && char.IsAsciiDigit(text[i]))
				{
					i++;
				}
			}

			if (double.TryParse(text.AsSpan(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
			{
				result.Add(value);
			}
		}

		return result;
	}
}
