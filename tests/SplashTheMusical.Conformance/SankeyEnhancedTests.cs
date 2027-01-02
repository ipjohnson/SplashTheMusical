using System.Collections.Concurrent;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The enhanced layout of a sankey draws every case of corpus/sankey that mermaid.js draws, in both outputs and in every
/// look. No name touches another one or a bar, and no flow goes behind the bar of a node it does not end at.
/// </summary>
public class SankeyEnhancedTests
{
	[VerifyTest]
	public void EveryCaseDrawsInEveryLookWithNamesThatTouchNothing()
	{
		var looks = new List<(IDiagramLook Look, string Background)> { (EnhancedSankeyLook.Instance, "#ffffff") };
		looks.AddRange(StmLook.All.Select(l => ((IDiagramLook)new EnhancedSankeyLook("enhanced-" + l.Name, l), l.Background)));
		var hosts = looks.ConvertAll(l => (Host: new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited, Look = l.Look.Name }, looks: [l.Look]), l.Look.Name, l.Background));
		var problems = new ConcurrentQueue<string>();
		var drawn = 0;
		Parallel.ForEach(CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("sankey/", StringComparison.Ordinal)), name =>
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			if (new StmSvgs.StylesheetOutput().Facts(source).Svg is null)
			{
				return;
			}

			Interlocked.Increment(ref drawn);

			// The background of a theme that the source names is not the look's.
			var hasTheme = source.Contains("theme", StringComparison.Ordinal);
			var showValues = !source.Split('\n').Any(line => line.Trim() == "showValues: false") && !source.Contains("showValues\": false", StringComparison.Ordinal);
			foreach (var (host, look, background) in hosts)
			{
				var document = (SankeyDocument)host.Parse(source)!;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					var picture = new SankeyPicture(host.RenderSvg(document, new RenderOptions { Output = output }), hasTheme ? null : background);
					foreach (var problem in picture.Problems().Concat(picture.SourceProblems(document, showValues)))
					{
						problems.Enqueue($"{name} in {look}, {output}: {problem}");
					}
				}
			}
		});

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Order(StringComparer.Ordinal).Take(60))}");
		drawn.Should().BeGreaterThan(0);
	}
}
