using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The new engine beside the dagre port on the graphs of <see cref="LayoutCases"/>: each engine's whole layout with new
/// buffers and with a <see cref="DagreScratch"/> the layouts before it used. The stages of <see cref="LayeredStages"/>
/// are measured inside whole layouts, in this process, after the benchmarks. The engine's whole layout has a row only for
/// a case it lays out.
/// </summary>
public class LayeredBenchmarks
{
	private LayoutCase _case = null!;
	private const int StageLayouts = 200;

	private DagreScratch? _scratch;
	private Func<object> _call = null!;

	/// <summary><c>case/engine/layout/scratch</c>, such as <c>graph-3/layered/layout/reused</c>.</summary>
	[ParamsSource(nameof(Parameters))]
	public string Row { get; set; } = "";

	public static IEnumerable<string> Parameters()
	{
		foreach (var name in LayoutCases.Names)
		{
			var c = LayoutCases.Get(name);
			yield return $"{name}/dagre/layout/none";
			yield return $"{name}/dagre/layout/reused";
			if (LayoutCases.EngineLaysOut(c))
			{
				yield return $"{name}/layered/layout/none";
				yield return $"{name}/layered/layout/reused";
			}
		}
	}

	[GlobalSetup]
	public void Setup()
	{
		var parts = Row.Split('/');
		_case = LayoutCases.Get(parts[0]);
		var reused = parts[3] == "reused";
		_scratch = reused ? new DagreScratch() : null;
		_call = (parts[1], parts[2]) switch
		{
			("dagre", "layout") => () => LayoutCases.Dagre(_case, _scratch),
			("layered", "layout") => () => LayoutCases.Layered(_case, _scratch),
			_ => throw new ArgumentException($"Unknown row {Row}"),
		};
	}

	[Benchmark(Description = "layout")]
	public object Layout() => _call();

