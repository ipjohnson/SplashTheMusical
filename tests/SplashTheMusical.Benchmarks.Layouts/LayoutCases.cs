using System.Globalization;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks;

/// <summary>A graph as the dagre port is given it, one input per layout call.</summary>
/// <param name="Name">The name of <see cref="LayoutCases.Names"/>.</param>
internal sealed record LayoutCase(string Name, IReadOnlyList<DagreInput> Dagre);

/// <summary>
/// The graphs the layout benchmarks lay out with the dagre port. <c>graph-N</c> is
/// <see cref="DagreGraphs.Flowchart"/> of N nodes, <c>nodes-N</c> is its nodes without its edges, and the
/// <see cref="Recorded"/> cases are the calls mermaid.js made to dagre for a case of the benchmark set, read from its
/// <c>.dagre.txt</c> recording.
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
			return new LayoutCase(name, [input]);
		}

		if (name.StartsWith("nodes-", StringComparison.Ordinal))
		{
			var input = DagreGraphs.Flowchart(Size(name));
			return new LayoutCase(name, [new DagreInput(input.Options, input.Nodes, [])]);
		}

		var corpusCase = CorpusCase(name);
		var dagre = DagreRecords.Read(Repository.Resolve($"corpus/{corpusCase}.dagre.txt")).Select(r => r.Input).ToList();
		return new LayoutCase(name, dagre);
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
