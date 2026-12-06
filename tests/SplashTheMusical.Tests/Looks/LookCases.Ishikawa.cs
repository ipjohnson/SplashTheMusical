namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// Six causes with causes below them on both sides of the spine, a wrapped effect, a line break and an entity code.
	/// </summary>
	public const string Ishikawa =
		"ishikawa-beta\n  Late #quot;release#quot; of the product\n  People\n    Too few reviewers\n      Hiring freeze\n  Process\n"
		+ "    No release checklist\n  Tools\n    Flaky tests<br>in CI\n    Slow builds\n  Environment\n    Holiday season\n"
		+ "  Materials\n  Measurement\n    No burndown\n";

	static partial void AddIshikawa(List<(string Name, string Source)> cases) => cases.Add(("ishikawa", Ishikawa));
}
