using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SplashTheMusical.Layout.Sugiyama;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The <c>render</c> stage of <see cref="StmBenchmarks"/> on the benchmark set's flowcharts, laid out by the built-in
/// engine, <c>elk</c>, and by the layout <c>sugiyama</c> of SplashTheMusical.Layout.Sugiyama. No budget holds these rows.
/// </summary>
public class SugiyamaBenchmarks
{
	public static readonly string[] Layouts = ["elk", SugiyamaLayoutEngine.LayoutName];

	private static readonly Mermaid Sugiyama = new(
		new MermaidOptions
		{
			Look = MermaidJsLook.Default.Name,
			SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString(SugiyamaLayoutEngine.LayoutName) }),
			LockedKeys = ["layout"],
		},
		layoutEngines: [new SugiyamaLayoutEngine()]);

	private Mermaid _mermaid = null!;
	private string _source = "";

	/// <summary><c>case/layout</c>, such as <c>flowchart-small/sugiyama</c>.</summary>
	[ParamsSource(nameof(Parameters))]
	public string Row { get; set; } = "";

	public static IEnumerable<string> Parameters() =>
		from c in BenchmarkSet.Selected()
		where c.Type == "flowchart"
		from layout in Layouts
		select c.Id + "/" + layout;

	[GlobalSetup]
	public void Setup()
	{
		var slash = Row.IndexOf('/', StringComparison.Ordinal);
		_source = BenchmarkSet.Find(Row[..slash]).Source;
		_mermaid = Row[(slash + 1)..] == "elk" ? StmBenchmarks.Stm : Sugiyama;
	}

	[Benchmark(Description = "render")]
	public string Render() => _mermaid.RenderSvg(_source);

	/// <summary>Runs the benchmarks and writes the result file.</summary>
	public static void Write(string path, IReadOnlyList<string> jobs)
	{
		var summary = Runs.Execute<SugiyamaBenchmarks>(jobs);
		var rows = Runs.Results(summary)
			.Select(r => (Job: r.Benchmark.Job.Id, Parts: ((string)r.Benchmark.Parameters["Row"]).Split('/'), r.Nanoseconds, r.Bytes))
			.Select(r => (r.Job, Case: r.Parts[0], Layout: r.Parts[1], r.Nanoseconds, r.Bytes))
			.ToList();
		var text = new StringBuilder();
		text.Append("""
			# The layout sugiyama

			The `render` stage of `mise run bench`, from the source to the SVG, on the flowcharts of the benchmark set, laid
			out by the built-in engine, `elk`, and by `sugiyama`. `ns` is the mean time per call and `Bytes` the bytes
			allocated per call. Written by `dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- sugiyama`.
			No budget holds these rows.


			""");
		text.Append("| Property | Value |\n|---|---|\n");
		foreach (var (name, value) in Runs.Properties(summary, jobs))
		{
			text.Append("| ").Append(name).Append(" | ").Append(value).Append(" |\n");
		}

		text.Append("\n| Job | Case | elk ns | sugiyama ns | Time ratio | elk Bytes | sugiyama Bytes | Bytes ratio |\n|---|---|---:|---:|---:|---:|---:|---:|\n");
		foreach (var row in rows.Where(r => r.Layout == SugiyamaLayoutEngine.LayoutName).OrderBy(r => r.Job, StringComparer.Ordinal))
		{
			var elk = rows.Single(r => r.Job == row.Job && r.Case == row.Case && r.Layout == "elk");
			text.Append(CultureInfo.InvariantCulture,
				$"| {row.Job} | {row.Case} | {elk.Nanoseconds:F0} | {row.Nanoseconds:F0} | {row.Nanoseconds / elk.Nanoseconds:F2} | {elk.Bytes} | {row.Bytes} | {(double)row.Bytes / elk.Bytes:F2} |\n");
		}

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, text.ToString());
	}
}
