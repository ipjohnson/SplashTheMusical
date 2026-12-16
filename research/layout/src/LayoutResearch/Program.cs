using System.Globalization;
using LayoutResearch;

// The experiments. Each command reads the data set and prints numbers or writes a page.
//
//   <data-dir> score                               the tree path: every variant on every rooted forest
//   <data-dir> sheet <out.html> [spine [skip]]     the tree path: a page of drawings for a person to judge
//   <data-dir> layered [compaction] [most] [least] the layered path on every diagram: gate, scores, time, a hash
//   <data-dir> render <id> <out.html>              one diagram by the layered path at compaction 0, 0.5 and 1
//   <data-dir> timeids <ids-file> <out.tsv>        the best of five layouts of each named diagram
//   <data-dir> gallery <ids-file> <out.html> [w]   drawings of the named diagrams
//
// Run as: dotnet run -c Release --project src/LayoutResearch -- <command line above>
// At most three diagrams of one repository are used wherever a share is computed, so one project does not dominate.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
var dataDir = args[0];
var command = args.Length > 1 ? args[1] : "score";

if (command == "render")
{
	// dotnet run --project src/LayoutResearch -- <data-dir> render <id> <out.html>
	foreach (var d in Loader.Load(dataDir))
	{
		if (d.Id != args[2])
		{
			continue;
		}

		var html = new System.Text.StringBuilder("<!doctype html><html><body style=\"margin:16px;background:#fff;font-family:system-ui\">");
		foreach (var compaction in new[] { 0.0, 0.5, 1.0 })
		{
			var times = new List<double>();
			var split = new List<double>[] { [], [], [], [] };
			var clock = new System.Diagnostics.Stopwatch();
			var result = LayeredLayout.Layout(d, compaction: compaction);
			var allocated = 0L;
			for (var run = 0; run < 201; run++)
			{
				var before0 = GC.GetAllocatedBytesForCurrentThread();
				clock.Restart();
				result = LayeredLayout.Layout(d, compaction: compaction);
				times.Add(clock.Elapsed.TotalMilliseconds);
				allocated = GC.GetAllocatedBytesForCurrentThread() - before0;
				split[0].Add(LayeredLayout.SearchMs);
				split[1].Add(LayeredLayout.SwapMs);
				split[2].Add(LayeredLayout.BuildMs);
				split[3].Add(LayeredLayout.SlideMs);
			}

			times.Sort();
			foreach (var part in split)
			{
				part.Sort();
			}

			Console.WriteLine($"  time: fastest {times[0]:0.00}, quartile {times[50]:0.00}, median {times[100]:0.00} ms; median of stages: search {split[0][100]:0.00} + swap rule {split[1][100]:0.00} + coordinates and routes {split[2][100]:0.00} + slide rules {split[3][100]:0.00}; {allocated / 1024.0:0} KB allocated");
			var (drawn, g) = result;
			var s = Scorer.Measure(drawn, null, g);
			Console.WriteLine($"compaction {compaction:0.0}: median {times[100]:0.00} ms, {LayeredLayout.Swaps} swaps and {LayeredLayout.Slides} slides kept, size {g.Width:0} x {g.Height:0}");
			if (compaction == 0)
			{
				var (plainDrawn, plain) = LayeredLayout.Layout(d, swaps: false);
				var before = Scorer.Measure(plainDrawn, null, plain);
				Console.WriteLine($"  without the swap rule: crossings {before.Crossings}, bends {before.Bends}, drawn line {before.Ink:0}");
			}

			Console.WriteLine($"  gate {(s.PassesGate ? "passes" : "FAILS")} (overlaps {s.NodeOverlaps}, through nodes {s.TracesThroughNodes}, one line {s.TracesOnOneLine}, slanted {s.SlantedSegments}, off border {s.EndsOffBorder}, label hits {s.LabelHits}), crossings {s.Crossings}, bends {s.Bends}, drawn line {s.Ink:0}");
			html.Append($"<h3>Compaction {compaction:0.0}: {s.Crossings} crossings, {s.Ink:0} px of line drawn, {g.Width:0} by {g.Height:0}</h3>{Sheet.Svg(drawn, g, 1)}");
		}

		File.WriteAllText(args[3], html.Append("</body></html>").ToString());
	}

	return;
}

