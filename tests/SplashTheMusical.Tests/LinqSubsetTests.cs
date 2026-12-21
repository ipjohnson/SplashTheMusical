namespace SplashTheMusical.Tests;

/// <summary>
/// InauguralSwim refuses LINQ, and it transpiles the layout project, the core, Sugiyama, the stm command of
/// SplashTheMusical.Commands and the viewer kernel. Each removes the implicit <c>System.Linq</c> using, and no source of
/// theirs names the namespace, so a call of an extension of <c>Enumerable</c> does not compile in them. The raster
/// package keeps the same rule, as the core does.
/// </summary>
public class LinqSubsetTests
{
	public static IEnumerable<string> Projects() =>
		["SplashTheMusical.Layout", "SplashTheMusical", "SplashTheMusical.Layout.Sugiyama", "SplashTheMusical.Raster",
			"SplashTheMusical.Commands", "SplashTheMusical.Viewer"];

	[VerifyTest]
	[RowSource(nameof(Projects))]
	public void ProjectRemovesTheImplicitLinqUsing(string project)
	{
		var file = File.ReadAllText(Path.Combine(Source(), project, $"{project}.csproj"));

		file.Should().Contain("<Using Remove=\"System.Linq\" />");
	}

	[VerifyTest]
	[RowSource(nameof(Projects))]
	public void NoSourceNamesSystemLinq(string project)
	{
		var folder = Path.Combine(Source(), project);
		var naming = new List<string>();
		foreach (var path in Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories))
		{
			var parts = Path.GetRelativePath(folder, path).Split(Path.DirectorySeparatorChar);
			if (Array.IndexOf(parts, "bin") < 0 && Array.IndexOf(parts, "obj") < 0
				&& File.ReadAllText(path).Contains("System.Linq", StringComparison.Ordinal))
			{
				naming.Add(Path.GetRelativePath(folder, path));
			}
		}

		naming.Should().BeEmpty($"{string.Join('\n', naming)}");
	}

	private static string Source()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return Path.Combine(folder, "src");
			}
		}

		throw new InvalidOperationException("The tests run outside the repository.");
	}
}
