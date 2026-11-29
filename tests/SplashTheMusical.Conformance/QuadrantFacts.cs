using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s quadrant extractor over <see cref="QuadrantDb"/>, the port of <c>quadrantDb.ts</c>: the title,
/// the text of each quadrant that has one, the axis labels <c>getAxisLabels</c> returns, and each point with its
/// position. The extractor names an axis label by its index in <c>getAxisLabels</c>, which leaves out the empty ones,
/// so with no x axis the y axis's bottom label is <c>x-left</c>. A point's position is its place within the four
/// quadrants, which is the value the source gives, rounded to two places. Text is what the extractor's
/// <c>decode</c> makes of the db's: entity codes and HTML read as HTML.
/// </summary>
internal static class QuadrantFacts
{
	private static readonly string[] AxisNames = ["x-left", "x-right", "y-bottom", "y-top"];

	public static void Add(List<string> facts, QuadrantDocument document, string svg)
	{
		var db = QuadrantDb.From(document);
		var shown = new List<string>();
		// The extractor shows a point's text and the last field of every other fact.
		void Fact(params string[] fields)
		{
			facts.Add(ConfigLines.Line(fields));
			shown.Add(fields[0] == "point" ? fields[1] : fields[^1]);
		}

		if (db.Title.Length > 0)
		{
			Fact("title", Decode(db.Title));
		}

		for (var i = 0; i < db.Quadrants.Length; i++)
		{
			if (db.Quadrants[i].Length > 0)
			{
				Fact("quadrant", (i + 1).ToString(CultureInfo.InvariantCulture), Decode(db.Quadrants[i]));
			}
		}

		var showX = db.XAxisLeft.Length > 0 || db.XAxisRight.Length > 0;
		var showY = db.YAxisBottom.Length > 0 || db.YAxisTop.Length > 0;
		var axes = new List<string>();
		foreach (var (text, shownAxis) in new[] { (db.XAxisLeft, showX), (db.XAxisRight, showX), (db.YAxisBottom, showY), (db.YAxisTop, showY) })
		{
			if (text.Length > 0 && shownAxis)
			{
				axes.Add(text);
			}
		}

		for (var i = 0; i < axes.Count; i++)
		{
			Fact("axis", AxisNames[i], Decode(axes[i]));
		}

		foreach (var point in db.Points)
		{
			Fact("point", Decode(point.Text), Position(point.X), Position(point.Y));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's quadrant boxes, from the layout: the title's text, each quadrant's group, each axis label's text
	/// and each point's group, with " #2" and on for a name used again, and the viewBox as the canvas. A text is found as
	/// <c>byText</c> finds it, the first not yet taken whose letters and digits are the label's.
	/// </summary>
	public static string Boxes(List<string> boxes, QuadrantDocument document, QuadrantLayout layout, MermaidConfig config, ITextMeasurer measurer)
	{
		var db = QuadrantDb.From(document);
		var family = (config.FontFamily ?? "").TrimEnd(';');
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, ZenUmlRect? rect)
		{
			if (rect is not { } r || (r.Width == 0 && r.Height == 0) || double.IsNaN(r.X) || double.IsNaN(r.Y))
			{
				return;
			}

			var key = kind + "\t" + ZenUmlBoxes.Norm(name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{ZenUmlBoxes.Norm(name)} #{n}" : name, r.X, r.Y, r.Width, r.Height));
		}

		ZenUmlRect? Text(QuadrantText text) => TextBox(measurer, family, text);

		if (layout.Title is { } title)
		{
			Add("title", Decode(db.Title), Text(title));
		}

		for (var i = 0; i < layout.Quadrants.Count; i++)
		{
			var quadrant = layout.Quadrants[i];
			Add("quadrant", (i + 1).ToString(CultureInfo.InvariantCulture), Union(new ZenUmlRect(quadrant.X, quadrant.Y, quadrant.Width, quadrant.Height), Text(quadrant.Text)));
		}

		var takenLabels = new HashSet<QuadrantText>(ReferenceEqualityComparer.Instance);
		for (var i = 0; i < layout.AxisLabels.Count; i++)
		{
			var label = layout.AxisLabels[i];
			var found = ByText(layout.AxisLabels, takenLabels, label.Text, l => l.Text);
			Add("axis", AxisNames[i], found is null ? null : Text(found));
		}

		var takenPoints = new HashSet<QuadrantDot>(ReferenceEqualityComparer.Instance);
		for (var i = 0; i < layout.Points.Count; i++)
		{
			var point = layout.Points[i];
			var found = ByText(layout.Points, takenPoints, point.Text.Text, p => p.Text.Text);
			Add("point", Decode(db.Points[i].Text), found is null ? null : Union(new ZenUmlRect(found.X - found.Radius, found.Y - found.Radius, found.Radius * 2, found.Radius * 2), Text(found.Text)));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>The extractor's <c>byText</c>: the first item not yet taken whose drawn text has the label's letters and digits.</summary>
	private static T? ByText<T>(IReadOnlyList<T> items, HashSet<T> taken, string label, Func<T, string> text)
		where T : class
	{
		var want = Key(label);
		if (want.Length == 0)
		{
			return null;
		}

		foreach (var item in items)
		{
			if (!taken.Contains(item) && Key(text(item)) == want)
			{
				taken.Add(item);
				return item;
			}
		}

		return null;
	}

	private static string Key(string text) =>
		string.Concat(ZenUmlBoxes.Norm(text).ToLowerInvariant().Where(c => char.IsLetterOrDigit(c)));

	/// <summary>
	/// The client rect Chromium gives a <see cref="QuadrantText"/>: its advance and its whole-pixel ascent and descent,
	/// on a baseline that <c>dominant-baseline: hanging</c> puts 0.8 of the ascent below <c>y</c> and <c>middle</c>
	/// half an x-height below it, turned by the text's rotation of 0 or -90 degrees about its point.
	/// </summary>
	private static ZenUmlRect? TextBox(ITextMeasurer measurer, string family, QuadrantText text)
	{
		var shown = ZenUmlBoxes.Norm(text.Text);
		if (shown.Length == 0)
		{
			return null;
		}

		var metrics = measurer.Measure(shown, new FontSpec(family, text.FontSize));
		var advance = Math.Ceiling(metrics.Width * 64) / 64;
		var ascent = Math.Floor(metrics.Ascent + 0.5);
		var descent = Math.Floor(metrics.Descent + 0.5);
		var baseline = text.Hanging ? ascent * 0.8 : text.FontSize * XHeight / 2;
		var left = text.Start ? 0 : -advance / 2;
		var top = baseline - ascent;
		if (text.Rotation == -90)
		{
			return new ZenUmlRect(text.X + top, text.Y - (left + advance), ascent + descent, advance);
		}

		return new ZenUmlRect(text.X + left, text.Y + top, advance, ascent + descent);
	}

	/// <summary>Liberation Sans's x-height of 1082 units in 2048.</summary>
	private const double XHeight = 1082.0 / 2048;

	private static ZenUmlRect Union(ZenUmlRect rect, ZenUmlRect? other) => other is { } o ? rect.Union(o) : rect;

	/// <summary>
	/// The extractor's <c>round</c> of a position: <c>Math.round(v * 100) / 100</c> of the number the source's text is,
	/// which is <c>NaN</c> for a text such as <c>0,5</c>.
	/// </summary>
	private static string Position(string text)
	{
		if (!double.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
		{
			return "NaN";
		}

		return JsNumber.ToString(Math.Floor((value * 100) + 0.5) / 100);
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
