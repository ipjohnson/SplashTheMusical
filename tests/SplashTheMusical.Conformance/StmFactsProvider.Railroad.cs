using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddRailroadFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is RailroadDocument railroad)
		{
			RailroadFacts.Add(facts, railroad, svg);
		}
	}
}
