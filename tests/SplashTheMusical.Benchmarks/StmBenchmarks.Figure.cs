using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Benchmarks;

public partial class StmBenchmarks
{
	/// <summary>The folder under <c>corpus</c> of the figures of the benchmark set.</summary>
	public const string FigureFolder = "benchmarks";

	private static readonly RenderOptions FigureAttributeOutput = new() { Output = SvgOutput.Attributes };

	/// <summary>
	/// A small and a large figure with a main path, <c>corpus/benchmarks/figure-small.figure</c> and
	/// <c>figure-large.figure</c>, and the stages of <see cref="Stages"/> a mockup has, drawn with
	/// <see cref="Mermaid.Default"/>.
	/// </summary>
	static partial void AddFigure(List<BenchmarkCase> cases, List<StmStage> stages)
	{
		foreach (var size in (string[])["small", "large"])
		{
			var name = FigureFolder + "/figure-" + size;
			var source = File.ReadAllText(Repository.Resolve("corpus/" + name + ".figure"));
			cases.Add(new BenchmarkCase("figure", size, name, source) { Extension = ".figure" });
		}

		var types = new HashSet<string>(StringComparer.Ordinal) { "figure" };
		var mermaid = Mermaid.Default;
		stages.AddRange(
		[
			new("parse", types, source => source, source => mermaid.Parse((string)source)),
			new("layout", types, source => PrepareLayout(mermaid, source), layout => ((Func<DiagramLayout>)layout)()),
			new("render", types, source => source, source => mermaid.RenderSvg((string)source)),
			new("render-attributes", types, source => source, source => mermaid.RenderSvg((string)source, FigureAttributeOutput)),
			new("write", types, source => mermaid.Parse(source), document => mermaid.Write((MermaidDocument)document)),
		]);
	}
}
