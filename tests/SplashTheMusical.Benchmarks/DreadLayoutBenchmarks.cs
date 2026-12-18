using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// DeathRattleDazzle alone, <see cref="DreadLayout.Run"/>, on the inputs a render with <c>layout: dread</c> gives it for
/// the flowcharts of the benchmark set, with new buffers and with a <see cref="DreadScratch"/> that the layouts before
/// used, as a render with a pooled scratch runs it. No budget holds these rows.
/// </summary>
public class DreadLayoutBenchmarks
{
	private IReadOnlyList<DreadInput> _inputs = [];
	private DreadScratch? _scratch;
	private DreadOptions _options = null!;

	/// <summary>The case id, such as <c>flowchart-small</c>.</summary>
	[ParamsSource(nameof(Cases))]
	public string Case { get; set; } = "";

	public static IEnumerable<string> Cases() => DreadGraphs.Cases();

	[Params(false, true)]
	public bool Reused { get; set; }

	[GlobalSetup]
	public void Setup()
	{
		_inputs = DreadGraphs.Inputs(BenchmarkSet.Find(Case).Source);
		_options = new DreadOptions();
		_scratch = Reused ? new DreadScratch() : null;
	}

	[Benchmark(Description = "layout")]
	public object Layout() => DreadGraphs.Layout(_inputs, _scratch ?? new DreadScratch(), _options);

	/// <summary>Runs the benchmarks and writes the result file.</summary>
	public static void Write(string path, IReadOnlyList<string> jobs)
	{
		var summary = Runs.Execute<DreadLayoutBenchmarks>(jobs);
		var text = new StringBuilder();
		text.Append("""
			# DeathRattleDazzle layout benchmark results

			The time and allocation of `DreadLayout.Run` on the inputs a render with `layout: dread` gives it for the
			flowcharts of the benchmark set, every layout of the render. `Scratch` is `none` for a layout with new buffers and
			`reused` for one with a `DreadScratch` the layouts before it used, as a render with a pooled scratch runs it. `ns`
			is the mean time per case and `Bytes` the bytes allocated per case. Written by `mise run bench-dread`. No budget
			holds these rows.


			""");
		text.Append("| Property | Value |\n|---|---|\n");
		foreach (var (name, value) in Runs.Properties(summary, jobs))
		{
			text.Append("| ").Append(name).Append(" | ").Append(value).Append(" |\n");
		}

		text.Append("\n## Results\n\n| Job | Case | Nodes | Edges | Scratch | ns | Bytes |\n|---|---|---:|---:|---|---:|---:|\n");
		var rows = Runs.Results(summary)
			.Select(r => (Job: r.Benchmark.Job.Id, Case: (string)r.Benchmark.Parameters["Case"], Reused: (bool)r.Benchmark.Parameters["Reused"], r.Nanoseconds, r.Bytes))
			.OrderBy(r => r.Job, StringComparer.Ordinal)
			.ThenBy(r => r.Case, StringComparer.Ordinal)
			.ThenBy(r => r.Reused);
		foreach (var (job, id, reused, nanoseconds, bytes) in rows)
		{
			var inputs = DreadGraphs.Inputs(BenchmarkSet.Find(id).Source);
			text.Append(CultureInfo.InvariantCulture,
				$"| {job} | {id} | {inputs.Sum(i => i.NodeCount)} | {inputs.Sum(i => i.EdgeCount)} | {(reused ? "reused" : "none")} | {nanoseconds:F0} | {bytes} |\n");
		}

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, text.ToString());
	}
}
