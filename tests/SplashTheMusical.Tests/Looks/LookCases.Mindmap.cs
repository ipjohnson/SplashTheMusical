namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A mindmap with every node shape, a grandchild and a class.</summary>
	public const string Mindmap =
		"mindmap\n  root((Plan))\n    Design\n      Sketch\n    [Build]\n    :::done\n    (Test)\n    {{Ship}}\n    )Ideas(\n    ))Risks((\n";

	static partial void AddMindmap(List<(string Name, string Source)> cases) => cases.Add(("mindmap", Mindmap));
}
