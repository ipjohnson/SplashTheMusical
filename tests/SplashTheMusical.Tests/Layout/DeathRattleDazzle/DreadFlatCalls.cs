using System.Globalization;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// One call the pinned <c>@mermaid-js/core</c> made to its flat <c>layered</c>, as <c>mise run death-rattle-dazzle-fixture</c> records
/// it in Fixtures/DeathRattleDazzle/flat.txt: what it was given and what it wrote back.
/// </summary>
internal sealed class DreadFlatCall
{
	public required string Name { get; init; }

	public required DreadLevel Given { get; init; }

	/// <summary>The options the call was given.</summary>
	public required DreadOptions Options { get; init; }

	/// <summary>Where each node was put, across the flow and along it.</summary>
	public required double[] NodeX { get; init; }

	public required double[] NodeY { get; init; }

	public required double[] LabelX { get; init; }

	public required double[] LabelY { get; init; }

	/// <summary>The points of each edge's route.</summary>
	public required double[][] Points { get; init; }

	public double Width { get; init; }

	public double Height { get; init; }

	/// <summary>The rank each node was given.</summary>
	public required int[] Rank { get; init; }

	/// <summary>Whether each edge was turned.</summary>
	public required bool[] Turned { get; init; }

	/// <summary>The items of every rank in order after crossing reduction, or null where the call does not record it.</summary>
	public int[]? Order { get; init; }

	/// <summary>The place of every item across the flow after <c>position</c>, or null.</summary>
	public double[]? Places { get; init; }

	/// <summary>The place of every item once the ends have settled and the ports are in line, or null.</summary>
	public double[]? Settled { get; init; }

	/// <summary>Where each segment leaves its upper item then, or null.</summary>
	public double[]? FromOffset { get; init; }

	/// <summary>Where each segment reaches its lower item then, or null.</summary>
	public double[]? ToOffset { get; init; }
}

internal static class DreadFlatCalls
{
	public static string FixturePath(string file) => Path.Combine(AppContext.BaseDirectory, "Fixtures", "DeathRattleDazzle", file);

