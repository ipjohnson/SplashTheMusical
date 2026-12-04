using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Agentflow;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddAgentflowFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is AgentflowDocument agentflow)
		{
			AgentflowFacts.Add(facts, agentflow);
		}
	}
}
