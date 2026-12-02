using Mermaider;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The characters of each benchmark case's SVG: STM's stylesheet output and attribute output with
/// <see cref="LookOptions.CompactOutput"/> off and on, beside Mermaider's SVG of the case.
/// </summary>
public static class SvgSizes
{
	private static readonly Mermaid Compact = new(new MermaidOptions { Look = CompactLookName }, looks: [new CompactOnly()]);

	private const string CompactLookName = "compact";

	public static int Print(TextWriter output)
	{
		output.WriteLine("| Case | Stylesheet | Compact | Saved | Attributes | Compact | Saved | Mermaider |");
		output.WriteLine("|---|---:|---:|---:|---:|---:|---:|---:|");
		foreach (var benchmark in BenchmarkSet.Selected())
		{
			if (!Mermaid.Default.TryParse(benchmark.Source, out var document, out _))
			{
				continue;
			}

			var stylesheet = Mermaid.Default.RenderSvg(document!).Length;
			var compact = Compact.RenderSvg(document!).Length;
			var attributes = Mermaid.Default.RenderSvg(document!, new RenderOptions { Output = SvgOutput.Attributes }).Length;
			var compactAttributes = Compact.RenderSvg(document!, new RenderOptions { Output = SvgOutput.Attributes }).Length;
			output.WriteLine($"| {benchmark.Id} | {stylesheet:N0} | {compact:N0} | {Saved(stylesheet, compact)} | {attributes:N0} | {compactAttributes:N0} | {Saved(attributes, compactAttributes)} | {Mermaider(benchmark.Source)} |");
		}

		return 0;
	}

	private static string Saved(int before, int after) => ((before - after) / (double)before).ToString("P1", System.Globalization.CultureInfo.InvariantCulture);

	private static string Mermaider(string source)
	{
		try
		{
			return MermaidRenderer.RenderSvg(source).Length.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
		}
		catch (Exception)
		{
			return "";
		}
	}

	private sealed class CompactOnly : IDiagramLook
	{
		public string Name => CompactLookName;

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options { get; } = new() { CompactOutput = true };
	}
}
