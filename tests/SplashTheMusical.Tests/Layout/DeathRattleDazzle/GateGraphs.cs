using System.Globalization;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// The graphs of Fixtures/DeathRattleDazzle/graphs.txt, the corpus's flowcharts with STM's measured sizes, as <see cref="DreadGate"/>
/// reads them. The file, its lines and the gate come from the research of ipjohnson/SplashTheMusical#824, which the
/// first engine of <c>layout: dread</c> was written from.
/// </summary>
internal static class GateGraphs
{
	/// <summary>The specs of the graphs, each from its <c>graph</c> line, without the comment lines.</summary>
	internal static List<string> Graphs(string text)
	{
		var specs = new List<string>();
		foreach (var line in text.ReplaceLineEndings("\n").Split('\n'))
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			if (line.StartsWith("graph ", StringComparison.Ordinal))
			{
				specs.Add(line + "\n");
			}
			else
			{
				specs[^1] += line + "\n";
			}
		}

		return specs;
	}

	internal static GateInput Parse(string spec)
	{
		var lines = spec.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
		var head = lines[0].Split(' ');
		var bar = Array.IndexOf(head, "|");
		var groups = 0;
		var nodes = 0;
		var edges = 0;
		foreach (var line in lines)
		{
			groups += line[0] == 'g' && line[1] == ' ' ? 1 : 0;
			nodes += line[0] == 'n' ? 1 : 0;
			edges += line[0] == 'e' ? 1 : 0;
		}

		var input = new GateInput(nodes, edges, groups, 0, 0)
		{
			Direction = head[bar + 1] switch
			{
				"TB" => GateDirection.TopToBottom,
				"BT" => GateDirection.BottomToTop,
				"LR" => GateDirection.LeftToRight,
				_ => GateDirection.RightToLeft,
			},
			Compaction = D(head[bar + 2]),
		};
		int g = 0, v = 0, e = 0;
		foreach (var line in lines[1..])
		{
			var f = line.Split(' ');
			switch (f[0])
			{
				case "g":
					input.GroupParent[g] = int.Parse(f[1], CultureInfo.InvariantCulture);

					// A title of that many characters, as the research code measures one.
					input.GroupTitleWidth[g++] = f.Length > 2 ? int.Parse(f[2], CultureInfo.InvariantCulture) * 13 * 0.56 : 0;
					break;
				case "n":
					input.NodeWidth[v] = D(f[1]);
					input.NodeHeight[v] = D(f[2]);
					input.NodeDeclared[v] = int.Parse(f[3], CultureInfo.InvariantCulture);
					input.NodeGroup[v++] = int.Parse(f[4], CultureInfo.InvariantCulture);
					break;
				default:
					input.EdgeSource[e] = int.Parse(f[1], CultureInfo.InvariantCulture);
					input.EdgeTarget[e] = int.Parse(f[2], CultureInfo.InvariantCulture);
					input.EdgeLine[e] = int.Parse(f[3], CultureInfo.InvariantCulture);
					var label = e * GateInput.LabelSlots + GateInput.CentreLabel;
					input.LabelShown[label] = D(f[4]) > 0;
					input.LabelWidth[label] = D(f[4]);
					input.LabelHeight[label] = D(f[5]);
					e++;
					break;
			}
		}

		DeclareBackEdgesLast(input);
		input.Validate();
		return input;
	}

	/// <summary>
	/// Declares last the edges the research code's cycle stage turns: the back edges of a depth-first walk from the nodes
	/// in declared order, with each node's edges in the order of their index. The other edges make no cycle, and each back
	/// edge's head reaches its tail through the walk's tree, so <see cref="DreadCycles"/> turns those edges and no other,
	/// and the research texts hold the stages after it. The specs have no pair of nodes that share a rank.
	/// </summary>
	internal static void DeclareBackEdgesLast(GateInput input)
	{
		var n = input.NodeCount;
		var m = input.EdgeCount;
		var order = Enumerable.Range(0, n).OrderBy(v => input.NodeDeclared[v] < 0 ? 1e9 + v : input.NodeDeclared[v]).ThenBy(v => v).ToArray();
		var state = new int[n];
		var back = new bool[m];
		void Walk(int v)
		{
			state[v] = 1;
			for (var e = 0; e < m; e++)
			{
				var w = input.EdgeTarget[e];
				if (input.EdgeSource[e] != v || w < 0 || w == v)
				{
					continue;
				}

				if (state[w] == 1)
				{
					back[e] = true;
				}
				else if (state[w] == 0)
				{
					Walk(w);
				}
			}

			state[v] = 2;
		}

		foreach (var v in order)
		{
			if (state[v] == 0)
			{
				Walk(v);
			}
		}

		for (var e = 0; e < m; e++)
		{
			input.EdgeDeclared[e] = back[e] ? m + e : e;
		}
	}

	private static double D(string s) => double.Parse(s, CultureInfo.InvariantCulture);
}
