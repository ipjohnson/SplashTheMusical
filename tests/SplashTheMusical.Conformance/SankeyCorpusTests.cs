using System.Globalization;
using System.Text;
using SplashTheMusical.Layout.Sankey;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The d3-sankey port against mermaid.js's layout of every accepted sankey case. mermaid draws each node as a rect from
/// d3-sankey's x0 and y0 to its x1 and y1, and each flow as a path from its source's x1 at the link's y0 to its target's
/// x0 at the link's y1, so the boxes file holds both to 3 decimals.
/// </summary>
public class SankeyCorpusTests
{
	private const double Tolerance = 0.01;

	[VerifyTest]
	public void ThePortGivesD3SankeysNodesAndLinks()
	{
		var problems = new List<string>();
		var cases = 0;
		var listed = LedgerFolder.ListedThirdParty();
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot).Where(n => n.Split('/', '\\')[0] == "sankey" && !listed.Lists(n)))
		{
			var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			if (!oracle.Accepted)
			{
				continue;
			}

			cases++;
			var (graph, names) = SankeyCorpusInput.Graph(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
			SankeyLayout.Run(graph, SankeyCorpusInput.Options(oracle.Facts));
			Compare(name, oracle.Boxes.Select(Box.Parse).ToList(), Boxes(graph, names), problems);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void ARefusedCircularCaseThrows()
	{
		var name = "sankey/parser-sankey-004";
		var (graph, _) = SankeyCorpusInput.Graph(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
		OracleFiles.Read(CorpusCheck.CorpusRoot, name).Accepted.Should().BeFalse();
		var thrown = Throws<SankeyException>(() => SankeyLayout.Run(graph, SankeyCorpusInput.Options([])));
		thrown.Message.Should().Be(SankeyException.CircularLink);
	}

	private static List<Box> Boxes(SankeyGraph graph, List<string> names)
	{
		var boxes = new List<Box>();
		foreach (var link in graph.Links)
		{
			var rect = new Rect(link.Source.X1, Math.Min(link.Y0, link.Y1), link.Target.X0 - link.Source.X1, Math.Abs(link.Y1 - link.Y0));
			boxes.Add(new Box("flow", names[link.Source.Index] + " --> " + names[link.Target.Index], rect, ""));
		}

		foreach (var node in graph.Nodes)
		{
			boxes.Add(new Box("node", names[node.Index], new Rect(node.X0, node.Y0, node.X1 - node.X0, node.Y1 - node.Y0), ""));
		}

		return boxes;
	}

	/// <summary>Pairs the boxes by kind and name, and the boxes of one name in the order of their coordinates.</summary>
	private static void Compare(string name, List<Box> expected, List<Box> actual, List<string> problems)
	{
		var mine = actual.ToLookup(b => b.Identity);
		var theirs = expected.ToLookup(b => b.Identity);
		foreach (var group in theirs)
		{
			var a = Ordered(mine[group.Key]);
			var e = Ordered(group);
			if (a.Count != e.Count)
			{
				problems.Add($"{name}: {group.Key.Replace('\t', ' ')}: mermaid has {e.Count}, the port {a.Count}");
				continue;
			}

			for (var i = 0; i < e.Count; i++)
			{
				if (!Near(e[i], a[i]))
				{
					problems.Add($"{name}: {group.Key.Replace('\t', ' ')}: mermaid {e[i]}, the port {a[i]}");
				}
			}
		}

		foreach (var group in mine.Where(g => !theirs.Contains(g.Key)))
		{
			problems.Add($"{name}: {group.Key.Replace('\t', ' ')}: mermaid has none");
		}

		static List<Rect> Ordered(IEnumerable<Box> boxes) =>
			boxes.Select(b => b.Rect).OrderBy(r => r.X).ThenBy(r => r.Y).ThenBy(r => r.Width).ThenBy(r => r.Height).ToList();

		static bool Near(Rect e, Rect a) =>
			Math.Abs(e.X - a.X) <= Tolerance && Math.Abs(e.Y - a.Y) <= Tolerance
			&& Math.Abs(e.Width - a.Width) <= Tolerance && Math.Abs(e.Height - a.Height) <= Tolerance;
	}
}

/// <summary>
/// The d3-sankey input mermaid 12.3.0 builds from a corpus case: its CSV records read as <c>sankey.jison</c> reads them,
/// and the generator's settings from the case's <c>config</c> facts as <c>sankeyRenderer.ts</c> sets them.
/// </summary>
internal static class SankeyCorpusInput
{
	/// <summary>The graph, with the nodes in the order their names first appear, and each node's name by index.</summary>
	internal static (SankeyGraph Graph, List<string> Names) Graph(string source)
	{
		var graph = new SankeyGraph();
		var names = new List<string>();
		var nodes = new Dictionary<string, SankeyNode>(StringComparer.Ordinal);
		foreach (var record in Records(source))
		{
			var from = Node(record[0]);
			var to = Node(record[1]);
			graph.AddLink(from, to, double.Parse(record[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture));
		}

		return (graph, names);

		SankeyNode Node(string name)
		{
			name = name.Trim();
			if (!nodes.TryGetValue(name, out var node))
			{
				node = graph.AddNode();
				nodes.Add(name, node);
				names.Add(name);
			}

			return node;
		}
	}

	/// <summary>The settings of mermaid's <c>d3Sankey()</c> call, from the defaults and the case's <c>config</c> facts.</summary>
	internal static SankeyOptions Options(IEnumerable<string> facts)
	{
		var config = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["width"] = "600",
			["height"] = "400",
			["nodeWidth"] = "10",
			["nodePadding"] = "12",
			["showValues"] = "true",
			["nodeAlignment"] = "\"justify\"",
		};
		foreach (var fact in facts)
		{
			var fields = fact.Split('\t');
			if (fields.Length == 3 && fields[0] == "config" && fields[1].StartsWith("sankey.", StringComparison.Ordinal))
			{
				config[fields[1]["sankey.".Length..]] = fields[2];
			}
		}

		var showValues = config["showValues"] == "true";
		return new SankeyOptions
		{
			X1 = Number(config["width"]),
			Y1 = Number(config["height"]),
			NodeWidth = Number(config["nodeWidth"]),
			NodePadding = Number(config["nodePadding"]) + (showValues ? 15 : 0),
			Align = config["nodeAlignment"] switch
			{
				"\"left\"" => SankeyAlign.Left,
				"\"right\"" => SankeyAlign.Right,
				"\"center\"" => SankeyAlign.Center,
				_ => SankeyAlign.Justify,
			},
		};

		static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// The source, target and value fields of each record after the <c>sankey</c> or <c>sankey-beta</c> line, without the
	/// front matter, the blank lines and the <c>%%</c> comments. A quoted field holds commas, and <c>""</c> in it is a quote.
	/// </summary>
	private static List<string[]> Records(string source)
	{
		var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
		var start = 0;
		if (lines[0].Trim() == "---")
		{
			start = Array.FindIndex(lines, 1, line => line.Trim() == "---") + 1;
		}

		var records = new List<string[]>();
		var header = true;
		foreach (var raw in lines.Skip(start))
		{
			var line = raw.Trim();
			if (line.Length == 0 || line.StartsWith("%%", StringComparison.Ordinal))
			{
				continue;
			}

			if (header)
			{
				header = false;
				continue;
			}

			records.Add(Fields(line));
		}

		return records;
	}

	private static string[] Fields(string line)
	{
		var fields = new List<string>();
		var field = new StringBuilder();
		var i = 0;
		while (i <= line.Length)
		{
			field.Clear();
			if (i < line.Length && line[i] == '"')
			{
				i++;
				while (i < line.Length && !(line[i] == '"' && (i + 1 == line.Length || line[i + 1] != '"')))
				{
					if (line[i] == '"')
					{
						i++;
					}

					field.Append(line[i]);
					i++;
				}

				i++;
			}
			else
			{
				while (i < line.Length && line[i] != ',')
				{
					field.Append(line[i]);
					i++;
				}
			}

			fields.Add(field.ToString());
			i++;
		}

		return [.. fields];
	}
}
