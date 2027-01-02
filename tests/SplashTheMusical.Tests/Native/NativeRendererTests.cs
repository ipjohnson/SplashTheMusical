using System.Text;
using System.Text.Json;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Native;
using SplashTheMusical.Tests.Transpile.App;

namespace SplashTheMusical.Tests.Native;

/// <summary>What <c>stm_render</c> does behind its pointers. The Python package's tests call the published library.</summary>
public class NativeRendererTests
{
	private const string Flowchart = "flowchart TD\n  A[Start] --> B[End]\n";

	private const string Groups = "flowchart TD\n  subgraph one [One]\n    A --> B\n  end\n  B --> C\n";

	private const string Gantt = "gantt\n  dateFormat YYYY-MM-DD\n  Task :a, 2024-01-01, 30d\n";

	private const string Document = "json\n{\"a\":{\"b\":1},\"c\":{\"d\":2}}\n";

	[VerifyTest]
	public void DrawsWhatTheDefaultInstanceDraws()
	{
		var attributes = new RenderOptions { Output = SvgOutput.Attributes };
		foreach (var source in AppProbe.Sources())
		{
			Svg(source, "").Should().Be(Mermaid.Default.RenderSvg(source));
			Svg(source, """{"output":"attributes"}""").Should().Be(Mermaid.Default.RenderSvg(source, attributes));
		}
	}

	public static IEnumerable<(string Source, string Json, RenderOptions Options)> OptionRows() =>
	[
		(Flowchart, "{}", new()),
		(Flowchart, """{"svgId":"first"}""", new() { SvgId = "first" }),
		(Flowchart, """{"svgId":null}""", new()),
		(Flowchart, """{"output":"stylesheet"}""", new()),
		(Flowchart, """{"look":"mermaid"}""", new() { Look = "mermaid" }),
		(
			Flowchart,
			"""{"siteConfig":{"theme":"forest","flowchart":{"nodeSpacing":90,"htmlLabels":false}}}""",
			new()
			{
				SiteConfig = Map(
					("theme", MermaidValue.FromString("forest")),
					("flowchart", Map(("nodeSpacing", MermaidValue.FromNumber(90)), ("htmlLabels", MermaidValue.False)))),
			}),
		(
			"flowchart TD\n  A@{ img: \"https://example.com/a.png\", h: 40, w: 40 }\n",
			"""{"allowRemoteImages":true}""",
			new() { AllowRemoteImages = true }),
		(Groups, """{"collapsedGroups":["one"]}""", new() { CollapsedGroups = ["one"] }),
		(
			Document,
			"""{"openRows":["c"]}""",
			new() { OpenRows = ["c"] }),
		(
			Gantt,
			"""{"now":"2024-01-10T12:00:00+00:00"}""",
			new() { Now = new DateTimeOffset(2024, 1, 10, 12, 0, 0, TimeSpan.Zero) }),
	];

	[VerifyTest]
	[RowSource(nameof(OptionRows), DeterministicReplay = true)]
	public void AnOptionDrawsAsItsRenderOption(string source, string json, RenderOptions options) =>
		Svg(source, json).Should().Be(Mermaid.Default.RenderSvg(source, options));

	[VerifyTest]
	[Row("""{"svgId":"first"}""", Flowchart)]
	[Row("""{"look":"calm"}""", Flowchart)]
	[Row("""{"look":"mermaid"}""", Gantt)]
	[Row("""{"siteConfig":{"theme":"forest"},"look":"mermaid"}""", Flowchart)]
	[Row("""{"collapsedGroups":["one"]}""", Groups)]
	[Row("""{"openRows":[]}""", Document)]
	public void AnOptionChangesTheDrawing(string json, string source) =>
		Svg(source, json).Should().NotBe(Svg(source, ""));

	[VerifyTest]
	[Row("""{"colour":"red"}""", "There is no option 'colour'.")]
	[Row("""{"SvgId":"a"}""", "There is no option 'SvgId'.")]
	[Row("""{"svgId":1}""", "The option 'svgId' is not a string.")]
	[Row("""{"svgId":"1 a"}""", "The SVG id '1 a' is not a CSS identifier.")]
	[Row("""{"look":"none such"}""", "No look is named 'none such'.")]
	[Row("""{"output":"png"}""", "The option 'output' is not 'stylesheet' or 'attributes'.")]
	[Row("""{"siteConfig":[]}""", "The option 'siteConfig' is not an object.")]
	[Row("""{"allowRemoteImages":"yes"}""", "The option 'allowRemoteImages' is not true or false.")]
	[Row("""{"data":{"a":1}}""", "The option 'data' is not an object of strings.")]
	[Row("""{"collapsedGroups":"one"}""", "The option 'collapsedGroups' is not an array of strings.")]
	[Row("""{"openRows":[1]}""", "The option 'openRows' is not an array of strings.")]
	[Row("""{"levelPage":1.5}""", "The option 'levelPage' is not a whole number.")]
	[Row("""{"now":"2024-01-10T12:00:00"}""", "The option 'now' is not an ISO 8601 time with an offset.")]
	[Row("""{"now":"today"}""", "The option 'now' is not an ISO 8601 time with an offset.")]
	[Row("[]", "The options are not a JSON object.")]
	[Row("""{"svgId":"\ud800"}""", "The options hold a string that is not Unicode text.")]
	public void AWrongOptionIsNamed(string json, string message)
	{
		var outcome = Render(Flowchart, json);

		outcome.Status.Should().Be(RenderStatus.ArgumentError);
		Message(outcome).Should().Be(message);
		outcome.Svg.Length.Should().Be(0);
	}

