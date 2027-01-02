// Upstream: packages/mermaid/src/diagrams/pie/pieRenderer.ts
using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>pieRenderer.ts</c>: the sections as <c>pieDb.ts</c> keeps them, the arcs of the
/// sections of at least 1% of the sum, the percentages at the centroids of the label arc, the legend at the
/// <c>legendPosition</c>, and the viewBox that holds the chart, the legend and the title.
/// </summary>
/// <remarks>
/// mermaid.js measures the legend's texts and the title with <c>getBoundingClientRect</c> before it sets the viewBox, so
/// in CSS pixels. STM measures them with the <see cref="ITextMeasurer"/> in the fonts of <see cref="PieStyles"/>, and
/// rounds them as Chromium lays text out.
/// </remarks>
internal static class PieLayoutStep
{
	private const double Margin = 40;
	private const double LegendRectSize = 18;
	private const double LegendSpacing = 4;
	private const double Height = 450;
	private const double PieWidth = Height;
	private const double Center = PieWidth / 2;
	private const double HighlightScale = 1.05;

	private static readonly string[] PaletteNames = BuildPaletteNames();

	private static string[] BuildPaletteNames() => ["pie1", "pie2", "pie3", "pie4", "pie5", "pie6", "pie7", "pie8", "pie9", "pie10", "pie11", "pie12"];

