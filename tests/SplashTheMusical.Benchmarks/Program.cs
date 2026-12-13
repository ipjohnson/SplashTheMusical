using System.Reflection;
using Mermaider;
using SplashTheMusical.Benchmarks;

return args switch
{
	["bench", .. var rest] => Bench(Option(rest, "--out") ?? ".artifacts/bench/stm-results.md", Jobs(rest)),
	["mermaider", .. var rest] => Baseline(Option(rest, "--out") ?? "docs/benchmarks/mermaider-baseline.md", Jobs(rest)),
	["select"] => Select(),
	["compare", var committed, var run] => Comparison.Run(committed, run, Console.Out),
	["budget", .. var rest] when rest.Contains("--bytes-only") && rest.Contains("--write-own") => WriteOwnBytes(Jobs(rest)),
	["budget", var baseline, "--paired", .. var rest] => BudgetRun(baseline, null, true, Option(rest, "--jobs")?.Split(',')),
	["budget", var baseline, var run, .. var rest] => BudgetRun(baseline, run, rest.Contains("--paired"), Option(rest, "--jobs")?.Split(',')),
	["dagre", .. var rest] => Dagre(Option(rest, "--out") ?? "docs/benchmarks/dagre.md", Jobs(rest)),
	["dagre-layout", var nodes] => DagreLayoutOnce(int.Parse(nodes, System.Globalization.CultureInfo.InvariantCulture)),
	["dagre-phases", .. var files] when files.Length > 0 => DagrePhases.Print(files, Console.Out),
	["layered", .. var rest] => Layered(Option(rest, "--out") ?? "docs/benchmarks/layered.md", Jobs(rest)),
	["layered-budget", .. var rest] => LayeredBudgetRun(Jobs(rest), rest.Contains("--bytes-only")),
	["layered-handles"] => LayeredHandles.Print(Console.Out),
	["sugiyama", .. var rest] => SugiyamaRun(Option(rest, "--out") ?? ".artifacts/bench/sugiyama.md", Jobs(rest)),
	["render-types", var id, var stage] => RenderSplit.Types(Console.Out, id, stage),
	["render-split", .. var rest] => RenderSplit.Print(Console.Out, rest.FirstOrDefault()),
	["svg-sizes"] => SvgSizes.Print(Console.Out),
	["layout-types", var name, var stage] => LayoutTypes.Print(Console.Out, name, stage),
	["layout-time", var name, var stage, var seconds] => LayoutTypes.Time(Console.Out, name, stage, double.Parse(seconds, System.Globalization.CultureInfo.InvariantCulture)),
	_ => Usage(),
};

static int Layered(string output, string[] jobs)
{
	var path = Repository.Resolve(output);
	LayeredBenchmarks.Write(path, jobs);
	Console.WriteLine($"Wrote {path}");
	return 0;
}

static int SugiyamaRun(string output, string[] jobs)
{
	var path = Repository.Resolve(output);
	SugiyamaBenchmarks.Write(path, jobs);
	Console.WriteLine($"Wrote {path}");
	return 0;
}

static int LayeredBudgetRun(string[] jobs, bool bytesOnly)
{
	var list = LayeredBudget.ReadList(File.ReadLines(Repository.Resolve(LayeredBudget.ListPath)));
	var cases = LayoutCases.Names.Where(n => LayoutCases.EngineLaysOut(LayoutCases.Get(n))).ToList();
	return LayeredBudget.Run(list, cases, jobs, bytesOnly, PairedRuns.MeasureLayouts, Console.Out);
}

static int BudgetRun(string baseline, string? run, bool paired, string[]? jobs)
{
	var selected = BenchmarkSet.Selected().ToList();
	var cases = selected.Where(c => StmBenchmarks.Measured.Contains(c.Type)).Select(c => c.Id).ToList();
	var ids = selected.Select(c => c.Id).ToHashSet(StringComparer.Ordinal);
	return Budget.Run(baseline, run, StmBenchmarks.Measured, cases, Budget.ReadList(), Console.Out, paired ? PairedRuns.Measure : null, jobs,
		Budget.ReadOwnBudget(), p => ids.Contains(p[..p.IndexOf('/', StringComparison.Ordinal)]) && BenchmarkSet.Measures(p));
}

static int WriteOwnBytes(string[] jobs)
{
	var path = Repository.Resolve(Budget.OwnPath);
	var written = Budget.WriteOwnBytes(File.ReadAllLines(path), jobs, PairedRuns.MeasureBytes, Console.Out);
	File.WriteAllText(path, string.Concat(written.Select(line => line + "\n")));
	Console.WriteLine($"Wrote {path}");
	return 0;
}

