using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Tests.Parsing;

public class PreambleParserTests
{
	[VerifyTest]
	public void ReadsTheFrontMatterAndTheDirectives()
	{
		const string source = """
			---
			title: Sales
			displayMode: compact
			config:
			  theme: dark
			  flowchart:
			    curve: basis
			---
			%% a comment
			%%{init: {"look": "neo"}}%%
			flowchart TD
			  A --> B %%{wrap}%%
			""";
		var (document, bodyStart, diagnostics) = Parse(source);

		diagnostics.Should().BeEmpty();
		document.Title.Should().Be("Sales");
		document.DisplayMode.Should().Be("compact");
		ValueJson.Write(document.FrontMatterConfig!).Should().Be("""{"theme":"dark","flowchart":{"curve":"basis"}}""");
		document.Directives.Select(d => d.Type).Should().Equal(["init", "wrap"]);
		source[bodyStart..].Should().StartWith("flowchart TD");
	}

	[VerifyTest]
	public void WithoutAPreambleTheBodyStartsAtTheFirstStatement()
	{
		var (document, bodyStart, _) = Parse("\n  \n%% note\npie\n");
		document.Title.Should().BeNull();
		document.Directives.Should().BeEmpty();
		bodyStart.Should().Be("\n  \n%% note\n".Length);
	}

	[VerifyTest]
	[Row("title: 42", "42")]
	[Row("title: 1e21", "1e+21")]
	[Row("title: true", "true")]
	[Row("title: [a, null, 2]", "a,,2")]
	[Row("title: {a: 1}", "[object Object]")]
	[Row("title: ''", null)]
	[Row("title: 0", null)]
	[Row("title: false", null)]
	[Row("title: null", null)]
	public void TheTitleIsTheStringFormOfATruthyValue(string yaml, string? title) =>
		Parse($"---\n{yaml}\n---\npie\n").Document.Title.Should().Be(title);

	[VerifyTest]
	public void AnIndentedFenceTakesItsIndentOffTheBody()
	{
		var (document, bodyStart, _) = Parse("  ---\n  title: Indented\n  ---\npie\n");
		document.Title.Should().Be("Indented");
		bodyStart.Should().Be("  ---\n  title: Indented\n  ---\n".Length);
	}

	[VerifyTest]
	[Row("---\ntitle: A\n---")]
	[Row("--- x\ntitle: A\n---\npie")]
	[Row("---\n---\npie")]
	[Row("pie\n---\ntitle: A\n---\n")]
	public void WithoutAClosingFenceOnItsOwnLineThereIsNoFrontMatter(string source) =>
		Parse(source).Document.Title.Should().BeNull();

	[VerifyTest]
	public void TheOpeningLineBreakIsTheLastBeforeTheLastClosingFence()
	{
		var (document, _, _) = Parse("---\r\n\r\ntitle: CRLF\r\n---\r\npie\r\n");
		document.Title.Should().Be("CRLF");
	}

	[VerifyTest]
	public void AFrontMatterThatIsNotAMappingIsIgnored()
	{
		var (document, _, diagnostics) = Parse("---\n- a\n---\npie\n");
		document.Title.Should().BeNull();
		diagnostics.Should().BeEmpty();
	}

	[VerifyTest]
	[Row("---\nconfig: dark\n---\npie\n", 2, 9, 4)]
	[Row("---\ntitle: A\nconfig: 'a b'\n---\npie\n", 3, 9, 5)]
	[Row("  ---\n  config: dark\n  ---\npie\n", 2, 11, 4)]
	public void AConfigThatIsNotAMappingIsIgnoredWithAWarningOnItsValue(string source, int line, int column, int length)
	{
		var (document, _, diagnostics) = Parse(source);
		document.FrontMatterConfig.Should().BeNull();
		var warning = diagnostics.Should().ContainSingle().Which;
		warning.Severity.Should().Be(DiagnosticSeverity.Warning);
		(warning.Line, warning.Column, warning.Length).Should().Be((line, column, length));
	}

	[VerifyTest]
	public void InvalidYamlIsAnError()
	{
		var document = new TestDocument();
		var diagnostics = new List<MermaidDiagnostic>();
		PreambleParser.TryParse("---\ntitle: [a\n---\npie\n", document, diagnostics, ResourceLimits.Default, out _).Should().BeFalse();
		var error = diagnostics.Should().ContainSingle().Which;
		error.Severity.Should().Be(DiagnosticSeverity.Error);
		error.Line.Should().BeGreaterThanOrEqualTo(2);
	}

