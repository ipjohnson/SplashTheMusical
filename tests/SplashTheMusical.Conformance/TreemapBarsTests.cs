using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// With <c>%% @view bars</c> every case of corpus/treemap that mermaid.js draws is drawn as bars, in both outputs and in every
/// look, with the largest first, each bar at its value, and no text cut or over something else.
/// </summary>
public class TreemapBarsTests
{
	[VerifyTest]
	public void EveryCaseDrawsAsBarsInEveryLook()
	{
		var looks = StmLook.All.Select(l => (l.Name, l.Background)).Prepend((StmDefaultLook.Instance.Name, "#ffffff")).ToList();
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var bars = 0;
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("treemap/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null)
			{
				continue;
			}

			var document = (TreemapDocument)host.Parse(source)!;
			document.DiagramAnnotations = [.. document.DiagramAnnotations, new MermaidAnnotation("view", "bars")];
			foreach (var (look, background) in looks)
			{
				// A theme that the source names takes the place of the look's own, with its background.
				var theme = host.ResolveStyles(document, new RenderOptions { Look = look }).Config.ThemeVariables?["background"]?.String ?? background;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var picture = new TreemapBarsPicture(host.RenderSvg(document, new RenderOptions { Look = look, Output = output }), theme);
					problems.AddRange(picture.Problems(document).Select(p => $"{name} in {look}, {output}: {p}"));
					bars += picture.Rows.Count;
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Take(60))}");
		bars.Should().BeGreaterThan(0);
	}
}
