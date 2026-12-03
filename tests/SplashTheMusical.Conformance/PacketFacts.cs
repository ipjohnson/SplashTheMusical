using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Packet;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s packet extractor over the document: the title when it is not empty, and the words of
/// <see cref="PacketData.Words"/> joined back into fields, where a piece joins the field before it when it has the same
/// label and starts at the bit after the field's end. Text is what the extractor's <c>decode</c> makes of the db's.
/// </summary>
internal static class PacketFacts
{
	public static void Add(List<string> facts, PacketDocument document, MermaidConfig config, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		var fields = new List<(double Start, double End, string Label)>();
		foreach (var piece in PacketData.Words(document, config.Packet.BitsPerRow ?? 32).SelectMany(w => w))
		{
			if (fields.Count > 0 && fields[^1] is var last && last.Label == piece.Label && last.End + 1 == piece.Start)
			{
				fields[^1] = last with { End = piece.End };
			}
			else
			{
				fields.Add((piece.Start, piece.End, piece.Label));
			}
		}

		foreach (var (start, end, label) in fields)
		{
			facts.Add(ConfigLines.Line("field", JsNumber.ToString(start), JsNumber.ToString(end), Decode(label)));
			shown.Add(Decode(label));
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
