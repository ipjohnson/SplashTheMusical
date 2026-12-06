using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Git;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddGitFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is GitDocument git)
		{
			GitFacts.Add(facts, git, svg);
		}
	}
}
