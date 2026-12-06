namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>The flowchart of ipjohnson/SplashTheMusical#268, <c>corpus/flowchart/issue-268-edge-labels</c>.</summary>
	public const string Issue268 =
		"flowchart LR\n"
		+ "    F[\"stdout of one run\"] -->|\"Seek, ReadExactly\"| B[\"byte#91;#93;<br/>256 KB\"]\n"
		+ "    B -->|\"Encoding.UTF8.GetString\"| S[\"one string<br/>512 KB\"]\n"
		+ "    S -->|\"Split on newlines\"| L[\"a string per line<br/>about 512 KB\"]\n"
		+ "    L -->|\"Reverse, Parse\"| J[\"the result line<br/>JsonDocument\"]\n"
		+ "    J --> R[\"the reply text<br/>a few KB\"]\n"
		+ "    classDef dropped stroke-dasharray: 5 5\n"
		+ "    class B,S,L dropped\n";

	static partial void AddFlowchart(List<(string Name, string Source)> cases)
	{
		cases.Add(("flowchart-issue-268", Issue268));
		cases.Add(("flowchart-issue-268-dagre", Dagre + Issue268));
	}
}
