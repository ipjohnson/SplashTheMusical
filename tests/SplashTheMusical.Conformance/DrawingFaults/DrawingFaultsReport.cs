using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance.DrawingFaults;

/// <summary>
/// Runs <see cref="DrawingCheck"/> over every corpus case, graph types under each layout engine, and writes the faults
/// to the folder <see cref="FolderVariable"/> names. Without it the test does nothing.
/// </summary>
public class DrawingFaultsReport
{
	public const string FolderVariable = "STM_DRAWING_FAULTS_DIR";

	/// <summary>Limits the run to the cases or type folders it names, comma-separated.</summary>
	public const string CasesVariable = "STM_DRAWING_FAULTS_CASES";

	public static readonly string[] GraphTypes = ["flowchart", "swimlanes", "state", "class", "er", "requirement", "agentflow", "usecase"];

	public static readonly string[] Engines = ["default", GraphLayoutChoice.Dagre, GraphLayoutChoice.Dread, GraphLayoutChoice.Elk, GraphLayoutChoice.ElkBox];

	private static readonly RenderOptions Render = new() { Now = GanttFacts.OracleDay };

	private sealed record Outcome(string Case, string Type, string Engine, string Status, List<Fault> Faults, string? Svg, double RenderMs, double CheckMs);

	private static Mermaid Stm(string engine)
	{
		var site = new OrderedDictionary<string, MermaidValue>
		{
			["startOnLoad"] = MermaidValue.False,
			["securityLevel"] = MermaidValue.FromString("strict"),
		};
		if (engine != "default")
		{
			site["layout"] = MermaidValue.FromString(engine);
		}

		return new Mermaid(
			new MermaidOptions
			{
				SiteConfig = MermaidValue.FromEntries(site),
				LockedKeys = engine == "default" ? [] : ["layout"],
				Limits = ResourceLimits.Unlimited,
				Output = SvgOutput.Attributes,
			}
		);
	}