	public static PieLayout Run(PieDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var pieConfig = config.Pie;
		var variables = config.ThemeVariables;
		MermaidValue? Option(string name) => variables is { Kind: MermaidValueKind.Mapping } ? variables[name] : null;

		var outerStrokeWidth = ParseFontSize(Option("pieOuterStrokeWidth")) ?? 2;
		var textPosition = pieConfig.TextPosition ?? 0.75;
		var innerHole = pieConfig.DonutHole is > 0 and <= 0.9 ? pieConfig.DonutHole.Value : 0;
		var radius = (Math.Min(PieWidth, Height) / 2) - Margin;
		var innerRadius = innerHole * radius;
		var labelRadius = radius * textPosition;

		var sections = Sections(document);
		var sum = 0.0;
		foreach (var (_, value) in sections)
		{
			sum += value;
		}

		var palette = new string?[PaletteNames.Length];
		for (var i = 0; i < palette.Length; i++)
		{
			palette[i] = Option(PaletteNames[i]) is { Kind: MermaidValueKind.String } color && SvgValues.IsAllowedPaint(color.String) ? color.String : null;
		}

		var family = (Option("fontFamily") is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
		var rootSize = CssPixels(Option("fontSize")) ?? 16;
		var titleFont = new FontSpec(family, CssPixels(Option("pieTitleTextSize")) ?? rootSize);
		var legendFont = new FontSpec(family, CssPixels(Option("pieLegendTextSize")) ?? rootSize);

		var highlight = pieConfig.HighlightSlice;
		var slices = new List<(int Section, PieAngles Angles, bool Highlighted, string ClassName)>();
		foreach (var (index, angles) in DrawnSlices(sections))
		{
			var section = sections[index];
			var className = "pieCircle";
			var highlighted = false;
			if (highlight == "hover")
			{
				className += " highlightedOnHover";
			}
			else if (highlight == section.Label)
			{
				className += " highlighted";
				highlighted = true;
			}

			slices.Add((index, angles, highlighted, className));
		}

		var legendHeight = LegendRectSize + LegendSpacing;
		var totalLegendHeight = sections.Count * legendHeight;
		var texts = new string[sections.Count];
		var metrics = new TextMetrics[sections.Count];
		var longestTextWidth = sections.Count == 0 ? double.NegativeInfinity : 0;
		for (var i = 0; i < sections.Count; i++)
		{
			var (label, value) = sections[i];
			texts[i] = document.ShowData ? label + " [" + JsNumber.ToString(value) + "]" : label;
			metrics[i] = Drawn(context.TextMeasurer, texts[i], legendFont);
			longestTextWidth = i == 0 ? metrics[i].Width : Math.Max(longestTextWidth, metrics[i].Width);
		}

		var chartAndLegendHeight = Height;
		var chartAndLegendWidth = PieWidth + Margin;
		var pieOffset = (X: 0.0, Y: 0.0);
		string? pieTransform = null;
		var legendPosition = pieConfig.LegendPosition;
		Func<int, (double X, double Y)> legendAt;
		var spaced = false;
		var legendNudge = (X: -1.0, Y: 0.0);
		switch (legendPosition)
		{
			case "center":
				legendAt = i => ((-longestTextWidth / 2) - (LegendRectSize + LegendSpacing), (i * legendHeight) - (legendHeight * sections.Count / 2));
				break;
			case "top":
				chartAndLegendHeight += totalLegendHeight;
				legendAt = i => ((-longestTextWidth / 2) - (LegendRectSize + LegendSpacing), (i * legendHeight) - radius);
				spaced = true;
				legendNudge = (0, 1);
				pieOffset = (0, totalLegendHeight + legendHeight);
				pieTransform = "translate(0, " + N(pieOffset.Y) + ")";
				break;
			case "bottom":
				chartAndLegendHeight += totalLegendHeight;
				legendAt = i => ((-longestTextWidth / 2) - (LegendRectSize + LegendSpacing), (i * legendHeight) - (-radius - legendHeight));
				legendNudge = (0, -1);
				break;
			case "left":
				chartAndLegendWidth += LegendRectSize + LegendSpacing + longestTextWidth;
				legendAt = i => (-radius - (LegendRectSize + LegendSpacing), (i * legendHeight) - (legendHeight * sections.Count / 2));
				pieOffset = (longestTextWidth + LegendRectSize + LegendSpacing, 0);
				pieTransform = "translate(" + N(pieOffset.X) + ", 0)";
				legendNudge = (1, 0);
				break;
			default:
				chartAndLegendWidth += LegendRectSize + LegendSpacing + longestTextWidth;
				legendAt = i => (12 * LegendRectSize, (i * legendHeight) - (legendHeight * sections.Count / 2));
				break;
		}

		var domain = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < sections.Count; i++)
		{
			domain[sections[i].Label] = i;
		}

		string? Color(string label) => palette[domain[label] % palette.Length];

		var percentFont = new FontSpec(family, CssPixels(Option("pieSectionTextSize")) ?? rootSize);
		var percentTop = double.PositiveInfinity;
		var slicesDrawn = new List<PieSliceDrawing>(slices.Count);
		foreach (var (index, arc, highlighted, className) in slices)
		{
			var (label, value) = sections[index];
			var (cx, cy) = PieArc.Centroid(labelRadius, labelRadius, arc);
			var (minX, minY, maxX, maxY) = PieArc.Bounds(innerRadius, radius, arc);
			var scale = highlighted ? HighlightScale : 1;
			var originX = Center + pieOffset.X;
			var originY = Center + pieOffset.Y;
			var box = new PieBox(originX + (minX * scale), originY + (minY * scale), (maxX - minX) * scale, (maxY - minY) * scale);
			var percent = Percent(value, sum) + "%";
			if (context.TitleInFrame)
			{
				percentTop = Math.Min(percentTop, originY + cy - Math.Ceiling(context.TextMeasurer.Measure(percent, percentFont).Ascent));
			}

			slicesDrawn.Add(new PieSliceDrawing(
				label,
				PieArc.Path(innerRadius, radius, arc),
				Color(label),
				className,
				highlighted,
				percent,
				"translate(" + N(cx) + "," + N(cy) + ")",
				box)
			{
				Bisector = PieAnimation.Bisector(arc),
			});
		}

		var drawnAt = new int[sections.Count];
		Array.Fill(drawnAt, -1);
		for (var i = 0; i < slices.Count; i++)
		{
			drawnAt[slices[i].Section] = i;
		}

		var legend = new List<PieLegendDrawing>(sections.Count);
		for (var i = 0; i < sections.Count; i++)
		{
			var (x, y) = legendAt(i);
			var left = Center + x;
			var top = Center + y;
			var textBox = metrics[i];
			var minY = Math.Min(top, top + LegendRectSize - LegendSpacing - textBox.Ascent);
			var maxY = Math.Max(top + LegendRectSize, top + LegendRectSize - LegendSpacing + textBox.Descent);
			var maxX = Math.Max(left + LegendRectSize, left + LegendRectSize + LegendSpacing + textBox.Width);
			var transform = spaced ? "translate(" + N(x) + ", " + N(y) + ")" : "translate(" + N(x) + "," + N(y) + ")";
			legend.Add(new PieLegendDrawing(sections[i].Label, texts[i], Color(sections[i].Label), transform, new PieBox(left, minY, maxX - left, maxY - minY)) { Slice = drawnAt[i] < 0 ? null : drawnAt[i] });
		}

		var title = context.OwnTitle(document.DiagramTitle) ?? "";
		var titleMetrics = Drawn(context.TextMeasurer, title, titleFont);
		var titleWidth = titleMetrics.Width;
		var titleLeft = (PieWidth / 2) - (titleWidth / 2);
		var titleRight = (PieWidth / 2) + (titleWidth / 2);
		var titleBaseline = Center - ((Height - 50) / 2);
		PieBox? titleBox = titleWidth > 0 ? new PieBox(titleLeft, titleBaseline - titleMetrics.Ascent, titleWidth, titleMetrics.Height) : null;

		// The title stands over the chart, which starts at the highest thing it draws when the frame has the title.
		var stroke = Math.Max(outerStrokeWidth, (ParseFontSize(Option("pieStrokeWidth")) ?? 2) / 2);
		var viewBoxY = context.TitleInFrame ? Math.Max(0, Math.Min(percentTop, Top(Center + pieOffset.Y - radius, stroke, slicesDrawn, legend))) : 0;
		var viewBoxX = Math.Min(0, titleLeft);
		var viewBoxRight = Math.Max(chartAndLegendWidth, titleRight);
		var totalWidth = viewBoxRight - viewBoxX;
		return new PieLayout(totalWidth, !(pieConfig.UseMaxWidth ?? true) ? chartAndLegendHeight - viewBoxY : null, new SvgViewBox(viewBoxX, viewBoxY, totalWidth, chartAndLegendHeight - viewBoxY))
		{
			PieTransform = pieTransform,
			PieOffset = pieOffset,
			OuterCircleRadius = radius + (outerStrokeWidth / 2),
			Slices = slicesDrawn,
			Legend = legend,
			LegendNudge = legendNudge,
			Title = title,
			TitleBox = titleBox,
		};
	}

