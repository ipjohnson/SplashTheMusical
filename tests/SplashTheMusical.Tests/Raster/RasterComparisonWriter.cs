using SplashTheMusical.Benchmarks;
using SplashTheMusical.Mockups;
using SplashTheMusical.Raster;

namespace SplashTheMusical.Tests.Raster;

/// <summary>
/// Writes the attribute output of a few corpus cases and mockups, with the PNG <see cref="RasterImage.Png"/> draws of each
/// at scale 1 in Liberation Sans, for mise run raster-package, which scores each PNG against Chromium's raster of the
/// same SVG. <c>STM_RASTER_PACKAGE_DIR</c> names the folder, and <c>STM_RASTER_CASES</c> may name other cases.
/// </summary>
public class RasterComparisonWriter
{
	private const string FolderVariable = "STM_RASTER_PACKAGE_DIR";

	private const string CasesVariable = "STM_RASTER_CASES";

	/// <summary>The cases of the comparison: a case of each common type, the gradient of sankey, the underline of kanban and two mockups.</summary>
	private static readonly string[] DefaultCases =
	[
		"flowchart/docs-flowchart-020",
		"sequence/docs-sequenceDiagram-010",
		"class/docs-classDiagram-005",
		"state/docs-stateDiagram-010",
		"er/docs-entityRelationshipDiagram-001",
		"pie/docs-pie-001",
		"gantt/docs-gantt-001",
		"mindmap/docs-mindmap-001",
		"git/docs-gitgraph-001",
		"sankey/docs-sankey-005",
		"kanban/docs-kanban-003",
		"mockup/preset-plans",
		"mockup/text",
	];

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheSvgsAndPngsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var named = Environment.GetEnvironmentVariable(CasesVariable) is { Length: > 0 } list
			? list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			: DefaultCases;
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		var options = new RasterOptions { Scale = 1, Fonts = RasterImageTests.LiberationSans() };
		foreach (var name in named)
		{
			var corpus = Path.Combine(Repository.Root(), "corpus", name);
			var source = File.ReadAllText(File.Exists(corpus + ".mmd") ? corpus + ".mmd" : corpus + ".mockup");
			var svg = Mockup.Default.RenderSvg(source, new RenderOptions { Output = SvgOutput.Attributes });
			var file = Path.Combine(folder, name);
			Directory.CreateDirectory(Path.GetDirectoryName(file)!);
			File.WriteAllText(file + ".svg", svg);
			File.WriteAllBytes(file + ".png", RasterImage.Png(svg, options));
		}

		Console.WriteLine($"wrote {named.Length} SVGs and PNGs to {folder}");
	}
}
