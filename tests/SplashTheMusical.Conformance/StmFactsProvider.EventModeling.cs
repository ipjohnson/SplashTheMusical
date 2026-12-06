using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.EventModeling;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddEventModelingFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is EventModelingDocument eventModeling)
		{
			EventModelingFacts.Add(facts, eventModeling, svg);
		}
	}
}