static int Usage()
{
	Console.Error.WriteLine("""
		usage:
		  bench [--jobs JIT,AOT] [--out file]       run STM's stages on the benchmark set and write a result file
		  mermaider [--jobs JIT,AOT] [--out file]   run the Mermaider baseline and write its result file
		  select                                    pick the benchmark set from the corpus and rewrite its manifest
		  compare <committed> <run>                 exit 1 when the run is more than 10% worse than the committed numbers
		  budget <baseline> <run> [--paired] [--jobs JIT,AOT]
		                                            exit 1 when the run's parse or render rows are slower or allocate more than
		                                            Mermaider's, or than their row of docs/benchmarks/over-budget.txt, or a
		                                            render-attributes row is over its factor of render's time or render's bytes,
		                                            or the render of a case Mermaider draws unlike STM is over its lines of
		                                            docs/benchmarks/own-budget.txt or has none; a row under its line prints
		                                            the line to set and passes;
		                                            --paired times and counts every row against Mermaider in alternating rounds
		                                            of one process and judges it by the median ratio and exact bytes instead of
		                                            by the files
		  budget <baseline> --paired [--jobs JIT,AOT]
		                                            the same, measuring every held row of the baseline without a run's file
		  budget --bytes-only --write-own [--jobs JIT,AOT]
		                                            count the bytes of each row with a bytes line in docs/benchmarks/own-budget.txt
		                                            and set its line to them, keeping every other line
		  dagre [--jobs JIT,AOT] [--out file]       run the dagre port on graphs of 2 to 5, 10, 100 and 1,000 nodes and write its result file
		  dagre-layout <nodes>                      lay out one generated graph of that many nodes and print the time
		  dagre-phases <dagre file>...              print the bytes each dagre phase allocates on each recorded layout of the files
		  layered [--jobs JIT,AOT] [--out file]     run the layered engine, each of its stages and the dagre port on the graphs of
		                                            LayoutCases and write its result file
		  layered-budget [--jobs JIT,AOT] [--bytes-only]
		                                            exit 1 when the layered engine allocates more or takes longer than the dagre port
		                                            on a case both lay out, or worse than its row of docs/benchmarks/layered-over-budget.txt
		  layered-handles                           print the bytes of the layered engine's string-keyed index and output against arrays by handle
		  sugiyama [--jobs JIT,AOT] [--out file]    render the benchmark set's flowcharts with elk and with the layout sugiyama
		                                            and write the result file, .artifacts/bench/sugiyama.md by default
		  render-split [case]                     print the bytes and time of each case's parse, layout with a pooled scratch,
		                                            drawing in each output into a buffer with room, and render to a string and to a buffer
		  svg-sizes                                 print the characters of each case's SVG in each output with compact output off
		                                            and on, beside Mermaider's SVG
		  layout-types <case> <stage>               print the types a layout of a LayoutCases case allocates with a reused scratch,
		                                            for the stage dagre or layered, or with new buffers for dagre-new or layered-new
		  layout-time <case> <stage> <seconds>      run that layout for the seconds given and print the mean time of a call
		STM_BENCH_CASES limits a run to the cases whose id contains it, and STM_BENCH_PARAMETERS bench, mermaider and budget
		to the case/stage parameters it lists.
		""");
	return 2;
}

static string? Option(string[] args, string name)
{
	var index = Array.IndexOf(args, name);
	return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
}

static string[] Jobs(string[] args) => Option(args, "--jobs")?.Split(',') ?? Runs.AllJobs;

static int Bench(string output, string[] jobs)
{
	var path = Repository.Resolve(output);
	var preamble = "STM's stages on the benchmark set in `corpus/benchmarks/cases.txt`. Written by `mise run bench`.";
	if (!StmBenchmarks.Cases().Any())
	{
		ResultFile.Write(path, "STM benchmark results", preamble, [("Date", DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))], [],
			"STM has no stage to measure yet. `StmBenchmarks.Stages` lists them.");
		Console.WriteLine($"No STM stage to measure. Wrote {path}");
		return 0;
	}

	var (summary, rows) = Runs.Run<StmBenchmarks>(jobs);
	ResultFile.Write(path, "STM benchmark results", preamble, Runs.Properties(summary, jobs), rows);
	Console.WriteLine($"Wrote {path}");
	return 0;
}

