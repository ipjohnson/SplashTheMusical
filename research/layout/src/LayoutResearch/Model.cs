using System.IO.Compression;
using System.Text.Json;

namespace LayoutResearch;

/// <summary>A node of a diagram, with its size as measured from its label and shape before any layout.</summary>
sealed class Node
{
	public string Id = "";
	public string Label = "";
	public string Shape = "";
	public double Width;
	public double Height;
	public int Declared;
}

/// <summary>An edge between two nodes, by index, with its line style, end markers and measured label.</summary>
sealed class Edge
{
	public int From;
	public int To;
	public string Line = "";
	public string ToEnd = "";
	public string FromEnd = "";
	public string Label = "";
	public double LabelWidth;
	public double LabelHeight;
}

/// <summary>A group, such as a subgraph: a frame around its members.</summary>
sealed class Group
{
	public string Id = "";
	public string Label = "";

	/// <summary>The ids of the nodes and groups the group holds directly.</summary>
	public List<string> Members = [];
}

/// <summary>
/// One flowchart as the layout sees it: nodes, edges, groups and the flow direction. It holds sizes and no position.
/// <see cref="Node.Declared"/> keeps the order the author wrote things in, which the layout uses to break ties.
/// </summary>
sealed class Diagram
{
	public List<Group> GroupList = [];

	public string Id = "";
	public string Repo = "";
	public string Direction = "";
	public List<Node> Nodes = [];
	public List<Edge> Edges = [];
	public int Groups;

	/// <summary>Whether an edge ends on something that is not a node, such as a group.</summary>
	public bool ForeignEnds;

	public bool Horizontal => Direction is "LR" or "RL";

	public bool Reversed => Direction is "BT" or "RL";
}

/// <summary>
/// Reads the data set, <c>data/flowcharts-NNN.jsonl.gz</c>, whose format the repository's README describes. A node or a
/// label with no measured size gets an estimate from its text length.
/// </summary>
static class Loader
{
	public static IEnumerable<Diagram> Load(string dataDir)
	{
		foreach (var path in Directory.EnumerateFiles(dataDir, "flowcharts-*.jsonl.gz").Order(StringComparer.Ordinal))
		{
			using var file = File.OpenRead(path);
			using var gz = new GZipStream(file, CompressionMode.Decompress);
			using var reader = new StreamReader(gz);
			while (reader.ReadLine() is { } line)
			{
				if (line.Length > 0)
				{
					yield return Parse(line);
				}
			}
		}
	}

	private static Diagram Parse(string line)
	{
		using var doc = JsonDocument.Parse(line);
		var root = doc.RootElement;
		var d = new Diagram
		{
			Id = root.GetProperty("id").GetString() ?? "",
			Repo = root.GetProperty("repo").GetString() ?? "",
			Direction = root.GetProperty("direction").GetString() ?? "",
			Groups = root.GetProperty("groups").GetArrayLength(),
		};
		foreach (var g in root.GetProperty("groups").EnumerateArray())
		{
			var group = new Group { Id = g.GetProperty("id").GetString() ?? "", Label = g.GetProperty("label").GetString() ?? "" };
			foreach (var m in g.GetProperty("members").EnumerateArray())
			{
				group.Members.Add(m.GetString() ?? "");
			}

			d.GroupList.Add(group);
		}

		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var n in root.GetProperty("nodes").EnumerateArray())
		{
			var node = new Node
			{
				Id = n.GetProperty("id").GetString() ?? "",
				Label = n.GetProperty("label").GetString() ?? "",
				Shape = n.GetProperty("shape").GetString() ?? "",
				Declared = n.GetProperty("declared").GetInt32(),
			};
			if (n.TryGetProperty("width", out var w) && n.TryGetProperty("height", out var h) && w.GetDouble() > 0 && h.GetDouble() > 0)
			{
				node.Width = w.GetDouble();
				node.Height = h.GetDouble();
			}
			else
			{
				node.Width = Math.Max(40, Math.Min(node.Label.Length, 28) * 8.6 + 30);
				node.Height = 54 + 24 * (Math.Max(node.Label.Length, 1) - 1) / 28;
			}

			if (index.TryAdd(node.Id, d.Nodes.Count))
			{
				d.Nodes.Add(node);
			}
		}

		foreach (var e in root.GetProperty("edges").EnumerateArray())
		{
			if (!index.TryGetValue(e.GetProperty("from").GetString() ?? "", out var from) || !index.TryGetValue(e.GetProperty("to").GetString() ?? "", out var to))
			{
				d.ForeignEnds = true;
				continue;
			}

			var edge = new Edge
			{
				From = from,
				To = to,
				Line = e.GetProperty("line").GetString() ?? "",
				FromEnd = e.GetProperty("fromEnd").GetString() ?? "",
				ToEnd = e.GetProperty("toEnd").GetString() ?? "",
				Label = e.GetProperty("label").GetString() ?? "",
			};
			if (edge.Label.Length > 0)
			{
				if (e.TryGetProperty("labelWidth", out var lw) && e.TryGetProperty("labelHeight", out var lh) && lw.GetDouble() > 0)
				{
					edge.LabelWidth = lw.GetDouble();
					edge.LabelHeight = lh.GetDouble();
				}
				else
				{
					edge.LabelWidth = Math.Min(edge.Label.Length, 28) * 7.6 + 6;
					edge.LabelHeight = 21 * (1 + (edge.Label.Length - 1) / 28);
				}
			}

			d.Edges.Add(edge);
		}

		return d;
	}
}
