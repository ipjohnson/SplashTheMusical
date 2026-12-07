using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Sankey;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Layout;

/// <summary>
/// The d3-sankey port against Fixtures/Sankey/layouts.txt, which tools/oracle/sankey-fixture.mjs writes from d3-sankey
/// 0.12.3's own layout of each case: the alignments, the default settings, parallel and zero links, a node without links,
/// a column of 70 nodes, links that skip columns, and the graphs d3-sankey refuses.
/// </summary>
public class SankeyLayoutTests
{
	private const double Tolerance = 1e-9;

	private static readonly string[] Lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Sankey", "layouts.txt"));

	[Test]
	public void TheFixtureIsFromD3Sankey0123() =>
		Lines[0].Should().Be("# d3-sankey 0.12.3 layouts. Refresh with: mise run sankey-fixture");

	[Test]
	public void EveryCaseGivesD3SankeysLayout()
	{
		var problems = new List<string>();
		var cases = Cases();
		foreach (var c in cases)
		{
			var graph = c.Graph();
			Exception? thrown = null;
			try
			{
				SankeyLayout.Run(graph, c.Options);
			}
			catch (SankeyException e)
			{
				thrown = e;
			}

			problems.AddRange(Differences(c, graph, thrown));
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		cases.Count(c => c.Error is not null).Should().Be(3);
	}

	[Test]
	public void ASecondRunOfTheSameGraphGivesTheSameLayout()
	{
		var c = Cases().Single(c => c.Name == "chain-center");
		var graph = c.Graph();
		SankeyLayout.Run(graph, c.Options);
		SankeyLayout.Run(graph, c.Options);
		var problems = Differences(c, graph, null);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	public void ACheckThatThrowsStopsTheLayout()
	{
		var c = Cases().Single(c => c.Name == "fan-of-70");
		var check = new LayoutCheck(() => throw new OperationCanceledException());
		Throws<OperationCanceledException>(() => SankeyLayout.Run(c.Graph(), c.Options, check));
	}

	[Test]
	public void ACheckThatDoesNotThrowChangesNothing()
	{
		var c = Cases().Single(c => c.Name == "fan-of-70");
		var calls = 0;
		var graph = c.Graph();
		SankeyLayout.Run(graph, c.Options, new LayoutCheck(() => calls++));
		var problems = Differences(c, graph, null);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		calls.Should().BeGreaterThan(0);
	}

	private static List<string> Differences(Case c, SankeyGraph graph, Exception? thrown)
	{
		var problems = new List<string>();
		if (c.Error is not null || thrown is not null)
		{
			if (thrown?.Message != c.Error)
			{
				problems.Add($"{c.Name}: d3-sankey throws {c.Error ?? "nothing"}, the port {thrown?.Message ?? "nothing"}");
			}

			return problems;
		}

		foreach (var expected in c.Nodes)
		{
			var node = graph.Nodes[(int)expected[0]];
			double[] actual = [node.Index, node.Layer, node.Value, node.X0, node.Y0, node.X1, node.Y1];
			Compare($"{c.Name}: node {node.Index} (index, layer, value, x0, y0, x1, y1)", expected, actual);
		}

		foreach (var expected in c.Links)
		{
			var link = graph.Links[(int)expected[0]];
			double[] actual = [link.Index, link.Width, link.Y0, link.Y1];
			Compare($"{c.Name}: link {link.Index} (index, width, y0, y1)", expected, actual);
		}

		return problems;

		void Compare(string what, double[] expected, double[] actual)
		{
			if (expected.Zip(actual).Any(p => !(Math.Abs(p.First - p.Second) <= Tolerance)))
			{
				problems.Add($"{what}: d3-sankey {string.Join(' ', expected)}, the port {string.Join(' ', actual)}");
			}
		}
	}

	private static List<Case> Cases()
	{
		var cases = new List<Case>();
		Case? current = null;
		foreach (var line in Lines.Skip(1))
		{
			var space = line.IndexOf(' ', StringComparison.Ordinal);
			var (kind, rest) = (line[..space], line[(space + 1)..]);
			var fields = rest.Split(' ');
			switch (kind)
			{
				case "case":
					current = new Case(rest);
					cases.Add(current);
					break;
				case "nodes":
					current!.NodeCount = int.Parse(rest, CultureInfo.InvariantCulture);
					break;
				case "settings":
					current!.Options = new SankeyOptions
					{
						NodeWidth = Number(fields[0]),
						NodePadding = Number(fields[1]),
						Align = Enum.Parse<SankeyAlign>(fields[2], ignoreCase: true),
						X0 = Number(fields[3]),
						Y0 = Number(fields[4]),
						X1 = Number(fields[5]),
						Y1 = Number(fields[6]),
					};
					break;
				case "input":
					current!.Inputs.Add((int.Parse(fields[0], CultureInfo.InvariantCulture), int.Parse(fields[1], CultureInfo.InvariantCulture), Number(fields[2])));
					break;
				case "node":
					current!.Nodes.Add([.. fields.Select(Number)]);
					break;
				case "link":
					current!.Links.Add([.. fields.Select(Number)]);
					break;
				case "error":
					current!.Error = rest;
					break;
				default:
					throw new FormatException(line);
			}
		}

		return cases;

		static double Number(string text) => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private sealed class Case(string name)
	{
		public string Name { get; } = name;

		public int NodeCount { get; set; }

		public SankeyOptions Options { get; set; } = new();

		public List<(int Source, int Target, double Value)> Inputs { get; } = [];

		public List<double[]> Nodes { get; } = [];

		public List<double[]> Links { get; } = [];

		public string? Error { get; set; }

		public SankeyGraph Graph()
		{
			var graph = new SankeyGraph();
			for (var i = 0; i < NodeCount; i++)
			{
				graph.AddNode();
			}

			foreach (var (source, target, value) in Inputs)
			{
				graph.AddLink(graph.Nodes[source], graph.Nodes[target], value);
			}

			return graph;
		}
	}
}
