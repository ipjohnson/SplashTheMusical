using BenchmarkDotNet.Attributes;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Benchmarks.Tests;

/// <summary>A whole render, from the source to the SVG, in the default look and in the look <c>mermaid</c>.</summary>
public class EnhancedBenchmarks
{
	// A gantt chart draws the time it is given, so a run on another day would draw another chart.
	private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

	private static readonly RenderOptions InDefaultLook = new() { Now = Now };

	private static readonly RenderOptions InMermaidLook = new() { Now = Now, Look = MermaidJsLook.Default.Name };

	private string _source = "";

	public static IEnumerable<string> Cases() => EnhancedBudget.Cases().Select(c => c.Id);

	[ParamsSource(nameof(Cases))]
	public string Case { get; set; } = "";

	[GlobalSetup]
	public void Setup() => _source = BenchmarkSet.Find(Case).Source;

	[Benchmark]
	public string Enhanced() => Mermaid.Default.RenderSvg(_source, InDefaultLook);

	[Benchmark(Baseline = true)]
	public string Classic() => Mermaid.Default.RenderSvg(_source, InMermaidLook);
}
