using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s xychart extractor over <see cref="XyChartDb"/>, the port of <c>xychartDb.ts</c>: the title,
/// the orientation when it is horizontal, the x-axis's title and categories, the y-axis's title, then each plot's kind
/// and values, with an empty value where a band axis has more categories than the plot has values. Text is what the
/// extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML, and a <c>br</c> tag as a space.
/// </summary>
internal static class XyChartFacts
{
	/// <summary>Liberation Sans's x-height of 1082 units in 2048.</summary>
	private const double XHeight = 1082.0 / 2048;

	public static void Add(List<string> facts, XyChartDocument document, MermaidConfig config, string svg)
	{
		var db = XyChartDb.From(document, config.XyChart.ChartOrientation);
		if (Decode(db.Title) is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", title));
		}

		if (db.Horizontal)
		{
			facts.Add(ConfigLines.Line("orientation", "horizontal"));
		}

		facts.Add(ConfigLines.Line("x-axis", Decode(db.XAxis.Title), string.Join(',', (db.XAxis.Categories ?? []).Select(Decode))));
		facts.Add(ConfigLines.Line("y-axis", Decode(db.YAxis.Title)));
		foreach (var plot in db.Plots)
		{
			var kind = plot.Kind == XyChartPlotKind.Line ? "line" : "bar";
			facts.Add(ConfigLines.Line("series", kind, string.Join(',', plot.Data.Select(d => d.Value is { } value ? Number(value) : ""))));
		}

		List<string> shown = [Decode(db.Title), Decode(db.XAxis.Title), Decode(db.YAxis.Title), .. (db.XAxis.Categories ?? []).Select(Decode)];
		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's xychart boxes, from the layout: the title's text, the <c>g.plot</c> group, each plot's group by
	/// its index, each axis's group and its title's text, and the text of each category label, found as <c>byText</c>
	/// finds it. A group's box is the union of its elements' boxes, and the canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, XyChartDocument document, XyChartLayout layout, MermaidConfig config, ITextMeasurer measurer)
	{
		var db = XyChartDb.From(document, config.XyChart.ChartOrientation);
		var family = config.ThemeVariables?["fontFamily"] is { Kind: MermaidValueKind.String } f ? f.String : (config.FontFamily ?? "").TrimEnd(';');
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, Rect? rect)
		{
			if (rect is not { } r || (r.Width == 0 && r.Height == 0))
			{
				return;
			}

			var key = kind + "\t" + Norm(name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{Norm(name)} #{n}" : name, r.X, r.Y, r.Width, r.Height));
		}

		Rect? Group(Func<IReadOnlyList<string>, bool> member)
		{
			Rect? union = null;
			foreach (var shape in layout.Shapes.Where(s => member(s.Groups)))
			{
				foreach (var box in ShapeBoxes(shape, measurer, family))
				{
					union = union is { } u ? u.Union(box) : box;
				}
			}

			return union;
		}

		var title = Decode(db.Title);
		if (title.Length > 0)
		{
			var text = layout.Shapes.FirstOrDefault(s => s.Groups is ["chart-title"])?.Texts.FirstOrDefault();
			Add("title", title, text is null ? null : TextBox(measurer, family, text));
		}

		Add("plot", "plot", Group(g => g[0] == "plot"));
		for (var i = 0; i < db.Plots.Count; i++)
		{
			var series = $"{(db.Plots[i].Kind == XyChartPlotKind.Line ? "line" : "bar")}-plot-{i}";
			Add("series", i.ToString(System.Globalization.CultureInfo.InvariantCulture), Group(g => g.Count > 1 && g[0] == "plot" && g[1] == series));
		}

		var (xSide, ySide) = db.Horizontal ? ("left-axis", "bottom-axis") : ("bottom-axis", "left-axis");
		Add("axis", "x", Group(g => g[0] == xSide));
		Add("axis", "y", Group(g => g[0] == ySide));
		Add("axis-title", "x", AxisTitle(layout, xSide, measurer, family));
		Add("axis-title", "y", AxisTitle(layout, ySide, measurer, family));

		var labels = layout.Shapes.Where(s => s.Groups.Count == 2 && s.Groups[0] == xSide && s.Groups[1] == "label").SelectMany(s => s.Texts).ToList();
		var taken = new HashSet<XyChartText>(ReferenceEqualityComparer.Instance);
		foreach (var category in db.XAxis.Categories ?? [])
		{
			var want = Key(Decode(category));
			var found = want.Length == 0 ? null : labels.FirstOrDefault(l => !taken.Contains(l) && Key(l.Shown) == want);
			if (found is not null)
			{
				taken.Add(found);
			}

			Add("category", Decode(category), found is null ? null : TextBox(measurer, family, found));
		}

		return string.Join('\t', "canvas", "0", "0", StmFactsProvider.Number(layout.ChartWidth), StmFactsProvider.Number(layout.ChartHeight));
	}

	private static Rect? AxisTitle(XyChartLayout layout, string side, ITextMeasurer measurer, string family)
	{
		var text = layout.Shapes.FirstOrDefault(s => s.Groups.Count == 2 && s.Groups[0] == side && s.Groups[1] == "title")?.Texts.FirstOrDefault();
		return text is null ? null : TextBox(measurer, family, text);
	}

	/// <summary>The boxes of a shape's elements that have a size.</summary>
	private static IEnumerable<Rect> ShapeBoxes(XyChartShape shape, ITextMeasurer measurer, string family)
	{
		foreach (var rect in shape.Rects)
		{
			var width = double.IsFinite(rect.Width) && rect.Width > 0 ? rect.Width : 0;
			var height = double.IsFinite(rect.Height) && rect.Height > 0 ? rect.Height : 0;
			if (width > 0 || height > 0)
			{
				yield return new Rect(double.IsFinite(rect.X) ? rect.X : 0, double.IsFinite(rect.Y) ? rect.Y : 0, width, height);
			}
		}

		foreach (var label in shape.DataLabels)
		{
			if (DataLabelBox(measurer, family, label) is { } box)
			{
				yield return box;
			}
		}

		foreach (var text in shape.Texts)
		{
			if (TextBox(measurer, family, text) is { } box)
			{
				yield return box;
			}
		}

		foreach (var path in shape.Paths)
		{
			if (path.Points.Count == 0)
			{
				continue;
			}

			var box = Rect.FromEdges(path.Points.Min(p => p.X), path.Points.Min(p => p.Y), path.Points.Max(p => p.X), path.Points.Max(p => p.Y));
			if (box.Width > 0 || box.Height > 0)
			{
				yield return box;
			}
		}
	}

	/// <summary>
	/// The client rect Chromium gives a text drawn at 0, 0 and moved by <c>translate(x, y) rotate(r)</c>: its advance
	/// and its whole-pixel ascent and descent, on a baseline that <c>text-before-edge</c> puts the ascent below the
	/// point and <c>middle</c> half an x-height below it.
	/// </summary>
	private static Rect? TextBox(ITextMeasurer measurer, string family, XyChartText text)
	{
		var anchor = text.HorizontalPos switch { "left" => 0, "right" => 1, _ => 0.5 };
		return Box(measurer, family, text.Shown, text.FontSize, anchor, text.VerticalPos == "top" ? "text-before-edge" : "middle", text.X, text.Y, text.Rotation);
	}

	private static Rect? DataLabelBox(ITextMeasurer measurer, string family, XyChartDataLabel label)
	{
		var anchor = label.Anchor switch { "start" => 0, "end" => 1, _ => 0.5 };
		return Box(measurer, family, label.Text, label.FontSize >= 0 ? label.FontSize : 16, anchor, label.Baseline, label.X, label.Y, 0);
	}

	private static Rect? Box(ITextMeasurer measurer, string family, string text, double size, double anchor, string baseline, double x, double y, double rotation)
	{
		var shown = Norm(text);
		if (shown.Length == 0 || !(size > 0))
		{
			return null;
		}

		var metrics = measurer.Measure(shown, new FontSpec(family, size));
		var advance = Math.Ceiling(metrics.Width * 64) / 64;
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var line = baseline switch
		{
			"text-before-edge" => ascent,
			"middle" => size * XHeight / 2,
			"hanging" => ascent * 0.8,
			_ => 0,
		};
		var left = -advance * anchor;
		var top = line - ascent;
		if (rotation == 0)
		{
			return new Rect(x + left, y + top, advance, ascent + descent);
		}

		var radians = rotation * Math.PI / 180;
		var (sin, cos) = (Math.Sin(radians), Math.Cos(radians));
		(double X, double Y)[] corners = [(left, top), (left + advance, top), (left, top + ascent + descent), (left + advance, top + ascent + descent)];
		var xs = corners.Select(c => x + (c.X * cos) - (c.Y * sin)).ToArray();
		var ys = corners.Select(c => y + (c.X * sin) + (c.Y * cos)).ToArray();
		return Rect.FromEdges(xs.Min(), ys.Min(), xs.Max(), ys.Max());
	}

	private static string Key(string text) => string.Concat(Norm(text).ToLowerInvariant().Where(char.IsLetterOrDigit));

	/// <summary>SVG text's white space: each run of space one space, and none at the ends.</summary>
	private static string Norm(string text) => string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));

	/// <summary>The extractor's <c>num</c>: JavaScript's <c>Math.round</c> to 3 decimals, in its shortest form.</summary>
	private static string Number(double value)
	{
		var scaled = value * 1000;
		var rounded = Math.Abs(scaled) >= 4503599627370496 ? scaled : Math.Floor(scaled + 0.5);
		return JsNumber.ToString(rounded / 1000);
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);

	private readonly record struct Rect(double X, double Y, double Width, double Height)
	{
		public static Rect FromEdges(double left, double top, double right, double bottom) => new(left, top, right - left, bottom - top);

		public Rect Union(Rect other) =>
			FromEdges(Math.Min(X, other.X), Math.Min(Y, other.Y), Math.Max(X + Width, other.X + other.Width), Math.Max(Y + Height, other.Y + other.Height));
	}
}