static int Baseline(string output, string[] jobs)
{
	var version = typeof(MermaidRenderer).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "unknown";
	var plus = version.IndexOf('+', StringComparison.Ordinal);
	version = plus >= 0 ? version[..plus] : version;
	var verdicts = BenchmarkSet.Selected().Select(c => (Case: c, Verdict: MermaiderDrawing.Judge(c.Source))).ToList();
	var skipped = verdicts.Where(v => !v.Verdict.Renders).Select(v => $"- {v.Case.Id} (`{v.Case.CorpusCase}`)").ToList();
	var undrawn = verdicts.Where(v => v.Verdict is { Renders: true, Draws: false })
		.Select(v => $"- {v.Case.Id} (`{v.Case.CorpusCase}`): {string.Join(' ', v.Verdict.Missing)}").ToList();
	var unlike = verdicts.Where(v => v.Verdict is { Draws: true, Unlike: not null })
		.Select(v => $"- {v.Case.Id} (`{v.Case.CorpusCase}`): {v.Verdict.Unlike}").ToList();
	var (summary, rows) = Runs.Run<MermaiderBenchmarks>(jobs);
	var footer = new List<string>();
	if (skipped.Count > 0)
	{
		footer.Add("## Cases Mermaider does not render\n\nMermaider throws on these, so they have no baseline.\n\n" + string.Join('\n', skipped));
	}

	if (undrawn.Count > 0)
	{
		footer.Add("## Cases Mermaider does not draw\n\nMermaider's SVG lacks these words of the case's labels, so the case has no baseline.\n\n" + string.Join('\n', undrawn));
	}

	if (unlike.Count > 0)
	{
		footer.Add("## Cases Mermaider draws unlike STM\n\nMermaider's drawing of these is not functionally equivalent to STM's, for the reason given, so they have no `render` row. "
			+ "`docs/benchmarks/own-budget.txt` holds STM's render of them instead. Parsing is the same, so their `parse` rows stay.\n\n" + string.Join('\n', unlike));
	}

	var path = Repository.Resolve(output);
	ResultFile.Write(
		path,
		"Mermaider baseline",
		"""
		The time and allocation of the Mermaider package on the benchmark set in `corpus/benchmarks/cases.txt`. STM's budget is to be
		no slower and to allocate no more than these numbers. Section 6 of [the parity plan](../mermaid-parity-plan.md) sets it.
		Written by `mise run bench-mermaider`.

		Mermaider's public API has two entry points. `parse` is `MermaidRenderer.Parse`. `render` is `MermaidRenderer.RenderSvg`,
		which parses, lays out and renders, so it is the budget for STM's parse, layout and render together. `Parse` handles only the
		graph types, so the other types have no `parse` row. `ns` is the mean time per call and `Bytes` the bytes allocated per call.
		The per-character columns divide them by `Chars`, the length of the source. Both run with `ParseMode.Lenient`, because the
		benchmark set holds sources mermaid.js accepts and Mermaider's default strict mode refuses some of them.
		""",
		[("Package", $"Mermaider {version}"), .. Runs.Properties(summary, jobs)],
		rows,
		footer.Count == 0 ? null : string.Join("\n\n", footer));
	Console.WriteLine($"Wrote {path}");
	return 0;
}

static int Select()
{
	var count = BenchmarkSet.Select(MermaiderDrawing.Draws);
	Console.WriteLine($"Wrote {count} cases to {BenchmarkSet.Manifest}");
	return 0;
}

static int Dagre(string output, string[] jobs)
{
	var path = Repository.Resolve(output);
	DagreBenchmarks.Write(path, jobs);
	Console.WriteLine($"Wrote {path}");
	return 0;
}

static int DagreLayoutOnce(int nodes)
{
	var input = DagreGraphs.Flowchart(nodes);
	var stopwatch = System.Diagnostics.Stopwatch.StartNew();
	var g = SplashTheMusical.Layout.Dagre.DagreLayout.BuildLayoutGraph(input);
	SplashTheMusical.Layout.Dagre.DagreLayout.RunRankPhases(g);
	var rank = stopwatch.Elapsed.TotalMilliseconds;
	SplashTheMusical.Layout.Dagre.DagreLayout.RunOrderPhases(g);
	var order = stopwatch.Elapsed.TotalMilliseconds;
	var normalized = g.NodeCount;
	SplashTheMusical.Layout.Dagre.DagreLayout.RunPositionPhases(g);
	var total = stopwatch.Elapsed.TotalMilliseconds;
	// FNV-1a over the bits of every position, so two builds of the port can be compared on graphs the corpus lacks.
	var hash = 14695981039346656037UL;
	void Add(double value) => hash = (hash ^ (ulong)BitConverter.DoubleToInt64Bits(value)) * 1099511628211UL;
	foreach (var v in g.Nodes())
	{
		Add(g.Node(v).X);
		Add(g.Node(v).Y);
	}

	foreach (var e in g.Edges())
	{
		foreach (var (x, y) in g.Edge(e).Points ?? [])
		{
			Add(x);
			Add(y);
		}
	}

	Console.WriteLine($"{nodes} nodes, {input.Edges.Count} edges, {normalized} nodes after normalize: {total:F1} ms (rank {rank:F1}, order {order - rank:F1}, position {total - order:F1}), {g.Label.Width:F0} x {g.Label.Height:F0}, positions {hash:x16}");
	return 0;
}
