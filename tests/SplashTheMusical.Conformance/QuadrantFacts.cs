using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Quadrant;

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
