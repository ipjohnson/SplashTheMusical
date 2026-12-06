namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>A git graph with a title, three branches, a merge, a cherry-pick, tags and every commit type.</summary>
	public const string Git =
		"---\ntitle: Release flow\n---\ngitGraph\n  commit id: \"init\"\n  commit id: \"setup\" tag: \"v0.1\"\n  branch develop\n  commit id: \"feature\"\n"
		+ "  commit id: \"fix\" type: REVERSE\n  branch hotfix\n  commit id: \"patch\" type: HIGHLIGHT\n  checkout main\n  merge develop id: \"release\" tag: \"v1.0\"\n"
		+ "  checkout hotfix\n  cherry-pick id: \"setup\"\n  checkout main\n  merge hotfix\n";

	static partial void AddGit(List<(string Name, string Source)> cases) => cases.Add(("git", Git));
}
