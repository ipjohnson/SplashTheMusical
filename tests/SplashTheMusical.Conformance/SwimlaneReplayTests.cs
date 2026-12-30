using System.Globalization;
using SplashTheMusical.Layout.Swimlane;

namespace SplashTheMusical.Conformance;

/// <summary>
/// Replays every swimlane layout the oracle recorded in the <c>.swimlane.txt</c> files through the port in
/// <c>src/SplashTheMusical.Layout/Swimlane</c>. Every node's box after the direction transform is compared with the
/// <c>placed</c> lines, and every box but an edge label's after the title band passes, given mermaid's routes, with
/// the <c>place</c> lines, within 0.01. <see cref="RoutesMatchEveryRecordedLayout"/> routes the edges too.
/// <c>tools/oracle/README.md</c> describes the format.
/// </summary>
public class SwimlaneReplayTests
{
	private const double Tolerance = 0.01;

	[VerifyTest]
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

	/// <summary>
	/// Runs the whole layout on each recorded input, with each node's shape from the case's facts file, and compares
	/// every route with the <c>route</c> lines and every box with the <c>place</c> lines, within 0.01.
	/// </summary>
	[VerifyTest]
	public void RoutesMatchEveryRecordedLayout()
	{
		var layouts = 0;
		var problems = new List<string>();
		foreach (var file in Files(CorpusCheck.CorpusRoot))
		{
			var path = Path.Combine(CorpusCheck.CorpusRoot, file);
			var shapes = Shapes(path[..^".swimlane.txt".Length] + ".facts.txt");
			foreach (var record in Read(path))
			{
				layouts++;
				problems.AddRange(CompareRoutes(record, shapes).Select(problem => $"{file} layout {record.Number}: {problem}"));
			}
		}

		layouts.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{string.Join('\n', problems.Take(40))}");
	}

