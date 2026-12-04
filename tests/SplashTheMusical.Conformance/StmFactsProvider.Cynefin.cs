using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Cynefin;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddCynefinFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is CynefinDocument cynefin)
		{
			CynefinFacts.Add(facts, cynefin, svg);
		}
	}
}