if (command == "timeids")
{
	// dotnet run --project src/LayoutResearch -- <data-dir> timeids <ids-file> <out.tsv>
	// The best of five layouts of each named diagram, in milliseconds.
	var wanted = new HashSet<string>(File.ReadAllLines(args[2]), StringComparer.Ordinal);
	var lines = new List<string> { "id\tnodes\tedges\tgroups\tms" };
	var clock = new System.Diagnostics.Stopwatch();
	foreach (var d in Loader.Load(dataDir))
	{
		if (!wanted.Contains(d.Id))
		{
			continue;
		}

		var best = double.MaxValue;
		for (var run = 0; run < 5; run++)
		{
			clock.Restart();
			LayeredLayout.Layout(d);
			best = Math.Min(best, clock.Elapsed.TotalMilliseconds);
			if (best > 3000)
			{
				break;
			}
		}

		lines.Add($"{d.Id}\t{d.Nodes.Count}\t{d.Edges.Count}\t{d.Groups}\t{best:0.0000}");
	}

	File.WriteAllLines(args[3], lines);
	Console.WriteLine($"timed {lines.Count - 1} diagrams");
	return;
}

if (command == "gallery")
{
	// dotnet run --project src/LayoutResearch -- <data-dir> gallery <ids-file> <out.html> [width]
	var wanted = new List<string>(File.ReadAllLines(args[2]));
	var width = args.Length > 4 ? double.Parse(args[4], CultureInfo.InvariantCulture) : 2200;
	var found = new Dictionary<string, string>(StringComparer.Ordinal);
	foreach (var d in Loader.Load(dataDir))
	{
		if (!wanted.Contains(d.Id))
		{
			continue;
		}

		var (drawn, g) = LayeredLayout.Layout(d);
		var s = Scorer.Measure(drawn, null, g);
		var scale = Math.Min(1, width / (g.Width + 24));
		found[d.Id] = $"<h3>{d.Nodes.Count} nodes, {d.Edges.Count} edges, {d.Groups} groups. {s.Crossings} crossings, gate {(s.PassesGate ? "passes" : "fails")}. <span style=\"font-weight:400;color:#667\">{d.Id}</span></h3>{Sheet.Svg(drawn, g, scale)}";
	}

	var html = new System.Text.StringBuilder("<!doctype html><html><body style=\"margin:16px;background:#fff;font-family:system-ui\">");
	foreach (var id in wanted)
	{
		if (found.TryGetValue(id, out var part))
		{
			html.Append(part);
		}
	}

	File.WriteAllText(args[3], html.Append("</body></html>").ToString());
	Console.WriteLine($"drew {found.Count} diagrams");
	return;
}