	/// <summary>
	/// In the cases whose old routes ran straight through the nodes between their ends, no route crosses the inside of
	/// a node other than its own two, and no two routes run along one track.
	/// </summary>
	[VerifyTest]
	[Row("swimlanes/e2e-swimlanes-pr-check-15-border-hugging.swimlane.txt")]
	[Row("swimlanes/e2e-swimlanes-pr-check-15-border-hugging-lr.swimlane.txt")]
	[Row("swimlanes/e2e-swimlanes-pr-check-pebr-2-edge-intrudes-lane-label.swimlane.txt")]
	public void RoutesKeepOffOtherNodesAndTracks(string file)
	{
		var path = Path.Combine(CorpusCheck.CorpusRoot, file);
		var shapes = Shapes(path[..^".swimlane.txt".Length] + ".facts.txt");
		var problems = new List<string>();
		foreach (var record in Read(path))
		{
			var graph = record.Graph(shapes);
			SwimlaneLayout.Run(graph, record.Options);
			var boxes = graph.Nodes.Where(n => !n.IsGroup && !n.IsEdgeLabel).ToList();
			var routes = graph.Edges.Where(e => e.Points is { Count: >= 2 }).ToList();
			foreach (var edge in routes)
			{
				foreach (var (a, b) in Segments(edge))
				{
					foreach (var node in boxes.Where(n => n.Id != edge.Start && n.Id != edge.End))
					{
						var halfWidth = (node.Width ?? 0) / 2;
						var halfHeight = (node.Height ?? 0) / 2;
						if (Math.Max(a.X, b.X) > node.X - halfWidth && Math.Min(a.X, b.X) < node.X + halfWidth
							&& Math.Max(a.Y, b.Y) > node.Y - halfHeight && Math.Min(a.Y, b.Y) < node.Y + halfHeight)
						{
							problems.Add($"{edge.Id} crosses node {node.Id}");
						}
					}

					foreach (var other in routes.Where(o => !ReferenceEquals(o, edge)))
					{
						foreach (var (c, d) in Segments(other))
						{
							if (SharedTrack(a, b, c, d) > 1)
							{
								problems.Add($"{edge.Id} runs along {other.Id}");
							}
						}
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems.Distinct())}");
	}

	private static IEnumerable<(SwimlanePoint A, SwimlanePoint B)> Segments(SwimlaneEdge edge) =>
		edge.Points!.Zip(edge.Points!.Skip(1));

	private static double SharedTrack(SwimlanePoint a, SwimlanePoint b, SwimlanePoint c, SwimlanePoint d)
	{
		if (Math.Abs(a.Y - b.Y) < 0.01 && Math.Abs(c.Y - d.Y) < 0.01 && Math.Abs(a.Y - c.Y) < 0.01)
		{
			return Math.Min(Math.Max(a.X, b.X), Math.Max(c.X, d.X)) - Math.Max(Math.Min(a.X, b.X), Math.Min(c.X, d.X));
		}

		if (Math.Abs(a.X - b.X) < 0.01 && Math.Abs(c.X - d.X) < 0.01 && Math.Abs(a.X - c.X) < 0.01)
		{
			return Math.Min(Math.Max(a.Y, b.Y), Math.Max(c.Y, d.Y)) - Math.Max(Math.Min(a.Y, b.Y), Math.Min(c.Y, d.Y));
		}

		return 0;
	}

	[VerifyTest]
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

	private static IEnumerable<string> CompareRoutes(SwimlaneRecord record, Dictionary<string, string> shapes)
	{
		var graph = record.Graph(shapes);
		SwimlaneLayout.Run(graph, record.Options);
		var edges = graph.Edges.ToDictionary(e => e.Id, StringComparer.Ordinal);
		foreach (var (id, expected) in record.Routes)
		{
			var actual = edges.GetValueOrDefault(id)?.Points ?? [];
			if (actual.Count != expected.Count || actual.Zip(expected).Any(pair => !Close(pair.First.X, pair.Second.X) || !Close(pair.First.Y, pair.Second.Y)))
			{
				yield return $"route {id}: expected {string.Join(' ', expected)}, got {string.Join(' ', actual)}";
			}
		}

		var byId = graph.Nodes.ToDictionary(n => n.Id, StringComparer.Ordinal);
		foreach (var problem in Boxes("place", record.Place, byId, includeLabels: true))
		{
			yield return problem;
		}
	}

	/// <summary>
	/// Each node's shape in the layout data, from the <c>node</c> lines of a facts file. A facts file writes a shape's
	/// short name, and the layout data the vertex type, which for the corpus's <c>{}</c> and <c>{{}}</c> nodes is
	/// <c>diamond</c> and <c>hexagon</c>.
	/// </summary>
	private static Dictionary<string, string> Shapes(string factsPath)
	{
		var shapes = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var line in File.ReadLines(factsPath))
		{
			var f = line.Split('\t');
			if (f[0] == "node" && RecordFields.Text(f, 3) is { } shape)
			{
				shapes[RecordFields.Field(f, 1)] = shape switch
				{
					"diam" => "diamond",
					"hex" => "hexagon",
					_ => shape,
				};
			}
		}

		return shapes;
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

		/// <summary>
		/// A new graph of the recorded input, so each replay starts from mermaid's input, with each node's shape from
		/// <paramref name="shapes"/>.
		/// </summary>
		public SwimlaneGraph Graph(Dictionary<string, string>? shapes = null)
		{
			var graph = new SwimlaneGraph();
			foreach (var f in NodeLines)
			{
				var flags = RecordFields.Field(f, 3).Split(',');
				var id = RecordFields.Field(f, 1);
				graph.Nodes.Add(new SwimlaneNode
				{
					Id = id,
					Shape = shapes?.GetValueOrDefault(id),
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

	/// <summary><paramref name="options"/> with the option <paramref name="name"/> set to <paramref name="value"/>.</summary>
	private static SwimlaneOptions Option(SwimlaneOptions options, string name, string? value)
	{
		if (name is not ("direction" or "nodeSpacing" or "rankSpacing" or "ignoreCrossLaneEdges" or "optimizeRanksByCrossings" or "automaticLaneOrdering"))
		{
			throw new InvalidDataException($"unknown swimlane option {name}");
		}

		double Number(string option, double current) => name == option && value is not null ? RecordFields.ParseNumber(value) : current;
		bool Flag(string option, bool current) => name == option && value is not null ? value == "true" : current;
		return new SwimlaneOptions
		{
			Direction = name == "direction" ? value ?? "TB" : options.Direction,
			NodeGap = Number("nodeSpacing", options.NodeGap),
			LayerGap = Number("rankSpacing", options.LayerGap),
			IgnoreCrossLaneEdges = Flag("ignoreCrossLaneEdges", options.IgnoreCrossLaneEdges),
			OptimizeRanksByCrossings = Flag("optimizeRanksByCrossings", options.OptimizeRanksByCrossings),
			AutomaticLaneOrdering = Flag("automaticLaneOrdering", options.AutomaticLaneOrdering),
		};
	}
}
