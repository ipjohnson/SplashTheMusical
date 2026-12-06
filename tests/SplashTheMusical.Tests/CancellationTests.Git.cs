namespace SplashTheMusical.Tests;

public partial class CancellationTests
{
	static partial void AddGit(Dictionary<string, string> sources) =>
		sources.Add("gitGraph", "gitGraph\n  commit id: \"A\"\n  branch develop\n  commit\n  checkout main\n  merge develop tag: \"v1\"\n");
}
