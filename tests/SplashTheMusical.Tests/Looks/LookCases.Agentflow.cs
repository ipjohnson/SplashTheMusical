namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>An agentflow with a flow, a collapsed flow, labelled edges and every edge kind.</summary>
	public const string Agentflow =
		"agentflow-beta LR\n  flow review[\"Review\"]\n    check[\"Tests pass?\"]@{ shape: decision }\n    fix[\"Fix the build\"]@{ shape: task }\n  end\n"
		+ "  flow later[\"Later\"]\n    notes[\"Notes\"]\n  end\n  later@{ view: collapsed }\n"
		+ "  ship[\"Ship it\"]@{ shape: action }\n  logs[\"Build logs\"]@{ shape: refdoc }\n"
		+ "  check -- yes --> ship\n  check -- no --> fix\n  fix --x check\n  fix -.- logs\n  ship --> later\n";

	static partial void AddAgentflow(List<(string Name, string Source)> cases) => cases.Add(("agentflow", Agentflow));
}
