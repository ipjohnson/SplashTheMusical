namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddAgentflow(Dictionary<string, string> sources) => sources.Add("agentflow", "agentflow-beta TB\n  flow f\n    a --> b\n  end\n");
}