	[VerifyTest]
	[AllowNoChecks]
	public void WritesTheFaultsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(FolderVariable) is not { Length: > 0 } folder)
		{
			return;
		}

		var only = Environment.GetEnvironmentVariable(CasesVariable) is { Length: > 0 } list
			? list.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
			: null;
		var cases = CorpusCheck.Cases(CorpusCheck.CorpusRoot)
			.Where(n => only is null || only.Any(o => n == o || n.StartsWith(o + "/", StringComparison.Ordinal)))
			.ToList();
		var work = new List<(string Case, string Type, string Engine)>();
		foreach (var name in cases)
		{
			var type = name[..name.IndexOf('/', StringComparison.Ordinal)];
			foreach (var engine in GraphTypes.Contains(type) ? Engines : ["default"])
			{
				work.Add((name, type, engine));
			}
		}

		var started = Stopwatch.GetTimestamp();
		var instances = new ThreadLocal<Dictionary<string, Mermaid>>(() => Engines.ToDictionary(e => e, Stm));
		var facts = new ThreadLocal<StmFactsProvider>(() => new StmFactsProvider());
		var outcomes = new ConcurrentBag<Outcome>();
		Parallel.ForEach(
			work,
			new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount },
			w => outcomes.Add(One(w.Case, w.Type, w.Engine, instances.Value!, facts.Value!))
		);
		var elapsed = Stopwatch.GetElapsedTime(started);
		Write(folder, outcomes.OrderBy(o => o.Case, StringComparer.Ordinal).ThenBy(o => Array.IndexOf(Engines, o.Engine)).ToList(), elapsed, work.Count);
	}

	private static Outcome One(string name, string type, string engine, Dictionary<string, Mermaid> instances, StmFactsProvider facts)
	{
		var stm = instances[engine];
		var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
		if (!stm.TryParse(source, out var document, out _))
		{
			return new Outcome(name, type, engine, "refused", [], null, 0, 0);
		}

		var start = Stopwatch.GetTimestamp();
		string svg;
		try
		{
			svg = stm.RenderSvg(document!, Render);
		}
		catch (DiagramNotDrawnException)
		{
			return new Outcome(name, type, engine, "not-drawn", [], null, 0, 0);
		}
		catch (MermaidParseException)
		{
			return new Outcome(name, type, engine, "refused", [], null, 0, 0);
		}
		catch (Exception e)
		{
			return new Outcome(name, type, engine, "drawn", [new Fault("render-error", $"{e.GetType().Name}: {e.Message.Split('\n')[0]}")], null, 0, 0);
		}

		var renderMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
		start = Stopwatch.GetTimestamp();
		var graph = GraphTypes.Contains(type);
		Dictionary<string, List<string>>? members = null;
		if (document is FlowchartDocument flowchart)
		{
			members = flowchart.Subgraphs.GroupBy(s => s.Id).ToDictionary(g => g.Key, g => g.First().Nodes, StringComparer.Ordinal);
		}

		IEnumerable<Box>? boxes = null;
		if (!graph)
		{
			try
			{
				boxes = facts.Facts(source, name).Boxes.Select(Box.Parse).ToList();
			}
			catch (Exception)
			{
				boxes = null;
			}
		}

		List<Fault> faults;
		try
		{
			faults = DrawingCheck.Run(svg, type, graph, members, boxes);
		}
		catch (Exception e)
		{
			faults = [new Fault("check-error", $"{e.GetType().Name}: {e.Message.Split('\n')[0]}")];
		}

		return new Outcome(name, type, engine, "drawn", faults, svg, renderMs, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
	}

	private static void Write(string folder, List<Outcome> outcomes, TimeSpan elapsed, int runs)
	{
		Directory.CreateDirectory(folder);
		var tsv = new StringBuilder("case\tengine\tfault\telements\n");
		foreach (var o in outcomes)
		{
			foreach (var f in o.Faults)
			{
				tsv.Append(o.Case).Append('\t').Append(o.Engine).Append('\t').Append(f.Kind).Append('\t').Append(f.Elements.Replace('\t', ' ').Replace('\n', ' ')).Append('\n');
			}
		}

		File.WriteAllText(Path.Combine(folder, "faults.tsv"), tsv.ToString());
		var cases = new StringBuilder("case\tengine\tstatus\tfaults\trender-ms\tcheck-ms\n");
		foreach (var o in outcomes)
		{
			cases.Append($"{o.Case}\t{o.Engine}\t{o.Status}\t{o.Faults.Count}\t{o.RenderMs:0.0}\t{o.CheckMs:0.0}\n");
		}

		File.WriteAllText(Path.Combine(folder, "cases.tsv"), cases.ToString());

		var rules = DrawingCheck.Rules;
		var md = new StringBuilder();
		md.Append($"# Drawing faults\n\n{runs} runs in {elapsed.TotalSeconds:0.0} s on {Environment.ProcessorCount} threads. ");
		md.Append($"Render {outcomes.Sum(o => o.RenderMs) / 1000:0.0} s and check {outcomes.Sum(o => o.CheckMs) / 1000:0.0} s of thread time.\n\n");
		md.Append("Each rule column is the number of drawn cases with at least one fault of that rule. Hidden content, drawn wholly outside the viewBox, does not fail a case.\n\n");
		md.Append("| type | engine | drawn | pass | pass % | ").Append(string.Join(" | ", rules)).Append(" |\n");
		md.Append("|---|---|---|---|---|").Append(string.Concat(rules.Select(_ => "---|"))).Append('\n');
		foreach (var group in outcomes.Where(o => o.Status == "drawn").GroupBy(o => (o.Type, o.Engine)).OrderBy(g => g.Key.Type, StringComparer.Ordinal).ThenBy(g => Array.IndexOf(Engines, g.Key.Engine)))
		{
			var drawn = group.Count();
			var pass = group.Count(o => o.Faults.All(f => f.Kind == "outside-canvas hidden"));
			md.Append($"| {group.Key.Type} | {group.Key.Engine} | {drawn} | {pass} | {100.0 * pass / drawn:0} | ");
			md.Append(string.Join(" | ", rules.Select(r => group.Count(o => o.Faults.Any(f => DrawingCheck.RuleOf(f.Kind) == r)).ToString(System.Globalization.CultureInfo.InvariantCulture))));
			md.Append(" |\n");
		}

		md.Append("\n## Fault kinds per engine\n\nCases with the kind, and findings in brackets.\n\n");
		var kinds = outcomes.SelectMany(o => o.Faults.Select(f => f.Kind)).Distinct().Order(StringComparer.Ordinal).ToList();
		md.Append("| kind | ").Append(string.Join(" | ", Engines)).Append(" |\n|---|").Append(string.Concat(Engines.Select(_ => "---|"))).Append('\n');
		foreach (var kind in kinds)
		{
			md.Append($"| {kind} | ");
			md.Append(string.Join(" | ", Engines.Select(e =>
			{
				var of = outcomes.Where(o => o.Engine == e);
				return $"{of.Count(o => o.Faults.Any(f => f.Kind == kind))} ({of.Sum(o => o.Faults.Count(f => f.Kind == kind))})";
			})));
			md.Append(" |\n");
		}

		md.Append("\n## Not drawn\n\n");
		foreach (var group in outcomes.Where(o => o.Status != "drawn").GroupBy(o => (o.Type, o.Engine, o.Status)).OrderBy(g => g.Key.Type, StringComparer.Ordinal))
		{
			md.Append($"- {group.Key.Type} {group.Key.Engine} {group.Key.Status}: {group.Count()}\n");
		}

		File.WriteAllText(Path.Combine(folder, "summary.md"), md.ToString());

		var worst = new StringBuilder("type\tcase\tengine\tfaults\tsvg\n");
		var worstFolder = Path.Combine(folder, "worst");
		Directory.CreateDirectory(worstFolder);
		foreach (var group in outcomes.Where(o => o.Svg is not null && o.Faults.Count > 0).GroupBy(o => o.Type).OrderBy(g => g.Key, StringComparer.Ordinal))
		{
			var ranked = group.OrderByDescending(o => o.Faults.Select(f => DrawingCheck.RuleOf(f.Kind)).Distinct().Count()).ThenByDescending(o => o.Faults.Count);
			foreach (var o in ranked.GroupBy(o => o.Case).Select(c => c.First()).Take(3))
			{
				var file = $"{o.Case.Replace('/', '_')}@{o.Engine}.svg";
				File.WriteAllText(Path.Combine(worstFolder, file), o.Svg);
				worst.Append($"{o.Type}\t{o.Case}\t{o.Engine}\t{o.Faults.Count}\t{file}\n");
			}
		}

		File.WriteAllText(Path.Combine(folder, "worst.tsv"), worst.ToString());
		Console.WriteLine($"{runs} runs in {elapsed.TotalSeconds:0.0} s, wrote {folder}");
	}
}