if (command == "layered")
{
	if (Environment.GetEnvironmentVariable("LAYOUT_CROWDED") is { Length: > 0 } crowded)
	{
		LayeredLayout.CrowdedItems = int.Parse(crowded);
	}

	if (Environment.GetEnvironmentVariable("LAYOUT_CROWDED_STEPS") is { Length: > 0 } crowdedSteps)
	{
		LayeredLayout.CrowdedStepLimit = long.Parse(crowdedSteps);
	}

	// dotnet run --project src/LayoutResearch -- <data-dir> layered [compaction] [most-nodes]
	// Lays out every diagram at three per repository with the layered path, and reports the gate, the scores, the time
	// and one hash of every coordinate, which shows whether a change to the code changed any drawing.
	var compaction = args.Length > 2 ? double.Parse(args[2], CultureInfo.InvariantCulture) : 0;
	var mostNodes = args.Length > 3 ? int.Parse(args[3]) : 60;
	var leastNodes = args.Length > 4 ? int.Parse(args[4]) : 0;
	var perDiagram = new List<string> { "id\tnodes\tedges\tgroups\tms\tranks\titems\tlongest\tsteps\ttrades\tcompared\tchecked\ttries\twork\tsearch\tswap\tbuild\tslide" };
	var seenRepos = new Dictionary<string, int>(StringComparer.Ordinal);
	var count = 0;
	var tooLarge = 0;
	var threw = 0;
	var passed = 0;
	var faults = new int[6];
	long crossings = 0;
	long bends = 0;
	long edges = 0;
	var noCrossing = 0;
	var hash = 14695981039346656037UL;
	var times = new List<double>();
	var clock = new System.Diagnostics.Stopwatch();
	var slowest = (Ms: 0.0, Id: "", Nodes: 0);
	var firstFailures = new List<string>();
	var slow = new List<(double Ms, string Text)>();
	var stage = new double[4];
	var allocations = new List<long>();
	var most = new long[6];
	var notScored = 0;
	void Mix(double value)
	{
		hash = (hash ^ (ulong)BitConverter.DoubleToInt64Bits(Math.Round(value, 3))) * 1099511628211UL;
	}

	foreach (var d in Loader.Load(dataDir))
	{
		var seen = seenRepos.GetValueOrDefault(d.Repo);
		if (seen >= 3)
		{
			continue;
		}

		seenRepos[d.Repo] = seen + 1;
		if (d.Edges.Count == 0 || d.ForeignEnds)
		{
			continue;
		}

		if (d.Nodes.Count > mostNodes)
		{
			tooLarge++;
			continue;
		}

		if (d.Nodes.Count < leastNodes)
		{
			continue;
		}

		try
		{
			var bytesBefore = GC.GetAllocatedBytesForCurrentThread();
			if (d.Nodes.Count > 100 && Environment.GetEnvironmentVariable("LAYOUT_TRACE") == "1")
			{
				Console.WriteLine($"  starting {d.Id}: {d.Nodes.Count} nodes, {d.Edges.Count} edges, {d.Groups} groups");
			}

			clock.Restart();
			var (drawn, g) = LayeredLayout.Layout(d, compaction: compaction);
			var ms = clock.Elapsed.TotalMilliseconds;
			allocations.Add(GC.GetAllocatedBytesForCurrentThread() - bytesBefore);
			perDiagram.Add($"{d.Id}\t{d.Nodes.Count}\t{d.Edges.Count}\t{d.Groups}\t{ms:0.0}\t{LayeredLayout.Ranks}\t{LayeredLayout.Items}\t{LayeredLayout.Longest}\t{LayeredLayout.Steps}\t{LayeredLayout.Trades}\t{LayeredLayout.Compared}\t{LayeredLayout.Checked}\t{Cleanup.Tries}\t{Cleanup.Work}\t{LayeredLayout.SearchMs:0}\t{LayeredLayout.SwapMs:0}\t{LayeredLayout.BuildMs:0}\t{LayeredLayout.SlideMs:0}");
			times.Add(ms);
			if (ms > slowest.Ms)
			{
				slowest = (ms, d.Id, d.Nodes.Count);
			}

			slow.Add((ms, $"{d.Id}: {d.Nodes.Count} nodes, {d.Edges.Count} edges, {d.Groups} groups; search {LayeredLayout.SearchMs:0.0}, swap rule {LayeredLayout.SwapMs:0.0}, coordinates and routes {LayeredLayout.BuildMs:0.0}, slide rules {LayeredLayout.SlideMs:0.0} ms"));
			most[0] = Math.Max(most[0], LayeredLayout.Steps);
			most[1] = Math.Max(most[1], LayeredLayout.Trades);
			most[2] = Math.Max(most[2], Cleanup.Tries);
			most[3] = Math.Max(most[3], LayeredLayout.Compared);
			most[4] = Math.Max(most[4], LayeredLayout.Checked);
			most[5] = Math.Max(most[5], Cleanup.Work);
			stage[0] += LayeredLayout.SearchMs;
			stage[1] += LayeredLayout.SwapMs;
			stage[2] += LayeredLayout.BuildMs;
			stage[3] += LayeredLayout.SlideMs;

			var routePoints = 0;
			foreach (var route in g.Routes)
			{
				routePoints += route.Points.Count;
			}

			// The scorer compares every segment with every other, so the few drawings with very many are timed and not scored.
			if (routePoints > 30000)
			{
				notScored++;
				perDiagram[^1] += $"\t-1\t{routePoints}";
				continue;
			}

			var s = Scorer.Measure(drawn, null, g);
			perDiagram[^1] += $"\t{s.Crossings}\t{routePoints}";
			count++;
			passed += s.PassesGate ? 1 : 0;
			faults[0] += s.NodeOverlaps > 0 ? 1 : 0;
			faults[1] += s.TracesThroughNodes > 0 ? 1 : 0;
			faults[2] += s.TracesOnOneLine > 0 ? 1 : 0;
			faults[3] += s.SlantedSegments > 0 ? 1 : 0;
			faults[4] += s.EndsOffBorder > 0 ? 1 : 0;
			faults[5] += s.LabelHits > 0 ? 1 : 0;
			if (!s.PassesGate && firstFailures.Count < 12)
			{
				firstFailures.Add($"{d.Id} ({d.Nodes.Count} nodes, {d.Edges.Count} edges, {d.Groups} groups): overlaps {s.NodeOverlaps}, through {s.TracesThroughNodes}, one line {s.TracesOnOneLine}, slanted {s.SlantedSegments}, off border {s.EndsOffBorder}, labels {s.LabelHits}");
			}

			crossings += s.Crossings;
			bends += s.Bends;
			edges += s.Edges;
			noCrossing += s.Crossings == 0 ? 1 : 0;
			for (var v = 0; v < g.X.Length; v++)
			{
				Mix(g.X[v]);
				Mix(g.Y[v]);
			}

			foreach (var route in g.Routes)
			{
				foreach (var p in route.Points)
				{
					Mix(p.X);
					Mix(p.Y);
				}
			}
		}
		catch (Exception e)
		{
			threw++;
			if (firstFailures.Count < 12)
			{
				firstFailures.Add($"{d.Id} threw {e.GetType().Name}: {e.Message}");
			}
		}
	}

	if (Environment.GetEnvironmentVariable("LAYOUT_TIMES") is { Length: > 0 } timesPath)
	{
		File.WriteAllLines(timesPath, perDiagram);
	}

	times.Sort();
	Console.WriteLine($"compaction {compaction:0.0}: {count} diagrams laid out, {threw} threw, {tooLarge} over {mostNodes} nodes left out");
	Console.WriteLine($"timed but not scored, for their size: {notScored}");
	Console.WriteLine($"gate: {passed} pass ({100.0 * passed / Math.Max(count, 1):0.0}%). In diagrams: node overlaps {faults[0]}, traces through nodes {faults[1]}, traces on one line {faults[2]}, slanted {faults[3]}, ends off border {faults[4]}, label hits {faults[5]}");
	Console.WriteLine($"no crossing in {100.0 * noCrossing / Math.Max(count, 1):0.0}% of diagrams; {crossings} crossings and {bends} bends on {edges} edges");
	Console.WriteLine($"time: total {times.Sum():0} ms, median {times[times.Count / 2]:0.000} ms, 90th percentile {times[times.Count * 9 / 10]:0.000} ms, 99th {times[times.Count * 99 / 100]:0.00} ms, slowest {slowest.Ms:0.0} ms ({slowest.Id}, {slowest.Nodes} nodes)");
	allocations.Sort();
	Console.WriteLine($"allocated: total {allocations.Sum() / 1048576.0:0} MB, median {allocations[allocations.Count / 2] / 1024.0:0.0} KB, 90th percentile {allocations[allocations.Count * 9 / 10] / 1024.0:0} KB, 99th {allocations[allocations.Count * 99 / 100] / 1024.0:0} KB, most {allocations[^1] / 1024.0:0} KB");
	Console.WriteLine($"most work in one diagram: {most[0]} swaps scored by the search, {most[1]} trades scored by the swap rule, {most[2]} traces tried by the slide rules, {most[3]} segment pairs compared, {most[4]} edge pairs looked at, {most[5]} trace points looked at by the slide rules");
	Console.WriteLine($"by stage, all diagrams: search {stage[0]:0} ms, swap rule {stage[1]:0} ms, coordinates and routes {stage[2]:0} ms, slide rules {stage[3]:0} ms");
	slow.Sort((a, b) => b.Ms.CompareTo(a.Ms));
	foreach (var (ms, text) in slow.Take(6))
	{
		Console.WriteLine($"  slow: {ms:0.0} ms  {text}");
	}

	Console.WriteLine($"hash of every coordinate: {hash:x16}");
	foreach (var line in firstFailures)
	{
		Console.WriteLine("  " + line);
	}

	return;
}

