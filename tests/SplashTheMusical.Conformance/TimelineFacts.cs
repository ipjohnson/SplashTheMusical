using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Timeline;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s timeline extractor over the document, as <c>timelineDb.js</c> keeps it: the title, each
/// section statement in order, and each period in order with the section before it, which is empty before the first,
/// and its events. Text is what the extractor's <c>decode</c> makes of the db's: entity codes and HTML read as HTML.
/// </summary>
internal static class TimelineFacts
{
	public static void Add(List<string> facts, TimelineDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		foreach (var section in document.Sections)
		{
			facts.Add(ConfigLines.Line("section", Decode(section.Text)));
			shown.Add(Decode(section.Text));
		}

		Periods(facts, shown, "", document.Periods);
		foreach (var section in document.Sections)
		{
			Periods(facts, shown, section.Text, section.Periods);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static void Periods(List<string> facts, List<string> shown, string section, List<TimelinePeriod> periods)
	{
		foreach (var period in periods)
		{
			facts.Add(ConfigLines.Line("period", Decode(section), Decode(period.Text)));
			shown.Add(Decode(period.Text));
			foreach (var text in period.Events)
			{
				facts.Add(ConfigLines.Line("event", Decode(period.Text), Decode(text)));
				shown.Add(Decode(text));
			}
		}
	}

	/// <summary>
	/// The extractor's boxes over <see cref="TimelineLayout"/>: the title's text, and the <c>g.timeline-node</c> of each
	/// section, period and event, each the first in the SVG whose text has the label's letters and digits and that no
	/// earlier lookup took. A node's box is its background's and its text's. The canvas is the viewBox.
	/// </summary>
	public static string Boxes(List<string> boxes, TimelineDocument document, TimelineLayout layout)
	{
		var names = new Dictionary<string, int>(StringComparer.Ordinal);
		var taken = new HashSet<TimelineNode>();
		var nodes = layout.Nodes.ToList();

		TimelineNode? ByText(string label)
		{
			var want = Key(Decode(label));
			if (want.Length == 0)
			{
				return null;
			}

			foreach (var node in nodes)
			{
				if (!taken.Contains(node) && Key(string.Concat(node.Text.Lines)) == want)
				{
					taken.Add(node);
					return node;
				}
			}

			return null;
		}

		void Node(string kind, string name, string label)
		{
			if (ByText(label) is not { } node)
			{
				return;
			}

			double left = node.X, top = node.Y, right = node.X + node.Width, bottom = node.Y + node.Height;
			if (!node.Text.IsEmpty)
			{
				left = Math.Min(left, node.X + node.TextX + node.Text.Left);
				top = Math.Min(top, node.Y + node.TextY + node.Text.Top);
				right = Math.Max(right, node.X + node.TextX + node.Text.Right);
				bottom = Math.Max(bottom, node.Y + node.TextY + node.Text.Bottom);
			}

			Add(boxes, names, kind, name, (left, top, right - left, bottom - top));
		}

		if (document.DiagramTitle is { Length: > 0 } title && Key(Decode(title)) is { Length: > 0 } wanted)
		{
			// The texts in the SVG's order: the nodes' before the title's, except the LR axis, which draws no text.
			var texts = nodes.Select(n => (Key(string.Concat(n.Text.Lines)), Box: (n.X + n.TextX + n.Text.Left, n.Y + n.TextY + n.Text.Top, n.Text.Right - n.Text.Left, n.Text.Bottom - n.Text.Top), n.Text.IsEmpty)).ToList();
			if (layout.Title is { } drawn)
			{
				texts.Add((Key(drawn.Text), (drawn.Left, drawn.Top, drawn.Right - drawn.Left, drawn.Bottom - drawn.Top), false));
			}

			foreach (var (key, box, empty) in texts)
			{
				if (key == wanted)
				{
					if (!empty)
					{
						Add(boxes, names, "title", Decode(title), box);
					}

					break;
				}
			}
		}

		foreach (var section in document.Sections)
		{
			Node("section", Decode(section.Text), section.Text);
		}

		foreach (var period in document.Periods.Concat(document.Sections.SelectMany(s => s.Periods)))
		{
			Node("period", Decode(period.Text), period.Text);
			foreach (var e in period.Events)
			{
				Node("event", $"{Decode(period.Text)} / {Decode(e)}", e);
			}
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	private static void Add(List<string> boxes, Dictionary<string, int> names, string kind, string name, (double X, double Y, double Width, double Height) box)
	{
		var key = kind + "\t" + Norm(name);
		var n = names.GetValueOrDefault(key) + 1;
		names[key] = n;
		boxes.Add(StmFactsProvider.Box(kind, n > 1 ? $"{Norm(name)} #{n}" : Norm(name), box.X, box.Y, box.Width, box.Height));
	}

	/// <summary>The extractor's <c>key</c>: the letters and digits of the text, lower-cased.</summary>
	private static string Key(string text) => string.Concat(Norm(text).ToLowerInvariant().Where(char.IsLetterOrDigit));

	/// <summary>The extractor's <c>norm</c>: each run of white space one space, and the ends trimmed.</summary>
	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
