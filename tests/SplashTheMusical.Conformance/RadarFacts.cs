using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s radar extractor over the document, as <c>db.ts</c> keeps it: the title when it is not empty,
/// each axis by its label, and each curve by its label with the values <c>computeCurveEntries</c> gives, rounded to 3
/// decimals. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class RadarFacts
{
	public static void Add(List<string> facts, RadarDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var axis in document.Axes)
		{
			var label = Decode(RadarDb.Label(axis.Name, axis.Label));
			facts.Add(ConfigLines.Line("axis", label));
			shown.Add(label);
		}

		foreach (var curve in document.Curves)
		{
			var label = Decode(RadarDb.Label(curve.Name, curve.Label));
			facts.Add(ConfigLines.Line("curve", label, string.Join(',', RadarDb.Values(document, curve).Select(Number))));
			shown.Add(label);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's boxes over <see cref="RadarLayout"/>: the title, the first text with its text, then each axis's
	/// label, the first <c>text.radarAxisLabel</c> not yet taken with its text, then each curve's path and legend group.
	/// A polygon curve has no box, as the extractor looks for a <c>path</c>. Texts are measured with
	/// <paramref name="measurer"/> in the fonts of <see cref="RadarStyles"/>, as Chromium lays them out. The canvas is
	/// the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, RadarDocument document, RadarLayout layout, MermaidConfig config, ITextMeasurer measurer)
	{
		var variables = config.ThemeVariables;
		MermaidValue? Variable(string name) => variables is { Kind: MermaidValueKind.Mapping } ? variables[name] : null;
		var radar = Variable("radar");
		var family = (Variable("fontFamily") is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
		var rootSize = Pixels(Variable("fontSize")) ?? 16;
		double OptionSize(string name) => radar is { Kind: MermaidValueKind.Mapping } && radar[name] is { Kind: MermaidValueKind.Number } size ? size.Number : rootSize;
		var axisFont = new FontSpec(family, OptionSize("axisLabelFontSize"));
		var legendFont = new FontSpec(family, OptionSize("legendFontSize"));
		var titleFont = new FontSpec(family, rootSize);
		var (cx, cy) = (layout.Center.X, layout.Center.Y);

		// The texts in the SVG's order, with their boxes in the viewBox's space.
		var texts = new List<(string Kind, string Text, Rect? Box)>();
		foreach (var axis in layout.Axes)
		{
			texts.Add(("axis", axis.Label, TextBox(measurer, axis.Label, axisFont, cx + axis.LabelAt.X, cy + axis.LabelAt.Y, axis.Anchor, axis.Baseline)));
		}

		var legendBoxes = new Dictionary<int, Rect>();
		foreach (var entry in layout.Legend)
		{
			var (x, y) = (cx + entry.At.X, cy + entry.At.Y);
			var text = TextBox(measurer, entry.Label, legendFont, x + 16, y, "start", "hanging");
			texts.Add(("legend", entry.Label, text));
			legendBoxes[entry.Index] = Rect.Union(new Rect(x, y, x + 12, y + 12), text);
		}

		texts.Add(("title", layout.Title, TextBox(measurer, layout.Title, titleFont, cx, cy + layout.TitleY, "middle", "hanging")));

		var taken = new HashSet<int>();
		Rect? ByText(string label, string? kind)
		{
			var want = Key(label);
			if (want.Length == 0)
			{
				return null;
			}

			for (var i = 0; i < texts.Count; i++)
			{
				if ((kind is null || texts[i].Kind == kind) && !taken.Contains(i) && Key(texts[i].Text) == want)
				{
					taken.Add(i);
					return texts[i].Box;
				}
			}

			return null;
		}

		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			Add(boxes, names, "title", Decode(title), ByText(Decode(title), null));
		}

		foreach (var axis in document.Axes)
		{
			var label = Decode(RadarDb.Label(axis.Name, axis.Label));
			Add(boxes, names, "axis", label, ByText(label, "axis"));
		}

		for (var i = 0; i < document.Curves.Count; i++)
		{
			var curve = document.Curves[i];
			var label = Decode(RadarDb.Label(curve.Name, curve.Label));
			Rect? path = null;
			if (layout.Graticule == RadarGraticule.Circle && layout.Curves.FirstOrDefault(c => c.Index == i) is { Points: not null } drawn)
			{
				var bounds = PathBounds.Measure(SvgText.Format(new RadarCurvePath(drawn.Points, layout.CurveTension)));
				path = bounds.IsEmpty ? null : new Rect(cx + bounds.MinX, cy + bounds.MinY, cx + bounds.MaxX, cy + bounds.MaxY);
			}

			Add(boxes, names, "curve", label, path);
			Add(boxes, names, "legend", label, legendBoxes.TryGetValue(i, out var legend) ? legend : null);
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>
	/// The box Chromium gives a line of SVG text at <paramref name="x"/> and <paramref name="y"/>: its advance in 64ths
	/// of a pixel, placed by its anchor, and the font's ascent and descent each rounded to whole pixels around the
	/// baseline <paramref name="baseline"/> moves, or <c>null</c> when it draws nothing.
	/// </summary>
	private static Rect? TextBox(ITextMeasurer measurer, string text, FontSpec font, double x, double y, string anchor, string baseline)
	{
		var drawn = string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));
		if (drawn.Length == 0)
		{
			return null;
		}

		var metrics = measurer.Measure(drawn, font);
		var width = Math.Ceiling(metrics.Width * 64) / 64;
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var shift = baseline switch
		{
			"hanging" => Math.Round(0.8 * ascent * 64) / 64,
			"central" => (ascent - descent) / 2,
			_ => 0,
		};
		var left = anchor switch
		{
			"middle" => x - (width / 2),
			"end" => x - width,
			_ => x,
		};
		var top = y + shift - ascent;
		return new Rect(left, top, left + width, top + ascent + descent);
	}

	private static void Add(List<string> boxes, Dictionary<string, int> names, string kind, string name, Rect? box)
	{
		if (box is not { } b || (b.Right - b.Left == 0 && b.Bottom - b.Top == 0))
		{
			return;
		}

		var key = kind + "\t" + name;
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{name} #{n}" : name, b.Left, b.Top, b.Right - b.Left, b.Bottom - b.Top));
	}

	/// <summary>A <c>font-size</c> in pixels the stylesheet writes, such as <c>16px</c>, and not a bare number.</summary>
	private static double? Pixels(MermaidValue? value) =>
		value is { Kind: MermaidValueKind.String } text
		&& text.String.Trim() is { } size
		&& size.EndsWith("px", StringComparison.Ordinal)
		&& double.TryParse(size.AsSpan(0, size.Length - 2), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels)
			? pixels
			: null;

	/// <summary>The extractor's <c>key</c>: the letters and digits of the text, in lower case.</summary>
	private static string Key(string text) => string.Concat(text.ToLowerInvariant().Where(char.IsLetterOrDigit));

	private readonly record struct Rect(double Left, double Top, double Right, double Bottom)
	{
		public static Rect Union(Rect a, Rect? b) => b is { } c ? new(Math.Min(a.Left, c.Left), Math.Min(a.Top, c.Top), Math.Max(a.Right, c.Right), Math.Max(a.Bottom, c.Bottom)) : a;
	}

	/// <summary>The extractor's <c>num</c>: <c>String(Math.round(v * 1000) / 1000)</c>.</summary>
	private static string Number(double value) => JsNumber.ToString(JsMath.Round(value * 1000) / 1000);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
