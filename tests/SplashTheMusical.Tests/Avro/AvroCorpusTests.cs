using System.Xml.Linq;
using SplashTheMusical.Diagrams.Avro;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Avro;

/// <summary>The cases of <c>corpus/avro</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class AvroCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	public static IEnumerable<string> Cases() => AvroCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachLevelDrawsInEveryLookAndBothOutputsInItsFrame(string name)
	{
		var document = AvroCorpus.Stm.Parse(AvroCorpus.Source(name));
		var focuses = new List<string>();
		Walk(LevelTrail.Top(AvroLevels.Build((AvroDocument)document)), focuses, new HashSet<Level>(ReferenceEqualityComparer.Instance));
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
					var svg = XDocument.Parse(SvgDocuments.Checked(AvroCorpus.Stm.RenderSvg(document, options)));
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
	public void EachCaseReadsWithNoProblemAndWritesBackToTheSameTextAndDrawing(string name)
	{
		var source = AvroCorpus.Source(name);
		AvroCorpus.Stm.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");

		var written = AvroCorpus.Stm.Write(document!);

		written[written.IndexOf("avro\n", StringComparison.Ordinal)..].Should().Be(source[source.IndexOf("avro\n", StringComparison.Ordinal)..]);
		AvroCorpus.Stm.RenderSvg(AvroCorpus.Stm.Parse(written)).Should().Be(AvroCorpus.Stm.RenderSvg(document!));
	}

	[VerifyTest]
	public void TheConfigBlockOfTheTypeSetsTheLevelAndItsFrame()
	{
		var source = "---\nconfig:\n  avro:\n    focus: customer\n    width: 800\n    rows: 1\n---\n" + AvroCorpus.Source("order.avsc");

		var svg = XDocument.Parse(SvgDocuments.Checked(AvroCorpus.Stm.RenderSvg(source)));

		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 800 360");
		Texts(svg, "stm-level-crumb").Should().Equal(["Order", "Customer"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–1 of 2"]);
	}

	[VerifyTest]
	public void StepsDrillAndAutoToursTheLevels()
	{
		var drilled = NotNull(AvroCorpus.Stm.Parse(AvroCorpus.Source("drill.txt")).Animation);
		var toured = NotNull(AvroCorpus.Stm.Parse("---\nanimation: auto\n---\n" + AvroCorpus.Source("order.avsc")).Animation);

		drilled.Problems.Should().BeEmpty($"{string.Join('\n', drilled.Problems)}");
		drilled.Steps.Should().HaveCount(4);
		toured.Problems.Should().BeEmpty($"{string.Join('\n', toured.Problems)}");
		toured.Tracks.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void ASchemaThatNestsDeeperThanTheLimitIsRefused()
	{
		var strict = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxRecursionDepth = 5 } }, [SchemaModules.Avro]);
		var source = "avro\n" + string.Concat(Enumerable.Repeat("{\"type\": \"array\", \"items\": ", 9)) + "\"int\"" + new string('}', 9);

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
