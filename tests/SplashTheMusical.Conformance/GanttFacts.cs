using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s gantt extractor over <see cref="GanttDb"/>, the port of <c>ganttDb.js</c>: the title, each
/// section, and each task with its section, the id the data gives, its start and end, and its tags. A task's times
/// are UTC wall-clock times, resolved on the oracle page's day, 2000-01-01. Text is what the extractor's
/// <c>decode</c> makes of the db's.
/// </summary>
internal static class GanttFacts
{
	/// <summary>The oracle page's <c>Date.now()</c>.</summary>
	public static readonly double OracleNow = JsDate.Utc(2000, 0, 1);

	/// <summary><see cref="OracleNow"/> as the render's time.</summary>
	public static readonly DateTimeOffset OracleDay = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

	private static readonly string[] Tags = ["done", "active", "crit", "milestone"];

	public static void Add(List<string> facts, GanttDocument document, string svg)
	{
		var db = GanttDb.Resolve(document, OracleNow);
		var shown = new List<string>();
		if (db.Title.Length > 0)
		{
			facts.Add(ConfigLines.Line("title", Decode(db.Title)));
			shown.Add(Decode(db.Title));
		}

		foreach (var section in db.Sections)
		{
			facts.Add(ConfigLines.Line("section", Decode(section)));
			shown.Add(Decode(section));
		}

		foreach (var task in db.Tasks)
		{
			var tags = string.Join(',', Tags.Where(t => t switch
			{
				"done" => task.Done,
				"active" => task.Active,
				"crit" => task.Crit,
				_ => task.Milestone,
			}));
			var id = task.Id is null || IsGeneratedId(task.Id) ? "" : task.Id;
			facts.Add(ConfigLines.Line("task", Decode(task.Section), Decode(task.Name), id, Time(task.StartTime), Time(task.EndTime), tags));
			shown.Add(Decode(task.Name));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's gantt boxes from the layout: the title, found as the first text that shows it, each section's
	/// title, found among the <c>text.sectionTitle</c>s no earlier lookup took, and each task's bar and text, the first
	/// with the task's id, named <c>section / task</c>. The tasks come in the db's order, which the extractor reads from a
	/// db the renderer has not sorted. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, GanttDocument document, GanttLayout layout, ITextMeasurer measurer)
	{
		var drawing = layout.Drawing;
		var db = GanttDb.Resolve(document, OracleNow);
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, GanttBox? found)
		{
			if (found is not { } box || (box.Width == 0 && box.Height == 0))
			{
				return;
			}

			var key = kind + "\t" + Norm(name);
			var n = names.GetValueOrDefault(key) + 1;
			names[key] = n;
			boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{Norm(name)} #{n}" : Norm(name), box.X, box.Y, box.Width, box.Height));
		}

		var texts = DrawnTexts(drawing, measurer);
		var taken = new HashSet<int>();
		GanttBox? ByText(string label, bool sectionTitle)
		{
			var want = Key(label);
			if (want.Length == 0)
			{
				return null;
			}

			for (var i = 0; i < texts.Count; i++)
			{
				if ((!sectionTitle || texts[i].SectionTitle) && !taken.Contains(i) && Key(texts[i].Text) == want)
				{
					_ = taken.Add(i);
					return texts[i].Box;
				}
			}

			return null;
		}

		if (db.Title.Length > 0)
		{
			Add("title", Decode(db.Title), ByText(Decode(db.Title), sectionTitle: false));
		}

		foreach (var section in db.Sections)
		{
			Add("section", Decode(section), ByText(Decode(section), sectionTitle: true));
		}

		foreach (var task in db.Tasks)
		{
			var id = "mermaid-" + (task.Id ?? "undefined");
			var first = drawing.Bars.First(b => b.Id == id);
			var name = $"{Decode(task.Section)} / {Decode(task.Name)}";
			Add("task", name, BarBox(first));
			Add("task-text", name, first.Text.Box);
		}

		return string.Join('\t', "canvas", "0", "0", StmFactsProvider.Number(layout.ViewBox!.Value.Width), StmFactsProvider.Number(layout.ViewBox.Value.Height));
	}

	/// <summary>The texts of the drawing in document order, with whether each is a section title, and their boxes.</summary>
	private static List<(string Text, bool SectionTitle, GanttBox Box)> DrawnTexts(GanttDrawing drawing, ITextMeasurer measurer)
	{
		var texts = new List<(string Text, bool SectionTitle, GanttBox Box)>();
		foreach (var axis in drawing.TopAxis is { } top ? new[] { drawing.BottomAxis, top } : [drawing.BottomAxis])
		{
			foreach (var tick in axis.Ticks)
			{
				var metrics = measurer.Measure(Norm(tick.Label), new FontSpec("sans-serif", 10));
				var ascent = Math.Round(metrics.Ascent, MidpointRounding.AwayFromZero);
				var baseline = axis.TranslateY + (axis.Top ? -3 : 3 + 10);
				texts.Add((tick.Label, false, new GanttBox(axis.TranslateX + tick.X - (metrics.Width / 2), baseline - ascent, metrics.Width, ascent + Math.Round(metrics.Descent, MidpointRounding.AwayFromZero))));
			}
		}

		foreach (var bar in drawing.Bars)
		{
			texts.Add((bar.Text.Text, false, bar.Text.Box));
		}

		foreach (var title in drawing.SectionTitles)
		{
			texts.Add((string.Concat(title.Rows), true, title.Box));
		}

		texts.Add((drawing.Title.Text, false, drawing.Title.Box));
		return texts;
	}

	/// <summary>The bar's box, and a milestone's once it is turned 45 degrees and scaled by 0.8 about its center.</summary>
	private static GanttBox BarBox(GanttBar bar)
	{
		if (!bar.Task.Milestone)
		{
			return new GanttBox(bar.X, bar.Y, bar.Width, bar.Height);
		}

		var half = 0.8 * (bar.Width + bar.Height) / 2 * Math.Sqrt(0.5);
		return new GanttBox(bar.CenterX - half, bar.CenterY - half, 2 * half, 2 * half);
	}

	/// <summary>The extractor's <c>key</c>: letters and digits, case-folded.</summary>
	private static string Key(string text)
	{
		var builder = new System.Text.StringBuilder(text.Length);
		foreach (var rune in Norm(text).ToLowerInvariant().EnumerateRunes())
		{
			if (System.Text.Rune.IsLetter(rune) || System.Text.Rune.IsNumber(rune))
			{
				builder.Append(rune.ToString());
			}
		}

		return builder.ToString();
	}

	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	/// <summary><c>/^task\d+$/</c>.</summary>
	private static bool IsGeneratedId(string id) =>
		id.Length > 4 && id.StartsWith("task", StringComparison.Ordinal) && id.AsSpan(4).IndexOfAnyExceptInRange('0', '9') < 0;

	/// <summary>The extractor's <c>time</c>: <c>new Date(d)</c> as year, month, day, hours and minutes.</summary>
	private static string Time(double? time)
	{
		var t = time ?? double.NaN;
		return string.Create(
			CultureInfo.InvariantCulture,
			$"{JsDate.YearText(t)}-{Pad(JsDate.Month(t) + 1)}-{Pad(JsDate.Date(t))} {Pad(JsDate.Hours(t))}:{Pad(JsDate.Minutes(t))}");
	}

	private static string Pad(double value) => JsNumber.ToString(value).PadLeft(2, '0');

	/// <summary>
	/// The extractor's <c>decode</c>, which turns only a <c>br</c> start tag into a space before it sets the text as
	/// HTML. The HTML parser reads an end tag <c>&lt;/br&gt;</c> as an empty <c>br</c> element, which adds no text.
	/// </summary>
	internal static string Decode(string text)
	{
		var at = text.IndexOf("</br", StringComparison.OrdinalIgnoreCase);
		while (at >= 0)
		{
			var end = text.IndexOf('>', at);
			if (end < 0)
			{
				break;
			}

			var after = text[at + 4];
			if (after is '>' or '/' || char.IsWhiteSpace(after))
			{
				text = string.Concat(text.AsSpan(0, at), text.AsSpan(end + 1));
			}
			else
			{
				at++;
			}

			at = text.IndexOf("</br", at, StringComparison.OrdinalIgnoreCase);
		}

		return FlowchartLabels.HtmlTextOf(text);
	}
}
