using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of an XY chart draws every case of corpus/xychart that mermaid.js draws, in both outputs and in every
/// look, with each bar and point at its value, in a colour that can be read, and no text cut or over something else.
/// </summary>
public class XyChartEnhancedTests
{
	[VerifyTest]
	public void EveryCaseDrawsInEveryLookWithItsTextsFreeAndItsValuesInPlace()
	{
		var looks = new List<(IDiagramLook Look, string Background)> { (EnhancedXyChartLook.Instance, "#ffffff") };
		looks.AddRange(StmLook.All.Select(l => ((IDiagramLook)new EnhancedXyChartLook("enhanced-" + l.Name, l), l.Background)));
		var hosts = looks.ConvertAll(l => (Host: new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = l.Look.Name }, looks: [l.Look]), l.Look.Name, l.Background));
		var mermaidLook = new StmSvgs.StylesheetOutput();
		var problems = new List<string>();
		var (drawn, bars) = (0, 0);
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("xychart/", StringComparison.Ordinal)))
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (mermaidLook.Facts(source).Svg is null)
			{
				continue;
			}

			drawn++;
			foreach (var (host, look, background) in hosts)
			{
				var document = (XyChartDocument)host.Parse(source)!;

				// A theme that the source names takes the place of the look's own, with its background.
				var page = source.Contains("theme: dark", StringComparison.Ordinal) ? "#333333"
					: source.Contains("theme: ", StringComparison.Ordinal) || source.Contains("'theme'", StringComparison.Ordinal) ? "#ffffff" : background;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var picture = new XyChartPicture(host.RenderSvg(document, new RenderOptions { Output = output }), page);
					var orientation = source.Contains("chartOrientation: horizontal", StringComparison.Ordinal) || source.Contains("\"chartOrientation\": \"horizontal\"", StringComparison.Ordinal) ? "horizontal" : null;
					problems.AddRange(picture.Problems().Concat(picture.ValueProblems(XyChartDb.From(document, orientation))).Select(p => $"{name} in {look}, {output}: {p}"));
					bars += picture.Bars.Count;
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Take(60))}");
		drawn.Should().BeGreaterThan(0);
		bars.Should().BeGreaterThan(0);
	}
}
