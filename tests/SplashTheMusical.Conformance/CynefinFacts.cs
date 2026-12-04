using SplashTheMusical.Diagrams.Cynefin;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s Cynefin extractor over the document, as <c>cynefinDb.ts</c> holds it: the title when it is not
/// empty, each domain's items, where a later block of a domain replaces the earlier one's, and the transitions without
/// the ones from a domain to itself, with an empty label read as none. A text is what the extractor's <c>decode</c>
/// makes of the db's.
/// </summary>
internal static class CynefinFacts
{
	public static void Add(List<string> facts, CynefinDocument document, string svg)
	{
		var shown = new List<string>();
		if (document.DiagramTitle is { Length: > 0 } title)
		{
			facts.Add(ConfigLines.Line("title", Decode(title)));
			shown.Add(Decode(title));
		}

		var domains = new List<CynefinDomainBlock>();
		foreach (var block in document.Domains)
		{
			var at = domains.FindIndex(d => d.Domain == block.Domain);
			if (at < 0)
			{
				domains.Add(block);
			}
			else
			{
				domains[at] = block;
			}
		}

		foreach (var block in domains)
		{
			var name = CynefinLexer.Name(block.Domain);
			for (var i = 0; i < block.Items.Count; i++)
			{
				facts.Add(ConfigLines.Line("item", name, i.ToString(System.Globalization.CultureInfo.InvariantCulture), Decode(block.Items[i])));
				shown.Add(Decode(block.Items[i]));
			}
		}

		foreach (var transition in document.Transitions.Where(t => t.From != t.To))
		{
			var label = string.IsNullOrEmpty(transition.Label) ? "" : Decode(transition.Label);
			facts.Add(ConfigLines.Line("transition", CynefinLexer.Name(transition.From), CynefinLexer.Name(transition.To), label));
			shown.Add(label);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	private static string Decode(string text) => FlowchartLabels.HtmlTextOf(text);
}
