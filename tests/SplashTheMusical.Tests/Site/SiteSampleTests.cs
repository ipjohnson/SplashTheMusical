namespace SplashTheMusical.Tests.Site;

public class SiteSampleTests
{
	private const string Page = "site/guide/sample.md";

	public static IEnumerable<SiteSample> Samples() => SiteSamples.All();

	[VerifyTest]
	[RowSource(nameof(Samples), DeterministicReplay = true)]
	public void TheSampleCompiles(SiteSample sample)
	{
		var problems = SiteSamples.Compile(sample);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheSiteHasCSharpSamples() => SiteSamples.All().Should().NotBeEmpty();

	[VerifyTest]
	public void ASampleWithAnErrorFailsWithItsPageLineAndMessage()
	{
		var sample = Single(SiteSamples.Read(Page, "# Sample\n\n```csharp\nvar mermaid = new Mermaid();\nstring svg = mermaid.RenderSvgg(source);\n```\n"));

		var problem = Single(SiteSamples.Compile(sample));

		problem.Should().StartWith($"{Page}:5: CS1061: ");
		problem.Should().Contain("RenderSvgg");
	}

	[VerifyTest]
	public void ASampleUsesThePreludesUsingsSourceAndServices()
	{
		var sample = Single(SiteSamples.Read(Page, "```csharp\nservices.AddSplashTheMusical();\nstring svg = Mermaid.Default.RenderSvg(source);\nvar lines = File.ReadAllLines(\"a\").Select(l => l.Length).ToList();\n```\n"));

		SiteSamples.Compile(sample).Should().BeEmpty();
	}

	[VerifyTest]
	public void AContinuedBlockSeesTheNamesOfTheBlocksBeforeIt()
	{
		const string Markdown = "```csharp\nusing SplashTheMusical.Looks;\n\nvar mermaid = new Mermaid();\n```\n\nText.\n\n```bash\nls\n```\n\n```csharp continues\nvar look = new ColorSchemeLook(\"brand\", new ColorScheme(\"#fff\", \"#000\"));\nstring svg = mermaid.RenderSvg(source);\n```\n";

		var sample = Single(SiteSamples.Read(Page, Markdown));

		sample.Blocks.Select(b => b.Line).ToList().Should().Equal([1, 13]);
		SiteSamples.Compile(sample).Should().BeEmpty();
	}

	[VerifyTest]
	public void AnErrorInAContinuedBlockNamesThatBlocksLine()
	{
		var sample = Single(SiteSamples.Read(Page, "```csharp\nvar mermaid = new Mermaid();\n```\n\n```csharp continues\n\nstring svg = mermaid.Draw(source);\n```\n"));

		Single(SiteSamples.Compile(sample)).Should().StartWith($"{Page}:7: CS1061: ");
	}

	[VerifyTest]
	public void AContinuedBlocksStatementsMayUseATypeOfABlockBeforeIt()
	{
		const string Markdown = "```csharp\nsealed class Greeter\n{\n\tpublic string Greet() => \"hi\";\n}\n```\n\n```csharp continues\nConsole.WriteLine(new Greeter().Greet());\n```\n";

		SiteSamples.Compile(Single(SiteSamples.Read(Page, Markdown))).Should().BeEmpty();
	}

	[VerifyTest]
	public void ABlockWithATypeBeforeItsStatementsFails()
	{
		var sample = Single(SiteSamples.Read(Page, "```csharp\nsealed class Greeter;\n\nvar greeter = new Greeter();\n```\n"));

		var problems = SiteSamples.Compile(sample);

		problems.Where(p => p.StartsWith($"{Page}:4: CS8803: ", StringComparison.Ordinal)).ToList().Should().NotBeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ASampleOfOnlyTypesCompilesAsALibrary()
	{
		var sample = Single(SiteSamples.Read(Page, "```cs\nsealed class Greeter;\n```\n"));

		SiteSamples.Compile(sample).Should().BeEmpty();
	}

	[VerifyTest]
	public void ASyntaxErrorNamesItsLine()
	{
		var sample = Single(SiteSamples.Read(Page, "Text.\n\n```csharp\nvar a = 1;\nvar b = ;\n```\n"));

		Single(SiteSamples.Compile(sample)).Should().StartWith($"{Page}:5: CS1525: ");
	}

	[VerifyTest]
	public void ANoCompileBlockIsSkippedAndAContinuedBlockJoinsTheSampleBeforeIt()
	{
		const string Markdown = "```csharp\nvar a = 1;\n```\n\n```csharp no-compile\nnot C# at all\n```\n\n```csharp continues\nvar b = a + 1;\n```\n";

		var sample = Single(SiteSamples.Read(Page, Markdown));

		sample.Blocks.Select(b => b.Line).ToList().Should().Equal([1, 9]);
		SiteSamples.Compile(sample).Should().BeEmpty();
	}

	[VerifyTest]
	public void AFenceInAListItemAndALongerFenceAreRead()
	{
		const string Markdown = "1. Render it:\n\n   ```csharp\n   var a = 1;\n   ```\n\n````csharp\nvar text = \"\"\"\n```\n\"\"\";\n````\n";

		var samples = SiteSamples.Read(Page, Markdown);

		samples.Select(s => s.Line).ToList().Should().Equal([3, 7]);
		samples[0].Blocks[0].Text.Should().Be("var a = 1;\n");
		samples.SelectMany(SiteSamples.Compile).Should().BeEmpty();
	}

	[VerifyTest]
	[Row("```csharp continue\nvar a = 1;\n```\n", "the word 'continue'")]
	[Row("```csharp:no-compile\nvar a = 1;\n```\n", "the word ':no-compile'")]
	[Row("```csharp continues no-compile\nvar a = 1;\n```\n", "both")]
	[Row("```csharp continues\nvar a = 1;\n```\n", "continues no C# block")]
	public void AFenceTheReaderCannotFollowIsAProblem(string markdown, string problem)
	{
		var sample = Single(SiteSamples.Read(Page, markdown));

		var found = Single(SiteSamples.Compile(sample));

		found.Should().StartWith($"{Page}:1: ");
		found.Should().Contain(problem);
	}

	[VerifyTest]
	public void TitlesHighlightsAndLineNumbersAreNoMarkers()
	{
		var samples = SiteSamples.Read(Page, "```csharp [Program.cs] {1}\nvar a = 1;\n```\n\n```csharp:line-numbers\nvar b = 1;\n```\n");

		samples.SelectMany(SiteSamples.Compile).Should().BeEmpty();
	}
}
