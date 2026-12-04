using CsCheck;

namespace SplashTheMusical.Tests.Generation;

public static partial class DocumentGenerators
{
	static partial void AddAgentflow(List<DocumentGenerator> all) => all.Add(new("agentflow", AgentflowGenerator.Document.Select(d => (MermaidDocument)d)));
}
