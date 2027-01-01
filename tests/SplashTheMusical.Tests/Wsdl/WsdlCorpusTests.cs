using System.Xml.Linq;
using SplashTheMusical.Diagrams.Wsdl;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Wsdl;

/// <summary>The cases of <c>corpus/wsdl</c>, which mermaid.js has no type for, drawn and written by STM alone.</summary>
public class WsdlCorpusTests
{
	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	public static IEnumerable<string> Cases() => WsdlCorpus.Cases();

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachLevelDrawsInEveryLookAndBothOutputsInItsFrame(string name)
	{
		var document = WsdlCorpus.Stm.Parse(WsdlCorpus.Source(name));
		var focuses = new List<string>();
		Walk(LevelTrail.Top(WsdlLevels.Build((WsdlDocument)document)), focuses, new HashSet<Level>(ReferenceEqualityComparer.Instance));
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
					var svg = XDocument.Parse(SvgDocuments.Checked(WsdlCorpus.Stm.RenderSvg(document, options)));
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
		var source = WsdlCorpus.Source(name);
		WsdlCorpus.Stm.TryParse(source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Should().BeEmpty($"{string.Join('\n', diagnostics)}");

		var written = WsdlCorpus.Stm.Write(document!);

		written[written.IndexOf("wsdl\n", StringComparison.Ordinal)..].Should().Be(source[source.IndexOf("wsdl\n", StringComparison.Ordinal)..]);
		WsdlCorpus.Stm.RenderSvg(WsdlCorpus.Stm.Parse(written)).Should().Be(WsdlCorpus.Stm.RenderSvg(document!));
	}

	[VerifyTest]
	public void TheConfigBlockOfTheTypeSetsTheLevelAndItsFrame()
	{
		var source = "---\nconfig:\n  wsdl:\n    focus: OrderService > OrdersPort\n    width: 800\n    rows: 1\n---\n" + WsdlCorpus.Source("orders.wsdl");

		var svg = XDocument.Parse(SvgDocuments.Checked(WsdlCorpus.Stm.RenderSvg(source)));

		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 800 360");
		Texts(svg, "stm-level-crumb").Should().Equal(["Orders", "OrderService", "OrdersPort"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–1 of 4"]);
	}

	[VerifyTest]
	public void StepsDrillAndAutoToursTheLevels()
	{
		var drilled = NotNull(WsdlCorpus.Stm.Parse(WsdlCorpus.Source("drill.txt")).Animation);
		var toured = NotNull(WsdlCorpus.Stm.Parse("---\nanimation: auto\n---\n" + WsdlCorpus.Source("orders.wsdl")).Animation);

		drilled.Problems.Should().BeEmpty($"{string.Join('\n', drilled.Problems)}");
		drilled.Steps.Should().HaveCount(6);
		toured.Problems.Should().BeEmpty($"{string.Join('\n', toured.Problems)}");
		toured.Tracks.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void ADocumentOverALimitIsRefused()
	{
		var limits = ResourceLimits.Default with { RenderDeadline = null };
		var source = WsdlCorpus.Source("orders.wsdl");
		Mermaid Strict(ResourceLimits strict) => new(new MermaidOptions { Limits = strict }, [SchemaModules.Wsdl]);

		Throws<MermaidResourceLimitException>(() => Strict(limits with { MaxRecursionDepth = 5 }).Parse(source)).LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
		Throws<MermaidResourceLimitException>(() => Strict(limits with { MaxInputLength = 500 }).Parse(source)).LimitName.Should().Be(nameof(ResourceLimits.MaxInputLength));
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
