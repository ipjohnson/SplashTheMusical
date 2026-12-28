using System.Globalization;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Tests.Layout.DeathRattleDazzle;

/// <summary>
/// <see cref="DreadDiagramLayout"/> against the reference of Fixtures/DeathRattleDazzle/engine.txt: where mermaid 13's
/// <c>layered</c> engine put every node, group, title, label and route point of the corpus's flowcharts, groups and
/// all, with right-angle routes and with curves.
/// </summary>
public class DreadDiagramTests
{
	private static readonly string[] Sides = ["top", "right", "bottom", "left"];

	[VerifyTest]
	public void EveryGraphGivesTheReferencesDrawing()
	{
		var scratch = new DreadScratch();
		var problems = new List<string>();
		var groups = 0;
		var checkedGraphs = 0;
		foreach (var (name, routing, diagram, lines) in Cases())
		{
			DreadDiagramLayout.Run(diagram, scratch);
			groups += diagram.GroupCount;
			checkedGraphs++;
			var problem = Difference(diagram, lines);
			if (problem is not null)
			{
				problems.Add($"{name} {routing}: {problem}");
			}
		}

		groups.Should().BeGreaterThan(0);
		problems.Should().BeEmpty($"{problems.Count} of {checkedGraphs} layouts differ:\n{string.Join('\n', problems.Take(40))}");
	}

	[VerifyTest]
	public void AMovedGroupOrPointIsADifference()
	{
		var scratch = new DreadScratch();
		var seen = 0;
		var nested = 0;
		var crossing = 0;
		var moved = false;
		foreach (var (_, _, diagram, lines) in Cases())
		{
			seen++;
			if (diagram.GroupCount < 2 || diagram.EdgeCount == 0)
			{
				continue;
			}

			var inner = false;
			for (var j = 0; j < diagram.GroupCount; j++)
			{
				inner |= diagram.GroupParent[j] >= 0;
			}

			var crosses = false;
			for (var e = 0; e < diagram.EdgeCount; e++)
			{
				crosses |= diagram.NodeParent[diagram.EdgeSource[e]] != diagram.NodeParent[diagram.EdgeTarget[e]];
			}

			nested += inner ? 1 : 0;
			crossing += crosses ? 1 : 0;
			if (moved || !inner || !crosses)
			{
				continue;
			}

			moved = true;

			DreadDiagramLayout.Run(diagram, scratch);
			Difference(diagram, lines).Should().BeNull();
			diagram.GroupWidth[1] += 0.5;
			NotNull(Difference(diagram, lines));
			diagram.GroupWidth[1] -= 0.5;
			diagram.GroupTitleX[0] += 0.5;
			NotNull(Difference(diagram, lines));
			diagram.GroupTitleX[0] -= 0.5;
			for (var e = 0; e < diagram.EdgeCount; e++)
			{
				if (diagram.NodeParent[diagram.EdgeSource[e]] != diagram.NodeParent[diagram.EdgeTarget[e]])
				{
					diagram.EdgeRoute[e].Values[1] += 0.5;
					NotNull(Difference(diagram, lines));
					break;
				}
			}
		}

		moved.Should().BeTrue();
		seen.Should().BeGreaterThan(2000);
		nested.Should().BeGreaterThan(20);
		crossing.Should().BeGreaterThan(100);
	}

