namespace SplashTheMusical.Tests.Site;

/// <summary>The levels a reader opens in the playground with a click, which <c>site/wasm/PlaygroundLevel.cs</c> holds.</summary>
public class PlaygroundLevelTests
{
	private static readonly RenderOptions Page = new() { SvgId = "page" };

	private readonly PlaygroundLevel _level = new();

	[VerifyTest]
	public void AClickOnATypeOfTheGraphQLExampleOpensItsLevelAndItsCrumbGoesBackUp()
	{
		var source = Example("graphql.mmd");

		var top = Draw(source);
		var order = Row(source, "", "Order");

		top.Should().Contain(">Mutation<");
		_level.Parts.Split(' ').Should().Contain(order);

		var opened = Draw(source, order);

		opened.Should().Be(Render(source, "Order"));
		opened.Should().Contain("The number on the receipt");

		Draw(source, "page-crumb-0").Should().Be(Render(source, ""));
	}

	[VerifyTest]
	public void AnotherThemeKeepsTheLevelAndAnotherSourceDrawsItsFirst()
	{
		var source = Example("graphql.mmd");
		Draw(source);
		var opened = Draw(source, Row(source, "", "Customer"));

		Draw(source).Should().Be(opened);

		var edited = source + "\nscalar Day\n";
		Draw(edited, Row(source, "Customer", "orders")).Should().Be(Render(edited, ""));
	}

	[VerifyTest]
	public void APartThatOpensNothingKeepsTheLevel()
	{
		var source = Example("graphql.mmd");
		var top = Draw(source);

		_level.Parts.Split(' ').Should().NotContain("page-crumb-0");
		Draw(source, "page-crumb-0").Should().Be(top);
		Draw(source, "no-such-part").Should().Be(top);
	}

	[VerifyTest]
	public void TheWayBackUpShowsThePageThatWasLeft()
	{
		const string Source = "---\nconfig:\n  graphql:\n    rows: 3\n---\ngraphql\ntype Query { a: Int }\ntype B { a: Int }\ntype C { a: Int }\ntype D { a: Int }\ntype E { a: Int }\n";
		Draw(Source);
		var second = Draw(Source, "page-page-next");
		second.Should().Contain(">D<");

		Draw(Source, Row(Source, "", "D"));

		Draw(Source, "page-crumb-0").Should().Be(second);
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelWarnsAgainUntilAClick()
	{
		const string Source = "---\nconfig:\n  graphql:\n    focus: Nobody\n---\ngraphql\ntype Query { a: Int }\n";

		Warnings(Source, "").Should().HaveCount(1);
		Warnings(Source, "").Should().HaveCount(1);
		Warnings(Source, "page-row-0").Should().BeEmpty();
	}

	[VerifyTest]
	public void AnAnimationAndADiagramWithoutLevelsHaveNoParts()
	{
		Draw(Example("graphql.mmd"));
		Draw(Example("asyncapi.mmd"));
		_level.Parts.Should().Be("");

		Draw("flowchart LR\n  A --> B\n", "page-row-0");
		_level.Parts.Should().Be("");
	}

	private static string Example(string file) =>
		File.ReadAllText(Path.Combine(SiteSamples.Repository(), "site/.vitepress/theme/examples", file));

	// The part of the row with that name in the level of a focus.
	private static string Row(string source, string focus, string name)
	{
		var level = NotNull(PlaygroundExampleTests.Stm.Level(PlaygroundExampleTests.Stm.Parse(source), Page with { Focus = focus }));
		return $"page-row-{level.Rows.ToList().FindIndex(r => r.Name == name)}";
	}

	private static string Render(string source, string focus) =>
		PlaygroundExampleTests.Stm.RenderSvg(source, Page with { Focus = focus });

	private string Draw(string source, string part = "", List<MermaidDiagnostic>? warnings = null)
	{
		var stm = PlaygroundExampleTests.Stm;
		var document = stm.Parse(source);
		var options = _level.Options(source, part, Page with { Diagnostics = warnings });
		var rendered = stm.Render(document, options);
		_level.Drawn(stm, document, options, rendered.IsAnimated);
		return rendered.Svg;
	}

	private List<MermaidDiagnostic> Warnings(string source, string part)
	{
		var warnings = new List<MermaidDiagnostic>();
		Draw(source, part, warnings);
		return warnings;
	}
}
