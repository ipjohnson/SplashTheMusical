using System.Xml.Linq;
using SplashTheMusical.Diagrams.GraphQL;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.GraphQL;

/// <summary>The cases of <c>corpus/graphql</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class GraphQLCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	public static IEnumerable<string> Cases() => GraphQLCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachLevelDrawsInEveryLookAndBothOutputsInItsFrame(string name)
	{
		var document = GraphQLCorpus.Stm.Parse(GraphQLCorpus.Source(name));
		var focuses = new List<string>();
		Walk(LevelTrail.Top(GraphQLLevels.Build((GraphQLDocument)document)), focuses, new HashSet<Level>(ReferenceEqualityComparer.Instance));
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
					var svg = XDocument.Parse(SvgDocuments.Checked(GraphQLCorpus.Stm.RenderSvg(document, options)));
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
	public void EachCaseReadsAndWritesBackToTheSameTextAndDrawing(string name)
	{
		var source = GraphQLCorpus.Source(name);
		GraphQLCorpus.Stm.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Any().Should().Be(name == "split.graphql", $"{string.Join('\n', diagnostics)}");
		diagnostics.Where(d => d.Severity != DiagnosticSeverity.Warning).Should().BeEmpty();

		var written = GraphQLCorpus.Stm.Write(document!);

		written[written.IndexOf("graphql\n", StringComparison.Ordinal)..].Should().Be(source[source.IndexOf("graphql\n", StringComparison.Ordinal)..]);
		GraphQLCorpus.Stm.RenderSvg(GraphQLCorpus.Stm.Parse(written)).Should().Be(GraphQLCorpus.Stm.RenderSvg(document!));
	}

	[VerifyTest]
	public void TheConfigBlockOfTheTypeSetsTheLevelAndItsFrame()
	{
		var source = "---\nconfig:\n  graphql:\n    focus: Query > order\n    width: 800\n    rows: 1\n---\n" + GraphQLCorpus.Source("shop.graphql");

		var svg = XDocument.Parse(SvgDocuments.Checked(GraphQLCorpus.Stm.RenderSvg(source)));

		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 800 360");
		Texts(svg, "stm-level-crumb").Should().Equal(["Schema", "Query", "order"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–1 of 2"]);
	}

	[VerifyTest]
	public void StepsDrillAndAutoToursTheLevels()
	{
		var drilled = NotNull(GraphQLCorpus.Stm.Parse(GraphQLCorpus.Source("drill.txt")).Animation);
		var toured = NotNull(GraphQLCorpus.Stm.Parse("---\nanimation: auto\n---\n" + GraphQLCorpus.Source("shop.graphql")).Animation);

		drilled.Problems.Should().BeEmpty($"{string.Join('\n', drilled.Problems)}");
		drilled.Steps.Should().HaveCount(5);
		toured.Problems.Should().BeEmpty($"{string.Join('\n', toured.Problems)}");
		toured.Tracks.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void ASchemaThatNestsDeeperThanTheLimitIsRefused()
	{
		var strict = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxRecursionDepth = 5 } }, [SchemaModules.GraphQL]);
		var source = "graphql\ntype Query { a: " + new string('[', 9) + "Int" + new string(']', 9) + " }";

		Throws<MermaidResourceLimitException>(() => strict.Parse(source)).LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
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
