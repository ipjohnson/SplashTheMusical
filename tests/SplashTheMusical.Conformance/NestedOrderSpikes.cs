using System.Globalization;
using System.Text;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The experiments of S9 in <c>docs/layered-layout/design.md</c> on the order of a container's border ports, scored by
/// <see cref="LayoutQuality"/>. Each one lays out the recorded input through <see cref="SeparateRuns.Run"/> with port
/// ranks, the seam whose default is the engine's own order. A spike is a measurement, not engine code.
/// <c>mise run layout-quality --experiments</c> writes <see cref="FilePath"/>.
/// </summary>
internal static class NestedOrderSpikes
{
	/// <summary>The environment variable that writes <see cref="FilePath"/> beside the quality report when it is set to any value.</summary>
	public const string WriteVariable = "STM_WRITE_NESTED_SPIKES";

	/// <summary>The most passes an iterated experiment lays out after the engine's own.</summary>
	public const int Passes = 6;

	public static string FilePath => Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "layered-layout", "nested-order.md");

	/// <summary>The cases the step that asked for these experiments names, with the most extra crossings on nested graphs.</summary>
	public static readonly string[] Named =
	[
		"flowchart/ms-microsoft-hve-core-7",
		"flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-1",
		"flowchart/ms-azure-samples-durable-task-extension-for-agent-framework-1",
		"flowchart/ms-azure-samples-chat-with-your-data-solution-accelerator-3",
		"flowchart/gh-yahorbarkouski-semantic-mermaid-1",
		"flowchart/ms-microsoft-openaiworkshop-3",
		"flowchart/mermaider-db-flow-01-system",
		"flowchart/ms-microsoft-openaiworkshop-2",
		"flowchart/ms-microsoft-scope-8",
		"flowchart/ms-microsoft-vscode-3",
		"flowchart/mermaider-db-flow-03-isolated",
		"flowchart/ms-azure-kars-1",
	];

	/// <summary>The experiments, each a layout of a recorded graph.</summary>
	public static readonly (string Name, Func<ElkInputGraph, CandidateLayout> Layout)[] Experiments =
	[
		("A. Ports by the model order of their outside ends", g => Candidate(g, ModelOrderRanks(g))),
		("B. Ports by their outside ends in today's layout, one pass", g => Iterate(g, passes: 1, keepFewest: false, keep: true)),
		("C. B repeated, the last pass kept", g => Iterate(g, Passes, keepFewest: false, keep: true)),
		("D. B repeated, the pass with the fewest crossings of the whole layout kept", g => Iterate(g, Passes, keepFewest: true, keep: true)),
		("E. B with the ranks as the ports' start order only", g => Iterate(g, passes: 1, keepFewest: false, keep: false)),
		("F. B for each container only where it lowers the whole layout's crossings", PerContainer),
		("G. Today's ports, each run's kept order picked by crossings counted at the ports", g => Candidate(g, _ => new Ordering.PortOrder(null, Keep: false, CountPorts: true))),
		("H. B and G", g => Iterate(g, passes: 1, keepFewest: false, keep: true, countPorts: true)),
		("I. H repeated, the pass with the fewest crossings of the whole layout kept", g => Iterate(g, Passes, keepFewest: true, keep: true, countPorts: true)),
	];

	/// <summary>The engine with <paramref name="ranks"/> as <see cref="SeparateRuns.Run"/>'s port ranks, null for its own order.</summary>
	public static CandidateLayout Candidate(ElkInputGraph graph, Func<LayeredGraph, Ordering.PortOrder?>? ranks)
	{
		var layered = LayeredGraph.Build(ElkLayeredInput.From(graph.Input));
		if (layered.Edges.Count == 0)
		{
			EdgeFreePlacement.Run(layered);
		}
		else if (Hierarchy.IsNested(layered) && SeparateRuns.Fits(layered))
		{
			SeparateRuns.Run(layered, portOrder: ranks);
		}
		else
		{
			SeparateRuns.Flat(layered);
		}

		return ElkLayeredInput.Candidate(graph.Input, layered.ToLayout());
	}

	/// <summary>
	/// Today's layout, then up to <paramref name="passes"/> more, each with its ports ranked by <see cref="OutsideRanks"/>
	/// of the pass before. The passes stop when the whole layout's crossings stop falling. With
	/// <paramref name="keepFewest"/> the first pass with the fewest crossings is kept, today's among them, otherwise the last.
	/// <paramref name="keep"/> says whether the sweeps keep the ports' order or only start from it.
	/// </summary>
	public static CandidateLayout Iterate(ElkInputGraph graph, int passes, bool keepFewest, bool keep, bool countPorts = false)
	{
		var layout = Candidate(graph, countPorts ? _ => new Ordering.PortOrder(null, Keep: false, CountPorts: true) : null);
		if (!LayoutQuality.IsNested(graph))
		{
			return layout;
		}

		var (best, fewest) = (layout, LayoutQuality.Crossings(layout).Count);
		var last = fewest;
		for (var pass = 0; pass < passes; pass++)
		{
			layout = Candidate(graph, OutsideRanks(layout, keep, countPorts));
			var crossings = LayoutQuality.Crossings(layout).Count;
			if (crossings < fewest || !keepFewest)
			{
				(best, fewest) = (layout, crossings);
			}

			if (crossings >= last)
			{
				break;
			}

			last = crossings;
		}

		return best;
	}

	/// <summary>
	/// B's ranks from today's layout, given to every container, then taken from each container in turn, in input order,
	/// where the whole layout then has fewer crossings. Today's layout is kept when it has no more crossings than the result.
	/// </summary>
	public static CandidateLayout PerContainer(ElkInputGraph graph)
	{
		var today = Candidate(graph, null);
		if (!LayoutQuality.IsNested(graph))
		{
			return today;
		}

		var ranks = OutsideRanks(today, keep: true);
		var chosen = graph.Clusters.ToHashSet(StringComparer.Ordinal);
		Func<LayeredGraph, Ordering.PortOrder?> only = part => chosen.Contains(part.Nodes[LayeredGraph.Root].Id) ? ranks(part) : null;
		var best = Candidate(graph, only);
		var fewest = LayoutQuality.Crossings(best).Count;
		foreach (var cluster in graph.Clusters)
		{
			chosen.Remove(cluster);
			var layout = Candidate(graph, only);
			var crossings = LayoutQuality.Crossings(layout).Count;
			if (crossings < fewest)
			{
				(best, fewest) = (layout, crossings);
			}
			else
			{
				chosen.Add(cluster);
			}
		}

		return fewest < LayoutQuality.Crossings(today).Count ? best : today;
	}

	/// <summary>
	/// Ranks each port of a container's run by where the edge through it runs outside the container in
	/// <paramref name="before"/>: across the layout direction, the last place the route held before it turned towards
	/// the port, or the port itself when the route runs straight in.
	/// </summary>
	public static Func<LayeredGraph, Ordering.PortOrder?> OutsideRanks(CandidateLayout before, bool keep, bool countPorts = false) => part =>
	{
		var container = part.Nodes[LayeredGraph.Root].Id;
		if (!before.Boxes.TryGetValue(container, out var box))
		{
			return countPorts ? new Ordering.PortOrder(null, Keep: false, CountPorts: true) : null;
		}

		var horizontal = part.DirectionOf(LayeredGraph.Root) is LayeredDirection.Right or LayeredDirection.Left;
		var ranks = new double[part.Nodes.Count];
		Array.Fill(ranks, double.NaN);
		foreach (var edge in part.Edges)
		{
			var (port, entering) = part.Nodes[edge.Source].Port != LayeredPort.None ? (edge.Source, true)
				: part.Nodes[edge.Target].Port != LayeredPort.None ? (edge.Target, false)
				: (-1, false);
			if (port < 0 || !before.Edges.TryGetValue(edge.Id, out var route) || route.Count == 0)
			{
				continue;
			}

			ranks[port] = Outside(route, box, horizontal, entering);
		}

		return new Ordering.PortOrder(ranks, keep, countPorts);
	};

	private static double Outside(IReadOnlyList<(double X, double Y)> route, LayoutBox box, bool horizontal, bool entering)
	{
		double Across((double X, double Y) p) => horizontal ? p.Y : p.X;
		bool Inside((double X, double Y) p) =>
			p.X >= box.X - 0.5 && p.X <= box.X + box.Width + 0.5 && p.Y >= box.Y - 0.5 && p.Y <= box.Y + box.Height + 0.5;

		var (start, step) = entering ? (0, 1) : (route.Count - 1, -1);
		var border = start;
		while (border >= 0 && border < route.Count && !Inside(route[border]))
		{
			border += step;
		}

		if (border < 0 || border >= route.Count)
		{
			return double.NaN;
		}

		var at = Across(route[border]);
		for (var i = border - step; i >= 0 && i < route.Count; i -= step)
		{
			if (Math.Abs(Across(route[i]) - at) > 0.5)
			{
				return Across(route[i]);
			}
		}

		return at;
	}

	/// <summary>Ranks each port of a container's run by the place of the edge's outside end in the input's node order.</summary>
	public static Func<LayeredGraph, Ordering.PortOrder?> ModelOrderRanks(ElkInputGraph graph)
	{
		var index = graph.Input.Nodes.Select((n, i) => (n.Id, i)).ToDictionary(p => p.Id, p => (double)p.i, StringComparer.Ordinal);
		var edges = graph.Edges.ToDictionary(e => e.Id, StringComparer.Ordinal);
		return part =>
		{
			var ranks = new double[part.Nodes.Count];
			Array.Fill(ranks, double.NaN);
			foreach (var edge in part.Edges)
			{
				if (!edges.TryGetValue(edge.Id, out var input))
				{
					continue;
				}

				if (part.Nodes[edge.Source].Port != LayeredPort.None)
				{
					ranks[edge.Source] = index[input.SourceCluster ?? input.Source];
				}
				else if (part.Nodes[edge.Target].Port != LayeredPort.None)
				{
					ranks[edge.Target] = index[input.TargetCluster ?? input.Target];
				}
			}

			return new Ordering.PortOrder(ranks, Keep: true);
		};
	}

	/// <summary>The report of every experiment beside today's engine, whose cases are <paramref name="today"/>.</summary>
	public static string Render(string corpus, IReadOnlyList<QualityCase> today)
	{
		var results = Experiments.Select(e => (e.Name, Cases: LayoutQuality.Run(corpus, e.Layout))).ToList();
		var graphs = ElkRecords.Files(corpus, thirdParty: true)
			.SelectMany(f => ElkRecords.ReadLayered(Path.Combine(corpus, f)))
			.Select(r => new ElkInputGraph(r.Input))
			.Where(LayoutQuality.IsNested)
			.ToList();
		var todayTime = Time(graphs, g => Candidate(g, null));
		var times = Experiments.Select(e => Time(graphs, e.Layout) / todayTime).ToList();
		var text = new StringBuilder();
		text.Append("# Nested ordering experiments\n\n");
		text.Append("The experiments of S9 in `docs/layered-layout/design.md`, scored as `quality.md` beside this file scores today's\n");
		text.Append("engine. `mise run layout-quality --experiments` writes this file from `NestedOrderSpikes` in\n");
		text.Append("`tests/SplashTheMusical.Conformance`. Extra crossings are STM's minus ELK's, summed over the cases, and the next\n");
		text.Append("column gives those of the cases whose layers differ from ELK's. The two after it are the extra crossings of the kinds\n");
		text.Append("`quality.md` names. Worse and better count the cases with more and fewer crossings than today's engine. Same order\n");
		text.Append("counts the cases that pass `ElkLayoutComparer`'s order measure. Kept matches are the cases that match ELK on all\n");
		text.Append("four measures today and still do, and new matches those that match only now.\n\n");
		foreach (var (title, keep) in new (string, Func<QualityCase, bool>)[] { ("Nested cases", c => c.Nested), ("Flat cases", c => !c.Nested) })
		{
			text.Append(CultureInfo.InvariantCulture, $"## {title}\n\n");
			text.Append("| Layout | More crossings than ELK | Equal | Fewer | Extra crossings | Where layers differ | One container's ports | Border | Worse than today | Better | Length | Area | Same order | Kept matches | New matches |\n");
			text.Append("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|\n");
			var baseline = today.Where(keep).ToList();
			var matched = baseline.Where(c => c.Score.All).Select(c => c.Case).ToHashSet(StringComparer.Ordinal);
			var todays = baseline.ToDictionary(c => c.Case, c => c.Engine.Crossings, StringComparer.Ordinal);
			Row(text, "Today's engine", baseline, matched, todays);
			foreach (var (name, cases) in results)
			{
				Row(text, name, [.. cases.Where(keep)], matched, todays);
			}

			if (title == "Nested cases")
			{
				text.Append(CultureInfo.InvariantCulture, $"\nLaying out the {LayoutQuality.Count(graphs.Count)} nested calls one after another takes {todayTime:0} ms with today's engine on the machine that wrote this file, and ");
				text.Append(string.Join(", ", times.Select((t, i) => string.Create(CultureInfo.InvariantCulture, $"{(char)('A' + i)} {t:0.0}"))));
				text.Append(" times as long.\n");
			}

			text.Append('\n');
		}

		text.Append("Length is in thousands of pixels and area in millions of square pixels, ELK's ");
		var nested = today.Where(c => c.Nested).ToList();
		text.Append(CultureInfo.InvariantCulture, $"{nested.Sum(c => c.Elk.Length) / 1e3:#,0.0} and {nested.Sum(c => c.Elk.Area) / 1e6:#,0.0} on the nested cases.\n\n");

		text.Append("## Changed matches\n\n");
		var matchedToday = today.Where(c => c.Score.All).Select(c => c.Case).ToHashSet(StringComparer.Ordinal);
		for (var i = 0; i < results.Count; i++)
		{
			var gained = results[i].Cases.Where(c => c.Score.All && !matchedToday.Contains(c.Case)).Select(c => $"`{c.Case}`").ToList();
			var lost = results[i].Cases.Where(c => !c.Score.All && matchedToday.Contains(c.Case)).Select(c => $"`{c.Case}`").ToList();
			text.Append(CultureInfo.InvariantCulture, $"- {(char)('A' + i)}: new {(gained.Count == 0 ? "none" : string.Join(", ", gained))}; lost {(lost.Count == 0 ? "none" : string.Join(", ", lost))}.\n");
		}

		text.Append("\n## Crossings of the named cases\n\n");
		text.Append("| Case | ELK | Today |");
		text.Append(string.Concat(results.Select((_, i) => $" {(char)('A' + i)} |")));
		text.Append("\n|---|---:|---:|");
		text.Append(string.Concat(results.Select(_ => "---:|")));
		text.Append('\n');
		foreach (var name in Named)
		{
			var c = today.FirstOrDefault(t => t.Case == name);
			if (c is null)
			{
				continue;
			}

			text.Append(CultureInfo.InvariantCulture, $"| `{name}` | {c.Elk.Crossings} | {c.Engine.Crossings} |");
			foreach (var (_, cases) in results)
			{
				text.Append(CultureInfo.InvariantCulture, $" {cases.First(r => r.Case == name).Engine.Crossings} |");
			}

			text.Append('\n');
		}

		return text.ToString();
	}

	/// <summary>The milliseconds <paramref name="layout"/> takes over <paramref name="graphs"/>, the second of two runs.</summary>
	private static double Time(List<ElkInputGraph> graphs, Func<ElkInputGraph, CandidateLayout> layout)
	{
		var watch = new System.Diagnostics.Stopwatch();
		for (var run = 0; run < 2; run++)
		{
			watch.Restart();
			foreach (var graph in graphs)
			{
				try
				{
					layout(graph);
				}
				catch (LayeredException)
				{
				}
			}

			watch.Stop();
		}

		return watch.Elapsed.TotalMilliseconds;
	}

	private static void Row(StringBuilder text, string name, List<QualityCase> cases, HashSet<string> matched, Dictionary<string, int> today)
	{
		var worse = cases.Count(c => c.Engine.Crossings > today[c.Case]);
		var better = cases.Count(c => c.Engine.Crossings < today[c.Case]);
		var border = cases.Sum(c => c.Engine.Kinds[(int)CrossingKind.Border] - c.Elk.Kinds[(int)CrossingKind.Border]);
		var kept = cases.Count(c => c.Score.All && matched.Contains(c.Case));
		var added = cases.Count(c => c.Score.All && !matched.Contains(c.Case));
		var ports = cases.Sum(c => c.Engine.Kinds[(int)CrossingKind.OneContainer] - c.Elk.Kinds[(int)CrossingKind.OneContainer]);
		text.Append(CultureInfo.InvariantCulture, $"| {name} | {LayoutQuality.Count(cases.Count(c => c.Extra > 0))} | {LayoutQuality.Count(cases.Count(c => c.Extra == 0))} | {LayoutQuality.Count(cases.Count(c => c.Extra < 0))} ");
		text.Append(CultureInfo.InvariantCulture, $"| {LayoutQuality.Signed(cases.Sum(c => c.Extra))} | {LayoutQuality.Signed(cases.Where(c => !c.Score.SameLayers).Sum(c => c.Extra))} | {LayoutQuality.Signed(ports)} | {LayoutQuality.Signed(border)} | {LayoutQuality.Count(worse)} | {LayoutQuality.Count(better)} ");
		text.Append(CultureInfo.InvariantCulture, $"| {cases.Sum(c => c.Engine.Length) / 1e3:#,0.0} | {cases.Sum(c => c.Engine.Area) / 1e6:#,0.0} | {LayoutQuality.Count(cases.Count(c => c.Score.SameOrder))} ");
		text.Append(CultureInfo.InvariantCulture, $"| {LayoutQuality.Count(kept)} of {LayoutQuality.Count(matched.Count)} | {LayoutQuality.Count(added)} |\n");
	}
}
