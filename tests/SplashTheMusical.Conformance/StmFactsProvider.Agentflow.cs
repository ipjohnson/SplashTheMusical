using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;
using SplashTheMusical.Icons;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

public sealed partial class StmFactsProvider
{
	partial void AddAgentflowFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		if (document is AgentflowDocument agentflow)
		{
			AgentflowFacts.Add(facts, agentflow, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Unlimited);
			canvas = AgentflowFacts.Boxes(boxes, agentflow, AgentflowLayoutStep.Run(agentflow, context, _elk));
		}
	}
}