	/// <summary>The top of the chart, with <paramref name="stroke"/> above its slices and its <paramref name="circle"/>.</summary>
	private static double Top(double circle, double stroke, List<PieSliceDrawing> slices, List<PieLegendDrawing> legend)
	{
		var top = circle;
		foreach (var slice in slices)
		{
			top = Math.Min(top, slice.Box.Y);
		}

		top -= stroke;

		foreach (var entry in legend)
		{
			// The stroke of the swatch is one wide.
			top = Math.Min(top, entry.Box.Y - 0.5);
		}

		return top;
	}

	/// <summary>
	/// The sections <c>draw</c> draws a slice of, in order, with the angles of each: those of at least 1% of the sum, whose
	/// percentage does not round to 0, and the angles <c>pie</c> gives them among those of at least 1%.
	/// </summary>
	internal static List<(int Section, PieAngles Angles)> DrawnSlices(List<(string Label, double Value)> sections)
	{
		var sum = 0.0;
		foreach (var (_, value) in sections)
		{
			sum += value;
		}

		var shown = new List<int>();
		for (var i = 0; i < sections.Count; i++)
		{
			if (sections[i].Value / sum * 100 >= 1)
			{
				shown.Add(i);
			}
		}

		var shownValues = new double[shown.Count];
		for (var n = 0; n < shown.Count; n++)
		{
			shownValues[n] = sections[shown[n]].Value;
		}

		var angles = PieArc.Pie(shownValues);
		var drawn = new List<(int, PieAngles)>(shown.Count);
		for (var n = 0; n < shown.Count; n++)
		{
			if (Percent(sections[shown[n]].Value, sum) != "0")
			{
				drawn.Add((shown[n], angles[n]));
			}
		}

		return drawn;
	}

	/// <summary><c>pieDb.ts</c>'s sections: each label once, with the value of its first section, in source order.</summary>
	internal static List<(string Label, double Value)> Sections(PieDocument document)
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var sections = new List<(string Label, double Value)>(document.Sections.Count);
		foreach (var section in document.Sections)
		{
			if (seen.Add(section.Label))
			{
				sections.Add((section.Label, section.Value));
			}
		}

		return sections;
	}

	/// <summary><c>(value / sum * 100).toFixed(0)</c>, which rounds a tie up.</summary>
	private static string Percent(double value, double sum)
	{
		var percent = value / sum * 100;
		return double.IsFinite(percent) ? JsNumber.ToString(Math.Round(percent, MidpointRounding.AwayFromZero)) : JsNumber.ToString(percent);
	}

	/// <summary>
	/// <c>parseFontSize</c> of <c>utils.ts</c>, its number: a number as it is, and the integer <c>parseInt</c> reads
	/// from the start of a string.
	/// </summary>
	private static double? ParseFontSize(MermaidValue? value)
	{
		if (value is { Kind: MermaidValueKind.Number })
		{
			return value.Number;
		}

		if (value is not { Kind: MermaidValueKind.String })
		{
			return null;
		}

		var span = value.String.AsSpan().TrimStart();
		var end = span.Length > 0 && span[0] is '+' or '-' ? 1 : 0;
		var digits = end;
		while (end < span.Length && char.IsAsciiDigit(span[end]))
		{
			end++;
		}

		return end > digits && double.TryParse(span[..end], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;
	}

	/// <summary>The pixels of a CSS <c>font-size</c> the stylesheet writes: <c>17px</c> and <c>17.5px</c>, not a bare number.</summary>
	private static double? CssPixels(MermaidValue? value)
	{
		if (value is not { Kind: MermaidValueKind.String })
		{
			return null;
		}

		var text = value.String.AsSpan().Trim();
		return text.EndsWith("px", StringComparison.Ordinal)
			&& double.TryParse(text[..^2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels)
				? pixels
				: null;
	}

	/// <summary>
	/// The box Chromium gives a line of SVG text: its advance laid out in 64ths of a pixel and rounded up, and the font's
	/// ascent and descent each rounded to whole pixels.
	/// </summary>
	private static TextMetrics Drawn(ITextMeasurer measurer, string text, FontSpec font)
	{
		var metrics = measurer.Measure(Collapse(text), font);
		return new TextMetrics(Math.Ceiling(metrics.Width * 64) / 64, JsMath.Round(metrics.Ascent), JsMath.Round(metrics.Descent));
	}

	/// <summary>The text an SVG <c>text</c> draws: runs of white space as one space, with none at the ends.</summary>
	internal static string Collapse(string text) => string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));

	private static string N(double value) => JsNumber.ToString(value);
}