Options[] variants =
[
	new("centred, trunk", SiblingOrder.Declared, ParentPlace.Centred, true),
	new("over first, trunk", SiblingOrder.Declared, ParentPlace.OverFirst, true),
	new("over heaviest, trunk", SiblingOrder.Declared, ParentPlace.OverHeaviest, true),
	new("centred, own ports", SiblingOrder.Declared, ParentPlace.Centred, false),
	new("by id, centred, trunk", SiblingOrder.ById, ParentPlace.Centred, true),
	new("heavy middle, centred, trunk", SiblingOrder.HeavyMiddle, ParentPlace.Centred, true),
	new("spine, own ports", SiblingOrder.Declared, ParentPlace.Spine, false),
	new("spine in the middle, own ports", SiblingOrder.ContinuingMiddle, ParentPlace.Spine, false),
];

// At most three diagrams of a repository, so one project does not dominate.
var perRepo = new Dictionary<string, int>(StringComparer.Ordinal);
var kinds = new SortedDictionary<string, int>(StringComparer.Ordinal);
var forests = new List<(Diagram Diagram, Forest Forest)>();
var all = 0;
foreach (var d in Loader.Load(dataDir))
{
	var seen = perRepo.GetValueOrDefault(d.Repo);
	if (seen >= 3)
	{
		continue;
	}

	perRepo[d.Repo] = seen + 1;
	all++;
	var kind = Forest.Classify(d, out var forest);
	kinds[kind.ToString()] = kinds.GetValueOrDefault(kind.ToString()) + 1;
	if (forest is not null && d.Edges.Count > 0)
	{
		forests.Add((d, forest));
	}
}

