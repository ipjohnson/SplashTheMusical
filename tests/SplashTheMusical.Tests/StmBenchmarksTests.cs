using AwesomeAssertions;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

public class StmBenchmarksTests
{
	[Test]
	public void EveryStageRunsOnTheBenchmarkCasesOfItsTypes()
	{
		var cases = StmBenchmarks.Cases().ToList();
		cases.Should().Contain(["flowchart-small/parse", "flowchart-medium/layout", "flowchart-large/render", "flowchart-large/write", "flowchart-large/write-svg", "flowchart-large/write-svg-attributes", "sequence-large/write-svg-attributes", "state-small/parse", "state-medium/layout", "state-large/render", "state-large/write", "class-small/parse", "class-medium/layout", "class-large/render", "class-large/write", "er-small/parse", "er-medium/layout", "er-large/render", "er-large/write", "zenuml-small/parse", "zenuml-medium/layout", "zenuml-large/render", "zenuml-large/write", "pie-small/parse", "pie-medium/layout", "pie-large/render", "pie-large/render-attributes", "pie-large/write", "quadrant-chart-small/parse", "quadrant-chart-medium/layout", "quadrant-chart-large/render", "quadrant-chart-large/render-attributes", "quadrant-chart-large/write", "xychart-small/parse", "xychart-medium/layout", "xychart-large/render", "xychart-large/render-attributes", "xychart-large/write", "gantt-small/parse", "gantt-medium/layout", "gantt-large/render", "gantt-large/render-attributes", "gantt-large/write", "sankey-small/parse", "sankey-medium/layout", "sankey-large/render", "sankey-large/render-attributes", "sankey-large/write", "wardley-small/parse", "wardley-medium/layout", "wardley-large/render", "wardley-large/render-attributes", "wardley-large/write"]);
		foreach (var id in cases)
		{
			var benchmark = new StmBenchmarks { Case = id };
			benchmark.Setup();
			benchmark.Run().Should().NotBeNull(id);
		}
	}

	[Test]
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
