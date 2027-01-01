using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

// The mockup type is experimental.
#pragma warning disable STM0001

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
				var expected = System.Text.Encoding.UTF8.GetByteCount(Mermaid.Default.RenderSvg(c.Source, new RenderOptions { Look = "mermaid", Output = output }));
				benchmark.Run().Should().Be(expected, benchmark.Case);
			}
		}
	}

	[VerifyTest]
	[Row("mockup")]
	[Row("figure")]
	public void EveryStageRunsOnTheSmallAndTheLargeCaseOfATypeOfStmsOwnAndDrawsWhatMermaidDefaultDraws(string type)
	{
		var cases = StmBenchmarks.Cases().Where(c => c.StartsWith(type + "-", StringComparison.Ordinal)).ToHashSet();
		string[] stages = ["parse", "layout", "render", "render-attributes", "write"];

		VerifyEquivalent(cases, (from size in new[] { "small", "large" } from stage in stages select $"{type}-{size}/{stage}").ToHashSet());
		foreach (var id in cases)
		{
			var benchmark = new StmBenchmarks { Case = id };
			benchmark.Setup();
			benchmark.Run().Should().NotBeNull(id);
		}

		foreach (var c in StmBenchmarks.Own.Where(c => c.Type == type))
		{
			c.File.Should().Be($"corpus/benchmarks/{type}-{c.Size}.{type}");
			BenchmarkSet.Find(c.Id).Should().Be(c);
			var render = new StmBenchmarks { Case = c.Id + "/render" };
			render.Setup();
			render.Run().Should().Be(Mermaid.Default.RenderSvg(c.Source), c.Id);
			SplashTheMusical.Benchmarks.Paired.OwnTypePair.Mermaid.RenderSvg(c.Source).Should().Be(Mermaid.Default.RenderSvg(c.Source), c.Id);
			var attributes = new StmBenchmarks { Case = c.Id + "/render-attributes" };
			attributes.Setup();
			attributes.Run().Should().Be(Mermaid.Default.RenderSvg(c.Source, new RenderOptions { Output = SvgOutput.Attributes }), c.Id);
		}
	}

	/// <summary>
	/// The large mockup is 1,000 elements after every component and repeat has run, as docs/mockup.md's Cost section
	/// sets, and the small one a screen of about 140. Both draw built-in components with no warning, so a render measures
	/// the drawing and not the messages.
	/// </summary>
	[VerifyTest]
	[Row("mockup-small", 130, 150)]
	[Row("mockup-large", 1000, 1000)]
	public void TheMockupsDrawTheirElementsWithBuiltInComponentsAndNoWarning(string id, int least, int most)
	{
		var source = BenchmarkSet.Find(id).Source;
		Mermaid Limited(int elements) => new(new MermaidOptions { Limits = ResourceLimits.Default with { MaxElements = elements } }, modules: [Mockup.Module]);

		Throws<MermaidResourceLimitException>(() => Limited(least - 1).RenderSvg(source));
		Limited(most).RenderSvg(source).Should().StartWith("<svg");
		var diagnostics = new List<MermaidDiagnostic>();
		Mockup.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		source.Should().NotContain("components:");
		Mockup.Default.Parse(source).Should().NotBeNull();
	}

	/// <summary>
	/// A figure of the set has no problem and its render gives no warning, so a render measures the drawing and not the
	/// messages.
	/// </summary>
	[VerifyTest]
	[Row("figure-small")]
	[Row("figure-large")]
	public void TheFiguresDrawWithNoWarning(string id)
	{
		var source = BenchmarkSet.Find(id).Source;
		var diagnostics = new List<MermaidDiagnostic>();
		Mermaid.Default.TryParse(source, out _, out var problems).Should().BeTrue();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		Mermaid.Default.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics });
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
	}
}