Console.WriteLine($"diagrams at three per repository: {all}");
foreach (var (kind, count) in kinds)
{
	Console.WriteLine($"  {kind,-14} {count,6}  {100.0 * count / all:0.0}%");
}

Console.WriteLine($"rooted forests with at least one edge: {forests.Count}");

if (command == "sheet")
{
	WriteSheet(args[2]);
	return;
}

foreach (var half in new[] { "tuning half", "held-out half" })
{
	Console.WriteLine();
	Console.WriteLine($"== {half}");
	Console.WriteLine($"{"variant",-30} {"n",6} {"gate",5} {"cross",6} {"bends/e",8} {"straight",9} {"ink/e",7} {"area x",7} {"width",7} {"centred",8} {"declared",9} {"moved",7} {"move px",8}");
	foreach (var o in variants)
	{
		var n = 0;
		var gateFails = 0;
		var crossings = 0;
		long bends = 0;
		long edges = 0;
		long straight = 0;
		var inks = new List<double>();
		var areaRatios = new List<double>();
		var widths = new List<double>();
		long parents = 0;
		long centred = 0;
		long pairs = 0;
		long inOrder = 0;
		var movedShare = 0.0;
		var movePx = 0.0;
		var stabilityCount = 0;
		var unstable = 0;
		foreach (var (d, f) in forests)
		{
			var held = d.Id[0] >= '8';
			if (held != (half == "held-out half"))
			{
				continue;
			}

			var g = TreeLayout.Layout(d, f, o);
			var again = TreeLayout.Layout(d, f, o);
			if (!g.X.AsSpan().SequenceEqual(again.X) || !g.Y.AsSpan().SequenceEqual(again.Y))
			{
				unstable++;
			}

			var s = Scorer.Measure(d, f, g);
			n++;
			if (!s.PassesGate)
			{
				gateFails++;
			}

			crossings += s.Crossings;
			bends += s.Bends;
			edges += s.Edges;
			straight += s.StraightEdges;
			inks.Add(s.Ink / s.Edges);
			areaRatios.Add(s.Area / s.NodeArea);
			widths.Add(d.Horizontal ? s.Height : s.Width);
			parents += s.Parents;
			centred += s.CentredParents;
			pairs += s.SiblingPairs;
			inOrder += s.SiblingPairsInDeclaredOrder;
			if (Stability(d, f, o, g) is { } moved)
			{
				movedShare += moved.Share;
				movePx += moved.Mean;
				stabilityCount++;
			}
		}

		areaRatios.Sort();
		widths.Sort();
		inks.Sort();
		Console.WriteLine($"{o.Name,-30} {n,6} {gateFails,5} {crossings,6} {(double)bends / edges,8:0.000} {100.0 * straight / edges,8:0.0}% {inks[n / 2],7:0.0} {areaRatios[n / 2],7:0.00} {widths[n / 2],7:0} {100.0 * centred / Math.Max(parents, 1),7:0.0}% {100.0 * inOrder / Math.Max(pairs, 1),8:0.0}% {100.0 * movedShare / Math.Max(stabilityCount, 1),6:0.0}% {movePx / Math.Max(stabilityCount, 1),8:0.0}");
		if (unstable > 0)
		{
			Console.WriteLine($"  {unstable} diagrams gave another drawing on a second run");
		}
	}
}

