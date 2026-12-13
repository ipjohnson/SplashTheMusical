using System.Globalization;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Benchmarks;

/// <summary>A graph as the dagre port and the layered engine are each given it, one input per layout call.</summary>
/// <param name="Name">The name of <see cref="LayoutCases.Names"/>.</param>
internal sealed record LayoutCase(string Name, IReadOnlyList<DagreInput> Dagre, IReadOnlyList<LayeredInput> Layered)
{
	/// <summary>The nodes of the engine's inputs, without their roots.</summary>
	public int Nodes => Layered.Sum(i => Count(i.Root) - 1);

	public int Edges => Layered.Sum(i => i.Edges.Count);

	private static int Count(LayeredNode node) => 1 + node.Children.Sum(Count);
}

/// <summary>
/// The graphs the layout benchmarks and the layered budget lay out with both engines. <c>graph-N</c> is
/// <see cref="DagreGraphs.Flowchart"/> of N nodes, <c>nodes-N</c> is its nodes without its edges, and the
/// <see cref="Recorded"/> cases are the calls mermaid.js made to dagre and to ELK for a case of the benchmark set, read
/// from its <c>.dagre.txt</c> and <c>.elk.txt</c> recordings.
/// </summary>
internal static class LayoutCases
{
	/// <summary>The sizes of the <c>graph-N</c> cases, those of <c>docs/benchmarks/dagre.md</c>.</summary>
	public static readonly IReadOnlyList<int> Sizes = [2, 3, 4, 5, 10, 100, 1_000];

	/// <summary>The sizes of the <c>nodes-N</c> cases.</summary>
	public static readonly IReadOnlyList<int> EdgelessSizes = [2, 3, 4, 5, 10, 100];

	/// <summary>The flowchart cases of <c>corpus/benchmarks/cases.txt</c>.</summary>
	public static readonly IReadOnlyList<string> Recorded = ["flowchart-small", "flowchart-medium", "flowchart-large"];

	public static IReadOnlyList<string> Names { get; } =
	[
		.. Sizes.Select(n => "graph-" + n.ToString(CultureInfo.InvariantCulture)),
		.. EdgelessSizes.Select(n => "nodes-" + n.ToString(CultureInfo.InvariantCulture)),
		.. Recorded,
	];

	public static LayoutCase Get(string name)
	{
		if (name.StartsWith("graph-", StringComparison.Ordinal))
		{
			var input = DagreGraphs.Flowchart(Size(name));
			return new LayoutCase(name, [input], [Layered(input)]);
		}

		if (name.StartsWith("nodes-", StringComparison.Ordinal))
		{
			var input = DagreGraphs.Flowchart(Size(name)) with { Edges = [] };
			return new LayoutCase(name, [input], [Layered(input)]);
		}

		var corpusCase = CorpusCase(name);
		var dagre = DagreRecords.Read(Repository.Resolve($"corpus/{corpusCase}.dagre.txt")).Select(r => r.Input).ToList();
		var elk = ElkRecords.Read(Repository.Resolve($"corpus/{corpusCase}.elk.txt")).Select(r => ElkLayeredInput.From(r.Input)).ToList();
		return new LayoutCase(name, dagre, elk);
	}

	/// <summary>Every layout of the case by the dagre port, as <see cref="DagreGraphs.Layout"/> runs one.</summary>
	/// <param name="scratch">The buffers to reuse, as a render's pooled scratch gives them, or <c>null</c> for new ones.</param>
	public static object Dagre(LayoutCase c, DagreScratch? scratch)
	{
		object? last = null;
		foreach (var input in c.Dagre)
		{
			last = DagreGraphs.Layout(input, scratch: scratch);
		}

		return last!;
	}

	/// <summary>Every layout of the case by the layered engine.</summary>
	/// <exception cref="LayeredException">The engine refuses a graph of the case.</exception>
	public static object Layered(LayoutCase c, DagreScratch? scratch)
	{
		object? last = null;
		foreach (var input in c.Layered)
		{
			last = RrkLayered.Run(input, scratch);
		}

		return last!;
	}

	/// <summary>Whether the engine lays out every graph of the case today. A refused case gets its rows when the stages it needs land.</summary>
	public static bool EngineLaysOut(LayoutCase c)
	{
		try
		{
			_ = Layered(c, null);
			return true;
		}
		catch (LayeredException)
		{
			return false;
		}
	}

	/// <summary>
	/// The engine's input for a graph of <see cref="DagreGraphs"/>: the nodes under a root with the options mermaid.js gives
	/// a flowchart laid out top to bottom, and each edge with a centre label, empty where dagre's edge has none, as
	/// mermaid.js gives ELK one for every edge.
	/// </summary>
	public static LayeredInput Layered(DagreInput input)
	{
		var options = new LayeredGraphOptions(LayeredDirection.Down, LayeredHierarchy.IncludeChildren, SpacingBase: 40, PortsSurrounding: 12);
		var nodes = input.Nodes.Select(n => new LayeredNode(n.Id, n.Width, n.Height, [])).ToList();
		var edges = input.Edges
			.Select((e, i) => new LayeredEdge("e" + i.ToString(CultureInfo.InvariantCulture), e.V, e.W, [new LayeredLabel(e.Width, e.Height, LabelPlacement.Center, Inline: true)]))
			.ToList();
		return new LayeredInput(new LayeredNode("root", 0, 0, nodes, options), edges);
	}

	private static int Size(string name) => int.Parse(name[(name.IndexOf('-', StringComparison.Ordinal) + 1)..], CultureInfo.InvariantCulture);

	/// <summary>The corpus case of a case id such as <c>flowchart-small</c>, from the manifest of the benchmark set.</summary>
	private static string CorpusCase(string id)
	{
		foreach (var line in File.ReadLines(Repository.Resolve("corpus/benchmarks/cases.txt")))
		{
			var fields = line.Split('\t');
			if (fields.Length >= 3 && !line.StartsWith('#') && $"{fields[0]}-{fields[1]}" == id)
			{
				return fields[2];
			}
		}

		throw new ArgumentException($"No layout case {id}. Use one of {string.Join(", ", Names)}.", nameof(id));
	}
}
