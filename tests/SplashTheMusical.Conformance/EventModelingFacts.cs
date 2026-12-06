using System.Text;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s eventmodeling extractor over <see cref="EventModelingState"/>: no title, because the db's
/// <c>getDiagramTitle</c> gives none even for a front matter title, each lane with its index and label and no namespace, which the db never stores, each frame with its
/// index, name, entity type as written, entity identifier, lane and inline data, and each relation by its frames'
/// names. The inline data is the db's, with mermaid.js's entity placeholders in it.
/// </summary>
internal static class EventModelingFacts
{
	public static void Add(List<string> facts, EventModelingDocument document, string svg)
	{
		var shown = new List<string>();
		var state = EventModelingState.Of(document);
		foreach (var lane in state.Lanes)
		{
			facts.Add(ConfigLines.Line("lane", Number(lane.Index), Decode(lane.Label)));
			shown.Add(Decode(lane.Label));
		}

		for (var i = 0; i < document.Frames.Count; i++)
		{
			var frame = document.Frames[i];
			facts.Add(ConfigLines.Line(
				"frame",
				Number(i),
				frame.Name,
				EventModelingLexer.Name(frame.EntityType),
				frame.EntityIdentifier,
				Number(state.BoxLanes[i]),
				frame.DataInline is { } inline ? Encode(inline) : ""));
			shown.Add(frame.EntityIdentifier);
		}

		foreach (var relation in state.Relations)
		{
			facts.Add(ConfigLines.Line("relation", document.Frames[relation.Source].Name, document.Frames[relation.Target].Name));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Number(int value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);

	/// <summary><c>encodeEntities</c>' <c>/#\w+;/g</c>: <c>#name;</c> becomes <c>ﬂ°name¶ß</c> and <c>#123;</c> becomes <c>ﬂ°°123¶ß</c>.</summary>
	private static string Encode(string text)
	{
		var encoded = new StringBuilder(text.Length);
		var at = 0;
		while (at < text.Length)
		{
			var end = at + 1;
			while (text[at] == '#' && end < text.Length && FlowchartText.IsWordChar(text[end]))
			{
				end++;
			}

			if (text[at] == '#' && end > at + 1 && end < text.Length && text[end] == ';')
			{
				var name = text.AsSpan(at + 1, end - at - 1);
				encoded.Append(name.ContainsAnyExceptInRange('0', '9') ? "ﬂ°" : "ﬂ°°").Append(name).Append("¶ß");
				at = end + 1;
				continue;
			}

			encoded.Append(text[at]);
			at++;
		}

		return encoded.ToString();
	}
}