Console.WriteLine();
Console.WriteLine("gate: diagrams with any fault. cross: crossings in all diagrams. bends/e: bends per edge. straight: edges with no bend.");
Console.WriteLine("ink/e: median over diagrams of drawn line length per edge, a shared stretch counted once. area x: median of drawing area over node area.");
Console.WriteLine("width: median extent across the flow, in px. centred: parents of 2+ children midway between the outer two.");
Console.WriteLine("declared: sibling pairs in declared order. moved, move px: after the last-declared leaf is removed, the share of");
Console.WriteLine("other nodes that moved relative to the first-declared node, and their mean move.");

// Faults by kind for the first variant, to show what the gate caught.
{
	var faults = new int[6];
	foreach (var (d, f) in forests)
	{
		var s = Scorer.Measure(d, f, TreeLayout.Layout(d, f, variants[0]));
		faults[0] += s.NodeOverlaps > 0 ? 1 : 0;
		faults[1] += s.TracesThroughNodes > 0 ? 1 : 0;
		faults[2] += s.TracesOnOneLine > 0 ? 1 : 0;
		faults[3] += s.SlantedSegments > 0 ? 1 : 0;
		faults[4] += s.EndsOffBorder > 0 ? 1 : 0;
		faults[5] += s.LabelHits > 0 ? 1 : 0;
	}

	Console.WriteLine();
	Console.WriteLine($"gate faults of '{variants[0].Name}', in diagrams: node overlaps {faults[0]}, traces through nodes {faults[1]}, traces on one line {faults[2]}, slanted {faults[3]}, ends off border {faults[4]}, label hits {faults[5]}");
}

(double Share, double Mean)? Stability(Diagram d, Forest f, Options o, Drawing g)
{
	if (d.Nodes.Count < 3)
	{
		return null;
	}

	var leaf = -1;
	for (var i = 0; i < d.Nodes.Count; i++)
	{
		if (f.Children[i].Count == 0 && f.Parent[i] >= 0 && (leaf < 0 || d.Nodes[i].Declared > d.Nodes[leaf].Declared))
		{
			leaf = i;
		}
	}

	if (leaf < 0)
	{
		return null;
	}

	var smaller = new Diagram { Id = d.Id, Repo = d.Repo, Direction = d.Direction };
	var map = new int[d.Nodes.Count];
	for (var i = 0; i < d.Nodes.Count; i++)
	{
		map[i] = i == leaf ? -1 : smaller.Nodes.Count;
		if (i != leaf)
		{
			smaller.Nodes.Add(d.Nodes[i]);
		}
	}

	foreach (var e in d.Edges)
	{
		if (e.From != leaf && e.To != leaf)
		{
			smaller.Edges.Add(new Edge { From = map[e.From], To = map[e.To], Line = e.Line, FromEnd = e.FromEnd, ToEnd = e.ToEnd, Label = e.Label, LabelWidth = e.LabelWidth, LabelHeight = e.LabelHeight });
		}
	}

	if (Forest.Classify(smaller, out var forest) != Forest.Kind.Rooted || forest is null)
	{
		return null;
	}

	var after = TreeLayout.Layout(smaller, forest, o);
	var anchor = -1;
	for (var i = 0; i < d.Nodes.Count; i++)
	{
		if (i != leaf && (anchor < 0 || (d.Nodes[i].Declared >= 0 && (d.Nodes[anchor].Declared < 0 || d.Nodes[i].Declared < d.Nodes[anchor].Declared))))
		{
			anchor = i;
		}
	}

	var moved = 0;
	var sum = 0.0;
	var count = 0;
	for (var i = 0; i < d.Nodes.Count; i++)
	{
		if (i == leaf || i == anchor)
		{
			continue;
		}

		var dx = (after.X[map[i]] - after.X[map[anchor]]) - (g.X[i] - g.X[anchor]);
		var dy = (after.Y[map[i]] - after.Y[map[anchor]]) - (g.Y[i] - g.Y[anchor]);
		var distance = Math.Sqrt(dx * dx + dy * dy);
		count++;
		sum += distance;
		if (distance > 0.5)
		{
			moved++;
		}
	}

	return count == 0 ? null : ((double)moved / count, sum / count);
}

