namespace SplashTheMusical.Tests.Site;

/// <summary>
/// The playground's examples: the files of <c>site/.vitepress/theme/examples</c>, which
/// <c>playground-examples.js</c> loads into the editor.
/// </summary>
public class PlaygroundExampleTests
{
	private const string Folder = "site/.vitepress/theme/examples";
	private const string List = "site/.vitepress/theme/playground-examples.js";

	internal static readonly Mermaid Stm = new(
		new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } },
		modules: [Mockup.Module, .. SchemaModules.All]);

	public static IEnumerable<string> Files() =>
		Directory.EnumerateFiles(Path.Combine(SiteSamples.Repository(), Folder))
			.Where(f => Path.GetExtension(f) is ".mmd" or ".mockup")
			.Select(f => Path.GetFileName(f))
			.Order(StringComparer.Ordinal);

	[VerifyTest]
	[RowSource(nameof(Files))]
	public void TheExampleDrawsWithoutAProblem(string file)
	{
		var problems = Problems(File.ReadAllText(Path.Combine(SiteSamples.Repository(), Folder, file)));

		problems.Should().BeEmpty($"{Folder}/{file}:\n{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheListNamesEachFileOfTheFolderAndNoOther()
	{
		var listed = Listed(File.ReadAllText(Path.Combine(SiteSamples.Repository(), List))).Select(e => e.File).ToHashSet();

		VerifyEquivalent(listed, Files().Select(f => Path.GetFileNameWithoutExtension(f)).ToHashSet());
	}

	[VerifyTest]
	public void EachPresetExampleStartsWithACommentInItsFrontMatter()
	{
		var missing = Listed(File.ReadAllText(Path.Combine(SiteSamples.Repository(), List)))
			.Where(e => e.Preset)
			.Select(e => e.File)
			.Where(f => !File.ReadAllText(Path.Combine(SiteSamples.Repository(), Folder, f + ".mmd")).ReplaceLineEndings("\n").StartsWith("---\n# ", StringComparison.Ordinal))
			.ToList();

		missing.Should().BeEmpty($"{string.Join('\n', missing)}");
	}

	[VerifyTest]
	public void EachPresetRowHasExamples()
	{
		var presets = Listed(File.ReadAllText(Path.Combine(SiteSamples.Repository(), List))).Where(e => e.Preset).ToList();

		presets.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void AnUnknownPresetIsAProblem()
	{
		var problems = Problems("---\nanimation: trace\n---\nflowchart LR\n  A --> B\n");

		problems.Should().NotBeEmpty();
		problems[0].Should().Contain("STM-A005");
	}

	[VerifyTest]
	public void APresetWithNothingToPlayIsAProblem()
	{
		var problems = Problems("---\nanimation: point\n---\nflowchart LR\n  A --> B\n");

		problems.Should().NotBeEmpty();
		problems[0].Should().Contain("STM-A006");
	}

	[VerifyTest]
	public void ASourceThatDoesNotParseIsAProblem()
	{
		var problems = Problems("flowchart LR\n  A -->\n");

		problems.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void AnExampleWithoutAnimationHasNoProblem() => Problems("flowchart LR\n  A --> B\n").Should().BeEmpty();

	[VerifyTest]
	public void ListedReadsTheExamplesAndWhichArePresets()
	{
		const string Script = "export const examples = [\n\texample('Flowchart', 'flowchart'),\n]\nexport const presets = [\n\t{ examples: [example('Pie', 'point-pie')] },\n]\n";

		List<(string File, bool Preset)> expected = [("flowchart", false), ("point-pie", true)];

		VerifyEquivalent(Listed(Script), expected);
	}

	/// <summary>
	/// What STM reports for <paramref name="source"/>: its diagnostics, the problems of its animation block, the
	/// other warnings of its render, and an animation block that draws no animation.
	/// </summary>
	internal static List<string> Problems(string source)
	{
		var problems = new List<string>();
		if (!Stm.TryParse(source, out var document, out var diagnostics))
		{
			problems.AddRange(diagnostics.Select(d => d.ToString()));
			return problems;
		}

		problems.AddRange(diagnostics.Select(d => d.ToString()));
		problems.AddRange((document!.Animation?.Problems ?? []).Select(p => $"{p.Line}:{p.Column}: {p.CodeName}: {p.Message}"));
		var warnings = new List<MermaidDiagnostic>();
		var rendered = Stm.Render(document, new RenderOptions { Diagnostics = warnings });
		problems.AddRange(warnings.Where(d => d.Code?.StartsWith("STM-A", StringComparison.Ordinal) != true).Select(d => d.ToString()));
		if (document.FrontMatterAnimation is not null && !rendered.IsAnimated)
		{
			problems.Add("The animation block draws no animation.");
		}

		return problems;
	}

	/// <summary>
	/// The file of each <c>example(name, file)</c> call of <paramref name="script"/>, and whether it comes after
	/// <c>export const presets</c>.
	/// </summary>
	private static List<(string File, bool Preset)> Listed(string script)
	{
		const string Call = "example('";
		var presets = script.IndexOf("export const presets", StringComparison.Ordinal);
		var listed = new List<(string, bool)>();
		for (var at = script.IndexOf(Call, StringComparison.Ordinal); at >= 0; at = script.IndexOf(Call, at + 1, StringComparison.Ordinal))
		{
			var comma = script.IndexOf("', '", at, StringComparison.Ordinal);
			var end = script.IndexOf("')", comma, StringComparison.Ordinal);
			listed.Add((script[(comma + 4)..end], presets >= 0 && at > presets));
		}

		return listed;
	}
}
