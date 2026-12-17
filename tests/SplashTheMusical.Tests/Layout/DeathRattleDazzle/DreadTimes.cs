using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// Times <see cref="DreadLayout.Run"/> when <c>STM_DREAD_TIMES</c> is set, and writes the table to
/// .artifacts/dread/times.md: the flowcharts of Fixtures/DeathRattleDazzle/graphs.txt, the diagrams of over 100 nodes of
/// the research data set when <c>STM_DREAD_DATA</c> names its data folder, and seeded dense graphs of
/// <see cref="Dense"/>. Each time is the least of three runs, and a graph's stages are timed apart.
/// </summary>
public class DreadTimes
{
	private const string TimesVariable = "STM_DREAD_TIMES";
	private const string DataVariable = "STM_DREAD_DATA";

	[VerifyTest]
	[AllowNoChecks]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	public void WritesTheTimesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(TimesVariable) is not { Length: > 0 })
		{
			return;
		}

		var folder = Path.Combine(Repository.Root(), ".artifacts", "dread");
		Directory.CreateDirectory(folder);
		var path = Path.Combine(folder, "times.md");
		var report = new StringBuilder();
		void Write(string line)
		{
			report.Append(line).Append('\n');
			File.WriteAllText(path, report.ToString());
		}

		var scratch = new DreadScratch();
		var options = new DreadOptions();
		var corpus = new List<(string Name, DreadInput Input)>();
		foreach (var spec in DreadFixtureTests.Graphs(File.ReadAllText(Path.Combine(Repository.Root(), "tests", "SplashTheMusical.Tests", "Fixtures", "DeathRattleDazzle", "graphs.txt"))))
		{
			corpus.Add((spec[6..spec.IndexOf(" |", StringComparison.Ordinal)], DreadOrderTests.Parse(spec).Input));
		}

		Write("| Set | Graph | Nodes | Edges | Items | Steps | Compared | Slide work | ms | Stages of 1 ms or more |");
		Write("|---|---|---:|---:|---:|---:|---:|---:|---:|---|");
		Table("corpus", corpus, scratch, options, Write, 12);

		if (Environment.GetEnvironmentVariable(DataVariable) is { Length: > 0 } data)
		{
			var all = DataSet(data, 0);
			Table("data", all.Where(d => d.Input.NodeCount > 100).ToList(), scratch, options, Write, 100);

			// One hash of the coordinates of every diagram of up to 100 nodes, at compaction 0, 0.5 and 1.
			var hash = 14695981039346656037UL;
			var small = 0;
			var most = new long[7];
			var reached = new int[6];
			foreach (var (_, input) in all.Where(d => d.Input.NodeCount <= 100))
			{
				small++;
				foreach (var compaction in new[] { 0, 0.5, 1 })
				{
					input.Compaction = compaction;
					hash = (hash ^ DreadFixtureTests.Hash(DreadLayout.Run(input, scratch, options))) * 1099511628211UL;
					long[] counts = [scratch.Steps, scratch.Trades, scratch.Checked, scratch.Compared, scratch.SlideTries, scratch.SlideWork, scratch.ItemCount];
					var items = scratch.ItemCount;
					long[] limits = [options.Steps(items), options.Trades(items), options.Checks(items), options.Compares(items), options.Tries(items), options.Work(items)];
					for (var i = 0; i < most.Length; i++)
					{
						most[i] = Math.Max(most[i], counts[i]);
					}

					for (var i = 0; i < limits.Length; i++)
					{
						reached[i] += counts[i] >= limits[i] ? 1 : 0;
					}
				}
			}

			Write($"\nThe {small} diagrams of up to 100 nodes of the data set hash to {hash:x16}.");
			Write($"Most steps {most[0]}, trades {most[1]}, checked {most[2]}, compared {most[3]}, tries {most[4]}, slide work {most[5]}, items {most[6]}.");
			Write($"Layouts at a limit: steps {reached[0]}, trades {reached[1]}, checked {reached[2]}, compared {reached[3]}, tries {reached[4]}, slide work {reached[5]}.\n");
		}

		var dense = new List<(string Name, DreadInput Input)>();
		foreach (var nodes in new[] { 100, 200, 250, 300, 350, 400, 1000, 2000 })
		{
			dense.Add(($"dense {nodes}", Dense(1, nodes, 3 * nodes, 0)));
			dense.Add(($"dense {nodes} groups", Dense(2, nodes, 3 * nodes, 8)));
		}

		Table("dense", dense, scratch, options, Write, 100);
	}

	/// <summary>
	/// A seeded graph of <paramref name="nodes"/> nodes and <paramref name="edges"/> edges between nodes drawn at random,
	/// with no self loop, in <paramref name="groups"/> groups that hold a third of the nodes, at compaction 0.
	/// </summary>
	internal static DreadInput Dense(int seed, int nodes, int edges, int groups)
	{
		var state = unchecked((uint)seed * 2654435761u + 12345u);
		int Next(int below)
		{
			state = unchecked(state * 1664525u + 1013904223u);
			return (int)((state >> 8) % (uint)below);
		}

		var input = new DreadInput(nodes, edges, groups, 0, 0) { Direction = DreadDirection.TopToBottom };
		for (var g = 0; g < groups; g++)
		{
			input.GroupParent[g] = g > 0 && Next(3) == 0 ? Next(g) : -1;
			input.GroupTitleWidth[g] = 60;
		}

		for (var v = 0; v < nodes; v++)
		{
			input.NodeWidth[v] = 40 + Next(80);
			input.NodeHeight[v] = 20 + Next(30);
			input.NodeGroup[v] = groups > 0 && Next(3) == 0 ? Next(groups) : -1;
		}

		for (var e = 0; e < edges; e++)
		{
			var from = Next(nodes);
			var to = Next(nodes - 1);
			input.EdgeSource[e] = from;
			input.EdgeTarget[e] = to >= from ? to + 1 : to;
			input.EdgeLine[e] = Next(3);
		}

		return input;
	}

	/// <summary>
	/// The diagrams of the data set of <paramref name="folder"/> with at least <paramref name="least"/> nodes, read as
	/// the research code of ipjohnson/SplashTheMusical#824 reads them. An edge that ends on a group ends on its border.
	/// </summary>
	internal static List<(string Name, DreadInput Input)> DataSet(string folder, int least)
	{
		var found = new List<(string, DreadInput)>();
		foreach (var file in Directory.EnumerateFiles(folder, "flowcharts-*.jsonl.gz").Order(StringComparer.Ordinal))
		{
			using var stream = new GZipStream(File.OpenRead(file), CompressionMode.Decompress);
			using var reader = new StreamReader(stream);
			while (reader.ReadLine() is { } line)
			{
				if (line.Length == 0)
				{
					continue;
				}

				using var json = JsonDocument.Parse(line);
				var root = json.RootElement;
				if (root.GetProperty("nodes").GetArrayLength() < least)
				{
					continue;
				}

				found.Add((root.GetProperty("id").GetString()!, Diagram(root)));
			}
		}

		return found;
	}

	private static DreadInput Diagram(JsonElement root)
	{
		var nodeIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		var nodes = new List<JsonElement>();
		foreach (var n in root.GetProperty("nodes").EnumerateArray())
		{
			if (nodeIndex.TryAdd(n.GetProperty("id").GetString()!, nodes.Count))
			{
				nodes.Add(n);
			}
		}

		// Each group's parent is the last group that lists it, and a group comes after its parent.
		var groupIds = new List<string>();
		var groupLabel = new Dictionary<string, string>(StringComparer.Ordinal);
		var parentOf = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var g in root.GetProperty("groups").EnumerateArray())
		{
			var id = g.GetProperty("id").GetString()!;
			if (groupLabel.TryAdd(id, g.GetProperty("label").GetString() ?? ""))
			{
				groupIds.Add(id);
			}

			foreach (var m in g.GetProperty("members").EnumerateArray())
			{
				parentOf[m.GetString()!] = id;
			}
		}

		int Depth(string id)
		{
			var depth = 0;
			while (parentOf.TryGetValue(id, out var up) && groupLabel.ContainsKey(up) && depth < 64)
			{
				id = up;
				depth++;
			}

			return depth;
		}

		var ordered = groupIds.OrderBy(Depth).ThenBy(groupIds.IndexOf).ToList();
		var groupIndex = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var g = 0; g < ordered.Count; g++)
		{
			groupIndex[ordered[g]] = g;
		}

		var edges = new List<(int From, int FromGroup, int To, int ToGroup, int Line, double Width, double Height)>();
		foreach (var e in root.GetProperty("edges").EnumerateArray())
		{
			var from = e.GetProperty("from").GetString()!;
			var to = e.GetProperty("to").GetString()!;
			var fromNode = nodeIndex.GetValueOrDefault(from, -1);
			var toNode = nodeIndex.GetValueOrDefault(to, -1);
			var fromGroup = fromNode < 0 ? groupIndex.GetValueOrDefault(from, -1) : -1;
			var toGroup = toNode < 0 ? groupIndex.GetValueOrDefault(to, -1) : -1;
			if ((fromNode < 0 && fromGroup < 0) || (toNode < 0 && toGroup < 0))
			{
				continue;
			}

			var label = e.GetProperty("label").GetString() ?? "";
			double width = 0;
			double height = 0;
			if (label.Length > 0)
			{
				if (e.TryGetProperty("labelWidth", out var lw) && e.TryGetProperty("labelHeight", out var lh) && lw.GetDouble() > 0)
				{
					width = lw.GetDouble();
					height = lh.GetDouble();
				}
				else
				{
					width = Math.Min(label.Length, 28) * 7.6 + 6;
					height = 21 * (1 + (label.Length - 1) / 28);
				}
			}

			var line = e.GetProperty("line").GetString() switch
			{
				"dotted" => 1,
				"thick" => 2,
				"invisible" => 3,
				_ => 0,
			};
			edges.Add((fromNode, fromGroup, toNode, toGroup, line, width, height));
		}

		var input = new DreadInput(nodes.Count, edges.Count, ordered.Count, 0, 0)
		{
			Direction = root.GetProperty("direction").GetString() switch
			{
				"LR" => DreadDirection.LeftToRight,
				"RL" => DreadDirection.RightToLeft,
				"BT" => DreadDirection.BottomToTop,
				_ => DreadDirection.TopToBottom,
			},
		};
		for (var g = 0; g < ordered.Count; g++)
		{
			var parent = parentOf.TryGetValue(ordered[g], out var up) ? groupIndex.GetValueOrDefault(up, -1) : -1;
			input.GroupParent[g] = parent < g ? parent : -1;
			input.GroupTitleWidth[g] = groupLabel[ordered[g]].Length * 13 * 0.56;
		}

		for (var v = 0; v < nodes.Count; v++)
		{
			var n = nodes[v];
			var label = n.GetProperty("label").GetString() ?? "";
			if (n.TryGetProperty("width", out var w) && n.TryGetProperty("height", out var h) && w.GetDouble() > 0 && h.GetDouble() > 0)
			{
				input.NodeWidth[v] = w.GetDouble();
				input.NodeHeight[v] = h.GetDouble();
			}
			else
			{
				input.NodeWidth[v] = Math.Max(40, Math.Min(label.Length, 28) * 8.6 + 30);
				input.NodeHeight[v] = 54 + 24 * (Math.Max(label.Length, 1) - 1) / 28;
			}

			input.NodeDeclared[v] = n.GetProperty("declared").GetInt32();
			input.NodeGroup[v] = parentOf.TryGetValue(n.GetProperty("id").GetString()!, out var group) ? groupIndex.GetValueOrDefault(group, -1) : -1;
		}

		for (var e = 0; e < edges.Count; e++)
		{
			var (from, fromGroup, to, toGroup, line, width, height) = edges[e];
			input.EdgeSource[e] = from;
			input.EdgeSourceGroup[e] = fromGroup;
			input.EdgeTarget[e] = to;
			input.EdgeTargetGroup[e] = toGroup;
			input.EdgeLine[e] = line;
			var slot = e * DreadInput.LabelSlots + DreadInput.CentreLabel;
			input.LabelShown[slot] = width > 0;
			input.LabelWidth[slot] = width;
			input.LabelHeight[slot] = height;
		}

		input.Validate();
		return input;
	}

	/// <summary>Times each graph, writes the <paramref name="rows"/> slowest as rows and a row of the set's totals.</summary>
	private static void Table(string set, List<(string Name, DreadInput Input)> graphs, DreadScratch scratch, DreadOptions options, Action<string> write, int rows)
	{
		var timed = new List<(string Name, DreadInput Input, double Ms, string Row)>();
		foreach (var (name, input) in graphs)
		{
			var best = double.MaxValue;
			var stages = "";
			string? failed = null;
			for (var run = 0; run < 3; run++)
			{
				var (ms, slowest, fault) = Time(input, scratch, options);
				failed = fault;
				if (ms < best)
				{
					best = ms;
					stages = slowest;
				}

				if (fault is not null || ms > 2000)
				{
					break;
				}
			}

			var row = failed is not null
				? $"| {set} | {name} | {input.NodeCount} | {input.EdgeCount} | | | | | {F(best)} | {failed} |"
				: $"| {set} | {name} | {input.NodeCount} | {input.EdgeCount} | {scratch.ItemCount} | {scratch.Steps} | {scratch.Compared} | {scratch.SlideWork} | {F(best)} | {stages} |";
			timed.Add((name, input, best, row));
			if (set == "dense")
			{
				write(row);
			}
		}

		if (set != "dense")
		{
			foreach (var t in timed.OrderByDescending(t => t.Ms).Take(rows))
			{
				write(t.Row);
			}
		}

		var times = timed.Select(t => t.Ms).Order().ToList();
		write($"| {set} | all {times.Count}: total {F(times.Sum())}, median {F(times[times.Count / 2])}, 90th {F(times[times.Count * 9 / 10])}, most {F(times[^1])} | | | | | | | | |");
		var small = timed.Where(t => t.Input.NodeCount <= 100).Select(t => t.Ms).ToList();
		if (small.Count > 0 && small.Count < times.Count)
		{
			write($"| {set} | up to 100 nodes, {small.Count}: most {F(small.Max())} | | | | | | | | |");
		}
	}

	/// <summary>The time of one layout, its slowest stage, and the type of an exception it ended with.</summary>
	private static (double Ms, string Slowest, string? Fault) Time(DreadInput input, DreadScratch scratch, DreadOptions options)
	{
		var watch = Stopwatch.StartNew();
		try
		{
			if (scratch.Forest.Classify(input) == DreadForestKind.Rooted)
			{
				DreadLayout.Run(input, scratch, options);
				return (watch.Elapsed.TotalMilliseconds, "tree", null);
			}

			var work = DreadEnds.Work(input, scratch);
			var stages = new (string Name, Action Run)[]
			{
				("bands", () => DreadBands.Run(work, scratch)),
				("cycles", () => DreadCycles.Run(work, scratch)),
				("ranks", () => DreadRanks.Run(work, scratch)),
				("items", () => DreadItems.Run(work, scratch, options)),
				("order", () => DreadOrder.Run(work, scratch, options)),
				("ports", () => DreadPorts.Run(work, scratch)),
				("cross", () => DreadCross.Run(work, scratch)),
				("tracks", () => DreadTracks.Run(work, scratch, options)),
			};
			var result = scratch.Start(work);
			var slowest = "";
			void Stage(string name, Action run)
			{
				var at = watch.Elapsed.TotalMilliseconds;
				run();
				var took = watch.Elapsed.TotalMilliseconds - at;
				if (took >= 1)
				{
					slowest += $"{(slowest.Length > 0 ? ", " : "")}{name} {took:0}";
				}
			}

			foreach (var (name, run) in stages)
			{
				Stage(name, run);
			}

			Stage("routes", () => DreadRoutes.Run(work, scratch, result));
			Stage("slides", () => DreadSlides.Run(work, scratch, result, options));
			return (watch.Elapsed.TotalMilliseconds, slowest, null);
		}
		catch (Exception e)
		{
			return (watch.Elapsed.TotalMilliseconds, "", e.GetType().Name);
		}
	}

	private static string F(double ms) => ms.ToString("0.###", CultureInfo.InvariantCulture);
}