	/// <summary>Runs the benchmarks and writes the result file.</summary>
	public static void Write(string path, IReadOnlyList<string> jobs)
	{
		var summary = Runs.Execute<LayeredBenchmarks>(jobs);
		var rows = Runs.Results(summary)
			.Select(r => (Job: r.Benchmark.Job.Id, Parts: ((string)r.Benchmark.Parameters["Row"]).Split('/'), r.Nanoseconds, r.Bytes))
			.Select(r => (r.Job, Case: r.Parts[0], Engine: r.Parts[1], Stage: r.Parts[2], Scratch: r.Parts[3], r.Nanoseconds, r.Bytes))
			.ToList();
		var order = LayoutCases.Names.Select((n, i) => (n, i)).ToDictionary(p => p.n, p => p.i, StringComparer.Ordinal);
		rows = [.. rows
			.OrderBy(r => r.Job, StringComparer.Ordinal)
			.ThenBy(r => order[r.Case])
			.ThenBy(r => r.Engine, StringComparer.Ordinal)
			.ThenBy(r => r.Scratch, StringComparer.Ordinal)];

		var text = new StringBuilder();
		text.Append("""
			# Layered engine benchmark results

			The time and allocation of the new engine of `src/SplashTheMusical.ReindeerRenderingKernel/Rrk` beside the dagre port's,
			on the graphs of `LayoutCases` in `tests/SplashTheMusical.Benchmarks.Layouts`. `graph-N` is the seeded
			flowchart-shaped graph of N nodes of `DagreGraphs.Flowchart`, the graphs of [dagre.md](dagre.md). `nodes-N` is
			its nodes without its edges. `flowchart-small`, `flowchart-medium` and `flowchart-large` are the cases of the
			benchmark set, laid out from the inputs mermaid.js gave dagre and ELK in their `.dagre.txt` and `.elk.txt`
			recordings. The engine's `layout` is `RrkLayered.Run`, and a case the engine refuses has no `layout` row for
			it. `Scratch` is `none` for new buffers and `reused` for a `DagreScratch` the calls before used, as a render with a
			pooled scratch runs it. `ns` is the mean time per call and `Bytes` the bytes allocated
			per call. Written by `mise run bench-layered`.

			The budget of [the design's cost section](../layered-layout/design.md#cost) is not judged from this file. `mise
			run layered-budget` measures it in alternating rounds of one process.


			""");
		text.Append("| Property | Value |\n|---|---|\n");
		foreach (var (name, value) in Runs.Properties(summary, jobs))
		{
			text.Append("| ").Append(name).Append(" | ").Append(value).Append(" |\n");
		}

		var counts = LayoutCases.Names.ToDictionary(n => n, n => LayoutCases.Get(n), StringComparer.Ordinal);
		text.Append("\n## Whole layouts\n\nThe engine's time and bytes divided by the dagre port's, on the cases both lay out.\n\n");
		text.Append("| Job | Case | Nodes | Edges | Scratch | dagre ns | layered ns | Time ratio | dagre Bytes | layered Bytes | Bytes ratio |\n|---|---|---:|---:|---|---:|---:|---:|---:|---:|---:|\n");
		foreach (var engine in rows.Where(r => r.Engine == "layered" && r.Stage == "layout"))
		{
			var dagre = rows.Single(r => r.Job == engine.Job && r.Case == engine.Case && r.Engine == "dagre" && r.Scratch == engine.Scratch);
			var c = counts[engine.Case];
			text.Append(CultureInfo.InvariantCulture,
				$"| {engine.Job} | {engine.Case} | {c.Nodes} | {c.Edges} | {engine.Scratch} | {dagre.Nanoseconds:F0} | {engine.Nanoseconds:F0} | {engine.Nanoseconds / dagre.Nanoseconds:F2} | {dagre.Bytes} | {engine.Bytes} | {(double)engine.Bytes / dagre.Bytes:F2} |\n");
		}

		text.Append("\n## Stages\n\nEach stage of `LayeredStages` inside whole layouts with a reused scratch, measured under JIT in the process that ran the benchmarks, ");
		text.Append(CultureInfo.InvariantCulture, $"the mean of {StageLayouts} layouts after as many to warm up. `fill` is `RrkLayered.Fill`, `import` is `ElkGraphImporter`, `P1` to `P5` are ELK's phases, `before-P1` to `after-P5` the intermediate processors in each slot, `box` is `BoxLayoutProvider`, `export` is `ElkGraphLayoutTransferrer` and `output` is `RrkLayered.Layout`. A stage a case does not reach is left out.\n\n");
		text.Append("| Case | Stage | ns | Bytes |\n|---|---|---:|---:|\n");
		foreach (var name in LayoutCases.Names)
		{
			var c = LayoutCases.Get(name);
			if (!LayoutCases.EngineLaysOut(c))
			{
				continue;
			}

			var (bytes, nanoseconds) = LayeredStages.Measure(c, StageLayouts);
			for (var stage = 0; stage < LayeredStages.Names.Count; stage++)
			{
				if (bytes[stage] != 0 || nanoseconds[stage] != 0)
				{
					text.Append(CultureInfo.InvariantCulture, $"| {name} | {LayeredStages.Names[stage]} | {nanoseconds[stage]:F0} | {bytes[stage]} |\n");
				}
			}
		}

		text.Append("\n## Results\n\n| Job | Case | Nodes | Edges | Engine | Stage | Scratch | ns | Bytes |\n|---|---|---:|---:|---|---|---|---:|---:|\n");
		foreach (var row in rows)
		{
			var c = counts[row.Case];
			text.Append(CultureInfo.InvariantCulture,
				$"| {row.Job} | {row.Case} | {c.Nodes} | {c.Edges} | {row.Engine} | {row.Stage} | {row.Scratch} | {row.Nanoseconds:F0} | {row.Bytes} |\n");
		}

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, text.ToString());
	}
}
