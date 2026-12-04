using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Journey;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddJourneyFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is JourneyDocument journey)
		{
			JourneyFacts.Add(facts, journey, svg);
		}
	}
}