void WriteSheet(string path)
{
	var second = args.Length > 3 && args[3] == "spine";
	Options[] shown = second ? [variants[3], variants[6], variants[7]] : [variants[0], variants[1], variants[3], variants[5]];
	var skip = args.Length > 4 ? int.Parse(args[4]) : 0;
	var rows = new List<(Diagram, List<(string, Drawing)>)>();
	var repos = new HashSet<string>(StringComparer.Ordinal);
	foreach (var (d, f) in forests)
	{
		if (rows.Count == 48)
		{
			break;
		}

		if (d.Nodes.Count is < 7 or > 24 || repos.Contains(d.Repo))
		{
			continue;
		}

		var fans = 0;
		var branching = 0;
		foreach (var kids in f.Children)
		{
			fans += kids.Count >= 3 ? 1 : 0;
			branching += kids.Count >= 2 ? 1 : 0;
		}

		if (fans == 0 || branching < 2)
		{
			continue;
		}

		if (skip > 0)
		{
			skip--;
			continue;
		}

		var cells = new List<(string Variants, Drawing Drawing)>();
		var tooLarge = false;
		foreach (var o in shown)
		{
			var g = TreeLayout.Layout(d, f, o);
			tooLarge |= g.Width > 1500 || g.Height > 1100;
			var same = cells.FindIndex(c => c.Drawing.X.AsSpan().SequenceEqual(g.X) && c.Drawing.Y.AsSpan().SequenceEqual(g.Y) && SameRoutes(c.Drawing, g));
			if (same >= 0)
			{
				cells[same] = (cells[same].Variants + "|" + o.Name, cells[same].Drawing);
			}
			else
			{
				cells.Add((o.Name, g));
			}
		}

		if (tooLarge || cells.Count < 2)
		{
			continue;
		}

		// A fixed shuffle from the diagram's id, so no variant always sits in the same column.
		var seed = Convert.ToInt32(d.Id[..6], 16);
		for (var i = cells.Count - 1; i > 0; i--)
		{
			seed = (int)((seed * 1103515245L + 12345) & 0x7fffffff);
			var j = seed % (i + 1);
			(cells[i], cells[j]) = (cells[j], cells[i]);
		}

		repos.Add(d.Repo);
		rows.Add((d, cells));
	}

	var intro = "Each row is one real flowchart drawn in two to four ways. The columns are shuffled, and drawings that came out identical are shown once. Click the drawing you prefer in each row, or leave a row empty when none is better. Then press Copy picks and paste the result back.";
	File.WriteAllText(path, Sheet.Page(rows, intro));
	Console.WriteLine($"wrote {rows.Count} rows to {path}");
}

static bool SameRoutes(Drawing a, Drawing b)
{
	if (a.Routes.Count != b.Routes.Count)
	{
		return false;
	}

	for (var i = 0; i < a.Routes.Count; i++)
	{
		if (!a.Routes[i].Points.SequenceEqual(b.Routes[i].Points))
		{
			return false;
		}
	}

	return true;
}
