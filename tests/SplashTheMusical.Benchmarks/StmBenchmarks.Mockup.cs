using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Benchmarks;

// The mockup type is experimental.
#pragma warning disable STM0001

public partial class StmBenchmarks
{
	/// <summary>The folder under <c>corpus</c> of the mockups of the benchmark set.</summary>
	public const string MockupFolder = "benchmarks";

	/// <summary>The module of the one type of STM's own.</summary>
	private static IDiagramModule OwnModule => Mockup.Module;

	private static readonly RenderOptions MockupAttributeOutput = new() { Output = SvgOutput.Attributes };

	/// <summary>
	/// A small and a large mockup, <c>corpus/benchmarks/mockup-small.mockup</c> and <c>mockup-large.mockup</c>, both of
	/// the library <c>standard</c>, and the stages of <see cref="Stages"/> drawn with <see cref="Mockup.Default"/>, whose
	/// registry, <see cref="MockupRegistry.Default"/>, is built once in the process before the first measured call. A
	/// mockup has no <c>write-svg</c> stages, because the core's writing of a laid-out diagram they call is not the
	/// mockup's, which draws its canvas and its states itself.
	/// </summary>
	static partial void AddMockup(List<BenchmarkCase> cases, List<StmStage> stages)
	{
		foreach (var size in (string[])["small", "large"])
		{
			var name = MockupFolder + "/mockup-" + size;
			var source = File.ReadAllText(Repository.Resolve("corpus/" + name + ".mockup"));
			cases.Add(new BenchmarkCase("mockup", size, name, source) { Extension = ".mockup" });
		}

		var types = new HashSet<string>(StringComparer.Ordinal) { "mockup" };
		var mermaid = Mockup.Default;
		stages.AddRange(
		[
			new("parse", types, source => source, source => mermaid.Parse((string)source)),
			new("layout", types, source => PrepareLayout(mermaid, source), layout => ((Func<DiagramLayout>)layout)()),
			new("render", types, source => source, source => mermaid.RenderSvg((string)source)),
			new("render-attributes", types, source => source, source => mermaid.RenderSvg((string)source, MockupAttributeOutput)),
			new("write", types, source => mermaid.Parse(source), document => mermaid.Write((MermaidDocument)document)),
		]);
	}
}