	/// <summary>Each graph of graphs.txt as the recorder gives it to the engine, twice, with the lines engine.txt holds for it.</summary>
	internal static IEnumerable<(string Name, string Routing, DreadDiagram Diagram, string[] Lines)> Cases()
	{
		var reference = new Dictionary<string, string[]>();
		var text = File.ReadAllText(DreadFlatCalls.FixturePath("engine.txt")).ReplaceLineEndings("\n");
		string? key = null;
		var held = new List<string>();
		foreach (var line in text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
		{
			if (line.StartsWith("graph ", StringComparison.Ordinal))
			{
				if (key is not null)
				{
					reference[key] = [.. held];
				}

				key = line[6..];
				held = [];
			}
			else
			{
				held.Add(line);
			}
		}

		if (key is not null)
		{
			reference[key] = [.. held];
		}

		var graphs = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "DeathRattleDazzle", "graphs.txt")).ReplaceLineEndings("\n");
		var spec = new List<string[]>();
		string? name = null;
		var direction = "TB";
		foreach (var line in graphs.Split('\n', StringSplitOptions.RemoveEmptyEntries).Append("graph end | TB 0"))
		{
			var f = line.Trim().Split(' ');
			if (f[0] != "graph")
			{
				if (f[0] is "g" or "n" or "e")
				{
					spec.Add(f);
				}

				continue;
			}

			if (name is not null)
			{
				foreach (var routing in new[] { "stepped", "curved" })
				{
					yield return (name, routing, Diagram(spec, direction, routing), reference[$"{name} {routing}"]);
				}
			}

			name = f[1];
			direction = f[Array.IndexOf(f, "|") + 1];
			spec = [];
		}
	}

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	// The LayoutGraph of death-rattle-dazzle-fixture.mjs's layoutGraph.
	private static DreadDiagram Diagram(List<string[]> spec, string direction, string routing)
	{
		var groups = spec.Where(f => f[0] == "g").ToList();
		var nodes = spec.Where(f => f[0] == "n").ToList();
		var edges = spec.Where(f => f[0] == "e").ToList();
		var d = new DreadDiagram(nodes.Count, groups.Count, edges.Count)
		{
			Direction = direction switch
			{
				"BT" => DreadDirection.Up,
				"LR" => DreadDirection.Right,
				"RL" => DreadDirection.Left,
				_ => DreadDirection.Down,
			},
			Padding = 8,
			Routing = routing == "stepped" ? DreadCrossings.Stepped : DreadCrossings.Curved,
			HeadRoom = 7,
		};
		for (var i = 0; i < nodes.Count; i++)
		{
			d.NodeWidth[i] = Number(nodes[i][1]);
			d.NodeHeight[i] = Number(nodes[i][2]);
			d.NodeParent[i] = int.Parse(nodes[i][4], CultureInfo.InvariantCulture);
		}

		for (var j = 0; j < groups.Count; j++)
		{
			var chars = groups[j].Length > 2 ? Number(groups[j][2]) : 0;
			d.GroupParent[j] = int.Parse(groups[j][1], CultureInfo.InvariantCulture);
			d.GroupTitleWidth[j] = chars > 0 ? chars * 13 * 0.56 : 0;
			d.GroupTitleHeight[j] = chars > 0 ? 24 : 0;
			d.GroupPadTop[j] = 20 + d.GroupTitleHeight[j];
			d.GroupPadRight[j] = 20;
			d.GroupPadBottom[j] = 20;
			d.GroupPadLeft[j] = 20;
		}

		for (var e = 0; e < edges.Count; e++)
		{
			d.EdgeSource[e] = int.Parse(edges[e][1], CultureInfo.InvariantCulture);
			d.EdgeTarget[e] = int.Parse(edges[e][2], CultureInfo.InvariantCulture);
			var labelWidth = Number(edges[e][4]);
			if (labelWidth > 0)
			{
				d.EdgeLabelWidth[e] = labelWidth;
				d.EdgeLabelHeight[e] = Number(edges[e][5]);
			}
		}

		return d;
	}

	private static string? Difference(DreadDiagram d, string[] lines)
	{
		var at = 0;
		var size = lines[at++].Split(' ');
		if (d.Width != Number(size[1]) || d.Height != Number(size[2]))
		{
			return $"size {d.Width:R} by {d.Height:R}, the reference {size[1]} by {size[2]}";
		}

		for (var i = 0; i < d.NodeCount; i++)
		{
			var f = lines[at++].Split(' ');
			if (d.NodeX[i] != Number(f[1]) || d.NodeY[i] != Number(f[2]))
			{
				return $"node {i} at {d.NodeX[i]:R}, {d.NodeY[i]:R}, the reference {f[1]}, {f[2]}";
			}
		}

		for (var j = 0; j < d.GroupCount; j++)
		{
			var f = lines[at++].Split(' ');
			if (d.GroupX[j] != Number(f[1]) || d.GroupY[j] != Number(f[2]) || d.GroupWidth[j] != Number(f[3]) || d.GroupHeight[j] != Number(f[4]))
			{
				return $"group {j} at {d.GroupX[j]:R}, {d.GroupY[j]:R} of {d.GroupWidth[j]:R} by {d.GroupHeight[j]:R}, the reference {f[1]}, {f[2]} of {f[3]} by {f[4]}";
			}

			if (d.GroupTitleX[j] != Number(f[5]) || d.GroupTitleY[j] != Number(f[6]))
			{
				return $"the title of group {j} at {d.GroupTitleX[j]:R}, {d.GroupTitleY[j]:R}, the reference {f[5]}, {f[6]}";
			}
		}

		for (var e = 0; e < d.EdgeCount; e++)
		{
			var parts = lines[at++].Split(" | ");
			var ends = parts[0].Split(' ');
			if (Sides[d.EdgeSourceSide[e]] != ends[1] || Sides[d.EdgeTargetSide[e]] != ends[2])
			{
				return $"edge {e} runs {Sides[d.EdgeSourceSide[e]]} to {Sides[d.EdgeTargetSide[e]]}, the reference {ends[1]} to {ends[2]}";
			}

			var labelled = d.EdgeLabelWidth[e] > 0 || d.EdgeLabelHeight[e] > 0;
			if (labelled != (parts[1] != "-"))
			{
				return $"edge {e} has a label {labelled}, the reference {parts[1]}";
			}

			if (labelled)
			{
				var label = parts[1].Split(' ');
				if (d.EdgeLabelX[e] != Number(label[0]) || d.EdgeLabelY[e] != Number(label[1]))
				{
					return $"the label of edge {e} at {d.EdgeLabelX[e]:R}, {d.EdgeLabelY[e]:R}, the reference {parts[1]}";
				}
			}

			var points = parts.Length > 2 && parts[2].Length > 0 ? parts[2].Split(' ') : [];
			var route = d.EdgeRoute[e];
			if (route.Count != points.Length)
			{
				return $"edge {e} has {route.Count / 3} points, the reference {points.Length / 3}";
			}

			for (var k = 0; k < route.Count; k += 3)
			{
				var axis = route.Values[k + 2] == 1 ? "h" : "v";
				if (route.Values[k] != Number(points[k]) || route.Values[k + 1] != Number(points[k + 1]) || axis != points[k + 2])
				{
					return $"point {k / 3} of edge {e} at {route.Values[k]:R}, {route.Values[k + 1]:R} {axis}, the reference {points[k]}, {points[k + 1]} {points[k + 2]}";
				}
			}
		}

		return null;
	}
}
