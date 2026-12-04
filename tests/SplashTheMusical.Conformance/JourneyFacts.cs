using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s journey extractor over the document, as <c>journeyDb.js</c> keeps it: the title when it is not
/// empty, each section, and each task with its section, its score read with JavaScript's <c>Number</c> and rounded to
/// 3 decimals, and its people sorted and joined with <c>,</c>. The title is the last <c>title</c> statement's, or the
/// front matter's, which mermaid.js sets before it parses. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class JourneyFacts
{
	public static void Add(List<string> facts, JourneyDocument document, string svg)
	{
		var shown = new List<string>();
		if ((document.DiagramTitle ?? document.Title) is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var section in document.Statements.OfType<JourneySection>())
		{
			facts.Add(ConfigLines.Line("section", Decode(section.Name)));
			shown.Add(Decode(section.Name));
		}

		var people = new SortedSet<string>(StringComparer.Ordinal);
		var current = "";
		foreach (var statement in document.Statements)
		{
			if (statement is JourneySection section)
			{
				current = section.Name;
				continue;
			}

			var task = (JourneyTask)statement;
			var names = task.People.Select(Decode).Order(StringComparer.Ordinal).ToList();
			facts.Add(ConfigLines.Line("task", Decode(current), Decode(task.Name), Score(task.Score), string.Join(',', names)));
			shown.Add(Decode(task.Name));
			people.UnionWith(names);
		}

		shown.AddRange(people);
		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The extractor's journey boxes from the layout: the title, found as the first <c>text</c> or <c>foreignObject</c>
	/// that shows it; each section's <c>rect.journey-section</c>, found by the first <c>text</c> of a header no earlier
	/// section took; each task's card and face, named <c>section / task</c>; and each person's <c>text.legend</c>, which a
	/// name wrapped over several lines does not have. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, JourneyDocument document, JourneyLayout layout)
	{
		var drawing = layout.Drawing;
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		void Add(string kind, string name, JourneyBox? found)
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

		var texts = DrawnTexts(drawing);
		var taken = new HashSet<int>();
		JourneyBox? ByText(string label, bool legend)
		{
			var want = Key(label);
			if (want.Length == 0)
			{
				return null;
			}

			for (var i = 0; i < texts.Count; i++)
			{
				if ((!legend || texts[i].Legend) && !taken.Contains(i) && Key(texts[i].Text) == want)
				{
					_ = taken.Add(i);
					return texts[i].Box;
				}
			}

			return null;
		}

		if ((document.DiagramTitle ?? document.Title) is { Length: > 0 } title)
		{
			Add("title", Decode(title), ByText(Decode(title), legend: false));
		}

		var headers = drawing.Parts.OfType<JourneySectionPart>().ToList();
		var takenHeaders = new HashSet<int>();
		foreach (var section in document.Statements.OfType<JourneySection>())
		{
			var want = Key(Decode(section.Name));
			var at = -1;
			for (var i = 0; i < headers.Count && at < 0; i++)
			{
				if (!takenHeaders.Contains(i) && Key(FirstText(headers[i].Label, drawing.Placement)) == want)
				{
					at = i;
				}
			}

			JourneyBox? box = null;
			if (at >= 0)
			{
				_ = takenHeaders.Add(at);
				var rect = headers[at].Rect;
				box = new JourneyBox(rect.X, rect.Y, rect.Width, rect.Height);
			}

			Add("section", Decode(section.Name), box);
		}

		var people = new SortedSet<string>(StringComparer.Ordinal);
		foreach (var task in drawing.Parts.OfType<JourneyTaskPart>())
		{
			var name = $"{Decode(task.Section)} / {Decode(task.Name)}";
			Add("task", name, new JourneyBox(task.Rect.X, task.Rect.Y, task.Rect.Width, task.Rect.Height));
			Add("face", name, new JourneyBox(task.Face.Cx - 15, JourneyFace.Drawn(task.Face.Cy) - 15, 30, 30));
		}

		foreach (var task in document.Statements.OfType<JourneyTask>())
		{
			people.UnionWith(task.People.Select(Decode));
		}

		foreach (var person in people)
		{
			Add("person", person, ByText(person, legend: true));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>
	/// The <c>text</c> and <c>foreignObject</c> elements of the drawing in document order, with whether each is a legend
	/// line, and their boxes. A <c>foreignObject</c>'s box is its label's, and a text of <c>byTspan</c>, which STM does
	/// not box, or one in a <c>switch</c>, which Chromium does not draw, has none.
	/// </summary>
	private static List<(string Text, bool Legend, JourneyBox? Box)> DrawnTexts(JourneyDrawing drawing)
	{
		var texts = new List<(string, bool, JourneyBox?)>();
		foreach (var line in drawing.Legend.SelectMany(e => e.Lines))
		{
			texts.Add((line.Text, true, line.Box));
		}

		foreach (var part in drawing.Parts)
		{
			var (label, rect) = part switch
			{
				JourneySectionPart section => (section.Label, section.Rect),
				JourneyTaskPart task => (task.Label, task.Rect),
				_ => throw new InvalidOperationException(),
			};
			if (drawing.Placement == JourneyTextPlacement.ForeignObject)
			{
				texts.Add((label.Text, false, new JourneyBox(rect.X, rect.Y, rect.Width, rect.Height)));
			}

			foreach (var line in drawing.Placement == JourneyTextPlacement.Text ? [label.Text] : Lines(label.Text))
			{
				texts.Add((line, false, null));
			}
		}

		if (drawing.Title is { } title)
		{
			texts.Add((title.Text, false, title.Box));
		}

		return texts;
	}

	/// <summary>The text of the first <c>text</c> of a section header: <c>byTspan</c>'s first line, or <c>byText</c>'s whole label.</summary>
	private static string FirstText(JourneyLabel label, JourneyTextPlacement placement) =>
		placement == JourneyTextPlacement.Text ? label.Text : Lines(label.Text)[0];

	/// <summary><c>byTspan</c>'s lines: the text between the <c>/&lt;br\s*\/?&gt;/gi</c> tags.</summary>
	private static List<string> Lines(string text)
	{
		var lines = new List<string>();
		var start = 0;
		for (var at = text.IndexOf('<'); at >= 0; at = text.IndexOf('<', at + 1))
		{
			if (at + 3 > text.Length || !text.AsSpan(at + 1, 2).Equals("br", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			var end = at + 3;
			while (end < text.Length && char.IsWhiteSpace(text[end]))
			{
				end++;
			}

			if (end < text.Length && text[end] == '/')
			{
				end++;
			}

			if (end < text.Length && text[end] == '>')
			{
				lines.Add(text[start..at]);
				start = end + 1;
				at = end;
			}
		}

		lines.Add(text[start..]);
		return lines;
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

	/// <summary>The extractor's <c>num</c> of the db's <c>Number</c> of the score.</summary>
	private static string Score(string score) => JsNumber.ToString(JsMath.Round(JsDate.ToNumber(score) * 1000) / 1000);

	/// <summary>The extractor's <c>decode</c>, whose space is folded before the people are sorted.</summary>
	private static string Decode(string text) => ConfigLines.Fold(GanttFacts.Decode(text));
}
