using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The look <c>stm</c>, which a host that names none gets, draws every type without an enhanced layout as the look
/// <c>mermaid</c> does. So are a treemap, whose bars only <c>%% @view bars</c> asks for, and a flowchart, whose matrix only
/// <c>%% @view matrix</c> does. An annotation is drawn in the look <c>stm</c> alone, so a case is drawn without its own. The
/// levels hold the look <c>mermaid</c> alone.
/// </summary>
public class DefaultLookTests
{
	/// <summary>The cases of each corpus folder that are drawn, spread over the folder.</summary>
	private const int CasesPerFolder = 12;

	[VerifyTest]
	public void ATypeThatIsNotEnhancedDrawsAsInTheLookMermaid()
	{
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var problems = new List<string>();
		var drawn = 0;
		foreach (var folder in CorpusCheck.Cases(CorpusCheck.CorpusRoot).GroupBy(name => name[..(name.IndexOf('/') + 1)]))
		{
			var cases = folder.ToArray();
			foreach (var name in cases.Where((_, i) => i % Math.Max(1, cases.Length / CasesPerFolder) == 0))
			{
				if (!host.TryParse(FramedDiagramTests.WithoutAnnotations(CorpusComparison.Source(CorpusCheck.CorpusRoot, name)), out var document, out _)
					|| (NotNull(document).DiagramType is not ("treemap" or "flowchart-v2" or "flowchart-elk") && StmDefaultLook.Instance.Options.Enhances(document!.DiagramType)))
				{
					continue;
				}

				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var options = new RenderOptions { Output = output, Now = GanttFacts.OracleDay };
					try
					{
						if (host.RenderSvg(document!, options) != host.RenderSvg(document!, options with { Look = StmFactsProvider.OracleLook }))
						{
							problems.Add($"{name} draws otherwise in {output}");
						}

						drawn++;
					}
					catch (Exception e) when (e is MermaidParseException or DiagramNotDrawnException)
					{
						// mermaid.js refuses the case too, or STM does not draw it.
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		drawn.Should().BeGreaterThan(0);
	}
}
