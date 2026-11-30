using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The dagre port's whole layout of the <see cref="DagreGraphs.Flowchart"/> graphs, with new buffers and with a
/// <see cref="DagreScratch"/> that the layouts before used, as a render with a pooled scratch runs it.
/// </summary>
public class DagreBenchmarks
{
	private DagreInput _input = null!;
	private DagreScratch? _scratch;

	/// <summary>2 to 5 nodes is the size of most diagrams.</summary>
	[Params(2, 3, 4, 5, 10, 100, 1_000)]
	public int Nodes { get; set; }

	[Params(false, true)]
	public bool Reused { get; set; }

	[GlobalSetup]
	public void Setup()
	{
		_input = DagreGraphs.Flowchart(Nodes);
		_scratch = Reused ? new DagreScratch() : null;
	}

	[Benchmark(Description = "layout")]
	public object Layout() => DagreGraphs.Layout(_input, scratch: _scratch);

	/// <summary>Runs the benchmarks and writes the result file.</summary>
	public static void Write(string path, IReadOnlyList<string> jobs)
	{
		var summary = Runs.Execute<DagreBenchmarks>(jobs);
		var text = new StringBuilder();
		text.Append("""
			# Dagre benchmark results

			The time and allocation of the dagre port's whole layout, from `DagreLayout.BuildLayoutGraph` through
			`RunPositionPhases`, on the seeded flowchart-shaped graphs of `DagreGraphs.Flowchart` in
			`tests/SplashTheMusical.Benchmarks`. `Scratch` is `none` for a layout with new buffers and `reused` for one with
			a `DagreScratch` the layouts before it used, as a render with a pooled scratch runs it. `ns` is the mean time
			per layout and `Bytes` the bytes allocated per layout. Written by `mise run bench-dagre`.


			""");
		text.Append("| Property | Value |\n|---|---|\n");
		foreach (var (name, value) in Runs.Properties(summary, jobs))
		{
			text.Append("| ").Append(name).Append(" | ").Append(value).Append(" |\n");
		}

		text.Append("\n## Results\n\n| Job | Nodes | Edges | Scratch | ns | Bytes | ns/node | Bytes/node |\n|---|---:|---:|---|---:|---:|---:|---:|\n");
		var rows = Runs.Results(summary)
			.Select(r => (Job: r.Benchmark.Job.Id, Nodes: (int)r.Benchmark.Parameters["Nodes"], Reused: (bool)r.Benchmark.Parameters["Reused"], r.Nanoseconds, r.Bytes))
			.OrderBy(r => r.Job, StringComparer.Ordinal)
			.ThenBy(r => r.Nodes)
			.ThenBy(r => r.Reused);
		foreach (var (job, nodes, reused, nanoseconds, bytes) in rows)
		{
			var edges = DagreGraphs.Flowchart(nodes).Edges.Count;
			text.Append(CultureInfo.InvariantCulture,
				$"| {job} | {nodes} | {edges} | {(reused ? "reused" : "none")} | {nanoseconds:F0} | {bytes} | {nanoseconds / nodes:F0} | {(double)bytes / nodes:F0} |\n");
		}

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, text.ToString());
	}
}
