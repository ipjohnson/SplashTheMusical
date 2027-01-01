using System.Xml.Linq;
using SplashTheMusical.Diagrams.JsonSchema;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.JsonSchema;

/// <summary>The cases of <c>corpus/jsonschema</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class JsonSchemaCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	public static IEnumerable<string> Cases() => JsonSchemaCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachLevelDrawsInEveryLookAndBothOutputsInItsFrame(string name)
	{
		Mermaid.Default.TryParse(JsonSchemaCorpus.Source(name), out var document, out _).Should().BeTrue();
		var focuses = new List<string>();
		Walk(LevelTrail.Top(JsonSchemaLevels.Build(NotNull(document as JsonSchemaDocument).Schema)), focuses, new HashSet<Level>(ReferenceEqualityComparer.Instance));
		focuses.Should().Contain("");
		var problems = new List<string>();
		foreach (var focus in focuses)
		{
			foreach (var look in Mermaid.CoreLooks)
			{
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var warnings = new List<MermaidDiagnostic>();
					var options = new RenderOptions { Focus = focus, Look = look.Name, Output = output, Diagnostics = warnings, Animation = AnimationOptions.Default with { Enabled = false } };
					var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(document!, options)));
					if ((string?)svg.Root!.Attribute("viewBox") != "0 0 640 360" || warnings.Count > 0 || !svg.Descendants(Ns + "g").Any(g => (string?)g.Attribute("class") == "stm-level"))
					{
						problems.Add($"{focus} in {look.Name}: {string.Join(' ', warnings)}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachCaseWritesBackToTheSameTextAndDrawing(string name)
	{
		var source = JsonSchemaCorpus.Source(name);
		var document = Mermaid.Default.Parse(source);

		var written = Mermaid.Default.Write(document);

		written.Should().Be(source);
		Mermaid.Default.RenderSvg(Mermaid.Default.Parse(written)).Should().Be(Mermaid.Default.RenderSvg(document));
	}

	[VerifyTest]
	public void TheConfigBlockOfTheTypeSetsTheLevelAndItsFrame()
	{
		var source = "---\nconfig:\n  jsonschema:\n    focus: address\n    width: 800\n    rows: 2\n---\n" + JsonSchemaCorpus.Source("user.schema.json");

		var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(source)));

		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 800 360");
		Texts(svg, "stm-level-crumb").Should().Equal(["User", "Address"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–2 of 4"]);
	}

	[VerifyTest]
	public void AFocusThatNamesNoLevelWarnsAndDrawsTheTop()
	{
		var warnings = new List<MermaidDiagnostic>();
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(JsonSchemaCorpus.Source("user.schema.json"), new RenderOptions { Focus = "address > planet", Diagnostics = warnings }));

		Single(warnings).Message.Should().Be("The focus 'address > planet' names no level, so the top level is shown. Address has no row 'planet'.");
		Texts(svg, "stm-level-title").Should().Equal(["User"]);
	}

	[VerifyTest]
	public void AStepDrillsToALevel()
	{
		var animation = Animate("steps:\n  - drill: address\n  - drill: ''", JsonSchemaCorpus.Source("user.schema.json"));

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Steps.Should().HaveCount(2);
		animation.Tracks.Should().NotBeEmpty();
	}

	[VerifyTest]
	[Row("jsonschema\n", "json")]
	[Row("jsonschema\nnot: ", "yaml")]
	public void ASchemaThatNestsDeeperThanTheLimitIsRefused(string head, string format)
	{
		var strict = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxRecursionDepth = 5 } });
		var source = head + string.Concat(Enumerable.Repeat("{\"not\": ", 9)) + "{}" + new string('}', 9);

		Throws<MermaidResourceLimitException>(() => strict.Parse(source)).LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth), format);
	}

	private static void Walk(LevelTrail trail, List<string> focuses, HashSet<Level> seen)
	{
		if (!seen.Add(trail.Level))
		{
			return;
		}

		focuses.Add(trail.Focus());
		foreach (var row in trail.Level.Rows)
		{
			if (trail.Drill(row) is { } down)
			{
				Walk(down, focuses, seen);
			}
		}
	}

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}
