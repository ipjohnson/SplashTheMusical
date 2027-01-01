using System.Xml.Linq;
using SplashTheMusical.Diagrams.Xsd;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Xsd;

/// <summary>The cases of <c>corpus/xsd</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class XsdCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	public static IEnumerable<string> Cases() => XsdCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachLevelDrawsInEveryLookAndBothOutputsInItsFrame(string name)
	{
		var document = XsdCorpus.Stm.Parse(XsdCorpus.Source(name));
		var focuses = new List<string>();
		Walk(LevelTrail.Top(XsdLevels.Build((XsdDocument)document)), focuses, new HashSet<Level>(ReferenceEqualityComparer.Instance));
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
					var svg = XDocument.Parse(SvgDocuments.Checked(XsdCorpus.Stm.RenderSvg(document, options)));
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
		var source = XsdCorpus.Source(name);
		XsdCorpus.Stm.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().BeEmpty($"{string.Join('\n', diagnostics)}");

		var written = XsdCorpus.Stm.Write(document!);

		written[written.IndexOf("xsd\n", StringComparison.Ordinal)..].Should().Be(source[source.IndexOf("xsd\n", StringComparison.Ordinal)..]);
		XsdCorpus.Stm.RenderSvg(XsdCorpus.Stm.Parse(written)).Should().Be(XsdCorpus.Stm.RenderSvg(document!));
	}

	[VerifyTest]
	public void TheConfigBlockOfTheTypeSetsTheLevelAndItsFrame()
	{
		var source = "---\nconfig:\n  xsd:\n    focus: Order > line\n    width: 800\n    rows: 1\n---\n" + XsdCorpus.Source("orders.xsd");

		var svg = XDocument.Parse(SvgDocuments.Checked(XsdCorpus.Stm.RenderSvg(source)));

		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 800 360");
		Texts(svg, "stm-level-crumb").Should().Equal(["Schema", "Order", "Line"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–1 of 3"]);
	}

	[VerifyTest]
	public void StepsDrillAndAutoToursTheLevels()
	{
		var drilled = NotNull(XsdCorpus.Stm.Parse(XsdCorpus.Source("drill.txt")).Animation);
		var toured = NotNull(XsdCorpus.Stm.Parse("---\nanimation: auto\n---\n" + XsdCorpus.Source("orders.xsd")).Animation);

		drilled.Problems.Should().BeEmpty($"{string.Join('\n', drilled.Problems)}");
		drilled.Steps.Should().HaveCount(5);
		toured.Problems.Should().BeEmpty($"{string.Join('\n', toured.Problems)}");
		toured.Tracks.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void ASchemaThatNestsDeeperThanTheLimitIsRefused()
	{
		var strict = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Default with { MaxRecursionDepth = 5 } }, [SchemaModules.Xsd]);
		var source = XsdText.Schema($"<xs:complexType name='A'>{string.Concat(Enumerable.Repeat("<xs:sequence>", 9))}{string.Concat(Enumerable.Repeat("</xs:sequence>", 9))}</xs:complexType>");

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
