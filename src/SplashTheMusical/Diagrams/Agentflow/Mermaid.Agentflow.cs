using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Agentflow;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	static partial void AddAgentflow(List<IDiagramModule> modules) => modules.Add(AgentflowModule.Instance);
}