	public static List<DreadFlatCall> Read()
	{
		var calls = new List<DreadFlatCall>();
		var lines = File.ReadAllText(FixturePath("flat.txt")).ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
		var at = 0;
		while (at < lines.Length)
		{
			var name = lines[at++]["call ".Length..];
			var opt = lines[at++].Split(' ');
			var result = Array.Empty<string>();
			var nodes = new List<string>();
			var edges = new List<string>();
			int[]? groupOf = null;
			int[]? groupParent = null;
			int[]? order = null;
			double[]? places = null;
			double[]? settled = null;
			double[]? fromOffset = null;
			double[]? toOffset = null;
			for (; at < lines.Length && !lines[at].StartsWith("call ", StringComparison.Ordinal); at++)
			{
				var line = lines[at];
				switch (line[0])
				{
					case 'n': nodes.Add(line); break;
					case 'e': edges.Add(line); break;
					case 'o': order = Ints(line[2..], ' '); break;
					case 'r': result = line.Split(' '); break;
					case 'x': places = Doubles(line[2..]); break;
					case 'p': settled = Doubles(line[2..]); break;
					case 'f': fromOffset = Doubles(line.Length > 2 ? line[2..] : ""); break;
					case 't': toOffset = Doubles(line.Length > 2 ? line[2..] : ""); break;
					case 'g':
						var parts = line["groups ".Length..].Split(" | ");
						groupOf = Ints(parts[0], ',');
						groupParent = Ints(parts[1], ',');
						break;
				}
			}

			var level = new DreadLevel(nodes.Count, edges.Count);
			var rank = new int[nodes.Count];
			var turned = new bool[edges.Count];
			var nodeX = new double[nodes.Count];
			var nodeY = new double[nodes.Count];
			var labelX = new double[edges.Count];
			var labelY = new double[edges.Count];
			var points = new double[edges.Count][];
			for (var i = 0; i < nodes.Count; i++)
			{
				var sides = nodes[i].Split(" | ");
				var f = sides[0].Split(' ');
				level.NodeWidth[i] = D(f[1]);
				level.NodeHeight[i] = D(f[2]);
				level.NodeKind[i] = int.Parse(f[3], CultureInfo.InvariantCulture);
				level.NodePin[i] = (int)D(f[4]);
				level.NodeHint[i] = D(f[5]);
				level.NodeKey[i] = D(f[6]);
				level.NodeSpan[i] = D(f[7]);
				level.NodeBias[i] = D(f[8]);
				var placed = sides[1].Split(' ');
				nodeX[i] = D(placed[0]);
				nodeY[i] = D(placed[1]);
				rank[i] = int.Parse(placed[2], CultureInfo.InvariantCulture);
			}

			for (var i = 0; i < edges.Count; i++)
			{
				var sides = edges[i].Split(" | ");
				var f = sides[0].Split(' ');
				level.EdgeTail[i] = int.Parse(f[1], CultureInfo.InvariantCulture);
				level.EdgeHead[i] = int.Parse(f[2], CultureInfo.InvariantCulture);
				level.EdgeMinLen[i] = D(f[3]);
				level.EdgeLabelWidth[i] = D(f[4]);
				level.EdgeLabelHeight[i] = D(f[5]);
				level.EdgeTailOffset[i] = D(f[6]);
				level.EdgeHeadOffset[i] = D(f[7]);
				level.EdgeTailHeld[i] = f[8] == "1";
				level.EdgeHeadHeld[i] = f[9] == "1";
				level.EdgeTailEnd[i] = D(f[10]);
				level.EdgeHeadEnd[i] = D(f[11]);
				level.EdgeHeads[i] = (int)D(f[12]);
				level.EdgePort[i] = f[13] == "1";
				var drawn = sides[1].Split(' ');
				turned[i] = drawn[0] == "1";
				labelX[i] = D(drawn[1]);
				labelY[i] = D(drawn[2]);
				points[i] = Doubles(edges[i][(edges[i].LastIndexOf('|') + 1)..].Trim());
			}

			calls.Add(new DreadFlatCall
			{
				Name = name,
				Given = level,
				Options = new DreadOptions
				{
					NodeSep = D(opt[1]),
					EdgeSep = D(opt[2]),
					RankSep = D(opt[3]),
					PortSep = D(opt[4]),
					Tracks = opt[5] == "1",
					Straight = opt[6] == "1",
					Apart = opt[7] == "1",
					HeadRoom = opt[8] == "-" ? 0 : D(opt[8]),
					OrderOnly = opt[9] == "1",
					GroupOf = groupOf,
					GroupParent = groupParent,
				},
				NodeX = nodeX,
				NodeY = nodeY,
				LabelX = labelX,
				LabelY = labelY,
				Points = points,
				Width = result.Length > 2 ? D(result[1]) : 0,
				Height = result.Length > 2 ? D(result[2]) : 0,
				Rank = rank,
				Turned = turned,
				Order = order,
				Places = places,
				Settled = settled,
				FromOffset = fromOffset,
				ToOffset = toOffset,
			});
		}

		return calls;
	}

	private static double D(string text) => text == "NaN" ? double.NaN : double.Parse(text, CultureInfo.InvariantCulture);

	private static int[] Ints(string text, char separator)
	{
		if (text.Length == 0)
		{
			return [];
		}

		var fields = text.Split(separator);
		var values = new int[fields.Length];
		for (var i = 0; i < fields.Length; i++)
		{
			values[i] = int.Parse(fields[i], CultureInfo.InvariantCulture);
		}

		return values;
	}

	private static double[] Doubles(string text)
	{
		if (text.Length == 0)
		{
			return [];
		}

		var fields = text.Split(' ');
		var values = new double[fields.Length];
		for (var i = 0; i < fields.Length; i++)
		{
			values[i] = D(fields[i]);
		}

		return values;
	}
}
