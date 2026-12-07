using System.Globalization;
using SplashTheMusical.Layout.Swimlane;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Replays every swimlane layout the oracle recorded in the <c>.swimlane.txt</c> files through the port in
/// <c>src/SplashTheMusical.Layout/Swimlane</c>. Every node's box after the direction transform is compared with the
/// <c>placed</c> lines, and every box but an edge label's after the title band passes, given mermaid's routes, with
/// the <c>place</c> lines, within 0.01. An edge label moves onto its routed edge after that, which the port does not
/// do. <c>tools/oracle/README.md</c> describes the format.
/// </summary>
public class SwimlaneReplayTests
{
	private const double Tolerance = 0.01;

	[Test]
	public void BoxesMatchEveryRecordedLayout()
	{
		var layouts = 0;
		var problems = new List<string>();
		foreach (var file in Files(CorpusCheck.CorpusRoot))
		{
			foreach (var record in Read(Path.Combine(CorpusCheck.CorpusRoot, file)))
			{
				layouts++;
				problems.AddRange(Compare(record).Select(problem => $"{file} layout {record.Number}: {problem}"));
			}
		}

		layouts.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(40))}");
	}

	[Test]
	public void ReaderRefusesALaneRole()
	{
		var path = Path.Combine(Path.GetTempPath(), $"stm-swimlane-{Guid.NewGuid():N}.swimlane.txt");
		File.WriteAllText(path, "layout\t1\nnode\tA\t\tgroup\t10\t10\t8\t\t\tpool\n");
		try
		{
			Throws<InvalidDataException>(() => Read(path));
		}
		finally
		{
			File.Delete(path);
		}
	}

	private static IEnumerable<string> Compare(SwimlaneRecord record)
	{
		var graph = record.Graph();
		var proceeds = SwimlaneLayout.Place(graph, record.Options);
		var byId = graph.Nodes.ToDictionary(n => n.Id, StringComparer.Ordinal);
		foreach (var problem in Boxes("placed", record.Placed, byId, includeLabels: true))
		{
			yield return problem;
		}

		foreach (var edge in graph.Edges)
		{
			if (record.Routes.TryGetValue(edge.Id, out var points))
			{
				edge.Points = [.. points];
			}
		}

		if (proceeds && record.Routes.Count > 0)
		{
			SwimlaneTitleBands.Apply(graph, record.Options.Direction);
		}

		foreach (var problem in Boxes("place", record.Place, byId, includeLabels: false))
		{
			yield return problem;
		}
	}

	private static IEnumerable<string> Boxes(string kind, List<RecordedBox> expected, Dictionary<string, SwimlaneNode> byId, bool includeLabels)
	{
		foreach (var box in expected)
		{
			if (!byId.TryGetValue(box.Id, out var node))
			{
				yield return $"{kind} {box.Id}: no such node";
				continue;
			}

			if (node.IsEdgeLabel && !includeLabels)
			{
				continue;
			}

			if (!Close(node.X, box.X) || !Close(node.Y, box.Y) || !Close(node.Width, box.Width) || !Close(node.Height, box.Height))
			{
				yield return string.Create(CultureInfo.InvariantCulture,
					$"{kind} {box.Id}: expected {box.X},{box.Y} {box.Width}x{box.Height}, got {node.X},{node.Y} {node.Width}x{node.Height}");
			}
		}
	}

	private static bool Close(double? actual, double? expected) => (actual, expected) switch
	{
		(null, null) => true,
		({ } a, { } e) when double.IsNaN(a) && double.IsNaN(e) => true,
		({ } a, { } e) => Math.Abs(a - e) <= Tolerance,
		_ => false,
	};

	internal sealed record RecordedBox(string Id, double? X, double? Y, double? Width, double? Height);

	internal sealed class SwimlaneRecord
	{
		public int Number { get; init; }

		public SwimlaneOptions Options { get; set; } = new();

		public List<string[]> NodeLines { get; } = [];

		public List<string[]> EdgeLines { get; } = [];

		public List<RecordedBox> Placed { get; } = [];

		public Dictionary<string, List<SwimlanePoint>> Routes { get; } = new(StringComparer.Ordinal);

		public List<RecordedBox> Place { get; } = [];

		/// <summary>A new graph of the recorded input, so each replay starts from mermaid's input.</summary>
		public SwimlaneGraph Graph()
		{
			var graph = new SwimlaneGraph();
			foreach (var f in NodeLines)
			{
				var flags = RecordFields.Field(f, 3).Split(',');
				graph.Nodes.Add(new SwimlaneNode
				{
					Id = RecordFields.Field(f, 1),
					ParentId = RecordFields.Text(f, 2),
					IsGroup = flags.Contains("group"),
					IsEdgeLabel = flags.Contains("edge-label"),
					Width = RecordFields.Number(f, 4),
					Height = RecordFields.Number(f, 5),
					Padding = RecordFields.Number(f, 6),
					X = RecordFields.Number(f, 7),
					Y = RecordFields.Number(f, 8),
				});
			}

			foreach (var f in EdgeLines)
			{
				graph.Edges.Add(new SwimlaneEdge
				{
					Id = RecordFields.Field(f, 1),
					Start = RecordFields.Text(f, 2),
					End = RecordFields.Text(f, 3),
					IsLayoutOnly = RecordFields.Field(f, 4) == "layout-only",
					LabelNodeId = RecordFields.Text(f, 5),
				});
			}

			return graph;
		}
	}

	internal static IEnumerable<string> Files(string corpus) =>
		Directory.EnumerateFiles(corpus, "*.swimlane.txt", SearchOption.AllDirectories)
			.Select(path => Path.GetRelativePath(corpus, path).Replace('\\', '/'))
			.Order(StringComparer.Ordinal);

	internal static List<SwimlaneRecord> Read(string path)
	{
		var records = new List<SwimlaneRecord>();
		var inResult = false;
		foreach (var line in File.ReadLines(path))
		{
			if (line.Length == 0 || line.StartsWith('#'))
			{
				continue;
			}

			var f = line.Split('\t');
			if (f[0] == "layout")
			{
				records.Add(new SwimlaneRecord { Number = int.Parse(f[1], CultureInfo.InvariantCulture) });
				inResult = false;
				continue;
			}

			var record = records.Count > 0 ? records[^1] : throw new InvalidDataException($"{path}: a {f[0]} line before any layout line");
			switch (f[0])
			{
				case "option":
					record.Options = Option(record.Options, RecordFields.Field(f, 1), RecordFields.Text(f, 2));
					break;
				case "node":
					if (RecordFields.Text(f, 9) is not null || RecordFields.Text(f, 10) is not null || RecordFields.Text(f, 11) is not null)
					{
						throw new InvalidDataException($"{path}: node {RecordFields.Field(f, 1)} has a lane role or an anchor, which the port does not read");
					}

					record.NodeLines.Add(f);
					break;
				case "edge":
					record.EdgeLines.Add(f);
					break;
				case "placed":
					record.Placed.Add(Box(f));
					break;
				case "route":
					record.Routes[RecordFields.Field(f, 1)] = [.. RecordFields.Points(RecordFields.Field(f, 2)).Select(p => new SwimlanePoint(p.X, p.Y))];
					break;
				case "result":
					inResult = true;
					break;
				case "place" when inResult:
					record.Place.Add(Box(f));
					break;
				default:
					throw new InvalidDataException($"{path}: unknown line {f[0]}");
			}
		}

		return records;
	}

	private static RecordedBox Box(string[] f) =>
		new(RecordFields.Field(f, 1), RecordFields.Number(f, 2), RecordFields.Number(f, 3), RecordFields.Number(f, 4), RecordFields.Number(f, 5));

	private static SwimlaneOptions Option(SwimlaneOptions options, string name, string? value) => name switch
	{
		"direction" => options with { Direction = value ?? "TB" },
		"nodeSpacing" => value is null ? options : options with { NodeGap = RecordFields.ParseNumber(value) },
		"rankSpacing" => value is null ? options : options with { LayerGap = RecordFields.ParseNumber(value) },
		"ignoreCrossLaneEdges" => value is null ? options : options with { IgnoreCrossLaneEdges = value == "true" },
		"optimizeRanksByCrossings" => value is null ? options : options with { OptimizeRanksByCrossings = value == "true" },
		"automaticLaneOrdering" => value is null ? options : options with { AutomaticLaneOrdering = value == "true" },
		_ => throw new InvalidDataException($"unknown swimlane option {name}"),
	};
}