	[VerifyTest]
	[Row("{")]
	[Row("""{"svgId":"a","svgId":"b"}""")]
	public void OptionsThatAreNotJsonAreRefused(string json)
	{
		var outcome = Render(Flowchart, json);

		outcome.Status.Should().Be(RenderStatus.ArgumentError);
		Message(outcome).Should().StartWith("The options are not JSON: ");
	}

	[VerifyTest]
	public void ABrokenSourceGivesItsPlace()
	{
		var outcome = Render("flowchart TD\n  A[Start --> B{\n", "");

		outcome.Status.Should().Be(RenderStatus.DiagramError);
		Message(outcome).Should().StartWith("2:");
		using var report = JsonDocument.Parse(outcome.Report);
		var first = report.RootElement.GetProperty("diagnostics")[0];
		first.GetProperty("severity").GetString().Should().Be("error");
		first.GetProperty("line").GetInt32().Should().Be(2);
		(first.GetProperty("column").GetInt32() > 1).Should().BeTrue();
	}

	[VerifyTest]
	[Row("")]
	[Row("no diagram")]
	public void ASourceOfNoTypeIsADiagramError(string source) =>
		Render(source, "").Status.Should().Be(RenderStatus.DiagramError);

	[VerifyTest]
	public void ASourcePastALimitIsADiagramError()
	{
		var outcome = Render("flowchart TD\n" + new string('x', 600 * 1024), "");

		outcome.Status.Should().Be(RenderStatus.DiagramError);
		Message(outcome).Should().Contain("MaxInputLength");
	}

	[VerifyTest]
	public void ASourceThatIsNotUtf8IsRefused()
	{
		var outcome = NativeRenderer.Render([.. "flowchart TD\n A["u8, 0xFF, .. "]"u8], []);

		outcome.Status.Should().Be(RenderStatus.ArgumentError);
		Message(outcome).Should().Be("The source is not UTF-8.");
	}

	[VerifyTest]
	public void ADrawnDiagramGivesItsWarnings()
	{
		var outcome = Render("%% @look nosuch\n" + Flowchart, "");

		outcome.Status.Should().Be(RenderStatus.Drawn);
		using var report = JsonDocument.Parse(outcome.Report);
		report.RootElement.TryGetProperty("message", out _).Should().BeFalse();
		report.RootElement.GetProperty("diagnostics")[0].GetProperty("severity").GetString().Should().Be("warning");
	}

	/// <summary><c>stm.h</c> is written by hand, so its numbers are held to the enum's.</summary>
	[VerifyTest]
	[Row("STM_DRAWN = 0", (int)RenderStatus.Drawn, 0)]
	[Row("STM_DIAGRAM_ERROR = 1", (int)RenderStatus.DiagramError, 1)]
	[Row("STM_ARGUMENT_ERROR = 2", (int)RenderStatus.ArgumentError, 2)]
	[Row("STM_INTERNAL_ERROR = 3", (int)RenderStatus.InternalError, 3)]
	public void TheHeaderGivesTheStatus(string line, int status, int number)
	{
		status.Should().Be(number);
		File.ReadAllText(Path.Combine(Repository.Root(), "bindings", "c", "stm.h")).Should().Contain(line);
	}

	private static MermaidValue Map(params (string Key, MermaidValue Value)[] entries)
	{
		var map = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, value) in entries)
		{
			map[key] = value;
		}

		return MermaidValue.FromEntries(map);
	}

	private static RenderOutcome Render(string source, string options) =>
		NativeRenderer.Render(Encoding.UTF8.GetBytes(source), Encoding.UTF8.GetBytes(options));

	private static string Svg(string source, string options)
	{
		var outcome = Render(source, options);
		outcome.Status.Should().Be(RenderStatus.Drawn, $"{Encoding.UTF8.GetString(outcome.Report.Span)}");
		return Encoding.UTF8.GetString(outcome.Svg.Span);
	}

	private static string Message(RenderOutcome outcome)
	{
		using var report = JsonDocument.Parse(outcome.Report);
		return report.RootElement.GetProperty("message").GetString()!;
	}
}
