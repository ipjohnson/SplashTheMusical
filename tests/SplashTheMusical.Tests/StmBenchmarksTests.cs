using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

public class StmBenchmarksTests
{
	[VerifyTest]
	public void EveryStageRunsOnTheBenchmarkCasesOfItsTypes()
	{
		var cases = StmBenchmarks.Cases().ToList();
		cases.Should().Contain("flowchart-small/parse").And.Contain("flowchart-medium/layout").And.Contain("flowchart-large/render").And.Contain("flowchart-small/render-dread").And.Contain("flowchart-medium/render-dread").And.Contain("flowchart-large/render-dread").And.Contain("flowchart-large/write").And.Contain("flowchart-large/write-svg").And.Contain("flowchart-large/write-svg-attributes").And.Contain("sequence-large/write-svg-attributes").And.Contain("state-small/parse").And.Contain("state-medium/layout").And.Contain("state-large/render").And.Contain("state-large/write").And.Contain("class-small/parse").And.Contain("class-medium/layout").And.Contain("class-large/render").And.Contain("class-large/write").And.Contain("er-small/parse").And.Contain("er-medium/layout").And.Contain("er-large/render").And.Contain("er-large/write").And.Contain("zenuml-small/parse").And.Contain("zenuml-medium/layout").And.Contain("zenuml-large/render").And.Contain("zenuml-large/write").And.Contain("pie-small/parse").And.Contain("pie-medium/layout").And.Contain("pie-large/render").And.Contain("pie-large/render-attributes").And.Contain("pie-large/write").And.Contain("quadrant-chart-small/parse").And.Contain("quadrant-chart-medium/layout").And.Contain("quadrant-chart-large/render").And.Contain("quadrant-chart-large/render-attributes").And.Contain("quadrant-chart-large/write").And.Contain("xychart-small/parse").And.Contain("xychart-medium/layout").And.Contain("xychart-large/render").And.Contain("xychart-large/render-attributes").And.Contain("xychart-large/write").And.Contain("gantt-small/parse").And.Contain("gantt-medium/layout").And.Contain("gantt-large/render").And.Contain("gantt-large/render-attributes").And.Contain("gantt-large/write").And.Contain("sankey-small/parse").And.Contain("sankey-medium/layout").And.Contain("sankey-large/render").And.Contain("sankey-large/render-attributes").And.Contain("sankey-large/write");
		foreach (var id in cases)
		{
			var benchmark = new StmBenchmarks { Case = id };
			benchmark.Setup();
			benchmark.Run().Should().NotBeNull(id);
		}
	}

	[VerifyTest]
	public void TheDreadStageRunsOnTheFlowchartsAndLaysThemOutWithTheEngine()
	{
		var cases = StmBenchmarks.Cases().Where(c => c.EndsWith("/" + DreadRender.Stage, StringComparison.Ordinal)).ToHashSet();
		var dagre = new Mermaid(new MermaidOptions
		{
			SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["layout"] = MermaidValue.FromString("dagre") }),
			LockedKeys = DreadRender.Options.LockedKeys,
		});

		VerifyEquivalent(cases, new HashSet<string> { "flowchart-small/render-dread", "flowchart-medium/render-dread", "flowchart-large/render-dread" });
		foreach (var id in cases)
		{
			var source = BenchmarkSet.Find(id[..id.IndexOf('/', StringComparison.Ordinal)]).Source;
			var benchmark = new StmBenchmarks { Case = id };
			benchmark.Setup();

			DreadGraphs.Inputs(source).Should().NotBeEmpty(id);
			benchmark.Run().Should().Be(DreadRender.Mermaid.RenderSvg(source), id);
			benchmark.Run().Should().NotBe(dagre.RenderSvg(source), id);
			SplashTheMusical.Benchmarks.Paired.DreadPair.Mermaid.RenderSvg(source).Should().Be(DreadRender.Mermaid.RenderSvg(source), id);
		}

		SplashTheMusical.Benchmarks.Paired.DreadPair.Stage.Should().Be(DreadRender.Stage);
	}

	[VerifyTest]
	public void TheSvgWriteStagesWriteWhatRenderSvgWrites()
	{
		foreach (var c in BenchmarkSet.Selected().Where(c => StmBenchmarks.Measured.Contains(c.Type)))
		{
			foreach (var (stage, output) in new[] { ("write-svg", SvgOutput.Stylesheet), ("write-svg-attributes", SvgOutput.Attributes) })
			{
				var benchmark = new StmBenchmarks { Case = c.Id + "/" + stage };
				benchmark.Setup();
				var expected = System.Text.Encoding.UTF8.GetByteCount(Mermaid.Default.RenderSvg(c.Source, new RenderOptions { Output = output }));
				benchmark.Run().Should().Be(expected, benchmark.Case);
			}
		}
	}
}
