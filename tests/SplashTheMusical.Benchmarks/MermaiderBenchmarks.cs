using BenchmarkDotNet.Attributes;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The baseline: the Mermaider package on the benchmark set. Mermaider's public API parses, or parses, lays out and renders in one
/// call, so its stages are <c>parse</c> and <c>render</c>, and <c>render</c> includes the other two. Both run in
/// <see cref="LenientMermaider"/>'s lenient mode. <c>MermaidRenderer.Parse</c> handles only some types, so a case has a
/// <c>parse</c> row only when it succeeds.
/// </summary>
public class MermaiderBenchmarks
{
	private Func<string, object> _stage = null!;
	private string _source = "";

	/// <summary>
	/// Each stage Mermaider runs without an exception on a case it draws, as <see cref="MermaiderDrawing"/> decides, as
	/// <c>case/stage</c>. A case Mermaider does not draw has no row, so STM's rows of it are held only to their own numbers.
	/// A case it draws unlike STM has its <c>parse</c> row and no <c>render</c> row, as <see cref="MermaiderVerdict.HasRow"/>
	/// says, and <c>docs/benchmarks/own-budget.txt</c> holds STM's render of it.
	/// </summary>
	public static IEnumerable<string> Cases() =>
		from c in BenchmarkSet.Selected()
		let verdict = MermaiderDrawing.Judge(c.Source)
		from stage in new[] { "parse", "render" }
		where verdict.HasRow(stage) && BenchmarkSet.Measures(c.Id + "/" + stage) && Runs(stage, c.Source)
		select c.Id + "/" + stage;

	/// <summary>The case id and the stage, as <c>case/stage</c>.</summary>
	[ParamsSource(nameof(Cases))]
	public string Case { get; set; } = "";

	/// <summary>Whether a stage runs on a source without an exception.</summary>
	public static bool Runs(string stage, string source)
	{
		try
		{
			_ = Stage(stage)(source);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	[GlobalSetup]
	public void Setup()
	{
		var slash = Case.IndexOf('/', StringComparison.Ordinal);
		_stage = Stage(Case[(slash + 1)..]);
		_source = BenchmarkSet.Find(Case[..slash]).Source;
	}

	[Benchmark(Description = "stage")]
	public object Run() => _stage(_source);

	private static Func<string, object> Stage(string name) => name switch
	{
		"parse" => LenientMermaider.Parse,
		"render" => LenientMermaider.RenderSvg,
		_ => throw new ArgumentException($"Unknown stage {name}", nameof(name)),
	};
}
