namespace SplashTheMusical.Tests.Looks;

public static partial class LookCases
{
	/// <summary>
	/// A YAML data document whose top level has a map, a list, a scalar of each kind, a long string and an alias with its
	/// badge, so a look colours each part of a level.
	/// </summary>
	public const string Data =
		"yaml\nserver: &server\n  host: 0.0.0.0\n  port: 8080\nfeatures: [search, export]\ntls: false\nretention: ~\n"
		+ "banner: Welcome to the plans service, where every change is saved as you type.\nbackup: *server\n";

	static partial void AddData(List<(string Name, string Source)> cases) => cases.Add(("data", Data));
}
