namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// InauguralSwim transpiles the layout project and Common, and it refuses LINQ. Each project removes the implicit
/// <c>System.Linq</c> using, so a call of an extension of <c>Enumerable</c> does not compile, and no source names the
/// namespace to bring it back.
/// </summary>
public class LayoutSubsetTests
{
	public static IEnumerable<string> Projects() => ["SplashTheMusical.Layout", "SplashTheMusical.Common"];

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
