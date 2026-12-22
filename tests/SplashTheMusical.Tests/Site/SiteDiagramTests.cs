using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Site;

/// <summary>
/// The sources the site draws live with <c>&lt;stm-diagram&gt;</c>: the animation guide's examples in
/// <c>site/public/animation</c> and the home page's and the looks guide's in <c>site/.vitepress/theme/diagrams</c>.
/// </summary>
public class SiteDiagramTests
{
	private const string Animation = "site/public/animation";
	private const string Diagrams = "site/.vitepress/theme/diagrams";
	private const string Looks = "site/.vitepress/theme/looks.js";

	public static IEnumerable<string> Files() =>
		new[] { Animation, Diagrams }
			.SelectMany(folder => Directory.EnumerateFiles(Path.Combine(SiteSamples.Repository(), folder))
				.Where(f => Path.GetExtension(f) is ".mmd" or ".mockup")
				.Select(f => $"{folder}/{Path.GetFileName(f)}"))
			.Order(StringComparer.Ordinal);

	[VerifyTest]
	[RowSource(nameof(Files))]
	public void TheSourceDrawsWithoutAProblem(string file)
	{
		var problems = PlaygroundExampleTests.Problems(File.ReadAllText(Path.Combine(SiteSamples.Repository(), file)));

		problems.Should().BeEmpty($"{file}:\n{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EachAnimatedDiagramOfAPageIsAFileAndEachFileIsShown()
	{
		var site = Path.Combine(SiteSamples.Repository(), "site");
		var named = Directory.EnumerateFiles(site, "*.*", SearchOption.AllDirectories)
			.Where(f => Path.GetExtension(f) is ".md" or ".vue" && !f.Contains("node_modules", StringComparison.Ordinal))
			.SelectMany(f => Named(File.ReadAllText(f)))
			.ToHashSet();
		var files = Directory.EnumerateFiles(Path.Combine(SiteSamples.Repository(), Animation), "*.mmd")
			.Select(f => Path.GetFileNameWithoutExtension(f))
			.ToHashSet();

		VerifyEquivalent(named, files);
	}

	[VerifyTest]
	public void TheLooksListHoldsEachLookWithItsBackground()
	{
		var listed = Listed(File.ReadAllText(Path.Combine(SiteSamples.Repository(), Looks)));
		var expected = StmLook.All.Select(look => (look.Name, look.Background)).ToList();

		VerifyEquivalent(listed, expected);
	}

	[VerifyTest]
	public void NamedReadsTheNameOfEachAnimatedDiagram()
	{
		const string Page = "Text\n\n<AnimatedDiagram name=\"walk\" />\n\n<AnimatedDiagram name=\"build\" :autoplay=\"false\" />\n";

		VerifyEquivalent(Named(Page), new List<string> { "walk", "build" });
	}

	/// <summary>The name of each <c>&lt;AnimatedDiagram name="..."</c> of <paramref name="text"/>.</summary>
	private static List<string> Named(string text)
	{
		const string Tag = "<AnimatedDiagram name=\"";
		var names = new List<string>();
		for (var at = text.IndexOf(Tag, StringComparison.Ordinal); at >= 0; at = text.IndexOf(Tag, at + 1, StringComparison.Ordinal))
		{
			var start = at + Tag.Length;
			names.Add(text[start..text.IndexOf('"', start)]);
		}

		return names;
	}

	/// <summary>The name and background of each <c>{ name: '...', background: '...' }</c> of <paramref name="script"/>.</summary>
	private static List<(string Name, string Background)> Listed(string script)
	{
		const string Name = "{ name: '";
		const string Background = "background: '";
		var listed = new List<(string, string)>();
		for (var at = script.IndexOf(Name, StringComparison.Ordinal); at >= 0; at = script.IndexOf(Name, at + 1, StringComparison.Ordinal))
		{
			var name = at + Name.Length;
			var background = script.IndexOf(Background, name, StringComparison.Ordinal) + Background.Length;
			listed.Add((script[name..script.IndexOf('\'', name)], script[background..script.IndexOf('\'', background)]));
		}

		return listed;
	}
}
