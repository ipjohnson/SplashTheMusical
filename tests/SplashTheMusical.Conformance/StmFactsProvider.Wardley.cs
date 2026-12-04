using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Wardley;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddWardleyFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is WardleyDocument wardley)
		{
			WardleyFacts.Add(facts, wardley, svg);
		}
	}
}
