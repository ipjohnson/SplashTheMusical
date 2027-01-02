using System.Collections.Concurrent;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Diagrams;

namespace SplashTheMusical.Conformance;

/// <summary>
/// With <c>%% @view matrix</c> every case of corpus/flowchart with 60 nodes at most that STM draws is drawn as a matrix, in both
/// outputs, with each edge in its cell on its side of the diagonal, and no text cut or over something else. Each case is drawn in
/// the look <c>stm</c> and in one other, and every look gets its share of the cases.
/// </summary>
public class FlowchartMatrixTests
{
	[VerifyTest]
	public void EveryCaseDrawsAsAMatrix()
	{
		var looks = StmLook.All.Select(l => (l.Name, l.Background)).ToList();
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var problems = new ConcurrentBag<string>();
		var drawn = 0;
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.StartsWith("flowchart/", StringComparison.Ordinal)).ToList();
		Parallel.For(0, cases.Count, i =>
		{
			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, cases[i]);
			if (!host.TryParse(source, out var parsed, out _) || parsed is not FlowchartDocument { DiagramType: not "swimlane", Animation: null } document)
			{
				return;
			}

			document.DiagramAnnotations = [.. document.DiagramAnnotations.Where(a => a.Word is not ("view" or "look")), new MermaidAnnotation("view", "matrix")];
			if (FlowchartAnnotations.AsksForMatrix(document) is null)
			{
				return;
			}

			foreach (var (look, background) in new[] { (StmDefaultLook.Instance.Name, "#ffffff"), looks[i % looks.Count] })
			{
				// A theme that the source names takes the place of the look's own, with its background.
				var theme = host.ResolveStyles(document, new RenderOptions { Look = look }).Config.ThemeVariables?["background"]?.String ?? background;
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					try
					{
						var picture = new FlowchartMatrixPicture(host.RenderSvg(document, new RenderOptions { Look = look, Output = output }), theme);
						foreach (var problem in picture.Problems(document))
						{
							problems.Add($"{cases[i]} in {look}, {output}: {problem}");
						}

						_ = Interlocked.Increment(ref drawn);
					}
					catch (Exception e)
					{
						problems.Add($"{cases[i]} in {look}, {output}: {e.Message}");
					}
				}
			}
		});

		problems.Should().BeEmpty($"{problems.Count} problems in {drawn} pictures\n{string.Join('\n', problems.Order(StringComparer.Ordinal).Take(60))}");
		drawn.Should().BeGreaterThan(0);
	}
}
