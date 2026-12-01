using System.Globalization;
using System.Text;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// The <c>dump</c> mode: every value the layered engine's stages write, on each graph of <see cref="LayoutCases"/> and
/// of the <c>.elk.txt</c> recordings, with new buffers and with one scratch every graph shares, so that two builds of
/// the engine can be compared to the bit.
/// </summary>
internal static class LayoutDump
{
	public static int Run(string[] args)
	{
		var shared = new DagreScratch();
		using var output = new StreamWriter(args.Length > 0 ? args[0] : "layout-dump.txt");
		foreach (var name in LayoutCases.Names)
		{
			foreach (var input in LayoutCases.Get(name).Layered)
			{
				Write(output, name, input, shared);
			}
		}

		var root = Repository.Resolve("corpus");
		foreach (var file in Directory.EnumerateFiles(root, "*.elk.txt", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
		{
			foreach (var record in ElkRecords.Read(file))
			{
				if (Cyclic(record.Input))
				{
					continue;
				}

				LayeredInput input;
				try
				{
					input = ElkLayeredInput.From(record.Input);
				}
				catch (Exception e) when (e is FormatException or InvalidOperationException or ArgumentException)
				{
					continue;
				}

				Write(output, $"{Path.GetRelativePath(root, file)} {record.Number}", input, shared);
			}
		}

		return 0;
	}

	/// <summary>Whether a node of the input is its own ancestor, which <see cref="ElkLayeredInput.From"/> does not refuse.</summary>
	private static bool Cyclic(ElkInput input)
	{
		var parents = new Dictionary<string, string?>(StringComparer.Ordinal);
		foreach (var node in input.Nodes)
		{
			parents[node.Id] = node.Parent;
		}

		foreach (var node in input.Nodes)
		{
			var steps = 0;
			for (var id = node.Parent; id is not null && parents.TryGetValue(id, out var next); id = next)
			{
				if (++steps > parents.Count)
				{
					return true;
				}
			}
		}

		return false;
	}

	private static void Write(StreamWriter output, string name, LayeredInput input, DagreScratch shared)
	{
		var none = Dump(input, null);
		var reused = Dump(input, shared);
		output.Write("# ");
		output.WriteLine(name);
		output.Write(none);
		if (reused != none)
		{
			output.WriteLine("! differs with a shared scratch:");
			output.Write(reused);
		}
	}

	/// <summary>Every value the stages write, through each stage the graph takes.</summary>
	public static string Dump(LayeredInput input, DagreScratch? scratch)
	{
		var text = new StringBuilder();
		LayeredGraph graph;
		try
		{
			graph = LayeredGraph.Build(input, scratch);
			if (graph.Edges.Count == 0)
			{
				EdgeFreePlacement.Run(graph);
			}
			else if (SeparateRuns.Applies(graph))
			{
				SeparateRuns.Run(graph);
			}
			else if (Hierarchy.IsNested(graph))
			{
				var runs = Hierarchy.Runs(graph);
				Hierarchy.BreakCycles(graph, runs);
				Hierarchy.Layer(graph, runs);
				Hierarchy.Order(graph, runs);
				Hierarchy.Sketch(graph, runs);
				foreach (var run in runs)
				{
					foreach (var layer in run.Layers)
					{
						text.Append(string.Join(',', layer)).Append('\n');
					}
				}
			}
			else
			{
				CycleBreaking.Run(graph);
				Layering.Run(graph);
				Ordering.Run(graph);
				var geometry = Placement.Run(graph);
				Routing.Run(graph, geometry);
				SelfLoops.Run(graph, geometry);
				Labels.Run(graph, geometry);
			}
		}
		catch (LayeredException e)
		{
			return $"refused: {e.Message}\n";
		}

		foreach (var node in graph.Nodes)
		{
			text.Append(CultureInfo.InvariantCulture, $"{node.Id} {node.Layer} {node.Order} {node.X:R} {node.Y:R} {node.Width:R} {node.Height:R}\n");
		}

		foreach (var edge in graph.Edges)
		{
			text.Append(CultureInfo.InvariantCulture, $"{edge.Id} {edge.Reversed} {string.Join(',', edge.Dummies)}");
			if (edge.Route is { } route)
			{
				text.Append(" |");
				foreach (var p in route.Points)
				{
					text.Append(CultureInfo.InvariantCulture, $" {p.X:R},{p.Y:R}");
				}

				text.Append(" |");
				foreach (var b in route.Labels)
				{
					text.Append(CultureInfo.InvariantCulture, $" {b.X:R},{b.Y:R},{b.Width:R},{b.Height:R}");
				}
			}

			text.Append('\n');
		}

		foreach (var layer in graph.Layers)
		{
			text.Append(string.Join(',', layer)).Append('\n');
		}

		return text.ToString();
	}
}
