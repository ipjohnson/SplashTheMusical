namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// InauguralSwim transpiles the layout project, the core and Sugiyama, and it refuses LINQ. Each of the three removes
/// the implicit <c>System.Linq</c> using, so a call of an extension of <c>Enumerable</c> does not compile in a source
/// that does not name the namespace. No source of the layout project or Sugiyama names it. Sources of the core still
/// name it until issue #815 removes the last of its LINQ.
/// </summary>
public class LayoutSubsetTests
{
	public static IEnumerable<string> Projects() =>
		["SplashTheMusical.Layout", "SplashTheMusical", "SplashTheMusical.Layout.Sugiyama"];

	public static IEnumerable<string> ProjectsWithoutLinq() =>
		["SplashTheMusical.Layout", "SplashTheMusical.Layout.Sugiyama"];

	[VerifyTest]
	[RowSource(nameof(Projects))]
	public void ProjectRemovesTheImplicitLinqUsing(string project)
	{
		var file = File.ReadAllText(Path.Combine(Source(), project, $"{project}.csproj"));

		file.Should().Contain("<Using Remove=\"System.Linq\" />");
	}

	[VerifyTest]
	[RowSource(nameof(ProjectsWithoutLinq))]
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
