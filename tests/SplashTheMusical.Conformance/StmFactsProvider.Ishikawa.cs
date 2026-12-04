using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Ishikawa;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddIshikawaFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is IshikawaDocument ishikawa)
		{
			IshikawaFacts.Add(facts, ishikawa, svg);
		}
	}
}
