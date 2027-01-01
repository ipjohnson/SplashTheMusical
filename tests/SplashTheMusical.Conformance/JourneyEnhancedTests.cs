using SplashTheMusical.Diagrams.Journey;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of a user journey draws every case of corpus/user-journey that mermaid.js draws, in both outputs and
/// in every look, with each face at its score, a curve that stays between the scores it joins, each quote, fix, cell of a lane
/// and note at its own task, and no text or card cut or over something else.
/// </summary>
public class JourneyEnhancedTests
{
	[VerifyTest]
	public void EveryCaseDrawsInEveryLookWithItsTextsFreeAndItsScoresInPlace()
	{
		var looks = new List<(IDiagramLook Look, string Background)> { (EnhancedJourneyLook.Instance, "#ffffff") };
		looks.AddRange(StmLook.All.Select(l => ((IDiagramLook)new EnhancedJourneyLook("enhanced-" + l.Name, l), l.Background)));
		var hosts = looks.ConvertAll(l => (Host: new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = l.Look.Name }, looks: [l.Look]), l.Look.Name, l.Background));
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var (drawn, faces) = (0, 0);
		var panels = new HashSet<string>();
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("user-journey/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null)
			{
				continue;
			}

			drawn++;
			foreach (var (host, look, background) in hosts)
			{
				var document = (JourneyDocument)host.Parse(source)!;

				// A theme that the source names takes the place of the look's own, with its background.
				var page = source.Contains("'theme': 'dark'", StringComparison.Ordinal) || source.Contains("  theme: dark\n", StringComparison.Ordinal) || source.Contains("theme: redux-dark", StringComparison.Ordinal) ? "#333333"
					: source.Contains("'theme'", StringComparison.Ordinal) || source.Contains("  theme: ", StringComparison.Ordinal) ? "#ffffff" : background;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var picture = new JourneyPicture(host.RenderSvg(document, new RenderOptions { Output = output }), page);
					problems.AddRange(picture.Problems().Concat(picture.SourceProblems(document)).Select(p => $"{name} in {look}, {output}: {p}"));
					faces += picture.Faces.Count();
					panels.UnionWith(picture.Rows.SelectMany(r => r.Panels).Select(p => p.Name));
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Take(60))}");
		drawn.Should().BeGreaterThan(0);
		faces.Should().BeGreaterThan(0);
		VerifyEquivalent(panels, new HashSet<string> { "stm-journey-quote-card", "stm-journey-fix-card", "stm-journey-cell-box", "stm-journey-cell-empty" });
	}
}
