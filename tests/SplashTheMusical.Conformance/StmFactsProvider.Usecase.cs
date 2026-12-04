using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddUsecaseFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is UsecaseDocument usecase)
		{
			UsecaseFacts.Add(facts, usecase);
		}
	}
}
