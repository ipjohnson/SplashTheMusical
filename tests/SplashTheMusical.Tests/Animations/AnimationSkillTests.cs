using SplashTheMusical.Animations;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The agent skill the SplashTheMusical package ships, <c>skills/splashthemusical-animate/SKILL.md</c>: its examples
/// parse without a problem, and it names every preset and action the reader takes.
/// </summary>
public class AnimationSkillTests
{
	private const string Name = "splashthemusical-animate";

	[VerifyTest]
	public void EveryExampleParsesWithoutAProblem()
	{
		var examples = Examples(Skill());

		examples.Should().NotBeEmpty();
		var problems = examples.SelectMany(e => Problems(e.Source).Select(p => $"the example at line {e.Line}: {p}")).ToList();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AnExampleWithAMistakeHasAProblem()
	{
		var example = Examples(Skill()).First(e => e.Source.Contains("hang: API 1", StringComparison.Ordinal));

		Problems(example.Source.Replace("hang: API 1", "hang: API 9", StringComparison.Ordinal)).Should().NotBeEmpty();
		Problems(example.Source.Replace("fail: { API 1: timeout }", "fail: { API 1: timeout", StringComparison.Ordinal)).Should().NotBeEmpty();
	}

	[VerifyTest]
	public void ItNamesEveryPresetAndAction()
	{
		var skill = Skill();

		var missing = AnimationReader.Presets.Concat(AnimationReader.ActionNames)
			.Where(name => !skill.Contains($"\n| `{name}` |", StringComparison.Ordinal))
			.ToList();
		missing.Should().BeEmpty($"each preset and action has a row of a table of SKILL.md, which lacks {string.Join(", ", missing)}");
	}

	[VerifyTest]
	public void ItsFrontMatterNamesItsFolderAndSaysWhenToUseIt()
	{
		var skill = Skill();

		skill.Should().StartWith($"---\nname: {Name}\ndescription: Animate ");
	}

	private static string Skill()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return File.ReadAllText(Path.Combine(folder, "src", "SplashTheMusical", "skills", Name, "SKILL.md")).ReplaceLineEndings("\n");
			}
		}

		throw new InvalidOperationException("The tests run outside the repository.");
	}

	/// <summary>Each <c>```mermaid</c> block of the skill, with the line of its opening fence.</summary>
	private static List<(int Line, string Source)> Examples(string skill)
	{
		var examples = new List<(int, string)>();
		var lines = skill.Split('\n');
		for (var i = 0; i < lines.Length; i++)
		{
			if (lines[i] != "```mermaid")
			{
				continue;
			}

			var end = Array.IndexOf(lines, "```", i + 1);
			end.Should().BeGreaterThan(i, $"the example at line {i + 1} is closed");
			examples.Add((i + 1, string.Join('\n', lines[(i + 1)..end]) + "\n"));
			i = end;
		}

		return examples;
	}

	/// <summary>What <c>stm animate --check</c> reports: the parse's diagnostics, a missing block and the block's problems.</summary>
	private static List<string> Problems(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			return [.. diagnostics.Select(d => d.ToString()), "it does not parse"];
		}

		List<string> problems = [.. diagnostics.Select(d => d.ToString())];
		if (document!.Animation is not { } animation)
		{
			problems.Add("it has no animation block");
			return problems;
		}

		problems.AddRange(animation.Problems.Select(p => $"{p.Line}:{p.Column}: {p.CodeName}: {p.Message}"));
		return problems;
	}
}
