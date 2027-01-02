using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Tests.Upstream;

namespace SplashTheMusical.Tests.Figure;

/// <summary>
/// The agent skill the SplashTheMusical package ships, <c>skills/splashthemusical-figure/SKILL.md</c>: its examples have
/// no problem, and its first section gives the table of <c>docs/enhanced-diagrams.md</c> with what is built.
/// </summary>
public class FigureSkillTests
{
	private const string Name = "splashthemusical-figure";

	[VerifyTest]
	public void EveryExampleHasNoProblem()
	{
		var examples = Skill().Split("```figure\n").Skip(1).Select(part => part[..part.IndexOf("```", StringComparison.Ordinal)]).ToList();

		examples.Should().NotBeEmpty();
		foreach (var example in examples)
		{
			var problems = FigureReaderTests.Parse(example).Problems;
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		}
	}

	[VerifyTest]
	public void ItsFrontMatterNamesItsFolderAndSaysWhenToUseIt()
	{
		Skill().Should().StartWith($"---\nname: {Name}\ndescription: Pick the right picture ");
	}

	/// <summary>An agent picks the type before it reads how a figure is written, so the table is in the first section.</summary>
	[VerifyTest]
	public void ItsFirstSectionSendsEachQuestionToTheTypeTheDesignGivesIt()
	{
		var skill = Skill();
		var first = skill.IndexOf("\n## ", StringComparison.Ordinal);
		var section = skill[first..skill.IndexOf("\n## ", first + 1, StringComparison.Ordinal)];
		section.Should().StartWith("\n## When to write one, and when a Mermaid type\n");

		var written = Rows(section);
		var designed = Rows(Read("docs", "enhanced-diagrams.md"));

		written.Keys.Should().Equal(designed.Keys);
		written["When is each task done, by whom, and how late is it?"].Should().Be("`gantt`");
		written["Which states and transitions exist, with no usual way to point out?"].Should().Be("`stateDiagram-v2`");
		foreach (var (question, design) in designed)
		{
			// A row of an arrangement that is not built says what to write until it is.
			const string Until = "Until then ";
			var until = design.IndexOf(Until, StringComparison.Ordinal);
			var builds = until < 0 ? design : design[(until + Until.Length)..];
			foreach (var type in written[question].Split(" or "))
			{
				builds.Should().Contain(type, question);
			}

			// Lanes are read and not drawn yet, and so are the routes of a map, so their rows say what to write too.
			(until >= 0).Should().Be(FigureSyntax.UnbuiltWords.Append(FigureSyntax.Lane).Append(FigureSyntax.Map).Any(word => design.Contains($"[`{word}", StringComparison.Ordinal)), question);
		}
	}

	/// <summary>The third cell of each row of the first table that asks a question, by its question.</summary>
	private static Dictionary<string, string> Rows(string text)
	{
		var start = text.IndexOf("| The reader asks | Subjects | Write |\n", StringComparison.Ordinal);
		start.Should().BeGreaterThan(0);
		var table = text[start..text.IndexOf("\n\n", start, StringComparison.Ordinal)];
		return table.Split('\n').Skip(2).Select(row => row.Split(" | ")).ToDictionary(cells => cells[0].TrimStart('|', ' '), cells => cells[2].TrimEnd('|', ' '));
	}

	private static string Skill() => Read("src", "SplashTheMusical", "skills", Name, "SKILL.md");

	private static string Read(params string[] path) =>
		File.ReadAllText(Path.Combine([UpstreamFixture.Repository(), .. path])).ReplaceLineEndings("\n");
}