	[VerifyTest]
	public void ARefusedFrontMatterValueIsAnErrorOverTheValue()
	{
		var document = new TestDocument();
		var diagnostics = new List<MermaidDiagnostic>();
		PreambleParser.TryParse("---\ntitle: \"a \\q\"\n---\npie\n", document, diagnostics, ResourceLimits.Default, out _).Should().BeFalse();
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "Unknown escape sequence '\\q'.", 2, 8) { Length = 6 }]);
	}

	[VerifyTest]
	public void AnInvalidDirectiveIsKeptWithAWarningOverTheDirective()
	{
		const string directive = "%%{init: {theme: dark}}%%";
		var (document, _, diagnostics) = Parse($"pie\n  {directive}\n");
		document.Directives.Should().Equal([new MermaidDirective("init", null) { InvalidArguments = "{theme: dark}" }]);
		var warning = diagnostics.Should().ContainSingle().Which;
		warning.Severity.Should().Be(DiagnosticSeverity.Warning);
		(warning.Line, warning.Column, warning.Length).Should().Be((2, 3, directive.Length));
	}

	[VerifyTest]
	public void APercentBraceWithoutATypeStartsTheBody()
	{
		var (document, bodyStart, _) = Parse("%%{}%%\npie\n");
		document.Directives.Should().BeEmpty();
		bodyStart.Should().Be(0);
	}

	[VerifyTest]
	public void ConfigMergesTheFrontMatterTheDisplayModeAndTheInitDirectives()
	{
		var (document, _, _) = Parse("""
			---
			displayMode: compact
			config:
			  theme: dark
			  gantt:
			    barHeight: 20
			---
			%%{init: {"theme": "forest", "config": {"curve": "basis"}}}%%
			%%{wrap}%%
			flowchart TD
			""");
		ValueJson.Write(PreambleConfig.Resolve(document, "flowchart-v2")).Should().Be(
			"""{"theme":"forest","gantt":{"barHeight":20,"displayMode":"compact"},"flowchart":{"curve":"basis"},"wrap":true}""");
	}

	[VerifyTest]
	public void OneInvalidInitDropsEveryInit()
	{
		var (document, _, _) = Parse("%%{init: {\"theme\": \"dark\"}}%%\n%%{init: {bad}}%%\npie\n");
		ValueJson.Write(PreambleConfig.Resolve(document, "pie")).Should().Be("{}");
	}

	[VerifyTest]
	public void SeveralInitsAreMergedTwoLevelsDeep()
	{
		var (document, _, _) = Parse("""
			%%{init: {"theme": "dark", "flowchart": {"curve": "basis", "a": {"b": 1}}}}%%
			%%{initialize: {"theme": "forest", "flowchart": {"padding": 8, "a": {"c": 2}}}}%%
			pie
			""");
		ValueJson.Write(PreambleConfig.Resolve(document, "pie")).Should().Be(
			"""{"theme":"forest","flowchart":{"curve":"basis","a":{"b":1,"c":2},"padding":8}}""");
	}

	[VerifyTest]
	public void SeveralWrapDirectivesSetWrapToWhetherAnyIsWrap()
	{
		var (document, _, _) = Parse("%%{nowrap}%%\n%%{nowrap}%%\npie\n");
		ValueJson.Write(PreambleConfig.Resolve(document, "pie")).Should().Be("""{"wrap":false}""");
	}

	[VerifyTest]
	[Row("---\ntitle: Sales\n---\n")]
	[Row("---\ntitle: \"42\"\ndisplayMode: compact\n---\n")]
	[Row("---\ntitle: \"a: b # c\"\nconfig:\n  theme: dark\n  list:\n    - 1\n    - x: 1\n      y: [1, 2]\n    - [3, 4]\n    - {}\n  \"odd key\": null\n  inf: .inf\n  empty: []\n---\n")]
	[Row("%%{init: {\"title\": \"it\\u0027s 100%\", \"n\": 1e21}}%%\n%%{wrap}%%\n%%{init: word}%%\n%%{init: {bad}}%%\n")]
	[Row("---\ntitle: \"line\\nbreak\\ttab\"\n---\n")]
	public void AWrittenPreambleReadsBackTheSame(string preamble)
	{
		var (document, _, _) = Parse(preamble + "pie\n");
		var builder = new StringBuilder();
		PreambleWriter.Write(builder, document);
		var written = builder.ToString();

		var (again, bodyStart, diagnostics) = Parse(written);
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().BeEmpty();
		bodyStart.Should().Be(written.Length);
		again.Title.Should().Be(document.Title);
		again.DisplayMode.Should().Be(document.DisplayMode);
		again.FrontMatterConfig.Should().Be(document.FrontMatterConfig);
		again.Directives.Should().Equal(document.Directives);
	}

	[VerifyTest]
	public void TheWriterWritesOneCanonicalForm()
	{
		var document = new TestDocument
		{
			Title = "Sales: 2024",
			FrontMatterConfig = MermaidValue.FromEntries(new() { ["theme"] = MermaidValue.FromString("dark"), ["fontSize"] = MermaidValue.FromNumber(16) }),
			Directives = { new MermaidDirective("init", MermaidValue.FromEntries(new() { ["look"] = MermaidValue.FromString("it's") })), new MermaidDirective("wrap", null) },
		};
		var builder = new StringBuilder();
		PreambleWriter.Write(builder, document);
		builder.ToString().Should().Be("""
			---
			title: "Sales: 2024"
			config:
			  theme: dark
			  fontSize: 16
			---
			%%{init: {"look": "itQUOTEs"}}%%
			%%{wrap}%%

			""".Replace("\r\n", "\n", StringComparison.Ordinal).Replace("QUOTE", "\\" + "u0027", StringComparison.Ordinal));
	}

	private static (TestDocument Document, int BodyStart, List<MermaidDiagnostic> Diagnostics) Parse(string source)
	{
		var document = new TestDocument();
		var diagnostics = new List<MermaidDiagnostic>();
		PreambleParser.TryParse(source, document, diagnostics, ResourceLimits.Default, out var bodyStart).Should().BeTrue();
		return (document, bodyStart, diagnostics);
	}

	private sealed class TestDocument : MermaidDocument
	{
		public override string DiagramType => "";
	}
}
